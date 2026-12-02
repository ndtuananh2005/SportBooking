using SportBooking.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace SportBooking.Web.Areas.Admin.Models
{
    public class AdminVenuesViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string OpenTime { get; set; } = "05:00";
        public string CloseTime { get; set; } = "23:00";
        public int FieldCount { get; set; }
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public decimal? MinPrice { get; set; }
        public string? ThumbnailUrl { get; set; }
    }
}
