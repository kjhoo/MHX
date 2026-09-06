using BrightIdeasSoftware;

using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2016.Excel;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MHX
{
    public partial class Form1 : Form
    {
        //   public event TxRxEvent hexViewSendEventDevRec;
        private void StartSend()
        {
            byte[] wdata = new byte[300];
            byte chksum = 0;
            int length = 0, k;

            //     for (int i = 0; i < 2048; i++) fTest[1] = false;

            ClearScreenIni();

            if ((sf.Lines > 0) || (sFlag.pointflag) || sFlag.learnflag)
            {
                wdata[length++] = 0xAA;
                wdata[length++] = 0x53;
                wdata[length++] = htype.START;
                wdata[length++] = 0;
                wdata[length++] = 0;
                wdata[length++] = 0;
                wdata[length++] = 0;
                wdata[length++] = sf.modeTest1;
                wdata[length++] = chksum;
                wdata[3] = (byte)(length >> 0);
                wdata[4] = (byte)(length >> 8);
                wdata[5] = (byte)(length >> 16);
                wdata[6] = (byte)(length >> 24);

                for (k = 0; k < length - 1; k++) { chksum ^= wdata[k]; }
                wdata[length - 1] = chksum;
                Comsend(wdata, length);
                //   SetLastCommand(htype.START);
                //     makeCordinate();



                //    sFlag.msgrflag = false;
                setTimer_Response();
                //   txtMsg.Text = "START"; txtMsg.Text += "\r\n";
                //  sFlag.DoubleModeCount = 0;

                sFlag.Clear();
                txtMsg.Clear();

                AppendTextSafetxtMsgErr("Testing...");
            }
            else txtMsg.Text += "\r\nOpen a file"; //txtMsg.Text += "\r\n";
        }
        private void txtHexReadMessage(byte[] buffer, int Size)
        {
            string str;
            txtMsg.Invoke(new MethodInvoker(delegate ()
            {
#if DEBUG1
                str = "";
                txtMsg.AppendText("\r\n");
                DateTime currentTime = DateTime.Now;
                if (Size > 1) { txtMsg.AppendText("[" + currentTime.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]" + Size.ToString() + "Bytes " + "(READ)\r\n"); }
                else txtMsg.AppendText("[" + currentTime.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]" + "(READ)");
                for (int i = 0; i < Size; i++)
                {
                    str += string.Format("{0:X2} ", buffer[i]);

                    if (((i + 1) % 16) == 0) str += "\r\n";
                }
                txtMsg.AppendText(str);
                txtMsg.Focus();
                txtMsg.Update();
#endif  
            }));
        }
        public void ClearResponse()
        {

#if DEBUG1
#endif

            sFlag.Timer_Response = 0;
        }

        private void setTimer_Response()
        {
            sFlag.Timer_Response = 30;
        }
        void ProcessPackets(Packet pack)
        {
            byte b;
            Packet p;
            do
            {
                if (pack != null) p = pack;
                else p = comm.GetPacket();

                if (p != null)
                {
                    sFlag.BeatBrdOkMrx = true;
                    txtHexReadMessage(p.data, p.len);
                    SetLedStatusMrx(true);
                    //  setTimerBeat();
                    switch (p.mode)
                    {

                        case 0x04:    //Boot
                            this.BeginInvoke((MethodInvoker)delegate
                            {
                                ClearResponse();
                                //    changeScreen(sFlag.comportOpenFalg);
                                //    sFlag.StartFlag = false;
                                //     sFlag.Testing = false;
                                //    ProcStop();
                                AppendTextSafe("\r\nBoot");
                                BtnTransfer_Click(null, null);
                            });
                            txtMsg.AppendText("\r\nnBoot");
                            break;


                        case 0x06:    //sdata
                            if (p.data[5] == sFlag.byLastCmd)
                            {
                                ClearResponse();                             //   txtMsg.AppendText("\r\nOK Resp");
                                AppendTextSafetxtMsgErr("Data transmitted");
                                spacerLabel2.Text = "Data transmitted";
                                if (p.data[5] == htype.SDATA)
                                {

                                }
                            }
                            break;

                        case 0x10:    //Pass
                            PassProc(0x10);
                            break;

                        case 0x11:    //sdata
                            recFail();// txtMsg.AppendText("\r\n");
                            //      sFlag.fFinishNXTesterFinish = true;
                            //         sFlag.flagStepStartReady = false;
                            break;

                        case 0x1E:   //text로 신호
                            byte[] s1 = new Byte[p.len - 6];
                            for (byte t = 0; t < p.len - 6; t++) s1[t] = p.data[t + 5];
                            string s2 = Encoding.UTF8.GetString(s1);
                            txtMsg.AppendText("\r\n" + s2);
                            txtMsg.ScrollToCaret();
                            AppendTextSafetxtMsgErr(s2);
                            //Log(s2);
                            break;

                        case 0x37:                                //#define TRESULT             0x37       // txtRead.AppendText("\r\n");
                            if (sf.Lines > 0)
                            {
                                ResltDisplay(p);
                            }
                            break;

                        case 0x39:                                //#define TRESULT             0x37       // txtRead.AppendText("\r\n");
                            BtnStart_Click(null, null);
                            break;


                        case 0x4F:
                            QuerySound();
                            // sFlag.msgrflag = true;
                            //      Log("Query");
                            break;

                        case 0x50:       // START = 0x50;
                            makeCordinate();
                            ClearScreenIni();
                            sFlag.Clear();
                            sFlag.seq = 0;
                            AppendTextSafeDev("\r\nStart msg from brd");
                            break;
                        case 0x59:       // ver = 0x59;
                                         //  txtMsg.Text = "\r\nFinish";
                            AppendTextSafeDev("\r\nFinish");
                            break;

                        case 0x5A:
                            //   txtMsg.Text = "\r\n";
                            //    txtMsg.Text += "step echo";      //   b = BitConverter.ToUInt16(p.data, 5); b = b & 0x0ff;
                            b = p.data[5];
                            txtMsg.Text += b.ToString();
                            sFlag.flagStepResponseR = true;

                            string path = System.Windows.Forms.Application.StartupPath + @"\stepnumber2.jpg";
                            picProduct.Load(path);
                            if (b == 1) picProduct.Load(path);
                            break;

                        case 0x7B:
                            if (p.mode == sFlag.byLastCmd)
                            {
                                ClearResponse();
                                SetLedStatusMrx(false);
                                //   SetLedStatusHV32(false);
                                sFlag.BeatBrdOkMrx = false;
                                sFlag.BeatBrdOkHV32 = false;

                                if (p.data[5] == 0x03)
                                {
                                    SetLedStatusMrx(true);
                                    //     SetLedStatusHV32(true);
                                    sFlag.BeatBrdOkMrx = true;
                                    sFlag.BeatBrdOkHV32 = true;
                                }
                                else if (p.data[5] == 0x01)
                                {
                                    SetLedStatusMrx(true);
                                    sFlag.BeatBrdOkMrx = true;
                                }
                            }
                            break;
                        case 0x84:               //   BARCODEINPUTREADY  = 0x84;
                            txtUserMessage("\r\nReady Barcode Input");
                            //       sFlag.fFinishNXTesterFinish = true;
                            //      sFlag.flagStepStartReady = false;
                            break;

                        case 0x88:               //   FW
                            sFlag.VerFw = int.Parse(Encoding.ASCII.GetString(p.data, 5, 6).Trim());
                            AppendTextSafe("\r\nFW Ver : " + sFlag.VerFw.ToString());
                            SetLedStatusMrx(true);
                            sFlag.VersionRflag = true;
                            sFlag.VersionRflagStr += " / FW : " + sFlag.VerFw.ToString();
                            break;

                        case 0x89:               //   HW
                            sFlag.VerHw = int.Parse(Encoding.ASCII.GetString(p.data, 5, 6).Trim());
                            AppendTextSafe("\r\nHW Ver : " + sFlag.VerHw.ToString());
                            sFlag.VersionRflagStr = "HW : " + sFlag.VerHw.ToString();
                            SetLedStatusMrx(true);
                            break;

                        case 0xAB:
                            rSdata(p);
                            QuerySound();
                            isLearn = true;
                            break;

                        case 0xAD:
                            rHeaderProc(p);
                            QuerySound();
                            isLearn = true;
                            break;
                        case 0x61:                  //REQDATA
                            dataSendToUsbVer20(p.data, p.len);
                            QuerySound();
                            isLearn = true;
                            break;
                    }
                }
            } while (p != null);
        }





        public void rHeaderProc(Packet p)//byte[] rdata, int rxsize)
        {
            int i, j;
            sNETDATA.Order = p.data[5];
            if (sNETDATA.Order == 0)
            {
                sNETDATA.init();
                sNETDATA.Length = p.data[6];
                sNETDATA.Length += p.data[7] << 8;
            }
            sNETDATA.LengthPacket = p.data[3] - 10;// 8;
            sNETDATA.LengthPacket += p.data[4] << 8;
            sNETDATA.End = p.data[p.len - 2];

            Array.Copy(p.data, 8, sNETDATA.Data, sNETDATA.CurrentIndex, sNETDATA.LengthPacket);// - 2);
            sNETDATA.CurrentIndex += sNETDATA.LengthPacket;

            if (sNETDATA.End == 0)
            {
                AppendTextSafe("\r\n Finish Receiving Data... ");//("\r\n Receiving Data... ");
            }
            else
            {
                DataRequest(sNETDATA.Order + 1);
                return;
            }


            int k, m;   //string st;
            hData.DataSize = BitConverter.ToUInt32(sNETDATA.Data, 0);
            hData.Lines = BitConverter.ToUInt16(sNETDATA.Data, 4);
            //   hData.Point = (ushort)(hData.Lines * 2);
            txtLines.Invoke(new MethodInvoker(delegate ()
            {
                txtLines.Text = Convert.ToString(hData.Lines);
                txtPoints.Text = Convert.ToString(hData.Point);
            }));

            try
            {
                hData.PointA.Clear();
                hData.PointB.Clear();
                hData.rValue.Clear();
                int index = 6;   //index =2
                                 //  short count = (short)(hData.Lines * 2);
                for (m = 0; m < hData.Lines; m++)
                {
                    hData.rValue.Add(BitConverter.ToSingle(sNETDATA.Data, index));
                    index += sizeof(float);

                    AppendTextSafe("\r\nhData.rValue" + m.ToString() + " : " + hData.rValue[m].ToString("F2"));

                }

                for (m = 0; m < hData.Lines; index++, index++, m++)
                {
                    hData.PointA.Add(BitConverter.ToUInt16(sNETDATA.Data, index));
                }

                for (m = 0; m < hData.Lines; index++, index++, m++)
                {
                    hData.PointB.Add(BitConverter.ToUInt16(sNETDATA.Data, index));
                }

                for (m = 0; m < hData.Lines; index++, index++, m++)
                {
                    hData.PointB.Add(BitConverter.ToUInt16(sNETDATA.Data, index));
                }

                if (hData == null) return;
                if (sf?.wlist == null) return;
                if (hData.Lines == 0) return;

                sf.components.Clear();
                sf.RebuildTypedListsFromComponents();
                RefreshList();



                for (m = 0; m < hData.Lines; m++)
                {
                    ushort a = hData.PointA[m];
                    ushort b = hData.PointB[m];

                    byte fcard = (byte)(((a - 1) / 64) + 1);
                    byte fpin = (byte)(((a - 1) % 64) + 1);

                    byte scard = (byte)(((b - 1) / 64) + 1);
                    byte spin = (byte)(((b - 1) % 64) + 1);

                    string name = $"WIRE_{m + 1}";
#if DEBUG1
                    AppendTextSafe("\r\nPoint" + m.ToString() + " : " + hData.PointA[m].ToString() + "-" + hData.PointB[m].ToString());
#endif
                    ComponentBase comp = new Wire()
                    {
                        Name = $"WIRE_{m + 1}",
                        ComponentType = "Wire",
                        FCard = fcard,
                        FPin = fpin,
                        SCard = scard,
                        SPin = spin,
                        RValue = hData.rValue[m],
                        Description = $"Wire RValue {hData.rValue[m]:F2}"
                    };

                    sf.AddComponent(comp);//  sf.components.Add(comp);
                    RefreshList(select: comp);
                }

                //       ComponentBase created = CreateFromUI(cmbType.Text, name, fcard, fpin, scard, spin, tol);
                //       sf.AddComponent(created);
                //       RefreshList(select: created);

                if (ValidateDuplicatePoints() == false) return;
                hData.Point = 0;
                hData.Point = (ushort)(hData.PointA.Where(x => x != 0).Distinct().Count() +
                                        hData.PointB.Where(x => x != 0).Distinct().Count()
                                        );
                txtLines.Text = hData.Lines.ToString();
                txtPoints.Text = hData.Point.ToString();

                //AppendTextSafe("\r\nWire circuit has been received");
                AppendTextSafetxtMsgErr("Data received");
                AppendTextSafe("\r\nLine:" + hData.Point.ToString() + " Point:" + hData.Point.ToString());
                sFlag.ScanDataRflag = true;
            }
            catch (Exception ex)
            {
                AppendTextSafe("\r\nHeader Data Error");
                AppendTextSafeDev("\r\nHeader Data Error: " + ex.Message);
                //    ErrorSound();
                return;
            }

        }


        private bool ValidateDuplicatePoints()
        {
            if (hData == null) return false;
            var dupA = hData.PointA
                            .Where(x => x != 0)
                            .GroupBy(x => x)
                            .Where(g => g.Count() > 1)
                            .Select(g => g.Key)
                            .ToList();

            var dupB = hData.PointB
                            .Where(x => x != 0)
                            .GroupBy(x => x)
                            .Where(g => g.Count() > 1)
                            .Select(g => g.Key)
                            .ToList();

            if (dupA.Any() || dupB.Any())
            {
                StringBuilder sb = new StringBuilder();

                if (dupA.Any())
                    sb.AppendLine($"\r\nPointA 중복값: {string.Join(", ", dupA)}");

                if (dupB.Any())
                    sb.AppendLine($"\r\nPointB 중복값: {string.Join(", ", dupB)}");

                //  string ss = sb.ToString();
                AppendTextSafe(sb.ToString());   // 화면 출력
                                                 //  throw new Exception("중복 포인트가 존재합니다.");
                return false;
            }
            return true;
        }

        // 예: Point는 0~N-1(0 기반)이라고 가정 (1 기반이면 아래에서 -1 처리 필요)
        private void ApplyHDataToWList()
        {
            if (hData == null) return;
            if (sf?.wlist == null) return;

            // 안전한 반복 횟수: Lines, PointA/PointB/rValue, wlist 중 최소 길이로 맞춤
            int lines = hData.Lines; // ushort -> int
            int count = lines;

            if (hData.PointA == null || hData.PointB == null || hData.rValue == null) return;

            count = Math.Min(count, hData.PointA.Count);
            count = Math.Min(count, hData.PointB.Count);
            count = Math.Min(count, hData.rValue.Count);
            count = Math.Min(count, sf.wlist.Count);

            for (int m = 0; m < count; m++)
            {
                ushort a = hData.PointA[m];
                ushort b = hData.PointB[m];

                // Card / Pin 분리 (64포인트/카드 가정)
                byte fCard = (byte)(a / 64);
                byte fPin = (byte)(a % 64);

                byte sCard = (byte)(b / 64);
                byte sPin = (byte)(b % 64);

                sf.wlist[m].FCard = fCard;
                sf.wlist[m].FPin = fPin;

                sf.wlist[m].SCard = sCard;
                sf.wlist[m].SPin = sPin;

                sf.wlist[m].RValue = hData.rValue[m];
            }

            // UI 갱신 (InvokeRequired 포함)
            if (olv != null)
            {
                if (olv.InvokeRequired)
                    olv.BeginInvoke((Action)(() => RefreshList()));
                else
                    RefreshList();
            }
        }
        public void rSdata(Packet p)
        {


        }





        public void DataRequest(int order)
        {
            byte byCheckSum = 0;
            byte[] wdata = new byte[20];
            int length = 0;
            wdata[length++] = htype.HEADER1;
            wdata[length++] = htype.HEADER2;
            wdata[length++] = htype.REQDATA;
            wdata[length++] = 0;
            wdata[length++] = 0;
            wdata[length++] = 0;
            wdata[length++] = 0;
            wdata[length++] = (byte)order;
            wdata[length++] = byCheckSum;
            wdata[3] = (byte)(length >> 0);
            wdata[4] = (byte)(length >> 8);
            wdata[5] = (byte)(length >> 16);
            wdata[6] = (byte)(length >> 24);
            for (int k = 0; k < length - 1; k++) { byCheckSum ^= wdata[k]; }
            wdata[length - 1] = byCheckSum;
            Comsend(wdata, length);
        }

















    }
}
