using MediatR;
using Microsoft.AspNetCore.Identity;
using PantryAssistant.API.DTOs.Auth;
using PantryAssistant.Infrastructure.Data;

namespace PantryAssistant.API.Features.Auth
{
    public record RegisterCommand(string FullName, string Email, string Password) : IRequest<AuthResponse>;

    public class RegisterHandler : IRequestHandler<RegisterCommand, AuthResponse>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;

        public RegisterHandler(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var user = new ApplicationUser
            {
                FullName = request.FullName,
                Email = request.Email,
                UserName = request.Email
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

            var token = JwtHelper.GenerateToken(user, _configuration);

            return new AuthResponse
            {
                Token = token,
                Email = user.Email!,
                FullName = user.FullName
            };
        }
    }
}