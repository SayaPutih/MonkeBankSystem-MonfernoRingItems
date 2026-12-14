using MediatR;
using MonfernoRingItems.Models.Balance;

namespace MonfernoRingItems.Features.Balance.GetBalance
{
    public record GetBalanceQuery(Guid Id,Guid UserId) : IRequest<RequestBalanceModelDTO?>;
}
