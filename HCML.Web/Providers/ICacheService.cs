using HCML.Web.Models;
using MailKit;
using MailKit.Net.Smtp;
using MimeKit;
using Serilog;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Providers
{
    public interface IEmailService
    {

        Task SendMail(MimeMessage message);
    }
    public class EmailService : IEmailService
    {
        private readonly ILogger _logger;

        public EmailService()
        {
            _logger = Log.ForContext<EmailService>();

        }
        public async Task SendMail(MimeMessage mimeMessage)
        {
            try
            {
                using (var client = new SmtpClient())
                {
                    if (AIMSConfig.MailSmtpPort != 0)
                        client.Connect(AIMSConfig.MailSmtp, AIMSConfig.MailSmtpPort, false);
                    else
                        client.Connect(AIMSConfig.MailSmtp);


                    if (!string.IsNullOrEmpty(AIMSConfig.MailPassword))
                        client.Authenticate(AIMSConfig.MailUserName, AIMSConfig.MailPassword);

                    client.MessageSent += new EventHandler<MessageSentEventArgs>(Sent);

                    await client.SendAsync(mimeMessage);
                    client.Disconnect(true);
                }

            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error ->");

            }
        }

        private void Sent(object sender, MessageSentEventArgs e)
        {
            _logger.Information($"Anomalies Register notification is sent to {e.Message.To.ToString()}.");
        }
    }
}