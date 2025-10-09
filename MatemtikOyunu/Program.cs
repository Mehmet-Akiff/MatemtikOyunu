// Program.cs
using System;
using System.Windows.Forms;
using MatematikOyunu; // Form1'in bulunduğu namespace'i ekliyoruz.

namespace MatematikOyunuProjesi
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            int baslangicSeviyesi = 1;

            // Komut satırından argüman kontrolü yapılıyor.
            if (args.Length == 2 && args[0].ToLower() == "open")
            {
                string seviyeArg = args[1];
                if (seviyeArg.ToLower() == "all")
                {
                    baslangicSeviyesi = 5;
                }
                else
                {
                    int.TryParse(seviyeArg, out baslangicSeviyesi);
                    if (baslangicSeviyesi < 1 || baslangicSeviyesi > 5)
                    {
                        baslangicSeviyesi = 1;
                    }
                }
            }

            // Form1'i başlangıç seviyesi parametresiyle başlatıyoruz.
            Application.Run(new Form1(baslangicSeviyesi));
        }
    }
}