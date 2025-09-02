using AutoMapper;
using Azure.Core;
using DotNetAuth.Domain.Contracts;
using DotNetAuth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;

namespace DotNetAuth.Services
{
    public class UserServiceImplement : IUserService
    {
        private readonly ITokenServices _tokenServices;
        private readonly  ICurrentUserServices _currentUserServices;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        private readonly ILogger<UserServiceImplement> _logger;

        public UserServiceImplement(ITokenServices tokenServices, ICurrentUserServices currentUserServices, 
            UserManager<ApplicationUser> userManager, IMapper mapper,
            ILogger<UserServiceImplement> logger)
        {
            _tokenServices = tokenServices;
            _currentUserServices = currentUserServices;
            _userManager = userManager;
            _mapper = mapper;
            _logger = logger;
        }
       
        //A method to register a new user.
        public async Task<UserResponse> RegisterAsync(UserRegistestrationRequest request)
        {
            _logger.LogInformation("Register User");
            var ExistingUser = await _userManager.FindByEmailAsync(request.Email);
            if (ExistingUser != null)
            {
                _logger.LogError("Email already exists");
                throw new Exception("Email already exists");
            }
            var newUser = _mapper.Map<ApplicationUser>(request);

            //Generate a unique USername
            newUser.UserName = GenerateUserName(request.FirstName, request.LastName);
            var result = await _userManager.CreateAsync(newUser, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("User creation failed: {Errors}", errors);
                throw new Exception($"User creation failed: {errors}");
            }
            _logger.LogInformation("User Created Succesfully");
            await _tokenServices.GenerateToken(newUser);
            return _mapper.Map<UserResponse>(newUser);
        }
        

                //This method creates a unique username by concatinating the FirstName and the lastname
               
        private string GenerateUserName(string FirstName, string LastName)
        {
            var baseUserName = $"{FirstName}.{LastName}".ToLower();

            //check if username exists
            var userName = baseUserName;
            var count = 1;
            while (_userManager.Users.Any(u => u.UserName == userName))
            {
                userName = $"{baseUserName}{count}";
                count++;
            }
            return userName;
        }

        //A method to login user.
        public async Task<UserResponse> LoginAsync(UserLoginRequest request)
        {
            if(request == null)
            {
                _logger.LogError("Login Request is null");
                throw new ArgumentNullException(nameof(request));

            }
            
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password)) 
            {
                _logger.LogError("Invalid email or password");
                throw new Exception("Invalid email or password");

            }

            //Generate Access Token
            var token = await _tokenServices.GenerateToken(user);

            //Generate Refresh Token
            var Refreshtoken = _tokenServices.GenerateRefreshToken();

            //Hash the frefresh token and store it in a database or override existing refresh token
            using var sha256 = SHA256.Create();
            var refreshTokenHash = sha256.ComputeHash(Encoding.UTF8.GetBytes(Refreshtoken));
            user.RefreshToken = Convert.ToBase64String(refreshTokenHash);
            user.RefreshTokenExpiryTime = DateTime.Now.AddDays(2);

            //Update user information in database
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(",", result.Errors.Select(e => e.Description));
                _logger.LogError("Failed to update users: {errors}", errors);
                throw new Exception(errors);

            }
            var userResponse = _mapper.Map <ApplicationUser, UserResponse > (user);
            userResponse.AcessToken = token;
            userResponse.RefreshToken = Refreshtoken;


            return userResponse;
        }

        //Get User by id.
        public async Task<UserResponse> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("Get user by Id");
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                _logger.LogError("User not found");
                throw new Exception("User not found");
            }
            _logger.LogInformation("User Found");
            return _mapper.Map<UserResponse > (user);

        }
        //Get Current User.
        public async Task<CurrentUserResponse> GetCurrentUserAsync()
        {
            var user = await _userManager.FindByIdAsync(_currentUserServices.GetUserID());
            if (user == null)
            {
                _logger.LogError("User not found");
                throw new Exception("User not found");  
            }
            return _mapper.Map<CurrentUserResponse>(user);
        }

        public async Task<CurrentUserResponse> RefreshTokenAsync(RefressTokenRequest  request)
        {
            _logger.LogInformation("Refresh Token");

            //Hash the incoming refresh token and compare it with the one stored in the database
            using var sha256 = SHA256.Create(); 
            var refreshTokenHash = sha256.ComputeHash(Encoding.UTF8.GetBytes    
                (request.RefreshToken));
            var HashedRefreshToken = Convert.ToBase64String(refreshTokenHash);

            //Find the user based on the refresh token
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == HashedRefreshToken);
            if(user == null)
            {
                _logger.LogError("Invalid Refresh Token");
                throw new Exception("Invalid Refresh token");
            }

            //Validating the user token expiry time.
            if(user.RefreshTokenExpiryTime  < DateTime.Now)
            {
                _logger.LogWarning("Refreshed token expired for User ID: {UserId}", user.Id);
                throw new Exception("Refreshed token expired");
            }

            //Generate a new access token
            var newAccessToken = await _tokenServices.GenerateToken(user);
            _logger.LogInformation("Access token generated succesfully");
            var currentUserResponse = _mapper.Map<CurrentUserResponse>(user);
            currentUserResponse.AcessToken = newAccessToken;
            return currentUserResponse;
        }

        public async Task<RevokeRefreshTokenRespond> RevokeRefreshToken(RefressTokenRequest refreshTokeneRemoveRequest)
        {
            _logger.LogInformation("Revoking refresh token");
            try
            {
                using var sha256 = SHA256.Create();
                var refreshTokenHash = sha256.ComputeHash(Encoding.UTF8.GetBytes
                    (refreshTokeneRemoveRequest.RefreshToken));
                var HashedRefreshToken = Convert.ToBase64String(refreshTokenHash);

                //Find the user based on the refresh token.
                var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == HashedRefreshToken); 
                if(user == null)
                {
                    _logger.LogError("Invalid Refresh Token");
                    throw new Exception("Invalid Refresh Token");
                }

                //validate refresh token expiry time.
                if(user.RefreshTokenExpiryTime < DateTime.Now)
                {
                    _logger.LogWarning("Refresh token expired for User Id: {UserId}", user.Id);
                    throw new Exception("Refresh token expired");
                }

                //remove the refresh token.
                user.RefreshToken = null;
                user.RefreshTokenExpiryTime = DateTime.Now;

                //Update user information in the database
                var result =await _userManager.UpdateAsync(user);
                if(!result.Succeeded)
                {
                    _logger.LogError("Failed to updaate user");
                    return new RevokeRefreshTokenRespond
                    {
                        Message = "Failed to revoke refresh token"
                    };                  
                }
                _logger.LogInformation("Refresh token revoked succesfully");
                return new RevokeRefreshTokenRespond
                {
                    Message = "Refresh token revoked succesfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to revoke refresh token: {ex}", ex.Message);
                throw new Exception("Failed to revoke refresh token");

            }
        }

        public async Task<UserResponse> UpdateAsync(Guid id, UpdateUserRequest request)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                _logger.LogInformation("User not found");
                throw new Exception("User not found");
            }
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Email = request.Email;
            user.Gender = request.Gender;

            await _userManager.UpdateAsync(user);
            return _mapper.Map<UserResponse>(user);
        }
        public async Task DeleteAsync(Guid id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                _logger.LogError("User not found");
                throw new Exception("User not found");
            }
            await _userManager.DeleteAsync(user);
        }

    }
}
