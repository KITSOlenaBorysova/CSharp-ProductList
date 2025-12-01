ProductList newList = new();
Product newProduct = new();

GetProductsFromUser();
ChooseNextStep();

void ChooseNextStep()
{
    ShowMessage("If you want add more products, press \"A\".", "info");
    ShowMessage("If you want to search, press \"S\".", "info");
    ShowMessage("Press Enter to exit.", "info");

    string Input = Console.ReadLine().Trim().ToLower();
    
    if (Input == "a")
    {
        GetProductsFromUser();
        ChooseNextStep();
    }
    else if (Input == "s")
    {
        Console.Write("Please enter a keyword: ");
        string Keyword = Console.ReadLine().Trim();
        newList.SearchProducts(Keyword);
        ChooseNextStep();
    }
}

void GetProductsFromUser()
{
    bool ToContinue;

    ShowMessage("To add a Product - Follow the steps | To guit press \"Q\"", "info");

    do
    {
        ToContinue = SetProduct();
    } while (ToContinue);

    newList.SortProducts();
    newList.DisplayAllProducts();
}

bool SetProduct()
{
    if (SetProperty("Category") &&
        SetProperty("Name") &&
        SetProperty("Price"))
    {
        newList.AddProduct(new Product(newProduct));
        ShowMessage("The product was successfully added!", "success");

        return true;
    }
    
    return false;
}

bool SetProperty(string PropertyName)
{
    bool Valid;
    string Input;

    do
    {
        Console.Write($"Enter a Product {PropertyName}: ");
        Input = Console.ReadLine().Trim();

        if (Input.ToLower()=="q")
        {
            return false;
        }

        Valid = ValidateProperty(Input, PropertyName);

        if (Valid)
        {
            switch (PropertyName)
            {
                case "Name":
                    newProduct.Name = Input;
                    break;
                case "Category":
                    newProduct.Category = Input;
                    break;
                case "Price":
                    newProduct.Price = decimal.Parse(Input);
                    break;        
            }
        }
        
    } while (!Valid);

    return true;
}

static bool ValidateProperty(string TestValue, string PropertyName)
{
    if (PropertyName == "Price" 
        && !decimal.TryParse(TestValue, out decimal _))
    {
        ShowMessage("Product price must be a number", "error");
        return false;
    }

    else if (TestValue.Length == 0)
    {
        ShowMessage($"Product {PropertyName} cannot be empty", "error");
        return false;
    }

    return true;
}


static void ShowMessage(string message, string type)
{
    switch (type)
    {
        case "error":
            Console.ForegroundColor = ConsoleColor.Red;
            break;
        case "success":
            Console.ForegroundColor = ConsoleColor.Green;  
            break;
        case "info":
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            break;      
    }
    
    Console.WriteLine(message);
    Console.ResetColor();
}
