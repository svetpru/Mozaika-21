using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using MaterialInventoryApp;

namespace ProductionCalculatorTests {

    [TestClass]
    public class ProductionCalculatorTests
    {
        // Позитивные тесты
        [TestMethod]
        [TestCategory("Positive")]
        [Description("Расчет корректного количества продукции с типичными данными")]
        public void CalculateProductQuantity_WithTypicalData_ReturnsPositiveInteger()
        {
            // Параметры
            int productTypeId = 1;
            int materialTypeId = 1;
            int rawMaterialQuantity = 1000;
            double param1 = 2.5;
            double param2 = 3.0;
            double productCoefficient = 1.2;
            double lossPercentage = 5.0;

            // Расчёт
            int result = ProductionCalculator.CalculateProductQuantity(
                productTypeId,
                materialTypeId,
                rawMaterialQuantity,
                param1,
                param2,
                productCoefficient,
                lossPercentage);

            // Assert
            Assert.IsTrue(result >= 0, "Результат должен быть неотрицательным целым числом");
            Console.WriteLine($"Результат = {result}");
        }

        [TestMethod]
        [TestCategory("Positive")]
        [Description("Расчет с минимальными значениями параметров")]
        public void CalculateProductQuantity_WithMinimalValues_ReturnsValidResult()
        {
            // Параметры
            int productTypeId = 1;
            int materialTypeId = 1;
            int rawMaterialQuantity = 1;
            double param1 = 0.1;
            double param2 = 0.1;
            double productCoefficient = 1.0;
            double lossPercentage = 0.1;

            // Расчёт
            int result = ProductionCalculator.CalculateProductQuantity(
                productTypeId,
                materialTypeId,
                rawMaterialQuantity,
                param1,
                param2,
                productCoefficient,
                lossPercentage);

            // Assert
            Assert.IsTrue(result >= 0, "Результат должен быть неотрицательным целым числом");
            Console.WriteLine($"Результат = {result}");
        }

        [TestMethod]
        [TestCategory("Positive")]
        [Description("Расчет с максимальным процентом потерь")]
        public void CalculateProductQuantity_WithMaximumLoss_ReturnsSmallerQuantity()
        {
            // Параметры
            int productTypeId = 1;
            int materialTypeId = 1;
            int rawMaterialQuantity = 1000;
            double param1 = 2.0;
            double param2 = 2.0;
            double productCoefficient = 1.0;
            double lossPercentage1 = 0.1;   // Минимальные потери
            double lossPercentage2 = 99.9;  // Максимальные потери

            // Расчёт
            int resultWithMinLoss = ProductionCalculator.CalculateProductQuantity(
                productTypeId, materialTypeId, rawMaterialQuantity,
                param1, param2, productCoefficient, lossPercentage1);

            int resultWithMaxLoss = ProductionCalculator.CalculateProductQuantity(
                productTypeId, materialTypeId, rawMaterialQuantity,
                param1, param2, productCoefficient, lossPercentage2);

            // Assert
            Assert.IsTrue(resultWithMaxLoss <= resultWithMinLoss,
                "С большими потерями должно получаться меньше продукции");
            Console.WriteLine($"Результат с минимальными потерями = {resultWithMinLoss}");
            Console.WriteLine($"Результат с максимальными потерями = {resultWithMaxLoss}");
        }

        [TestMethod]
        [TestCategory("Positive")]
        [Description("Расчет с разными типами продукции")]
        public void CalculateProductQuantity_WithDifferentProductTypes_ReturnsDifferentResults()
        {
            // Параметры
            int materialTypeId = 1;
            int rawMaterialQuantity = 1000;
            double param1 = 2.0;
            double param2 = 2.0;
            double lossPercentage = 5.0;

            // Расчёт
            int resultType1 = ProductionCalculator.CalculateProductQuantity(
                1, materialTypeId, rawMaterialQuantity, param1, param2, 1.2, lossPercentage);

            int resultType2 = ProductionCalculator.CalculateProductQuantity(
                2, materialTypeId, rawMaterialQuantity, param1, param2, 1.5, lossPercentage);

            int resultType3 = ProductionCalculator.CalculateProductQuantity(
                3, materialTypeId, rawMaterialQuantity, param1, param2, 0.8, lossPercentage);

            // Assert
            Assert.AreNotEqual(resultType1, resultType2, "Разные типы продукции должны давать разные результаты");
            Assert.AreNotEqual(resultType2, resultType3, "Разные типы продукции должны давать разные результаты");
            Console.WriteLine($"Результат тип 1 = {resultType1}, тип 2 = {resultType2}, тип 3 = {resultType3}");
        }

