using System.Collections.Generic;

public class Catalog
{
    public List<Product> products = new List<Product>();
    private int nextId = 1;

    public void AddProduct(string name, decimal price)
    {
        Product product = new Product();

        product.Id = nextId;
        product.Name = name;
        product.Price = price;

        products.Add(product);
        nextId++;
    }

    public List<Product> GetProducts()
    {
        return products;
    }
    public bool ChangePrice(int id, decimal price)
    {
        foreach (Product p in products)
        {
            if (p.Id == id && price > 0)
            {
                p.Price = price;
                return true;
            }
        }
        return false;
    }

    public bool ChangeName(int id, string name)
    {
        foreach (Product p in products)
        {
            if (p.Id == id && !string.IsNullOrWhiteSpace(name))
            {
                p.Name = name;
                return true;
            }
        }
        return false;
    }

    public bool DeleteProduct(int id)
    {
        Product? product = products.Find(p => p.Id == id);

        if (product == null)
            return false;

        products.Remove(product);
        return true;
    }
}