namespace CarLog.Application.Abstractions;

/// <summary>
/// A use case that takes an input DTO and returns an output DTO.
/// </summary>
/// <typeparam name="TIn">The input DTO type.</typeparam>
/// <typeparam name="TOut">The output DTO type.</typeparam>
public interface IUseCase<in TIn, TOut> : IUseCase
{
    /// <summary>Runs the use case.</summary>
    Task<TOut> ExecuteAsync(TIn input, CancellationToken cancellationToken = default);
}
