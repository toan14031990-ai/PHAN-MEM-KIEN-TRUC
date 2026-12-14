using System;
using System.Windows.Forms;

namespace CapPhep.UngDung
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormChinh(args.Length > 0 ? args[0] : null));
        }
    }
}