        // Негативные тесты
        [TestMethod]
        [TestCategory("Negative")]
        [Description("Передача несуществующего типа продукции")]
        public void CalculateProductQuantity_WithInvalidProductTypeId_ReturnsMinusOne()
        {
            // Параметры
            int invalidProductTypeId = 999;
            int materialTypeId = 1;
            int rawMaterialQuantity = 1000;
            double param1 = 2.5;
            double param2 = 3.0;

            // Расчёт
            int result = ProductionCalculator.CalculateProductQuantity(
                invalidProductTypeId, materialTypeId, rawMaterialQuantity, param1, param2);

            // Assert
            Assert.AreEqual(-1, result, "При неверном типе продукции должен возвращаться -1");
            Console.WriteLine($"Результат = {result} (ожидалось -1)");
        }

        [TestMethod]
        [TestCategory("Negative")]
        [Description("Передача отрицательного количества сырья")]
        public void CalculateProductQuantity_WithNegativeRawMaterial_ReturnsMinusOne()
        {
            // Параметры
            int productTypeId = 1;
            int materialTypeId = 1;
            int negativeRawMaterial = -100;
            double param1 = 2.5;
            double param2 = 3.0;

            // Расчёт
            int result = ProductionCalculator.CalculateProductQuantity(
                productTypeId, materialTypeId, negativeRawMaterial, param1, param2);

            // Assert
            Assert.AreEqual(-1, result, "При отрицательном количестве сырья должен возвращаться -1");
            Console.WriteLine($"Результат = {result} (ожидалось -1)");
        }

        [TestMethod]
        [TestCategory("Negative")]
        [Description("Передача отрицательного параметра продукции")]
        public void CalculateProductQuantity_WithNegativeParameter_ReturnsMinusOne()
        {
            // Параметры
            int productTypeId = 1;
            int materialTypeId = 1;
            int rawMaterialQuantity = 1000;
            double negativeParam = -5.0;
            double param2 = 3.0;

            // Расчёт
            int result = ProductionCalculator.CalculateProductQuantity(
                productTypeId, materialTypeId, rawMaterialQuantity, negativeParam, param2);

            // Assert
            Assert.AreEqual(-1, result, "При отрицательном параметре продукции должен возвращаться -1");
            Console.WriteLine($"Результат = {result} (ожидалось -1)");
        }

        [TestMethod]
        [TestCategory("Negative")]
        [Description("Передача нулевого коэффициента типа продукции")]
        public void CalculateProductQuantity_WithZeroCoefficient_ReturnsMinusOne()
        {
            // Параметры
            int productTypeId = 1;
            int materialTypeId = 1;
            int rawMaterialQuantity = 1000;
            double param1 = 2.5;
            double param2 = 3.0;
            double zeroCoefficient = 0.0;
            double lossPercentage = 5.0;

            // Расчёт
            int result = ProductionCalculator.CalculateProductQuantity(
                productTypeId, materialTypeId, rawMaterialQuantity,
                param1, param2, zeroCoefficient, lossPercentage);

            // Assert
            Assert.AreEqual(-1, result, "При нулевом коэффициенте должен возвращаться -1");
            Console.WriteLine($"Результат = {result} (ожидалось -1)");
        }

        [TestMethod]
        [TestCategory("Negative")]
        [Description("Передача отрицательного процента потерь")]
        public void CalculateProductQuantity_WithNegativeLossPercentage_ReturnsMinusOne()
        {
            // Параметры
            int productTypeId = 1;
            int materialTypeId = 1;
            int rawMaterialQuantity = 1000;
            double param1 = 2.5;
            double param2 = 3.0;
            double productCoefficient = 1.2;
            double negativeLossPercentage = -5.0;

            // Расчёт
            int result = ProductionCalculator.CalculateProductQuantity(
                productTypeId, materialTypeId, rawMaterialQuantity,
                param1, param2, productCoefficient, negativeLossPercentage);

            // Assert
            Assert.AreEqual(-1, result, "При отрицательном проценте потерь должен возвращаться -1");
            Console.WriteLine($"Результат = {result} (ожидалось -1)");
        }

