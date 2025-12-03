namespace MaterialInventoryApp
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public string INN { get; set; }
        public DateTime? StartDate { get; set; } // Дата начала работы
        public decimal? Rating { get; set; } // Рейтинг поставщика

        // Для отображения
        public string DisplayInfo => $"{Name} (ИНН: {INN})";
    }
}