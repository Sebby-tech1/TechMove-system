using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechMove.Web.Models
{
    public class ServiceRequest
    {
        public int ServiceRequestId { get; set; }

        [Required]
        public int ContractId { get; set; }

        [ForeignKey("ContractId")]
        public Contract? Contract { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;
        // USD entered by user
        public decimal USDCost { get; set; }
        // Convert ZAR amount
        public decimal Cost { get; set; }
        public decimal DollarCost { get; set; }
        public decimal LocalCost { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}


