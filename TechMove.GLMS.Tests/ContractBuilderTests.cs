using FluentAssertions;
using TechMove.GLMS.Api.Services.Contracts;
using TechMove.GLMS.Shared.Enums;

namespace TechMove.GLMS.Tests
{
    public class ContractBuilderTests
    {
        [Fact]
        public void Build_ShouldThrow_WhenClientIsMissing()
        {
            var builder = new ContractBuilder();

            Action action = () => builder
                .SetDates(DateTime.Today, DateTime.Today.AddDays(10))
                .SetStatus(ContractStatus.Active)
                .SetServiceLevel("Premium")
                .Build();

            action.Should().Throw<InvalidOperationException>()
                .WithMessage("*Client is required*");
        }

        [Fact]
        public void Build_ShouldThrow_WhenEndDateIsEarlierThanStartDate()
        {
            var builder = new ContractBuilder();

            Action action = () => builder
                .SetClient(1)
                .SetDates(DateTime.Today, DateTime.Today.AddDays(-1))
                .SetStatus(ContractStatus.Active)
                .SetServiceLevel("Premium")
                .Build();

            action.Should().Throw<InvalidOperationException>()
                .WithMessage("*End date cannot be earlier than start date*");
        }

        [Fact]
        public void Build_ShouldThrow_WhenServiceLevelIsMissing()
        {
            var builder = new ContractBuilder();

            Action action = () => builder
                .SetClient(1)
                .SetDates(DateTime.Today, DateTime.Today.AddDays(7))
                .SetStatus(ContractStatus.Active)
                .SetServiceLevel("")
                .Build();

            action.Should().Throw<InvalidOperationException>()
                .WithMessage("*Service level is required*");
        }

        [Fact]
        public void Build_ShouldCreateContract_WhenValuesAreValid()
        {
            var builder = new ContractBuilder();

            var contract = builder
                .SetClient(1)
                .SetDates(DateTime.Today, DateTime.Today.AddDays(30))
                .SetStatus(ContractStatus.Active)
                .SetServiceLevel("Gold")
                .SetSignedAgreementPath("uploads/test.pdf")
                .Build();

            contract.ClientId.Should().Be(1);
            contract.Status.Should().Be(ContractStatus.Active);
            contract.ServiceLevel.Should().Be("Gold");
            contract.SignedAgreementPath.Should().Be("uploads/test.pdf");
        }
    }
}
