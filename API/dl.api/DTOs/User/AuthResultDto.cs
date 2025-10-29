namespace dl.api.DTOs.User
{
    public class AuthResultDto
    {
        public string Token { get; set; }
        public UserDto User { get; set; }
        public bool Success { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
