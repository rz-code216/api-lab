using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public record UserDto(
        int Id,
        string FirstName,
        string LastName,
        string Email);

    public record UserRegisterDto(
        [Required] string FirstName,
        [Required] string LastName,
        [Required, EmailAddress] string Email,
        [Required] string Password);

    public record UserLoginDto(
        [Required, EmailAddress] string Email,
        [Required] string Password);
}