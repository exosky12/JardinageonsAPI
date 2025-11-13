using Stub;

Console.WriteLine("Hello, World!");

using (var context = new StubbedContext())
{
    var seeds = context.Seeds.ToList();
    foreach (var seed in seeds)
    {
        Console.WriteLine($"{seed.Name} - Quantity: {seed.Quantity} - Germination Time: {seed.GerminationTime} days");
    }

    var vegetables = context.Vegetables.ToList();
    foreach (var vegetable in vegetables)
    {
        Console.WriteLine($"{vegetable.Name}");
    }

    var gardens = context.Gardens.ToList();
    foreach (var garden in gardens) 
    {
        Console.WriteLine($"{garden.Name} - Canvas JSON: {garden.Canvas_JSON}");
    }
}

