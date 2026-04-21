using Moq;
using SportEquipmentRental.Interfaces;
using SportEquipmentRental.Models;
using SportEquipmentRental.Services;
using Xunit;

namespace SportEquipmentRental.Tests;

/// <summary>
/// Позитивные тесты для EquipmentRentalCalculator
/// </summary>
public class PositiveTests
{
    private readonly Mock<ISetupPriceService> _setupServiceMock;
    private readonly Mock<IInsuranceCalculator> _insuranceCalculatorMock;
    private readonly Mock<IDepositService> _depositServiceMock;
    private readonly EquipmentRentalCalculator _calculator;

    public PositiveTests()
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
    public void CalculateRentalCost_RegularOrder_ReturnsCorrectTotal()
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

        var result = _calculator.CalculateRentalCost(order);

        Assert.Equal(500m, result.TotalCost);
        Assert.Equal(500m, result.BaseCost);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal(0m, result.SetupFee);
        Assert.Equal(0m, result.InsuranceFee);
        Assert.Equal(0m, result.DepositAmount);
    }

    [Fact]
    public void CalculateRentalCost_MaxRentalHours_AppliesDiscount()
    {
        var order = new RentalOrder
        {
            Category = "Bicycle",
            Hours = 720,
            Grade = EquipmentGrade.Standard,
            Quantity = 1,
            Season = "Peak",
            RequiresSetup = false,
            RequiresInsurance = false
        };

        var result = _calculator.CalculateRentalCost(order);

        var expectedBase = 720 * 30 * 1.5m * 1.2m;
        var expectedDiscounted = expectedBase * 0.8m;
        Assert.Equal(expectedDiscounted, result.TotalCost);
        Assert.Equal(expectedBase, result.BaseCost);
        Assert.Equal(expectedBase - expectedDiscounted, result.DiscountAmount);
    }

    [Fact]
    public void CalculateRentalCost_MinRentalHours_Premium_IncludesDeposit()
    {
        var order = new RentalOrder
        {
            Category = "Tent",
            Hours = 2,
            Grade = EquipmentGrade.Premium,
            Quantity = 1,
            Season = "OffPeak",
            RequiresSetup = false,
            RequiresInsurance = false
        };

        var result = _calculator.CalculateRentalCost(order);

        var expectedRental = 2 * 20 * 2.0m * 0.8m;
        Assert.Equal(expectedRental + 5000m, result.TotalCost);
    }

    [Fact]
    public void CalculateRentalCost_MaxQuantity_CalculatesCorrectly()
    {
        var order = new RentalOrder
        {
            Category = "Snowboard",
            Hours = 24,
            Grade = EquipmentGrade.Basic,
            Quantity = 10,
            Season = "Regular",
            RequiresSetup = false,
            RequiresInsurance = false
        };

        var result = _calculator.CalculateRentalCost(order);

        var expectedBase = 24 * 60 * 10;
        var expectedDiscounted = expectedBase * 0.9m;
        Assert.Equal(expectedDiscounted, result.TotalCost);
    }

    [Theory]
    [InlineData("Skis", 50)]
    [InlineData("Snowboard", 60)]
    [InlineData("Kayak", 40)]
    [InlineData("Bicycle", 30)]
    [InlineData("Tent", 20)]
    public void CalculateRentalCost_AllCategories_ReturnCorrectBaseRate(string category, decimal expectedRate)
    {
        var order = new RentalOrder
        {
            Category = category,
            Hours = 2,
            Grade = EquipmentGrade.Basic,
            Quantity = 1,
            Season = "Regular",
            RequiresSetup = false,
            RequiresInsurance = false
        };

        var result = _calculator.CalculateRentalCost(order);

        Assert.Equal(2 * expectedRate, result.TotalCost);
    }

    [Theory]
    [InlineData(EquipmentGrade.Basic, 1.0)]
    [InlineData(EquipmentGrade.Standard, 1.5)]
    [InlineData(EquipmentGrade.Premium, 2.0)]
    public void CalculateRentalCost_AllGrades_ApplyCorrectCoefficient(EquipmentGrade grade, decimal coeff)
    {
        var order = new RentalOrder
        {
            Category = "Skis",
            Hours = 2,
            Grade = grade,
            Quantity = 1,
            Season = "Regular",
            RequiresSetup = false,
            RequiresInsurance = false
        };

        var result = _calculator.CalculateRentalCost(order);

        var expectedRental = 2 * 50 * coeff;
        var expectedDeposit = grade == EquipmentGrade.Premium ? 5000m : 0m;
        Assert.Equal(expectedRental + expectedDeposit, result.TotalCost);
    }

    [Theory]
    [InlineData("OffPeak", 0.8)]
    [InlineData("Regular", 1.0)]
    [InlineData("Peak", 1.2)]
    public void CalculateRentalCost_AllSeasons_ApplyCorrectCoefficient(string season, decimal coeff)
    {
        var order = new RentalOrder
        {
            Category = "Skis",
            Hours = 2,
            Grade = EquipmentGrade.Basic,
            Quantity = 1,
            Season = season,
            RequiresSetup = false,
            RequiresInsurance = false
        };

        var result = _calculator.CalculateRentalCost(order);

        Assert.Equal(2 * 50 * coeff, result.TotalCost);
    }
}
