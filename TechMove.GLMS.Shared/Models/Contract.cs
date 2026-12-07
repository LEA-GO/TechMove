using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TechMove.GLMS.Shared.Enums;

namespace TechMove.GLMS.Shared.Models
{
    public class Contract
    {
        public int Id { get; set; }

        [Required]
        public int ClientId { get; set; }

        [JsonIgnore]
        public Client? Client { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        public ContractStatus Status { get; set; }

        [Required]
        [StringLength(50)]
        public string ServiceLevel { get; set; } = string.Empty;

        [StringLength(260)]
        public string? SignedAgreementPath { get; set; }

        [JsonIgnore]
        public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    }
}
