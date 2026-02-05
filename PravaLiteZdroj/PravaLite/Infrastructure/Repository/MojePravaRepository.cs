using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace PravaLite.Infrastructure.Repository;

public class MojePravaRepository(IOptions<DatabaseOptions> databaseOptions) : BaseRepository(databaseOptions)
{
    public DataView PravaOsoby(string adLogin, string pageName)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        var adapter = new SqlDataAdapter("web.spGetPravaOsoby", connection);
        adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        adapter.SelectCommand.Parameters.AddWithValue("@ADlogin", adLogin);
        adapter.SelectCommand.Parameters.AddWithValue("@FORM", pageName);
        adapter.SelectCommand.Parameters.AddWithValue("@MojePrava", 1);
        adapter.SelectCommand.Parameters.AddWithValue("@JenAktivni", 1);
        connection.Open();
        var ds = new DataSet();
        adapter.Fill(ds);
        var view = new DataView(ds.Tables[ds.Tables.Count - 1]);
        connection.Close();

        return view;
    }

    public DataRowView UzivatelInfo(string adLogin)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        var adapter = new SqlDataAdapter("web.spGetInfoUser", connection);
        adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        adapter.SelectCommand.Parameters.AddWithValue("@ADlogin", adLogin);
        connection.Open();
        var ds = new DataSet();
        adapter.Fill(ds);
        var view = new DataView(ds.Tables[ds.Tables.Count - 1]);
        var row = view[0];
        connection.Close();

        return row;
    }
}
