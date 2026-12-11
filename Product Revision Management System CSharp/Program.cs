using System;

class Program
{
    static void Main()
    {
        var pm = new ProductManager();
        pm.CreateProduct("Mouse");
        pm.CreateProduct("Laptop");
        pm.AddDependency(1, 2);
        pm.ChangeStatus(1, Status.RELEASED);
        pm.Print();
    }
}