using PaintTileERP.Application.DTOs.Sales;
using PaintTileERP.Domain.Entities;

namespace PaintTileERP.Application.Interfaces;

public interface IQuotationService
{
    Task<Quotation> CreateQuotationAsync(CreateQuotationRequest request);
    Task<Order> ConvertToOrderAsync(int quotationId); // Tính năng quan trọng nhất
}