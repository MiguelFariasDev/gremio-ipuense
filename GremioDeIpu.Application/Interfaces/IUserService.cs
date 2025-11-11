using GremioDeIpu.Application.DTO.Request;

namespace GremioDeIpu.Application.Interfaces;

public interface IUserService
{
    Task ChangePasswordAsync(ChangePasswordRequest request);
}