using Moq;
using SportEquipmentRental.Interfaces;
using SportEquipmentRental.Models;
using SportEquipmentRental.Services;
using Xunit;

namespace SportEquipmentRental.Tests;

/// <summary>
/// Негативные тесты для EquipmentRentalCalculator
/// </summary>
public class NegativeTests
{
    private readonly Mock<ISetupPriceService> _setupServiceMock;
    private readonly Mock<IInsuranceCalculator> _insuranceCalculatorMock;
    private readonly Mock<IDepositService> _depositServiceMock;
    private readonly EquipmentRentalCalculator _calculator;

    public NegativeTests()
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
    public void CalculateRentalCost_InvalidCategory_ThrowsException()
    {
        var order = new RentalOrder
        {
            Category = "Unknown",
            Hours = 10,
            Grade = EquipmentGrade.Basic,
            Quantity = 1,
            Season = "Regular",
            RequiresSetup = false,
            RequiresInsurance = false
        };

        Assert.Throws<ArgumentException>(() => _calculator.CalculateRentalCost(order));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(721)]
    public void CalculateRentalCost_InvalidHours_ThrowsException(int hours)
    {
        var order = new RentalOrder
        {
            Category = "Skis",
            Hours = hours,
            Grade = EquipmentGrade.Basic,
            Quantity = 1,
            Season = "Regular",
            RequiresSetup = false,
            RequiresInsurance = false
        };

        Assert.Throws<ArgumentException>(() => _calculator.CalculateRentalCost(order));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void CalculateRentalCost_InvalidQuantity_ThrowsException(int quantity)
    {
        var order = new RentalOrder
        {
            Category = "Skis",
            Hours = 10,
            Grade = EquipmentGrade.Basic,
            Quantity = quantity,
            Season = "Regular",
            RequiresSetup = false,
            RequiresInsurance = false
        };

        Assert.Throws<ArgumentException>(() => _calculator.CalculateRentalCost(order));
    }

    [Fact]
    public void CalculateRentalCost_InvalidSeason_ThrowsException()
    {
        var order = new RentalOrder
        {
            Category = "Skis",
            Hours = 10,
            Grade = EquipmentGrade.Basic,
            Quantity = 1,
            Season = "Unknown",
            RequiresSetup = false,
            RequiresInsurance = false
        };

        Assert.Throws<ArgumentException>(() => _calculator.CalculateRentalCost(order));
    }

    [Fact]
    public void CalculateRentalCost_NullOrder_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _calculator.CalculateRentalCost(null!));
    }
}
