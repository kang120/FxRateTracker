using FxRateTracker.Services;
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
        private readonly CimbService _cimbService;

        public CimbController(ILogger<CimbController> logger, CimbService cimbService)
        {
            _logger = logger;
            _cimbService = cimbService;
        }

        [HttpGet("sgd/to/myr")]
        public async Task<double> SgdToMyr()
        {
            return await _cimbService.SgdToMyr();
        }
    }
}
