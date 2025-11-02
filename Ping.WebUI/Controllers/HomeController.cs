using Microsoft.AspNetCore.Mvc;
using Ping.Application.Services;
using System.Diagnostics;

namespace Ping.WebUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IPingServices _pingServices;

        public HomeController(ILogger<HomeController> logger, IPingServices pingServices)
        {
            _logger = logger;
            _pingServices = pingServices;
        }

        public async Task<IActionResult> Index()
        {
            // Update all IPs before displaying
            await _pingServices.CheckAndUpdateAllAsync();

            var pings = await _pingServices.GetAllAsync();
            return View(pings);
        }


        // Details – show device info and connection history
        public async Task<IActionResult> Details(int id)
        {
            var pingData = await _pingServices.GetByIdAsync(id);
            if (pingData == null)
                return NotFound();

            return View(pingData);
        }

        // GET: PingData/AllLogs
        public async Task<IActionResult> AllLogs()
        {
            var logs = await _pingServices.GetAllLogsAsync();
            return View(logs);
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
