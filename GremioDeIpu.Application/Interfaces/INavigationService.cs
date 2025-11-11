using GremioDeIpu.Application.DTO.Response.Navigation;
using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Application.Interfaces;

public interface INavigationService
{
    NavigationResponse GetForUser(Guid userId, bool isAdmin, UserType userType);
}