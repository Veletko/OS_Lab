using Moq;
using SportEquipmentRental.Interfaces;
using SportEquipmentRental.Models;
using SportEquipmentRental.Services;
using Xunit;

namespace SportEquipmentRental.Tests;

/// <summary>
/// Тесты граничных значений для EquipmentRentalCalculator
/// </summary>
public class BoundaryTests
{
    private readonly Mock<ISetupPriceService> _setupServiceMock;
    private readonly Mock<IInsuranceCalculator> _insuranceCalculatorMock;
    private readonly Mock<IDepositService> _depositServiceMock;
    private readonly EquipmentRentalCalculator _calculator;

    public BoundaryTests()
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

    [Theory]
    [InlineData(23, 1.0)]
    [InlineData(24, 0.9)]
    [InlineData(25, 0.9)]
    [InlineData(167, 0.9)]
    [InlineData(168, 0.8)]
    [InlineData(169, 0.8)]
    public void CalculateRentalCost_HoursBoundaries_ApplyCorrectDiscount(int hours, decimal discountCoeff)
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

        var result = _calculator.CalculateRentalCost(order);

        var expected = hours * 50 * discountCoeff;
        Assert.Equal(expected, result.TotalCost);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    public void CalculateRentalCost_QuantityBoundaries_CalculatesCorrectly(int quantity)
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

        var result = _calculator.CalculateRentalCost(order);

        Assert.Equal(10 * 50 * quantity, result.TotalCost);
    }
}
