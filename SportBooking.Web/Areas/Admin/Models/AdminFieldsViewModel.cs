using SportBooking.Domain.Enums;
using System.ComponentModel;
namespace SportBooking.Web.Areas.Admin.Models
{
    public class AdminFieldsViewModel
    {
        public int id { get; set; }
        //public int VenueId { get; set; }
        [DisplayName ("Tên cụm sân")]
        public string VenueName { get; set; }
        [DisplayName("Tên sân")]
        public string FieldName { get; set; }
        [DisplayName("Loại sân")]
        public FieldType FieldType { get; set; }
        [DisplayName("Trạng thái")]
        public bool isActive { get; set; } = true;
        public Stream? ImageContent { get; set; }

        [DisplayName("Hình ảnh")]
        public string ImageUrl { get; set; } = string.Empty;
    }
}
