using TechMove.GLMS.Shared.Models;

namespace TechMove.GLMS.Api.Services.Requests
{
    public interface IServiceRequestFactory
    {
        ServiceRequest Create(Contract contract, string description, decimal costUsd, decimal costZar);
    }
}
