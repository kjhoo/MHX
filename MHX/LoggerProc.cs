using BrightIdeasSoftware;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHX
{
    public partial class Form1 : Form
    {
        Logger logger;

        public void LoggerPassFail()
        {
            if (chkModeBarCode.Checked)
            {
                logger.LogEvent();
            }

            //   sFlag.BarRecFlag = false;
        }
        public void LoggerPassFail(string passfail)
        {
            if (logger == null) return;

            if (chkModeBarCode.Checked)
            {
                logger.passfail = passfail;
            }
            else
            {
                logger.LogEvent(passfail);
            }

        }

        public void LoggerPassFail(string passfail, bool save)
        {
            if (logger == null) return;
            logger.name = " ";
            logger.pnum = " ";

            if (!string.IsNullOrEmpty(txtPartName.Text))
                logger.name = txtPartName.Text;
            if (!string.IsNullOrEmpty(txtPartNumber.Text))
                logger.pnum = txtPartNumber.Text;

            if (save) logger.LogEvent(passfail);
            else logger.passfail = passfail;
        }


        public void loggerContents()
        {
            logger.contents = null;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // 빈 행 제외 (예: 새 행)
                if (!row.IsNewRow)
                {
                    object value = row.Cells[0].Value;
                    logger.contents += value != null ? value.ToString() : "";
                    logger.contents += " "; // 각 값 사이에 쉼표 

                    value = row.Cells[4].Value;
                    logger.contents += value != null ? value.ToString() : "";
                    logger.contents += " "; // 각 값 사이에 쉼표 

                    value = row.Cells[15].Value;
                    logger.contents += value != null ? value.ToString() : "";
                    logger.contents += " "; // 각 값 사이에 쉼표 

                    value = row.Cells[16].Value;
                    logger.contents += value != null ? value.ToString() : "";
                    logger.contents += " "; // 각 값 사이에 쉼표 
                }
            }
        }


        public void LoggerContents(ObjectListView olv)
        {
            if (olv == null || olv.Items.Count == 0)
            {
                logger.contents = string.Empty;
                return;
            }

            var targetColumns = new[] { 0, 4, 15, 16 };

            StringBuilder sb = new StringBuilder();

            int rowCount = olv.GetItemCount();
            for (int i = 0; i < rowCount; i++)
            {
                var item = olv.GetItem(i);
                if (item == null) continue;

                foreach (int c in targetColumns)
                {
                    if (c < 0 || c >= item.SubItems.Count) continue;

                    string text = item.SubItems[c].Text?.Trim();
                    if (!string.IsNullOrEmpty(text))
                    {
                        sb.Append(text);
                        sb.Append(' ');   // 구분자
                    }
                }
            }

          //  logger.contents = sb.ToString().Trim();
        }




        /// <summary>
        /// ms까지 시간을 구하는 함수
        /// </summary>
        /// <returns></returns>
        public string GetDateTime()
        {
            DateTime NowDate = DateTime.Now;
            return NowDate.ToString("yyyy-MM-dd HH:mm:ss") + ":" + NowDate.Millisecond.ToString("000");
        }

        /*
        /// <summary>
        /// 로그 기록
        /// </summary>
        /// <param name="str">로그내용
        public void Log(string str)
        {

            //  sDirPath = @"C:\PinToPIn\HT300WM\Rpt\";


            //  string FilePath = Application.StartupPath + @"\Logs\Log" + DateTime.Today.ToString("yyyyMMdd") + ".log";
            //  string DirPath = Application.StartupPath + @"\Logs";

            string systemDrive = Path.GetPathRoot(Environment.SystemDirectory);
            string FilePath = Path.Combine(systemDrive, "PinToPin\\HT300NX\\Logs", "Log" + DateTime.Today.ToString("yyyyMMdd") + ".log");
            //   string FilePath = @"C:\PinToPIn\HT300NX\Logs\Log" + DateTime.Today.ToString("yyyyMMdd") + ".log";
            //   string DirPath = @"C:\PinToPIn\HT300NX\Logs";


            string DirPath = Path.Combine(systemDrive, "PinToPin\\HT300NX\\Logs");

            string temp;

            DirectoryInfo di = new DirectoryInfo(DirPath);
            FileInfo fi = new FileInfo(FilePath);

            try
            {
                if (di.Exists != true) Directory.CreateDirectory(DirPath);

                if (fi.Exists != true)
                {
                    using (StreamWriter sw = new StreamWriter(FilePath))
                    {
                        temp = string.Format("[{0}] : {1}", GetDateTime(), str);
                        //   MessageBox.Show(temp);
                        sw.WriteLine(temp);
                        sw.Close();
                    }
                }
                else
                {
                    using (StreamWriter sw = File.AppendText(FilePath))
                    {
                        temp = string.Format("[{0}] : {1}", GetDateTime(), str);
                        sw.WriteLine(temp);
                        // MessageBox.Show(temp);
                        sw.Close();
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }
        }


        */


    }




    public class Logger
    {
        public string logFilePath;
        public string HVlog;
        public string Barcode;

        public string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss");
        public string result;
        public string sLog;
        public string name;
        public string contents;
        public string passfail;
        public string pnum;

        public Logger(string productName)
        {
            // 시스템 디렉토리 경로 가져오기 (예: MyDocuments)
            //      string systemDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            //    string systemDirectory = Environment.GetEnvironmentVariable("SystemDrive");
            string systemDrive = Path.GetPathRoot(Environment.SystemDirectory);
            string directoryPath = @systemDrive + "PinToPin\\HT300NX\\Rpt\\";

            // 지정된 폴더 경로 설정
            //      string directoryPath = Path.Combine(systemDrive, "PinToPin/HT300NX/Rpt");

            // 디렉토리가 없으면 생성
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            // 현재 시간을 파일명으로 사용
            string currentTime = DateTime.Now.ToString("yyyyMMdd");// ("yyyyMMdd_HHmmss");
            logFilePath = Path.Combine(directoryPath, $"{productName}_{currentTime}.csv");

            // CSV 헤더가 필요하다면 파일에 헤더를 추가
            if (!File.Exists(logFilePath))
            {
                using (var writer = new StreamWriter(logFilePath, append: false))
                {
                    writer.WriteLine("DateTime,PassFail,Barcode,HVlog,Contents");
                }
            }
        }

        public void LogEvent(string passFail)
        {
            // CSV 형식으로 로그 파일에 기록
            using (var writer = new StreamWriter(logFilePath, append: true))
            {
                dateTime = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string logLine =
                    $"{dateTime}," +  //ToString("yyyy-MM-dd HH:mm:ss")}," +
                    $"{name}," +  //ToString("yyyy-MM-dd HH:mm:ss")}," +
                    $"{pnum}," +  //ToString("yyyy-MM-dd HH:mm:ss")}," +
                    $"{passFail}," +
                    $"{Barcode}," +
                    $"{HVlog}," +
                    $"{contents}";
                writer.WriteLine(logLine);
                HVlog = "";
                Barcode = "";
                contents = "";
            }
        }

        public void LogEvent()
        {
            // CSV 형식으로 로그 파일에 기록
            using (var writer = new StreamWriter(logFilePath, append: true))
            {
                dateTime = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string logLine =
                    $"{dateTime}," +  //ToString("yyyy-MM-dd HH:mm:ss")}," +
                    $"{name}," +
                    $"{pnum}," +
                    $"{passfail}," +
                    $"{Barcode}," +
                    $"{HVlog}," +
                    $"{contents}";
                writer.WriteLine(logLine);
                HVlog = "";
                Barcode = "";
                contents = "";
            }
        }

    }











}
