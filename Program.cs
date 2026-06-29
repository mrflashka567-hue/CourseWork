using System;
using System.Collections.Generic;
using System.Windows.Forms;
using StoreSmartphone.Model;
using StoreSmartphone.View;
namespace StoreSmartphone
{
    internal static class Program
    {
        public static bool IsAppClosing = false;
        public static TCatalog Catalog;
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Catalog = new TCatalog("Новый каталог", DateTime.Now, new List<TSmartphone>());
            Application.Run(new FormMain());


        }    
    }
}
