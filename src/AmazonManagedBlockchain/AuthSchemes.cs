using AmazonManagedBlockchain.Core;
using AmazonManagedBlockchain.Core.Authentication;
using AmazonManagedBlockchain.Core.Authentication.ApiKey;

namespace AmazonManagedBlockchain;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonManagedBlockchainClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_MANAGED_BLOCKCHAIN_SIGV4"));
    }
}
