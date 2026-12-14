//using MediatR;
//using Microsoft.AspNetCore.Mvc;
//using static MonfernoRingItems.Handler.OLD.Food.ListAllFoodHandlers;
//using MonfernoRingItems.Models.OLD.FoodModel;
//using MonfernoRingItems.Services.OLD.FoodService;
//using MonfernoRingItems.Handler.OLD.Food;

//namespace MonfernoRingItems.Controllers.OLD.Food
//{
//    [ApiController]
//    [Route("api/v1/[controller]")]

//    public class FoodController : ControllerBase
//    {
//        private readonly IMediator _mediator;
//        private readonly FoodService _service;
//        public FoodController(IMediator mediator, FoodService service)
//        {
//            _mediator = mediator;
//            _service = service;
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetAll()
//        {
//            var tempFinder = await _mediator.Send(new GetAllFoodsQuery());
//            return Ok(tempFinder);
//        }

//        [HttpPost("Insert-Food-And-Ingredients")]
//        public async Task<IActionResult> InsertFoodAndIngredientsC([FromBody]FoodAndIngredientsInsertModel tempInserter)
//        {
//            try
//            {
//                var tempFinder = await _service.InsertFoodAndIngredients(tempInserter);
//                return Ok(tempFinder);
//            }
//            catch (ArgumentException ex)
//            {
//                return BadRequest(new {message = ex.Message});
//            }
//        }

//        [HttpDelete("Delete-Food-By-Id/{id}")]
//        public async Task<IActionResult> DeleteFoodById(Guid id)
//        {
//            // DEBUG: Langsung return OK buat ngetes rute
//            // return Ok($"Rute masuk! ID yang diterima: {id}"); 
//            if (id == null) return BadRequest("Please Enter a Valid GUID");

//            var deleteThis = await _service.RemoveFoodById(id);

//            if (deleteThis == null)
//            {
//                // Berarti rute bener, tapi datanya emang ga ada di DB
//                return NotFound($"Data dengan ID {id} nggak ada di DB, Master.");
//            }

//            return Ok(new { message = "Berhasil dihapus", data = deleteThis });
//        }

//    }
//}
