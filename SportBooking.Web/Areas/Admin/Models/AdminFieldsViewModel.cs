using SportBooking.Domain.Enums;
namespace SportBooking.Web.Areas.Admin.Models
{
    public class AdminFieldsViewModel
    {
        public int id { get; set; }
        //public int VenueId { get; set; }
        public string VenueName { get; set; }
        public string FieldName { get; set; }
        public FieldType FieldType { get; set; }
        public bool isActive { get; set; } = true;
        public Stream? ImageContent { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
