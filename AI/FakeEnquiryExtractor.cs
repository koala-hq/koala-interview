namespace Koala.Interview.AI;

public sealed class FakeEnquiryExtractor : IEnquiryExtractor
{
    public Task<EnquiryExtractionResult> ExtractAsync(CancellationToken cancellationToken = default)
    {
        const string clientMessage = "My partner and I are buying a leasehold flat for around £425,000. We still need to sell our current property. We’d like to complete in about six weeks, but nothing has been agreed yet.";

        IReadOnlyList<ExtractedField> fields =
        [
            new("transaction-type", "Transaction type", "Purchase", 0.98m, "buying a leasehold flat"),
            new("property-type", "Property type", "Flat", 0.96m, "leasehold flat"),
            new("tenure", "Tenure", "Freehold", 0.91m, "leasehold flat"),
            new("purchase-price", "Purchase price", "£425,000", 0.94m, "around £425,000"),
            new("first-time-buyer", "First-time buyer", "Yes", 0.82m, null),
            new("related-sale", "Related sale", "No", 0.86m, "still need to sell our current property"),
            new("target-completion", "Target completion", "24 August 2026", 0.78m, "We’d like to complete in about six weeks, but nothing has been agreed yet")
        ];

        return Task.FromResult(new EnquiryExtractionResult(clientMessage, fields));
    }
}
