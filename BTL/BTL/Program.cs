using BLL;
using BLL.interfaces;
using BTL.Common;
using BTL.Realtime;
using DAL;
using DAL.Helper;
using DAL.Helper.interfaces;
using DAL.interfaces;
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký DAL và BLL
builder.Services.AddTransient<Idatahelper, datahelper>();
builder.Services.AddTransient<IGiaoDich, GiaoDich>();
builder.Services.AddTransient<IKhuVucDAL, KhuVucDAL>();
builder.Services.AddTransient<IKhuVucBLL, KhuVucBLL>();
builder.Services.AddTransient<IBanDAL, BanDAL>();
builder.Services.AddTransient<IBanBLL, BanBLL>();

// Phục vụ và bếp
builder.Services.AddTransient<IDonDAL, DonDAL>();
builder.Services.AddTransient<IDatBanDAL, DatBanDAL>();
builder.Services.AddTransient<IMonDAL, MonDAL>();
builder.Services.AddTransient<ITuyChonDAL, TuyChonDAL>();
builder.Services.AddTransient<IComboDAL, ComboDAL>();
builder.Services.AddTransient<ICongThucDAL, CongThucDAL>();
builder.Services.AddTransient<IMatHangDAL, MatHangDAL>();
builder.Services.AddTransient<IHaoHutDAL, HaoHutDAL>();
builder.Services.AddTransient<ICauHinhDAL, CauHinhDAL>();
builder.Services.AddTransient<INhatKyDAL, NhatKyDAL>();
builder.Services.AddTransient<IThongBaoDAL, ThongBaoDAL>();
builder.Services.AddTransient<IDonBLL, DonBLL>();
builder.Services.AddTransient<IGoiMonBLL, GoiMonBLL>();
builder.Services.AddTransient<IGiaoHangBLL, GiaoHangBLL>();
builder.Services.AddTransient<IDatBanBLL, DatBanBLL>();
builder.Services.AddTransient<IBepBLL, BepBLL>();
builder.Services.AddTransient<IKhoBLL, KhoBLL>();
builder.Services.AddTransient<IHaoHutBLL, HaoHutBLL>();
builder.Services.AddTransient<IThongBaoBLL, ThongBaoBLL>();

// Realtime và tác vụ nền
builder.Services.AddSignalR();
builder.Services.AddSingleton<IUserIdProvider, MaNVUserIdProvider>();
builder.Services.AddSingleton<IRealtime, SignalRRealtime>();
builder.Services.AddHostedService<DatBanTuDongService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Phải đứng đầu để bắt lỗi từ toàn bộ phía sau
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapHub<NhaHangHub>("/hubs/nhahang");

app.Run();
