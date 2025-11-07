using Stub;

Console.WriteLine("Hello, World!");

using (var context = new StubbedContext())
{
    var seeds = context.Seeds.ToList();
    foreach (var seed in seeds)
    {
        Console.WriteLine($"{seed.Name} - Quantity: {seed.Quantity} - Germination Time: {seed.Germinationtime} days");
    }
} 