using AutoMapper;
using dl.api.DTOs.User;
using dl.api.Models;
using dl.api.Services.Interfaces;
using dl.api.Services.Interfaces.Repository;
using System.Security.Cryptography;
using System.Text;

namespace dl.api.Services.Implementation
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, ITokenService tokenService, IMapper mapper)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _mapper = mapper;
        }

        public async Task<UserDto> RegisterUserAsync(UserRegisterDto dto, string role = "Author")
        {
            if (await _userRepository.GetUserByEmailAsync(dto.Email) != null)
            {
                return null; 
            }

            var user = _mapper.Map<User>(dto);

            user.PasswordHash = HashPassword(dto.Password);
            user.Role = role; 
            user.CreatedAt = DateTime.UtcNow;

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return _mapper.Map<UserDto>(user);
        }

        public async Task<AuthResultDto> LoginUserAsync(UserLoginDto dto)
        {
            var user = await _userRepository.GetUserByEmailAsync(dto.Email);

            if (user == null || !VerifyPassword(dto.Password, user.PasswordHash))
            {
                return null; 
            }

            var token = _tokenService.GenerateToken(user);
            var userDto = _mapper.Map<UserDto>(user);

            return new AuthResultDto { Token = token, User = userDto };
        }


        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private bool VerifyPassword(string password, string hash)
        {
            var inputHash = HashPassword(password);
            return inputHash.Equals(hash);
        }
    }
}
