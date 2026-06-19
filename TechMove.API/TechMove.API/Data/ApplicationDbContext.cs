using Microsoft.EntityFrameworkCore;
using TechMove.API.Models;
using TechMove.Web.Models;


namespace TechMove.API.Data
{

    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {

        }


        public DbSet<ServiceRequest> ServiceRequests { get; set; }

        public DbSet<Contract> Contracts { get; set; }

	public DbSet<Client> Clients { get; set; }

       


    }

}