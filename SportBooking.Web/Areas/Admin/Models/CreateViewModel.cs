using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SportBooking.Web.Areas.Admin.Models
{
    public class CreateViewModel
    {
        [DisplayName("Tên cụm sân")]
        [Required(ErrorMessage = "Tên cụm sân không được để trống.")]
        public string Name { get; set; } = null!;
        [DisplayName("Địa chỉ")]
        [Required(ErrorMessage = "Địa chỉ không được để trống.")]
        public string Address { get; set; } = null!;
        [DisplayName("Số điện thoại")]
        public string? Phone { get; set; }
        [DisplayName("Thời gian mở cửa")]
        [Required(ErrorMessage = "Thời gian mở cửa không được để trống.")]
        public TimeOnly OpenTime { get; set; }
        [DisplayName("Thời gian đóng cửa")]
        [Required(ErrorMessage = "Thời gian đóng cửa không được để trống.")]
        public TimeOnly CloseTime { get; set; }
        
    }
}
