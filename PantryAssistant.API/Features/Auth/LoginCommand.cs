using MediatR;
using Microsoft.AspNetCore.Identity;
using PantryAssistant.API.DTOs.Auth;
using PantryAssistant.Infrastructure.Data;

namespace PantryAssistant.API.Features.Auth
{
    public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;

    public class LoginHandler : IRequestHandler<LoginCommand, AuthResponse>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;

        public LoginHandler(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
                throw new Exception("Invalid email or password.");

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