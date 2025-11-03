using System;
using System.ComponentModel.DataAnnotations;

namespace SmartMenu.AdminPortal.ViewModels;

public sealed class TemplateInstanceEditorInput
{
    [Required(ErrorMessage = "Vui lòng nhập tên phiên bản.")]
    [MaxLength(150, ErrorMessage = "Tên phiên bản không được vượt quá {1} ký tự.")]
    [Display(Name = "Tên phiên bản")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng cung cấp dữ liệu hiển thị.")]
    [Display(Name = "JSON dữ liệu")]
    public string DataJson { get; set; } = "{\n  \"items\": []\n}";

    [Required(ErrorMessage = "Vui lòng nhập phiên bản.")]
    [MaxLength(20, ErrorMessage = "Phiên bản không được vượt quá {1} ký tự.")]
    [Display(Name = "Phiên bản")]
    public string Version { get; set; } = "1.0";

    [Required(ErrorMessage = "Vui lòng chọn trạng thái.")]
    [Display(Name = "Trạng thái")]
    public string State { get; set; } = "Draft";
}
