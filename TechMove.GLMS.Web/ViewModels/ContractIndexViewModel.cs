using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Web.ViewModels
{
    public class ContractIndexViewModel
    {
        public ContractFilterViewModel Filter { get; set; } = new();
        public IEnumerable<ContractDto> Contracts { get; set; } = new List<ContractDto>();
    }
}
