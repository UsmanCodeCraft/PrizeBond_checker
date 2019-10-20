using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Prizbo.Common
{
    /// <summary>
    /// Data table helper class
    /// </summary>
    public class DataTableHelper
    {
        /// <summary>
        /// Helper method for creating Data Tables
        /// </summary>
        /// <param name="listItems">ListItems</param>
        /// <returns>DataTable</returns>
        public static DataTable CreateIntegerListTable(IEnumerable<int> listItems)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ListItem", typeof(int));

            foreach (var item in listItems)
            {
                DataRow row = dt.NewRow();
                row["ListItem"] = item;
                dt.Rows.Add(row);
            }

            return dt;
        }

        /// <summary>
        /// Helper method for creating Data Tables
        /// </summary>
        /// <param name="listItems">ListItems</param>
        /// <returns>DataTable</returns>
        public static DataTable CreateStringListTable(IEnumerable<string> listItems)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ListItem", typeof(string));

            foreach (var item in listItems)
            {
                DataRow row = dt.NewRow();
                row["ListItem"] = item;
                dt.Rows.Add(row);
            }

            return dt;
        }
    }
}
