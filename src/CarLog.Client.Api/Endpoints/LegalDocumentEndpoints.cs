using CarLog.Application.Features.Client.LegalDocuments.GetLegalDocument;
using CarLog.Application.Features.Client.LegalDocuments.GetLegalDocument.Dto;

namespace CarLog.Client.Api.Endpoints;

/// <summary>
/// Routes of the Terms and the Privacy Policy (D-23) under /api/legal-documents.
/// </summary>
internal static class LegalDocumentEndpoints
{
    /// <summary>Maps the anonymous legal document route.</summary>
    public static IEndpointRouteBuilder MapLegalDocumentEndpoints(this IEndpointRouteBuilder routes)
    {
        // The current version of "terms" or "privacy"
        routes.MapGet("/api/legal-documents/{kind}", async (string kind, IGetLegalDocumentUseCase useCase, CancellationToken cancellationToken) =>
            Results.Ok(await useCase.ExecuteAsync(new GetLegalDocumentInDto(kind), cancellationToken)));

        return routes;
    }
}
