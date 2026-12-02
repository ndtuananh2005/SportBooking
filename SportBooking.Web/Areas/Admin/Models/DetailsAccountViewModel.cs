using SportBooking.Domain.Entities;
using SportBooking.Domain.Enums;
namespace SportBooking.Web.Areas.Admin.Models

{
    public class DetailsAccountViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Ngaytao { get; set; } = string.Empty;
        public string Role { get; set; }
        public int OwnedCourtCount { get; set; } = 0;
        public int BookingCount { get; set; } = 0;
    }
}
