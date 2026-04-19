using SeedingDataProj.Data;
using SeedingDataProj.Model;

namespace SeedingDataProj.Services;

public class ProductService
{
    public List<Product> GetAll()
    {
        return ProductDataStore.ProductList; // This all the Product list
    }

    public Product GetbyId(int id)
    {
        return ProductDataStore.ProductList.FirstOrDefault(p => p.Id == id);
    }

    public void Add(decimal price, string name)
    {
        int newId = ProductDataStore.ProductList.Max(x => x.Id) + 1;

        var product = new Product
        {
            Id = newId,
            Name = name,
            Price = price
        };

        ProductDataStore.ProductList.Add(product);

    }

    public bool Update(int id, string name, decimal price)
    {
        var product = GetbyId(id);
        if(product is null ) return false;
        
        product.Name = name; // Assigning the new value to the product
        product.Price = price;
        return true;
    }

    public bool Delete(int id)
    {
        var product = GetbyId(id);
        if (product is null) return false;
        ProductDataStore.ProductList.Remove(product);
        return true;
    }

}