namespace problem1
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    public int price { get; set; }
        public int quantity { get; set; }

        public Product(int id, string name, string description, int price, int quantity)
        {
            this.Id = id;
            this.Name = name;
            this.Description = description;
            this.price = price;
            this.quantity = quantity;
        }
    }
}
