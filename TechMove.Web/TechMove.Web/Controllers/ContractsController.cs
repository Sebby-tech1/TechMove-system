using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.IO;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechMove.Web.Data;
using TechMove.Web.Models;
using System.Linq;

namespace TechMove.Web.Controllers
{
    public class ContractsController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ContractsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, ContractStatus? status)
        {
            //Store filter values for the view
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.Status = status;
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(ContractStatus)).Cast<ContractStatus>()
                .Select(s => new { Value = (int)s, Text = s.ToString() }),
                "Value", "Text", (int?)status);

           // var contract = await _context.Contracts
                IQueryable<Contract> contract = _context.Contracts
                .Include(c => c.Client);
                //.AsQueryable();

            //Apply filters
            if (startDate.HasValue)
            
                contract = contract.Where(c => c.StartDate >= startDate.Value);
            
            if (endDate.HasValue)
            
                contract = contract.Where(c => c.EndDate <= endDate.Value);
            
            if (status.HasValue)
            
                contract = contract.Where(c => c.Status == status.Value);
            

            //Apply status filter
            if (status.HasValue)
            
                contract = contract.Where(c => c.Status == status.Value);
            

            var result = await contract.ToListAsync();

            return View(result);
        }

    


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contract = _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contract == null)
            {
                return NotFound();
            }
            return View(contract);
        }

        public IActionResult Create()
        {
            ViewBag.ClientId = new SelectList(_context.Clients, "Id", "Name");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contract contract, IFormFile? SignedAgreementFile)
        {
            ModelState.Remove("Client");
            ModelState.Remove("ServiceRequest");

            if ( SignedAgreementFile != null && SignedAgreementFile.Length > 0)
            {
                // Validate file type
                var allowedExtensions = new[] { ".pdf" };
                var fileExtension = Path.GetExtension(SignedAgreementFile.FileName).ToLower();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    ModelState.AddModelError("", $"Invalid file type '{fileExtension}'. Only PDF files are allowed.");

                    ViewBag.ClientId = new SelectList(_context.Clients, "Id", "Name");
                    return View(contract);
                }

                //validate MIME type for additional security
                if (SignedAgreementFile.ContentType != "application/pdf")
                {
                    ModelState.AddModelError("", $"Invalid file format. Only PDF files are allowed.");

                    ViewBag.ClientId = new SelectList(_context.Clients, "Id", "Name");
                    return View(contract);
                }
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");

                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + "_"
                    + SignedAgreementFile.FileName;

                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await SignedAgreementFile.CopyToAsync(stream);
                }
                contract.SignedAgreementPath = "/uploads/" + uniqueFileName;
            }

            if (ModelState.IsValid)
            {
                _context.Add(contract);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.ClientId = new SelectList(_context.Clients, "Id", "Name");
            return View(contract);
        }

        
        public async Task <IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contract = await _context.Contracts.FindAsync(id);

            if (contract == null)
            {
                return NotFound();
            }

            ViewData["ClientId"] = new SelectList(
                _context.Clients, "Id", "Name", 
                contract.ClientId);

            return View(contract);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contract contract)
        {
            if (id != contract.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(contract);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(contract);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contract = await _context.Contracts.Include(c => c.Client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contract == null)
            {
                return NotFound();
            }
            return View(contract);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);

            if (contract != null)
            {
                _context.Contracts.Remove(contract);

                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Download(int id)
        {
            var contract = _context.Contracts.Find(id);

            if (contract == null || contract.SignedAgreementPath == null)
            {
                return NotFound("Contract or path is null");
            }

            var relativePath = contract.SignedAgreementPath.TrimStart('/').Replace('/', '\\');
                var filePath = Path.Combine(
                   _webHostEnvironment.WebRootPath,contract.SignedAgreementPath.TrimStart('/'));

            System.Diagnostics.Debug.WriteLine($"Looking for file at: {filePath}");
            System.Diagnostics.Debug.WriteLine($"File exists: {System.IO.File.Exists(filePath)}");

                if (!System.IO.File.Exists(filePath))
                    return NotFound($"File not found at: {filePath}");

                var fileBytes = System.IO.File.ReadAllBytes(filePath);

                return File(fileBytes, "application/octet-stream",
                    Path.GetFileName(filePath));
            }
        }
    }