        [TestMethod]
        [TestCategory("Negative")]
        [Description("Передача 100% потерь")]
        public void CalculateProductQuantity_With100PercentLoss_ReturnsMinusOne()
        {
            // Параметры
            int productTypeId = 1;
            int materialTypeId = 1;
            int rawMaterialQuantity = 1000;
            double param1 = 2.5;
            double param2 = 3.0;
            double productCoefficient = 1.2;
            double fullLossPercentage = 100.0;

            // Расчёт
            int result = ProductionCalculator.CalculateProductQuantity(
                productTypeId, materialTypeId, rawMaterialQuantity,
                param1, param2, productCoefficient, fullLossPercentage);

            // Assert
            Assert.AreEqual(-1, result, "При 100% потерях должен возвращаться -1");
            Console.WriteLine($"Результат = {result} (ожидалось -1)");
        }

        // Тесты для перегруженного метода со строковыми параметрами
        [TestMethod]
        [TestCategory("Positive")]
        [Description("Расчет с корректными строковыми параметрами")]
        public void CalculateProductQuantity_WithValidStringParameters_ReturnsPositiveInteger()
        {
            // Параметры
            string productType = "украшение";
            string materialType = "серебро";
            int rawMaterialQuantity = 500;
            double param1 = 1.5;
            double param2 = 2.0;

            // Расчёт
            int result = ProductionCalculator.CalculateProductQuantity(
                productType, materialType, rawMaterialQuantity, param1, param2);

            // Assert
            Assert.IsTrue(result >= 0, "Результат должен быть неотрицательным целым числом");
            Console.WriteLine($"Результат со строковыми параметрами = {result}");
        }

        [TestMethod]
        [TestCategory("Negative")]
        [Description("Расчет с несуществующим строковым типом продукции")]
        public void CalculateProductQuantity_WithInvalidStringProductType_ReturnsMinusOne()
        {
            // Параметры
            string invalidProductType = "несуществующий_тип";
            string materialType = "серебро";
            int rawMaterialQuantity = 500;
            double param1 = 1.5;
            double param2 = 2.0;

            // Расчёт
            int result = ProductionCalculator.CalculateProductQuantity(
                invalidProductType, materialType, rawMaterialQuantity, param1, param2);

            // Assert
            Assert.AreEqual(-1, result, "При неверном строковом типе продукции должен возвращаться -1");
            Console.WriteLine($"Результат = {result} (ожидалось -1)");
        }
        // Тесты для проверки математической корректности
        [TestMethod]
        [TestCategory("Validation")]
        [Description("Проверка математической корректности расчета")]
        public void CalculateProductQuantity_MathValidation_ReturnsCorrectValue()
        {
            // Параметры
            int productTypeId = 1;
            int materialTypeId = 1;
            int rawMaterialQuantity = 1000;
            double param1 = 2.0;
            double param2 = 3.0;
            double productCoefficient = 1.5;
            double lossPercentage = 10.0;

            // Ожидаемый ручной расчет:
            // materialPerUnit = 2.0 * 3.0 * 1.5 = 9.0
            // effectiveMaterial = 1000 * (1 - 0.1) = 900
            // productQuantity = 900 / 9.0 = 100
            // floor(100) = 100
            int expectedResult = 100;

            // Расчёт
            int result = ProductionCalculator.CalculateProductQuantity(
                productTypeId, materialTypeId, rawMaterialQuantity,
                param1, param2, productCoefficient, lossPercentage);

            // Assert
            Assert.AreEqual(expectedResult, result,
                $"Ожидалось {expectedResult}, получено {result}. Проверка математики.");
            Console.WriteLine($"Математическая проверка: ожидалось {expectedResult}, получено {result}");
        }

