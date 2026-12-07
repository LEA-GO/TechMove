using TechMove.GLMS.Shared.Enums;

namespace TechMove.GLMS.Web.ViewModels
{
    public class ContractFilterViewModel
    {
        public ContractStatus? Status { get; set; }
        public DateTime? StartFrom { get; set; }
        public DateTime? EndTo { get; set; }
    }
}
