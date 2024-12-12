using Aims.Application.Repositories;
using HCML.Proto.Base;
using HCML.Structure.ViewModels;
using HCML.Web.Models;
using MimeKit;
using Quartz;
using Serilog;
using System.Text;
using ILogger = Serilog.ILogger;

namespace HCML.Web.Providers.QuartzJobs
{
    public sealed class AnomaliesRegisterNotification : IMyRecurringJob, IJob
    {
        private readonly IServiceProvider _provider;
        private readonly ILogger _logger;

        public AnomaliesRegisterNotification(IServiceProvider provider)
        {
            _provider = provider;
            _logger = Log.ForContext<AnomaliesRegisterNotification>();
        }

        public async Task Execute(IJobExecutionContext context)
        {
            await Run();

        }

        public async Task Run()
        {
            try
            {
                using (var scope = _provider.CreateScope())
                {
                    var unitofWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                    List<AnomalyRegisterDto> anomalies = unitofWork.AnomalyRegisterRepository.GetOutStanding();
                    StringBuilder stringBuilder = new StringBuilder();
                    stringBuilder.AppendLine("<ul>");
                    foreach (var a in anomalies)
                    {
                        stringBuilder.AppendLine($"<li>{a.Funcloc}[{a.Status}-{(a.LastInspectionDate ?? DateTime.Now).ToString("yyyy-MM-dd")}]: {a.Findings}</li>");
                    }
                    stringBuilder.AppendLine("</ul>");

                    MimeMessage mimeMessage = new MimeMessage();
                    mimeMessage.From.Add(MailboxAddress.Parse(AIMSConfig.MailDoNotReply));
                    foreach (var item in AIMSConfig.MailSentTo.Split(','))
                    {
                        mimeMessage.To.Add(MailboxAddress.Parse(item));
                    }
                    mimeMessage.Subject = "Outstanding Anomalies Register.";
                    mimeMessage.Priority = MessagePriority.Urgent;
                    mimeMessage.Body = new TextPart("html")
                    {
                        Text = $@"Please close the outstanding anomalies in AIMS.<br/>
                                {stringBuilder.ToString()}
                                <p>
                                <small>
                                <b>
                                This is an automated notification sent from AIMS Software, no need to reply this message.
                                </b>
                                </small>
                                </p>"
                    };
                    if (anomalies.Count > 0)
                    {
                        await emailService.SendMail(mimeMessage);
                    }

                    _logger.Information($"No Anomalies Register notification is send out.");
                }

            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Notification failed Error :");
            }
        }




    }

}
