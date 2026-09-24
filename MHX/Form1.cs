using BrightIdeasSoftware;

using ClosedXML.Excel;

using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;

using Newtonsoft.Json;

using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

using static HT300Cortex.Form1;
using static MHX.Form1;
namespace MHX
{
    public delegate void TxRxEvent(byte[] buffer, int Size);
    public partial class Form1 : Form
    {
        //   public delegate void TxRxEvent(byte[] buffer, int Size);
        //      public event TxRxEvent hexViewSendEventDevRec;

        private const bool AllowLegacyBinaryLoad = false;

        private ToolStripStatusLabel spacerLabel;
        public ToolStripStatusLabel ledStatusLabelMrx;
        private ToolStripStatusLabel ledStatusLabelHV32;
        private ToolStripProgressBar excelProgressBar;
        private ToolStripStatusLabel excelProgressLabel;

        private ToolStripStatusLabel tssStatusText;
        private ToolStripStatusLabel spacerLabel2;

        private readonly SaveFileDialog saveFileDialog1 = new SaveFileDialog();
        private readonly OpenFileDialog openFileDialog1 = new OpenFileDialog();

        private TextBox txtMsg;

        private readonly ToolStripComboBox cmbViewItem = new ToolStripComboBox();

        private readonly ToolStripComboBox cmbLanguge = new ToolStripComboBox();

        private readonly ToolStripButton btnStart = new ToolStripButton("Start");
        private readonly ToolStripButton btnOpenFIle = new ToolStripButton("Open File");
        private readonly ToolStripButton btnSaveFIle = new ToolStripButton("Save File");
        private readonly ToolStripButton btnExcelImport = new ToolStripButton("Excel Import");
        private readonly ToolStripButton btnExcelExport = new ToolStripButton("Excel Export");
        private readonly ToolStripButton btnTransfer = new ToolStripButton("File Transfer");
        private readonly ToolStripButton btnLearn = new ToolStripButton("Learn");

        private readonly ToolStripSeparator sp1 = new ToolStripSeparator();

        // PictureBox 인스턴스
        private readonly PictureBox pb1 = new PictureBox();

        private bool isLearn;
        private bool excelBinding = false;

        private string OpenExcelFileName;
        private readonly string systemDrive;

        private ToolStripProgressBar tsProgressBar;
        private Action<string> _updateErrorTextDelegate;

        string pgmName = "MRX 1.0.19";
        string title = "MRX 1.0.19";
        string titleAdmin = "MRX_Adin 1.0.19";

        public INIFile sINI = new INIFile();
        public Form1()
        {
            InitializeComponent();
            systemDrive = Path.GetPathRoot(Environment.SystemDirectory) ?? @"C:\";
            InitStatusProgressBar();

            tssStatusText = new ToolStripStatusLabel { Text = "Ready" };
            spacerLabel = new ToolStripStatusLabel { Spring = true };
            spacerLabel2 = new ToolStripStatusLabel { Spring = true, Text = "Ready" };
            stMainStatus.Items.Add(tssStatusText);
            stMainStatus.Items.Add(spacerLabel);
            stMainStatus.Items.Add(spacerLabel2);

            // Excel Import/Export Progress (대용량 대응)
            excelProgressLabel = new ToolStripStatusLabel { Text = "", Visible = false };
            excelProgressBar = new ToolStripProgressBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                AutoSize = false,
                Width = 180,
                Visible = false
            };
            stMainStatus.Items.Add(excelProgressLabel);
            stMainStatus.Items.Add(excelProgressBar);

            InitUISetting();
            InitComponentsUI();
            RefreshList();

            cmbViewItem.Items.AddRange(new object[] { "Connection", "Setting" });
            cmbViewItem.SelectedIndexChanged += cmbViewItem_SelectedIndexChanged;
            cmbViewItem.SelectedIndex = 0;

            cmbLanguge.Items.AddRange(new object[] { "English", "Korean" });
            cmbLanguge.SelectedIndexChanged += CmbLanguge_SelectedIndexChanged;
            cmbLanguge.SelectedIndex = 0;


            // Toolstrip 구성
            toolStrip1.Items.Add(btnOpenFIle);
            sp1.Width = 10;
            toolStrip1.Items.Add(sp1);
            toolStrip1.Items.Add(btnSaveFIle);
            toolStrip1.Items.Add(btnTransfer);
            toolStrip1.Items.Add(btnExcelImport);
            toolStrip1.Items.Add(btnExcelExport);
            toolStrip1.Items.Add(cmbViewItem);
            toolStrip1.Items.Add(cmbLanguge);
            toolStrip1.Items.Add(btnStart);
            toolStrip1.Items.Add(btnLearn);
            InitFirmwareUpdate();
            InitCapZero();
            toolStrip1.BackColor = System.Drawing.Color.LightBlue;

            btnOpenFIle.Click += BtnOpenFIle_Click;
            btnSaveFIle.Click += BtnSaveFIle_Click;
            btnExcelImport.Click += BtnExcelImport_Click;
            btnExcelExport.Click += BtnExcelExport_Click;
            btnTransfer.Click += BtnTransfer_Click;
            btnStart.Click += BtnStart_Click;
            btnLearn.Click += BtnLearn_Click;

            comm.hexViewSendEventDevRec += new TxRxEvent(txtHexSendMessageDevRec);

