namespace CarLog.Application.Features.Client.LegalDocuments.GetLegalDocument.Dto;

/// <summary>
/// Input for reading the current version of a legal document (D-23).
/// </summary>
/// <param name="Kind">"terms" or "privacy", in any letter case.</param>
public sealed record GetLegalDocumentInDto(string Kind);
