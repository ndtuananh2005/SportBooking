using System.ComponentModel.DataAnnotations;
using SportBooking.Domain.Enums;

namespace SportBooking.Web.Areas.Admin.Models
{
    public class CreateFieldViewModel
    {
        public int VenueId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sân")]
        [StringLength(100, ErrorMessage = "Tên sân tối đa 100 ký tự")]
        [Display(Name = "Tên sân")]
        public string FieldName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn loại sân")]
        [Display(Name = "Loại sân")]
        public FieldType? FieldType { get; set; }

        [Display(Name = "Ảnh sân")]
        public IFormFile? ImageFile { get; set; }

        [Display(Name = "Đang hoạt động")]
        public bool IsActive { get; set; } = true;

    }
}
