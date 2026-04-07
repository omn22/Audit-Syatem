
using AuditSystem.Application.Commands.Courses;
using AuditSystem.Application.Commands.Enrolls;
using AuditSystem.Application.Commands.Users;
using AuditSystem.Application.Interfaces;
using AuditSystem.Infrastructure.Context;
using AuditSystem.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace AuditSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AuditSystemDbContext>(options =>
            options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")
            ));
            builder.Services.AddScoped<IUserService, UserService>();

            builder.Services.AddScoped<ICourseService, CourseService>();
            builder.Services.AddScoped<IEnrollService, EnrollService>();
            builder.Services.AddScoped<IEventDispatcher, EventDispatcher>();
            builder.Services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(CreateUserCommandHandler).Assembly));
            builder.Services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(CreateCourseCommand).Assembly));
            builder.Services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(EnrollCommand).Assembly));

            builder.Services.AddScoped(typeof(IGlobalRepository<>), typeof(GlobalRepository<>));
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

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
