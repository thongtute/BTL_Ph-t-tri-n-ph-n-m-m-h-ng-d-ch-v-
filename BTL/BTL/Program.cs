using BLL;
using BLL.interfaces;
using BTL.Common;
using DAL;
using DAL.Helper;
using DAL.Helper.interfaces;
using DAL.interfaces;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký DAL và BLL
builder.Services.AddTransient<Idatahelper, datahelper>();
builder.Services.AddTransient<IGiaoDich, GiaoDich>();
builder.Services.AddTransient<IKhuVucDAL, KhuVucDAL>();
builder.Services.AddTransient<IKhuVucBLL, KhuVucBLL>();
builder.Services.AddTransient<IBanDAL, BanDAL>();
builder.Services.AddTransient<IBanBLL, BanBLL>();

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

app.Run();
