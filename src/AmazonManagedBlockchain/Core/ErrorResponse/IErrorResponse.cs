using System.Threading;
using System.Threading.Tasks;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
