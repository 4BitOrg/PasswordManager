using Microsoft.EntityFrameworkCore;
using PasswordMangerApi.Data;
using PasswordMangerApi.Models;
using PasswordMangerApi.Services;

namespace PasswordMangerApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Seed master user if not exists
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                if (!db.MasterUsers.Any())
                {
                    // ????? ????? ???????? ????????? ???
                    var password = "admin123";
                    var (hash, salt) = CryptoService.HashPassword(password);
                    var masterUser = new MasterUser { MasterPasswordHash = hash, Salt = salt };
                    db.MasterUsers.Add(masterUser);
                    db.SaveChanges();
                }
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
