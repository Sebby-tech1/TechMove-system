using NUnit.Framework;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechMove.Web.Models
{
    public class Contract
    {
        public int Id { get; set; }

        [Required]
        public int ClientId { get; set; }

        [ForeignKey("ClientId")]
        public Client? Client { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public ContractStatus Status { get; set; }

        [Required]
        public ServiceLevelType ServiceLevel { get; set; }

        //PDF File
        public string? SignedAgreementPath { get; set; }

        public ICollection<ServiceRequest> ServiceRequest { get; set; } = new List<ServiceRequest>();

    }
}
