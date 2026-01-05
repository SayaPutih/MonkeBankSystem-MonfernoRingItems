namespace MonfernoRingItems.Models.FoodIngredientUsage
{
    public class FoodIngredientUsageInsertModel
    {
        public Guid FoodId { get; set; }
        public Guid ListOfIngredient { get; set; }
        public double totalGr { get; set; }
    }
}
