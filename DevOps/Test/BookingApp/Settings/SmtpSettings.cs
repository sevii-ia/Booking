namespace BookingApp.Settings
{
    public class SmtpSettings
    {
        public string SmtpServer { get; set; } = string.Empty;
        public int Port { get; set; } = 587; // Default SMTP port
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
