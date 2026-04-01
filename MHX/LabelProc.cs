using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHX
{
    public partial class Form1 : Form
    {
        public void CreateLabelDD(bool passfail)
        {
            //   systemDrive = @systemDrive + "ION Science\\ARAX4Dock\\";
            string sDirPath;
            //  sDirPath = @"C:\PinToPIn\HT300NX\Command";
            sDirPath = @systemDrive + "PinToPIn\\HT300NX\\Command\\";
            DirectoryInfo di = new DirectoryInfo(sDirPath);
            if (di.Exists == false)
            {
                di.Create();
            }
            if (passfail == true)
            {                                      //          //  sDirPath = @"C:\PinToPIn\HT300NX\Rpt\";
                saveFileDialog1.InitialDirectory = @systemDrive + "PinToPIn\\HT300NX\\Command\\pass.dd";
                //     saveFileDialog1.InitialDirectory = @"C:\PinToPIn\HT300NX\Command\pass.dd";

                saveFileDialog1.InitialDirectory = Path.Combine(sDirPath, "pass.dd");
                //  Log("pass.dd");
            }
            else
            {
                saveFileDialog1.InitialDirectory = @systemDrive + "PinToPIn\\HT300NX\\Command\\fail.dd";
                //  saveFileDialog1.InitialDirectory = @"C:\PinToPIn\HT300NX\Command\fail.dd";
                saveFileDialog1.InitialDirectory = Path.Combine(sDirPath, "fail.dd");
                //     Log("fail.dd");
            }
            saveFileDialog1.FileName = saveFileDialog1.InitialDirectory;
            Stream stm = File.Open(saveFileDialog1.FileName, FileMode.Create, FileAccess.ReadWrite);
            stm.Close();
            stm = null;
        }
    }
}
