namespace MonfernoRingItems.Entities.OLD
{
    public class FoodIngredientUsage
    {
        public Guid foodId { get; set; }
        public Food food { get; set; }
        public Guid foodIngredientId { get; set; }
        public FoodIngredients foodIngredients { get; set; }

        public double totalGr { get; set; }
    }
}
