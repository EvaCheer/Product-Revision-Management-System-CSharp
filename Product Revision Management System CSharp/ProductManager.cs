public class ProductManager
{
    private readonly List<Product> _products = new List<Product>();

    public void CreateProduct(string name)
    {
        _products.Add(new Product(name));
    }

    public Product? GetProductById(int id) => _products.FirstOrDefault(p => p.Id == id);
    public List<Product> GetProductsByStatus(Status s) => _products.Where(p => p.Status == s).ToList();
    public bool IsInProducts(int id) => _products.Any(p => p.Id == id);

    public List<int> GetDependants(int id) => _products.Where(p => p.HasDependency(id)).Select(p => p.Id).ToList();

    private Product? FindOrReport(int id)
    {
        Product? p = GetProductById(id);
        if (p is null)
            Console.WriteLine("Id not found.");
        return p;
    }

    public bool UpdateRevision(int id, string r)
    {
        if (string.IsNullOrEmpty(r))
        {
            Console.WriteLine("Revision can't be empty.");
            return false;
        }

        var target = FindOrReport(id); if (target is null) return false;

        if (!target.IsModifiable())
        {
            Console.WriteLine("Can't update revision of a released product.");
            return false;
        }
        target.Revision = r;
        return true;
    }

    public bool ChangeStatus(int id, Status s)
    {
        var target = FindOrReport(id);
        if (target is null) return false;

        target.Status = s;
        return true;
    }

    public bool ChangeRevision(int id, string revision)
    {
        var target = FindOrReport(id);
        if (target is null) return false;
        
        target.Revision = revision;
        return true;
    }

    public bool AddDependency(int id, int dependency)
    {
        var target = FindOrReport(id);
        if (target is null || !IsInProducts(dependency))
        {
            Console.WriteLine("Id not found.");
            return false;
        }
        if (!target.IsModifiable())
        {
            Console.WriteLine("Can't add dependency to a released product.");
            return false;
        }
        return target.AddDependency(dependency);
    }

    public void Print()
    {
        foreach (Product p in _products)
        {
            p.Print();
            Console.WriteLine(" ");
        }
    }
}