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
    public class EnrollService : GlobalRepository<Enrollment>, IEnrollService
    {
        public EnrollService(AuditSystemDbContext context) : base(context)
        {
        }
    }
}
