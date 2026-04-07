using AuditSystem.Application.Interfaces;
using AuditSystem.Domain.Entities;
using AuditSystem.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditSystem.Infrastructure.Services
{
    public class CourseService : GlobalRepository<Course>, ICourseService
    {
        public CourseService(AuditSystemDbContext context) : base(context)
        {
        }
    }
}