            InitSerialPortWatcher();
            RefreshSerialPorts();
            InitSerialPort();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            comm.PacketSendEvent += new TxRxPacketEvent(RXProc);
            comm.DataSendStringEvent += new DataGetEventHandler(commDataAction);
            comm.ConnectionStarted += new DataGetEventHandler(ConnectionStarted);
            // 왼쪽 여백을 채울 Label (스프링)
            spacerLabel = new ToolStripStatusLabel();
            spacerLabel.Spring = true; // 이게 핵심!
            stMainStatus.Items.Add(spacerLabel);
            // 오른쪽에 표시할 LED 상태 Label
            ledStatusLabelHV32 = new ToolStripStatusLabel();
            ledStatusLabelHV32.Image = Properties.Resources.ledred;
            ledStatusLabelHV32.Text = "HV32";
            ledStatusLabelHV32.ImageAlign = ContentAlignment.MiddleLeft;
            ledStatusLabelHV32.TextAlign = ContentAlignment.MiddleRight;
            //  stMainStatus.Items.Add(ledStatusLabelHV32);

            // 오른쪽에 표시할 LED 상태 Label
            ledStatusLabelMrx = new ToolStripStatusLabel();
            ledStatusLabelMrx.Image = Properties.Resources.ledred;
            ledStatusLabelMrx.Text = "Mrx";
            ledStatusLabelMrx.ImageAlign = ContentAlignment.MiddleLeft;
            ledStatusLabelMrx.TextAlign = ContentAlignment.MiddleRight;
            stMainStatus.Items.Add(ledStatusLabelMrx);


            LoadIni();

            Usermode();

#if DEBUG1
            ProcDev();
#endif

        }
        int lcount;
        private void BtnLearn_Click(object? sender, EventArgs e)
        {
            byte[] wdata = new byte[256];
            if (isBeatBrdOkMrx() == false) return;
            byte chksum = 0;
            uint CrTimer100; //ushort length = 0;
            int length = 0, k;
            sf.MaxCard = (byte)nuCards.Value; //sf.MaxCard += 1;
            if (sf.MaxCard > 32) sf.MaxCard = 32;
            byte CMaxcard = (byte)(sf.MaxCard);
            CrTimer100 = (uint)sf.timerCr;
            byte CrTimer = (byte)sf.timerCr;
            CrTimer100 = CrTimer100 >> 8;
            byte CrTimer10 = (byte)CrTimer100;

            CrTimer = (byte)Convert.ToByte(nuTimerCr.Value);

            txtMsg.Text = CrTimer.ToString();

            unsafe
            {
                wdata[length++] = 0xAA;
                wdata[length++] = 0x53;
                wdata[length++] = htype.STANDARD;
                wdata[length++] = 0;
                wdata[length++] = 0;
                wdata[length++] = CMaxcard;

                float value = (float)Convert.ToDouble(txtThrohm.Text);
                wdata[length++] = ((byte*)&value)[0];
                wdata[length++] = ((byte*)&value)[1];
                wdata[length++] = ((byte*)&value)[2];
                wdata[length++] = ((byte*)&value)[3];

                value = (float)Convert.ToDouble(txtConductorLo.Text);
                wdata[length++] = ((byte*)&value)[0];
                wdata[length++] = ((byte*)&value)[1];
                wdata[length++] = ((byte*)&value)[2];
                wdata[length++] = ((byte*)&value)[3];

                value = (float)Convert.ToDouble(txtConductorHi.Text);
                wdata[length++] = ((byte*)&value)[0];
                wdata[length++] = ((byte*)&value)[1];
                wdata[length++] = ((byte*)&value)[2];
                wdata[length++] = ((byte*)&value)[3];
                wdata[length++] = sf.modeTest1;
                wdata[length++] = CrTimer;
                wdata[length++] = 0x53;
                wdata[3] = (byte)(length >> 0);
                wdata[4] = (byte)(length >> 8);

                for (k = 0; k < length - 1; k++) { chksum ^= wdata[k]; }
                wdata[length - 1] = chksum;

                Comsend(wdata, length);
                AppendTextSafe("\r\nButton Learn" + lcount.ToString());
                lcount++;
                //  sFlag.msgrflag = false;
                setTimer_Response();
                sFlag.learnflag = true;
                sNETDATA.CurrentIndex = 0;
            }
        }

        private void BtnStart_Click(object? sender, EventArgs e)
        {
            //   if (!isBeatBrdOkMrx()) { return; }
            if (chkuseHV32?.Checked == true)
            {
            }

            if (logger != null)
            {
                logger.contents = "";
                logger.HVlog = "";
            }
            if (rdBarcodeBeforeStart.Checked == true)
            {
                sf.btnStartPressd = true; //sGo.btnStartPressd = true;
                ifChkBarCodeChecked(false);
                //   dataGridView1Focus();
            }
            else
            {
                //    if (beStepFile == true) if (sFlag.flagStepStartReady == false) FileOpen(Gf.filenameFull[0]);
                StartSend();
                //        sFlag.flagStepStartReady = true;
                sFlag.seq = 0;
            }
            //  if (chkuseHV32.Checked == true)
            {
                //    sGoHV32.StepCount = 0;
                //    sGoHV32.Result = true;
                //   btnHVBrdClear_Click(null, null);
            }
        }

