using FitnessApp.Api.Contracts;
using FitnessApp.Api.Models;

namespace FitnessApp.Api.Services;

public interface ITokenService
{
    AuthResponse CreateToken(User user);
}
