//using Microsoft.AspNetCore.Mvc;
//using MediatR;
//using Microsoft.AspNetCore.Mvc;
//using MonfernoRingItems.DataContext;
//using MonfernoRingItems.Models.OLD.FoodIngredientUsage;
//using MonfernoRingItems.Services.OLD.FoodService;

//namespace MonfernoRingItems.Controllers.OLD.Food
//{
//    [ApiController]
//    [Route("api/v1/[controller]")]
//    public class FoodIngredientsController : ControllerBase
//    {
//        private readonly FoodIngredientUsageService _service;

//        public FoodIngredientsController(FoodIngredientUsageService service)
//        {
//            _service = service;
//        }

//        [HttpPost("insert-Food-Ingredient-Usage")]
//        public async Task<IActionResult> CreateANewFoodIngredientConnectionC([FromBody]FoodIngredientUsageListInsertModel insertModel)
//        {
//            var FoodIngredientConnection = await _service.CreateANewFoodIngredientConnection(insertModel);
//            if (FoodIngredientConnection == null) return NotFound(FoodIngredientConnection);
//            return Ok(FoodIngredientConnection);
//        }


//        [HttpPost("insert-New-Food-Ingredient-Usage")]
//        public async Task<IActionResult> CreateANewFoodAndIngredientC([FromBody]InsertNewFoodAndIngredientList insertModel)
//        {
//            var FoodIngredientConnection = await _service.CreateANewFoodAndIngredient(insertModel);
//            if (FoodIngredientConnection == null) return NotFound(FoodIngredientConnection);
//            return Ok(FoodIngredientConnection);
//        }


//        [HttpPut("update-food-and-ingredient/{id}")]
//        public async Task<IActionResult> UpdateFoodAndIngredientC(Guid id, [FromBody]InsertNewFoodAndIngredientList updateModel)
//        {
//            var FoodIngredientConnection = await _service.UpdateFoodAndIngredient(id, updateModel);
//            if (FoodIngredientConnection == null) return NotFound(FoodIngredientConnection);
//            return Ok(FoodIngredientConnection);
//        }

//    }
//}
