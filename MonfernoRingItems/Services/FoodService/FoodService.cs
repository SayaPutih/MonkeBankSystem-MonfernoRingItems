using Microsoft.EntityFrameworkCore;
using MonfernoRingItems.DataContext;
using MonfernoRingItems.Entities;
using FoodEnt = MonfernoRingItems.Entities.Food;
using MonfernoRingItems.Models.FoodModel;
using System.Text.Json;

namespace MonfernoRingItems.Services.FoodService
{
    public class FoodService
    {

        private readonly AppDbContext _db;
        public FoodService(AppDbContext db)
        {
            _db = db;
        }


        public async Task<FoodAndIngredientResult> InsertFoodAndIngredients(FoodAndIngredientsInsertModel FoodAndIngredients)
        {

            //var SameIngredient = await _db.FoodIngredients.FirstOrDefaultAsync(a=>a.ingredientName = FoodAndIngredients.ingredientName);
            //var SameFood = await _db.FoodIngredients.FirstOrDefaultAsync(a=>a.foodName = FoodAndIngredients.foodName);

            var newFood = new FoodEnt
            {
                id = Guid.NewGuid(),
                foodName = FoodAndIngredients.foodName,
                carbsPerGram = FoodAndIngredients.carbsPerGram,
                proteinPerGram = FoodAndIngredients.proteinPerGram,
                price = FoodAndIngredients.price,
                makingStep = JsonSerializer.Serialize(FoodAndIngredients.makingStep)
            };
    

            _db.Foods.Add(newFood);
            await _db.SaveChangesAsync();

            var newIngredient = new FoodIngredients();
            var newFoodIngredientUsage = new FoodIngredientUsage();

            for (var i = 0; i < FoodAndIngredients.ingredientName.Count; i++)
            {
                newIngredient = new FoodIngredients
                {
                    id = Guid.NewGuid(),
                    ingredientName = FoodAndIngredients.ingredientName[i],
                    sugarPerGram = FoodAndIngredients.IsugarPerGram[i],
                    saltPerGram = FoodAndIngredients.IsaltPerGram[i],
                    carbsPerGram = FoodAndIngredients.IcarbsPerGram[i],
                    proteinPerGram = FoodAndIngredients.IproteinPerGram[i],
                    pricePerKg = FoodAndIngredients.IpricePerKg[i],
                };


                newFoodIngredientUsage = new FoodIngredientUsage
                {
                    foodId = newFood.id,
                    foodIngredientId = newIngredient.id,
                    totalGr = FoodAndIngredients.totalGr[i],
                };
    
                _db.FoodIngredients.Add(newIngredient);
                _db.FoodIngredientsUsage.Add(newFoodIngredientUsage);

            }

            await _db.SaveChangesAsync();

            var result = await _db.Foods.Include(a => a.IngredientsUsage).ThenInclude(b => b.foodIngredients).FirstOrDefaultAsync(a => a.id == newFood.id);

            return new FoodAndIngredientResult
            {
                id = result.id,
                foodName = result.foodName,
                carbsPerGram = result.carbsPerGram,
                proteinPerGram = result.proteinPerGram,
                price = result.price,
                makingStep = JsonSerializer.Deserialize<List<string>>(result.makingStep),

                ingredients = result.IngredientsUsage.Select(a => new IngredientResult
                {
                    ingredientName = a.foodIngredients.ingredientName,
                    totalGr = a.totalGr,
                    carbsPerGram = a.foodIngredients.carbsPerGram,
                    proteinPerGram = a.foodIngredients.proteinPerGram,
                }).ToList()

            };
    
    }
    }
}
