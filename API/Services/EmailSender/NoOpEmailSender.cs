using Entities;
using Microsoft.AspNetCore.Identity;

namespace RegieMaster.Services.EmailSender
{
    public class NoOpEmailSender : IEmailSender<UserEntity>
    {
        public Task SendConfirmationLinkAsync(UserEntity user, string email, string confirmationLink)
            => Task.CompletedTask;

        public Task SendPasswordResetLinkAsync(UserEntity user, string email, string resetLink)
            => Task.CompletedTask;

        public Task SendPasswordResetCodeAsync(UserEntity user, string email, string resetCode)
            => Task.CompletedTask;
    }
}
