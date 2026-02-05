using Microsoft.Extensions.Options;
using PravaLite.Infrastructure;
using PravaLite.Infrastructure.Repository;
using PravaLite.Pages.Shared;

namespace PravaLite.Pages
{
    public class OkModel : BasePageModel
    {
        public OkModel(LoggedUser loggedUser,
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
