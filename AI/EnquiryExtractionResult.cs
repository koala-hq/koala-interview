namespace Koala.Interview.AI;

public sealed record EnquiryExtractionResult(
    string ClientMessage,
    IReadOnlyList<ExtractedField> Fields);

public sealed record ExtractedField(
    string Key,
    string Label,
    string Value,
    decimal Confidence,
    string? SourceText);
