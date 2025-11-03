using System;
using System.ComponentModel.DataAnnotations;

namespace SmartMenu.AdminPortal.ViewModels;

public sealed class ProductEditorInput
{
    [Required(ErrorMessage = "Vui lòng nhập mã SKU.")]
    [MaxLength(50, ErrorMessage = "Mã SKU không được vượt quá {1} ký tự.")]
    [Display(Name = "Mã SKU")]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
    [MaxLength(150, ErrorMessage = "Tên sản phẩm không được vượt quá {1} ký tự.")]
    [Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Mô tả")]
    public string Description { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn hoặc bằng 0.")]
    [Display(Name = "Giá bán")]
    public decimal Price { get; set; }

    [Display(Name = "Ảnh minh họa (URL)")]
    public string ImageUrl { get; set; } = string.Empty;

    [Display(Name = "Thông tin dinh dưỡng (JSON)")]
    public string NutritionJson { get; set; } = "{}";

    [Required(ErrorMessage = "Vui lòng chọn danh mục.")]
    [Display(Name = "Danh mục")]
    public Guid CategoryId { get; set; }
}
