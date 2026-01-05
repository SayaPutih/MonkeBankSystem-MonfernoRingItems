namespace MonfernoRingItems.Models.FoodIngredient
{
    public class FoodIngredientInsertModel
    {
        public string ingredientName { get; set; }
        public double sugarPerGram { get; set; }
        public double saltPerGram { get; set; }
        public double carbsPerGram { get; set; }
        public double proteinPerGram { get; set; }
    }
}
