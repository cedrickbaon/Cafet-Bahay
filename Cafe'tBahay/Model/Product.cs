namespace Model
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int CategoryId { get; set; }

        public int SupplierId { get; set; }

        public string Size { get; set; }

        public string Unit { get; set; }

        public string PackSize { get; set; }

        public decimal Price { get; set; }

        public decimal CostPrice { get; set; }

        public decimal StockQuantity { get; set; }

        public decimal ReorderLevel { get; set; }

        public string Status { get; set; } = "Active";

        public byte[] RowVersion { get; set; }

        public decimal UnitProfit
        {
            get { return Price - CostPrice; }
        }

        // Names used by your original Product class
        public int ProductID
        {
            get { return Id; }
            set { Id = value; }
        }

        public string ProductName
        {
            get { return Name; }
            set { Name = value; }
        }

        public int CategoryID
        {
            get { return CategoryId; }
            set { CategoryId = value; }
        }

        public int SupplierID
        {
            get { return SupplierId; }
            set { SupplierId = value; }
        }
    }
}