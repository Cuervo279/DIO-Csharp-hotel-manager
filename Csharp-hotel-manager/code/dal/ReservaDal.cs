using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharp_hotel_manager.code.dal
{
    internal class ReservaDal
    {
        StringBuilder sql = new StringBuilder();
        public DataTable CarregaReservas()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(dal.StringConexao()))
                {
                    conn.Open();

                    sql.Clear();

                    sql.Append(" SELECT                  ");
                    sql.Append("        r.ID_RESERVA,    ");
                    sql.Append("        h.NOME_PESSOA,   ");
                    sql.Append("        r.SUITE_RESERVA, ");
                    sql.Append("        r.DIAS_RESERVA,  ");
                    sql.Append("        r.TOTAL_RESERVA  ");
                    sql.Append(" FROM                    ");
                    sql.Append("        TBL_RESERVA r    ");
                    sql.Append(" INNER                   ");
                    sql.Append(" JOIN TBL_PESSOA h       ");
                    sql.Append(" ON r.HOSPEDE_RESERVA = h.ID_PESSOA ");

                    using (SQLiteCommand cmd = new SQLiteCommand(sql.ToString(), conn))
                    {

                        DataTable dt = new DataTable();

                        SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);

                        da.Fill(dt);

                        return dt;
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
