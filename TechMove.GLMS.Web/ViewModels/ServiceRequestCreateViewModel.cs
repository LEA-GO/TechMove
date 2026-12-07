using System.ComponentModel.DataAnnotations;

namespace TechMove.GLMS.Web.ViewModels
{
    public class ServiceRequestCreateViewModel
    {
        [Required]
        public int ContractId { get; set; }

        [Required]
        [StringLength(250)]
        public string Description { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal CostUsd { get; set; }

        public decimal CostZar { get; set; }
    }
}
