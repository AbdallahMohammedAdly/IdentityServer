//using IdentityServer2;
//using Microsoft.AspNetCore;
//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using OpenIddict.Abstractions;
//using OpenIddict.Server.AspNetCore;
//using System.Security.Claims;
//using static OpenIddict.Abstractions.OpenIddictConstants;

//[ApiController]
//[Route("connect")]
//public class AuthController : ControllerBase
//{
//    private readonly SignInManager<ApplicationUser> _signInManager;
//    private readonly IOpenIddictApplicationManager _applicationManager;
//    private readonly IOpenIddictAuthorizationManager _authorizationManager;
//    private readonly IOpenIddictScopeManager _scopeManager;
//    private readonly UserManager<ApplicationUser> _userManager;

//    public AuthController(
//        SignInManager<ApplicationUser> signInManager,
//        IOpenIddictApplicationManager applicationManager,
//        IOpenIddictAuthorizationManager authorizationManager,
//        IOpenIddictScopeManager scopeManager,
//        UserManager<ApplicationUser> userManager)
//    {
//        _signInManager = signInManager;
//        _applicationManager = applicationManager;
//        _authorizationManager = authorizationManager;
//        _scopeManager = scopeManager;
//        _userManager = userManager;
//    }

//    [HttpPost("token")]
//    public async Task<IActionResult> Token()
//    {
//        var request = HttpContext.GetOpenIddictServerRequest();
//        if (request is null)
//        {
//            throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");
//        }

//        if (request.GrantType == GrantTypes.Password)
//        {
//            var user = await _userManager.FindByNameAsync(request.Username);
//            if (user == null)
//            {
//                var properties = new AuthenticationProperties(new Dictionary<string, string?>
//                {
//                    [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
//                    [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The username/password couple is invalid."
//                });
//                return Forbid(properties, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
//            }

//            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
//            if (!result.Succeeded)
//            {
//                var properties = new AuthenticationProperties(new Dictionary<string, string?>
//                {
//                    [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
//                    [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The username/password couple is invalid."
//                });
//                return Forbid(properties, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
//            }

//            // Create a new claims principal with the required subject claim.
//            var principal = await _signInManager.CreateUserPrincipalAsync(user);

//            // Add the subject claim which OpenIddict requires.
//            principal.SetClaim(Claims.Subject, await _userManager.GetUserIdAsync(user));

//            // Sign in the user with the new claims principal.
//            return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
//        }

//        throw new NotImplementedException("The specified grant type is not supported.");
//    }
//}