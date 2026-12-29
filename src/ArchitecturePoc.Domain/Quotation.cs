namespace ArchitecturePoc.Domain;

public sealed class Quotation
{
    public const int MaximumValidityDays = 90;

    public Quotation(DateTimeOffset issuedAt, int validityDays)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(validityDays, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(validityDays, MaximumValidityDays);
        ExpiresAt = issuedAt.AddDays(validityDays);
    }

    public DateTimeOffset ExpiresAt { get; }

    public bool IsExpired(DateTimeOffset now) => now >= ExpiresAt;
}
