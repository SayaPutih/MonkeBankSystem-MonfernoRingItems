//using Microsoft.EntityFrameworkCore;
//using MonfernoRingItems.DataContext;
//using FoodEnt = MonfernoRingItems.Entities.OLD.Food;
//using System.Collections.Generic;
//using System.Linq;
//using MonfernoRingItems.Entities.OLD;
//using MonfernoRingItems.Models.OLD.FoodIngredientUsage;

//namespace MonfernoRingItems.Services.OLD.FoodService
//{
//    public class FoodIngredientUsageService
//    {
//        private readonly AppDbContext _db;
//        public FoodIngredientUsageService(AppDbContext db)
//        {
//            _db = db;
//        }

//        //Insert Food Ingredient Usage
//        public async Task<FoodIngredientUsageListInsertModel> CreateANewFoodIngredientConnection(FoodIngredientUsageListInsertModel insertModel)
//        {
//            var checkFood = await _db.Foods.FirstOrDefaultAsync(a => a.id == insertModel.FoodId);
//            if (checkFood == null) return null;

//            for (var i = 0; i< insertModel.ListOfIngredient.Count; i++)
//            {
//                var checkIngredient = await _db.FoodIngredients.FirstOrDefaultAsync(a => a.id == insertModel.ListOfIngredient[i]);
//                if (checkIngredient == null) continue;

//                var insert = new FoodIngredientUsage
//                {
//                    foodId = insertModel.FoodId,
//                    foodIngredientId = insertModel.ListOfIngredient[i],
//                    totalGr = insertModel.totalGr[i]
//                };


//                _db.FoodIngredientsUsage.Add(insert);
//            }

//            await _db.SaveChangesAsync();

//            return insertModel;
//        }

//        //Insert Food but Ingredients Have
//        public async Task<InsertNewFoodAndIngredientList> CreateANewFoodAndIngredient(InsertNewFoodAndIngredientList insertModel)
//        {

//            var insertFood = new FoodEnt
//            {
//                id = Guid.NewGuid(),
//                foodName = insertModel.foodName,
//                carbsPerGram = insertModel.carbsPerGram,
//                proteinPerGram = insertModel.proteinPerGram,
//                price = insertModel.price,
//                makingStep = insertModel.makingStep
//            };

//            _db.Foods.Add(insertFood);

//            for (var i = 0; i < insertModel.listOfIngredients.Count; i++)
//            {
//                var checkIngredient = await _db.FoodIngredients.FirstOrDefaultAsync(a => a.id == insertModel.listOfIngredients[i]);
//                if (checkIngredient == null) continue;

//                var insert = new FoodIngredientUsage
//                {
//                    foodId = insertFood.id,
//                    foodIngredientId = insertModel.listOfIngredients[i],
//                    totalGr = insertModel.listOfGr[i]
//                };


//                _db.FoodIngredientsUsage.Add(insert);
//            }

//            await _db.SaveChangesAsync();

//            return insertModel;
//        }



//        //Update Food and Ingredients Existing
//        public async Task<InsertNewFoodAndIngredientList> UpdateFoodAndIngredient(Guid id,InsertNewFoodAndIngredientList updateModel)
//        {
//            var result = await _db.Foods.FirstOrDefaultAsync(a => a.id == id);
//            if (result == null) return null;


//            result.foodName = updateModel.foodName;
//            result.carbsPerGram = updateModel.carbsPerGram;
//            result.proteinPerGram = updateModel.proteinPerGram;
//            result.price = updateModel.price;
//            result.makingStep = updateModel.makingStep;

//            _db.Foods.Update(result);

//            var existingUsages = await _db.FoodIngredientsUsage.Where(u => u.foodId == id).ToListAsync();
//            var requestIngredientIds = updateModel.listOfIngredients.ToHashSet();


//            var toDelete = existingUsages.Where(u => !requestIngredientIds.Contains(u.foodIngredientId)).ToList();
//            _db.FoodIngredientsUsage.RemoveRange(toDelete);


//            var existingIngredientIds = existingUsages.Select(u => u.foodIngredientId).ToHashSet();

//            var toAdd = new List<FoodIngredientUsage>();

//            for(int i=0; i<updateModel.listOfIngredients.Count; i++)
//            {
//                if (existingIngredientIds.Contains(updateModel.listOfIngredients[i])) continue;

//                toAdd.Add(new FoodIngredientUsage
//                {
//                    foodId = id,
//                    foodIngredientId = updateModel.listOfIngredients[i],
//                    totalGr = updateModel.listOfGr[i]
//                });


//            }

//            await _db.FoodIngredientsUsage.AddRangeAsync(toAdd);
//            await _db.SaveChangesAsync();
//            return updateModel;
//        }
//    }
//}

///*
// using System;
//using System.Collections.Generic;
//using System.Linq;


//public class HelloWorld
//{
//    public static void Main(string[] args)
//    {
//        var ingredientId = new List<int> { 1, 2, 3, 4, 5 };
//        var existing = new List<int> {1,2,3,6,7};
        
//        var toDelete = existing.Where(a=> !ingredientId.Contains(a)).ToList();
//        var toInsert = ingredientId.Where(a => !existing.Contains(a)).ToList();
        
//        foreach (var id in toInsert)
//        {
//            Console.WriteLine(id);
//        }
//    }
//}

// */