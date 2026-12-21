using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.LegalDocuments.GetLegalDocument.Dto;

/// <summary>
/// The current version of a legal document.
/// </summary>
/// <param name="Kind">Terms or Privacy.</param>
/// <param name="Version">The version number.</param>
/// <param name="Content">The full text.</param>
/// <param name="PublishedAt">When this version took effect (UTC).</param>
public sealed record GetLegalDocumentOutDto(LegalDocumentKind Kind, int Version, string Content, DateTime PublishedAt);
