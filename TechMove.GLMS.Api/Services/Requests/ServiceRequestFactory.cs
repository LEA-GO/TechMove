using TechMove.GLMS.Shared.Enums;
using TechMove.GLMS.Shared.Models;

namespace TechMove.GLMS.Api.Services.Requests
{
    public class ServiceRequestFactory : IServiceRequestFactory
    {
        public ServiceRequest Create(Contract contract, string description, decimal costUsd, decimal costZar)
        {
            if (contract == null)
                throw new ArgumentNullException(nameof(contract));

            if (contract.Status == ContractStatus.Expired || contract.Status == ContractStatus.OnHold)
                throw new InvalidOperationException("Service requests cannot be created against expired or on-hold contracts.");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description is required.", nameof(description));

            if (costUsd <= 0 || costZar <= 0)
                throw new ArgumentException("Costs must be greater than zero.");

            return new ServiceRequest
            {
                ContractId = contract.Id,
                Description = description.Trim(),
                CostUsd = costUsd,
                CostZar = costZar,
                Status = ServiceRequestStatus.Pending
            };
        }
    }
}
