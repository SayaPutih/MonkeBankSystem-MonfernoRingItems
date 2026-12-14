using MediatR;
using MonfernoRingItems.Models.Balance;
using MonfernoRingItems.Repository.Interface;

namespace MonfernoRingItems.Features.Balance.GetBalance
{
    public class GetBalanceQueryHandler : IRequestHandler<GetBalanceQuery, RequestBalanceModelDTO?>
    {
        private readonly IBalanceRepository _balanceRepository;
        public GetBalanceQueryHandler(IBalanceRepository balanceRepository)
        {
            _balanceRepository = balanceRepository;
        }
        public async Task<RequestBalanceModelDTO?> Handle(GetBalanceQuery request, CancellationToken cancellationToken)
        {
            var result = await _balanceRepository.GetById(request.Id,request.UserId,cancellationToken);

            if (result == null) throw new Exception("Nothing With That Id");
            return new RequestBalanceModelDTO
            {
                BalanceName = result.BalanceName,
                BalanceAmount = result.BalanceAmount,
            };

        }
    }
}


/*

25 - 8
22 - 9
20 - 10
18 - 11
16 - 12
14 - 13
13 - 14
12 - 15
*/