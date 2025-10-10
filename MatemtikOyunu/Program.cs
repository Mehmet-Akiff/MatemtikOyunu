using System;
using System.Windows.Forms;
using MatematikOyunu;

namespace MatematikOyunuProjesi
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args) // args parametresini tekrar ekliyoruz
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Hile kodunu burada tekrar kontrol edemeyiz çünkü hangi oyuncu için 
            // seviye açılacağı belli değil. Bu mantık artık FormLogin'den sonra işlemeli.
            // Şimdilik basitleştirerek sadece FormLogin'i başlatıyoruz.
            Application.Run(new FormLogin());
        }
    }
}