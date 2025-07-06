namespace BookingApp.Interfaces
{
    public interface IEmailCodeService
    {
        Task<string> GenerateCodeAsync(string email);
        Task SaveCodeAsync(string email, string code);
        Task<bool> ValidateCodeAsync(string email, string code);
        Task MarkCodeAsUsedAsync(string email, string code);
        Task CleanExpiredCodesAsync();
    }
}
