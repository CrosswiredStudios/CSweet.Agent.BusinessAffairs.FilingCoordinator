using CSweet.Agent.SDK;
using CSweet.Agent.Testing;

namespace CSweet.Agent.BusinessAffairs.FilingCoordinator.Tests;

[Trait("Category", "AgentHarness")]
public sealed class FilingAgentTests
{
    private readonly AgentTestRuntime platform = new();
    private static readonly string Packet = new('a', 64), Source = new('b', 64);

    [Theory]
    [InlineData("de", "llc", "registry")]
    [InlineData("ca", "corporation", "registry")]
    [InlineData("us", "sole", "local")]
    [InlineData("patent", "company", "practitioner")]
    [InlineData("patent", "unknown", "practitioner")]
    [InlineData("patent", "individual", "patent-center")]
    [InlineData("trademark", "trademark", "mark")]
    [InlineData("copyright", "copyright", "work")]
    [InlineData("permit", "permit", "issuer")]
    [InlineData("annual-report", "annual-report", "issuer")]
    public async Task GuidesBindBothReferencesAndNeverTransact(string source, string procedure, string first)
    {
        var manifest = await AgentManifestLoader.LoadAsync("csweet-plugin.json", default);
        Assert.Empty(manifest.Requires);
        var request = new { source, procedure, sourceHash = Source, packetHash = Packet, idempotencyKey = "task" };
        for (var i = 0; i < 2; i++)
        {
            var result = await new AgentTestHost(new FilingAgent(), platform).ExecuteCapabilityAsync(FilingAgent.Capability, request);
            Assert.True(result.Succeeded, result.Error);
            var reply = result.Value!.Value;
            Assert.Equal(Packet, reply.GetProperty("packetHash").GetString());
            Assert.Equal(Source, reply.GetProperty("sourceHash").GetString());
            Assert.Equal([first, "verify", "receipt"], reply.GetProperty("steps").EnumerateArray().Select(x => x.GetString()!).ToArray());
        }
        Assert.Empty(platform.Calls);
    }

    [Fact]
    public async Task MixedProceduresOrUnexpectedAuthorityAreRejected()
    {
        var host = new AgentTestHost(new FilingAgent(), platform);
        foreach (var input in new object[]
        {
            new { source = "de", procedure = "sole", sourceHash = Source, packetHash = Packet, idempotencyKey = "task" },
            new { source = "patent", procedure = "company", sourceHash = Source, packetHash = Packet, idempotencyKey = "task", submit = true },
            new { source = "patent", procedure = "company", sourceHash = "old", packetHash = Packet, idempotencyKey = "task" },
            new { source = "patent", procedure = "company", sourceHash = Source, packetHash = new string('z', 64), idempotencyKey = "task" }
        }) Assert.False((await host.ExecuteCapabilityAsync(FilingAgent.Capability, input)).Succeeded);
        Assert.Empty(platform.Calls);
    }
}
