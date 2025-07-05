using BookingApp.Interfaces;
using BookingApp.Models.Entities;

namespace BookingApp.Services
{
    public class EmailCodeService : IEmailCodeService
    {
        private readonly IRepository<EmailConfirmationCode> _repository;

        public EmailCodeService(IRepository<EmailConfirmationCode> repository)
        {
            _repository = repository;
        }

        public async Task CleanExpiredCodesAsync()
        {
            var expired = await _repository.GetAsync(
            filter: e => e.ExpiresAt <= DateTime.UtcNow || e.IsUsed);

            foreach (var code in expired)
            {
                _repository.Delete(code);
            }

            await _repository.SaveAsync();
        }

        public async Task<string> GenerateCodeAsync(string email)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            var code = new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            await SaveCodeAsync(email, code);
            return code;
        }

        //public async Task<string?> GetCodeAsync(string email)
        //{
        //    var matching = await _repository.GetAsync(
        //e => e.Email == email && !e.IsUsed && e.ExpiresAt > DateTime.UtcNow,
        //orderBy: q => q.OrderByDescending(e => e.ExpiresAt));

        //    var codeEntity = matching.FirstOrDefault();
        //    return codeEntity?.Code;
        //}

        public async Task MarkCodeAsUsedAsync(string email, string code)
        {
            var matching = await _repository.GetAsync(
            filter: e => e.Email == email && e.Code == code && !e.IsUsed);

            var entity = matching.FirstOrDefault();
            if (entity != null)
            {
                entity.IsUsed = true;
                await _repository.SaveAsync();
            }
        }

        public Task RemoveCodeAsync(string email)
        {
            throw new NotImplementedException();
        }

        public async Task SaveCodeAsync(string email, string code)
        {
            var entity = new EmailConfirmationCode
            {
                Email = email,
                Code = code,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false
            };

            await _repository.AddAsync(entity);
            await _repository.SaveAsync();
        }

        public async Task<bool> ValidateCodeAsync(string email, string code)
        {
            var matching = await _repository.GetAsync(
                filter: e => e.Email == email && e.Code == code && !e.IsUsed && e.ExpiresAt > DateTime.UtcNow);

            return matching.Any();
        }
    }
}
