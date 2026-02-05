using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace PravaLite.Infrastructure.Repository;

public class CovidRepository
{
    private readonly DatabaseOptions _databaseOptions;

    public CovidRepository(IOptions<DatabaseOptions> databaseOptions)
    {
        _databaseOptions = databaseOptions.Value ?? throw new ArgumentNullException(nameof(databaseOptions.Value));
    }

    public Dictionary<string, string> TypyTestu()
    {
        using (SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString))
        {
            var adapter = new SqlDataAdapter("web.spGetCovidTypTestu", connection);
            adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            adapter.SelectCommand.CommandTimeout = 120;
            connection.Open();
            var ds = new DataSet();
            adapter.Fill(ds);
            var view = new DataView(ds.Tables[ds.Tables.Count - 1]);
            connection.Close();

            var typy = new Dictionary<string, string>();
            foreach (DataRowView Udaj in view)
            {
                typy.Add(Convert.ToString(Udaj["hodnota"]), Convert.ToString(Udaj["nazev"]));
            }

            return typy;
        }
    }

    public Dictionary<string, string> TypyVysledkuTestu()
    {
        using (SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString))
        {
            var adapter = new SqlDataAdapter("web.spGetCovidVysledekTestu", connection);
            adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            adapter.SelectCommand.CommandTimeout = 120;
            connection.Open();
            var ds = new DataSet();
            adapter.Fill(ds);
            var view = new DataView(ds.Tables[ds.Tables.Count - 1]);
            connection.Close();

            var typy = new Dictionary<string, string>();
            foreach (DataRowView Udaj in view)
            {
                typy.Add(Convert.ToString(Udaj["hodnota"]), Convert.ToString(Udaj["nazev"]));
            }

            return typy;
        }
    }

    public DataView GetInsertedCovidTest(string adLogin, string pageName)
    {
        using (SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString))
        {
            var adapter = new SqlDataAdapter("web.spGetInsertedCovidTest", connection);
            adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            adapter.SelectCommand.CommandTimeout = 120;
            adapter.SelectCommand.Parameters.AddWithValue("@ADlogin", adLogin);
            connection.Open();
            var ds = new DataSet();
            adapter.Fill(ds);
            var view = new DataView(ds.Tables[ds.Tables.Count - 1]);
            connection.Close();

            return view;
        }
    }

    public void ImportCovidTest(string adLogin, string pageName, string typTestu, string vysledekTestu, string datumTestu)
    {
        using (SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString))
        {
            var command = new SqlCommand("web.spImp_COVID_TEST", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.CommandTimeout = 120;
            command.Parameters.AddWithValue("@ADlogin", adLogin);
            command.Parameters.AddWithValue("@FORM", pageName);
            command.Parameters.AddWithValue("@TypTestu", typTestu);
            command.Parameters.AddWithValue("@VysledekTestu", vysledekTestu);
            command.Parameters.Add(new SqlParameter("@datumTestu", SqlDbType.DateTime));
            command.Parameters["@datumTestu"].Value = datumTestu;

            connection.Open();
            command.ExecuteNonQuery();
            connection.Close();
        }
    }
}
