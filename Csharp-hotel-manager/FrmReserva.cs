using Csharp_hotel_manager.code.bll;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Csharp_hotel_manager
{

    public partial class FrmReserva : Form
    {

        HospedeBll hospbll = new();

        public FrmReserva()
        {
            InitializeComponent();
            CarregaComboboxHospede();
            CarregaComboboxSuites();
        }

        private void btnCancela_Click(object sender, EventArgs e)
        {
            CancelaReserva();
        }

        private void CancelaReserva()
        {
            cmbCliente.Text = "";
            cmbSuite.Text = "";
            txtQuantidadeDias.Text = "";
        }

        private void CarregaComboboxHospede()
        {
            hospbll.CarregaComboHospedes(cmbCliente);
        }

        private void CarregaComboboxSuites()
        {
            hospbll.CarregaComboSuites(cmbSuite);
        }

        private void cmbSuite_SelectedIndexChanged(object sender, EventArgs e)
        {
            string id_suite = cmbSuite.Text.Substring(0, 1);
                        
            lblValorDiaria .Text = hospbll.RetornaValorSuite(id_suite);
        }
    }
}
