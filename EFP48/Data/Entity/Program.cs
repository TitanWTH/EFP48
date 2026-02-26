using EFP48.Data;
using EFP48.Data.Entity;

namespace EFP48
{
    public class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("1. Products menu");
                Console.WriteLine("2. Categories menu");
                Console.WriteLine("0. Exit");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ProductMenu();
                        break;
                    case "2":
                        CategoryMenu();
                        break;
                    case "0":
                        return;
                }
            }
        }

        static void ProductMenu()
        {
            while (true)
            {
                Console.WriteLine("1. Get all products");
                Console.WriteLine("2. Add product");
                Console.WriteLine("3. Delete product");
                Console.WriteLine("4. Find product");
                Console.WriteLine("5. Update product");
                Console.WriteLine("0. Back");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        GetAllProducts();
                        break;
                    case "2":
                        AddProduct();
                        break;
                    case "3":
                        DeleteProduct();
                        break;
                    case "4":
                        FindProduct();
                        break;
                    case "5":
                        UpdateProduct();
                        break;
                    case "0":
                        return;
                }
            }
        }

        static void CategoryMenu()
        {
            while (true)
            {
                Console.WriteLine("1. Get all categories");
                Console.WriteLine("2. Add category");
                Console.WriteLine("3. Delete category");
                Console.WriteLine("4. Find category");
                Console.WriteLine("5. Update category");
                Console.WriteLine("0. Back");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        GetAllCategories();
                        break;
                    case "2":
                        AddCategory();
                        break;
                    case "3":
                        DeleteCategory();
                        break;
                    case "4":
                        FindCategory();
                        break;
                    case "5":
                        UpdateCategory();
                        break;
                    case "0":
                        return;
                }
            }
        }

        static void GetAllProducts()
        {
            using var db = new AppDbContext();
            var list = db.Products.ToList();

            foreach (var p in list)
                Console.WriteLine($"{p.Id} {p.Name} {p.Price}");
        }

        static void AddProduct()
        {
            using var db = new AppDbContext();

            Console.Write("Name: ");
            var name = Console.ReadLine();

            Console.Write("Description: ");
            var desc = Console.ReadLine();

            Console.Write("Price: ");
            double price = double.Parse(Console.ReadLine());

            db.Products.Add(new Product
            {
                Id = Guid.NewGuid(),
                Name = name,
                Description = desc,
                Price = price,
                CreatedAt = DateTime.Now
            });

            db.SaveChanges();
        }

        static void DeleteProduct()
        {
            using var db = new AppDbContext();

            Console.Write("Id: ");
            Guid id = Guid.Parse(Console.ReadLine());

            var product = db.Products.Find(id);

            if (product != null)
            {
                db.Products.Remove(product);
                db.SaveChanges();
            }
        }

        static void FindProduct()
        {
            using var db = new AppDbContext();

            Console.WriteLine("1. Search by Id");
            Console.WriteLine("2. Search by Name");

            var choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Id: ");
                Guid id = Guid.Parse(Console.ReadLine());

                var product = db.Products.Find(id);

                if (product != null)
                    Console.WriteLine($"{product.Id} {product.Name} {product.Price}");
            }
            else if (choice == "2")
            {
                Console.Write("Name: ");
                var name = Console.ReadLine();

                var list = db.Products
                    .Where(p => p.Name.Contains(name))
                    .ToList();

                foreach (var p in list)
                    Console.WriteLine($"{p.Id} {p.Name} {p.Price}");
            }
        }

        static void UpdateProduct()
        {
            using var db = new AppDbContext();

            Console.Write("Id: ");
            Guid id = Guid.Parse(Console.ReadLine());

            var product = db.Products.Find(id);

            if (product != null)
            {
                Console.Write("New name: ");
                product.Name = Console.ReadLine();

                Console.Write("New description: ");
                product.Description = Console.ReadLine();

                Console.Write("New price: ");
                product.Price = double.Parse(Console.ReadLine());

                db.SaveChanges();
            }
        }

        static void GetAllCategories()
        {
            using var db = new AppDbContext();
            var list = db.Categories.ToList();

            foreach (var c in list)
                Console.WriteLine($"{c.Id} {c.Name} {c.Description}");
        }

        static void AddCategory()
        {
            using var db = new AppDbContext();

            Console.Write("Name: ");
            var name = Console.ReadLine();

            Console.Write("Description: ");
            var desc = Console.ReadLine();

            db.Categories.Add(new Category
            {
                Name = name,
                Description = desc
            });

            db.SaveChanges();
        }

        static void DeleteCategory()
        {
            using var db = new AppDbContext();

            Console.Write("Id: ");
            int id = int.Parse(Console.ReadLine());

            var cat = db.Categories.Find(id);

            if (cat != null)
            {
                db.Categories.Remove(cat);
                db.SaveChanges();
            }
        }

        static void FindCategory()
        {
            using var db = new AppDbContext();

            Console.WriteLine("1. Search by Id");
            Console.WriteLine("2. Search by Name");

            var choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Id: ");
                int id = int.Parse(Console.ReadLine());

                var cat = db.Categories.Find(id);

                if (cat != null)
                    Console.WriteLine($"{cat.Id} {cat.Name} {cat.Description}");
            }
            else if (choice == "2")
            {
                Console.Write("Name: ");
                var name = Console.ReadLine();

                var list = db.Categories
                    .Where(c => c.Name.Contains(name))
                    .ToList();

                foreach (var c in list)
                    Console.WriteLine($"{c.Id} {c.Name} {c.Description}");
            }
        }

        static void UpdateCategory()
        {
            using var db = new AppDbContext();

            Console.Write("Id: ");
            int id = int.Parse(Console.ReadLine());

            var cat = db.Categories.Find(id);

            if (cat != null)
            {
                Console.Write("New name: ");
                cat.Name = Console.ReadLine();

                Console.Write("New description: ");
                cat.Description = Console.ReadLine();

                db.SaveChanges();
            }
        }
    }
}