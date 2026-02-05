using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace PravaLite.Infrastructure.Repository;

public class UserRepository(IOptions<DatabaseOptions> databaseOptions) : BaseRepository(databaseOptions)
{
    public User GetUser(string adLogin)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        SqlDataAdapter adapter = new SqlDataAdapter("web.spGetPravaUser", connection);
        adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        adapter.SelectCommand.Parameters.AddWithValue("@ADlogin", adLogin);
        adapter.SelectCommand.Parameters.AddWithValue("@FORM", "default");
        adapter.SelectCommand.Parameters.Add("@idLogUser", SqlDbType.Int).Direction = ParameterDirection.Output;
        connection.Open();
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        DataView view = new DataView(ds.Tables[ds.Tables.Count - 1]);
        connection.Close();

        var accessRights = new Dictionary<string, bool>();
        foreach (DataRowView record in view)
        {
            if (record["Dlazdice"] != DBNull.Value)
            {
                accessRights.Add(record["Dlazdice"].ToString()!, (int)record["MaPravo"] == 1);
            }
        }

        return new User(
            AdLogin: adLogin,
            ID: (adapter.SelectCommand.Parameters["@idLogUser"].Value is not DBNull) ? Convert.ToInt32(adapter.SelectCommand.Parameters["@idLogUser"].Value) : 0,
            AccessRights: accessRights);
    }

    public async Task<bool> HasDelegatedRights(string adLogin)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        SqlCommand command = new SqlCommand("web.spMamPredanePravomoce", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@ADlogin", adLogin);
        connection.Open();
        int? result = await command.ExecuteScalarAsync() as int?;
        connection.Close();

        return (result != null && result == 1);
    }

    public async Task<int> GetCancelCount(string adLogin)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        SqlCommand command = new SqlCommand("web.spGetPocetPozadavkuKeZruseni", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@ADlogin", adLogin);
        command.Parameters.Add("@PocetPozadavku", SqlDbType.Int).Direction = ParameterDirection.Output;
        connection.Open();
        await command.ExecuteNonQueryAsync();
        connection.Close();

        return (command.Parameters["@PocetPozadavku"].Value is not DBNull) ? Convert.ToInt32(command.Parameters["@PocetPozadavku"].Value) : 0;
    }

    public async Task<int> GetApproveCount(string adLogin)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        SqlCommand command = new SqlCommand("web.spGetPocetPozadavkuKeSchvaleni", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@ADlogin", adLogin);
        command.Parameters.Add("@PocetPozadavku", SqlDbType.Int).Direction = ParameterDirection.Output;
        connection.Open();
        await command.ExecuteNonQueryAsync();
        connection.Close();

        return (command.Parameters["@PocetPozadavku"].Value is not DBNull) ? Convert.ToInt32(command.Parameters["@PocetPozadavku"].Value) : 0;
    }

    public List<UserDelegations> GetUserDelegations(string adLogin)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        SqlDataAdapter adapter = new SqlDataAdapter("web.spGetKdoPredalPravomoce", connection);
        adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        adapter.SelectCommand.Parameters.AddWithValue("@ADlogin", adLogin);
        connection.Open();
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        DataView view = new DataView(ds.Tables[ds.Tables.Count - 1]);
        connection.Close();

        var delegations = new List<UserDelegations>();
        foreach (DataRowView record in view)
        {
            delegations.Add(new UserDelegations(
                Convert.ToString(record["PravomocePredal"])!,
                record["dtZastup_Od"] == DBNull.Value ? null : Convert.ToDateTime(record["dtZastup_Od"]),
                record["dtZastup_Do"] == DBNull.Value ? null : Convert.ToDateTime(record["dtZastup_Do"])));
        }

        return delegations;
    }

    public record User(
        string AdLogin,
        int ID,
        Dictionary<string, bool> AccessRights);

	public record UserDelegations(
        string User,
        DateTime? From,
        DateTime? To);
}
