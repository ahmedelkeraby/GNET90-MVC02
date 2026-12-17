using GymSystem.MailHelper;

namespace GymSystem.Services.Interfaces
{
    public interface ImailService
    {
        public Task SendEmailAsync(Email email);
    }
}
