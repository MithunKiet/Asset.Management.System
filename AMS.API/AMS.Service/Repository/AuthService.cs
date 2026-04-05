using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.AuthDto;
using AMS.Model.Entities;
using AMS.Model.Entities.IdentityTables;
using AMS.Model.Exceptions;
using AMS.Model.Response;
using AMS.Model.Settings;
using AMS.Service.Helper;
using AMS.Service.IRepository;
using MailKit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Repository
{
    public class AuthService(IOptions<MailSettings> mailSettings, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
        ITokenService tokenService, ApplicationDbContext context, IMailNotifyService mailService, IAppSettingService appSettings,
        UtilityService utilityService, ILogger<AuthService> logger) : IAuthService
    {
        private readonly UserManager<AppUser> _userManager = userManager;
        private readonly SignInManager<AppUser> _signInManager = signInManager;
        private readonly ITokenService _tokenService = tokenService;
        private readonly ApplicationDbContext _context = context;
        private readonly UtilityService _utilityService = utilityService;
        private readonly ILogger<AuthService> _logger = logger;
        public MailSettings _mailSettings { get; } = mailSettings.Value;
        private readonly IMailNotifyService _mailService = mailService;
        private readonly IAppSettingService _appSettings = appSettings;


        /// <summary>
        /// Authenticates a user with username and password, issues access token.
        /// </summary>
        public async Task<Response<LoginResponseDto>> AuthenticateAsync(LoginRequestDto request)
        {
            // Find user by username
            var user = await _userManager.FindByNameAsync(request.UserName)
                ?? throw new ApiException($"No accounts registered with {request.UserName}.");

            // Check if user is active
            if (!user.IsActive)
            {
                throw new ApiException("You are not authorized to access the portal. Please contact your administrator.");
            }

            // Check password
            var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
            if (!signInResult.Succeeded)
            {
                throw new ApiException(
                        "Login failed.\n" +
                        "Please ensure that:\n" +
                        "• Your email is correct\n" +
                        "• Your password is correct (Caps Lock is off)\n" +
                        "• No extra spaces are entered\n" +
                        "If you forgot your password, use 'Forgot Password'.\n\n" +

                        "लॉगिन असफल।\n" +
                        "कृपया सुनिश्चित करें कि:\n" +
                        "• आपका ईमेल सही है\n" +
                        "• पासवर्ड सही है (Caps Lock बंद रखें)\n" +
                        "• कोई extra space नहीं है\n" +
                        "यदि पासवर्ड याद नहीं है, तो 'Forgot Password' का उपयोग करें।"
                    );
            }

            // Check email confirmation
            if (!user.EmailConfirmed)
            {
                throw new ApiException($"Account not confirmed for '{request.UserName}'.");
            }

            // Get roles
            var roles = await GetUserRolesAsync(request.UserName);

            // Generate JWT token
            var jwtToken = await _tokenService.CreateToken(user);

            // Record login history
            _context.LoginHistories.Add(new LoginHistory
            {
                UserId = user.Id,
                LoginTime = DateTime.Now
            });
            await _context.SaveChangesAsync();

            // Prepare response
            var response = new LoginResponseDto
            {
                Id = user.Id,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                ProfilePicture = user.ProfilePicture,
                LastActive = user.LastActive,
                JwtToken = jwtToken,
                Roles = roles
            };

            return new Response<LoginResponseDto>(response, true, $"Authenticated {user.UserName}");
        }

        /// <summary>
        /// Authenticates a user and issues access + refresh tokens.
        /// </summary>
        public async Task<Response<AuthResponseDto>> AuthenticateV1Async(LoginRequestDto request)
        {
            // Find user by username
            var user = await _userManager.FindByNameAsync(request.UserName)
                ?? throw new ApiException($"No accounts registered with {request.UserName}.");

            // Check if user is active
            if (!user.IsActive)
            {
                throw new ApiException("You are not authorized to access the portal. Please contact your administrator.");
            }

            // Check password
            var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
            if (!signInResult.Succeeded)
            {
                 
                throw new ApiException(
                        "Login failed.\n" +
                        "Please ensure that:\n" +
                        "• Your email is correct\n" +
                        "• Your password is correct (Caps Lock is off)\n" +
                        "• No extra spaces are entered\n" +
                        "If you forgot your password, use 'Forgot Password'.\n\n" +

                        "लॉगिन असफल।\n" +
                        "कृपया सुनिश्चित करें कि:\n" +
                        "• आपका ईमेल सही है\n" +
                        "• पासवर्ड सही है (Caps Lock बंद रखें)\n" +
                        "• कोई extra space नहीं है\n" +
                        "यदि पासवर्ड याद नहीं है, तो 'Forgot Password' का उपयोग करें।"
                    );
            }

            // Check email confirmation
            if (!user.EmailConfirmed)
            {
                throw new ApiException($"Account not confirmed for '{request.UserName}'.");
            }

            // Get roles
            var roles = await GetUserRolesAsync(request.UserName);
            if (roles.Count == 0)
            {
                throw new ApiException($"No roles have been assigned to user '{request.UserName}'. Please contact the administrator to assign appropriate roles.");
            }
            // Record login history
            _context.LoginHistories.Add(new LoginHistory
            {
                UserId = user.Id,
                LoginTime = DateTime.Now
            });
            await _context.SaveChangesAsync();

            // Generate JWT + refresh token
            var jwtToken = await _tokenService.CreateTokenV1(user);

            user.RefreshToken = jwtToken.RefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            // Prepare response
            var response = new AuthResponseDto
            {
                Id = user.Id,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                ProfilePicture = user.ProfilePicture,
                LastActive = user.LastActive,
                JwtToken = jwtToken,
                Roles = roles
            };

            return new Response<AuthResponseDto>(response, true, $"Authenticated {user.UserName}");
        }

        /// <summary>
        /// Refreshes the JWT access token using a valid refresh token.
        /// </summary>
        /// <param name="refreshToken">The refresh token provided by the client.</param>
        /// <returns>A DTO containing the new access token, refresh token, and expiry time.</returns>
        public async Task<RefreshTokenDto> RefreshTokenAsync(string refreshToken)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(refreshToken))
                return null;

            // Look up user by refresh token
            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken && u.RefreshTokenExpiryTime > DateTime.UtcNow);

            if (user == null)
                return null;

            // Generate new access and refresh tokens
            var tokenResult = await _tokenService.CreateTokenV1(user);

            user.RefreshToken = tokenResult.RefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            return new RefreshTokenDto
            {
                AuthToken = tokenResult.AuthToken,
                RefreshToken = tokenResult.RefreshToken,
                ExpiresIn = DateTime.UtcNow.AddMinutes(15)
            };
        }

        /// <summary>
        /// Gets the profile details of the logged-in user.
        /// </summary>
        public async Task<Response<UserDto>> MeAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return new Response<UserDto>(null, false, $"No user found for ID: {userId}");
            }

            var appSettings = await _appSettings.GetDepartmentSettingValue(
                "MailNotification",
                user.OrganizationId ?? 0,
                user.DepartmentId ?? 0);

            var userDto = new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                EmailConfirmed = user.EmailConfirmed,
                PhoneNumber = user.PhoneNumber,
                PhoneNumberConfirmed = user.PhoneNumberConfirmed,
                IsActive = user.IsActive,
                LastActive = user.LastActive,
                CreatedDate = user.CreatedDate,
                Organization = _context.OrganizationMasters
                    .Where(o => o.Id == user.OrganizationId)
                    .Select(a => a.Name)
                    .FirstOrDefault(),
                Department = _context.DepartmentMasters
                    .Where(d => d.Id == user.DepartmentId)
                    .Select(a => a.Name)
                    .FirstOrDefault(),
                AppSettings = appSettings.Data
            };

            return new Response<UserDto>(userDto, true, $"User found for ID: {userId}");
        }

        public async Task<Response<object>> GetUserWithLatestPasswordByUsernameAsync(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                return new Response<object>(null, false, "Username is required.");
            }

            var user = await _userManager.FindByNameAsync(userName);
            if (user == null)
            {
                return new Response<object>(null, false, $"User not found for username: {userName}");
            }

           
            var encryptedPassword = await _context.UserPasswordHistory
                .Where(x => x.UserId == user.Id)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => x.EncryptPasswordSalt)
                .FirstOrDefaultAsync();

            var response = new
            {
               
                user.UserName,
                user.OfficialEmail,
                Password = encryptedPassword == null
                    ? null
                    : AesEncryption.Decrypt(encryptedPassword)
            };

            return new Response<object>(response, true, "User retrieved successfully.");
        }



        /// <summary>
        /// Retrieves roles assigned to a specific user.
        /// </summary>
        public async Task<List<UserRolesDto>> GetUserRolesAsync(string userName)
        {
            var user = await _userManager.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.UserName == userName);

            if (user == null)
            {
                return new List<UserRolesDto>();
            }

            return user.UserRoles
                .Select(ur => new UserRolesDto
                {
                    Id = ur.Role.Id,
                    Name = ur.Role.Name
                })
                .ToList();
        }

        /// <summary>
        /// Sends an OTP for password reset.
        /// </summary>
        public async Task<Response<string>> SendOTPforForgetPassword(int userId)
        {
            var userDetails = await _utilityService.GetUserByIdAsync(userId.ToString());
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return new Response<string>(null, false, "User not found");
            }

            var otpExpirationTime = DateTime.Now.AddMinutes(10);
            var otp = GetGenerateOTP();

            user.OTP = int.Parse(otp);
            user.OTPExpirationTime = otpExpirationTime;

            _context.Update(user);
            await _context.SaveChangesAsync();

            string emailBody;
            using (var reader = new StreamReader("./EmailTemplates/OTPnotification.html"))
            {
                emailBody = await reader.ReadToEndAsync();
            }

            emailBody = emailBody
                .Replace("[Name]", $"{user.FirstName} {user.LastName}")
                .Replace("[OTP]", otp)
                .Replace("[ExpirationTime]", otpExpirationTime.ToString("dd-MMM-yyyy HH:mm:ss"));

            //bool? sendMailSetting = await _appSettings.GetSettingValueAsync(
            //    "MailNotification",
            //    userDetails.OrganizationId.ToString(),
            //    userDetails.DepartmentId.ToString());

            //if (sendMailSetting == null || !sendMailSetting.Value)
            //{
            _mailService.SendEmailInBackground(new MailRequestDto
            {
                ToEmail = user.Email,
                BodyHtml = emailBody,
                Subject = "Your One-Time Password (OTP)"
            });

            //}

            return new Response<string>(user.Email, true, $"OTP sent to {user.Email}");
        }


        /// <summary>
        /// Generates a 6-digit random OTP.
        /// </summary>
        public string GetGenerateOTP()
        {
            var random = new Random();
            var otp = new StringBuilder();
            for (int i = 0; i < 6; i++)
            {
                otp.Append(random.Next(0, 10));
            }
            return otp.ToString();
        }

        /// <summary>
        /// Resets password for a user using OTP verification.
        /// </summary>
        //public async Task<Response<object>> ResetPasswordAsync(GeneratePasswordDto model)
        //{
        //    var user = await _userManager.FindByEmailAsync(model.UserName);

        //    if (user == null)
        //    {
        //        return new Response<object>(null, false, $"User not found for email: {model.UserName}");
        //    }

        //    if (user.OTP != int.Parse(model.OTP))
        //    {
        //        return new Response<object>(null, false, "Invalid OTP.");
        //    }

        //    if (user.OTPExpirationTime < DateTime.Now)
        //    {
        //        return new Response<object>(null, false, "OTP expired; please regenerate.");
        //    }

        //    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        //    var result = await _userManager.ResetPasswordAsync(user, token, model.Password);

        //    // Add the old password to the history table
        //    var passwordHistory = new UserPasswordHistory
        //    {
        //        UserId = user.Id,
        //        PasswordHash = user.PasswordHash, // Store the old hash before it gets updated
        //        CreatedAt = DateTime.UtcNow
        //    };

        //    await _context.UserPasswordHistory.AddAsync(passwordHistory);
        //    await _context.SaveChangesAsync();


        //    if (result.Succeeded)
        //    {
        //        return new Response<object>(null, true, "Password reset successful.");
        //    }

        //    return new Response<object>(null, false, "Error occurred while resetting the password.");
        //}
        public async Task<Response<object>> ResetPasswordAsync(GeneratePasswordDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.UserName);
            if (user == null)
            {
                return new Response<object>(null, false, $"User not found for email: {model.UserName}");
            }

            if (!int.TryParse(model.OTP, out int enteredOtp) || user.OTP != enteredOtp)
            {
                return new Response<object>(null, false, "Invalid OTP.");
            }

            if (!user.OTPExpirationTime.HasValue || user.OTPExpirationTime < DateTime.UtcNow)
            {
                return new Response<object>(null, false, "OTP expired; please regenerate.");
            }

            var lastThreePasswords = await _context.UserPasswordHistory
                .Where(x => x.UserId == user.Id)
                .OrderByDescending(x => x.CreatedAt)
                .Take(3)
                .Select(x => x.PasswordHash)
                .ToListAsync();

            foreach (var oldHash in lastThreePasswords)
            {
                var verifyResult = _userManager.PasswordHasher
                    .VerifyHashedPassword(user, oldHash, model.Password);

                if (verifyResult == PasswordVerificationResult.Success)
                {
                    return new Response<object>(
                        null,
                        false,
                        "New password must not match your last 3 passwords."
                    );
                }
            }

            // 5️⃣ Reset password using Identity
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, model.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new Response<object>(null, false, errors);
            }

            // 6️⃣ Clear OTP
            user.OTP = null;
            user.OTPExpirationTime = null;
            await _userManager.UpdateAsync(user);

            // 7️⃣ Save password history (IDENTITY HASH ONLY)
            await _context.UserPasswordHistory.AddAsync(new UserPasswordHistory
            {
                UserId = user.Id,
                PasswordHash = user.PasswordHash, 
                EncryptPasswordSalt= AesEncryption.Encrypt(model.Password),
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return new Response<object>(null, true, "Password reset successful.");
        }


        /// <summary>
        /// Changes the password for a logged-in user.
        /// </summary>
        public async Task<Response<string>> ChangePasswordAsync(int userId, ChangePasswordDto changePassword)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());

            var result = await _userManager.ChangePasswordAsync(user, changePassword.OldPassword, changePassword.Password);
            if (result.Succeeded)
            {
                return new Response<string>(null, true, "Password changed successfully");
            }

            throw new ApiException(JsonConvert.SerializeObject(new { ErrorMessage = result.Errors }));
        }

        /// <summary>
        /// Allows admin to reset a user's password without OTP.
        /// </summary>
        public async Task<Response<object>> ResetPasswordByAdminAsync(GeneratePasswordDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.UserName);

            if (user == null)
            {
                return new Response<object>(null, false, $"User not found for email: {model.UserName}");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, model.Password);

            if (result.Succeeded)
            {
                return new Response<object>(null, true, "Password reset successful.");
            }

            return new Response<object>(null, false, "Error occurred while resetting the password.");
        }

        //public async Task<Response<UserDto>> MeAsync(string userId)
        //{
        //    // Find the user by ID
        //    var user = await _userManager.FindByIdAsync(userId);

        //    if (user == null)
        //    {
        //        // Handle case where the user is not found
        //        return new Response<UserDto>(data: null, succeeded: false, message: $"No user found for ID: {userId}");
        //    }
        //    // Fetch department settings
        //    var appSettings = await _appSettings.GetDepartmentSettingValue(
        //        "MailNotification",
        //        user.OrganizationId ?? 0,
        //        user.DepartmentId ?? 0 // Handling nullable int
        //    );
        //    // Map user to a sanitized DTO
        //    var userDto = new UserDto
        //    {
        //        Id = user.Id,
        //        UserName = user.UserName,
        //        FirstName = user.FirstName,
        //        LastName = user.LastName,
        //        Email = user.Email,
        //        EmailConfirmed = user.EmailConfirmed,
        //        PhoneNumber = user.PhoneNumber,
        //        PhoneNumberConfirmed = user.PhoneNumberConfirmed,
        //        IsActive = user.IsActive,
        //        LastActive = user.LastActive,
        //        CreatedDate = user.CreatedDate,
        //        Organization = _context.OrganizationMasters.Where(u => u.Id == user.OrganizationId).Select(a => a.Name).FirstOrDefault(),
        //        Department = _context.DepartmentMasters.Where(u => u.Id == user.DepartmentId).Select(a => a.Name).FirstOrDefault(),
        //        AppSettings = appSettings.Data

        //    };

        //    // Return the sanitized user data
        //    return new Response<UserDto>(data: userDto, succeeded: true, message: $"User found for ID: {userId}");
        //}




        //public async Task<List<UserRolesDto>> GetUserRolesAsync(string username)
        //{
        //    var user = await _userManager.Users
        //        .Include(u => u.UserRoles)
        //        .ThenInclude(ur => ur.Role)
        //        .OrderBy(u => u.UserName)
        //        .FirstOrDefaultAsync(u => u.UserName == username);

        //    if (user == null)
        //    {
        //        // Handle the case where the user is not found
        //        return new List<UserRolesDto>();
        //    }

        //    var userRolesDTO = user.UserRoles
        //        .Select(ur => new UserRolesDto
        //        {
        //            Id = ur.Role.Id,
        //            Name = ur.Role.Name
        //        })
        //        .ToList();

        //    return userRolesDTO;
        //}
        //public async Task<Response<string>> SendOTPforForgetPassword(int userId)
        //{
        //    var userDetails = await utilityService.GetUserByIdAsync(userId.ToString());
        //    var user = await _userManager.Users
        //        .Where(x => x.Id == userId)
        //        .FirstOrDefaultAsync();

        //    if (user != null)
        //    {
        //        var otpExpirationTime = DateTime.Now.AddMinutes(10);
        //        var OTP = Convert.ToInt32(GetGenerateOTP());

        //        user.OTP = OTP;
        //        user.OTPExpirationTime = otpExpirationTime;

        //        _context.Update(user);
        //        _context.SaveChanges();

        //        string body = string.Empty;
        //        using (StreamReader reader = new("./EmailTemplates/OTPnotification.html"))
        //        {
        //            body = reader.ReadToEnd();
        //        }
        //        body = body.Replace("[Name]", user.FirstName + " " + user.LastName);
        //        body = body.Replace("[OTP]", OTP.ToString());
        //        body = body.Replace("[ExpirationTime]", otpExpirationTime.ToString("dd-MMM-yyyy HH:mm:ss"));

        //        bool? sendMail = await _appSettings.GetSettingValueAsync("MailNotification", userDetails.OrganizationId.ToString(), userDetails.DepartmentId.ToString());
        //        if (sendMail == null || !sendMail.Value)
        //        {
        //            await _mailService.SendEmailAsync(new MailRequestDto
        //            {
        //                ToEmail = user.Email,
        //                BodyHtml = body,
        //                Subject = "Your One-Time Password (OTP)",
        //            });
        //        }
        //        return new Response<string>(data: user.Email, true, $"OTP sent to {user.Email}");
        //    }
        //    else
        //    {
        //        return new Response<string>(data: null, false, "User not found");
        //    }

        //}

        //public string GetGenerateOTP()
        //{
        //    Random random = new Random();
        //    int otpLength = 6;
        //    StringBuilder otp = new StringBuilder();
        //    // Generate a random 6-digit OTP
        //    for (int i = 0; i < otpLength; i++)
        //    {
        //        otp.Append(random.Next(0, 10));
        //    }
        //    return otp.ToString();
        //}



        //public async Task<Response<object>> ResetPasswordAsync(GeneratePasswordDto model)
        //{

        //    var user = await _userManager.FindByEmailAsync(model.UserName);

        //    if (user == null)
        //    {
        //        return new Response<object>(data: null, false, $"User not found for email: {model.UserName}");
        //    }

        //    if (user.OTP != int.Parse(model.OTP))
        //    {
        //        return new Response<object>(data: null, false, $"Invalid OTP.");
        //    }

        //    if (user.OTPExpirationTime < DateTime.Now)
        //    {
        //        return new Response<object>(data: null, false, $"OTP expired; please regenerate.");
        //    }

        //    //  var token1 = await _userManager.GenerateTwoFactorTokenAsync(user, TokenOptions.DefaultEmailProvider);

        //    //var providers = _userManager.Options.Tokens.ProviderMap;
        //    //foreach (var provider in providers)
        //    //{
        //    //    Console.WriteLine($"Registered token provider: {provider.Key}");
        //    //}

        //    var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        //    var result = await _userManager.ResetPasswordAsync(user, token, model.Password);



        //    if (result.Succeeded)
        //    {
        //        return new Response<object>(data: null, true, message: $"Password reset successful.");
        //    }
        //    else
        //    {
        //        return new Response<object>(data: null, false, $"Error occurred while resetting the password.");
        //    }

        //}

        //public async Task<Response<string>> ChangePasswordAsync(int userId, ChangePasswordDto changePassword)
        //{
        //    var user = await _userManager.FindByIdAsync(userId.ToString());
        //    var result = await _userManager.ChangePasswordAsync(user, changePassword.OldPassword, changePassword.Password);
        //    if (result.Succeeded)
        //    {
        //        return new Response<string>(data: null, true, message: $"Password changed successfully");
        //    }
        //    else
        //    {
        //        throw new ApiException(JsonConvert.SerializeObject(new { ErrorMessage = result.Errors }));
        //    }
        //}

        //public async Task<Response<object>> ResetPasswordByAdminAsync(GeneratePasswordDto model)
        //{

        //    var user = await _userManager.FindByEmailAsync(model.UserName);

        //    if (user == null)
        //    {
        //        return new Response<object>(data: null, false, $"User not found for email: {model.UserName}");
        //    }



        //    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        //    var result = await _userManager.ResetPasswordAsync(user, token, model.Password);

        //    if (result.Succeeded)
        //    {
        //        return new Response<object>(data: null, true, message: $"Password reset successful.");
        //    }
        //    else
        //    {
        //        return new Response<object>(data: null, false, $"Error occurred while resetting the password.");
        //    }

        //}

    }
}
