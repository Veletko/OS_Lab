namespace SportEquipmentRental.Models
{
    /// <summary>
    /// Заказ на аренду спортивного снаряжения.
    /// </summary>
    public class RentalOrder
    {
        /// <summary>
        /// Категория: Skis, Snowboard, Bicycle, Tent, Kayak.
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Срок аренды в часах (2–720).
        /// </summary>
        public int Hours { get; set; }

        /// <summary>
        /// Уровень оборудования.
        /// </summary>
        public EquipmentGrade Grade { get; set; }

        /// <summary>
        /// Количество единиц (1–10).
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Сезон: OffPeak, Regular, Peak.
        /// </summary>
        public string Season { get; set; }

        /// <summary>
        /// Нужны инструктаж / первичная настройка (для Skis, Snowboard, Kayak).
        /// </summary>
        public bool RequiresSetup { get; set; }

        /// <summary>
        /// Страховка от повреждений.
        /// </summary>
        public bool RequiresInsurance { get; set; }
    }
}
