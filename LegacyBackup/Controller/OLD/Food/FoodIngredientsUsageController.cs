//using Microsoft.AspNetCore.Mvc;
//using MonfernoRingItems.DataContext;
//using MonfernoRingItems.Models.OLD.FoodIngredientUsage;
//using MonfernoRingItems.Services.OLD.FoodService;

//namespace MonfernoRingItems.Controllers.OLD.Food
//{
//    [ApiController]
//    [Route("api/v1/food-ingredient-usage")]
//    public class FoodIngredientsUsageController : ControllerBase
//    {
//        private readonly FoodIngredientUsageService _service;

//        public FoodIngredientsUsageController(FoodIngredientUsageService db)
//        {
//            _service = db;
//        }


//        [HttpPost]
//        [Route("create-food-ingredient-connection")]
//        public async Task<IActionResult> CreateANewFoodIngredientConnectionC([FromBody]FoodIngredientUsageListInsertModel inserModel)
//        {
//            if (inserModel == null)
//                return BadRequest("Request body is null");

//            var result = await _service.CreateANewFoodIngredientConnection(inserModel);
//            if (result == null) return NotFound("Food not found");

//            return Ok(result);
//        }
//    }
//}
