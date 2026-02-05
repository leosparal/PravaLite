using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace PravaLite.Infrastructure.Repository;

public class DatabaseRepository(IOptions<DatabaseOptions> databaseOptions) : BaseRepository(databaseOptions)
{
    public Dictionary<string, string> TypAkce()
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        var adapter = new SqlDataAdapter("web.spGetLoginTypAkce", connection);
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

    public DataView MojeLoginy(string adLogin, string pageName, int aktivni)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        var adapter = new SqlDataAdapter("web.spGetMojeLoginy", connection);
        adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        adapter.SelectCommand.CommandTimeout = 120;
        adapter.SelectCommand.Parameters.AddWithValue("@ADlogin", adLogin);
        adapter.SelectCommand.Parameters.AddWithValue("@FORM", pageName);
        adapter.SelectCommand.Parameters.AddWithValue("@aktivni", aktivni);
        connection.Open();
        var ds = new DataSet();
        adapter.Fill(ds);
        var view = new DataView(ds.Tables[ds.Tables.Count - 1]);
        connection.Close();

        return view;
    }

    public string DbLoginAkce(string adLogin, string pageName, DataTable tbl)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        var command = new SqlCommand("web.spDbLoginAkce", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@ADlogin", adLogin);
        command.Parameters.AddWithValue("@FORM", pageName);
        command.Parameters.AddWithValue("@OsobaAplikaceLogin_IN", tbl);
        command.Parameters.Add("@MessageOut", SqlDbType.NVarChar, -1);
        command.Parameters["@MessageOut"].Direction = ParameterDirection.Output;

        connection.Open();
        command.ExecuteNonQuery();
        connection.Close();

        return Convert.ToString(command.Parameters["@MessageOut"].Value);
    }
}
