using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHX
{
    public partial class Form1 : Form
    {
        cBarCode cBar = new cBarCode(false);
        private void ifChkBarCodeChecked(bool go)
        {
            if (go) cBar.timerBarWait = 30;
            //    txtMsg.Text += "Ready Barcode Reader\r\n";
            cBar.barcodeFlagReadFinish = false;                             // //  when barcode input , set cBar.barcodeFlag = true;
            txtBarcodeInput.ReadOnly = false;        //    barcount = 0;
            txtBarcodeInput.Focus();
            this.ActiveControl = txtBarcodeInput;
        }
    }

    class cBarCode
    {
        //       public uint leftTimer;
        //       public uint leftTimerold;
        public bool barcodeFlagReadFinish { get; set; } //속성
        public int timerBarWait;
        public string bartext;
        public cBarCode(bool value) //생성자
        {
            barcodeFlagReadFinish = false;
            if (value == true) barcodeFlagReadFinish = true;

            timerBarWait = 0;
        }

        public void SetbarcodeFlag(bool value)
        {
            barcodeFlagReadFinish = false;
            if (value == true) barcodeFlagReadFinish = true;
        }
    }
}
