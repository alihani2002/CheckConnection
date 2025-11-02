using Microsoft.AspNetCore.Mvc;
using Ping.Application.Services;
using Ping.Domain.Entities;
using Ping.WebUI.Models;

namespace Ping.WebUI.Controllers
{
    public class PingDataController : Controller
    {
        private readonly IPingServices _pingService;
        private readonly IPingLogsServices _pingLogsService;

        public PingDataController(IPingServices pingService, IPingLogsServices pingLogsService)
        {
            _pingService = pingService;
            _pingLogsService = pingLogsService;
        }

        // GET: PingData
        public async Task<IActionResult> Index()
        {
            var list = await _pingService.GetAllAsync();
            return View(list);
        }
        

        // GET: PingData/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var data = await _pingService.GetByIdAsync(id);
            if (data == null) return NotFound();

            // ✅ Get logs for this device
            var logs = await _pingLogsService.GetByPingDataIdAsync(id);

            // Combine device and logs in a single ViewModel
            var viewModel = new PingDataDetailsViewModel
            {
                PingData = data,
                Logs = logs.ToList()
            };

            return View(viewModel);
        }

        // GET: PingData/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PingData/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PingData model)
        {
            if (!ModelState.IsValid) return View(model);

            await _pingService.CreateAsync(model);
            TempData["Success"] = "Ping Data added successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: PingData/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var data = await _pingService.GetByIdAsync(id);
            if (data == null) return NotFound();
            return View(data);
        }

        // POST: PingData/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PingData model)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid) return View(model);

            var success = await _pingService.UpdateAsync(model);
            if (!success) return NotFound();

            TempData["Success"] = "Ping Data updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: PingData/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _pingService.GetByIdAsync(id);
            if (data == null) return NotFound();
            return View(data);
        }

        // POST: PingData/DeleteConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _pingService.DeleteAsync(id);
            TempData["Success"] = "Ping Data deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
