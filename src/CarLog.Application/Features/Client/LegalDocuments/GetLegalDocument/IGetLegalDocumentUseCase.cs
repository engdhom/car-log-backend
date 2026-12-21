using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.LegalDocuments.GetLegalDocument.Dto;

namespace CarLog.Application.Features.Client.LegalDocuments.GetLegalDocument;

/// <summary>
/// Returns the version of the Terms or the Privacy Policy in effect now (D-23).
/// </summary>
public interface IGetLegalDocumentUseCase : IUseCase<GetLegalDocumentInDto, GetLegalDocumentOutDto>;
