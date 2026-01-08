using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using server.Enums;
using server.Models;
using server.Helpers;

namespace server.Data.Seeds
{
    public static class AdminSeed
    {
        public static void Seed(AppDbContext context, IConfiguration config)
        {
            // update database 
            context.Database.Migrate();

            // check if initial admin exists
            if (!context.Admins.Any())
            {
                // get admin details from config
                var adminSection = config.GetSection("InitialAdmin");
                var name = adminSection["Name"] ?? throw new Exception(string.Format(Messages.AdminConfigMissing, "name"));
                var email = adminSection["Email"] ?? throw new Exception(string.Format(Messages.AdminConfigMissing, "email"));
                var password = adminSection["Password"] ?? throw new Exception(string.Format(Messages.AdminConfigMissing, "password"));
                var role = adminSection["Role"] ?? AdminRole.Moderator.ToString();

                // initial admin object
                Admin admin = new Admin
                {   
                    Name = name,
                    Email = email,
                    PasswordHash = PasswordHelpers.HashPassword(password),
                    Role = Enum.Parse<AdminRole>(role),
                };

                // add admin to database
                context.Admins.Add(admin);
                context.SaveChanges();

                Console.WriteLine(Messages.AdminCreated);
            }
            else
            {
                Console.WriteLine(Messages.AdminExists);
            }
        }
    }
}