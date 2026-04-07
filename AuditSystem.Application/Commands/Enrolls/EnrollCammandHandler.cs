using AuditSystem.Application.Events;
using AuditSystem.Application.Interfaces;
using AuditSystem.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditSystem.Application.Commands.Enrolls
{
    public class EnrollCammandHandler : IRequestHandler<EnrollCommand, int>
    {
        public readonly IEnrollService _enrollService;
        private readonly IEventDispatcher _eventDispatcher;
        public EnrollCammandHandler(IEnrollService enrollService, IEventDispatcher eventDispatcher)
        {
            _enrollService = enrollService;
            _eventDispatcher = eventDispatcher;
        }
        public async Task<int> Handle(EnrollCommand request, CancellationToken cancellationToken)
        {
            var enrollment = new Enrollment
            {
                UserId = request.UserId,
                CourseId = request.CourseId,
                EnrolledAt = DateTime.UtcNow
            };
            await _enrollService.AddAsync(enrollment);
            await _enrollService.SaveChangesAsync();
            await _eventDispatcher.Dispatch(new EnrollmentCreatedEvent(
                  request.UserId,
                  request.CourseId.ToString()
            ));
            return enrollment.Id;
        }
    }
}
