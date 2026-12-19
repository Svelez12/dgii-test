
namespace Application.Abstractions.Authentication;

using Domain.Users;

public interface ITokenProvider
{
    string Create(User user);

    string GenerateRefreshToken();
}
