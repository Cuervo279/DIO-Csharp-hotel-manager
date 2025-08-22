using Csharp_hotel_manager.code.dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharp_hotel_manager.code.bll
{
    internal class HospedeBll
    {
        HospedeDAL dal = new();

        public void CarregaComboHospedes(ComboBox comboHospede)
        {
            dal.CarregaHospedes(comboHospede);
        }

        public void CarregaComboSuites(ComboBox comboSuite)
        {
            dal.CarregaSuites(comboSuite);
        }

        public string RetornaValorSuite(string id_suite)
        {
            return dal.RetornaValorSuite(id_suite);
        }

    }
}
