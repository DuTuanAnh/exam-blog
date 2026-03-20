using System.Security.Claims;

namespace ExamBlog.Api.Services
{
    public interface ITokenService
    {
        string GenerateAccessToken(IEnumerable<Claim> claims);

        string GenerateRefreshToken();
        
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
