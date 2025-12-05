using PaintTileERP.Application.DTOs.Finance;

namespace PaintTileERP.Application.Interfaces;

public interface IFinanceService
{
    Task<string> CreateTransactionAsync(CreateTransactionRequest request);
}