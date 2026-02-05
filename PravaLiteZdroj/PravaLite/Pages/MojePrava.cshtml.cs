using PravaLite.Infrastructure.Repository;
using PravaLite.Infrastructure;
using PravaLite.Pages.Shared;
using Microsoft.Extensions.Options;

namespace PravaLite.Pages
{
    public class MojePrava : BasePageModel
    {
        private readonly MojePravaRepository _mojePravaRepository;

        public string Jmeno { get; private set; }
        public string Prijmeni { get; private set; }
        public string Oscis { get; private set; }
        public string Oddeleni { get; private set; }
        public string Funkce { get; private set; }

        public MojePrava(LoggedUser loggedUser,
            IOptions<AppOptions> appOptions,
            MojePravaRepository mojePravaRepository)
            : base(loggedUser, appOptions)
        {
            _mojePravaRepository = mojePravaRepository;

            var row = _mojePravaRepository.UzivatelInfo(CurrentUser.Login);
            Jmeno = row["Jmeno"].ToString() ?? "";
            Prijmeni = row["Prijmeni"].ToString() ?? "";
            Oscis = row["OSCIS"].ToString() ?? "";
            Oddeleni = row["oddeleni"].ToString() ?? "";
            Funkce = row["funkce"].ToString() ?? "";
        }

        public void OnGet()
        {
        }
    }
}
