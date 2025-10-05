using FinancialAccounting.Interfaces;

namespace FinancialAccounting
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            #region Create Servies
            IUserProvider userProvider = new DAL.UserStorage();
            #endregion

            Application.Run(new Form1());
        }
    }
}