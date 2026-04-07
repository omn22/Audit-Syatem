using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditSystem.Application.Commands.Courses
{
   public record CreateCourseCommand(string Title): IRequest<int>;
}
