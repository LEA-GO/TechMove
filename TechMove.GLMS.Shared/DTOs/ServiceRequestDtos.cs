using System.ComponentModel.DataAnnotations;
using TechMove.GLMS.Shared.Enums;

namespace TechMove.GLMS.Shared.DTOs
{
    public class ServiceRequestDto
    {
        public int Id { get; set; }
        public int ContractId { get; set; }
        public string ContractDisplay { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal CostUsd { get; set; }
        public decimal CostZar { get; set; }
        public ServiceRequestStatus Status { get; set; }
    }

    public class CreateServiceRequestDto
    {
        [Required]
        public int ContractId { get; set; }

        [Required]
        [StringLength(250)]
        public string Description { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal CostUsd { get; set; }
    }
}
