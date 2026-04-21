namespace SportEquipmentRental.Models
{
    /// <summary>
    /// Класс результата расчета стоимости аренды
    /// </summary>
    public class RentalQuote
    {
        /// <summary>
        /// Итоговая стоимость
        /// </summary>
        public decimal TotalCost { get; set; }

        /// <summary>
        /// Базовая стоимость без скидок и доп. услуг
        /// </summary>
        public decimal BaseCost { get; set; }

        /// <summary>
        /// Сумма скидки
        /// </summary>
        public decimal DiscountAmount { get; set; }

        /// <summary>
        /// Стоимость настройки
        /// </summary>
        public decimal SetupFee { get; set; }

        /// <summary>
        /// Стоимость страховки
        /// </summary>
        public decimal InsuranceFee { get; set; }

        /// <summary>
        /// Сумма залога
        /// </summary>
        public decimal DepositAmount { get; set; }
    }
}