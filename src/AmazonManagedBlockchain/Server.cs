using AmazonManagedBlockchain.Core.Models;
using AmazonManagedBlockchain.Servers;

namespace AmazonManagedBlockchain;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonManagedBlockchainOperationsApi(string path) =>
        _options.DefaultAmazonManagedBlockchainOperationsApi.Resolve(_environment, path);
}
