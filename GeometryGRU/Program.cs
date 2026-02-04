

addressMenu:
Console.Clear();
Console.WriteLine("==== Welcome my Geomtry GRU project ======");
Console.WriteLine("1. SimpleCalulator");
Console.WriteLine("2. Shapies");


Console.Write("Select an option (1 or 2): ");
int choice = int.Parse(Console.ReadLine());

string exitProject;

if (choice == 1)
{
    Console.Clear();
    Console.WriteLine("=== Simple calculator =====");

    double numberOne, numberTwo;
    char operation;
    Console.Write("Enter first number: ");
    numberOne = double.Parse(Console.ReadLine());
    Console.Write("Enter second number: ");
    numberTwo = double.Parse(Console.ReadLine());
    Console.WriteLine("\n+ -> addation");
    Console.WriteLine("- -> divorce");
    Console.WriteLine("/ -> divide");
    Console.WriteLine("* -> increase");

    Console.Write("Enter operation: ");
    operation = char.Parse(Console.ReadLine());

    switch(operation)
    {
        case '+':
            Console.WriteLine($"{numberOne} + {numberTwo} = {numberOne + numberTwo}");
            break;
        case '-':
            Console.WriteLine($"{numberOne} - {numberTwo} = {numberOne - numberTwo}");
            break;
        case '*':
            Console.WriteLine($"{numberOne} * {numberTwo} = {numberOne * numberTwo}");
            break;
        case '/':
            if(numberTwo != 0)
            {
                Console.WriteLine($"{numberOne} / {numberTwo} = {numberOne / numberTwo}");
            }
            else
            {
                Console.WriteLine("Error: Division by zero is not allowed.");
            }
            break;
    }

    Console.Write("\nCommand choce to exit(y/n): ");
    exitProject = Console.ReadLine();

    if (exitProject.ToLower() == "n" || exitProject.ToLower() == "no")
    {
        goto addressMenu;
    }
}
else if(choice == 2)
{
    Console.Clear();
    Console.WriteLine("=== Shapies =====");
    Console.WriteLine("1. Rectangle");
    Console.WriteLine("2. Tryingle");

    Console.Write("Select a shape (1 or 2): ");
    int shapeChoice = int.Parse(Console.ReadLine());
    //DRAW A RECTANGLE
    if (shapeChoice == 1)
    {
        Console.WriteLine(@"

            -------------
            |           |
            |           |
            -------------");
    }
    //DRAW A TRIANGLE
    else if (shapeChoice == 2)
    {
        Console.WriteLine(@"
               /\
              /  \
             /____\ ");
    }


    Console.Write("\nCommand choce to exit(y/n): ");
    exitProject = Console.ReadLine();

    if (exitProject.ToLower() == "n" || exitProject.ToLower() == "no")
    {
        goto addressMenu;
    }
    
}

Console.WriteLine("Exiting the program. Goodbye!");
