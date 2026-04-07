using AuditSystem.Application.Events;
using AuditSystem.Application.Interfaces;
using AuditSystem.Domain.Entities;
using AuditSystem.Infrastructure.Context;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditSystem.Infrastructure.Services
{
    public class EventDispatcher: IEventDispatcher
    {
        private readonly IServiceProvider _serviceProvider;

        public EventDispatcher(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public async Task Dispatch<TEvent>(TEvent eventToDispatch)
        {
         
            _ = Task.Run(async () =>
            {
                using var scope = _serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<AuditSystemDbContext>();

                try
                {
                    if (eventToDispatch is EnrollmentCreatedEvent enrollmentEvent)
                    {
                        var auditLog = new AuditLog
                        {
                            UserId = enrollmentEvent.UserId,
                            Action = "Enroll Course",
                            EntityName = "Course",
                            EntityId = enrollmentEvent.CourseId,
                            CreatedAt = DateTime.UtcNow,
                            Metadata = System.Text.Json.JsonSerializer.Serialize(enrollmentEvent)
                        };

                        context.AuditLogs.Add(auditLog);
                        await context.SaveChangesAsync();
                    }
                }
                catch (Exception ex)
                {
                   
                    Console.WriteLine($"Error in audit logging: {ex.Message}");
                }
            });

            await Task.CompletedTask;
        }
    }

}
