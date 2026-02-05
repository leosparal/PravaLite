using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using PravaLite.Infrastructure;
using Microsoft.Extensions.Options;
using PravaLite.Infrastructure.Repository;

namespace PravaLite.Pages.Shared
{
    public class BasePageModel : PageModel
    {
        public readonly LoggedUser CurrentUser;
        public readonly AppOptions AppOptions;

        [ViewData]
        public string CurrentUserLogin { get; set; }

        public BasePageModel(LoggedUser loggedUser, IOptions<AppOptions> appOptions)
        {
            CurrentUser = loggedUser;
            CurrentUserLogin = CurrentUser.Login;
            AppOptions = appOptions.Value ?? throw new ArgumentNullException(nameof(appOptions.Value));
        }
    }
}
