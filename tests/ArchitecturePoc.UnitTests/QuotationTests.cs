using ArchitecturePoc.Application.Features.Quotations;
using ArchitecturePoc.Domain;

namespace ArchitecturePoc.UnitTests;

public sealed class QuotationTests
{
    private static readonly DateTimeOffset Issued = DateTimeOffset.UnixEpoch;

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(91)]
    public void InvalidDurationIsRejected(int days) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Quotation(Issued, days));

    [Theory]
    [InlineData(1)]
    [InlineData(90)]
    public void ExpirationIncludesTheExactDeadline(int days)
    {
        var deadline = Issued.AddDays(days);
        var quotation = new Quotation(Issued, days);
        Assert.False(quotation.IsExpired(deadline.AddTicks(-1)));
        Assert.True(quotation.IsExpired(deadline));
    }

    [Fact]
    public void StatusUsesInjectedTime()
    {
        var check = new CheckQuotation(new FixedClock());
        Assert.Equal(new QuotationStatus(Issued.AddDays(1), false), check.Execute(Issued, 1));
    }

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Issued;
    }
}
