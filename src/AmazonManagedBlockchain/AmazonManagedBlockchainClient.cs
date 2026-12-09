using System.Net.Http;
using AmazonManagedBlockchain.Api;
using AmazonManagedBlockchain.Core;
using AmazonManagedBlockchain.Core.Configuration;
using AmazonManagedBlockchain.Core.Logging;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Managed Blockchain. 4 operation(s).
/// </summary>
public sealed class AmazonManagedBlockchainClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonManagedBlockchainClient(HttpClient httpClient, AmazonManagedBlockchainClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonManagedBlockchainClient/2018-09-24 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2018-09-24"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_MANAGED_BLOCKCHAIN_LOG"),
            "AmazonManagedBlockchainClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Accessors Accessors => field ??= new Accessors(_rawClient, _server, _auth);

    public Invitations Invitations => field ??= new Invitations(_rawClient, _server, _auth);

    public Networks Networks => field ??= new Networks(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
