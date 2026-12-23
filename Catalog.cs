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
}