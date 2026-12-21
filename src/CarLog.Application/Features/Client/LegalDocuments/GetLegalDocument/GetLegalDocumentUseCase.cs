using CarLog.Application.Abstractions.Persistence;
using CarLog.Application.Common.Errors;
using CarLog.Application.Features.Client.LegalDocuments.GetLegalDocument.Dto;
using CarLog.Domain.Enums;

namespace CarLog.Application.Features.Client.LegalDocuments.GetLegalDocument;

/// <summary>
/// Default implementation of <see cref="IGetLegalDocumentUseCase"/>.
/// </summary>
internal sealed class GetLegalDocumentUseCase(ILegalDocumentRepository legalDocuments, TimeProvider timeProvider) : IGetLegalDocumentUseCase
{
    /// <inheritdoc />
    public async Task<GetLegalDocumentOutDto> ExecuteAsync(GetLegalDocumentInDto input, CancellationToken cancellationToken = default)
    {
        // Only the names of the kinds are accepted, never numbers
        if (!Enum.TryParse<LegalDocumentKind>(input.Kind, ignoreCase: true, out var kind)
            || !Enum.IsDefined(kind)
            || input.Kind.Any(char.IsDigit))
        {
            throw NotFound();
        }

        // The newest version published so far
        var document = await legalDocuments.GetCurrentAsync(kind, timeProvider.GetUtcNow().UtcDateTime, cancellationToken)
            ?? throw NotFound();

        return new GetLegalDocumentOutDto(document.Kind, document.Version, document.Content, document.PublishedAt);
    }

    /// <summary>The error for an unknown kind or a missing version.</summary>
    private static AppException NotFound() => new(LegalDocumentErrorCodes.LegalDocumentNotFound, ErrorKind.NotFound);
}
