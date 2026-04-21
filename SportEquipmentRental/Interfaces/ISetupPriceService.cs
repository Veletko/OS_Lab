using SportEquipmentRental.Models;

namespace SportEquipmentRental.Interfaces
{
    /// <summary>
    /// Интерфейс для расчета стоимости настройки оборудования
    /// </summary>
    public interface ISetupPriceService
    {
        /// <summary>
        /// Получить стоимость настройки для категории
        /// </summary>
        /// <param name="category">Категория инвентаря</param>
        /// <returns>Стоимость настройки</returns>
        decimal GetSetupFee(string category);
    }
}