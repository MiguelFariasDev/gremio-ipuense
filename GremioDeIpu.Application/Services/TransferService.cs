using GremioDeIpu.Application.DTO.Request.Transfers;
using GremioDeIpu.Application.DTO.Response;
using GremioDeIpu.Application.Interfaces;
using GremioDeIpu.Application.Records.Request;

namespace GremioDeIpu.Application.Services;

public class TransferService : ITransferService
{
    public Task<TransferReceiptResponse> RegisterReceiptAsync(CreateTransferReceiptRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<PaginatedResult<TransferReceiptResponse>> GetReceiptsAsync(TransferReceiptSearchRequest filter, int page, int pageSize)
    {
        throw new NotImplementedException();
    }
}