using GremioDeIpu.Application.DTO.Response.Navigation;
using GremioDeIpu.Application.Interfaces;
using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Application.Services;

public class NavigationService : INavigationService
{
    public NavigationResponse GetForUser(Guid userId, bool isAdmin, UserType userType)
    {
        throw new NotImplementedException();
    }
}