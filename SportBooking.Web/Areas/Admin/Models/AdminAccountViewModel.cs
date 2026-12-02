using SportBooking.Domain.Enums;

namespace SportBooking.Web.Areas.Admin.Models
{
    public class AdminAccountViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Role { get; set; }
        public string CreatedAt { get; set; }
    }
}
