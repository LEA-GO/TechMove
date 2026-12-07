using TechMove.GLMS.Shared.Enums;
using TechMove.GLMS.Shared.Models;

namespace TechMove.GLMS.Api.Services.Contracts
{
    public class ContractBuilder : IContractBuilder
    {
        private int? _clientId;
        private DateTime? _startDate;
        private DateTime? _endDate;
        private ContractStatus? _status;
        private string? _serviceLevel;
        private string? _signedAgreementPath;

        public IContractBuilder SetClient(int clientId)
        {
            _clientId = clientId;
            return this;
        }

        public IContractBuilder SetDates(DateTime startDate, DateTime endDate)
        {
            _startDate = startDate;
            _endDate = endDate;
            return this;
        }

        public IContractBuilder SetStatus(ContractStatus status)
        {
            _status = status;
            return this;
        }

        public IContractBuilder SetServiceLevel(string serviceLevel)
        {
            _serviceLevel = serviceLevel;
            return this;
        }

        public IContractBuilder SetSignedAgreementPath(string? path)
        {
            _signedAgreementPath = path;
            return this;
        }

        public Contract Build()
        {
            if (!_clientId.HasValue || _clientId.Value <= 0)
                throw new InvalidOperationException("Client is required to build a contract.");

            if (!_startDate.HasValue || !_endDate.HasValue)
                throw new InvalidOperationException("Start and end dates are required.");

            if (_endDate.Value < _startDate.Value)
                throw new InvalidOperationException("End date cannot be earlier than start date.");

            if (!_status.HasValue)
                throw new InvalidOperationException("Status is required.");

            if (string.IsNullOrWhiteSpace(_serviceLevel))
                throw new InvalidOperationException("Service level is required.");

            return new Contract
            {
                ClientId = _clientId.Value,
                StartDate = _startDate.Value,
                EndDate = _endDate.Value,
                Status = _status.Value,
                ServiceLevel = _serviceLevel,
                SignedAgreementPath = _signedAgreementPath
            };
        }
    }
}
