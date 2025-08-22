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
    public partial class FrmMain : Form
    {
        ReservaBll bll = new();

        public FrmMain()
        {
            InitializeComponent();
            PreencheDgvReservas();
        }

        private void PreencheDgvReservas()
        {
            dgvReservas.DataSource = bll.CarregaReservas();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReserva_Click(object sender, EventArgs e)
        {
            FrmReserva reservafrm = new();

            reservafrm.ShowDialog();
        }
    }
}
