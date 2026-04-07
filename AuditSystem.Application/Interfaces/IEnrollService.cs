using AuditSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditSystem.Application.Interfaces
{
    public interface IEnrollService:IGlobalRepository<Enrollment>
    {
    }
}
