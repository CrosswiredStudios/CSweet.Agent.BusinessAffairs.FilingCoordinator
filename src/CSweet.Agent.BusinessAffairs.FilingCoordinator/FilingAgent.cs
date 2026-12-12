using System.Text.Json;
using CSweet.Agent.SDK;

namespace CSweet.Agent.BusinessAffairs.FilingCoordinator;

public sealed class FilingAgent : CSweetAgentBase
{
    public const string Capability = "business-affairs.filing-guide.v1";
    public override string AgentId => "com.csweet.business-affairs.filing-coordinator";
    public override string Version => "0.1.0";

    protected override Task<AgentWorkResult> ExecuteCapabilityCoreAsync(AgentCapabilityRequest request,
        AgentRuntimeContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Guide(request));
    }

    private static AgentWorkResult Guide(AgentCapabilityRequest request)
    {
        var input = request.Arguments;
        string? Read(string name) =>
            input.TryGetProperty(name, out var item) && item.ValueKind == JsonValueKind.String ? item.GetString() : null;
        static bool Digest(string? value) => value is { Length: 64 } && value.All(char.IsAsciiHexDigitLower);
        if (request.Capability != Capability || input.ValueKind != JsonValueKind.Object ||
            input.EnumerateObject().Count() != 5 || Read("idempotencyKey") is not { Length: > 0 and <= 128 } key ||
            !key.All(c => char.IsAsciiLetterOrDigit(c) || c is ':' or '_' or '-') ||
            !Digest(Read("sourceHash")) || !Digest(Read("packetHash")))
            return AgentWorkResult.Failure("Expected a reviewed packet and source reference.", "guide.invalid");

        // Local checks stay separate from registered entity procedures. Never decide eligibility.
        var path = (Read("source"), Read("procedure")) switch
        {
            ("ca" or "de" or "wy", "llc" or "corporation") => "registry",
            ("us", "sole" or "partnership" or "corporation" or "llc") => "local",
            ("patent", "company" or "unknown") => "practitioner",
            ("patent", "individual") => "patent-center",
            ("trademark", "trademark") => "mark",
            ("copyright", "copyright") => "work",
            ("permit", "permit") or ("annual-report", "annual-report") => "issuer",
            _ => null
        };
        if (path == null) return AgentWorkResult.Failure("Confirm the procedure and source together.", "guide.mismatch");
        return AgentWorkResult.Success(new
        {
            packetHash = Read("packetHash"), sourceHash = Read("sourceHash"),
            steps = new[] { path, "verify", "receipt" }
        });
    }
}
