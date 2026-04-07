using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace AuditSystem.Application.Commands.Users
{
    public record CreateUserCommand(string Name) : IRequest<int>;
}
