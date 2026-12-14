//using MediatR;
//using Microsoft.EntityFrameworkCore;
//using MonfernoRingItems.DataContext;
//using MonfernoRingItems.Models.OLD.ModelResponse.Food;

//namespace MonfernoRingItems.Handler.OLD.Food
//{
//    public record GetAllFoodsQuery() : IRequest<List<ListAllFoodResponse>>;
//    public class ListAllFoodHandlers : IRequestHandler<GetAllFoodsQuery, List<ListAllFoodResponse>>
//    {
//        private readonly AppDbContext _db;

//        public ListAllFoodHandlers(AppDbContext db)
//        {
//            _db = db;
//        }
//        public async Task<List<ListAllFoodResponse>> Handle(GetAllFoodsQuery request, CancellationToken cancellationToken)
//        {
//            return await _db.Foods
//                .Select(f => new ListAllFoodResponse
//                {
//                    listId = f.id,
//                    listFoodName = f.foodName,
//                    listCarbsPerGram = f.carbsPerGram,
//                    listProteinPerGram = f.proteinPerGram,
//                    listPrice = f.price
//                }).ToListAsync(cancellationToken);
//        }

//    }
//}
