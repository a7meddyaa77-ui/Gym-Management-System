using Gym_ManagementSystem__1.MailHelpers;

namespace Gym_ManagementSystem__1.Services.InterFaces
{
    public interface IMailService 
    {
        Task SendEmail(Email emil);
    }
}
