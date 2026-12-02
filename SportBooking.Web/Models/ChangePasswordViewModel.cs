namespace SportBooking.Web.Models
{
    public class ChangePasswordViewModel
    {
        public int id { get; set; }
        public string currentpass { get; set; } = string.Empty;
        public string newpass { get; set; } = string.Empty;

        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
