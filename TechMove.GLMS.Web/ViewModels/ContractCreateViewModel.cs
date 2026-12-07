using System.ComponentModel.DataAnnotations;
using TechMove.GLMS.Shared.Enums;

namespace TechMove.GLMS.Web.ViewModels
{
    public class ContractCreateViewModel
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

        public IFormFile? SignedAgreementFile { get; set; }
    }
}
