using DTO.Auth;
using Entities;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;

namespace RegieMaster_API.IdentityCustomExtensions
{
    public static class CustomIdentityApiEndpointRouteBuilderExtensions
    {
        private static readonly EmailAddressAttribute _emailAddressAttribute = new();

        public static IEndpointConventionBuilder MapCustomIdentityApi<TUser>(this IEndpointRouteBuilder endpoints)
            where TUser : class, new()
        {
            ArgumentNullException.ThrowIfNull(endpoints);

            var timeProvider = endpoints.ServiceProvider.GetRequiredService<TimeProvider>();
            var bearerTokenOptions = endpoints.ServiceProvider.GetRequiredService<IOptionsMonitor<BearerTokenOptions>>();
            var emailSender = endpoints.ServiceProvider.GetRequiredService<IEmailSender<TUser>>();
            var linkGenerator = endpoints.ServiceProvider.GetRequiredService<LinkGenerator>();

            string? confirmEmailEndpointName = null;

            var routeGroup = endpoints.MapGroup("/api/v2/auth");

            routeGroup.MapPost("/register", async Task<Results<Ok, ValidationProblem>>
            (
                [FromBody] RegisterDto registration,
                HttpContext context,
                [FromServices] IServiceProvider sp
            ) =>
            {
                var userManager = sp.GetRequiredService<UserManager<TUser>>();

                var userStore = sp.GetRequiredService<IUserStore<TUser>>();
                var emailStore = (IUserEmailStore<TUser>)userStore;

                if (string.IsNullOrEmpty(registration.Email) || !_emailAddressAttribute.IsValid(registration.Email))
                {
                    return CreateValidationProblem(IdentityResult.Failed(userManager.ErrorDescriber.InvalidEmail(registration.Email)));
                }

                var user = new TUser();
                await userStore.SetUserNameAsync(user, registration.Email, CancellationToken.None);
                await emailStore.SetEmailAsync(user, registration.Email, CancellationToken.None);

                // Si TUser a NickName
                if (user is UserEntity mu)
                {
                    mu.NickName = registration.Username;
                }

                var result = await userManager.CreateAsync(user, registration.Password);
                if (!result.Succeeded)
                {
                    return CreateValidationProblem(result);
                }

                // Role par défaut
                await userManager.AddToRoleAsync(user, "USER");

                return TypedResults.Ok();
            });

            routeGroup.MapPost("/login", async Task<Results<Ok<AccessTokenResponse>, EmptyHttpResult, ProblemHttpResult>>
            (
                [FromBody] LoginRequest login,
                [FromQuery] bool? useCookies,
                [FromQuery] bool? useSessionCookies,
                [FromServices] IServiceProvider sp
            ) =>
            {
                var signInManager = sp.GetRequiredService<SignInManager<TUser>>();
                var isPersistent = (useCookies == true) && (useSessionCookies != true);
                signInManager.AuthenticationScheme = (useCookies == true || useSessionCookies == true)
                    ? IdentityConstants.ApplicationScheme
                    : IdentityConstants.BearerScheme;

                var result = await signInManager.PasswordSignInAsync(login.Email, login.Password, isPersistent, lockoutOnFailure: true);

                if (!result.Succeeded)
                {
                    return TypedResults.Problem(result.ToString(), statusCode: StatusCodes.Status401Unauthorized);
                }

                return TypedResults.Empty;
            });

            routeGroup.MapPost("/refresh", async Task<Results<Ok<AccessTokenResponse>, UnauthorizedHttpResult, SignInHttpResult, ChallengeHttpResult>>
            (
                [FromBody] RefreshRequest refreshRequest,
                [FromServices] IServiceProvider sp
            ) =>
            {
                var signInManager = sp.GetRequiredService<SignInManager<TUser>>();
                var refreshTokenProtector = bearerTokenOptions.Get(IdentityConstants.BearerScheme).RefreshTokenProtector;
                var refreshTicket = refreshTokenProtector.Unprotect(refreshRequest.RefreshToken);

                if (refreshTicket?.Properties?.ExpiresUtc is not { } expiresUtc ||
                    timeProvider.GetUtcNow() >= expiresUtc ||
                    await signInManager.ValidateSecurityStampAsync(refreshTicket.Principal) is not TUser user)
                {
                    return TypedResults.Challenge();
                }

                var newPrincipal = await signInManager.CreateUserPrincipalAsync(user);
                return TypedResults.SignIn(newPrincipal, authenticationScheme: IdentityConstants.BearerScheme);
            });
                      
            routeGroup.MapGet("/confirmEmail", async Task<Results<ContentHttpResult, UnauthorizedHttpResult>>
            (
                [FromQuery] string userId,
                [FromQuery] string code,
                [FromQuery] string? changedEmail,
                [FromServices] IServiceProvider sp
            ) =>
            {
                var userManager = sp.GetRequiredService<UserManager<TUser>>();
                var user = await userManager.FindByIdAsync(userId);
                if (user == null) return TypedResults.Unauthorized();

                try
                {
                    code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
                }
                catch
                {
                    return TypedResults.Unauthorized();
                }

                IdentityResult result = string.IsNullOrEmpty(changedEmail)
                    ? await userManager.ConfirmEmailAsync(user, code)
                    : await userManager.ChangeEmailAsync(user, changedEmail, code);

                return result.Succeeded ? TypedResults.Text("Email confirmed") : TypedResults.Unauthorized();
            });

            routeGroup.MapPost("/resendConfirmationEmail", async Task<Ok>
            (
                [FromBody] ResendConfirmationEmailRequest resendRequest,
                HttpContext context,
                [FromServices] IServiceProvider sp
            ) =>
            {
                var userManager = sp.GetRequiredService<UserManager<TUser>>();
                var user = await userManager.FindByEmailAsync(resendRequest.Email);
                if (user != null)
                {
                    // ici on pourrait renvoyer l’email
                }
                return TypedResults.Ok();
            });

            routeGroup.MapPost("/forgotPassword", async Task<Results<Ok, ValidationProblem>>
            (
                [FromBody] ForgotPasswordRequest resetRequest,
                [FromServices] IServiceProvider sp
            ) =>
            {
                var userManager = sp.GetRequiredService<UserManager<TUser>>();
                var user = await userManager.FindByEmailAsync(resetRequest.Email);
                if (user != null && await userManager.IsEmailConfirmedAsync(user))
                {
                    var code = await userManager.GeneratePasswordResetTokenAsync(user);
                    // send code by email
                }
                return TypedResults.Ok();
            });

            routeGroup.MapPost("/resetPassword", async Task<Results<Ok, ValidationProblem>>
            (
                [FromBody] ResetPasswordRequest resetRequest,
                [FromServices] IServiceProvider sp
            ) =>
            {
                var userManager = sp.GetRequiredService<UserManager<TUser>>();
                var user = await userManager.FindByEmailAsync(resetRequest.Email);
                if (user == null || !(await userManager.IsEmailConfirmedAsync(user)))
                {
                    return CreateValidationProblem(IdentityResult.Failed(userManager.ErrorDescriber.InvalidToken()));
                }

                try
                {
                    var code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(resetRequest.ResetCode));
                    var result = await userManager.ResetPasswordAsync(user, code, resetRequest.NewPassword);
                    if (!result.Succeeded) return CreateValidationProblem(result);
                }
                catch
                {
                    return CreateValidationProblem(IdentityResult.Failed(userManager.ErrorDescriber.InvalidToken()));
                }

                return TypedResults.Ok();
            });

