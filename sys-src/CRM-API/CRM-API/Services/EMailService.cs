using System.Net;
using System.Net.Mail;

namespace NV_CRM_Service.Services;

public class EMailService
{
    public virtual void SendEmail(string to, string subject, string body)
    {
        string from = "bcn.nanovend@gmail.com";
        try
        {
            MailMessage message = new MailMessage(from, to, subject, body);

            // SMTP configuration
            SmtpClient smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                Credentials = new NetworkCredential(from, "bnzd jnec iyyi ketq")
            };

            smtp.Send(message);
            Console.WriteLine("Email sent successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error occurred while sending email: " + ex.Message);
        }
    }
}