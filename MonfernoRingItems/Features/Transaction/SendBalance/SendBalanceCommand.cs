using MediatR;
using MonfernoRingItems.Models.Transaction;
using MonfernoRingItems.Models.TransactionEntry;

namespace MonfernoRingItems.Features.Transaction.SendBalance
{
    public record SendBalanceCommand(SendBalanceRequestDTO Dto) : IRequest<SendBalanceResponse>;
}
