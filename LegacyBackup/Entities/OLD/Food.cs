namespace MonfernoRingItems.Entities.OLD
{
    public class Food
    {
        public Guid id { get; set; }
        public string foodName { get; set; }
        public double carbsPerGram { get; set; }
        public double proteinPerGram { get; set; }
        public double price { get; set; }
        public ICollection<FoodIngredientUsage> IngredientsUsage { get; set; } = new List<FoodIngredientUsage>();

        public string makingStep { get; set; }

    }
}