        private void BtnStop_Click(object? sender, EventArgs e)
        {
            byte[] wdata = new byte[20];
            byte chksum = 0;
            int length = 0, k;

            wdata[length++] = 0xAA;
            wdata[length++] = 0x53;
            wdata[length++] = htype.STOP;
            wdata[length++] = 0;
            wdata[length++] = 0;
            //   wdata[length++] = 0;
            //   wdata[length++] = 0;
            wdata[length++] = 0;
            wdata[length++] = 0;
            wdata[length++] = chksum;

            wdata[3] = (byte)(length >> 0);
            wdata[4] = (byte)(length >> 8);
            //     wdata[5] = (byte)(length >> 16);
            //     wdata[6] = (byte)(length >> 24);

            for (k = 0; k < length - 1; k++) { chksum ^= wdata[k]; }
            wdata[length - 1] = chksum;

            // comm.Send(wdata, length);  //  FT_Write(wdata, 9);
            Comsend(wdata, length);
            LoggerSelf.Info("Stop is pressed");
            sFlag.learnflag = false;
        }


        private void CmbLanguge_SelectedIndexChanged(object? sender, EventArgs e)
        {

        }

        private void BtnTransfer_Click(object? sender, EventArgs e)
        {
            ParameterSave();
            if (status == CommStatus.Connected)
            {
                dataSendToUsbVer20(null, 0);
                txtMsg.Clear();
            }
            else
            {
                txtMsg.Text = "USB Disconnected";
                spacerLabel2.Text = "USB Disconnected";
            }
        }


        private void BtnExcelExport_Click(object? sender, EventArgs e)
        {
            try
            {
                using SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel file (*.xlsx)|*.xlsx";
                sfd.FileName = "ComponentData.xlsx";

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                ShowExcelProgress(true);
                Nx3Excel.ExportWorkbook(sfd.FileName, sf, ExcelProgress);
                ShowExcelProgress(false);

                LoggerSelf.Info("Excel Export 완료");
                spacerLabel2.Text = "Excel Export 완료";
            }
            catch (Exception ex)
            {
                ShowExcelProgress(false);
                LoggerSelf.Warn("Export Error : " + ex.Message);
            }
        }

        private void BtnExcelImport_Click(object? sender, EventArgs e)
        {
            try
            {
                using OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Excel file (*.xlsx)|*.xlsx";

                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                ShowExcelProgress(true);
                Nx3Excel.ImportWorkbook(ofd.FileName, sf, ExcelProgress);
                ShowExcelProgress(false);

                RefreshList();

                LoggerSelf.Info("Excel Import 완료");
                spacerLabel2.Text = "Excel Import 완료";
            }
            catch (Exception ex)
            {
                ShowExcelProgress(false);
                LoggerSelf.Warn("Import Error : " + ex.Message);
            }
        }

        private void ShowExcelProgress(bool show)
        {
            if (excelProgressBar == null || excelProgressLabel == null) return;
            excelProgressBar.Visible = show;
            excelProgressLabel.Visible = show;
            if (!show)
            {
                excelProgressBar.Value = 0;
                excelProgressLabel.Text = "";
            }
        }

        private void ExcelProgress(int done, int total, string phase)
        {
            if (excelProgressBar == null || excelProgressLabel == null) return;

            if (total <= 0) total = 1;
            int pct = (int)Math.Round((done * 100.0) / total);
            if (pct < 0) pct = 0;
            if (pct > 100) pct = 100;

            excelProgressLabel.Text = phase;
            excelProgressBar.Value = pct;
            Application.DoEvents();
        }


