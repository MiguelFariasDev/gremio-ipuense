using GremioDeIpu.Application.DTO.Request.Transfers;
using GremioDeIpu.Application.DTO.Response;
using GremioDeIpu.Application.Records.Request;

namespace GremioDeIpu.Application.Interfaces;

public interface ITransferService
{
    Task<TransferReceiptResponse> RegisterReceiptAsync(CreateTransferReceiptRequest request);

    Task<PaginatedResult<TransferReceiptResponse>> GetReceiptsAsync(
        TransferReceiptSearchRequest filter,
        int page,
        int pageSize);
}