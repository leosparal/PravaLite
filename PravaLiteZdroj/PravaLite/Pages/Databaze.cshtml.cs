using PravaLite.Infrastructure.Repository;
using PravaLite.Infrastructure;
using PravaLite.Pages.Shared;
using Microsoft.Extensions.Options;

namespace PravaLite.Pages
{
    public class DatabazeModel : BasePageModel
    {
        public Dictionary<string, string> TypyAkce { get; private set; }

        private readonly DatabaseRepository _databazeRepository;

        public DatabazeModel(LoggedUser loggedUser,
            IOptions<AppOptions> appOptions,
            DatabaseRepository databazeRepository)
            : base(loggedUser, appOptions)
        {
            _databazeRepository = databazeRepository;
        }

        public void OnGet()
        {
            TypyAkce = _databazeRepository.TypAkce();
        }
    }
}
