using AutoMapper;
using DataAccess.Entities;
using Interfaces.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Models.Constants;
using Models.DTOs;

namespace Services
{
    public class AuthService : IAuthService
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;
        private readonly ILogger<AuthService> _logger;
        public AuthService(ILogger<AuthService> logger, IMapper mapper, SignInManager<User> signInManager, UserManager<User> userManager, RoleManager<IdentityRole> roleManager, ITokenService tokenService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
            _tokenService = tokenService;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<Result<string>> LoginAsync(Login loginDto)
        {
            _logger.LogInformation("Login attempt for email: {Email}", loginDto.Email);
            try
            {
                var userExist = await _userManager.FindByEmailAsync(loginDto.Email);
                if (userExist == null) return Result<string>.FailureResult(ErrorConstants.UserNotFound);
                var result = await _signInManager.PasswordSignInAsync(userExist, loginDto.Password, false, false);
                if (!result.Succeeded)
                {
                    _logger.LogWarning("Login failed. User not found: {Email}", loginDto.Email);
                    return Result<string>.FailureResult(ErrorConstants.InvalidCredentials);
                }
                _logger.LogDebug("User found and password valid. Fetching roles for: {Email}", loginDto.Email);
                var roles = await _userManager.GetRolesAsync(userExist);
                var role = roles.FirstOrDefault() ?? "User";
                var token = _tokenService.GenerateToken(userExist.UserName, role);
                _logger.LogInformation("User logged in successfully: {Email}", loginDto.Email);
                return Result<string>.SuccessResult(token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during login for {Email}", loginDto.Email);
                return new Result<string> { Success = false, Message = ex.Message };
            }
        }
        public async Task<Result<string>> RegisterAsync(Register registerDto)
        {
            _logger.LogInformation("Registration request received for {Email}", registerDto.Email);
            _logger.LogDebug("Register DTO received: {@Register}", registerDto);
            try
            {
                var userExist = await _userManager.FindByEmailAsync(registerDto.Email);
                if (userExist != null)
                {
                    _logger.LogWarning("Registration failed. User already exists: {Email}", registerDto.Email);
                    return Result<string>.FailureResult("User Already Exist");
                }

                var newUser = new User
                {
                    FirstName = registerDto.FirstName,
                    LastName = registerDto.LastName,
                    Email = registerDto.Email,
                    UserName = registerDto.FirstName + "_" + registerDto.LastName
                };

                // CHECK OR CREATE ROLE
                if (!await _roleManager.RoleExistsAsync(registerDto.Role))
                {
                    _logger.LogInformation("Role does not exist. Creating role: {Role}", registerDto.Role);
                    await _roleManager.CreateAsync(new IdentityRole(registerDto.Role));
                }

                var result = await _userManager.CreateAsync(newUser, registerDto.Password);

                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogError("Registration failed for {Email}. Errors: {Errors}", registerDto.Email, errors);
                    return Result<string>.FailureResult($"{ErrorConstants.RegistrationFailed}:{errors}");
                }

                // ASSIGN ROLE
                await _userManager.AddToRoleAsync(newUser, registerDto.Role);
                _logger.LogInformation("Registration request received for {Email}", registerDto.Email);
                return Result<string>.SuccessResult("Registered successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during registration for {Email}", registerDto.Email);
                return Result<string>.FailureResult(ErrorConstants.InternalServerError);
            }
        }

        public async Task<Result> SignOut(string userId)
        {
            _logger.LogInformation("Signout request for userId: {UserId}", userId);
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("SignOut failed. User not found: {UserId}", userId);
                    return new Result { Success = false, Message = ErrorConstants.UserNotFound };
                }
                await _signInManager.SignOutAsync();
                _logger.LogInformation("User signed out successfully: {UserId}", userId);
                return new Result { Success = true, Message = "Signed out successfully" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during signout: {UserId}", userId);
                return new Result { Success = false, Message = ErrorConstants.InternalServerError };
            }
        }
    }

}
