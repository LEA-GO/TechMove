using System.ComponentModel.DataAnnotations;
using TechMove.GLMS.Shared.Enums;

namespace TechMove.GLMS.Shared.DTOs
{
    public class ContractDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ContractStatus Status { get; set; }
        public string ServiceLevel { get; set; } = string.Empty;
        public string? SignedAgreementPath { get; set; }
        public int ServiceRequestCount { get; set; }
    }

    public class ContractDetailsDto : ContractDto
    {
        public List<ServiceRequestDto> ServiceRequests { get; set; } = new();
    }

    public class CreateContractDto
    {
        [Required]
        public int ClientId { get; set; }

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

        public string? SignedAgreementPath { get; set; }
    }

    public class ContractStatusUpdateDto
    {
        [Required]
        public ContractStatus Status { get; set; }
    }

    public class ContractFilterDto
    {
        public ContractStatus? Status { get; set; }
        public DateTime? StartFrom { get; set; }
        public DateTime? EndTo { get; set; }
    }
}
