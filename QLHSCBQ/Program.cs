using QLHSCBQ.Diem;
using QLHSCBQ.Giaovien;
using QLHSCBQ.monhoc;
using QLHSCBQ.TRANGCHU;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLHSCBQ
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmdangnhap());
        }
    }
}
