using ArchitecturePoc.Domain;

namespace ArchitecturePoc.Application.Features.Quotations;

public sealed record QuotationStatus(DateTimeOffset ExpiresAt, bool IsExpired);

public sealed class CheckQuotation(TimeProvider clock)
{
    public static int MaximumValidityDays => Quotation.MaximumValidityDays;

    public QuotationStatus Execute(DateTimeOffset issuedAt, int validityDays)
    {
        var quotation = new Quotation(issuedAt, validityDays);
        return new(quotation.ExpiresAt, quotation.IsExpired(clock.GetUtcNow()));
    }
}
