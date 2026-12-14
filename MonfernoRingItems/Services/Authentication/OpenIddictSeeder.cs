using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace MonfernoRingItems.Services.Authentication;

public class OpenIddictSeeder
{
    private readonly IOpenIddictApplicationManager _applicationManager;

    public OpenIddictSeeder(
        IOpenIddictApplicationManager applicationManager)
    {
        _applicationManager = applicationManager;
    }

    public async Task SeedAsync()
    {
        var existingClient = await _applicationManager.FindByClientIdAsync(
            "nexbank-postman");

        if (existingClient != null)
            return;

        var descriptor = new OpenIddictApplicationDescriptor
        {
            ClientId = "nexbank-postman",
            DisplayName = "NexBank Postman",
            ClientType = ClientTypes.Public,
            ConsentType = ConsentTypes.Implicit
        };

        descriptor.RedirectUris.Add(
            new Uri("https://oauth.pstmn.io/v1/callback"));

        descriptor.Permissions.Add(
            Permissions.Endpoints.Authorization);

        descriptor.Permissions.Add(
            Permissions.Endpoints.Token);


        descriptor.Permissions.Add(
            Permissions.GrantTypes.AuthorizationCode);

        descriptor.Permissions.Add(
            Permissions.ResponseTypes.Code);


        descriptor.Permissions.Add(
            Permissions.Scopes.Profile);

        descriptor.Permissions.Add(
            Permissions.Scopes.Email);

        descriptor.Requirements.Add(
            Requirements.Features.ProofKeyForCodeExchange);

        await _applicationManager.CreateAsync(descriptor);
    }
}