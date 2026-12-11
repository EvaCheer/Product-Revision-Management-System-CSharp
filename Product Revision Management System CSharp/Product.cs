using System;

public enum Status
{
    DRAFT,
    RELEASED,
    OBSOLETE
}

public class Product
{
    private static int lastId;
    private readonly List<int> _dependencies = new List<int>();

    public IReadOnlyList<int> Dependencies => _dependencies;

    public int Id { get; }
    public string Name { get; }
    public string Revision { set; get; }
    public Status Status { set; get; }

    public Product(string Name)
    {
        this.Id = ++lastId;
        this.Name = Name;
        this.Revision = "A";
        this.Status = Status.DRAFT;
    }

    public bool AddDependency(int id)
    {
        if(Dependencies.Contains(id) || this.Id == id)
        {
            return false;
        }
        _dependencies.Add(id);
        return true;
    }

    public void PrintDependencies()
    {
        foreach (int d in Dependencies) {
            Console.Write(d + " ");
        }

            Console.WriteLine(" ");
    }

    public void PrintStatus()
    {
        switch(Status)
        {
            case Status.DRAFT:
            Console.Write("Draft");
            break;
            case Status.RELEASED:
            Console.Write("Released");
            break;
            case Status.OBSOLETE:
            Console.Write("Obsolete");
            break;
        }
    }

    public bool HasDependency(int id)
    {
        return Dependencies.Contains(id);
    }

    public bool HasDependency(Product p)
    {
        return Dependencies.Contains(p.Id);
    }

    public bool IsModifiable()
    {
        return Status == Status.DRAFT;
    }

    public void Print()
    {
        
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Id: " + Id);
            Console.WriteLine("Dependencies:");
            PrintDependencies();
            Console.WriteLine("Status: ");
            PrintStatus();
            Console.WriteLine(" ");
            Console.WriteLine("Revision: " + Revision);
    }
}