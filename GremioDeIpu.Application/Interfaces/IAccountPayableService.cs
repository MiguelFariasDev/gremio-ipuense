using GremioDeIpu.Application.DTO.Request.Account;
using GremioDeIpu.Application.Records.Request;
using GremioDeIpu.Application.Records.Response;

namespace GremioDeIpu.Application.Services
{
    public interface IAccountsPayableService
    {
        Task<AccountPayableResponse> CreateAsync(CreateAccountPayableRequest request);
        Task<PaginatedResult<AccountPayableResponse>> GetPendingAsync(int page, int pageSize);
        Task<PaginatedResult<AccountPayableResponse>> GetPaidAsync(int page, int pageSize);
        Task PayAsync(Guid id, PayAccountRequest request);
        Task DeleteAsync(Guid id);
    }
}