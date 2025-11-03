using System.ComponentModel.DataAnnotations;

namespace SmartMenu.AdminPortal.ViewModels;

public sealed class TemplateEditorInput
{
    [Required(ErrorMessage = "Vui lòng nhập tên mẫu.")]
    [MaxLength(150, ErrorMessage = "Tên mẫu không được vượt quá {1} ký tự.")]
    [Display(Name = "Tên mẫu")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng cung cấp JSON bố cục.")]
    [Display(Name = "JSON bố cục")]
    public string LayoutJson { get; set; } = "{\n  \"layout\": \"\",\n  \"sections\": []\n}";

    [Required(ErrorMessage = "Vui lòng cung cấp JSON metadata.")]
    [Display(Name = "JSON metadata")]
    public string MetadataJson { get; set; } = "{\n  \"description\": \"\",\n  \"tags\": []\n}";
}
