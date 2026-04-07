using AuditSystem.Application.Commands.Users;
using AuditSystem.Application.Interfaces;
using AuditSystem.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditSystem.Application.Commands.Courses
{
    public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, int>
    {
        public  readonly ICourseService _courseService;
        public CreateCourseCommandHandler(ICourseService courseService)
        {
            _courseService = courseService;
        }

        public async Task<int> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
        {
            var course = new Course
            {
                Title = request.Title,
            };
            await _courseService.AddAsync(course);
            await _courseService.SaveChangesAsync(cancellationToken);
            return course.Id;
        }
    }
}
