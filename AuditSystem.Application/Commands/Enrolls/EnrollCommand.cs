using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditSystem.Application.Commands.Enrolls
{
    public record EnrollCommand(int UserId, int CourseId):IRequest<int>;
}
