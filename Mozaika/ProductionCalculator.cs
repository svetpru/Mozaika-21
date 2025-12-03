using System;

namespace MaterialInventoryApp
{
    public static class ProductionCalculator
    {
        /// <summary>
        /// Рассчитывает количество продукции, получаемой из заданного количества сырья
        /// </summary>
        /// <param name="productTypeId">Идентификатор типа продукции (1-3)</param>
        /// <param name="materialTypeId">Идентификатор типа материала</param>
        /// <param name="rawMaterialQuantity">Количество используемого сырья</param>
        /// <param name="param1">Первый параметр продукции</param>
        /// <param name="param2">Второй параметр продукции</param>
        /// <param name="productCoefficient">Коэффициент типа продукции</param>
        /// <param name="lossPercentage">Процент потерь сырья</param>
        /// <returns>Количество продукции или -1 при ошибке</returns>
        public static int CalculateProductQuantity(
            int productTypeId,
            int materialTypeId,
            int rawMaterialQuantity,
            double param1,
            double param2,
            double productCoefficient = 1.0,
            double lossPercentage = 5.0)
        {
            try
            {
                // Проверка входных данных
                if (productTypeId < 1 || productTypeId > 3)
                {
                    Console.WriteLine($"Неверный тип продукции: {productTypeId}");
                    return -1;
                }

                if (materialTypeId < 1)
                {
                    Console.WriteLine($"Неверный тип материала: {materialTypeId}");
                    return -1;
                }

                if (rawMaterialQuantity <= 0)
                {
                    Console.WriteLine($"Неверное количество сырья: {rawMaterialQuantity}");
                    return -1;
                }

                if (param1 <= 0 || param2 <= 0)
                {
                    Console.WriteLine($"Неверные параметры продукции: {param1}, {param2}");
                    return -1;
                }

                if (productCoefficient <= 0)
                {
                    Console.WriteLine($"Неверный коэффициент продукции: {productCoefficient}");
                    return -1;
                }

                if (lossPercentage < 0 || lossPercentage >= 100)
                {
                    Console.WriteLine($"Неверный процент потерь: {lossPercentage}");
                    return -1;
                }

                // 1. Рассчитываем количество сырья на одну единицу продукции
                // Формула: param1 * param2 * productCoefficient
                double materialPerUnit = param1 * param2 * productCoefficient;

                // 2. Учитываем потери сырья
                // Эффективное количество сырья = исходное * (1 - потери/100)
                double effectiveMaterial = rawMaterialQuantity * (1 - lossPercentage / 100.0);

                // 3. Рассчитываем количество продукции
                // Количество = эффективное_сырье / сырье_на_единицу
                double productQuantity = effectiveMaterial / materialPerUnit;

                // 4. Округляем в меньшую сторону (целое количество продукции)
                int result = (int)Math.Floor(productQuantity);

                Console.WriteLine($"Расчет продукции:");
                Console.WriteLine($"  Сырье на единицу: {materialPerUnit:F2}");
                Console.WriteLine($"  Эффективное сырье: {effectiveMaterial:F2}");
                Console.WriteLine($"  Количество продукции (до округления): {productQuantity:F2}");
                Console.WriteLine($"  Результат: {result}");

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в расчетах: {ex.Message}");
                return -1;
            }
        }

        /// <summary>
        /// Перегруженный метод для удобства использования
        /// </summary>
        public static int CalculateProductQuantity(
            string productType,
            string materialType,
            int rawMaterialQuantity,
            double param1,
            double param2)
        {
            // Преобразуем строковые типы в числовые идентификаторы
            int productTypeId = GetProductTypeId(productType);
            int materialTypeId = GetMaterialTypeId(materialType);

            if (productTypeId == -1 || materialTypeId == -1)
                return -1;

            return CalculateProductQuantity(
                productTypeId,
                materialTypeId,
                rawMaterialQuantity,
                param1,
                param2);
        }

        private static int GetProductTypeId(string productType)
        {
            return productType.ToLower() switch
            {
                "украшение" or "jewelry" => 1,
                "сувенир" or "souvenir" => 2,
                "строительный" or "construction" => 3,
                _ => -1
            };
        }

        private static int GetMaterialTypeId(string materialType)
        {
            return materialType.ToLower() switch
            {
                "серебро" or "silver" => 1,
                "талькохлорит" or "talc" => 2,
                "штырьки" or "pins" => 3,
                "глина" or "clay" => 4,
                "втирка" or "paste" => 5,
                _ => -1
            };
        }
    }
}