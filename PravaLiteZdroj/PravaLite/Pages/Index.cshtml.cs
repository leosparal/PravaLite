using Microsoft.Extensions.Options;
using PravaLite.Infrastructure;
using PravaLite.Infrastructure.Repository;
using PravaLite.Pages.Shared;
using static PravaLite.Infrastructure.Repository.UserRepository;

namespace PravaLite.Pages
{
    public class IndexModel : BasePageModel
    {
        public int CancelCount { get; private set; }
        public int ApproveCount { get; private set; }
        public bool HasDelegatedRights { get; private set; }
        public List<UserDelegations> DelegationFromAnotherUser { get; private set; }

        private readonly UserRepository _userRepository;

        public IndexModel(LoggedUser loggedUser,
            IOptions<AppOptions> appOptions,
            UserRepository userRepository)
            : base(loggedUser, appOptions)
        {
            _userRepository = userRepository;
            DelegationFromAnotherUser = new List<UserDelegations>();
        }

        public async Task OnGetAsync()
        {
            CancelCount = await _userRepository.GetCancelCount(CurrentUser.Login);
            ApproveCount = await _userRepository.GetApproveCount(CurrentUser.Login);
            HasDelegatedRights = await _userRepository.HasDelegatedRights(CurrentUser.Login);
            DelegationFromAnotherUser = _userRepository.GetUserDelegations(CurrentUser.Login);
        }
    }
}