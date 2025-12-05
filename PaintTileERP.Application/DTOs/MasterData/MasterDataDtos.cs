using System.ComponentModel.DataAnnotations;

namespace PaintTileERP.Application.DTOs.MasterData;

public class CreateMasterDataRequest
{
    [Required(ErrorMessage = "Tên không được để trống")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; } // Dùng cho Unit hoặc Brand (Origin)
}

public class UpdateMasterDataRequest
{
    [Required(ErrorMessage = "Tên không được để trống")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}