namespace DotNetAuth.Domain.Contracts
{
    public class UserRegistestrationRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Gender { get; set; }
        

    }


    public class UserResponse
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? AcessToken { get; set; }
        public string RefreshToken { get; set; }



    }

    public class UserLoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }

    }

    public class CurrentUserResponse
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Gender { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? AcessToken { get; set; }


    }

    public class UpdateUserRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Gender { get; set; }
    }


    //public class RevokeRefressToken 
    //{
    //    public string Token { get; set; }
    //}
    public class RefressTokenRequest
    {
        public string RefreshToken { get; set; }
    }
    public class RevokeRefreshTokenRespond
    {
        public string Message { get; set; }

    }

}
