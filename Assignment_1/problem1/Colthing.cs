namespace problem1
{
    using System;

    public class Clothing : IDisplay<Product>
    {
        public void Show(Product item)
        {
            Console.WriteLine("Category : Clothing");
            Console.WriteLine("Product Id : " + item.Id);
            Console.WriteLine("Product Name : " + item.Name);
            Console.WriteLine("product description:" + item.Description);
            Console.WriteLine("product price:" + item.price);
            Console.WriteLine("product quntity:" + item.quantity);
        }

        public void Update(Product item)
        {
            Console.WriteLine("Clothing Product Updated Successfully");
        }

        public void Delete(Product item)
        {
            Console.WriteLine("Clothing Product Deleted Successfully");
        }
    }
}
