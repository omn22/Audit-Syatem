using AuditSystem.Application.Interfaces;
using AuditSystem.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace AuditSystem.Application.Commands.Users
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, int>
    {
        public readonly IUserService _UserService;
       
        public CreateUserCommandHandler(IUserService userService)
        { 
            _UserService = userService;
          
        }
        public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                Name = request.Name,
            };
           await _UserService.AddAsync(user);
           await _UserService.SaveChangesAsync();
            return user.Id;
        }
    }
}
