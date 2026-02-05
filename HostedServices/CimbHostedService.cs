using FxRateTracker.Models;
using FxRateTracker.Services;
using MailKit.Net.Smtp;
using MimeKit;
using System.Timers;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace IfmApi.Services
{
    public class CimbHostedService : IHostedService, IDisposable
    {
        private readonly IConfiguration _config;
        private readonly System.Timers.Timer _timer;
        private readonly CimbService _cimbService;

        public CimbHostedService(ILogger<CimbHostedService> logger, IConfiguration config, CimbService cimbService)
        {
            _config = config;
            _cimbService = cimbService;

            _timer = new System.Timers.Timer();
            _timer.Elapsed += timer_Elapsed;
            _timer.Interval = 5000;
        }

        private async void timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                _timer.Stop();

                var rate = await _cimbService.SgdToMyr();
                await SendEmailAsync(rate);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Notice Expiry Monitor Execution Failed. Message: {0}, StackTrace:{1}", ex.Message, ex.StackTrace);
            }
            finally
            {
                _timer.Start();
            }
        }

        public async Task SendEmailAsync(double rate)
        {
            string textBody = $"Current CIMB rate of SGD to MYR is {rate}.";
            Console.WriteLine(textBody);

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("CIMB SGD/MYR Rate", "xiaokangggezbj4@gmail.com"));
            message.Subject = "Current CIMB SGD/MYR Rate";

            var builder = new BodyBuilder
            {
                TextBody = textBody
            };

            message.Body = builder.ToMessageBody();

            var smtpHost = "smtp.gmail.com";
            var smtpPort = 587;
            var smtpUser = "xiaokangggezbj4@gmail.com";
            var smtpPass = "psvkvrvycwujkwxp";


            List<Receiver> receivers = _config.GetSection("App:Receivers").Get<List<Receiver>>();
            foreach (var receiver in receivers)
            {
                if(rate >= receiver.TargetRate)
                {
                    message.To.Add(new MailboxAddress(receiver.Name, receiver.Email));
                }
            }

            using var client = new SmtpClient();
            try
            {
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;

                await client.ConnectAsync(smtpHost, smtpPort, false);
                await client.AuthenticateAsync(smtpUser, smtpPass);

                await client.SendAsync(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fail to send email.", ex);
            }
            finally
            {
                await client.DisconnectAsync(true);
            }
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _timer?.Start();
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Stop();
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}
