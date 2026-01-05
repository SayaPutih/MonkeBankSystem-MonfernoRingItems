using MediatR;
using Microsoft.AspNetCore.Mvc;
using MonfernoRingItems.Handler.Food;
using static MonfernoRingItems.Handler.Food.ListAllFoodHandlers;
using MonfernoRingItems.Services.FoodService;
using MonfernoRingItems.Models.FoodModel;

namespace MonfernoRingItems.Controllers.Food
{
    [ApiController]
    [Route("api/v1/[controller]")]

    public class FoodController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly FoodService _service;
        public FoodController(IMediator mediator, FoodService service)
        {
            _mediator = mediator;
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tempFinder = await _mediator.Send(new GetAllFoodsQuery());
            return Ok(tempFinder);
        }

        [HttpPost("Insert-Food-And-Ingredients")]
        public async Task<IActionResult> InsertFoodAndIngredientsC([FromBody] FoodAndIngredientsInsertModel tempInserter)
        {
            var tempFinder = await _service.InsertFoodAndIngredients(tempInserter);
            return Ok(tempFinder);
        }
    }
}
