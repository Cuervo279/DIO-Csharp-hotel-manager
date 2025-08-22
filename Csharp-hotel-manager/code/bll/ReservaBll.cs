using Csharp_hotel_manager.code.dal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharp_hotel_manager.code.bll
{
    internal class ReservaBll
    {
        ReservaDal dal = new();

        public DataTable CarregaReservas()
        {
            return dal.CarregaReservas();
        }

    }
}
