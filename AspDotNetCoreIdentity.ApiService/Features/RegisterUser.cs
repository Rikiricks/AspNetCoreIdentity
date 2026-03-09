
using AspDotNetCoreIdentity.ApiService.Data;
using Microsoft.AspNetCore.Identity;

namespace AspDotNetCoreIdentity.ApiService.Features
{
    public static class RegisterUser
    {
        public record Request(string Email, string Password, string Initials, bool EnableNotification = false);

        public static void MapEndpoints(IEndpointRouteBuilder app)
        {
            app.MapPost("/register", async (Request request, AppDbContext dbContext,
                                                UserManager<ApplicationUser> userManager) =>
            {
                using var transaction = await dbContext.Database.BeginTransactionAsync();

                var user = new ApplicationUser
                {
                    UserName = request.Email,
                    Email = request.Email,
                    Initials = request.Initials,
                    EnableNotification = request.EnableNotification
                };
                IdentityResult result = await userManager.CreateAsync(user, request.Password);
                if (!result.Succeeded)
                {                
                    return Results.BadRequest(result.Errors);
                }

                IdentityResult roleResult = await userManager.AddToRoleAsync(user, Roles.Member);
                if (!roleResult.Succeeded)
                {
                    return Results.BadRequest(roleResult.Errors);
                }

                await transaction.CommitAsync();
                return Results.Ok(user);
            });
        }
    }
}
