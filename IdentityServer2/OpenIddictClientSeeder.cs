using OpenIddict.Abstractions;
using System.Threading.Tasks;

public static class OpenIddictClientSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var applicationManager = serviceProvider.GetRequiredService<IOpenIddictApplicationManager>();

        var clientDescriptor = new OpenIddictApplicationDescriptor
        {
            ClientId = "my-client-id",
            ClientSecret = "my-client-secret",
            DisplayName = "My Client Application",
            Permissions =
                {
                    // Add the permission for the 'code' response type
                    OpenIddictConstants.Permissions.ResponseTypes.Code,
                    
                    // The grant type is still needed for the token exchange
                    OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                    OpenIddictConstants.Permissions.GrantTypes.Password,
                    OpenIddictConstants.Permissions.GrantTypes.RefreshToken,

                    // Permissions for the endpoints and scopes
                    OpenIddictConstants.Permissions.Endpoints.Authorization,
                    OpenIddictConstants.Permissions.Endpoints.Token,
                    OpenIddictConstants.Permissions.Scopes.Roles,
                    OpenIddictConstants.Permissions.Scopes.Profile,
                    OpenIddictConstants.Permissions.Scopes.Email,
                },
            RedirectUris = { new Uri("https://localhost:4200/protected.html") }
        };

        var existingClient = await applicationManager.FindByClientIdAsync(clientDescriptor.ClientId);

        if (existingClient != null)
        {
            await applicationManager.DeleteAsync(existingClient);
        }

        await applicationManager.CreateAsync(clientDescriptor);
    }
}
