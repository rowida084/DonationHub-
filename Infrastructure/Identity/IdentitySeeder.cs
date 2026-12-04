using Application.Features;
using Application.Options;
using Domain.Constatnts;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security;
using System.Text;


namespace Infrastructure.Identity
{
    public class IdentitySeeder
    {
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOptions<SeedAdminOptions> _seedAdminOptions;
        private readonly TimeProvider _timeProvider;
        private readonly AppDbContext _context;
        private readonly IOptions<SeedDevelopmentUsersOptions> _seedDevelopmentUsersOption;

        public IdentitySeeder(RoleManager<IdentityRole<Guid>> roleManager
            ,UserManager<ApplicationUser> userManager
            ,IOptions<SeedAdminOptions> seedAdminOptions
            ,TimeProvider timeProvider,AppDbContext context
            ,IOptions<SeedDevelopmentUsersOptions> seedDevelopmentUsersOption)
        {
            this._roleManager = roleManager;
            this._userManager = userManager;
            this._seedAdminOptions = seedAdminOptions;
            this._timeProvider = timeProvider;
            this._context = context;
            this._seedDevelopmentUsersOption = seedDevelopmentUsersOption;
        }

        public async Task SeedRolesAsync()
        {
            string[] roles =
             {
                ApplicationRoles.Admin,
                ApplicationRoles.CampaignManager,
                ApplicationRoles.Donor
            };

            foreach(string role in roles)
            {
                if(! await _roleManager.RoleExistsAsync(role))
                {
                    var identityRole = new IdentityRole<Guid>(role);

                    IdentityResult result = await _roleManager.CreateAsync(identityRole);

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Failed to create role '{role}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }
            }
        }

        public async Task SeedAdminAsync()
        {
            SeedAdminOptions options = _seedAdminOptions.Value;

         
            var admin = await _userManager.FindByEmailAsync(options.Email);

            if (admin == null)
            {
                admin = ApplicationUser.Create(
                    email: options.Email,
                    fullName: options.FullName,
                    userName: options.Email,
                    createdAt: _timeProvider.GetUtcNow().UtcDateTime
                );
               
                var result = await _userManager.CreateAsync(admin, options.Password);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join(", ", result.Errors.Select(e => e.Description))
                    );
                }
            }

