using Moq;
using SportEquipmentRental.Interfaces;
using SportEquipmentRental.Models;
using SportEquipmentRental.Services;
using Xunit;

namespace SportEquipmentRental.Tests;

/// <summary>
/// Тесты с верификацией вызовов моков для EquipmentRentalCalculator
/// </summary>
public class MockVerificationTests
{
    private readonly Mock<ISetupPriceService> _setupServiceMock;
    private readonly Mock<IInsuranceCalculator> _insuranceCalculatorMock;
    private readonly Mock<IDepositService> _depositServiceMock;
    private readonly EquipmentRentalCalculator _calculator;

    public MockVerificationTests()
    {
        _setupServiceMock = new Mock<ISetupPriceService>();
        _insuranceCalculatorMock = new Mock<IInsuranceCalculator>();
        _depositServiceMock = new Mock<IDepositService>();

        _setupServiceMock.Setup(s => s.GetSetupFee(It.IsAny<string>())).Returns(500m);
        _insuranceCalculatorMock.Setup(i => i.CalculateInsurance(It.IsAny<string>(), It.IsAny<int>())).Returns(100m);
        _depositServiceMock.Setup(d => d.GetDepositAmount(It.IsAny<string>(), "Premium")).Returns(5000m);

        _calculator = new EquipmentRentalCalculator(
            _setupServiceMock.Object,
            _insuranceCalculatorMock.Object,
            _depositServiceMock.Object);
    }

    [Fact]
    public void CalculateRentalCost_WithSetup_CallsGetSetupFeeOnce()
    {
        var order = new RentalOrder
        {
            Category = "Skis",
            Hours = 10,
            Grade = EquipmentGrade.Basic,
            Quantity = 1,
            Season = "Regular",
            RequiresSetup = true,
            RequiresInsurance = false
        };

        _calculator.CalculateRentalCost(order);

        _setupServiceMock.Verify(s => s.GetSetupFee("Skis"), Times.Once);
    }

    [Fact]
    public void CalculateRentalCost_WithSetupForNonApplicableCategory_DoesNotCallGetSetupFee()
    {
        var order = new RentalOrder
        {
            Category = "Bicycle",
            Hours = 10,
            Grade = EquipmentGrade.Basic,
            Quantity = 1,
            Season = "Regular",
            RequiresSetup = true,
            RequiresInsurance = false
        };

        _calculator.CalculateRentalCost(order);

        _setupServiceMock.Verify(s => s.GetSetupFee(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void CalculateRentalCost_WithInsurance_CallsCalculateInsuranceOnce()
    {
        var order = new RentalOrder
        {
            Category = "Skis",
            Hours = 10,
            Grade = EquipmentGrade.Basic,
            Quantity = 1,
            Season = "Regular",
            RequiresSetup = false,
            RequiresInsurance = true
        };

        _calculator.CalculateRentalCost(order);

        _insuranceCalculatorMock.Verify(i => i.CalculateInsurance("Skis", 10), Times.Once);
    }

    [Fact]
    public void CalculateRentalCost_WithoutInsurance_DoesNotCallCalculateInsurance()
    {
        var order = new RentalOrder
        {
            Category = "Skis",
            Hours = 10,
            Grade = EquipmentGrade.Basic,
            Quantity = 1,
            Season = "Regular",
            RequiresSetup = false,
            RequiresInsurance = false
        };

        _calculator.CalculateRentalCost(order);

        _insuranceCalculatorMock.Verify(i => i.CalculateInsurance(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void CalculateRentalCost_PremiumGrade_CallsGetDepositAmountOnce()
    {
        var order = new RentalOrder
        {
            Category = "Skis",
            Hours = 10,
            Grade = EquipmentGrade.Premium,
            Quantity = 1,
            Season = "Regular",
            RequiresSetup = false,
            RequiresInsurance = false
        };

        _calculator.CalculateRentalCost(order);

        _depositServiceMock.Verify(d => d.GetDepositAmount("Skis", "Premium"), Times.Once);
    }

    [Fact]
    public void CalculateRentalCost_NonPremiumGrade_DoesNotCallGetDepositAmount()
    {
        var order = new RentalOrder
        {
            Category = "Skis",
            Hours = 10,
            Grade = EquipmentGrade.Basic,
            Quantity = 1,
            Season = "Regular",
            RequiresSetup = false,
            RequiresInsurance = false
        };

        _calculator.CalculateRentalCost(order);

        _depositServiceMock.Verify(d => d.GetDepositAmount(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }
}
