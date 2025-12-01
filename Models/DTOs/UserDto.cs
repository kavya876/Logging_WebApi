namespace Models.DTOs
{
    public class Login
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class Register
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
    public class UpdateUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
    public class UserDto
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}

