public class ConsoleMenu
{
    private readonly ProductManager pm = new ProductManager();

    public void PrintMenu()
    {
        Console.WriteLine("=== Product Manager ===");
        Console.WriteLine("1.Create product.");
        Console.WriteLine("2.List all products.");
        Console.WriteLine("3.Update revision");
        Console.WriteLine("4.Change status.");
        Console.WriteLine("5.Add dependency.");
        Console.WriteLine("6.Show dependents of a product");
        Console.WriteLine("7.List products by status");
        Console.WriteLine("0.Exit");
    }

    static int GetInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? line = Console.ReadLine();

            if (int.TryParse(line, out int value))
            {
                return value;
            }
            Console.WriteLine("Please enter a number.");
        }
    }

    static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }

    public void Start()
    {
        int choice;

        do
        {
            PrintMenu();
            choice = GetInt("Your choice: ");
            switch (choice)
            {
                case 1:
                    HandleCreateProduct();
                    break;
                case 2:
                    HandleListAll();
                    break;
                case 3:
                    HandleUpdateRevision();
                    break;
                case 4:
                    HandleChangeStatus();
                    break;
                case 5:
                    HandleAddDependency();
                    break;
                case 6:
                    HandleShowDependents();
                    break;
                case 7:
                    HandleListByStatus();
                    break;
                case 0:
                    Console.WriteLine("Bye!");
                    break;
                default: Console.WriteLine("Unknown option."); break;
            }
        } while (choice != 0);
    }

    private void HandleCreateProduct()
    {
        string name = ReadLine("Name: ");
        pm.CreateProduct(name);
        Console.WriteLine("Product created.");
    }
    private void HandleListAll()
    {
        pm.Print();
    }
    private void HandleUpdateRevision()
    {
        string rev = ReadLine("Revision: ");
        int id = GetInt("Id: ");
        if (pm.ChangeRevision(id, rev))
        {
            Console.WriteLine("Revision changed.");
            return;
        }
    }

    private void HandleChangeStatus()
    {
        int id = GetInt("Id: ");
        // if the status of the product with this id is RELEASED, show only "Change to obsolete. y/n"
        // else show 1.Released 2.Obsolete
        Product? product = pm.GetProductById(id);
        if (product is null)
        {
            Console.WriteLine("Id not found.");
            return;
        }

        switch (product.Status)
        {
            case Status.RELEASED:
                if (ReadLine("Change to obsolete? y/n: ") == "y")
                {
                    pm.ChangeStatus(id, Status.OBSOLETE);
                    Console.WriteLine("Status changed to obsolete.");
                }
                break;
            case Status.DRAFT:
                Console.WriteLine("1.Released");
                Console.WriteLine("2.Obsolete");
                int choice = GetInt("Change status to: ");

                if (choice != 1 && choice != 2)
                {
                    Console.WriteLine("Incorrect input.\n");
                }
                else if (choice == 1)
                {
                    pm.ChangeStatus(id, Status.RELEASED);
                    Console.WriteLine("Status changed to released.\n");
                }
                else if (choice == 2)
                {
                    pm.ChangeStatus(id, Status.OBSOLETE);
                    Console.WriteLine("Status changed to obsolete.\n");
                }
                return;
            default:
                Console.WriteLine("Can't change the status of an obsolete product.");
                break;
        }
    }

    private void HandleAddDependency()
    {
        int id = GetInt("Id: ");
        int dep = GetInt("Dependency: ");
        if (pm.AddDependency(id, dep))
        {
            Console.WriteLine("Dependency added.");
        }

    }
    private void HandleShowDependents()
    {
        int id = GetInt("Id: ");
        List<int> deps = pm.GetDependants(id);
        Console.WriteLine(deps.Count == 0 ? "No dependents." : string.Join(" ", deps));
    }

    private void HandleListByStatus()
    {
        Console.WriteLine("Choose status:");
        Console.WriteLine("1. Draft");
        Console.WriteLine("2. Released");
        Console.WriteLine("3. Obsolete");
        int choice = GetInt("Your choice: ");
        List<Product> res;
        switch (choice)
        {
            case 1:
                res = pm.GetProductsByStatus(Status.DRAFT);
                break;
            case 2:
                res = pm.GetProductsByStatus(Status.RELEASED);
                break;
            case 3:
                res = pm.GetProductsByStatus(Status.OBSOLETE);
                break;
            default:
                Console.WriteLine("Incorrect input.");
                return;
        }
        if (res.Count() == 0)
        {
            Console.WriteLine("No products found.");
        }
        foreach (var prod in res)
        {
            prod.Print();
        }
    }
}