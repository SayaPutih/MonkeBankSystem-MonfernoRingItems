using MediatR;
using MonfernoRingItems.Models.Authentication;
using MonfernoRingItems.Repository.Authentication;

namespace MonfernoRingItems.Features.Authentication.GetUser
{
    public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserModel?>
    {
        private readonly UserRepository _userRepository;
        public GetUserQueryHandler(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<UserModel> Handle(GetUserQuery command , CancellationToken cancellationToken)
        {
            var result = await _userRepository.GetById(command.Id, cancellationToken);
            if (result == null) { return null; }
            return new UserModel
            {
                UserName = result.UserName,
                Email = result.Email,
            };
        }
    }
}
