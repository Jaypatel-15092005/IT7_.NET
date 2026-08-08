//using problem1;
//using problem1.Components;

//namespace problem1
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            var builder = WebApplication.CreateBuilder(args);

//            // Add services to the container.
//            builder.Services.AddRazorComponents()
//                .AddInteractiveServerComponents();

//            var app = builder.Build();

//            // Configure the HTTP request pipeline.
//            if (!app.Environment.IsDevelopment())
//            {
//                app.UseExceptionHandler("/Error");
//                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//                app.UseHsts();
//            }

//            app.UseHttpsRedirection();

//            app.UseStaticFiles();
//            app.UseAntiforgery();

//            app.MapRazorComponents<App>()
//                .AddInteractiveServerRenderMode();

//            app.Run();
//        }
//    }
//}

using problem1;
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Enter Product Details ===");
        Console.Write("Enter Product Id : ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Product Name : ");
        string name = Console.ReadLine();

        Console.Write("Enter the product description: ");
        string Description = Console.ReadLine();

        Console.Write("Enter the product price: ");
        int price = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter the product quantity: ");
        int quntity = Convert.ToInt32(Console.ReadLine());

      
        Product p = new Product(id, name, Description, price, quntity);

    
        List<IDisplay<Product>> list = new List<IDisplay<Product>>();
        list.Add(new Electronics());
        list.Add(new Grocery());
        list.Add(new Clothing());

    
        foreach (IDisplay<Product> item in list)
        {
            Console.WriteLine("\n----- Before Update -----");
            item.Show(p);

            Console.Write("\nEnter New Product Name for this Category : ");
            p.Name = Console.ReadLine();

            item.Update(p);

            Console.WriteLine("\n----- After Update -----");
            item.Show(p);

            Console.Write("\nDo You Want To Delete Product? (Y/N) : ");
            string choice = Console.ReadLine();

            if (choice.ToUpper() == "Y")
            {
                item.Delete(p);
            }

            Console.WriteLine("--------------------------------------");
        }

        Console.WriteLine("\nProgram Completed...");
        Console.ReadLine();
    }
}
