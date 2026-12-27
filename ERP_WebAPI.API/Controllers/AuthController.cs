using ERP_WebAPI.Application.Abstractions.Identity;
using ERP_WebAPI.Application.DTOs.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERP_WebAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IIdentityService _identityService;
        public AuthController(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        [HttpPost("register-owner")]
        public async Task<ActionResult<AuthResponse>> Register(
            [FromBody] RegisterOwnerRequest request,
            CancellationToken ct
        )
        {
            var result = await _identityService.RegisterOwnerAsync(request,ct);
            return result;
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(
            [FromBody] LoginRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _identityService.LoginAsync(
                request,
                cancellationToken);

            return Ok(response);
        }
    }
}
