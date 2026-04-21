using Xunit;

namespace SportEquipmentRental.Tests;

/// <summary>
/// TDD тесты для компонента расчета скидки
/// </summary>
public class DiscountCalculatorTests
{
    [Fact]
    public void CalculateDiscountCoefficient_HoursLessThan24_Returns1()
    {
        // Arrange
        int hours = 23;

        // Act
        decimal result = CalculateDiscountCoefficient(hours);

        // Assert
        Assert.Equal(1.0m, result);
    }

    [Fact]
    public void CalculateDiscountCoefficient_HoursBetween24And167_Returns09()
    {
        // Arrange
        int hours = 100;

        // Act
        decimal result = CalculateDiscountCoefficient(hours);

        // Assert
        Assert.Equal(0.9m, result);
    }

    [Fact]
    public void CalculateDiscountCoefficient_HoursGreaterOrEqual168_Returns08()
    {
        // Arrange
        int hours = 200;

        // Act
        decimal result = CalculateDiscountCoefficient(hours);

        // Assert
        Assert.Equal(0.8m, result);
    }

    // REFACTOR ФАЗА: Улучшенная реализация с комментариями
    /// <summary>
    /// Рассчитывает коэффициент скидки на основе продолжительности аренды
    /// </summary>
    /// <param name="hours">Количество часов аренды</param>
    /// <returns>Коэффициент скидки (1.0 - без скидки, 0.9 - 10% скидка, 0.8 - 20% скидка)</returns>
    private decimal CalculateDiscountCoefficient(int hours)
    {
        // Без скидки для короткой аренды (< 24 часов)
        if (hours < 24)
        {
            return 1.0m;
        }
        // 10% скидка для средней продолжительности (24-167 часов)
        else if (hours < 168)
        {
            return 0.9m;
        }
        // 20% скидка для длительной аренды (>= 168 часов)
        else
        {
            return 0.8m;
        }
    }
}