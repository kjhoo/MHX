using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHX
{
    public partial class Form1 : Form
    {
        private void txtUserMessage(string str)
        {
            if (txtMsg.InvokeRequired)
            {
                txtMsg.Invoke((Action)(() => txtUserMessage(str)));
                return;
            }

            txtMsg.AppendText(str);
            txtMsg.ScrollToCaret();

        }

        private void txtHexSendMessage(byte[] buffer, int Size)
        {
            string str;
            txtMsg.Invoke(new MethodInvoker(delegate ()
            {
//#if DEBUG1
                str = "";
                txtMsg.AppendText("\r\n");
                DateTime currentTime = DateTime.Now;
                txtMsg.AppendText("[" + currentTime.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]" + "(SEND)" + Size.ToString() + "Bytes");
                for (int i = 0; i < Size; i++)
                {
                    str += string.Format("{0:X2} ", buffer[i]);
                    if (((i + 1) % 16) == 0) str += "\r\n";
                }
                txtMsg.AppendText(str);
                txtMsg.Focus();
                txtMsg.Update();
//#endif
            }));
        }



        public static byte GetCRC(byte[] Array, int size)
        {
            byte CRC;
            if (size < 1)            // 에러
            {
                return 0;
            }
            else if (size == 1)      // 
            {
                CRC = (byte)(((Array[0] << 2 & 0xF0) | (Array[0] >> 4 & 0x0C) | (Array[0] & 0x03)) + (byte)0x07);
                return CRC;
            }
            else if (size == 2)
            {
                CRC = (byte)((byte)(Array[0] ^ 0x3A) + (byte)(Array[1] ^ 0xC8));
                return CRC;
            }
            else
            {
                CRC = 0;
                for (int i = 0; i < size; i++)
                {
                    CRC ^= Array[i];
                }
                switch (size % 4)
                {
                    case 1:
                        CRC = (byte)((byte)(CRC >> 1) + (byte)(CRC << 7));
                        break;
                    case 2:
                        CRC = (byte)((byte)(CRC >> 2) + (byte)(CRC << 6));
                        break;
                    case 3:
                        CRC = (byte)((byte)(CRC >> 3) + (byte)(CRC << 5));
                        break;
                    case 0:
                        CRC = (byte)((byte)(CRC >> 5) + (byte)(CRC << 3));
                        break;
                }
                return (byte)(CRC ^ 0x69);
            }

        }























    }
}
