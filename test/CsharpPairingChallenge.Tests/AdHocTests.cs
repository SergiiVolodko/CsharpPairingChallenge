using AutoFixture;
using FluentAssertions;

namespace CsharpPairingChallenge.Tests;

public class AdHocTests
{
    [Fact]
    public async Task adhoc()
    {
        var e = new Fixture().Create<Exception>();
        var actual = new { Id = 42 };
        await Verify(actual)
            .UseDirectory("approvedFiles")
            .UseStrictJson()
            .UseFileName("expected");
        e.Message.Should().NotBeEmpty();
    }
}
