using DocumentFormat.OpenXml.Vml;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace MHX
{
    public partial class Form1 : Form
    {
        private System.Media.SoundPlayer player = null;
        private System.Media.SoundPlayer playerpass = null;
        private System.Media.SoundPlayer playerfail = null;
        public void PassProc(byte from)
        {
            if (from == htype.CPASS)
            {
                sFlag.PassOK_CIR = true;
                if (chkuseHV32.Checked && !sFlag.PassOK_HV9310)
                {
                    txtUserMessage("\r\nHV Start");
                    //  btnHVBrdStepOut1();
                    //  timThCOM.Start();
                    //  SetTimerTH9310ComandWait(2);
                    return;
                }
                else if (chkuseHV32.Checked == false)
                {
                    //  CreateLabelDD(true);
                }
                if (chkModeBarCode.Checked && !sFlag.PassOK_BarMatched)
                {
                    ifChkBarCodeChecked(true);
                    return;
                }

                txtMsg.AppendText("\r\n");
                //        sFlag.fFinishNXTesterFinish = true;
                //    sFlag.flagStepStartReady = false;
            }
            else if (from == htype.TH9310)
            {
                SendSmrxSig(htype.FINISH);
                if (sFlag.PassOK_CIR)
                {
                    CreateLabelDD(true);
                }
                if (chkModeBarCode.Checked && !sFlag.PassOK_BarMatched)
                {
                    ifChkBarCodeChecked(true);
                    return;
                }
            }
            else if (from == htype.BARINPUTMATCHOK)
            {
                if (!sFlag.PassOK_CIR) return;
            }
            else if (from == htype.BARINPUT)
            {
                if (!sFlag.PassOK_CIR) return;
            }
            else return;



            try
            {
            //    if (logger != null)
             //       logger.contents = GetColumnValuesFromModel<ComponentBase>(olv, x => x.Name, sf.Lines);
                // logger.contents = GetColumnValuesAsString(olv, 16, sf.Lines);

                sf.countTotal += 1;
                sf.countPass += 1;
                sf.cumulativeQty += 1;
                txtTCount.Text = sf.countTotal.ToString();
                txtPCount.Text = Convert.ToString(sf.countPass);
                txtAllCount.Text = sf.cumulativeQty.ToString();

                txtMsg.AppendText("\r\nPass"); //sReport.strResult[sReport.TCount] += " Pass";
                                               // txtMsg.Text += "\r\n";
                                               //      txtMsg.Find("Pass", RichTextBoxFinds.MatchCase);
                                               //      txtMsg.SelectionFont = new System.Drawing.Font("Arial", 50);
                                               //       txtMsg.SelectionColor = System.Drawing.Color.Blue;
                txtMsg.SelectionStart = txtMsg.Text.Length;//맨 마지막 선택...
                txtMsg.ScrollToCaret();

                //    sReport.strResult[sReport.TCount] = "Pass";
                //   sReport.cumulativeQty[sReport.TCount] = sf.cumulativeQty;
                //   Record();
                //        CreateLabelDD(true);
                PassSound();
                //   Log("Test Pass...");
                //   picStep.Load(@"C:\PinToPIn\HT300NX\Data\ok.jpg");
                //   picStep.Load(Path.Combine(Environment.GetEnvironmentVariable("SystemDrive"), @"PinToPIn\HT300NX\Data\ok.jpg"));

                //   string imagePath = Path.Combine(Application.StartupPath, @"ok.jpg");
                //   picStep.Load(imagePath);
                PicLoad("ok.jpg");
                AppendTextSafetxtMsgErr("Pass");

                picProduct.SizeMode = PictureBoxSizeMode.StretchImage;

                if (logger != null) LoggerContents(olv);// loggerContents();
                LoggerPassFail("Pass", true);
                SendSmrxSig(htype.FINISH);
                //   TH9310FileStop();

                sFlag.Clear();
            }
            catch (Exception e)
            {
                txtMsg.Text = e.Message;
            }


        }

        private void PassSound()
        {
            //    System.Media.SystemSounds.Beep.Play();
            if (playerpass == null)
            {
                playerpass = new System.Media.SoundPlayer(System.Windows.Forms.Application.StartupPath + @"\Psound.wav");
                playerpass.LoadAsync(); // 비동기 로드
                                        //     string path = Application.StartupPath + @"\Psound.wav";
                                        //     player = new System.Media.SoundPlayer(path);
                                        //    player.Load(); // 동기 로딩 한 번만 (최초 1회)
            }
            try
            {
                //    txtUserMessage("\r\nSound play  ok");
                playerpass.Play(); // 재생
            }
            catch (Exception ex)
            {
                // 로드가 아직 안 됐거나 다른 문제가 있을 수 있음
                txtUserMessage("\r\nSound play error: " + ex.Message);
            }
        }


        private void PicLoad(string fileName)
        {
            string imagePath = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, fileName);
            if (File.Exists(imagePath))
            {
                try
                {
                    // FileStream으로 먼저 읽어서 Bitmap 생성 → lock 문제 방지
                    using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        picProduct.Image = Image.FromStream(fs);
                    }
                }
                catch (Exception ex)
                {
                    // 로드 실패 시 로그 찍고 기본 이미지로 대체
                    txtMsg.AppendText($"\r\n이미지 로드 실패: {ex.Message}");
                    picProduct.Image = null; // 또는 대체 이미지
                }
            }
            else
            {
                txtMsg.AppendText("\r\n파일이 존재하지 않습니다: " + imagePath);
                picProduct.Image = null; // 또는 대체 이미지
            }
        }

        public void recFail()
        {
            //    if (ChkModeBarCode.Checked == true) ifChkBarCodeChecked();
            try
            {
                sf.countTotal += 1;
                sf.countFail += 1;
                sf.cumulativeQty += 1;

                if (txtTCount.InvokeRequired)
                {
                    txtTCount.Invoke((MethodInvoker)(() => txtTCount.Text = Convert.ToString(sf.countTotal)));
                }
                else
                {
                    txtTCount.Text = Convert.ToString(sf.countTotal);
                }

                if (txtFCount.InvokeRequired)
                {
                    txtFCount.Invoke((MethodInvoker)(() => txtFCount.Text = Convert.ToString(sf.countFail)));
                }
                else
                {
                    txtFCount.Text = Convert.ToString(sf.countFail);
                }

                //      if (txtAllCount.InvokeRequired)
                {
                    //       txtAllCount.Invoke((MethodInvoker)(() => txtAllCount.Text = sf.cumulativeQty.ToString()));
                }
                // else
                {
                    //    txtAllCount.Text = sf.cumulativeQty.ToString();
                }

                txtMsg.Text += "\r\nFAIL"; //sReport.strResult[sReport.TCount] += " Fail";
                                           //  txtMsg.Text += "";
                                           //   txtMsg.Find("FAIL", RichTextBoxFinds.MatchCase);
                                           //   txtMsg.SelectionFont = new System.Drawing.Font("Bold", 72);
                                           //   txtMsg.SelectionColor = System.Drawing.Color.Red;
                txtMsg.SelectionStart = txtMsg.Text.Length;//맨 마지막 선택...
                txtMsg.ScrollToCaret();
                CreateLabelDD(false);
                FailSound();
                //   sReport.strResult[sReport.TCount] = "Fail";
                //      sReport.cumulativeQty[sReport.TCount] = sf.cumulativeQty;
                //     Record();
                //   Log("Test Fail");
                //   picStep.Load(@"C:\PinToPIn\HT300NX\Data\fail.jpg");

                //  string imagePath = Path.Combine(Application.StartupPath, @"fail.jpg");
                //      picStep.Load(imagePath);
                PicLoad("fail.jpg");
             //   AppendTextSafetxtMsgErr("Fail");


                //  picStep.Load(Path.Combine(Environment.GetEnvironmentVariable("SystemDrive"), @"PinToPIn\HT300NX\Data\fail.jpg"));
                picProduct.SizeMode = PictureBoxSizeMode.StretchImage;
                SendSmrxSig(htype.FINISH);

                //    TH9310FileStop();
                try
                {
                    if (logger != null)
                    {
                        LoggerContents(olv);
                        LoggerPassFail("Fail", true);
                    }
                }
                catch (Exception ex)
                {
                    txtMsg.Text = ex.Message;
                }
            }
            catch (Exception e)
            {
                txtMsg.Text = e.Message;
            }
        }

        private void FailSound()
        {
            if (playerfail == null)
            {
                playerfail = new System.Media.SoundPlayer(System.Windows.Forms.Application.StartupPath + @"\Fsound.wav");
                playerfail.LoadAsync(); // 비동기 로드
            }
            try
            {
                playerfail.Play(); // 재생
            }
            catch (Exception ex)
            {
                // 로드가 아직 안 됐거나 다른 문제가 있을 수 있음
                txtUserMessage("\r\nSound play error: " + ex.Message);
            }


            /*     System.Media.SoundPlayer player = new System.Media.SoundPlayer();
                 //string FilePath = Application.StartupPath + @"\Logs\Log" + DateTime.Today.ToString("yyyyMMdd") + ".log";
                 string path = Application.StartupPath + @"\Fsound.wav";
                 //  string path = "C:\\PinToPIn\\HT300NX\\Fsound.wav";
                 player.SoundLocation = path;
                 player.Load();
                 player.Play();*/
        }

        // ============================================================
        // OLV 기반 검사 결과 처리
        // ============================================================

        /// <summary>
        /// 컴포넌트 리스트에서 절대 핀 번호로 매칭
        /// 양방향: (A==pinA && B==pinB) || (A==pinB && B==pinA)
        /// </summary>
        private (int index, ComponentBase comp) FindComponentByPin(int pina, int pinb)
        {
            for (int i = 0; i < sf.components.Count; i++)
            {
                var comp = sf.components[i];
                int pa = comp.AbsolutePinA;  // (FCard-1)*64 + (FPin-1)
                int pb = comp.AbsolutePinB;  // (SCard-1)*64 + (SPin-1)

                if ((pina == pa && pinb == pb) ||
                    (pina == pb && pinb == pa))
                {
                    return (i, comp);
                }
            }
            return (-1, null);
        }

        /// <summary>
        /// OLV에서 해당 인덱스 행을 선택하고 스크롤 (크로스 스레드 안전)
        /// </summary>
        private void OlvSelectAndScroll(int index)
        {
            if (olv.InvokeRequired)
            {
                olv.BeginInvoke((MethodInvoker)(() => OlvSelectAndScroll(index)));
                return;
            }
            if (index < 0 || index >= olv.GetItemCount()) return;
            olv.EnsureVisible(index);
            olv.SelectedIndex = index;
            olv.Focus();
        }

        /// <summary>
        /// 컴포넌트 결과를 업데이트하고 Description을 결과로 덮어쓴 뒤 OLV 화면 갱신
        /// </summary>
        private void UpdateComponentResult(ComponentBase comp, string result, string value)
        {
            comp.TestResult = result;
            comp.MeasuredValue = value;

            // Description을 결과 문자열로 덮어쓰기
            comp.Description = string.IsNullOrEmpty(value)
                ? result
                : $"{result} {value}";

            if (olv.InvokeRequired)
                olv.BeginInvoke((MethodInvoker)(() => olv.RefreshObject(comp)));
            else
                olv.RefreshObject(comp);
        }

        /// <summary>
        /// 검사 시작 전 모든 컴포넌트 결과 초기화
        /// </summary>
        private void ClearAllResults()
        {
            foreach (var comp in sf.components)
                comp.ClearResult();

            if (olv.InvokeRequired)
                olv.BeginInvoke((MethodInvoker)(() => olv.RefreshObjects(sf.components)));
            else
                olv.RefreshObjects(sf.components);
        }

        /// <summary>
        /// 검사 결과 패킷 수신 처리 (OLV 버전)
        /// p.data: [5]=디바이스, [6]=결과코드, [7~8]=line, [9~10]=pinA, [11~12]=pinB, [13~16]=float
        /// </summary>
        void ResltDisplay(Packet p)
        {
            // 패킷 최소 길이 검증
            if (p.data.Length < 17) return;

            try
            {

                byte deviceType = p.data[5];   // 'W','C','R','D' 등
                byte resultCode = p.data[6];   // 'P'=Pass, 'F'=Fail, 0x13=Open, 0x36/0x38=Miswire

                // 패킷 파싱
                int m = 7;
                int line = p.data[m++] | (p.data[m++] << 8);
                int pina = p.data[m++] | (p.data[m++] << 8);
                int pinb = p.data[m++] | (p.data[m++] << 8);



                float fv = BitConverter.ToSingle(p.data, m);

                // Capacitor 단위 변환 (uF)
                if (deviceType == 'C' || deviceType == 'c')
                {
                    if (resultCode != 0x36 && resultCode != 0x38) fv *= 1_000_000;
                }
                fv = Math.Abs(fv);

                // 라인 범위 검증
                if (line > sf.Lines) return;
                if (line == 1) sFlag.miswire = null;

                // 카드/핀 표시용
                int carda = ((pina - 1) / 64) + 1;
                int cardb = ((pinb - 1) / 64) + 1;
                string pinLabel = $"Pin{carda}.{pina}-{cardb}.{pinb}";

                // 측정값 포맷
                string sv = (fv > 1.0f) ? fv.ToString("F2") : fv.ToString("F3");

                if (deviceType == 'C' || deviceType == 'c')
                {
                    if (resultCode != 0x36 && resultCode != 0x38) sv += "uF";
                }

                // ---- 결과 코드별 처리 ----
                if (resultCode == 0x13)  // Open
                {   
                    HandleOpenResult(pina, pinb, pinLabel);
                }
                else if (resultCode == 0x35 || resultCode == 0x36 || resultCode == 0x38)  // Miswire
                {
                    HandleMiswireResult(resultCode, pinLabel);
                }
                else if (resultCode == 'P')  // Pass (0x50)
                {
                    HandlePassResult(pina, pinb, sv, line, pinLabel,deviceType);
                }
                else if (resultCode == 'F')  // Fail
                {
                    HandleFailResult(line, sv);
                }
                else if (resultCode == 0x1C)  // Fail
                {
                    HandlePassResult(pina, pinb, sv, line, pinLabel,deviceType);
                }

                // 메시지 스크롤
                if (txtMsg.Text != null)
                {
                    txtMsg.SelectionStart = txtMsg.Text.Length;
                    txtMsg.ScrollToCaret();
                }
            }
            catch (Exception ex)
            {
                txtMsg.AppendText("\r\n" + ex.ToString());
            }
        }

        /// <summary>Pass 결과 처리</summary>
        private void HandlePassResult(int pina, int pinb, string sv, int line,  string pinLabel,byte deviceType)
        {
            var (idx, comp) = FindComponentByPin(pina, pinb);

            if (comp != null)
            {
                sFlag.seq += 1;

                string valueStr = "";
                try
                {
                    if (chkViewWireOhm.Checked || deviceType == 'R' || deviceType == 'T')
                        valueStr = sv;
                }
                catch (Exception ex)
                {
                    txtMsg.AppendText("\r\n" + ex.Message);
                }

                try
                {
                    //    AppendTextSafetxtMsgErr("Pass " + pinLabel);
#if DEBUG1
                    AppendTextSafe("\r\n Pass " + pina.ToString() + ":" + pinb.ToString());
#endif
                }
                catch (Exception ex)
                {
                    txtMsg.AppendText("\r\n" + ex.ToString());
                }



                //    UpdateComponentResult(comp, "Pass", valueStr);
                //    OlvSelectAndScroll(idx);
            }

            // 10000 라인 초과 시 line 인덱스 기반 직접 처리
            if (sf.Lines > 10000 && line < sf.components.Count)
            {
                sFlag.seq += 1;
                var lineComp = sf.components[line];
                UpdateComponentResult(lineComp, "Pass", sv);
                OlvSelectAndScroll(line);
            }
        }

        /// <summary>Open 결과 처리</summary>
        private void HandleOpenResult(int pina, int pinb, string pinLabel)
        {
            var (idx, comp) = FindComponentByPin(pina, pinb);

            if (comp != null)
            {
                try
                {

                 //   UpdateComponentResult(comp, "Open", "0");
                 //   OlvSelectAndScroll(idx);
                 //   AppendTextSafe("\r\n" + pinLabel + " Open");
                    AppendTextSafetxtMsgErr(" Open " +pinLabel);
                }
                catch (Exception ex)
                {
                    txtMsg.AppendText("\r\n" + ex.ToString());
                }

                // 로그 기록
                string logg = $" ; Open {comp.Name} {comp.FCard}-{comp.FPin} - {comp.SCard}-{comp.SPin}";
                if (logger != null)
                    logger.contents += logg;
            }
            else
            {
                txtMsg.AppendText("\r\nOpen " + pinLabel);
            }
        }

        /// <summary>Miswire 결과 처리</summary>
        private void HandleMiswireResult(byte resultCode, string pinLabel)
        {
            if (resultCode == 0x38)
            {
                sFlag.miswire = null;
                txtMsg.Text = null;
            }

            try
            {
                AppendTextSafetxtMsgErr("Miswired " + pinLabel);
            }
            catch (Exception ex)
            {
                txtMsg.AppendText("\r\n" + ex.ToString());
            }

            sFlag.miswire += pinLabel + " Miswired;";

            AppendTextSafe("\r\nMiswired " + pinLabel);

            if (logger != null)
                logger.contents += " " + sFlag.miswire;
        }

        /// <summary>Fail 결과 처리</summary>
        private void HandleFailResult(int line, string sv)
        {
            if (sf.Lines <= 0 || line >= sf.components.Count) return;

            try
            {
                var comp = sf.components[line];
                AppendTextSafe("\r\n Fail" + line.ToString() + ":" + sv);
             //   AppendTextSafetxtMsgErr("Fail" );

                string logValue = sv + " " + comp.Name;
                if (logger != null)
                    logger.contents += " " + logValue;
            }
            catch (Exception ex)
            {
                txtMsg.AppendText("\r\n" + ex.Message);
            }
        }



        private void QuerySound()
        {/*
            System.Media.SoundPlayer player = new System.Media.SoundPlayer();
            //string FilePath = Application.StartupPath + @"\Logs\Log" + DateTime.Today.ToString("yyyyMMdd") + ".log";
            string path = Application.StartupPath + @"\chimes.wav";
            //  string path = "C:\\PinToPIn\\HT300NX\\Fsound.wav";
            player.SoundLocation = path;
            player.Load();
            player.Play();*/

            //   if (player == null)
            //   {
            player = new System.Media.SoundPlayer(System.Windows.Forms.Application.StartupPath + @"\chimes.wav");
            player.LoadAsync(); // 비동기 로드
                                //  }
            try
            {
                player.Play(); // 재생
            }
            catch (Exception ex)
            {
                // 로드가 아직 안 됐거나 다른 문제가 있을 수 있음
                txtUserMessage("\r\nSound play error: " + ex.Message);
            }

        }





    }
}
