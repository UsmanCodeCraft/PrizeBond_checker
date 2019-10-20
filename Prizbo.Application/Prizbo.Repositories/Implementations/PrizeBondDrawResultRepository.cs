using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Prizbo.Entities;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Prizbo.Common;
using System.Data.Common;
using System.Data;
using System;

namespace Prizbo.Repositories
{
    public class PrizeBondDrawResultRepository : GenericRepository<PrizeBondDrawResult>, IPrizeBondDrawResultRepository
    {
        public PrizeBondDrawResultRepository(DbContext context) : base(context)
        {

        }

        public async Task<IEnumerable<PrizeBondResult>> SearchPrizeBondAsync(int denominationID, int drawNumber, IEnumerable<string> prizeBondNumbers)
        {
            // Create a data table object from list of prizeBondNumbers
            // (as a data table of User-Defined Table Type StringListTableType - see Sql Server)
            var prizeBondNumbersDT = DataTableHelper.CreateStringListTable(prizeBondNumbers);
            SqlParameter[] parms = new SqlParameter[3];
            List<PrizeBondResult> result = new List<PrizeBondResult>();

            parms[0] = new SqlParameter() { ParameterName = "@DenominationID", SqlDbType = System.Data.SqlDbType.Int, SqlValue = denominationID    };
            parms[1] = new SqlParameter() { ParameterName = "@DrawNumber", SqlDbType = System.Data.SqlDbType.Int, SqlValue = drawNumber };
            parms[2] = new SqlParameter() { ParameterName = "@PrizeBondNumbers", TypeName = "StringListTableType", SqlValue = prizeBondNumbersDT };

            using (var connection = context.Database.GetDbConnection())
            {
                SqlCommand cmd = GetCommand(connection, "Prizbo_Search", CommandType.StoredProcedure);
                cmd.Parameters.AddRange(parms);
                await connection.OpenAsync();
                try
                {
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            result.Add(new PrizeBondResult()
                            {
                                DrawDate = Convert.ToDateTime(reader["DrawDate"]),
                                DrawLocation = reader["DrawLocation"].ToString(),
                                DrawNumber = (int)reader["DrawNumber"],
                                PrizeBondNumber = reader["PrizeBondNumber"].ToString(),
                                PrizeBondPosition = (int)reader["PrizeBondPosition"],
                                PrizeBondRewardAmount = (int)reader["PrizeBondRewardAmount"]
                            });
                        }
                    }
                }
                finally
                {
                    connection.Close();
                }
            }

            return result;
        }

        private SqlCommand GetCommand(DbConnection connection, string commandText, CommandType commandType)
        {
            SqlCommand command = new SqlCommand(commandText, connection as SqlConnection);
            command.CommandType = commandType;
            return command;
        }
    }
}
