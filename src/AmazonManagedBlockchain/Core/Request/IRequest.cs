using System.Net.Http;

namespace AmazonManagedBlockchain.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
