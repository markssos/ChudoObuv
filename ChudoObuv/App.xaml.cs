using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.IO;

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
                "\n\nФайл настроек, из которого прочитана строка подключения:\n" +
                AppDomain.CurrentDomain.SetupInformation.ConfigurationFile +
                "\n\nСтрока подключения ChudoObuvEntities1:\n" + DescribeConnection() +
                "\n\nПодробности записаны в файл:\n" + WriteErrorLog(e.Exception) +
                "\n\nИсправьте имя сервера (data source), имя базы (initial catalog) и способ входа " +
                "в файле ChudoObuv.exe.config рядом с запускаемым exe.",
                "Чудо Обувь — Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }

        private static string WriteErrorLog(Exception error)
        {
            try
            {
                var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ChudoObuv");
                Directory.CreateDirectory(dir);
                var path = Path.Combine(dir, "error.log");
                var log = new StringBuilder();
                log.AppendLine("=== " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ===");
                log.AppendLine("Config: " + AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
                log.AppendLine("Connection: " + DescribeConnection());
                for (Exception ex = error; ex != null; ex = ex.InnerException)
                {
                    log.AppendLine(ex.GetType().FullName + ": " + ex.Message);
                    if (ex.InnerException == null) log.AppendLine(ex.StackTrace);
                }
                File.AppendAllText(path, log.ToString() + Environment.NewLine, Encoding.UTF8);
                return path;
            }
            catch
            {
                return "(не удалось сохранить журнал)";
            }
        }

        private static string DescribeConnection()
        {
            var path = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
            try
            {
                var doc = XDocument.Load(path);
                var add = doc.Root.Element("connectionStrings") == null
                    ? null
                    : doc.Root.Element("connectionStrings").Elements("add")
                        .FirstOrDefault(a => (string)a.Attribute("name") == "ChudoObuvEntities1");
                if (add == null)
                    return "строка подключения ChudoObuvEntities1 не найдена в файле настроек.";
                var cs = (string)add.Attribute("connectionString") ?? "";
                var m = Regex.Match(cs,
                    @"data source=([^;""]+);initial catalog=([^;""]+)", RegexOptions.IgnoreCase);
                if (!m.Success)
                    return "не удалось разобрать data source и initial catalog.";
                var auth = Regex.IsMatch(cs,
                    @"integrated security\s*=\s*true", RegexOptions.IgnoreCase)
                    ? "вход по учётной записи Windows"
                    : "вход по логину и паролю SQL Server";
                return "сервер " + m.Groups[1].Value.Trim() +
                       ", база " + m.Groups[2].Value.Trim() + ", " + auth + ".";
            }
            catch (Exception ex)
            {
                return "не удалось прочитать файл настроек: " + ex.Message;
            }
        }
    }
}
