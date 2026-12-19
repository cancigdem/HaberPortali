using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Data.SqlClient;

namespace HaberPortali.Models
{
    public static class LocalDbConnection
    {
        private const string LocalDbPrefix = @"(localdb)\";

        public static string Resolve(string connectionString)
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            var isLocalDb = builder.DataSource.StartsWith(LocalDbPrefix, StringComparison.OrdinalIgnoreCase);
            var isWindowsArm = OperatingSystem.IsWindows() && RuntimeInformation.OSArchitecture == Architecture.Arm64;
            if (!isLocalDb || !isWindowsArm)
            {
                return connectionString;
            }

            var instance = builder.DataSource.Substring(LocalDbPrefix.Length);
            RunSqlLocalDb($"start \"{instance}\"");
            var pipe = FindPipeName(RunSqlLocalDb($"info \"{instance}\""));
            if (pipe == null)
            {
                throw new InvalidOperationException(
                    $"LocalDB örneği ({instance}) başlatılamadı. SQL Server Express LocalDB kurulumunu kontrol ediniz.");
            }

            builder.DataSource = pipe;
            builder.Encrypt = SqlConnectionEncryptOption.Optional;
            return builder.ConnectionString;
        }

        public static string? FindPipeName(string infoOutput)
        {
            foreach (var line in infoOutput.Split('\n'))
            {
                var index = line.IndexOf(@"np:\\", StringComparison.OrdinalIgnoreCase);
                if (index >= 0)
                {
                    return line.Substring(index).Trim();
                }
            }
            return null;
        }

        private static string RunSqlLocalDb(string arguments)
        {
            var startInfo = new ProcessStartInfo(FindSqlLocalDbExe(), arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            try
            {
                using var process = Process.Start(startInfo)!;
                var output = process.StandardOutput.ReadToEnd();
                process.WaitForExit(30000);
                return output;
            }
            catch (System.ComponentModel.Win32Exception)
            {
                throw new InvalidOperationException(
                    "SqlLocalDB.exe bulunamadı. SQL Server Express kurulumunda LocalDB seçeneğini kurunuz.");
            }
        }

        private static string FindSqlLocalDbExe()
        {
            var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Microsoft SQL Server");
            if (Directory.Exists(root))
            {
                var found = Directory.GetDirectories(root)
                    .OrderByDescending(d => d)
                    .Select(d => Path.Combine(d, "Tools", "Binn", "SqlLocalDB.exe"))
                    .FirstOrDefault(File.Exists);
                if (found != null)
                {
                    return found;
                }
            }
            return "SqlLocalDB.exe";
        }
    }
}
