namespace SportEquipmentRental.Interfaces
{
    /// <summary>
    /// Внешний калькулятор страхового взноса.
    /// </summary>
    public interface IInsuranceCalculator
    {
        /// <summary>
        /// Рассчитать страховой взнос по категории инвентаря и сроку аренды.
        /// </summary>
        decimal CalculateInsurance(string category, int hours);
    }
}
