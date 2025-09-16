using AsyncLab.Repo_layer;
using AsyncLab.Domain_layer;
using AsyncLab.Service;


namespace AsyncLab
{
    internal class Program
    {
            static async Task Main(string[] args)
            {
                IProductRepository repository = new ProductRepository();
                IProductService service = new ProductService(repository);

                bool exit = false;

                while (!exit)
                {
                    Console.WriteLine("\n===== PRODUCT MANAGEMENT MENU =====");
                    Console.WriteLine("1. Add Product");
                    Console.WriteLine("2. Get All Products");
                    Console.WriteLine("3. Get Product By Id");
                    Console.WriteLine("4. Update Product");
                    Console.WriteLine("5. Delete Product");
                    Console.WriteLine("6. Exit");
                    Console.Write("Choose an option: ");

                    string? choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            Console.Write("Enter Name: ");
                            string? name = Console.ReadLine();

                            Console.Write("Enter Quantity: ");
                            int qty = int.Parse(Console.ReadLine() ?? "0");

                            Console.Write("Enter Price: ");
                            int price = int.Parse(Console.ReadLine() ?? "0");

                            var success = await service.AddAsync(new Product
                            {
                                Name = name ?? "",
                                Quantity = qty,
                                Price = price
                            });

                            Console.WriteLine(success
                                ? " Product added successfully."
                                : " Product not added (Price must be > 0).");
                            break;

                        case "2":
                            var products = await service.GetAllAsync();
                            Console.WriteLine("\n📦 All Products (Quantity > 0):");
                            foreach (var p in products)
                                Console.WriteLine($"{p.Id} - {p.Name} - Qty:{p.Quantity} - Price:{p.Price} - Created:{p.CreatedAt}");
                            break;

                        case "3":
                            Console.Write("Enter Product Id: ");
                            int id = int.Parse(Console.ReadLine() ?? "0");
                            var product = await service.GetByIdAsync(id);
                            if (product != null)
                                Console.WriteLine($"{product.Id} - {product.Name} - Qty:{product.Quantity} - Price:{product.Price}");
                            else
                                Console.WriteLine(" Product not found or Quantity = 0.");
                            break;

                        case "4":
                            Console.Write("Enter Product Id: ");
                            int updateId = int.Parse(Console.ReadLine() ?? "0");

                            Console.Write("Enter New Name: ");
                            string? newName = Console.ReadLine();

                            Console.Write("Enter New Quantity: ");
                            int newQty = int.Parse(Console.ReadLine() ?? "0");

                            Console.Write("Enter New Price: ");
                            int newPrice = int.Parse(Console.ReadLine() ?? "0");

                            await service.UpdateAsync(new Product
                            {
                                Id = updateId,
                                Name = newName ?? "",
                                Quantity = newQty,
                                Price = newPrice
                            });

                            Console.WriteLine(" Product updated.");
                            break;

                        case "5":
                            Console.Write("Enter Product Id to delete: ");
                            int deleteId = int.Parse(Console.ReadLine() ?? "0");
                            await service.DeleteAsync(deleteId);
                            Console.WriteLine(" Product deleted (if existed).");
                            break;

                        case "6":
                            exit = true;
                            break;

                        default:
                            Console.WriteLine(" Invalid option. Try again.");
                            break;
                    }
                }
            }
    }
}
