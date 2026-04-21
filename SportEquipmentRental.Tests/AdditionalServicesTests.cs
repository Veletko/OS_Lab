using Moq;
using SportEquipmentRental.Interfaces;
using SportEquipmentRental.Models;
using SportEquipmentRental.Services;
using Xunit;

namespace SportEquipmentRental.Tests;

/// <summary>
/// Тесты дополнительных услуг для EquipmentRentalCalculator
/// </summary>
public class AdditionalServicesTests
{
    private readonly Mock<ISetupPriceService> _setupServiceMock;
    private readonly Mock<IInsuranceCalculator> _insuranceCalculatorMock;
    private readonly Mock<IDepositService> _depositServiceMock;
    private readonly EquipmentRentalCalculator _calculator;

    public AdditionalServicesTests()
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
    public void CalculateRentalCost_WithSetup_AddsSetupFee()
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

        var result = _calculator.CalculateRentalCost(order);

        Assert.Equal(500 + 500, result.TotalCost);
        Assert.Equal(500, result.SetupFee);
    }

    [Fact]
    public void CalculateRentalCost_WithInsurance_AddsInsuranceFee()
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

        var result = _calculator.CalculateRentalCost(order);

        Assert.Equal(500 + 100, result.TotalCost);
        Assert.Equal(100, result.InsuranceFee);
    }

    [Fact]
    public void CalculateRentalCost_PremiumGrade_IncludesDeposit()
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

        var result = _calculator.CalculateRentalCost(order);

        Assert.Equal(1000 + 5000, result.TotalCost);
        Assert.Equal(5000, result.DepositAmount);
    }

    [Fact]
    public void CalculateRentalCost_AllServices_Premium_IncludesAllFees()
    {
        var order = new RentalOrder
        {
            Category = "Skis",
            Hours = 24,
            Grade = EquipmentGrade.Premium,
            Quantity = 1,
            Season = "Peak",
            RequiresSetup = true,
            RequiresInsurance = true
        };

        var result = _calculator.CalculateRentalCost(order);

        var baseCost = 24 * 50 * 2.0m * 1.2m;
        var discounted = baseCost * 0.9m;
        var total = discounted + 500 + 100 + 5000;
        Assert.Equal(total, result.TotalCost);
        Assert.Equal(500, result.SetupFee);
        Assert.Equal(100, result.InsuranceFee);
        Assert.Equal(5000, result.DepositAmount);
    }
}
