using Microsoft.Extensions.Options;
using PravaLite.Infrastructure;
using PravaLite.Infrastructure.Repository;
using PravaLite.Pages.Shared;

namespace PravaLite.Pages
{
    public class VpnModel : BasePageModel
    {
        public VpnModel(LoggedUser loggedUser,
            IOptions<AppOptions> appOptions,
            UserRepository userRepository)
            : base(loggedUser, appOptions)
        {
        }

        public void OnGet()
        {
        }
    }
}
