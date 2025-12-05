using PaintTileERP.Application.DTOs.Return;

namespace PaintTileERP.Application.Interfaces;

public interface IReturnService
{
    // Trả về Mã phiếu trả
    Task<string> ProcessReturnAsync(CreateReturnRequest request);
}