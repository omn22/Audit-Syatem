using AuditSystem.Application.Interfaces;
using AuditSystem.Domain.Entities;
using AuditSystem.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AuditSystem.Infrastructure.Services
{
    public class UserService : GlobalRepository<User>, IUserService
    {
        public UserService(AuditSystemDbContext context) : base(context)
        {
        }
    }
}