        private void BtnExcelExport_Click111(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                InitialDirectory = GetDefaultDataDir(),
                Filter = "Excel file (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx",
                AddExtension = true,
                OverwritePrompt = true,
                FileName = "components.xlsx"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                // ClosedXML 기반 Export (NuGet: ClosedXML)
                Nx3Excel.ExportComponents(sfd.FileName, sf.components);
                LoggerSelf.Info("Excel Export 완료");
                spacerLabel2.Text = "Excel Export 완료";
            }
            catch (Exception ex)
            {
                LoggerSelf.Warn("Excel Export 실패: " + ex.Message);
                spacerLabel2.Text = "Excel Export 실패";
            }
        }


        private void cmbViewItem_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string selected = cmbViewItem.SelectedItem?.ToString() ?? "";
            grpSetting.Visible = false;
            grpList.Visible = false;
            if (selected == "Connection")
            {
                grpList.Visible = true;
                //    grpList.BringToFront();
            }
            else if (selected == "Setting")
            {
                grpSetting.Visible = true;
                //  grpSetting.BringToFront();
            }
            else
            {
                grpList.Visible = true;
            }
        }

        private void BtnSaveFIle_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                InitialDirectory = GetDefaultDataDir(),
                Filter = "Wire net file (*.nx3)|*.nx3",
                DefaultExt = "nx3",
                AddExtension = true,
                OverwritePrompt = true,
                FileName = string.IsNullOrWhiteSpace(sf.fileName) ? "wirenet.nx3" : Path.GetFileName(sf.fileName)
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                ParameterSave();
                var doc = new Nx3Document
                {
                    FileFormatVersion = 1,
                    SavedAt = DateTime.Now,
                    Data = sf
                };

                string json = JsonConvert.SerializeObject(doc, Nx3JsonSettings);
                File.WriteAllText(sfd.FileName, json);

                logger = new Logger(txtPartName.Text);

                LoggerSelf.Warn("File" + saveFileDialog1.FileName + " is saved");                //   if (dOpenFlag == true) dataSendToUsb();{txtRead.Text = "USB dddd";}
                txtMsg.Text += "\r\n"; txtMsg.Text += "g File" + sf.fileName + " is saved";


                sf.fileName = sfd.FileName;
                spacerLabel.Text = sf.fileName;
                LoggerSelf.Info("저장 완료");
                spacerLabel2.Text = "save finished";
                if (hData.Lines > 0) sf.Lines = hData.Lines;
            }
            catch (Exception ex)
            {
                LoggerSelf.Warn("저장 실패: " + ex.Message);
            }
        }

        private void BtnOpenFIle_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                InitialDirectory = GetDefaultDataDir(),
                Filter = "Wire net file (*.nx3)|*.nx3",
                Multiselect = false
            };

            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                string json = File.ReadAllText(ofd.FileName);
                var doc = JsonConvert.DeserializeObject<Nx3Document>(json, Nx3JsonSettings);

                if (doc?.Data == null)
                {
                    LoggerSelf.Warn("NX3(JSON) 파일 내용이 비어있습니다.");
                    spacerLabel2.Text = "File content is empty";
                    return;
                }

                sf = doc.Data;
                sf.fileName = ofd.FileName;

                //    ParameterLoad();

                // 로드 후 타입별 리스트 복구
                sf.RebuildTypedListsFromComponents();

                RefreshList();
                //       sf = doc.Data;
                //      sf.fileName = ofd.FileName;

                ParameterLoad();
                logger = new Logger(txtPartName.Text);
                spacerLabel.Text = sf.fileName;
                //       spacerLabel2.Text = sf.fileName;
            }
            catch (JsonException je)
            {
                LoggerSelf.Warn("NX3(JSON) 파싱 오류: " + je.Message);
                spacerLabel2.Text = "File format error";
                AppendTextSafe("\r\nLast file loading error");
                //  MessageBox.Show("NX3(JSON) 파싱 오류: " + je.Message);
            }
            catch (Exception ex)
            {
                LoggerSelf.Warn("로드 실패: " + ex.Message);
                spacerLabel2.Text = "File loading error";
            }
        }

        private bool FileLoad(string filepath, bool from)
        {
            try
            {
                string json = File.ReadAllText(filepath);
                var doc = JsonConvert.DeserializeObject<Nx3Document>(json, Nx3JsonSettings);

                if (doc?.Data == null)
                {
                    LoggerSelf.Warn("NX3(JSON) 파일 내용이 비어있습니다.");
                    spacerLabel2.Text = "File content is empty";
                    return false;
                }

                sf = doc.Data;
                sf.fileName = filepath;

                //    ParameterLoad();

                // 로드 후 타입별 리스트 복구
                sf.RebuildTypedListsFromComponents();

                RefreshList();
                //       sf = doc.Data;
                //      sf.fileName = ofd.FileName;

                ParameterLoad();
                logger = new Logger(txtPartName.Text);
                spacerLabel.Text = sf.fileName;

                logger = new Logger(txtPartNumber.Text); //로거 초기화 (txtPartNumber는 UI 컨트롤)


            }
            catch (JsonSerializationException jsonEx)
            {
                // JSON 占쏙옙占쏙옙占쏙옙 占싣댐옙 占쏙옙占쏙옙占싱거놂옙 JSON 占쏙옙占쏙옙占쏙옙 占쌌삼옙占� 占쏙옙占�
                //    LoggerSelf.Warn($"\r\nError: Not a valid JSON format or corrupted. Details: {jsonEx.Message}");
                AppendTextSafe("\r\nLast file loading error");
                //   MessageBox.Show($"The selected file is not a valid JSON format or is corrupted.\n\nDetails: {jsonEx.Message}", "File Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // 占쏙옙타 占쏙옙占쏙옙 占싸듸옙 占실댐옙 처占쏙옙 占쏙옙 占쌩삼옙占쏙옙 占쏙옙占쏙옙
                //   LoggerSelf.Warn($"\r\nError loading file: {ex.Message}");
                AppendTextSafe("\r\nLast file loading error");
                //  MessageBox.Show($"An unexpected error occurred while loading the file:\n\n{ex.Message}", "Loading Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return true;
        }


        private void InitUISetting()
        {
            txtMsg = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Dock = DockStyle.Bottom,
                Height = 400
            };

            splitComponent.Panel2.Controls.Add(txtMsg);
            picProductPicturePath.Image = Properties.Resources.folder;
            picProductPicturePath.Click += PicProduct_Click;
        }

        private void PicProduct_Click(object? sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                    ofd.Title = "그림 파일 선택";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        string selectedPath = ofd.FileName;
                        txtPartPicPath.Text = selectedPath;
                        picProduct.Load(selectedPath);
                        sf.strProuductPicture = selectedPath; // sf.strProuductPicture에 경로 저장
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerSelf.Warn("이미지 로드 실패: " + ex.Message);
                spacerLabel2.Text = "이미지 로드 실패";
            }
        }

        private void AppendTextSafe(string text)
        {
            if (txtMsg == null) return;

            if (txtMsg.InvokeRequired)
            {
                txtMsg.Invoke(new Action<string>(AppendTextSafe), text);
                return;
            }

            txtMsg.AppendText(text);
            txtMsg.SelectionStart = txtMsg.TextLength;
            txtMsg.ScrollToCaret();
        }

        private void AppendTextSafeDev(string text)
        {
#if DEBUG1
            if (txtMsg == null) return;

            if (txtMsg.InvokeRequired)
            {
                txtMsg.Invoke(new Action<string>(AppendTextSafeDev), text);
                return;
            }

            txtMsg.AppendText(text);
            txtMsg.SelectionStart = txtMsg.TextLength;
            txtMsg.ScrollToCaret();
#endif
        }
        private void AppendTextSafetxtMsgErr(string text)
        {
            if (txtMsgErr.InvokeRequired)
            {
                // 캐占싱듸옙 占쏙옙占쏙옙占쏙옙占쏙옙트占쏙옙 占쏙옙占쏙옙臼占� Invoke 호占쏙옙
                txtMsgErr.Invoke(_updateErrorTextDelegate, text);
            }
            else
            {
                UpdateTextInternal(text);
            }


        }
        private void UpdateTextInternal(string text)
        {
            if (txtMsgErr.Text != text)
            {
                txtMsgErr.Text = text;
            }
        }
        private void txtHexSendMessageDevRec(byte[] buffer, int size)
        {
            int k = 0;
            if (buffer == null || size <= 0) return;

            // 1) UI 밖에서 메시지 문자열을 먼저 만든다 (빠르고 안전)
            var sb = new StringBuilder(size * 3 + 64);
            sb.AppendLine();
            var now = DateTime.Now;
            sb.Append('[').Append(now.ToString("yyyy-MM-dd HH:mm:ss:fff"))
              .Append("](READ)").Append(size).Append("Bytes").AppendLine();

            for (int i = 0; i < size; i++)
            {
                sb.Append(buffer[i].ToString("X2")).Append(' ');
                if (k++ == 15)
                {
                    sb.AppendLine();
                    k = 0;
                }
            }

            string text = sb.ToString();

            // 2) 안전하게 txtDev에 추가
            //       AppendTextSafeDev(text);
        }



        private void InitStatusProgressBar()
        {
            tsProgressBar = new ToolStripProgressBar();

            tsProgressBar.Name = "tsProgressBar";
            tsProgressBar.Minimum = 0;
            tsProgressBar.Maximum = 100;
            tsProgressBar.Value = 0;
            tsProgressBar.Visible = false;
            tsProgressBar.AutoSize = false;
            tsProgressBar.Width = 200;   // 원하는 길이

            stMainStatus.Items.Add(tsProgressBar);
        }
        private void SetProgress(ProgressBar pb, int value, int max)
        {
            if (pb.InvokeRequired)
            {
                pb.BeginInvoke(new Action(() => SetProgress(pb, value, max)));
                return;
            }

            pb.Visible = true;
            pb.Minimum = 0;
            pb.Maximum = Math.Max(1, max);
            pb.Value = Math.Min(pb.Maximum, Math.Max(0, value));
        }




        private void commDataAction(string tt)
        {
            sFlag.comportOpenFalg = true;
            if (this.txtMsg.InvokeRequired == true)
            {
                this.txtMsg.Invoke((MethodInvoker)delegate
                {
                    AppendTextSafeDev(tt);
                });
            }
        }


        public void RXProc(Packet p)
        {
        }

        private void SetLedStatusMrx(bool isOn)
        {
            ledStatusLabelMrx.Image = isOn ? Properties.Resources.ledgreen : Properties.Resources.ledred;
        }

        private void ConnectionStarted(string sPort)
        {
            sFlag.comportOpenFalg = true;
            if (this.txtMsg.InvokeRequired == true)
            {
                this.txtMsg.Invoke((MethodInvoker)delegate
                {
                    SetLedStatusMrx(true);
                    int index = cmbSerialPort.FindStringExact(sPort);
                    if (index >= 0)
                    {
                        cmbSerialPort.SelectedIndex = index;
                        cmbSerialPort.Enabled = false;
                        btnSerialOpen.Enabled = false;
                    }
                });
            }
        }





        void ParameterSave()
        {
            sf.threshold = (float)Convert.ToDouble(txtThrohm.Text);
            sf.condLo = (float)Convert.ToDouble(txtConductorLo.Text);
            sf.condHi = (float)Convert.ToDouble(txtConductorHi.Text);


            if (rdStartModeAuto.Checked) sf.modeStart &= 0xfe;          // bit 0 == 0   auto mode
            if (rdStartModeManual.Checked) sf.modeStart |= 0x01;        // bit 0 == 1   manual mode

            sf.modeStart &= 0xf1;
            if (rdOKWait.Checked) sf.modeStart |= 0x02;                 // bit 2 == 0   OK wait
            if (rdNGStopCancelReq.Checked) sf.modeStart |= 0x04;        // bit 3 == 0   NG stop  cancel request
            if (rdNGStopCancelAuto.Checked) sf.modeStart |= 0x08;       // bit 4 == 0  NG  stop  auto cancel

            sf.modeTest1 = 0;    // 2026,1,8
            if (rdTestModeOnceFree.Checked) sf.modeTest1 &= 0xfe;       // bit 0 == 0   한번 conrtact 확인되면 Free
            if (rdTestModeCycle.Checked) sf.modeTest1 |= 0x01;           // bit 0 == 1   Cycle 만큼 유지
            if (chktwice.Checked == true) sf.modeTest1 |= 0x02;         // bit 1 == 1   2회 test
            if (chkMiswire.Checked == true) sf.modeTest1 |= 0x04;       // bit 2 == 1   Miswire check
            if (chkViewWireOhm.Checked == true) sf.modeTest1 |= 0x08;   // bit 3 == 1   Wire conductor ohm 표시
            if (chkNGRelease.Checked == true) sf.modeTest1 |= 0x10;     // bit 4 == 1   불량시 SW 입력으로 NG release
            if (chkSequence.Checked == true) sf.modeTest1 |= 0x20;      // bit 5 == 1   접촉 순서 표시

            sf.conCycle = (byte)(nuTestCycle.Value);                    // test mode cycle 수 설정값


            sf.modeBarcode = 0;
            if (chkModeBarCode.Checked) sf.modeBarcode |= 0x01;

            sf.MaxCard = (byte)(nuCards.Value);
            if (sf.MaxCard == 0)
            {
                //       LoggerSelf.Warn("Error:Maxcard");
                MessageBox.Show("Maxcard setting error");
                return;
                //   spacerLabel2.Text = "Maxcard setting error";
                //   sf.MaxCard = 1;
            }

            //    sf.note = txtNote.Text;

            sf.NumWireStart = (byte)nuNoWAutoStart.Value;
            //  sf.timerStart = (byte)Convert.ToByte(txtTimerStart.Text);

            sf.timerDlyStart = (byte)nuTimerDelayStart.Value;

            sf.PartName = txtPartName.Text;
            sf.PartNumber = txtPartNumber.Text;

            sf.timerCr = (byte)(nuTimerCr.Value);
            sf.timerDlyStart = (byte)(nuTimerDelayStart.Value);
            sf.timerFinishDelay = (byte)(nuTimerFinishDelay.Value);



            for (int i = 0; i < sf.Lines; i++)
            {
                // if ((sf.rlist[i].kelvin == 'Y') || (sf.rlist[i].kelvin == 'y'))
                {
                    //    if (sf.MaxCard == 1)
                    {
                        //      txtMsg.Text += "4W setting : Cards setting value error \r\n";
                        //      MessageBox.Show("4W Cards setting error");
                        //      break;
                    }
                }
            }
            //   sf.cumulativeQty = (uint)Convert.ToInt16(txtAllCount.Text, 10);
            //    if (sf.orderlist.Count > 0) sf.orderlist[0].tstorder = (byte)cmbOrder0.SelectedIndex;
            //    if (sf.orderlist.Count > 1) sf.orderlist[1].tstorder = (byte)cmbOrder1.SelectedIndex;
            //    if (sf.orderlist.Count > 2) sf.orderlist[2].tstorder = (byte)cmbOrder2.SelectedIndex;
            //    if (sf.orderlist.Count > 3) sf.orderlist[3].tstorder = (byte)cmbOrder3.SelectedIndex;
            //    if (sf.orderlist.Count > 4) sf.orderlist[4].tstorder = (byte)cmbOrder4.SelectedIndex;
            //    if (sf.orderlist.Count > 5) sf.orderlist[5].tstorder = (byte)cmbOrder5.SelectedIndex;

            //      if (cmbOrder2.SelectedIndex != 0) if (cmbOrder1.SelectedIndex == 0) MessageBox.Show("Set Test-2");
            //     if (cmbOrder3.SelectedIndex != 0) if (cmbOrder2.SelectedIndex == 0) MessageBox.Show("Set Test-3");
            //      if (cmbOrder4.SelectedIndex != 0) if (cmbOrder3.SelectedIndex == 0) MessageBox.Show("Set Test-4");

            //  cBar.SetbarcodeFlag(false);
            //      if (chkBarcodeBeforeStart.Checked == true) { sf.bBarcodeBeforeStart = true; sf.bBarCodeEn = true; cBar.SetbarcodeFlag(true); }
            //      if (chkBarcodeAfterFinish.Checked == true) { sf.bBarcodeAfterFinish = true; sf.bBarCodeEn = true; cBar.SetbarcodeFlag(true); }

            //    sf.NGRelease = 0; sf.Sequence = 0;
            //     if (chkNGRelease.Checked == true) sf.NGRelease = 1;
            //     if (chkSequence.Checked == true) sf.Sequence = 1;


            //    if (chkuseHV32.Checked == true) sf.useHV32 = true;
            //else sf.useHV32 = false;

            //      sf.HV32StepOutCount = (int)UDHV32StepOut.Value;


            ////////////
            ///Barcode set
            ////////////////
            sf.bBarCodeEn = false; sf.bBarCodeMatchSet = false;
            sf.strBarcodeMatchCharacter = txtBarcodeMatchCharacter.Text.Trim();

            if (chkModeBarCode.Checked == true)
            {
                sf.bBarCodeEn = true;
                if (chkBarCodeNameContains.Checked == true) { sf.bBarCodeMatchSet = true; }// sf.Sp1 = 1; }
            }
            else
            {
                //       ChkBarCodeNameContains.Checked = false;
                sf.bBarCodeEn = false;
                sf.bBarCodeMatchSet = false;
                //  sf.Sp1 = 0;
            }
            sf.strProuductPicture = txtPartPicPath.Text;
            //   sf.modeTest1 = 0;    // 2026,1,8

        }

        void ParameterLoad()
        {
            try
            {
                sf.countPass = 0;
                sf.countTotal = 0;
                sf.countFail = 0;
                txtTCount.Text = "0";
                txtPCount.Text = "0";
                txtFCount.Text = "0";
                //   txtNote.Text = sf.note;
                //     txtAllCount.Text = hData.cumulativeQty.ToString();
                txtPartName.Text = sf.PartName;
                txtPartNumber.Text = sf.PartNumber;
                txtPoints.Text = sf.Point.ToString();
                txtLines.Text = sf.Lines.ToString();

                /////////////////////////////////////////////////////////////////////////////////////////
                rdStartModeAuto.Checked = (sf.modeStart & 0x01) == 0;       // bit 0 == 0   auto mode
                rdStartModeManual.Checked = (sf.modeStart & 0x01) == 1;     // bit 0 == 1   manual mode

                rdOKWait.Checked = (sf.modeStart & 0x02) != 0;              // bit 2 == 0   OK wait
                rdNGStopCancelReq.Checked = (sf.modeStart & 0x04) != 0;     // bit 4 == 0  NG  stop  cancel request
                rdNGStopCancelAuto.Checked = (sf.modeStart & 0x08) != 0;    // bit 4 == 0  NG  stop  auto cancel

                rdTestModeOnceFree.Checked = (sf.modeTest1 & 0x01) == 0;    // bit 0 == 0   한번 conrtact 확인되면 Free
                rdTestModeCycle.Checked = (sf.modeTest1 & 0x01) != 0;       // bit 0 == 1   Cycle 만큼 유지
                chktwice.Checked = (sf.modeTest1 & 0x02) != 0;              // bit 1 == 1   2회 test
                chkMiswire.Checked = (sf.modeTest1 & 0x04) != 0;            // bit 2 == 1   Miswire check
                chkViewWireOhm.Checked = (sf.modeTest1 & 0x08) != 0;        // bit 3 == 1   Wire conductor ohm 표시
                chkNGRelease.Checked = (sf.modeTest1 & 0x10) != 0;          // bit 4 == 1   불량시 SW 입력으로 NG release
                chkSequence.Checked = (sf.modeTest1 & 0x20) != 0;           // bit 5 == 1   접촉 순서 표시

                nuTestCycle.Value = sf.conCycle;                            // test mode cycle 수 설정값

                chkModeBarCode.Checked = (sf.modeBarcode & 0x01) != 0;
                ///////////////////////////////////////////////////

                txtThrohm.Text = sf.threshold.ToString();
                txtConductorLo.Text = sf.condLo.ToString();
                txtConductorHi.Text = sf.condHi.ToString();

                if (sf.MaxCard > 0) nuCards.Value = (byte)(sf.MaxCard);   //   cmbCards.SelectedIndex = (byte)hData.MaxCard;
                else txtMsg.Text = "Error - Maxcard is 0";

                //    if (sf.orderlist.Count > 0) cmbOrder0.SelectedIndex = sf.orderlist[0].tstorder;
                //    if (sf.orderlist.Count > 1) cmbOrder1.SelectedIndex = sf.orderlist[1].tstorder;
                //     if (sf.orderlist.Count > 2) cmbOrder2.SelectedIndex = sf.orderlist[2].tstorder;
                //     if (sf.orderlist.Count > 3) cmbOrder3.SelectedIndex = sf.orderlist[3].tstorder;
                //     if (sf.orderlist.Count > 4) cmbOrder4.SelectedIndex = sf.orderlist[4].tstorder;
                //     if (sf.orderlist.Count > 5) cmbOrder5.SelectedIndex = sf.orderlist[5].tstorder;

                if ((sf.NumWireStart < nuNoWAutoStart.Minimum) || (sf.NumWireStart > nuNoWAutoStart.Maximum)) sf.NumWireStart = 1;
                nuNoWAutoStart.Value = sf.NumWireStart;
                nuTimerCr.Value = sf.timerCr;
                nuTimerDelayStart.Value = sf.timerDlyStart;
                nuTimerFinishDelay.Value = sf.timerFinishDelay;

                if (sf.bBarcodeBeforeStart == true) { rdBarcodeBeforeStart.Checked = true; } //cBar.SetbarcodeFlag(true); }
                if (sf.bBarcodeAfterFinish == true) { rdBarcodeAfterFinish.Checked = true; }//cBar.SetbarcodeFlag(true); }

                if (sf.strBarcodeMatchCharacter != null)
                    txtBarcodeMatchCharacter.Text = sf.strBarcodeMatchCharacter;



                if (sf.strProuductPicture != null)
                {
                    if (File.Exists(sf.strProuductPicture))
                        picProduct.Load(sf.strProuductPicture);

                    txtPartPicPath.Text = sf.strProuductPicture.Trim();
                }

                sf.Lines = (ushort)sf.wlist.Count;
                txtLines.Text = sf.Lines.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Parameter Load Error: " + ex.Message);
                LoggerSelf.Warn("Parameter Load Error: " + ex.Message);
                spacerLabel2.Text = "Parameter Load Error";
            }


        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            if ((chkModeBarCode.Checked == true) || (chkOpenwithbarcode.Checked == true))
            {
                //  if (bEnableBarceFocus == true)
                {
                    txtBarcodeInput.Focus();
                    this.ActiveControl = txtBarcodeInput;
                }
            }
        }

        private void txtBarcodeInput_Leave(object sender, EventArgs e)
        {
            if ((chkModeBarCode.Checked == true) || (chkOpenwithbarcode.Checked == true))
            {
                txtBarcodeInput.Focus();
                this.ActiveControl = txtBarcodeInput;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (firmwareUpdateOpen) { e.Cancel = true; return; }
            comm.Stop();
            insertWatcher?.Stop();
            insertWatcher?.Dispose();
            removeWatcher?.Stop();
            removeWatcher?.Dispose();
            //     base.OnFormClosing(e);
            MainFormClosingToDo();
            Environment.Exit(Environment.ExitCode);
            System.Windows.Forms.Application.Exit();
        }

        private void MainFormClosingToDo()
        {
            try
            {
                IniSave();
            }
            catch (Exception ex)
            {
                MessageBox.Show("INI Save Error: " + ex.Message);
                AppendTextSafe("\r\n" + ex.Message);
                spacerLabel2.Text = "INI Save Error";
            }

        }

        private void LoadIni()
        {
            string systemDrive = Path.GetPathRoot(Environment.SystemDirectory);
            string basePath = Path.Combine(systemDrive, "PinToPIn", "HT300NX");
            string _filePath = Path.Combine(basePath, "HT300NX.ini");
            try
            {
                if (File.Exists(_filePath))
                {
                    // JSON 파일에서 역직렬화
                    string jsonString = File.ReadAllText(_filePath);
                    sINI = JsonConvert.DeserializeObject<INIFile>(jsonString);

                    cmbLanguge.Text = sINI.Lang;

                    DateTime dt = sINI.dt;
                    sINI.dt = DateTime.Now;

                    if (dt.Date != sINI.dt.Date)
                    {
                        //      txtLotNumber.Text = "0000";
                    }

                    //   if (sINI.FilenameLast != null)
                    //      FileLoad(sINI.FilenameLast, true);

                    txtLines.Text = "0";// hData.Lines.ToString();
                    txtPoints.Text = "0";// Convert.ToString(hData.Point);

                }

            }
            catch (Exception ex)
            {
                txtMsg.AppendText($"\r\nLast file loading error");
                AppendTextSafeDev($"\r\nError loading INI file: {ex.Message}");
                spacerLabel2.Text = "INI Load Error";

            }
        }
        private void IniSave()
        {

            //     sINI.UDBarcodeInputRangeBegin = (int)UDBarcodeInputRangeBegin.Value;
            //     sINI.UDBarcodeInputRangeEnd = (int)UDBarcodeInputRangeEnd.Value;

            //   sINI.WorkerID = txtWorkerID.Text;
            //   sINI.Plant = txtPlant.Text;
            //   sINI.Linenum = txtLinenum.Text;
            //   sINI.LotNumber = txtLotNumber.Text;
            //   sINI.Lang = cmbLanguge.Text;

            //   sINI.CumulativeQty = sf.cumulativeQty;
            if (!string.IsNullOrEmpty(spacerLabel.Text))
                sINI.FilenameLast = spacerLabel.Text;//spacerLabel.Text

            sINI.dt = DateTime.Now;

            string systemDrive = System.IO.Path.GetPathRoot(Environment.SystemDirectory) ?? throw new InvalidOperationException("시스템 드라이브 정보를 가져올 수 없습니다."); ;
            string basePath = System.IO.Path.Combine(systemDrive, "PinToPIn", "HT300NX");
            string _filePath = System.IO.Path.Combine(basePath, "HT300NX.ini");

            string jsonString1 = JsonConvert.SerializeObject(sINI);
            string FileNameJson1 = _filePath;
            File.WriteAllText(FileNameJson1, jsonString1);
        }
        //  Flags sFlag = new Flags();
        private void tmCommTimer_Tick(object sender, EventArgs e)
        {
            if (firmwareUpdateOpen) return;
            UpdateStatus();
            ProcessPackets(null);
            if (sFlag.VersionRflag == true)
            {
                sFlag.VersionRflag = false;
                spacerLabel2.Text = sFlag.VersionRflagStr;
            }
        }

        void UpdateStatus()
        {
            CommStatus newStat = comm.Status;
            if (newStat != status)
            {
                status = newStat;
                string msg;

                switch (status)
                {
                    case CommStatus.Initializing:
                        msg = "Initializing";
                        break;

                    case CommStatus.NoDevice:
                        msg = "No Device found";
                        tssStatusText.BackColor = System.Drawing.Color.Red;
                        break;

                    case CommStatus.NoMRX:
                        msg = "No Connected";
                        tssStatusText.BackColor = System.Drawing.Color.Yellow;
                        break;

                    case CommStatus.Connected:
                        msg = "HT300NX Connected";
                        tssStatusText.BackColor = System.Drawing.Color.Green;
                        break;

                    default:
                        msg = "";
                        break;
                }

                tssStatusText.Text = msg;
            }
        }

        private void ClearScreenIni()
        {
            //   foreach (DataGridViewRow myRow in dataGridView1.Rows)
            {
                try
                {
                    //   myRow.Cells[15].Value = DBNull.Value; //null; // assuming you want to clear the first column
                    //    myRow.Cells[16].Value = DBNull.Value; //null;
                    //     myRow.Cells[15].Style.BackColor = System.Drawing.Color.White;
                    //     myRow.Cells[15].Value = string.Empty;
                    ///     myRow.Cells[16].Value = "";
                }
                catch (Exception ex)
                {
                    txtMsg.AppendText(ex.Message);
                }
            }

            //  string path = Application.StartupPath + @"\stepnumber1.jpg";
            //  picStep.Load(path); //               picStep.Load(@"C:\PinToPIn\HT300NX\Data\stepnumber1.jpg");
            //  picStep.SizeMode = PictureBoxSizeMode.StretchImage;
            if (picProduct.Image != null)
            {
                picProduct.Image.Dispose();
                picProduct.Image = null;
            }
        }

        private bool isBeatBrdOkMrx()
        {
            if (sFlag.BeatBrdOkMrx == false)
            {
                //   MessageBox.Show("Tester No response ");

            }
            return true;
            //  return sFlag.BeatBrdOkMrx;
        }

        private void txtPartName_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Keys mods = System.Windows.Forms.Control.ModifierKeys;
            bool ctrlAltShift =
                (mods & Keys.Control) == Keys.Control &&
                (mods & Keys.Alt) == Keys.Alt &&
                (mods & Keys.Shift) == Keys.Shift;

            if (!ctrlAltShift) return;
            ProcDev();
        }

        private void chkResultView_CheckedChanged(object sender, EventArgs e)
        {
            if (!chkResultView.Checked) 
            {
         //       olv.Columns[5].Width = 0;
         //       olv.RebuildColumns();
            }
            else
            {
           //     olv.Columns[5].Width = 100;
           //     olv.RebuildColumns();
            }
        }
    }
}
