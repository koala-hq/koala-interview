namespace Koala.Interview.AI;

public interface IEnquiryExtractor
{
    Task<EnquiryExtractionResult> ExtractAsync(CancellationToken cancellationToken = default);
}
