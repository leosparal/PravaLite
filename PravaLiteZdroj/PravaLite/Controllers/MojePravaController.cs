using Microsoft.AspNetCore.Mvc;
using PravaLite.Infrastructure;
using PravaLite.Infrastructure.Repository;
using System.Data;

namespace PravaLite.Controllers;

[ApiController]
[Route("data/moje-prava/")]
public class MojePravaController : ControllerBase
{
    public readonly LoggedUser _currentUser;
    private readonly MojePravaRepository _mojePravaRepository;

    private const string pageName = "moje-prava";

    public MojePravaController(
        LoggedUser currentUser, 
        MojePravaRepository mojePravaRepository)
    {
        _currentUser = currentUser;
        _mojePravaRepository = mojePravaRepository;
    }

    [HttpGet("prava-osoby")]
    public ActionResult<string> PravaOsoby()
    {
        var view = _mojePravaRepository.PravaOsoby(_currentUser.Login, pageName);

        string[] PozadovanePolozky = { "Firma", "NazevAplikace", "NazevSkupinaPrav", "PopisAplikace", "IDPRAVA" };
        string json = "{ \"data\": [";
        int y = 0;
        foreach (DataRowView row in view)
        {
            json += "{";
            for (int i = 0; i < PozadovanePolozky.Length; i++)
            {
                string identifikator = PozadovanePolozky[i];
                if (i == PozadovanePolozky.Length - 1) { identifikator = "DT_RowId"; }
                string PozadovanaPolozka = PozadovanePolozky[i];
                json += "\"" + identifikator + "\":\"" + Convert.ToString(row[PozadovanaPolozka])!.Replace("\"", "'").Replace("\t", "").Replace("\n", "").Replace("\r", "").Replace("\\", "\\\\") + "\",";
            }
            json = json.Substring(0, json.Length - 1);
            json += "},";
            y++;
        }
        if (view.Count > 0)
        {
            json = json.Substring(0, json.Length - 1);
        }
        json += "]}";

        return json;
    }
}
