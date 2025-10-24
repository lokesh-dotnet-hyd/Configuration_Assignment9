using Configuration_Assignment9.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Configuration_Assignment9.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigurationController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly AppSettings _appSettings;

        public ConfigurationController(IConfiguration configuration, IOptions<AppSettings> appSettings)
        {
            _configuration = configuration;
            _appSettings = appSettings.Value; // ✅ Access actual values from options
        }

        [HttpGet("using-interface")]
        public IActionResult GetUsingInterface()
        {
            var appName = _configuration["AppSettings:ApplicationName"];
            var version = _configuration["AppSettings:Version"];
            var maxItems = _configuration["AppSettings:MaxItems"];

            var result = new
            {
                ApplicationName = appName,
                Version = version,
                MaxItems = maxItems
            };

            return Ok(result);
        }

        [HttpGet("using-appsettings")]
        public IActionResult GetUsingAppSettings()
        {
            var result = new
            {
                ApplicationName = _appSettings.ApplicationName,
                Version = _appSettings.Version,
                MaxItems = _appSettings.MaxItems
            };

            return Ok(result);
        }
    }
}