            if (!await _userManager.IsInRoleAsync(admin, ApplicationRoles.Admin))
            {
                var roleResult = await _userManager.AddToRoleAsync(admin, ApplicationRoles.Admin);

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join(", ", roleResult.Errors.Select(e => e.Description))
                    );
                }
            }
        }

        public async Task SeedCategoriesAsync()
        {
            DateTime now = _timeProvider.GetUtcNow().UtcDateTime;

            var categoriesToAdd = new List<Category>();

            bool educationExists = await _context.Categories
                .AnyAsync(c => c.NameEn == "Education");

            if (!educationExists)
            {
                categoriesToAdd.Add(Category.Create(
                    "تعليم",
                    "Education",
                    "دعم فرص التعليم وتوفير المستلزمات التعليمية",
                    "Supporting education opportunities and providing educational supplies",
                    now));
            }

            bool healthcareExists = await _context.Categories
                .AnyAsync(c => c.NameEn == "Healthcare");

            if (!healthcareExists)
            {
                categoriesToAdd.Add(Category.Create(
                    "رعاية صحية",
                    "Healthcare",
                    "توفير الرعاية الصحية والأدوية والعلاج للمحتاجين",
                    "Providing healthcare, medicine, and treatment for people in need",
                    now));
            }

            bool foodExists = await _context.Categories
                .AnyAsync(c => c.NameEn == "Food");

            if (!foodExists)
            {
                categoriesToAdd.Add(Category.Create(
                    "طعام",
                    "Food",
                    "توفير الغذاء والوجبات الأساسية للأسر المحتاجة",
                    "Providing food and essential meals for families in need",
                    now));
            }

            bool housingExists = await _context.Categories
                .AnyAsync(c => c.NameEn == "Housing");

            if (!housingExists)
            {
                categoriesToAdd.Add(Category.Create(
                    "سكن",
                    "Housing",
                    "المساعدة في توفير سكن آمن ومناسب للأسر المحتاجة",
                    "Helping families in need access safe and suitable housing",
                    now));
            }

            bool clothingExists = await _context.Categories
                .AnyAsync(c => c.NameEn == "Clothing");

            if (!clothingExists)
            {
                categoriesToAdd.Add(Category.Create(
                    "ملابس",
                    "Clothing",
                    "توفير الملابس الأساسية للأفراد والأسر المحتاجة",
                    "Providing essential clothing for individuals and families in need",
                    now));
            }

            if (categoriesToAdd.Count > 0)
            {
                _context.Categories.AddRange(categoriesToAdd);

                int affectedRows = await _context.SaveChangesAsync();

                if (affectedRows != categoriesToAdd.Count)
                {
                    throw new InvalidOperationException(
                        "Failed to seed all categories.");
                }
            }
        }


        private async Task SeedUserAsync(SeedUserOptions userOptions, string role)
        {
            var user = await _userManager.FindByEmailAsync(userOptions.Email);

            if (user == null)
            {
                user = ApplicationUser.Create(
                    email: userOptions.Email,
                    userName: userOptions.Email,
                    fullName: userOptions.FullName,
                    createdAt: _timeProvider.GetUtcNow().UtcDateTime);

                IdentityResult createUserResult =
                    await _userManager.CreateAsync(user, userOptions.Password);

                if (!createUserResult.Succeeded)
                {
                    string errors = string.Join(", ",
                        createUserResult.Errors.Select(e => $"{e.Code}: {e.Description}"));

                    throw new InvalidOperationException(
                        $"Failed to create development user with email '{userOptions.Email}'. Errors: {errors}");
                }

                IdentityResult addingRoleResult =
                    await _userManager.AddToRoleAsync(user, role);

                if (!addingRoleResult.Succeeded)
                {
                    string roleErrors = string.Join(", ",
                        addingRoleResult.Errors.Select(e => $"{e.Code}: {e.Description}"));

                    IdentityResult deleteResult = await _userManager.DeleteAsync(user);

                    if (!deleteResult.Succeeded)
                    {
                        string deleteErrors = string.Join(", ",
                            deleteResult.Errors.Select(e => $"{e.Code}: {e.Description}"));

                        throw new InvalidOperationException(
                            $"Failed to assign role '{role}' to user '{userOptions.Email}'. " +
                            $"Rollback also failed. Role errors: {roleErrors}. Delete errors: {deleteErrors}");
                    }

                    throw new InvalidOperationException(
                        $"Failed to assign role '{role}' to user '{userOptions.Email}'. " +
                        $"The created user was deleted. Errors: {roleErrors}");
                }
            }
            else
            {
                bool isInRole = await _userManager.IsInRoleAsync(user, role);

                if (!isInRole)
                {
                    IdentityResult addRoleResult =
                        await _userManager.AddToRoleAsync(user, role);

                    if (!addRoleResult.Succeeded)
                    {
                        string errors = string.Join(", ",
                            addRoleResult.Errors.Select(e => $"{e.Code}: {e.Description}"));

                        throw new InvalidOperationException(
                            $"Failed to assign role '{role}' to existing user '{userOptions.Email}'. Errors: {errors}");
                    }
                }
            }
        }

        public async Task SeedDevelopmentUsersAsync()
        {
            var donorOption = _seedDevelopmentUsersOption.Value.Donor;
            await SeedUserAsync(donorOption, ApplicationRoles.Donor);

            var managerOption = _seedDevelopmentUsersOption.Value.CampaignManager;
           await SeedUserAsync(managerOption, ApplicationRoles.CampaignManager);
            
        }

    }

    }

