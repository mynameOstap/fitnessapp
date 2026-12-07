using System.ComponentModel.DataAnnotations;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Contracts;

public record RegisterRequest(
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Password,
    [Required, StringLength(100, MinimumLength = 2)] string Name);

public record LoginRequest(
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(100)] string Password);

public record AuthResponse(string Token, DateTime ExpiresAt, int UserId, string Name, UserRole Role);
