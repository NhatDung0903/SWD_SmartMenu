using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmartMenu.AdminPortal.ViewModels;

public sealed class PlaylistItemEditorInput
{
    [Required]
    public IList<PlaylistItemEditorRow> Items { get; set; } = new List<PlaylistItemEditorRow>();
}

public sealed class PlaylistItemEditorRow
{
    [Required(ErrorMessage = "Vui lòng chọn phiên bản mẫu.")]
    [Display(Name = "Phiên bản mẫu")]
    public Guid TemplateInstanceId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Thứ tự phải lớn hơn hoặc bằng 1.")]
    [Display(Name = "Thứ tự hiển thị")]
    public int Order { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Thời lượng phải lớn hơn hoặc bằng 1 giây.")]
    [Display(Name = "Thời lượng (giây)")]
    public int DurationSeconds { get; set; }
}
