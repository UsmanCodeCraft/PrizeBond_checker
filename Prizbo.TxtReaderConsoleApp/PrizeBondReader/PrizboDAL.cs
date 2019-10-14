using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;
using PrizeBondReader.Helper;

namespace PrizeBondReader
{
    public static class PrizboDAL
    {
        private static string CONNECTIONSTRING = "Server=.;Database=PrizboPK;Trusted_Connection=True;ConnectRetryCount=0";

        public static void Prizbo_AddDrawResult(PrizeBond prizeBond)
        {
            // Create a data table object from list of secondWinnerList
            // (as a data table of User-Defined Table Type IntegerListTableType - see SQL Server)
            var secondWinnerList = DataTableHelper.CreateIntegerListTable(prizeBond.SecondWinnderBondNumbers);

            // Create a data table object from list of thirdWinnerBondNumbers
            // (as a data table of User-Defined Table Type IntegerListTableType - see Sql Server)
            var thirdWinnerBondNumbers = DataTableHelper.CreateIntegerListTable(prizeBond.ThirdWinnerBondNumbers);

            SqlParameter[] parms = new SqlParameter[10];

            parms[0] = new SqlParameter("@DrawBondValue", SqlDbType.Int);
            parms[0].Value = prizeBond.DrawBondValue;
            parms[1] = new SqlParameter("@DrawCity", SqlDbType.VarChar, 150);
            parms[1].Value = prizeBond.DrawCity;
            parms[2] = new SqlParameter("@DrawDate", SqlDbType.DateTime2);
            parms[2].Value = prizeBond.DrawDate;
            parms[3] = new SqlParameter("@DrawNumber", SqlDbType.Int);
            parms[3].Value = prizeBond.DrawNumber;
            parms[4] = new SqlParameter("@FirstWinnerBondNumber", SqlDbType.Int);
            parms[4].Value = prizeBond.FirstWinnerBondNumber;
            parms[5] = new SqlParameter("@FirstWinnerBondPrize", SqlDbType.Int);
            parms[5].Value = prizeBond.FirstWinnerBondPrize;
            parms[6] = new SqlParameter("@SecondWinnderBondNumbers", SqlDbType.Structured);
            parms[6].TypeName = "IntegerListTableType";
            parms[6].Value = secondWinnerList;
            parms[7] = new SqlParameter("@SecondWinnerBondPrize", SqlDbType.Int);
            parms[7].Value = prizeBond.SecondWinnerBondPrize;
            parms[8] = new SqlParameter("@ThirdWinnerBondNumbers", SqlDbType.Structured);
            parms[8].TypeName = "IntegerListTableType";
            parms[8].Value = thirdWinnerBondNumbers;
            parms[9] = new SqlParameter("@ThirdWinnerBondPrize", SqlDbType.Int);
            parms[9].Value = prizeBond.ThirdWinnerBondPrize;
            
            ExecuteScalar("Prizbo_AddDrawResult", parms);

        }

        private static void ExecuteScalar(string procedureName, SqlParameter[] parameters)
        {

            try
            {
                using (DbConnection connection = GetConnection())
                {
                    DbCommand cmd = GetCommand(connection, procedureName, CommandType.StoredProcedure);

                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                //LogException("Failed to ExecuteScalar for " + procedureName, ex, parameters);
                throw;
            }

        }

        private static SqlConnection GetConnection()
        {
            SqlConnection connection = new SqlConnection(CONNECTIONSTRING);
            if (connection.State != ConnectionState.Open)
                connection.Open();
            return connection;
        }

        private static DbCommand GetCommand(DbConnection connection, string commandText, CommandType commandType)
        {
            SqlCommand command = new SqlCommand(commandText, connection as SqlConnection);
            command.CommandType = commandType;
            return command;
        }
    }
}
