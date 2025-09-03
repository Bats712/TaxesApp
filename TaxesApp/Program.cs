static void Main(string[] args)
{
    float mealCost = 100;
    mealCost = TaxLib.addTax(mealCost);
    Console.WriteLine($"Meal cost: {mealCost}");

    float[] mealCosts =
    {
            100,
            200,
            300
        };

    mealCosts = TaxLib.addTaxes(mealCosts);
    for (int i = 0; i < mealCosts.Length; i++)
        Console.WriteLine($"Meal cost {i}: {mealCosts[i]}");
}