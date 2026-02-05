using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PravaLite.Infrastructure.Repository;
using PravaLite.Infrastructure;
using PravaLite.Pages.Shared;
using Microsoft.Extensions.Options;

namespace PravaLite.Pages
{
    public class SchvaleniModel : BasePageModel
    {
        public SchvaleniModel(LoggedUser loggedUser,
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
