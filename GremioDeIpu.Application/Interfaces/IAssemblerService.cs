using GremioDeIpu.Application.Records.Request;
using GremioDeIpu.Application.Records.Response;

namespace GremioDeIpu.Application.Interfaces;

public interface IAssemblerService
{
    Task<List<AssemblerResponse>> GetAllAsync();
    Task<AssemblerResponse> CreateAsync(AssemblerRequest request);
    Task RemoveAsync(Guid id);
}