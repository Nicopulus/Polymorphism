//var pizza = new Pizza();
//pizza.AddIngredient(new Cheddar());
//pizza.AddIngredient(new Mozzarella());
//pizza.AddIngredient(new TomatoSauce());
//Console.WriteLine(pizza.Describe());

//Console.WriteLine("Variable of type Cheddar");
//Cheddar cheddar = new Cheddar();
//Console.WriteLine(cheddar.Name);
//Console.WriteLine($"Cheddar's age: {cheddar.AgedForMonths}");
//Console.WriteLine(cheddar.PublicMethod());
//Console.WriteLine(cheddar.InfoFromProtectedMethod);

//Console.WriteLine("Variable of type Ingredient");
//Ingredient ingredient = new Cheddar();
//Console.WriteLine(ingredient.Name);

var ingredients = new List<Ingredient>
{
    new Cheddar(),
    new Mozzarella(),
    new TomatoSauce()
};

foreach (var ingredient in ingredients)
{
    Console.WriteLine(ingredient.Name);
}

Console.WriteLine("Please type any key to finish...");
Console.ReadKey();

public class Pizza
{
    private List<Ingredient> _ingredient = new List<Ingredient>();

    public void AddIngredient(Ingredient ingredient) => _ingredient.Add(ingredient);

    public string Describe() => $"Pizza with: {string.Join(", ", _ingredient)}";
}

public class Ingredient
{
    public virtual string Name { get; } = "Some ingredient";
    public string PublicMethod() => "$This method (defined in parent-class) is public therefore heritable.";
    private string PrivateMethod() => "This method is private therefore isn't heritable.";
    protected string ProtectedMethod() => "This method (defined in parent-class) is protected therefore heritable and not accesible externally.";
}
public class Cheddar: Ingredient
{
    public override string Name => "Cheddar cheese";
    public int AgedForMonths { get; }
    public string InfoFromProtectedMethod => this.ProtectedMethod();

    public void UsingMethodsFromBaseClass()
    {
        Console.WriteLine(this.PublicMethod());
        Console.WriteLine(this.ProtectedMethod());
        //Console.WriteLine(this.PrivateMethod());
    }
}

public class TomatoSauce : Ingredient
{
    public override string Name => "Tomato sauce";
    public int TomatoIn100Grams { get; }
}

public class Mozzarella : Ingredient
{
    public override string Name => "Mozzarella";
    public bool IsLight { get; }
}
