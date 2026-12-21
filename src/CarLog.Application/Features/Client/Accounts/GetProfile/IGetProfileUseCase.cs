using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Accounts.Common.ProfileReader;
using CarLog.Application.Features.Client.Accounts.GetProfile.Dto;

namespace CarLog.Application.Features.Client.Accounts.GetProfile;

/// <summary>
/// Reads the signed-in user's profile (FR-5).
/// </summary>
public interface IGetProfileUseCase : IUseCase<GetProfileInDto, ProfileOutDto>;
