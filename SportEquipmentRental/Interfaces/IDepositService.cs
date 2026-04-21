namespace SportEquipmentRental.Interfaces
{
    /// <summary>
    /// Внешняя система размера залога.
    /// </summary>
    public interface IDepositService
    {
        /// <summary>
        /// Сумма залога по категории и уровню оборудования (строка: Basic, Standard, Premium).
        /// </summary>
        decimal GetDepositAmount(string category, string grade);
    }
}
