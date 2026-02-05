using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Collections;
using System.Data;

namespace PravaLite.Infrastructure.Repository;

public class SchvaleniRepository(IOptions<DatabaseOptions> databaseOptions) : BaseRepository(databaseOptions)
{
    public DataView PozadavkyKeSchvaleni(string adLogin, string pageName)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        var adapter = new SqlDataAdapter("web.spGetPozadavkyKeSchvaleniHrom", connection);
        adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        adapter.SelectCommand.CommandTimeout = 120;
        adapter.SelectCommand.Parameters.AddWithValue("@ADlogin", adLogin);
        adapter.SelectCommand.Parameters.AddWithValue("@FORM", pageName);
        connection.Open();
        var ds = new DataSet();
        adapter.Fill(ds);
        var view = new DataView(ds.Tables[ds.Tables.Count - 1]);
        connection.Close();

        return view;
    }

    public (int akce, List<OperationResult> results) RekapitulaceSet(string adLogin, string pageName, string[] zaznamy)
    {
        // Zpracování řádků - překombinovaná šílenost kvůli přizpůsobení stávajícím procedurám, kvůli setřídění: požadavek+osoba - právo+hodnota
        Dictionary<string, ArrayList> pozadavky = new Dictionary<string, ArrayList>();
        foreach (string zaznam in zaznamy)
        {
            // Rozparsovat vstup
            string[] udaje = zaznam.Split(':');
            int idPozadavekPrava = Convert.ToInt32(udaje[0]);
            int idOsoba = Convert.ToInt32(udaje[1]);
            int idPozadavekPravaDet = Convert.ToInt32(udaje[2]);
            int idAplikace = Convert.ToInt32(udaje[3]);
            int idSkupinaPrav = Convert.ToInt32(udaje[4]);
            int prZrusPrava = Convert.ToInt32(udaje[5]);

            // Sestavit skupiny požadavek:osoba a právo:aplikace:skupina:hodnota
            string pozadavekKey = idPozadavekPrava + ":" + idOsoba;
            string pravoDetail = idPozadavekPravaDet + ":" + idSkupinaPrav + ":" + idSkupinaPrav + ":" + prZrusPrava;

            // Pokud požadavek není ve struktuře, přidat ho do ní
            if (!pozadavky.ContainsKey(pozadavekKey))
            {
                pozadavky.Add(pozadavekKey, new ArrayList());
            }

            // Přidat detail do seznamu detailů ve struktuře
            pozadavky[pozadavekKey].Add(pravoDetail);
        }

        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        SetupConnection(connection);

        // Založení akce
        SqlCommand command = new SqlCommand("web.spInsertAKCE", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@ADlogin", adLogin);
        command.Parameters.AddWithValue("@FORM", pageName);
        command.Parameters.AddWithValue("@TypAkce", 7);
        command.Parameters.Add("@idAkce", SqlDbType.Int).Direction = ParameterDirection.Output;

        int idAkce = 0;
        try
        {
            connection.Open();
            command.ExecuteNonQuery();
            idAkce = Convert.ToInt32(command.Parameters["@idAkce"].Value);
            connection.Close();
        }
        catch (Exception ex)
        {
            results.Add(new OperationResult(false, ex.Message));
        }
        finally
        {
            connection.Close();
        }

        if (idAkce == 0)
        {
            return (idAkce, results);
        }

        // Cyklus pro všechny požadavky
        foreach (KeyValuePair<string, ArrayList> pozadavek in pozadavky)
        {
            int idPozadavekPrava = Convert.ToInt32(pozadavek.Key.Split(':')[0]);
            int idOsoba = Convert.ToInt32(pozadavek.Key.Split(':')[1]);

            command = new SqlCommand("web.spInsertAkcePozadavekPrava", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@ADlogin", adLogin);
            command.Parameters.AddWithValue("@FORM", pageName);
            command.Parameters.AddWithValue("@idAkce", idAkce);
            command.Parameters.AddWithValue("@IdOsoba", idOsoba);
            command.Parameters.AddWithValue("@idPozadavekPrava", idPozadavekPrava);
            command.Parameters.Add("@idAkcePozadavekPrava", SqlDbType.Int).Direction = ParameterDirection.Output;
            connection.Open();
            command.ExecuteNonQuery();
            int idAkcePozadavekPrava = Convert.ToInt32(command.Parameters["@idAkcePozadavekPrava"].Value);
            connection.Close();

            // Cyklus pro všechny skupiny práv
            foreach (string detail in pozadavek.Value)
            {
                int idPozadavekPravaDet = Convert.ToInt32(detail.Split(':')[0]);
                int idAplikace = Convert.ToInt32(detail.Split(':')[1]);
                int idSkupinaPrav = Convert.ToInt32(detail.Split(':')[2]);
                int prZrusPrava = Convert.ToInt32(detail.Split(':')[3]);

                command = new SqlCommand("web.spInsertAkcePozadavekPravaDet", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ADlogin", adLogin);
                command.Parameters.AddWithValue("@FORM", pageName);
                command.Parameters.AddWithValue("@idAkce", idAkce);
                command.Parameters.AddWithValue("@idAkcePozadavekPrava", idAkcePozadavekPrava);
                command.Parameters.AddWithValue("@idPozadavekPravaDet", idPozadavekPravaDet);
                command.Parameters.AddWithValue("@idAplikace", idAplikace);
                command.Parameters.AddWithValue("@idSkupinaPrav", idSkupinaPrav);
                command.Parameters.AddWithValue("@prZrusPrava", prZrusPrava);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();
                }
                catch (Exception ex)
                {
                    results.Add(new OperationResult(false, ex.Message));
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        return (idAkce, results);
    }

    public DataView RekapitulaceGet(string adLogin, string pageName, int idAkce)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);

        var adapter = new SqlDataAdapter("web.spGetShrnutiAkcePozadavekTable", connection);
        adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        adapter.SelectCommand.CommandTimeout = 120;
        adapter.SelectCommand.Parameters.AddWithValue("@ADlogin", adLogin);
        adapter.SelectCommand.Parameters.AddWithValue("@FORM", pageName);
        adapter.SelectCommand.Parameters.AddWithValue("@idAkce", idAkce);
        connection.Open();
        var ds = new DataSet();
        adapter.Fill(ds);
        var view = new DataView(ds.Tables[ds.Tables.Count - 1]);
        connection.Close();

        return view;
    }
}
