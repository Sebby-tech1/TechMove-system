using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechMove.Web.Data;
using TechMove.Web.Models;
using TechMove.Web.Services;
using Newtonsoft.Json;

namespace TechMove.Web.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly TechMoveApiService _api;

        private readonly ApplicationDbContext _context;

        private readonly CurrencyService _currencyService;

        public ServiceRequestsController(
            ApplicationDbContext context,
            CurrencyService currencyService,
            TechMoveApiService api)
        {
            _context = context;
            _currencyService = currencyService;
            _api = api;
        }
       

        public async Task<IActionResult> Index()
{
    var requests = await _api.GetRequests();
    return View(requests);
}

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var request = await _context.ServiceRequests
                .Include(s => s.Contract)
                .FirstOrDefaultAsync(m => m.ServiceRequestId == id);

            if (request == null)
            {
                return NotFound();
            }
            return View(request);
        }

        public IActionResult Create()
        {
            ViewData["ContractId"] = new SelectList(
                _context.Contracts,
                "Id", "Id");

            return View();
        }

        private async Task<decimal> GetUSDToZARRate()
        {
            try
            {
                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(5);

                var response = await client.GetStringAsync(
                    "https//open.er-api.com/v6/latest/USD");

                var data = JsonConvert.DeserializeObject<dynamic>(response);
                decimal rate = (decimal)data["rate"]["ZAR"];
                return rate;
            }
            catch
            {
                return 18.50m;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequest request)
        {
            ModelState.Remove("Contract");

            

            
            var contract = await _context.Contracts
                .FindAsync(request.ContractId);

            if (contract == null)
            {
                ModelState.AddModelError("", "contract not found.");
            }

            else
            {
                if (contract.Status == ContractStatus.Expired || contract.Status == ContractStatus.OnHold)

                {
                    ModelState.AddModelError("", 
                        "Cannot create service request for expired/on-hold contract.");
                }
            }

            decimal exchangeRate = await GetUSDToZARRate();

            request.DollarCost = request.USDCost;
            request.LocalCost = request.USDCost * exchangeRate;
            request.Cost = request.LocalCost;


            if (ModelState.IsValid)
            {

                _context.Add(request);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["ContractId"] = new SelectList(
                _context.Contracts, "Id", "Id", request.ContractId);

            return View(request);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var request = await _context.ServiceRequests.FindAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            ViewData["ContractId"] = new SelectList(
                _context.Contracts,
                "Id", "Id", request.ContractId);

            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ServiceRequest request)
        {
            if (id != request.ContractId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(request);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            return View(request);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var request = await _context.ServiceRequests.Include(s => s.Contract)
                .FirstOrDefaultAsync(m => m.ServiceRequestId == id);

            if (request == null)
            {
                return NotFound();
            }

            return View(request);
    }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var request = await _context.ServiceRequests.FindAsync(id);

            if(request != null)
            {
                _context.ServiceRequests.Remove(request);

                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        
}
}
