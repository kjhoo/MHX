using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace HT300Cortex
{
    public partial class Form1 : Form
    {
        public static class LoggerSelf
        {
            private static readonly object _sync = new object();
            private static string _logDir;
            private static DateTime _currentDate = DateTime.MinValue;
            private static StreamWriter _writer;

            public static string LogDirectory => _logDir;

            static LoggerSelf()
            {
                _logDir = ResolveWritableLogDir();
            }

            // 실행 폴더 제외: ProgramData -> LocalAppData -> Temp
            private static string ResolveWritableLogDir()
            {
                string appName = Assembly.GetEntryAssembly()?.GetName().Name ?? "MyApp";

                string programDataLog = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    appName, "Log");

                string localAppDataLog = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    appName, "Log");

                string tempLog = Path.Combine(Path.GetTempPath(), appName, "Log");

                string[] candidates = { programDataLog, localAppDataLog, tempLog };

                foreach (var dir in candidates)
                {
                    if (TryEnsureWritable(dir))
                        return dir;
                }

                // 이론상 여기 오지 않지만, 마지막 안전장치
                Directory.CreateDirectory(tempLog);
                return tempLog;
            }

            private static bool TryEnsureWritable(string dir)
            {
                try
                {
                    Directory.CreateDirectory(dir);

                    // 실제 쓰기 테스트
                    string probe = Path.Combine(dir, ".write_test.tmp");
                    using (var fs = new FileStream(probe, FileMode.Create, FileAccess.Write, FileShare.Read))
                    {
                        fs.WriteByte(0x41);
                    }
                    File.Delete(probe);
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            private static void EnsureWriter()
            {
                var today = DateTime.Now.Date;
                if (_writer != null && today == _currentDate) return;

                _writer?.Dispose();
                _writer = null;
                _currentDate = today;

                string filePath = Path.Combine(_logDir, $"Log{today:yyyy-MM-dd}.txt");

                try
                {
                    _writer = new StreamWriter(
                        new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.Read),
                        new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
                    { AutoFlush = true };
                }
                catch (UnauthorizedAccessException)
                {
                    // 경로는 있으나 권한 없을 때 → 다른 후보로 재탐색 후 재시도
                    _logDir = ResolveWritableLogDir();
                    filePath = Path.Combine(_logDir, $"Log{today:yyyy-MM-dd}.txt");
                    _writer = new StreamWriter(
                        new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.Read),
                        new UTF8Encoding(false))
                    { AutoFlush = true };
                }
                catch (IOException)
                {
                    // 파일 잠김 등 → PID를 붙여 우회
                    filePath = Path.Combine(_logDir, $"Log{today:yyyy-MM-dd}_{Process.GetCurrentProcess().Id}.txt");
                    _writer = new StreamWriter(
                        new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.Read),
                        new UTF8Encoding(false))
                    { AutoFlush = true };
                }
            }

            private static void Write(string level, string message, Exception ex = null)
            {
                lock (_sync)
                {
                    EnsureWriter();
                    string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}";
                    _writer.WriteLine(line);
                    if (ex != null) _writer.WriteLine(ex.ToString());
                }
            }

            public static void Info(string message) => Write("INFO", message);
            public static void Warn(string message) => Write("WARN", message);
            public static void Error(string message, Exception ex = null) => Write("ERROR", message, ex);

            public static void Shutdown()
            {
                lock (_sync)
                {
                    _writer?.Dispose();
                    _writer = null;
                }
            }
        }
        public static class Logger1
        {
            private static readonly object _sync = new object();
            private static string _logDir;
            private static DateTime _currentDate = DateTime.MinValue;
            private static StreamWriter _writer;

            public static string LogDirectory => _logDir;

            static Logger1()
            {
                _logDir = ResolveWritableLogDir();
            }

            private static string ResolveWritableLogDir()
            {
                string appName = Assembly.GetEntryAssembly()?.GetName().Name ?? "MyApp";

                string exeLog = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Log");
                string programDataLog = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    appName, "Log");
                string localAppDataLog = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    appName, "Log");
                string tempLog = Path.Combine(Path.GetTempPath(), appName, "Log");

                string[] candidates = { exeLog, programDataLog, localAppDataLog, tempLog };

                foreach (var dir in candidates)
                {
                    if (TryEnsureWritable(dir))
                        return dir;
                }

                // 이론상 여기 오지 않지만, 마지막 안전장치
                Directory.CreateDirectory(tempLog);
                return tempLog;
            }

            private static bool TryEnsureWritable(string dir)
            {
                try
                {
                    Directory.CreateDirectory(dir);

                    // 실제 쓰기 테스트
                    string probe = Path.Combine(dir, ".write_test.tmp");
                    using (var fs = new FileStream(probe, FileMode.Create, FileAccess.Write, FileShare.Read))
                    {
                        byte[] b = new byte[] { 0x41 };
                        fs.Write(b, 0, 1);
                    }
                    File.Delete(probe);
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            private static void EnsureWriter()
            {
                var today = DateTime.Now.Date;
                if (_writer != null && today == _currentDate) return;

                _writer?.Dispose();
                _writer = null;
                _currentDate = today;

                string filePath = Path.Combine(_logDir, $"Log{today:yyyy-MM-dd}.txt");

                try
                {
                    _writer = new StreamWriter(
                        new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.Read),
                        new UTF8Encoding(false))
                    { AutoFlush = true };
                }
                catch (UnauthorizedAccessException)
                {
                    // 현재 경로가 존재하지만 권한이 없는 경우 → 재탐색 후 재시도
                    _logDir = ResolveWritableLogDir();
                    filePath = Path.Combine(_logDir, $"Log{today:yyyy-MM-dd}.txt");
                    _writer = new StreamWriter(
                        new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.Read),
                        new UTF8Encoding(false))
                    { AutoFlush = true };
                }
                catch (IOException)
                {
                    // 파일 잠김 등 → PID를 붙여 우회
                    filePath = Path.Combine(_logDir, $"Log{today:yyyy-MM-dd}_{Process.GetCurrentProcess().Id}.txt");
                    _writer = new StreamWriter(
                        new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.Read),
                        new UTF8Encoding(false))
                    { AutoFlush = true };
                }
            }

            private static void Write(string level, string message, Exception ex = null)
            {
                lock (_sync)
                {
                    EnsureWriter();
                    string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}";
                    _writer.WriteLine(line);
                    if (ex != null) _writer.WriteLine(ex.ToString());
                }
            }

            public static void Info(string message) => Write("INFO", message);
            public static void Warn(string message) => Write("WARN", message);
            public static void Error(string message, Exception ex = null) => Write("ERROR", message, ex);

            public static void Shutdown()
            {
                lock (_sync)
                {
                    _writer?.Dispose();
                    _writer = null;
                }
            }
        }
        public static class Logger__
        {
            private static readonly object _sync = new object();
            private static string _logDir;
            private static DateTime _currentDate = DateTime.MinValue;
            private static StreamWriter _writer;

            static Logger__()
            {
                _logDir = GetWritableLogDir();
                Directory.CreateDirectory(_logDir);
            }

            private static string GetWritableLogDir()
            {
                // 1) 기본: 실행 폴더\Log
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string dir = Path.Combine(baseDir, "Log");
                try
                {
                    Directory.CreateDirectory(dir);
                    return dir;
                }
                catch (UnauthorizedAccessException)
                {
                    // 2) 권한 없으면: %ProgramData%\{AppName}\Log 로 폴백
                    string appName = Assembly.GetEntryAssembly()?.GetName().Name ?? "MyApp";
                    string fallback = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                        appName, "Log");
                    Directory.CreateDirectory(fallback);
                    return fallback;
                }
            }

            private static void EnsureWriter()
            {
                var today = DateTime.Now.Date;
                if (_writer == null || today != _currentDate)
                {
                    _writer?.Dispose();
                    _currentDate = today;

                    // 파일 이름: Log+오늘 Date
                    string filePath = Path.Combine(_logDir, $"Log{_currentDate:yyyy-MM-dd}.txt");

                    _writer = new StreamWriter(
                        new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.Read),
                        new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
                    {
                        AutoFlush = true
                    };
                }
            }

            private static void Write(string level, string message, Exception ex = null)
            {
                lock (_sync)
                {
                    EnsureWriter();
                    string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}";
                    _writer.WriteLine(line);
                    if (ex != null) _writer.WriteLine(ex.ToString());
                }
            }

            public static void Info(string message) => Write("INFO", message);
            public static void Warn(string message) => Write("WARN", message);
            public static void Error(string message, Exception ex = null) => Write("ERROR", message, ex);

            // 앱 종료 시 호출(선택)
            public static void Shutdown()
            {
                lock (_sync)
                {
                    _writer?.Dispose();
                    _writer = null;
                }
            }
        }



    }
}
