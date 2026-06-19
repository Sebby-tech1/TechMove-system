using Microsoft.AspNetCore.Mvc;
using TechMove.API.Data;
using TechMove.Web.Models;


namespace TechMove.API.Controllers
{


    [Route("api/[controller]")]
    [ApiController]

    public class ServiceRequestsController : ControllerBase
    {


        private readonly ApplicationDbContext _context;


        public ServiceRequestsController(
        ApplicationDbContext context)
        {

            _context = context;

        }



        [HttpGet]

        public IActionResult GetRequests()
        {

            var requests =
            _context.ServiceRequests.ToList();


            return Ok(requests);

        }




        [HttpPost]

        public IActionResult CreateRequest(
        ServiceRequest request)
        {


            _context.ServiceRequests.Add(request);

            _context.SaveChanges();


            return Ok(request);

        }



    }

}