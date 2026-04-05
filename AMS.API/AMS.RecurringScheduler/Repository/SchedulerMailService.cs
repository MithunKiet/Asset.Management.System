using AMS.DataAccess.Functions;
using AMS.Model.Dto;
using AMS.Model.Settings;
using AMS.RecurringScheduler.IRepository;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using MimeKit;
using System.Security.Authentication;

namespace AMS.RecurringScheduler.Repository
{
    public class SchedulerMailService(IOptions<MailSettings> mailSettings, ILogger<SchedulerMailService> logger,
        IHostEnvironment env, IOptions<TestingEmailIdentity> testingEmailIdentity) : ISchedulerMailService
    {
        #region Fields & Properties

        private static readonly char[] AddressSeparators = [',', ';'];

        private readonly ILogger<SchedulerMailService> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        private readonly MailSettings _mailSettings = mailSettings?.Value ?? throw new ArgumentNullException(nameof(mailSettings));
        private readonly IHostEnvironment _env = env ?? throw new ArgumentNullException(nameof(env));
        private readonly TestingEmailIdentity _testingEmailIdentity = testingEmailIdentity?.Value ?? throw new ArgumentNullException(nameof(testingEmailIdentity));

        #endregion

        #region Public Methods

        public async Task<string> SendEmailAsync(MailRequest mailRequest)
        {
            ArgumentNullException.ThrowIfNull(mailRequest);

            bool isTestEnvironment = IsTestEnvironment();

            try
            {
                var isTestMailEnabled = await DatabaseFunctions.IsTestMailEnabledAsync(mailRequest.OrganizationId).ConfigureAwait(false);
                if (isTestMailEnabled)
                {
                    mailRequest.ToEmails = [_testingEmailIdentity.TestToEmail];
                    mailRequest.CCEmails = [_testingEmailIdentity.TestCcEmails];
                }

                var subject = PrepareSubject(mailRequest.Subject, isTestEnvironment);
                var bodyHtml = PrepareBodyHtml(mailRequest.Body, isTestEnvironment);
                var email = CreateMimeMessage(mailRequest, subject, bodyHtml);

                await SendMailAsync(email).ConfigureAwait(false);

                LogMailSuccess(isTestEnvironment, mailRequest.ToEmails);
                return "Email sent successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email to {Recipients}", mailRequest.ToEmails);
                return "Failed to send email.";
            }
        }

        public void SendEmailInBackground(MailRequest mailRequest)
        {
            _ = Task.Run(async () => await SendEmailAsync(mailRequest).ConfigureAwait(false));
        }

        #endregion

        #region Private Methods

        private bool IsTestEnvironment()
        {
            bool result = _env.IsDevelopment() ||
                          _env.IsEnvironment("Local") ||
                          Environment.MachineName.Equals("TestDB2", StringComparison.OrdinalIgnoreCase);

            _logger.LogInformation(
                "Checking environment: {EnvironmentName}, IsTestEnvironment={Result}, MachineName={MachineName}",
                _env.EnvironmentName, result, Environment.MachineName);

            return result;
        }

        private static string PrepareSubject(string subject, bool isTest)
        {
            subject ??= string.Empty;
            return isTest ? "[TEST MAIL] " + subject : subject;
        }

