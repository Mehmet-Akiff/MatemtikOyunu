// OLMASI GEREKEN DOĞRU KOD
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MatematikOyunu; // EKLENEN EN ÖNEMLİ SATIR BU!

namespace MatematikOyunuProjesi // Buradaki namespace adı projenizin ana ad alanı olarak kalabilir, önemli değil.
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1()); // ARTIK HATA VERMEYECEK
        }
    }
}