        [TestMethod]
        [TestCategory("Validation")]
        [Description("Проверка округления в меньшую сторону")]
        public void CalculateProductQuantity_FloorRounding_ReturnsCorrectValue()
        {
            // Параметры
            int productTypeId = 1;
            int materialTypeId = 1;
            int rawMaterialQuantity = 1000;
            double param1 = 2.0;
            double param2 = 3.0;
            double productCoefficient = 1.0;
            double lossPercentage = 0.0;

            // Расчет: 1000 / (2*3*1) = 1000 / 6 = 166.666...
            // Ожидается: floor(166.666...) = 166
            int expectedResult = 166;

            // Расчёт
            int result = ProductionCalculator.CalculateProductQuantity(
                productTypeId, materialTypeId, rawMaterialQuantity,
                param1, param2, productCoefficient, lossPercentage);

            // Assert
            Assert.AreEqual(expectedResult, result,
                $"Ожидалось округление в меньшую сторону: {expectedResult}");
            Console.WriteLine($"Проверка округления: ожидалось {expectedResult}, получено {result}");
        }
    }

    [TestClass]
    public class MaterialTests
    {
        [TestMethod]
        [TestCategory("Positive")]
        [Description("Тест расчета стоимости заказа для материала")]
        public void CalculateOrderCost_WhenStockBelowMin_ReturnsPositiveCost()
        {
            // Параметры
            var material = new Material
            {
                Id = 1,
                Name = "Тестовый материал",
                StockQuantity = 50,
                MinQuantity = 100,
                Price = 10.0m,
                QuantityPerPackage = 10,
                Unit = "шт"
            };

            // Расчёт
            decimal orderCost = material.CalculateOrderCost();
            int orderQuantity = material.GetOrderQuantity();

            // Assert
            Assert.IsTrue(orderCost > 0, "Стоимость заказа должна быть положительной");
            Assert.IsTrue(orderQuantity > 0, "Количество для заказа должно быть положительным");
            Console.WriteLine($"Стоимость заказа: {orderCost}, количество: {orderQuantity}");
        }

        [TestMethod]
        [TestCategory("Positive")]
        [Description("Тест расчета, когда запасов достаточно")]
        public void CalculateOrderCost_WhenStockAboveMin_ReturnsZero()
        {
            // Параметры
            var material = new Material
            {
                Id = 1,
                Name = "Тестовый материал",
                StockQuantity = 150,
                MinQuantity = 100,
                Price = 10.0m,
                QuantityPerPackage = 10,
                Unit = "шт"
            };

            // Расчёт
            decimal orderCost = material.CalculateOrderCost();
            int orderQuantity = material.GetOrderQuantity();

            // Assert
            Assert.AreEqual(0, orderCost, "Стоимость заказа должна быть 0");
            Assert.AreEqual(0, orderQuantity, "Количество для заказа должно быть 0");
            Console.WriteLine($"Стоимость заказа: {orderCost} (ожидалось 0)");
        }
    }
    [TestClass]
    public class IntegrationTests
    {
        [TestMethod]
        [TestCategory("Integration")]
        [Description("Интеграционный тест: полный цикл расчета")]
        public void FullCalculationCycle_ReturnsValidResult()
        {
            // Параметры
            // 1. Создаем материал
            var material = new Material
            {
                Id = 1,
                Name = "Тестовый материал",
                StockQuantity = 50,
                MinQuantity = 200,
                Price = 100.0m,
                QuantityPerPackage = 25,
                Unit = "кг"
            };

            // 2. Рассчитываем необходимое количество для заказа
            int orderQuantity = material.GetOrderQuantity();
            decimal orderCost = material.CalculateOrderCost();

            // 3. Используем это количество для расчета продукции
            int productTypeId = 2; // Сувениры
            double param1 = 2.0;
            double param2 = 1.5;

            // Расчёт
            int productQuantity = ProductionCalculator.CalculateProductQuantity(
                productTypeId,
                material.Id,
                orderQuantity,
                param1,
                param2,
                1.5,  // Коэффициент для сувениров
                5.0); // 5% потерь

            // Assert
            Assert.IsTrue(orderQuantity > 0, "Должно быть необходимое количество для заказа");
            Assert.IsTrue(orderCost > 0, "Должна быть положительная стоимость заказа");
            Assert.IsTrue(productQuantity >= 0, "Количество продукции должно быть неотрицательным");

            Console.WriteLine("Интеграционный тест");
            Console.WriteLine($"Необходимо заказать: {orderQuantity} {material.Unit}");
            Console.WriteLine($"Стоимость заказа: {orderCost:F2} руб.");
            Console.WriteLine($"Из этого можно произвести: {productQuantity} единиц продукции");
            Console.WriteLine($"Себестоимость единицы: {(orderCost / productQuantity):F2} руб.");
        }
    }
}