using System.Globalization;
using Kabsolah.Api.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Kabsolah.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PharmacyController : ControllerBase
    {
        private readonly IStringLocalizer<SharedResources> _localizer;

        public PharmacyController(IStringLocalizer<SharedResources> localizer)
        {
            _localizer = localizer;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var message = _localizer["PharmacyRegistered"];
            var lang = CultureInfo.CurrentCulture.Name; // مثلاً: "ar" أو "en"

            return Ok(new
            {
                Message = message,
                Language = lang,
                IsRightToLeft = lang.StartsWith("ar")
            });
        }
    }
}
