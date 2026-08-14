var builder = WebApplication.CreateBuilder(args);

// Đăng ký dịch vụ YARP lấy từ cấu hình appsettings
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.UseHttpsRedirection();

// Kích hoạt tính năng định tuyến ngược của Gateway
app.MapReverseProxy();

app.Run();