        private string PrepareBodyHtml(string bodyHtml, bool isTest)
        {
            bodyHtml ??= string.Empty;
            if (!isTest)
                return bodyHtml;

            string senderDeptDisplay = $"{_testingEmailIdentity.Department} Department";

            return $@"{bodyHtml}
                <br/><br/>
                <table role='presentation' width='100%' style='border-collapse:collapse; margin:0;'>
                  <tr>
                    <td style='
                      background:#fffbea;
                      border-left:8px solid #faad14;
                      border-radius:8px;
                      border:1px solid #ffe58f;
                      box-shadow:0 2px 12px #ffe58f33;
                      padding:24px 30px 20px 30px;
                      font-family:Segoe UI, Arial, sans-serif;
                      '>
                      <div style='display:flex; align-items:center; margin-bottom:12px;'>
                        <span style='
                          background:#faad14;
                          color:#fff;
                          font-weight:700;
                          border-radius:5px;
                          padding:6px 18px 6px 18px;
                          font-size:1.15em;
                          letter-spacing:1px;
                          margin-right:18px;
                          box-shadow:0 2px 8px #faad1440;'
                        >
                          TESTING
                        </span>
                        <span style='font-weight:600; color:#ad8b00; font-size:1.18em; letter-spacing:.5px;'>
                          NON-PRODUCTION EMAIL
                        </span>
                      </div>
                      <div style='color:#614700; font-size:1.01em; margin-bottom:7px;'>
                        This email was generated from a <b>development/local environment</b>.<br>
                        <span style='color:#ad8b00;'>It is intended <b>for testing purposes only</b>.</span>
                      </div>
                      <hr style='border:none; border-top:1px solid #ffe58f; margin:18px 0 14px 0;'>
                      <div style='color:#444; font-size:0.99em;'>
                        <b>Sent By:</b> {senderDeptDisplay}
                      </div>
                    </td>
                  </tr>
                </table>";
        }

        private MimeMessage CreateMimeMessage(MailRequest request, string subject, string bodyHtml)
        {
            var message = new MimeMessage
            {
                Sender = MailboxAddress.Parse(request.From ?? _mailSettings.EmailFrom)
            };

            AddEmailAddresses(message.To, request.ToEmails);
            AddEmailAddresses(message.Cc, request.CCEmails);

            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = bodyHtml }.ToMessageBody();

            return message;
        }
        private async Task SendMailAsync(MimeMessage email)
        {
            try
            {
                using var smtp = new SmtpClient();
                smtp.SslProtocols = SslProtocols.Tls12;

                await smtp.ConnectAsync(
                    _mailSettings.SmtpHost,
                    _mailSettings.SmtpPort,
                    SecureSocketOptions.StartTls
                ).ConfigureAwait(false);

                // ✅ OAuth Authentication (IMPORTANT CHANGE)
                var accessToken = await GetAccessTokenAsync(CancellationToken.None).ConfigureAwait(false);

                var oauth2 = new SaslMechanismOAuth2(
                    _mailSettings.EmailFrom,
                    accessToken
                );

                await smtp.AuthenticateAsync(oauth2).ConfigureAwait(false);

                await smtp.SendAsync(email).ConfigureAwait(false);

                await smtp.DisconnectAsync(true).ConfigureAwait(false);
            }
            catch (SmtpCommandException ex)
            {
                _logger.LogError(ex,
                    "SMTP command error. StatusCode: {StatusCode}, Response: {Response}",
                    ex.StatusCode, ex.Message);

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected SMTP error");
                throw;
            }
        }
        private async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
        {
            var app = ConfidentialClientApplicationBuilder
                .Create(_mailSettings.ClientId)
                .WithTenantId(_mailSettings.TenantId)
                .WithClientSecret(_mailSettings.ClientSecret)
                .Build();

            var result = await app
                .AcquireTokenForClient(["https://outlook.office365.com/.default"])
                .ExecuteAsync(cancellationToken)
                .ConfigureAwait(false);

            return result.AccessToken;
        }
 
        private void LogMailSuccess(bool isTest, List<string> recipients)
        {
            if (isTest)
                _logger.LogInformation("Test email sent to {Recipients} (Development/Local Environment).", recipients);
            else
                _logger.LogInformation("Email sent successfully to {Recipients}.", recipients);
        }

        private void AddEmailAddresses(InternetAddressList list, IEnumerable<string> addresses)
        {
            if (addresses is null) return;

            var uniqueAddresses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var rawAddresses in addresses)
            {
                if (string.IsNullOrWhiteSpace(rawAddresses))
                    continue;

                foreach (var address in rawAddresses.Split(AddressSeparators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    if (uniqueAddresses.Add(address))
                    {
                        TryAddAddress(list, address);
                    }
                }
            }
        }

        private void TryAddAddress(InternetAddressList list, string address)
        {
            try
            {
                list.Add(MailboxAddress.Parse(address));
            }
            catch (FormatException ex)
            {
                _logger.LogWarning(ex, "Invalid email address: {Address}", address);
            }
        }

        #endregion
    }
}
