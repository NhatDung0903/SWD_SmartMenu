using System.ComponentModel.DataAnnotations;

namespace SmartMenu.AdminPortal.ViewModels;

public sealed class PlaylistRequestInput
{
    [Required(ErrorMessage = "Vui lòng nhập tên danh sách phát.")]
    [MaxLength(150, ErrorMessage = "Tên danh sách phát không được vượt quá {1} ký tự.")]
    [Display(Name = "Tên danh sách phát")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Mô tả không được vượt quá {1} ký tự.")]
    [Display(Name = "Mô tả")]
    public string Description { get; set; } = string.Empty;
}
