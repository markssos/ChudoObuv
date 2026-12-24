using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using System.Text;

namespace ChudoObuv
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DispatcherUnhandledException += OnDispatcherUnhandledException;
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            var sb = new StringBuilder();
            for (Exception ex = e.Exception; ex != null; ex = ex.InnerException)
            {
                if (sb.Length > 0) sb.AppendLine().AppendLine();
                sb.Append(ex.Message);
            }
            MessageBox.Show(
                "Приложение не смогло выполнить операцию.\n\n" + sb +
                "\n\nЕсли ошибка связана с базой данных, проверьте строку подключения " +
                "ChudoObuvEntities1 в файле ChudoObuv.exe.config: имя сервера, имя базы данных и способ входа.",
                "Чудо Обувь — Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }
    }
}
