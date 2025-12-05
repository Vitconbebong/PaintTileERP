namespace PaintTileERP.Application.DTOs.Inventory;

public class BatchDto
{
    public int Id { get; set; }
    public string BatchCode { get; set; } = string.Empty;
    public decimal CurrentQuantity { get; set; } // Tổng tồn các kho
    public DateTime? ManufacturingDate { get; set; }
    public string? Note { get; set; }
}