            var manageGroup = routeGroup.MapGroup("/manage").RequireAuthorization();

            // 2FA
            manageGroup.MapPost("/2fa", async Task<Results<Ok<TwoFactorResponse>, ValidationProblem, NotFound>>
            (
                ClaimsPrincipal claimsPrincipal,
                [FromBody] TwoFactorRequest tfaRequest,
                [FromServices] IServiceProvider sp
            ) =>
            {
                var signInManager = sp.GetRequiredService<SignInManager<TUser>>();
                var userManager = signInManager.UserManager;
                var user = await userManager.GetUserAsync(claimsPrincipal);
                if (user == null) return TypedResults.NotFound();

                // gérer 2FA ici (activer/désactiver)
                return TypedResults.Ok(new TwoFactorResponse
                {
                    SharedKey = "",
                    RecoveryCodesLeft = 0,
                    IsTwoFactorEnabled = false,
                    IsMachineRemembered = false
                });

            });

            // GET info
            manageGroup.MapGet("/info", async Task<Results<Ok<CustomInfoResponseDto>, ValidationProblem, NotFound>>
            (
                ClaimsPrincipal claimsPrincipal,
                [FromServices] IServiceProvider sp
            ) =>
            {
                var userManager = sp.GetRequiredService<UserManager<UserEntity>>();
                var user = await userManager.GetUserAsync(claimsPrincipal);
                if (user == null) return TypedResults.NotFound();

                return TypedResults.Ok(new CustomInfoResponseDto
                {
                    Email = user.Email ?? "",
                    NickName = user.NickName ?? ""
                });
            });

            // POST info
            manageGroup.MapPost("/info", async Task<Results<Ok<CustomInfoResponseDto>, ValidationProblem, NotFound>>
            (
                ClaimsPrincipal claimsPrincipal,
                [FromBody] InfoRequest infoRequest,
                HttpContext context,
                [FromServices] IServiceProvider sp
            ) =>
            {
                var userManager = sp.GetRequiredService<UserManager<UserEntity>>();
                var user = await userManager.GetUserAsync(claimsPrincipal);
                if (user == null) return TypedResults.NotFound();

                if (!string.IsNullOrEmpty(infoRequest.NewEmail))
                    user.Email = infoRequest.NewEmail;

                return TypedResults.Ok(new CustomInfoResponseDto
                {
                    Email = user.Email ?? "",
                    NickName = user.NickName ?? ""
                });
            });

            routeGroup.MapGet("/me", (ClaimsPrincipal claimsPrincipal) =>
            {
                var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
                return TypedResults.Ok(new { Id = userId });
            }).RequireAuthorization();

            return new IdentityEndpointsConventionBuilder(routeGroup);
        }

        private static ValidationProblem CreateValidationProblem(IdentityResult result)
        {
            var errorDictionary = new Dictionary<string, string[]>();
            foreach (var error in result.Errors)
            {
                errorDictionary[error.Code] = new[] { error.Description };
            }
            return TypedResults.ValidationProblem(errorDictionary);
        }

        private sealed class IdentityEndpointsConventionBuilder(RouteGroupBuilder inner) : IEndpointConventionBuilder
        {
            private IEndpointConventionBuilder InnerAsConventionBuilder => inner;
            public void Add(Action<EndpointBuilder> convention) => InnerAsConventionBuilder.Add(convention);
            public void Finally(Action<EndpointBuilder> finallyConvention) => InnerAsConventionBuilder.Finally(finallyConvention);
        }

        [AttributeUsage(AttributeTargets.Parameter)]
        private sealed class FromBodyAttribute : Attribute, IFromBodyMetadata { }

        [AttributeUsage(AttributeTargets.Parameter)]
        private sealed class FromServicesAttribute : Attribute, IFromServiceMetadata { }

        [AttributeUsage(AttributeTargets.Parameter)]
        private sealed class FromQueryAttribute : Attribute, IFromQueryMetadata
        {
            public string? Name => null;
        }
    }

}
