using System;

namespace MaterialInventoryApp
{
    public class Material
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public int? QuantityPerPackage { get; set; }
        public string Unit { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int MinQuantity { get; set; }

        // Рассчитываем минимальную партию для заказа
        public decimal CalculateOrderCost()
        {
            if (StockQuantity >= MinQuantity)
                return 0;

            int shortage = MinQuantity - StockQuantity;

            // Если упаковка не указана, заказываем недостающее количество
            if (QuantityPerPackage == null || QuantityPerPackage == 0)
            {
                return shortage * Price;
            }

            // Рассчитываем количество упаковок, округляя вверх
            int packages = (int)Math.Ceiling((double)shortage / QuantityPerPackage.Value);
            int orderQuantity = packages * QuantityPerPackage.Value;

            return orderQuantity * Price;
        }

        // Получаем необходимое количество для заказа
        public int GetOrderQuantity()
        {
            if (StockQuantity >= MinQuantity)
                return 0;

            int shortage = MinQuantity - StockQuantity;

            if (QuantityPerPackage == null || QuantityPerPackage == 0)
                return shortage;

            int packages = (int)Math.Ceiling((double)shortage / QuantityPerPackage.Value);
            return packages * QuantityPerPackage.Value;
        }
    }
}