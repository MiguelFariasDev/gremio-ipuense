using GremioDeIpu.Application.DTO.Request;
using GremioDeIpu.Application.DTO.Response;
using GremioDeIpu.Application.Interfaces;

namespace GremioDeIpu.Application.Services;

public class SystemSettingService : ISystemSettingsService
{
    public Task<SystemSettingsResponse> GetAsync()
    {
        throw new NotImplementedException();
    }

    public Task<SystemSettingsResponse> UpdateAsync(UpdateSystemSettingsRequest request)
    {
        throw new NotImplementedException();
    }
}