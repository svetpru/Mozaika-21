namespace MaterialInventoryApp
{
    public class MaterialSupplier
    {
        public int SupplierId { get; set; }
        public int MaterialId { get; set; }
        public decimal SupplyPrice { get; set; }
        public int MinOrder { get; set; }
        public string SupplierName { get; set; }
        public string MaterialName { get; set; }
        public DateTime? StartDate { get; set; }
        public decimal? Rating { get; set; }
    }
}