using SeedingDataProj.Model;

namespace SeedingDataProj.Data;

public class ProductDataStore
{
 public static List<Product> ProductList = new List<Product>
 {
   new Product {Id = 1, Name = "Laptop", Price = 300000},
   new Product {Id = 2, Name = "Smartphone", Price = 100000},
   new Product {Id = 3, Name = "Tablet", Price = 50000},
   new Product {Id = 4, Name = "TV", Price = 150000},
   new Product {Id = 5, Name = "Macbook", Price = 400000},
   new Product {Id = 6, Name = "Macbook Pro", Price = 500000},
   new Product {Id = 7, Name = "Samsung", Price = 250000},
   new Product {Id = 8, Name = "Speaker", Price = 80000},
   new Product {Id = 9, Name = "Itel", Price = 120000},
   new Product {Id = 10, Name = "iPhone", Price = 450000},
 };
}