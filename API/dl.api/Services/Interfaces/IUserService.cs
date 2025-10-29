using dl.api.DTOs.User;
using dl.api.Models;
using dl.api.Services.Interfaces.Repository;

namespace dl.api.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> RegisterUserAsync(UserRegisterDto dto, string role = "Author");
        Task<AuthResultDto> LoginUserAsync(UserLoginDto dto);

    }
}
