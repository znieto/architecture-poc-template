using ArchitecturePoc.Application.Features.Quotations;

namespace ArchitecturePoc.Api.Endpoints;

internal static partial class QuotationEndpoints
{
    internal static void MapQuotationEndpoints(this WebApplication app) =>
        app.MapPost("/quotations/status", GetStatus)
            .Produces<QuotationStatus>()
            .ProducesValidationProblem();

    internal sealed record Request(DateTimeOffset? IssuedAt, int? ValidityDays);

    private static IResult GetStatus(Request request, CheckQuotation check, ILogger<CheckQuotation> logger)
    {
        if (request.ValidityDays is not int days || days < 1 || days > CheckQuotation.MaximumValidityDays)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["validityDays"] = [$"Specify 1 to {CheckQuotation.MaximumValidityDays} days."]
            });
        }

        if (request.IssuedAt is not DateTimeOffset issued || issued.UtcDateTime > DateTime.MaxValue.AddDays(-days))
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["issuedAt"] = ["Provide a timestamp with room for the validity period."]
            });
        }

        var status = check.Execute(issued.ToUniversalTime(), days);
        LogStatus(logger, status.IsExpired);
        return TypedResults.Ok(status);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Quotation checked. Expired = {IsExpired}")]
    private static partial void LogStatus(ILogger logger, bool isExpired);
}
