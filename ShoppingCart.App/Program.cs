using ShoppingCart;

var cart = new Cart();

var catalogue = new Dictionary<string, Product>
{
    ["Pen"] = Products.Pen,
    ["Mug"] = Products.Mug,
    ["Notebook"] = Products.Notebook

};

    Console.WriteLine("Update your cart directly, please use Add/Remove to ammend the cart with product names such as Pen, Notebook or Mug after it. Adding the same product multiple times applies a 10% discount for them specific products!");

while (true)
{
    var input = Console.ReadLine();

    var words = input.Split(' ');
    string command = words[0];

    switch (command)
    {
        case "Quit":
            return;

        case "Add":
            cart.Add(catalogue[words[1]]);
            break;

        case "Remove":
            cart.Remove(catalogue[words[1]]);
            break;

        case "BlackFriday":
            cart.AddDiscount(new BlackFridayDiscount());
            break;

        default:
            Console.WriteLine("Please type in an existing command: Add, Remove, BlackFriday or Quit");
            break;
    }
    Console.WriteLine("Your total is: " + cart.TotalInPence);
}






