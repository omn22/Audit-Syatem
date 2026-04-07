using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditSystem.Application.Events
{
    public record EnrollmentCreatedEvent(int UserId, string CourseId);
}
