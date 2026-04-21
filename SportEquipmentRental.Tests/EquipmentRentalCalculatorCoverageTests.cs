using System;
using System.Reflection;
using Moq;
using SportEquipmentRental.Interfaces;
using SportEquipmentRental.Models;
using SportEquipmentRental.Services;
using Xunit;

namespace SportEquipmentRental.Tests;

public class EquipmentRentalCalculatorCoverageTests
{
    private static EquipmentRentalCalculator CreateCalculator()
    {
        var setup = new Mock<ISetupPriceService>();
        var insurance = new Mock<IInsuranceCalculator>();
        var deposit = new Mock<IDepositService>();

        setup.Setup(s => s.GetSetupFee(It.IsAny<string>())).Returns(500m);
        insurance.Setup(i => i.CalculateInsurance(It.IsAny<string>(), It.IsAny<int>())).Returns(100m);
        deposit.Setup(d => d.GetDepositAmount(It.IsAny<string>(), It.IsAny<string>())).Returns(5000m);

        return new EquipmentRentalCalculator(setup.Object, insurance.Object, deposit.Object);
    }

    [Fact]
    public void Ctor_NullSetupService_ThrowsArgumentNullException()
    {
        var insurance = new Mock<IInsuranceCalculator>();
        var deposit = new Mock<IDepositService>();

        Assert.Throws<ArgumentNullException>(() =>
            new EquipmentRentalCalculator(null!, insurance.Object, deposit.Object));
    }

    [Fact]
    public void Ctor_NullInsuranceCalculator_ThrowsArgumentNullException()
    {
        var setup = new Mock<ISetupPriceService>();
        var deposit = new Mock<IDepositService>();

        Assert.Throws<ArgumentNullException>(() =>
            new EquipmentRentalCalculator(setup.Object, null!, deposit.Object));
    }

    [Fact]
    public void Ctor_NullDepositService_ThrowsArgumentNullException()
    {
        var setup = new Mock<ISetupPriceService>();
        var insurance = new Mock<IInsuranceCalculator>();

        Assert.Throws<ArgumentNullException>(() =>
            new EquipmentRentalCalculator(setup.Object, insurance.Object, null!));
    }

    [Fact]
    public void CalculateRentalCost_InvalidEnumGrade_UsesDefaultGradeCoefficientBranch()
    {
        var calculator = CreateCalculator();
        var order = new RentalOrder
        {
            Category = "Skis",
            Hours = 10,
            Grade = (EquipmentGrade)999,
            Quantity = 1,
            Season = "Regular",
            RequiresSetup = false,
            RequiresInsurance = false
        };

        var quote = calculator.CalculateRentalCost(order);

        Assert.Equal(500m, quote.TotalCost);
        Assert.Equal(0m, quote.DepositAmount);
    }

    [Fact]
    public void GetBaseRatePerHour_UnknownCategory_ThrowsArgumentException()
    {
        var calculator = CreateCalculator();
        var method = typeof(EquipmentRentalCalculator).GetMethod(
            "GetBaseRatePerHour",
            BindingFlags.Instance | BindingFlags.NonPublic);

        var exception = Assert.Throws<TargetInvocationException>(() =>
            method!.Invoke(calculator, new object[] { "UnknownCategoryForBranchCoverage" }));

        Assert.IsType<ArgumentException>(exception.InnerException);
    }

    [Fact]
    public void GetSeasonCoefficient_UnknownSeason_ThrowsArgumentException()
    {
        var calculator = CreateCalculator();
        var method = typeof(EquipmentRentalCalculator).GetMethod(
            "GetSeasonCoefficient",
            BindingFlags.Instance | BindingFlags.NonPublic);

        var exception = Assert.Throws<TargetInvocationException>(() =>
            method!.Invoke(calculator, new object[] { "UnknownSeasonForBranchCoverage" }));

        Assert.IsType<ArgumentException>(exception.InnerException);
    }
}
