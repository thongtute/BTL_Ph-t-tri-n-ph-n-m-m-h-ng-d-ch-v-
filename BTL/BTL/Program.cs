using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using BLL;
using BLL.interfaces;
using BTL.Common;
using BTL.OpenApi;
using BTL.Realtime;
using Microsoft.AspNetCore.SignalR;
using DAL;
using DAL.Helper;
using DAL.Helper.interfaces;
using DAL.interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy => policy
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader());
});

// Đăng ký DAL và BLL
builder.Services.AddTransient<Idatahelper, datahelper>();
builder.Services.AddTransient<INhanVienDAL, NhanVienDAL>();
builder.Services.AddTransient<IDangNhapBLL, DangNhapBLL>();
builder.Services.AddTransient<IPhanQuyenDAL, PhanQuyenDAL>();
builder.Services.AddTransient<IPhanQuyenBLL, PhanQuyenBLL>();
builder.Services.AddTransient<IKhuVucDAL, KhuVucDAL>();
builder.Services.AddTransient<IKhuVucBLL, KhuVucBLL>();
builder.Services.AddTransient<IBanDAL, BanDAL>();
builder.Services.AddTransient<IBanBLL, BanBLL>();
builder.Services.AddTransient<IMatHangDAL, MatHangDAL>();
builder.Services.AddTransient<IMonDAL, MonDAL>();
builder.Services.AddTransient<ITuyChonDAL, TuyChonDAL>();
builder.Services.AddTransient<IComboDAL, ComboDAL>();
builder.Services.AddTransient<ICongThucDAL, CongThucDAL>();
builder.Services.AddTransient<ICauHinhDAL, CauHinhDAL>();
builder.Services.AddTransient<ICauHinhBLL, CauHinhBLL>();
builder.Services.AddTransient<INhatKyDAL, NhatKyDAL>();
builder.Services.AddTransient<IGiaoDich, GiaoDich>();
builder.Services.AddTransient<IDonDAL, DonDAL>();
builder.Services.AddTransient<IDatBanDAL, DatBanDAL>();
builder.Services.AddTransient<IHaoHutDAL, HaoHutDAL>();
builder.Services.AddTransient<IThongBaoDAL, ThongBaoDAL>();
builder.Services.AddTransient<IDonBLL, DonBLL>();
builder.Services.AddTransient<IGoiMonBLL, GoiMonBLL>();
builder.Services.AddTransient<IDatBanBLL, DatBanBLL>();
builder.Services.AddTransient<IBepBLL, BepBLL>();
builder.Services.AddTransient<IHaoHutBLL, HaoHutBLL>();
builder.Services.AddTransient<IThongBaoBLL, ThongBaoBLL>();
builder.Services.AddTransient<IKhoBLL, KhoBLL>();
builder.Services.AddTransient<IGiaoHangBLL, GiaoHangBLL>();
// QuestPDF miễn phí cho cá nhân, sinh viên và đơn vị nhỏ (giấy phép Community)
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

// Realtime và tác vụ nền
builder.Services.AddSignalR();
builder.Services.AddSingleton<IUserIdProvider, SubUserIdProvider>();
builder.Services.AddSingleton<IRealtime, SignalRRealtime>();
builder.Services.AddHostedService<DatBanTuDongService>();
builder.Services.AddHealthChecks().AddCheck<CsdlHealthCheck>("csdl");

// JWT
var secret = builder.Configuration["AppSettings:Secret"];
if (string.IsNullOrWhiteSpace(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
    throw new InvalidOperationException("AppSettings:Secret phải có ít nhất 32 ký tự.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = "name",
            RoleClaimType = "role"
        };
        // SignalR qua WebSocket không gửi được header nên token nằm trên đường dẫn
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(token) && context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                    context.Token = token;
                return Task.CompletedTask;
            }
        };
    });

// Giới hạn tần suất đăng nhập (thay cho khoá tài khoản khi sai mật khẩu)
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, cancellationToken) =>
    {
        await context.HttpContext.Response.WriteAsJsonAsync(new ErrorResponse
        {
            StatusCode = StatusCodes.Status429TooManyRequests,
            Title = "Too Many Requests",
            Detail = "Bạn đã đăng nhập quá nhiều lần. Vui lòng thử lại sau 1 phút.",
            Instance = context.HttpContext.Request.Path.Value,
            TraceId = context.HttpContext.TraceIdentifier
        }, cancellationToken);
    };
    options.AddPolicy("DangNhapPolicy", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1)
            }));
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
}).AddMvc().AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});
builder.Services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Phải đứng đầu để bắt lỗi từ toàn bộ phía sau
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    var descriptions = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        foreach (var description in descriptions.ApiVersionDescriptions.Reverse())
        {
            options.SwaggerEndpoint(
                $"/swagger/{description.GroupName}/swagger.json",
                $"API {description.GroupName.ToUpperInvariant()}");
        }
    });
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AllowAll");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NhaHangHub>("/hubs/nhahang");
app.MapHealthChecks("/health");

app.Run();
