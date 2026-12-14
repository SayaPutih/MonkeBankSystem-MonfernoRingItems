using MediatR;
using MonfernoRingItems.Models.Authentication;

namespace MonfernoRingItems.Features.Authentication.GetUser
{
    public record GetUserQuery(Guid Id) : IRequest<UserModel>;
}
