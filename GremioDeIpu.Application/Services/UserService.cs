using GremioDeIpu.Application.DTO.Request;
using GremioDeIpu.Application.Interfaces;
using GremioDeIpu.Infrastructure.DataBase;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Application.Services;

public class UserService(AppDbContext context) : IUserService
{
    public async Task ChangePasswordAsync(ChangePasswordRequest request)
    {
        try
        {
            var user = await context
                .Users
                .FirstOrDefaultAsync(x => x.Id == request.UserId);
            
            if(user is null) 
                throw new KeyNotFoundException("Usuário não encontrado");
            
            if(user.Password != request.CurrentPassword)
                throw new ArgumentException("Senha atual incorreta");
            
            user.Password = request.NewPassword;
            
            context.Update(user);
            await context.SaveChangesAsync();
        }
        catch (Exception)
        {
            throw;
        }
    }
}