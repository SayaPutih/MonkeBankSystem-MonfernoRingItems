//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using MonfernoRingItems.DataContext;
//using MonfernoRingItems.Entities.OLD;
//using MonfernoRingItems.Models.OLD.FoodIngredientModel;

//namespace MonfernoRingItems.Services.OLD.FoodService
//{
//    public class FoodIngredientService
//    {
//        private readonly AppDbContext _db;
        
//        public FoodIngredientService(AppDbContext db)
//        {
//            _db = db;
//        }

//        public async Task<List<FoodIngredients>> GetAllFoodIngredient()
//        {
//            var result = await _db.FoodIngredients.ToListAsync();
//            if (result == null) return null;
//            return result;
//        }

//        public async Task<FoodIngredients> InsertAFoodIngredient(FoodIngredientInsertModel FoodIngredient)
//        {
//            var result = _db.FoodIngredients.FirstOrDefault(a => a.ingredientName == FoodIngredient.ingredientName);
//            if (result != null) return null;

//            var insert = new FoodIngredients
//            {
//                id = Guid.NewGuid(),
//                ingredientName = FoodIngredient.ingredientName,
//                sugarPerGram = FoodIngredient.sugarPerGram,
//                carbsPerGram = FoodIngredient.carbsPerGram,
//                proteinPerGram = FoodIngredient.proteinPerGram,
//            };

//            _db.FoodIngredients.Add(insert);
//            await _db.SaveChangesAsync();
//            return insert;

//        }

//        public async Task<FoodIngredients> UpdateAFoodIngredient(Guid id,FoodIngredientInsertModel FoodIngredient)
//        {
//            var result = _db.FoodIngredients.FirstOrDefault(a => a.id == id);
//            if (result == null) return null;

//            var insert = new FoodIngredients
//            {
//                id = Guid.NewGuid(),
//                ingredientName = FoodIngredient.ingredientName,
//                sugarPerGram = FoodIngredient.sugarPerGram,
//                carbsPerGram = FoodIngredient.carbsPerGram,
//                proteinPerGram = FoodIngredient.proteinPerGram,
//            };

//            _db.FoodIngredients.Update(insert);
//            await _db.SaveChangesAsync();
//            return insert;
//        }

//        public async Task<FoodIngredients> DeleteAFoodIngredient(Guid id)
//        {
//            var result = _db.FoodIngredients.FirstOrDefault(a => a.id == id);
//            if (result == null) return null;

//            _db.FoodIngredients.Remove(result);
//            await _db.SaveChangesAsync();
//            return result;
//        }
//    }
//}
