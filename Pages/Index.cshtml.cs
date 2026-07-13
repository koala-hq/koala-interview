using Koala.Interview.AI;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Koala.Interview.Pages;

public class IndexModel(IEnquiryExtractor enquiryExtractor) : PageModel
{
    public EnquiryExtractionResult Extraction { get; private set; } = null!;

    public bool IsCreated { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Extraction = await enquiryExtractor.ExtractAsync(cancellationToken);
    }

    public async Task OnPostAsync(CancellationToken cancellationToken)
    {
        Extraction = await enquiryExtractor.ExtractAsync(cancellationToken);
        IsCreated = true;
    }
}
