using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ОбразПлюс
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (Login login = new Login())
                {

                    if (login.ShowDialog() != DialogResult.OK)
                        break;
                    using (Form1 main = new Form1(login.role, login.clientId))
                    {
                        Application.Run(main);
                    }


                    if (!Form1.ReLoginRequested)
                        break;
                }
            }
        }
    }
}
