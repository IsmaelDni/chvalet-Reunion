using System.Text;
using System.Windows.Forms;

namespace Projet
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Permet à ExcelDataReader de résoudre les code pages (ex. 1252)
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            ApplicationConfiguration.Initialize();
            Application.Run(new Main.MenuForm());
        }
    }
}