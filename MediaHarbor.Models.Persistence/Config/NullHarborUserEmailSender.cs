using MediaHarbor.Models.Persistence.Context;
using Microsoft.AspNetCore.Identity;

namespace MediaHarbor.Models.Persistence.Config;

public class NullHarborUserEmailSender : IEmailSender<HarborUser>
{
    public Task SendConfirmationLinkAsync(HarborUser user, string email, string confirmationLink)
    {
        return Task.CompletedTask;
    }

    public Task SendPasswordResetLinkAsync(HarborUser user, string email, string resetLink)
    {
        return Task.CompletedTask;
    }

    public Task SendPasswordResetCodeAsync(HarborUser user, string email, string resetCode)
    {
        return Task.CompletedTask;
    }
}