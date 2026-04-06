using AmbulanceWay.Data;
using Microsoft.EntityFrameworkCore;
using AmbulanceWay.Models;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AmbulanceWayDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AmbulanceWayDbContext>();

    var admin = context.Users.FirstOrDefault(x => x.Username == "admin");

    if (admin == null)
    {
        context.Users.Add(new User
        {
            Username = "admin",
            PasswordHash = "123",
            Role = "admin",
            Status = "ACTIVE",
            IsOnline = false,
            CreatedAt = DateTime.Now
        });

        context.SaveChanges();
    }

    // Seed hospitals nếu chưa có
    if (!context.Hospitals.Any())
    {
        var hospitals = new[]
        {
            new Hospital { Name = "Bệnh viện Chợ Rẫy", Address = "201B Nguyễn Chí Thanh, Phường 12, Quận 5", Lat = 10.7547m, Lng = 106.6602m, Phone = "02838554137", Type = "Đa khoa", IsActive = true },
            new Hospital { Name = "Bệnh viện Gia Định", Address = "1 Nơ Trang Long, Phường 7, Quận Bình Thạnh", Lat = 10.8031m, Lng = 106.6934m, Phone = "02838447899", Type = "Đa khoa", IsActive = true },
            new Hospital { Name = "Bệnh viện Nguyễn Tri Phương", Address = "468 Nguyễn Trãi, Phường 8, Quận 5", Lat = 10.7558m, Lng = 106.6697m, Phone = "02838338490", Type = "Đa khoa", IsActive = true },
            new Hospital { Name = "Bệnh viện Nhân dân 115", Address = "527 Sư Vạn Hạnh, Phường 12, Quận 10", Lat = 10.7687m, Lng = 106.6687m, Phone = "02838652033", Type = "Đa khoa", IsActive = true },
            new Hospital { Name = "Bệnh viện Bình Dân", Address = "371 Điện Biên Phủ, Phường 4, Quận 3", Lat = 10.7722m, Lng = 106.6797m, Phone = "02838447899", Type = "Đa khoa", IsActive = true },
            new Hospital { Name = "Bệnh viện Từ Dũ", Address = "284 Cống Quỳnh, Phường Phạm Ngũ Lão, Quận 1", Lat = 10.7667m, Lng = 106.6858m, Phone = "02838282185", Type = "Sản nhi", IsActive = true },
            new Hospital { Name = "Bệnh viện Nhi đồng 1", Address = "341 Sư Vạn Hạnh, Phường 10, Quận 10", Lat = 10.7689m, Lng = 106.6689m, Phone = "02838632848", Type = "Nhi", IsActive = true },
            new Hospital { Name = "Bệnh viện Nhi đồng 2", Address = "14 Lý Tự Trọng, Phường Bến Nghé, Quận 1", Lat = 10.7742m, Lng = 106.7058m, Phone = "02838291515", Type = "Nhi", IsActive = true }
        };

        context.Hospitals.AddRange(hospitals);
        context.SaveChanges();
    }

    // Seed drivers nếu chưa có
    if (!context.Drivers.Any())
    {
        // Tạo user mẫu trước
        var driverUser = context.Users.FirstOrDefault(x => x.Username == "driver1");
        if (driverUser == null)
        {
            driverUser = new User
            {
                Username = "driver1",
                PasswordHash = "123",
                Role = "STAFF",
                Status = "ACTIVE",
                IsOnline = false,
                CreatedAt = DateTime.Now
            };
            context.Users.Add(driverUser);
            context.SaveChanges();
        }

        var drivers = new[]
        {
            new Driver
            {
                UserId = driverUser.Id,
                DriverName = "Nguyễn Văn A",
                Station = "Trạm Cấp cứu Quận 1",
                Vehicle = "XE01-12345",
                Phone = "0901234567",
                Status = "ONLINE"
            }
        };

        context.Drivers.AddRange(drivers);
        context.SaveChanges();
    }
}
app.Run();