namespace SportBooking.Web.Areas.Admin.Models
{
    public class DashboardViewModel
    {
        public class UserSummaryDto
        {
            public int Id { get; set; }
            public string FullName { get; set; } = "";
            public string? Email { get; set; }
            public string? Phone { get; set; }

            public int BookingCount { get; set; }
            public int VenueCount { get; set; }
            public int FieldCount { get; set; }

            public List<VenueSummaryDto> Venues { get; set; } = new();
        }

        public class VenueSummaryDto
        {
            public string Name { get; set; } = "";
            public string? Address { get; set; }
            public int FieldCount { get; set; }
        }
    }
}
