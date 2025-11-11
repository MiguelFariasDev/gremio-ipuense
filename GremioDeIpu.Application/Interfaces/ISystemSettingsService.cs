using GremioDeIpu.Application.DTO.Request;
using GremioDeIpu.Application.DTO.Response;

namespace GremioDeIpu.Application.Interfaces;

public interface ISystemSettingsService
{
    Task<SystemSettingsResponse> GetAsync();

    Task<SystemSettingsResponse> UpdateAsync(UpdateSystemSettingsRequest request);
}