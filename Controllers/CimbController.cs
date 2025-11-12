using HtmlAgilityPack;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using System.Text.RegularExpressions;

namespace FxRateTracker.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CimbController : ControllerBase
    {
        private readonly ILogger<CimbController> _logger;

        public CimbController(ILogger<CimbController> logger)
        {
            _logger = logger;
        }

        [HttpGet("sgd/to/myr")]
        public async Task<double> SgdToMyr()
        {
            double result = 0;

            string url = "https://www.cimbclicks.com.sg/sgd-to-myr-business";

            // <input type="hidden" name="ns_Z7_O9A2184149V7306J1RH3VL0SS0_rateList" id="ns_Z7_O9A2184149V7306J1RH3VL0SS0_rateList" value="[3.2068]">
            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/141.0.0.0 Safari/537.36");
            string html = await httpClient.GetStringAsync(url);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            string ns = "";
            var match = Regex.Match(html, @"""(ns_.+?_)""");

            if (match.Success)
            {
                ns = match.Groups[1].Value;
            }

            var id = ns + "rateList";
            var inputNode = doc.DocumentNode.SelectSingleNode($"//input[@id='{id}']");

            if (inputNode != null)
            {
                string value = inputNode.GetAttributeValue("value", "");
                value = value.Substring(1, value.Length - 2);
                result = Convert.ToDouble(value);
            }
            else
            {
                Console.WriteLine("Input element not found.");
            }

            await SendEmailAsync(result);

            return result;
        }

        public async Task SendEmailAsync(double rate)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("CIMB SGD/MYR Rate", "xiaokangggezbj4@gmail.com"));
            message.To.Add(new MailboxAddress("Recipient Name", "leeweikang1220@gmail.com"));
            message.Subject = "Current CIMB SGD/MYR Rate";

            var builder = new BodyBuilder
            {
                TextBody = $"Current CIMB rate of SGD to MYR is {rate}."
            };

            message.Body = builder.ToMessageBody();

            var smtpHost = "smtp.gmail.com";
            var smtpPort = 587;
            var smtpUser = "xiaokangggezbj4@gmail.com";
            var smtpPass = "psvkvrvycwujkwxp";

            using var client = new SmtpClient();
            try
            {
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;

                await client.ConnectAsync(smtpHost, smtpPort, false);
                await client.AuthenticateAsync(smtpUser, smtpPass);

                await client.SendAsync(message);
            }
            finally
            {
                await client.DisconnectAsync(true);
            }
        }
    }
}
