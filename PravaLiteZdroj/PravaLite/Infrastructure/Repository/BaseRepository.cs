using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Text.RegularExpressions;

namespace PravaLite.Infrastructure.Repository
{
    public class BaseRepository
    {
        protected readonly DatabaseOptions _databaseOptions;
        protected List<OperationResult> results = [];

        public BaseRepository(IOptions<DatabaseOptions> databaseOptions)
        {
            _databaseOptions = databaseOptions.Value ?? throw new ArgumentNullException(nameof(databaseOptions.Value));
        }

        protected void SetupConnection(SqlConnection connection)
        {
            results = new List<OperationResult>();
            connection.InfoMessage += new SqlInfoMessageEventHandler(SqlInfoHandler);
        }

        protected void SqlInfoHandler(object sender, SqlInfoMessageEventArgs e)
        {
            foreach (SqlError error in e.Errors)
            {
                var message = error.Message;
                bool isSuccess = error.Class == 1;

                if (error.Class == 0)
                {
                    var match = Regex.Match(error.Message, @"ErrorMessage:\s*(.*)");
                    // class 0 without error message is simple sql print
                    if (!match.Success) return;
                    message = match.Groups[1].Value;
                }

                results.Add(new OperationResult(isSuccess, message));
            }
        }
    }
}
