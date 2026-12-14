namespace MonfernoRingItems.Entities.OLD
{
    public class FoodIngredients
    {
        public Guid id { get; set; }
        public string ingredientName { get; set; }
        public double sugarPerGram { get; set; }
        public double saltPerGram { get; set; }
        public double carbsPerGram { get; set; }
        public double proteinPerGram { get; set; }
        public ICollection<FoodIngredientUsage> FoodsUsage { get; set; } = new List<FoodIngredientUsage>();
        public double pricePerKg { get; set; }

    }
}
