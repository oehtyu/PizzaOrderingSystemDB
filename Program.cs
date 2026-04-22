using System;
using System.Windows.Forms;

namespace PizzaOrderingSystemDB
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Initialize database on startup
            DatabaseHelper.InitializeDatabase();
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
