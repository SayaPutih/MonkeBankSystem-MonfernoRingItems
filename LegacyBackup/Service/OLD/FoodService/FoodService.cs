//using Microsoft.EntityFrameworkCore;
//using MonfernoRingItems.DataContext;
//using MonfernoRingItems.Entities;
//using FoodEnt = MonfernoRingItems.Entities.OLD.Food;
//using System.Text.Json;
//using MonfernoRingItems.Models.OLD.FoodModel;

//namespace MonfernoRingItems.Services.OLD.FoodService
//{
//    public class FoodService
//    {

//        private readonly AppDbContext _db;
//        public FoodService(AppDbContext db)
//        {
//            _db = db;
//        }

//        public async Task<FoodEnt> RemoveFoodById(Guid id)
//        {
//            var tempFinder = await _db.Foods.FindAsync(id);
//            if (tempFinder == null) return null;

//            _db.Remove(tempFinder);
//            await _db.SaveChangesAsync();
//            return tempFinder;

//        }

//        public async Task<FoodAndIngredientResult> InsertFoodAndIngredients(FoodAndIngredientsInsertModel FoodAndIngredients)
//        {

//            //var SameIngredient = await _db.FoodIngredients.FirstOrDefaultAsync(a=>a.ingredientName = FoodAndIngredients.ingredientName);
//            //var SameFood = await _db.FoodIngredients.FirstOrDefaultAsync(a=>a.foodName = FoodAndIngredients.foodName);
//            int count = FoodAndIngredients.ingredientName.Count;
//            if (FoodAndIngredients.IsugarPerGram.Count != count ||
//                FoodAndIngredients.IsaltPerGram.Count != count ||
//                FoodAndIngredients.IcarbsPerGram.Count != count ||
//                FoodAndIngredients.IproteinPerGram.Count != count ||
//                FoodAndIngredients.IpricePerKg.Count != count ||
//                FoodAndIngredients.totalGr.Count != count)
//            {
//                // Lempar exception dengan pesan custom
//                throw new ArgumentException("Please Enter The Same Total Data for all ingredient properties.");
//            }


//            var newFood = new FoodEnt
//            {
//                id = Guid.NewGuid(),
//                foodName = FoodAndIngredients.foodName,
//                carbsPerGram = FoodAndIngredients.carbsPerGram,
//                proteinPerGram = FoodAndIngredients.proteinPerGram,
//                price = FoodAndIngredients.price,
//                makingStep = JsonSerializer.Serialize(FoodAndIngredients.makingStep)
//            };
    

//            _db.Foods.Add(newFood);
//            //await _db.SaveChangesAsync();

//            var newIngredient = new FoodIngredients();
//            var newFoodIngredientUsage = new FoodIngredientUsage();

//            for (var i = 0; i < FoodAndIngredients.ingredientName.Count; i++)
//            {
//                newIngredient = new FoodIngredients
//                {
//                    id = Guid.NewGuid(),
//                    ingredientName = FoodAndIngredients.ingredientName[i],
//                    sugarPerGram = FoodAndIngredients.IsugarPerGram[i],
//                    saltPerGram = FoodAndIngredients.IsaltPerGram[i],
//                    carbsPerGram = FoodAndIngredients.IcarbsPerGram[i],
//                    proteinPerGram = FoodAndIngredients.IproteinPerGram[i],
//                    pricePerKg = FoodAndIngredients.IpricePerKg[i],
//                };


//                newFoodIngredientUsage = new FoodIngredientUsage
//                {
//                    foodId = newFood.id,
//                    foodIngredientId = newIngredient.id,
//                    totalGr = FoodAndIngredients.totalGr[i],
//                };
    
//                _db.FoodIngredients.Add(newIngredient);
//                _db.FoodIngredientsUsage.Add(newFoodIngredientUsage);

//            }

//            await _db.SaveChangesAsync();

//            var result = await _db.Foods.Include(a => a.IngredientsUsage).ThenInclude(b => b.foodIngredients).FirstOrDefaultAsync(a => a.id == newFood.id);

//            return new FoodAndIngredientResult
//            {
//                id = result.id,
//                foodName = result.foodName,
//                carbsPerGram = result.carbsPerGram,
//                proteinPerGram = result.proteinPerGram,
//                price = result.price,
//                makingStep = JsonSerializer.Deserialize<List<string>>(result.makingStep),

//                ingredients = result.IngredientsUsage.Select(a => new IngredientResult
//                {
//                    ingredientName = a.foodIngredients.ingredientName,
//                    totalGr = a.totalGr,
//                    carbsPerGram = a.foodIngredients.carbsPerGram,
//                    proteinPerGram = a.foodIngredients.proteinPerGram,
//                }).ToList()

//            };
//        }
//    }
//}
