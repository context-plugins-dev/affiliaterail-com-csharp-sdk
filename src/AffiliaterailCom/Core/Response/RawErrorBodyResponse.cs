using System.Threading;
using System.Threading.Tasks;
using AffiliaterailCom.Core.ErrorResponse;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Core.Response;

internal sealed class RawErrorBodyResponse : IResponse<RawError>
{
    public static RawErrorBodyResponse Instance { get; } = new();

    private RawErrorBodyResponse() { }

    public ValueTask<RawError> Map(ResponseContext context, CancellationToken cancellationToken) =>
        new(RawError.Create(context.Response, cancellationToken));
}
