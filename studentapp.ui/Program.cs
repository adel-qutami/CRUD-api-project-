using BL.Enum;
using CRUD_Project_with_postgresql.StudentApp.UI;
using DAL.Interfaces;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// إعداد مضيف التطبيق (Host) لدعم DI
var builder = Host.CreateApplicationBuilder(args);

// تحميل الإعدادات من appsettings.json
var configuration = builder.Configuration;
var currentDb = configuration["CurrentDatabase"];
var dbType = Enum.Parse<DatabaseType>(currentDb);
var connectionString = configuration.GetConnectionString(currentDb);

// تسجيل DbContext حسب نوع القاعدة المختارة
builder.Services.AddDbContext<AppDbContext>(options =>
{
    switch (dbType)
    {
        case DatabaseType.PostgreSQL:
            options.UseNpgsql(connectionString);
            break;
        case DatabaseType.SqlServer:
            options.UseSqlServer(connectionString);
            break;
    }
});

// تسجيل الواجهة والمستودع في الـ DI
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

// تسجيل الفورم في DI
builder.Services.AddScoped<Main>();

// بناء المضيف وتشغيل الفورم
var app = builder.Build();

using var scope = app.Services.CreateScope();
var mainForm = scope.ServiceProvider.GetRequiredService<Main>();

// تمرير الـ Repository إلى الفورم
Application.Run(mainForm);