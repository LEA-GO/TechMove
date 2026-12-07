using FluentAssertions;
using TechMove.GLMS.Api.Services.Requests;
using TechMove.GLMS.Shared.Enums;
using TechMove.GLMS.Shared.Models;

namespace TechMove.GLMS.Tests
{
    public class ServiceRequestFactoryTests
    {
        [Fact]
        public void Create_ShouldThrow_WhenContractIsExpired()
        {
            var factory = new ServiceRequestFactory();
            var contract = new Contract
            {
                Id = 1,
                Status = ContractStatus.Expired,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(5),
                ServiceLevel = "Gold"
            };

            Action action = () => factory.Create(contract, "Urgent delivery issue", 100m, 1850m);

            action.Should().Throw<InvalidOperationException>()
                .WithMessage("*expired or on-hold*");
        }

        [Fact]
        public void Create_ShouldThrow_WhenContractIsOnHold()
        {
            var factory = new ServiceRequestFactory();
            var contract = new Contract
            {
                Id = 2,
                Status = ContractStatus.OnHold,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(10),
                ServiceLevel = "Standard"
            };

            Action action = () => factory.Create(contract, "Support request", 50m, 925m);

            action.Should().Throw<InvalidOperationException>()
                .WithMessage("*expired or on-hold*");
        }

        [Fact]
        public void Create_ShouldThrow_WhenDescriptionIsEmpty()
        {
            var factory = new ServiceRequestFactory();
            var contract = new Contract
            {
                Id = 3,
                Status = ContractStatus.Active,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(10),
                ServiceLevel = "Premium"
            };

            Action action = () => factory.Create(contract, "", 50m, 925m);

            action.Should().Throw<ArgumentException>()
                .WithMessage("*Description is required*");
        }

        [Fact]
        public void Create_ShouldThrow_WhenCostsAreInvalid()
        {
            var factory = new ServiceRequestFactory();
            var contract = new Contract
            {
                Id = 4,
                Status = ContractStatus.Active,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(10),
                ServiceLevel = "Premium"
            };

            Action action = () => factory.Create(contract, "Service request", 0m, 0m);

            action.Should().Throw<ArgumentException>()
                .WithMessage("*Costs must be greater than zero*");
        }

        [Fact]
        public void Create_ShouldCreateServiceRequest_WhenContractIsValid()
        {
            var factory = new ServiceRequestFactory();
            var contract = new Contract
            {
                Id = 5,
                Status = ContractStatus.Active,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(10),
                ServiceLevel = "Gold"
            };

            var result = factory.Create(contract, "Urgent shipment rerouting", 100m, 1850m);

            result.Should().NotBeNull();
            result.ContractId.Should().Be(5);
            result.Description.Should().Be("Urgent shipment rerouting");
            result.CostUsd.Should().Be(100m);
            result.CostZar.Should().Be(1850m);
            result.Status.Should().Be(ServiceRequestStatus.Pending);
        }
    }
}
