using Entities;
using Microsoft.AspNetCore.Identity;
using System.Diagnostics.CodeAnalysis;

namespace RegieMaster.Services.EmailSender
{
    public class NoOpEmailSender : IEmailSender<UserEntity>
    {
        [ExcludeFromCodeCoverage]
        public Task SendConfirmationLinkAsync(UserEntity user, string email, string confirmationLink)
            => Task.CompletedTask;

        [ExcludeFromCodeCoverage]
        public Task SendPasswordResetLinkAsync(UserEntity user, string email, string resetLink)
            => Task.CompletedTask;

        [ExcludeFromCodeCoverage]
        public Task SendPasswordResetCodeAsync(UserEntity user, string email, string resetCode)
            => Task.CompletedTask;
    }
}
