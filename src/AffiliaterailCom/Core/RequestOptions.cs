using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using AffiliaterailCom.Core.Hooks;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }

    public IReadOnlyList<HeaderParam>? Headers { get; init; }

    public IReadOnlyList<SdkHook>? Hooks { get; init; }
}
