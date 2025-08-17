using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace IdentityServer2.Controllers
{
    // This controller handles the OpenID Connect authorization and token endpoints.
    public class AuthorizationController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AuthorizationController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // Handles the authorization endpoint (/connect/authorize).
        [HttpGet("~/connect/authorize")]
        [HttpPost("~/connect/authorize")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Authorize()
        {
            var request = HttpContext.GetOpenIddictServerRequest() ??
                          throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

            // Retrieve the user principal from the authentication cookie.
            // If the user is not logged in, challenge them to log in.
            var result = await HttpContext.AuthenticateAsync(IdentityConstants.ApplicationScheme);
            if (!result.Succeeded)
            {
                return Challenge(
                    authenticationSchemes: IdentityConstants.ApplicationScheme,
                    properties: new AuthenticationProperties
                    {
                        RedirectUri = Request.PathBase + Request.Path + QueryString.Create(
                            Request.HasFormContentType ? Request.Form.ToList() : Request.Query.ToList())
                    });
            }

            // The user is authenticated. Retrieve the claims principal from the authentication result.
            var principal = result.Principal;

            // Set the requested scopes on the principal.
            principal.SetScopes(request.GetScopes());

            // Set destinations for all claims to be included in the access and identity tokens.
            foreach (var claim in principal.Claims)
            {
                claim.SetDestinations(GetDestinations(claim));
            }

            // Sign in the user with the OpenIddict authentication scheme.
            return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }

        // Handles the token endpoint (/connect/token).
        [HttpPost("~/connect/token")]
        public async Task<IActionResult> Exchange()
        {
            var request = HttpContext.GetOpenIddictServerRequest() ??
                          throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

            ClaimsPrincipal principal;
            if (request.IsAuthorizationCodeGrantType())
            {
                // Retrieve the claims principal stored in the authorization code.
                principal = (await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme)).Principal;
            }
            else
            {
                throw new InvalidOperationException("The specified grant type is not supported.");
            }

            // Create a new claims principal for the access token.
            principal.SetScopes(new[]
            {
                OpenIddictConstants.Scopes.Roles,
                OpenIddictConstants.Scopes.Profile,
                OpenIddictConstants.Permissions.Scopes.Email
            }.Intersect(request.GetScopes()));

            foreach (var claim in principal.Claims)
            {
                claim.SetDestinations(GetDestinations(claim));
            }

            return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }

        private IEnumerable<string> GetDestinations(Claim claim)
        {
            // Note: This is a simplified logic. In a real application, you'd have more complex rules.
            // Based on claim type, you can decide whether to include it in the access token or identity token.
            switch (claim.Type)
            {
                case Claims.Name:
                case Claims.GivenName:
                case Claims.FamilyName:
                case Claims.Email:
                    yield return Destinations.IdentityToken;
                    break;
                case Claims.Role:
                    yield return Destinations.AccessToken;
                    yield return Destinations.IdentityToken;
                    break;
                default:
                    yield return Destinations.AccessToken;
                    break;
            }
        }
    }
}
