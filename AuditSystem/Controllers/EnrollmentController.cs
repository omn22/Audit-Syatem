using AuditSystem.Application.Commands.Enrolls;
using AuditSystem.Application.Commands.Users;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EnrollmentController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]
        public async Task<IActionResult> Enroll(EnrollCommand command)
        {
            var enrollmentId = await _mediator.Send(command);
           
            return Ok(new { enrollmentid = enrollmentId });
        }
    }
}
