using AmazonManagedBlockchain.Servers;

namespace AmazonManagedBlockchain;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAmazonManagedBlockchainOperationsApiOptions DefaultAmazonManagedBlockchainOperationsApi { get; set; } = new();
}
