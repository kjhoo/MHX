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
                if (logger != null)
                    logger.contents = GetColumnValuesFromModel<ComponentBase>(olv, x => x.Name, sf.Lines);
                // logger.contents = GetColumnValuesAsString(olv, 16, sf.Lines);

                sf.countTotal += 1;
                sf.countPass += 1;
                sf.cumulativeQty += 1;
                txtTCount.Text = sf.countTotal.ToString();
                txtPCount.Text = Convert.ToString(sf.countPass);
                //    txtAllCount.Text = sf.cumulativeQty.ToString();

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
            string imagePath = Path.Combine(System.Windows.Forms.Application.StartupPath, fileName);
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


                //  picStep.Load(Path.Combine(Environment.GetEnvironmentVariable("SystemDrive"), @"PinToPIn\HT300NX\Data\fail.jpg"));
                picProduct.SizeMode = PictureBoxSizeMode.StretchImage;

                SendSmrxSig(htype.FINISH);


                //    TH9310FileStop();


                try
                {
                    loggerContents();
                    LoggerPassFail("Fail", true);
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

        float fv;
        int pinac, pinbc;
        void ResltDisplay(Packet p)
        {        //p.data[5] = device, [6] = error type, [7] = line, [8] = line, [9] = opin,   [10] = opin,  [11] = ipin, [12] = ipin, 
            string ss, sv; bool list_in = false;
            int pina, pinb, carda, cardb; byte m; int line;// short n;
                                                           //   int pinac, pinbc;

            if (p.data[5] == 'D') ss = "D ";
            else if ((p.data[5] == 'C') || (p.data[5] == 'c')) ss = "C ";
            else if (p.data[5] == 'R') ss = "R ";
            else if (p.data[5] == 'W') ss = "W ";
            else ss = "W ";   //return;

            m = 7;
            line = p.data[m++]; line += p.data[m++] << 8;
            pina = p.data[m++]; pina += p.data[m++] << 8;
            pinb = p.data[m++]; pinb += p.data[m++] << 8;
            //  float fv; 
            int index = m;

            carda = ((pina - 1) / 64) + 1; //pina = pina % 64;
            cardb = ((pinb - 1) / 64) + 1; //pinb = pinb % 64;

            fv = BitConverter.ToSingle(p.data, index);
            if ((p.data[5] == 'C') || (p.data[5] == 'c'))
            {
                if ((p.data[6] != 0x36) && (p.data[6] != 0x38)) fv = fv * 1000000;
            }
            fv = Math.Abs(fv);
            if (line > sf.Lines)
            {
                //   MessageBox.Show("Line Over Line is " + line.ToString());
                return;
            }
            if (line == 1) sFlag.miswire = null;
            //   Tresult[line] = '1';   //  pass or fail

            ss = "Pin";
            ss += carda.ToString();
            ss += '.';
            ss += pina.ToString();
            ss += "-";
            ss += cardb.ToString();
            ss += '.';
            ss += pinb.ToString();
            ss += " ";

            if (fv > 1.0f) sv = fv.ToString("F2");
            else sv = fv.ToString("F3");

            if ((p.data[5] == 'C') || (p.data[5] == 'c'))
            {
                if ((p.data[6] != 0x36) && (p.data[6] != 0x38)) sv += "uF";
            }
            else if ((p.data[5] == 'W') || (p.data[5] == 'w'))
            {
                //   if ((p.data[6] != 0x36) && (p.data[6] != 0x38)) sv += "Ohm";
            }
            else if ((p.data[5] == 'R') || (p.data[5] == 'r'))
            {
                if ((p.data[6] != 0x36) && (p.data[6] != 0x38))
                {
                    float f = float.Parse(sv);
                    //     if(f > 100000.0f) f =(f * 1.09f)*4.0f;   //봉림 사양   20240428
                    //        if (f > 1000.0f) sv = (f / 1000).ToString("N2");// + "KOhm";
                    //       if (f > 1000000.0f) sv = (f / 1000000).ToString("N2");// + "MOhm";
                    //     else sv += "Ohm";
                }

            }
            else if ((p.data[5] == 'D') || (p.data[5] == 'd'))
            {
                //   if ((p.data[6] != 0x36) && (p.data[6] != 0x38)) sv += "Volt";
            }

            //  if (fv == 0) { sv = "Open "; txtRead.Text += ss + " Open"; }
            //ss += sv;
            if (p.data[6] == 0x13)    //  0x13:open
            {
              //  txtMsg.AppendText("\r\n" + " Open");
              //  return;
                carda = ((pina) / 64) + 1; //pina = pina % 64;
                cardb = (((pinb - 1)) / 64) + 1; //pinb = pinb % 64;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    int a = Convert.ToInt32(dataGridView1[1, i].Value);
                    pinac = (Convert.ToInt32(dataGridView1[2, i].Value)) + ((a - 1) * 64);
                    int b = Convert.ToInt32(dataGridView1[6, i].Value);
                    pinbc = (Convert.ToInt32(dataGridView1[7, i].Value)) + ((b - 1) * 64);

                    if (((pina == (pinac - 1)) && (pinb == pinbc)) || ((pina == pinbc) && (pinb == (pinac - 1))))  // 20240428
                    {
                        try
                        {
                            //  dataGridView1.Columns["Result"].ValueType = typeof(string);
                            //      if (namea == string.Empty) namea = "Card" + carda.ToString() + "." + (pina % 64).ToString();
                            dataGridView1[15, i].Style.BackColor = System.Drawing.Color.Red;
                            dataGridView1.Rows[i].Cells[15].Value = "Open";
                            dataGridView1.Rows[i].Cells[16].Value = 0;
                            dataGridView1.Focus();
                            dataGridView1.CurrentCell = dataGridView1.Rows[i].Cells[16];
                            dataGridView1.CurrentCell.Selected = true;
                            txtMsg.AppendText("\r\n" + ss + " Open");
                            //     Log(ss + " Open");
                            txtMsg.SelectionStart = txtMsg.Text.Length;
                            txtMsg.ScrollToCaret();
                        }
                        catch (Exception e)
                        {
                            txtMsg.AppendText("\r\n" + e.ToString());
                        }

                        //   logger.contents += ss + " Open" + "\r\n";

                        string caa = carda.ToString(); string ap = ((pinac % 64)).ToString();
                        string cab = cardb.ToString(); string bp = (((pinbc - 1) % 64) + 1).ToString();

                        string logg = " ; Open ";// + "Card" + caa + "." + ap + " - Card" + cab + "." + bp;

                        string namea = dataGridView1[0, i].Value?.ToString() ?? string.Empty;
                        string nameb = dataGridView1[5, i].Value?.ToString() ?? string.Empty;

                        if (namea != string.Empty) logg += namea;
                        logg += " Card" + caa + "." + ap + " - ";
                        if (nameb != string.Empty) logg += nameb;
                        logg += " Card" + cab + "." + bp;

                        //  logg = " ; Open " + "Card" + caa + "." + ap + " - Card" + cab + "." + bp;
                        if (logger != null)
                            logger.contents += logg;

                        list_in = true;
                        break;
                    }
                }

                if (list_in == false)
                {
                    txtMsg.AppendText("\r\n" + ss + " Open");
                    txtMsg.SelectionStart = txtMsg.Text.Length;
                    txtMsg.ScrollToCaret();
                }

            }
            else if ((p.data[6] == 0x36) || (p.data[6] == 0x38))  // miswire
            {
                if (p.data[6] == 0x38) { sFlag.miswire = null; txtMsg.Text = null; }

                sFlag.miswire += ss + " Miswired;"; //"Ohm  Miswired;"; 
                txtMsg.Text += ss;
                txtMsg.AppendText("\r\nMiswired"); //("Ohm  Miswired\r\n");
                                                   //   Tresult[line] = '0';
                txtMsg.SelectionStart = txtMsg.Text.Length;
                txtMsg.ScrollToCaret();

                logger.contents += " " + sFlag.miswire;

                //   Log(miswire);
            }
            else if (p.data[6] == 'P')  //0x50
            {
               // txtMsg.AppendText("\r\n" + "Pass");  return;
                //   txtMsg.Clear();
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    pinac = Convert.ToInt32(dataGridView1[1, i].Value);
                    pinac = (Convert.ToInt32(dataGridView1[2, i].Value)) + ((pinac - 1) * 64);

                    pinbc = Convert.ToInt32(dataGridView1[6, i].Value);
                    pinbc = (Convert.ToInt32(dataGridView1[7, i].Value)) + ((pinbc - 1) * 64);

                    //   txtMsg.AppendText("\r\n" + pinac.ToString() + "--- " + pinbc.ToString());

                    if (((pina == pinac) && (pinb == pinbc)) || ((pina == pinbc) && (pinb == pinac)))  // 20240428
                    {
                        sFlag.seq += 1;
                        ///     testingCoordinate(i, seq);
                        dataGridView1[15, i].Style.BackColor = System.Drawing.Color.Green;
                        dataGridView1.Rows[i].Cells[15].Value = "Pass";
                        try
                        {
                            if (chkViewWireOhm.Checked) dataGridView1.Rows[i].Cells[16].Value = sv;
                            else if (p.data[5] == 'R') dataGridView1.Rows[i].Cells[16].Value = sv;
                        }
                        catch (Exception ex)
                        {
                            txtMsg.AppendText("\r\n" + ex.Message);
                        }
                        dataGridView1.CurrentCell = dataGridView1.Rows[i].Cells[16];
                        dataGridView1.Focus();
                        dataGridView1.CurrentCell = dataGridView1.Rows[line].Cells[15];
                        dataGridView1.CurrentCell.Selected = true;

                        txtMsg.SelectionStart = txtMsg.Text.Length;
                        txtMsg.ScrollToCaret();
                        break;
                    }

                }



                if (sf.Lines > 10000)
                {
                    sFlag.seq += 1;
                    //   testingCoordinate(line, seq);
                    dataGridView1[15, line].Style.BackColor = System.Drawing.Color.Green;
                    dataGridView1.Rows[line].Cells[15].Value = "Pass ";
                    dataGridView1.Rows[line].Cells[16].Value = sv; //dataGridView1.Rows[line].Cells[15].Value = "ch";
                    dataGridView1.CurrentCell = dataGridView1.Rows[line].Cells[16];
                    dataGridView1.Focus();
                    dataGridView1.CurrentCell = dataGridView1.Rows[line].Cells[15];
                    dataGridView1.CurrentCell.Selected = true;
                    //      Tresult[line] = '0';  //  pass='0'
                }
                //  dataGridView1.DefaultCellStyle.SelectionBackColor = new System.Drawing.Color();
            }
            else if (p.data[6] == 'F')
            {
                string NameA1 = string.Empty;
                string NameB1 = string.Empty;
                if (sf.Lines > 0)
                {

                    try
                    {

                        dataGridView1[15, line].Style.BackColor = System.Drawing.Color.Red;
                        dataGridView1.Rows[line].Cells[15].Value = "Fail ";
                        dataGridView1.Rows[line].Cells[16].Value = sv; //dataGridView1.Rows[line].Cells[15].Value = "ch";
                        dataGridView1.CurrentCell = dataGridView1.Rows[line].Cells[16];
                        dataGridView1.Focus();
                        dataGridView1.CurrentCell = dataGridView1.Rows[line].Cells[15];
                        dataGridView1.CurrentCell.Selected = true;

                        DataGridViewCell cell = dataGridView1.Rows[line].Cells[0];

                        if (cell.Value != null && !string.IsNullOrWhiteSpace(cell.Value.ToString()))
                        {
                            NameA1 = dataGridView1.Rows[line].Cells[0].Value?.ToString();
                        }

                        cell = dataGridView1.Rows[line].Cells[5];

                        if (cell.Value != null && !string.IsNullOrWhiteSpace(cell.Value.ToString()))
                        {
                            NameB1 = dataGridView1.Rows[line].Cells[5].Value?.ToString();
                        }

                        sv += " " + NameA1 + " " + NameB1 + " ";
                        logger.contents += " " + sv;
                    }
                    catch (Exception ex)
                    {
                        txtMsg.AppendText("\r\n" + ex.Message);
                    }
                }

            }
            if (txtMsg.Text != null)
            {
                txtMsg.SelectionStart = txtMsg.Text.Length;
                txtMsg.ScrollToCaret();
            }
        }



        private void PassMessgae(Packet p)
        {
            string ss, sv;
            int pina, pinb, carda, cardb; byte m; int line;// short n;
                                                           //   int pinac, pinbc;

            if (p.data[5] != 'W') return;

             ss = "W ";   //return;

            m = 7;
            line = p.data[m++]; line += p.data[m++] << 8;
            pina = p.data[m++]; pina += p.data[m++] << 8;
            pinb = p.data[m++]; pinb += p.data[m++] << 8;
            //  float fv; 
            int index = m;

            carda = ((pina - 1) / 64) + 1; //pina = pina % 64;
            cardb = ((pinb - 1) / 64) + 1; //pinb = pinb % 64;

            fv = BitConverter.ToSingle(p.data, index);
            if ((p.data[5] == 'C') || (p.data[5] == 'c'))
            {
                if ((p.data[6] != 0x36) && (p.data[6] != 0x38)) fv = fv * 1000000;
            }
            fv = Math.Abs(fv);
            if (line > sf.Lines)
            {
                //   MessageBox.Show("Line Over Line is " + line.ToString());
                return;
            }
            if (line == 1) sFlag.miswire = null;
            //   Tresult[line] = '1';   //  pass or fail

            ss = "Pin";
            ss += carda.ToString();
            ss += '.';
            ss += pina.ToString();
            ss += "-";
            ss += cardb.ToString();
            ss += '.';
            ss += pinb.ToString();
            ss += " ";

            if (fv > 1.0f) sv = fv.ToString("F2");
            else sv = fv.ToString("F3");

            if ((p.data[5] == 'W') || (p.data[5] == 'w'))
            {
                //   if ((p.data[6] != 0x36) && (p.data[6] != 0x38)) sv += "Ohm";
            }

            if (p.data[6] == 'P')  //0x50
            {
                // txtMsg.AppendText("\r\n" + "Pass");  return;
                //   txtMsg.Clear();
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    pinac = Convert.ToInt32(dataGridView1[1, i].Value);
                    pinac = (Convert.ToInt32(dataGridView1[2, i].Value)) + ((pinac - 1) * 64);

                    pinbc = Convert.ToInt32(dataGridView1[6, i].Value);
                    pinbc = (Convert.ToInt32(dataGridView1[7, i].Value)) + ((pinbc - 1) * 64);

                    //   txtMsg.AppendText("\r\n" + pinac.ToString() + "--- " + pinbc.ToString());

                    if (((pina == pinac) && (pinb == pinbc)) || ((pina == pinbc) && (pinb == pinac)))  // 20240428
                    {
                        sFlag.seq += 1;
                        ///     testingCoordinate(i, seq);
                        dataGridView1[15, i].Style.BackColor = System.Drawing.Color.Green;
                        dataGridView1.Rows[i].Cells[15].Value = "Pass";
                        try
                        {
                            if (chkViewWireOhm.Checked) dataGridView1.Rows[i].Cells[16].Value = sv;
                            else if (p.data[5] == 'R') dataGridView1.Rows[i].Cells[16].Value = sv;
                        }
                        catch (Exception ex)
                        {
                            txtMsg.AppendText("\r\n" + ex.Message);
                        }
                        dataGridView1.CurrentCell = dataGridView1.Rows[i].Cells[16];
                        dataGridView1.Focus();
                        dataGridView1.CurrentCell = dataGridView1.Rows[line].Cells[15];
                        dataGridView1.CurrentCell.Selected = true;

                        txtMsg.SelectionStart = txtMsg.Text.Length;
                        txtMsg.ScrollToCaret();
                        break;
                    }

                }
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
