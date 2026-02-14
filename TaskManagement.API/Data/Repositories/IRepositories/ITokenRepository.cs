using Microsoft.AspNetCore.Identity;

namespace TaskManagement.API.Data.Repositories.IRepositories
{
    public interface ITokenRepository
    {
        string CreateJwtToken(IdentityUser user, List<string> roles);
    }
}
