using Application.Abstractions;
using Application.Abstractions.Services;
using Application.Common;
using Application.Features.Auth.DTOs;
using Application.Options;
using Domain.Constatnts;
using Domain.Entities;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Services
{
    public class AdminService : IAdminService
    {
  
        private readonly TimeProvider _timeProvider;
        private readonly ILogger<AdminService> _logger;
      
        private readonly UserManager<ApplicationUser> _userManager;
      

        public AdminService( TimeProvider timeProvider, ILogger<AdminService> logger, UserManager<ApplicationUser> userManager)
        {
            _timeProvider = timeProvider;
            _logger = logger;
            _userManager = userManager;
        }

        public async Task<Result> CreateStaffAsync(CreateStaffRequest request, CancellationToken ct)
        {
            if (request is null)
            {
                _logger.LogWarning("Staff creation failed because the request is null.");
                return Result.Failed(new Error("Auth.InvalidRequest","The staff request is invalid.",
                 ErrorType.Validation));
            }
            request.Role = request.Role?.Trim();

            if (!string.Equals(request.Role, ApplicationRoles.Donor, StringComparison.OrdinalIgnoreCase) &&
          !string.Equals(request.Role, ApplicationRoles.CampaignManager, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Staff creation rejected because the requested role is not allowed. Role: {Role}", request.Role);
                return Result.Failed(new Error("Auth.InvalidStaffRole","The requested staff role is not allowed.",
                    ErrorType.Validation));
            }

            if ((string.IsNullOrWhiteSpace(request.FullName)) || (string.IsNullOrWhiteSpace(request.Email)) || (string.IsNullOrWhiteSpace(request.Password)))
            {
                _logger.LogWarning("Staff creation failed because required fields are missing.");
                return Result.Failed(new Error("Auth.InvalidRequest", "The staff request is invalid.",
                 ErrorType.Validation));
            }
            request.PreferredLanguage ??= "en";
            request.PreferredLanguage = request.PreferredLanguage.ToLowerInvariant();
            if (request.PreferredLanguage != "en" && request.PreferredLanguage != "ar")
            {
                _logger.LogWarning("Staff creation rejected because the preferred language is invalid. Language: {Language}", request.PreferredLanguage);
                return Result.Failed(new Error("Auth.InvalidPreferredLanguage","The preferred language must be either English or Arabic.",
                ErrorType.Validation));
            }
            ApplicationUser? userIsExist = await _userManager.FindByEmailAsync(request.Email);
            if (userIsExist != null)
            {
                _logger.LogWarning("Staff creation failed because the email already exists. Email: {Email}", request.Email);
                return Result.Failed(new Error("Auth.EmailAlreadyExists","An account with this email already exists.",
         ErrorType.Conflict));
            }

            ApplicationUser newStaffUser = ApplicationUser.Create(request.Email, request.Email
                , request.FullName, _timeProvider.GetUtcNow().UtcDateTime, request.PreferredLanguage);

            IdentityResult result = await _userManager.CreateAsync(newStaffUser, request.Password);
            if (!result.Succeeded)
            {
                string[] errorCodes = result.Errors.Select(e => e.Code).ToArray();

                if (errorCodes.Any(code =>
                    code.StartsWith("Password", StringComparison.OrdinalIgnoreCase)))
                {
                    _logger.LogWarning(
                        "Staff creation failed due to password validation. Email: {Email}. Errors: {Errors}",
                        request.Email, string.Join(", ", errorCodes));

                    return Result.Failed(new Error("Auth.WeakPassword","The password does not meet the required security criteria.",
                     ErrorType.Validation));
                }

                if (errorCodes.Contains("InvalidEmail"))
                {
                    _logger.LogWarning(
                        "Staff creation failed due to invalid email. Email: {Email}",
                        request.Email);

                    return Result.Failed(new Error("Auth.InvalidEmail","The email address is invalid.",
                     ErrorType.Validation));
                }

                if (errorCodes.Contains("DuplicateUserName") ||errorCodes.Contains("DuplicateEmail"))
                {
                    _logger.LogWarning(
                        "Staff creation failed because the email already exists. Email: {Email}",
                        request.Email);
                    return Result.Failed(new Error("Auth.EmailAlreadyExists","An account with this email already exists.",
                        ErrorType.Conflict));
                }

                _logger.LogWarning(
                    "Staff creation failed due to Identity validation. Email: {Email}. Errors: {Errors}",
                    request.Email, string.Join(", ", errorCodes));

                return Result.Failed(new Error("Auth.StaffCreationFailed","An unexpected error occurred while creating the staff account.",
                    ErrorType.Failure));
            }

            IdentityResult addingResult = await _userManager.AddToRoleAsync(newStaffUser, request.Role);
            if (!addingResult.Succeeded)
            {
                _logger.LogError("Failed to assign role {Role} to staff user {UserId}. Errors: {Errors}", request.Role, newStaffUser.Id,
                 string.Join(", ", addingResult.Errors.Select(e => e.Code)));

                IdentityResult deleteResult = await _userManager.DeleteAsync(newStaffUser);

                if (!deleteResult.Succeeded)
                {
                    _logger.LogError("Failed to rollback staff creation. UserId: {UserId}. Errors: {Errors}", newStaffUser.Id,
                    string.Join(", ", deleteResult.Errors.Select(e => e.Code)));
                }
                return Result.Failed(new Error("Auth.RoleAssignmentFailed", "The staff account was created, but assigning the requested role failed.",
                ErrorType.Failure));
            }

            return Result.Succeeded();
        }
    }
}
