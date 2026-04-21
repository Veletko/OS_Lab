using SportEquipmentRental.Interfaces;

namespace SportEquipmentRental.Stubs
{
    /// <summary>
    /// Фиксированные цены настройки по категории (для демо и ручной проверки).
    /// </summary>
    public sealed class FixedSetupService : ISetupPriceService
    {
        public decimal GetSetupFee(string category) => category switch
        {
            "Skis" => 500m,
            "Snowboard" => 500m,
            "Kayak" => 500m,
            _ => 0m
        };
    }
}
