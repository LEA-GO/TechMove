using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TechMove.GLMS.Shared.Enums;

namespace TechMove.GLMS.Shared.Models
{
    public class ServiceRequest
    {
        public int Id { get; set; }

        [Required]
        public int ContractId { get; set; }

        [JsonIgnore]
        public Contract? Contract { get; set; }

        [Required]
        [StringLength(250)]
        public string Description { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal CostUsd { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal CostZar { get; set; }

        [Required]
        public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Pending;
    }
}
