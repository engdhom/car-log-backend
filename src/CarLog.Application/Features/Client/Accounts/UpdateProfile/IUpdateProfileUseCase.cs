using CarLog.Application.Abstractions;
using CarLog.Application.Features.Client.Accounts.Common.ProfileReader;
using CarLog.Application.Features.Client.Accounts.UpdateProfile.Dto;

namespace CarLog.Application.Features.Client.Accounts.UpdateProfile;

/// <summary>
/// Saves the signed-in user's profile and returns it (FR-6).
/// </summary>
public interface IUpdateProfileUseCase : IUseCase<UpdateProfileInDto, ProfileOutDto>;
