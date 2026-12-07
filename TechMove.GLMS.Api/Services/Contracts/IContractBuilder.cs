using TechMove.GLMS.Shared.Enums;
using TechMove.GLMS.Shared.Models;

namespace TechMove.GLMS.Api.Services.Contracts
{
    public interface IContractBuilder
    {
        IContractBuilder SetClient(int clientId);
        IContractBuilder SetDates(DateTime startDate, DateTime endDate);
        IContractBuilder SetStatus(ContractStatus status);
        IContractBuilder SetServiceLevel(string serviceLevel);
        IContractBuilder SetSignedAgreementPath(string? path);
        Contract Build();
    }
}
