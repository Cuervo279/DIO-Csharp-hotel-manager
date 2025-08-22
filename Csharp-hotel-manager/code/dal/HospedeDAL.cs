using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace Csharp_hotel_manager.code.dal
{
    internal class HospedeDAL
    {
        StringBuilder sql = new StringBuilder();

        public void CarregaHospedes(ComboBox comboHospede)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(dal.StringConexao()))
                {
                    conn.Open();

                    sql.Clear();

                    sql.Append(" SELECT             ");
                    sql.Append("        ID_PESSOA,  ");
                    sql.Append("        NOME_PESSOA || ' ' || SOBRENOME_PESSOA AS NOME_COMPLETO ");
                    sql.Append(" FROM TBL_PESSOA    ");

                    using (SQLiteCommand cmd = new SQLiteCommand(sql.ToString(), conn))
                    {
                        DataTable dt = new DataTable();

                        SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                        da.Fill(dt);

                        comboHospede.DataSource = dt;
                        comboHospede.DisplayMember = "NOME_COMPLETO";
                        comboHospede.ValueMember = "ID_PESSOA";
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void CarregaSuites(ComboBox comboHospede)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(dal.StringConexao()))
                {
                    conn.Open();

                    sql.Clear();

                    sql.Append(" SELECT              ");
                    sql.Append("         ID_SUITE,   ");
                    sql.Append("         ID_SUITE || ' ' || TIPO_SUITE || ' ' || CAPACIDADE_SUITE AS SUITE ");
                    sql.Append(" FROM    TBL_SUITE   ");
                    sql.Append(" WHERE   STATUS_SUITE == 'DISPONIVEL' ");

                    using (SQLiteCommand cmd = new SQLiteCommand(sql.ToString(), conn))
                    {
                        DataTable dt = new DataTable();

                        SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                        da.Fill(dt);

                        comboHospede.DataSource = dt;
                        comboHospede.DisplayMember = "SUITE";
                        comboHospede.ValueMember = "ID_SUITE";
                    }

                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public string RetornaValorSuite(string id_suite)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(dal.StringConexao()))
                {
                    conn.Open();

                    sql.Clear();

                    sql.Append(" SELECT              ");
                    sql.Append("         VALOR_SUITE ");
                    sql.Append(" FROM    TBL_SUITE   ");
                    sql.Append(" WHERE   ID_SUITE == @ID_SUITE ");

                    using (SQLiteCommand cmd = new SQLiteCommand(sql.ToString(), conn))
                    {

                        cmd.Parameters.AddWithValue("@ID_SUITE", id_suite);

                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            return result.ToString();
                        }
                        else
                        {
                            throw new Exception("Suíte não encontrada para o ID informado.");
                        }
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
