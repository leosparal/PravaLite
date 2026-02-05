using Microsoft.AspNetCore.Mvc;
using PravaLite.Infrastructure.Repository;
using PravaLite.Infrastructure;
using System.Data;

namespace PravaLite.Controllers;

[ApiController]
[Route("data/test-covid/")]
public class CovidController : ControllerBase
{
    public readonly LoggedUser _currentUser;
    private readonly CovidRepository _covidRepository;

    private const string pageName = "test-covid";

    public CovidController(
        LoggedUser currentUser,
        CovidRepository covidRepository)
    {
        _currentUser = currentUser;
        _covidRepository = covidRepository;
    }

    [HttpGet("historie-testu")]
    public ActionResult<string> HistorieTestu()
    {
        var view = _covidRepository.GetInsertedCovidTest(_currentUser.Login, pageName);

        string[] PozadovanePolozky = { "OSCIS", "Jmeno", "PRIJMENI", "dtCovidTest", "dtCovidTestPlatnostDo", "TypTestu", "VysledekTestu", "Platnost" };
        string json = "{ \"data\": [";
        int y = 0;
        foreach (DataRowView Udaj in view)
        {
            json += "{";
            for (int i = 0; i < PozadovanePolozky.Length; i++)
            {
                string identifikator = PozadovanePolozky[i];
                string PozadovanaPolozka = PozadovanePolozky[i];
                json += "\"" + identifikator + "\":\"" + Convert.ToString(Udaj[PozadovanaPolozka]).Replace("\"", "'").Replace("\t", "").Replace("\n", "").Replace("\r", "").Replace("\\", "\\\\") + "\",";
            }
            json = json.Substring(0, json.Length - 1);
            json += "},";
            y++;
            //if (y > 50) { break; }
        }
        if (view.Count > 0)
        {
            json = json.Substring(0, json.Length - 1);
        }
        json += "]}";

        return json;
    }

    [HttpPost("vysledek-testu")]
    [ValidateAntiForgeryToken]
    public ActionResult<string> VysledekTestu()
    {
        try
        {
            string typTestu = SharedFunctions.StripHTML(Convert.ToString(HttpContext.Request.Form["typ"]));
            string vysledekTestu = SharedFunctions.StripHTML(Convert.ToString(HttpContext.Request.Form["vysledek"]));
            string datumTestu = SharedFunctions.StripHTML(Convert.ToString(HttpContext.Request.Form["datum"]));

            _covidRepository.ImportCovidTest(_currentUser.Login, pageName, typTestu, vysledekTestu, datumTestu);

            return "1";
        }
        catch (Exception exp)
        {
            return exp.Message;
        }
    }
}
