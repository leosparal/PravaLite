using PravaLite.Infrastructure.Repository;
using PravaLite.Infrastructure;
using PravaLite.Pages.Shared;
using Microsoft.Extensions.Options;

namespace PravaLite.Pages
{
    public class CovidModel : BasePageModel
    {
        public Dictionary<string, string> TypyTestu { get; private set; }
        public Dictionary<string, string> TypyVysledkuTestu { get; private set; }

        private readonly CovidRepository _covidRepository;

        public CovidModel(LoggedUser loggedUser,
            IOptions<AppOptions> appOptions,
            CovidRepository covidRepository)
            : base(loggedUser, appOptions)
        {
            _covidRepository = covidRepository;
        }

        public void OnGet()
        {
            TypyTestu = _covidRepository.TypyTestu();
            TypyVysledkuTestu = _covidRepository.TypyVysledkuTestu();
        }
    }
}
