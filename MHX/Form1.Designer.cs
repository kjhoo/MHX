namespace MHX
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            toolStrip1 = new ToolStrip();
            splitterTop = new Splitter();
            stMainStatus = new StatusStrip();
            splitterBottom = new Splitter();
            splitContainerAA = new SplitContainer();
            textBox5 = new TextBox();
            txtAllCount = new TextBox();
            textBox16 = new TextBox();
            textBox13 = new TextBox();
            textBox14 = new TextBox();
            textBox8 = new TextBox();
            lblLines = new TextBox();
            lblPartNumber = new TextBox();
            lblPartName = new TextBox();
            groupBox2 = new GroupBox();
            nuCards = new NumericUpDown();
            txtFCount = new TextBox();
            txtPCount = new TextBox();
            txtTCount = new TextBox();
            txtPoints = new TextBox();
            txtLines = new TextBox();
            txtPartNumber = new TextBox();
            txtPartName = new TextBox();
            groupBox1 = new GroupBox();
            txtBarcodeInput = new TextBox();
            chkOpenwithbarcode = new CheckBox();
            chkBarCodeNameContains = new CheckBox();
            chkModeBarCode = new CheckBox();
            grpComPort = new GroupBox();
            cmbSerialPortHV = new ComboBox();
            cmbSerialPort = new ComboBox();
            btnSerialOpen = new Button();
            picProduct = new PictureBox();
            splitComponent = new SplitContainer();
            grpSetting = new GroupBox();
            groupBox4 = new GroupBox();
            chkuseHV32 = new CheckBox();
            chkSequence = new CheckBox();
            grpBarcode = new GroupBox();
            label7 = new Label();
            label6 = new Label();
            rdBarcodeAfterFinish = new RadioButton();
            rdBarcodeBeforeStart = new RadioButton();
            txtBarcodeMatchCharacter = new TextBox();
            textBox11 = new TextBox();
            grpFileSetting = new GroupBox();
            picProductPicturePath = new PictureBox();
            txtPartPicPath = new TextBox();
            textBox10 = new TextBox();
            grpResistorSetting = new GroupBox();
            label5 = new Label();
            txtConductorHi = new TextBox();
            textBox9 = new TextBox();
            label4 = new Label();
            textBox7 = new TextBox();
            txtConductorLo = new TextBox();
            grpWireSetting = new GroupBox();
            label3 = new Label();
            txtThrohm = new TextBox();
            textBox4 = new TextBox();
            grpTestMode = new GroupBox();
            chkNGRelease = new CheckBox();
            label2 = new Label();
            rdTestModeCycle = new RadioButton();
            chkViewWireOhm = new CheckBox();
            label1 = new Label();
            rdTestModeOnceFree = new RadioButton();
            nuNoWAutoStart = new NumericUpDown();
            chkMiswire = new CheckBox();
            chktwice = new CheckBox();
            nuTestCycle = new NumericUpDown();
            grpTimer = new GroupBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            nuTimerCr = new NumericUpDown();
            nuTimerFinishDelay = new NumericUpDown();
            nuTimerDelayStart = new NumericUpDown();
            grpStartMode = new GroupBox();
            groupBox3 = new GroupBox();
            rdNGStopCancelAuto = new RadioButton();
            rdNGStopCancelReq = new RadioButton();
            rdOKWait = new RadioButton();
            rdStartModeManual = new RadioButton();
            rdStartModeAuto = new RadioButton();
            tmCommTimer = new System.Windows.Forms.Timer(components);
            chkResultView = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)splitContainerAA).BeginInit();
            splitContainerAA.Panel1.SuspendLayout();
            splitContainerAA.Panel2.SuspendLayout();
            splitContainerAA.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nuCards).BeginInit();
            groupBox1.SuspendLayout();
            grpComPort.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProduct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitComponent).BeginInit();
            splitComponent.Panel1.SuspendLayout();
            splitComponent.SuspendLayout();
            grpSetting.SuspendLayout();
            grpBarcode.SuspendLayout();
            grpFileSetting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProductPicturePath).BeginInit();
            grpResistorSetting.SuspendLayout();
            grpWireSetting.SuspendLayout();
            grpTestMode.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nuNoWAutoStart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nuTestCycle).BeginInit();
            grpTimer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nuTimerCr).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nuTimerFinishDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nuTimerDelayStart).BeginInit();
            grpStartMode.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1667, 25);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // splitterTop
            // 
            splitterTop.Dock = DockStyle.Top;
            splitterTop.Location = new Point(0, 25);
            splitterTop.Name = "splitterTop";
            splitterTop.Size = new Size(1667, 5);
            splitterTop.TabIndex = 2;
            splitterTop.TabStop = false;
            // 
            // stMainStatus
            // 
            stMainStatus.Location = new Point(0, 829);
            stMainStatus.Name = "stMainStatus";
            stMainStatus.Size = new Size(1667, 22);
            stMainStatus.TabIndex = 3;
            stMainStatus.Text = "statusStrip1";
            // 
            // splitterBottom
            // 
            splitterBottom.Dock = DockStyle.Bottom;
            splitterBottom.Location = new Point(0, 826);
            splitterBottom.Name = "splitterBottom";
            splitterBottom.Size = new Size(1667, 3);
            splitterBottom.TabIndex = 4;
            splitterBottom.TabStop = false;
            // 
            // splitContainerAA
            // 
            splitContainerAA.Dock = DockStyle.Fill;
            splitContainerAA.Location = new Point(0, 30);
            splitContainerAA.Name = "splitContainerAA";
            // 
            // splitContainerAA.Panel1
            // 
            splitContainerAA.Panel1.Controls.Add(textBox5);
            splitContainerAA.Panel1.Controls.Add(txtAllCount);
            splitContainerAA.Panel1.Controls.Add(textBox16);
            splitContainerAA.Panel1.Controls.Add(textBox13);
            splitContainerAA.Panel1.Controls.Add(textBox14);
            splitContainerAA.Panel1.Controls.Add(textBox8);
            splitContainerAA.Panel1.Controls.Add(lblLines);
            splitContainerAA.Panel1.Controls.Add(lblPartNumber);
            splitContainerAA.Panel1.Controls.Add(lblPartName);
            splitContainerAA.Panel1.Controls.Add(groupBox2);
            splitContainerAA.Panel1.Controls.Add(txtFCount);
            splitContainerAA.Panel1.Controls.Add(txtPCount);
            splitContainerAA.Panel1.Controls.Add(txtTCount);
            splitContainerAA.Panel1.Controls.Add(txtPoints);
            splitContainerAA.Panel1.Controls.Add(txtLines);
            splitContainerAA.Panel1.Controls.Add(txtPartNumber);
            splitContainerAA.Panel1.Controls.Add(txtPartName);
            splitContainerAA.Panel1.Controls.Add(groupBox1);
            splitContainerAA.Panel1.Controls.Add(grpComPort);
            splitContainerAA.Panel1.Controls.Add(picProduct);
            // 
            // splitContainerAA.Panel2
            // 
            splitContainerAA.Panel2.Controls.Add(splitComponent);
            splitContainerAA.Size = new Size(1667, 796);
            splitContainerAA.SplitterDistance = 295;
            splitContainerAA.TabIndex = 5;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(12, 181);
            textBox5.Name = "textBox5";
            textBox5.ReadOnly = true;
            textBox5.Size = new Size(107, 23);
            textBox5.TabIndex = 32;
            textBox5.Text = "Cumulative Qty";
            // 
            // txtAllCount
            // 
            txtAllCount.Location = new Point(149, 181);
            txtAllCount.Name = "txtAllCount";
            txtAllCount.Size = new Size(133, 23);
            txtAllCount.TabIndex = 31;
            // 
            // textBox16
            // 
            textBox16.Location = new Point(12, 152);
            textBox16.Name = "textBox16";
            textBox16.ReadOnly = true;
            textBox16.Size = new Size(107, 23);
            textBox16.TabIndex = 30;
            textBox16.Text = "FCount";
            // 
            // textBox13
            // 
            textBox13.Location = new Point(12, 123);
            textBox13.Name = "textBox13";
            textBox13.ReadOnly = true;
            textBox13.Size = new Size(107, 23);
            textBox13.TabIndex = 29;
            textBox13.Text = "PCount";
            // 
            // textBox14
            // 
            textBox14.Location = new Point(12, 210);
            textBox14.Name = "textBox14";
            textBox14.ReadOnly = true;
            textBox14.Size = new Size(107, 23);
            textBox14.TabIndex = 28;
            textBox14.Text = "TCount";
            textBox14.Visible = false;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(12, 101);
            textBox8.Name = "textBox8";
            textBox8.ReadOnly = true;
            textBox8.Size = new Size(107, 23);
            textBox8.TabIndex = 27;
            textBox8.Text = "Points";
            // 
            // lblLines
            // 
            lblLines.Location = new Point(12, 72);
            lblLines.Name = "lblLines";
            lblLines.ReadOnly = true;
            lblLines.Size = new Size(107, 23);
            lblLines.TabIndex = 26;
            lblLines.Text = "Lines";
            // 
            // lblPartNumber
            // 
            lblPartNumber.Location = new Point(12, 46);
            lblPartNumber.Name = "lblPartNumber";
            lblPartNumber.ReadOnly = true;
            lblPartNumber.Size = new Size(107, 23);
            lblPartNumber.TabIndex = 25;
            lblPartNumber.Text = "PartNumber";
            // 
            // lblPartName
            // 
            lblPartName.Location = new Point(12, 20);
            lblPartName.Name = "lblPartName";
            lblPartName.ReadOnly = true;
            lblPartName.Size = new Size(107, 23);
            lblPartName.TabIndex = 24;
            lblPartName.Text = "PartName";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(nuCards);
            groupBox2.Location = new Point(12, 433);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(145, 54);
            groupBox2.TabIndex = 12;
            groupBox2.TabStop = false;
            groupBox2.Text = "Cards";
            // 
            // nuCards
            // 
            nuCards.Location = new Point(14, 22);
            nuCards.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nuCards.Name = "nuCards";
            nuCards.Size = new Size(93, 23);
            nuCards.TabIndex = 11;
            nuCards.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txtFCount
            // 
            txtFCount.Location = new Point(149, 152);
            txtFCount.Name = "txtFCount";
            txtFCount.Size = new Size(133, 23);
            txtFCount.TabIndex = 23;
            // 
            // txtPCount
            // 
            txtPCount.Location = new Point(149, 123);
            txtPCount.Name = "txtPCount";
            txtPCount.Size = new Size(133, 23);
            txtPCount.TabIndex = 22;
            // 
            // txtTCount
            // 
            txtTCount.Location = new Point(149, 210);
            txtTCount.Name = "txtTCount";
            txtTCount.Size = new Size(133, 23);
            txtTCount.TabIndex = 21;
            txtTCount.Visible = false;
            // 
            // txtPoints
            // 
            txtPoints.Location = new Point(149, 101);
            txtPoints.Name = "txtPoints";
            txtPoints.Size = new Size(133, 23);
            txtPoints.TabIndex = 20;
            // 
            // txtLines
            // 
            txtLines.Location = new Point(149, 72);
            txtLines.Name = "txtLines";
            txtLines.Size = new Size(133, 23);
            txtLines.TabIndex = 19;
            // 
            // txtPartNumber
            // 
            txtPartNumber.Location = new Point(149, 46);
            txtPartNumber.Name = "txtPartNumber";
            txtPartNumber.Size = new Size(133, 23);
            txtPartNumber.TabIndex = 18;
            // 
            // txtPartName
            // 
            txtPartName.AcceptsReturn = true;
            txtPartName.Location = new Point(149, 20);
            txtPartName.Name = "txtPartName";
            txtPartName.Size = new Size(133, 23);
            txtPartName.TabIndex = 17;
            txtPartName.MouseDoubleClick += txtPartName_MouseDoubleClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtBarcodeInput);
            groupBox1.Controls.Add(chkOpenwithbarcode);
            groupBox1.Controls.Add(chkBarCodeNameContains);
            groupBox1.Controls.Add(chkModeBarCode);
            groupBox1.Location = new Point(12, 317);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(270, 110);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "BarCode";
            // 
            // txtBarcodeInput
            // 
            txtBarcodeInput.Location = new Point(14, 72);
            txtBarcodeInput.Name = "txtBarcodeInput";
            txtBarcodeInput.Size = new Size(235, 23);
            txtBarcodeInput.TabIndex = 3;
            txtBarcodeInput.Leave += txtBarcodeInput_Leave;
            // 
            // chkOpenwithbarcode
            // 
            chkOpenwithbarcode.AutoSize = true;
            chkOpenwithbarcode.Location = new Point(14, 47);
            chkOpenwithbarcode.Name = "chkOpenwithbarcode";
            chkOpenwithbarcode.Size = new Size(149, 19);
            chkOpenwithbarcode.TabIndex = 2;
            chkOpenwithbarcode.Text = "Open file with barcode";
            chkOpenwithbarcode.UseVisualStyleBackColor = true;
            // 
            // chkBarCodeNameContains
            // 
            chkBarCodeNameContains.AutoSize = true;
            chkBarCodeNameContains.Location = new Point(154, 29);
            chkBarCodeNameContains.Name = "chkBarCodeNameContains";
            chkBarCodeNameContains.Size = new Size(95, 19);
            chkBarCodeNameContains.TabIndex = 1;
            chkBarCodeNameContains.Text = "Name Check";
            chkBarCodeNameContains.UseVisualStyleBackColor = true;
            chkBarCodeNameContains.Visible = false;
            // 
            // chkModeBarCode
            // 
            chkModeBarCode.AutoSize = true;
            chkModeBarCode.Location = new Point(14, 29);
            chkModeBarCode.Name = "chkModeBarCode";
            chkModeBarCode.Size = new Size(71, 19);
            chkModeBarCode.TabIndex = 0;
            chkModeBarCode.Text = "BarCode";
            chkModeBarCode.UseVisualStyleBackColor = true;
            // 
            // grpComPort
            // 
            grpComPort.Controls.Add(cmbSerialPortHV);
            grpComPort.Controls.Add(cmbSerialPort);
            grpComPort.Controls.Add(btnSerialOpen);
            grpComPort.Location = new Point(3, 493);
            grpComPort.Name = "grpComPort";
            grpComPort.Size = new Size(289, 81);
            grpComPort.TabIndex = 1;
            grpComPort.TabStop = false;
            grpComPort.Text = "Com Port";
            // 
            // cmbSerialPortHV
            // 
            cmbSerialPortHV.FormattingEnabled = true;
            cmbSerialPortHV.Location = new Point(137, 51);
            cmbSerialPortHV.Name = "cmbSerialPortHV";
            cmbSerialPortHV.Size = new Size(121, 23);
            cmbSerialPortHV.TabIndex = 3;
            // 
            // cmbSerialPort
            // 
            cmbSerialPort.FormattingEnabled = true;
            cmbSerialPort.Location = new Point(137, 22);
            cmbSerialPort.Name = "cmbSerialPort";
            cmbSerialPort.Size = new Size(121, 23);
            cmbSerialPort.TabIndex = 1;
            // 
            // btnSerialOpen
            // 
            btnSerialOpen.Location = new Point(23, 22);
            btnSerialOpen.Name = "btnSerialOpen";
            btnSerialOpen.Size = new Size(75, 23);
            btnSerialOpen.TabIndex = 0;
            btnSerialOpen.Text = "Open";
            btnSerialOpen.UseVisualStyleBackColor = true;
            // 
            // picProduct
            // 
            picProduct.Dock = DockStyle.Bottom;
            picProduct.Location = new Point(0, 580);
            picProduct.Name = "picProduct";
            picProduct.Size = new Size(295, 216);
            picProduct.TabIndex = 0;
            picProduct.TabStop = false;
            // 
            // splitComponent
            // 
            splitComponent.Dock = DockStyle.Fill;
            splitComponent.Location = new Point(0, 0);
            splitComponent.Name = "splitComponent";
            // 
            // splitComponent.Panel1
            // 
            splitComponent.Panel1.Controls.Add(grpSetting);
            splitComponent.Size = new Size(1368, 796);
            splitComponent.SplitterDistance = 953;
            splitComponent.TabIndex = 0;
            // 
            // grpSetting
            // 
            grpSetting.Controls.Add(chkResultView);
            grpSetting.Controls.Add(groupBox4);
            grpSetting.Controls.Add(chkuseHV32);
            grpSetting.Controls.Add(chkSequence);
            grpSetting.Controls.Add(grpBarcode);
            grpSetting.Controls.Add(grpFileSetting);
            grpSetting.Controls.Add(grpResistorSetting);
            grpSetting.Controls.Add(grpWireSetting);
            grpSetting.Controls.Add(grpTestMode);
            grpSetting.Controls.Add(grpTimer);
            grpSetting.Controls.Add(grpStartMode);
            grpSetting.Dock = DockStyle.Top;
            grpSetting.Location = new Point(0, 0);
            grpSetting.Name = "grpSetting";
            grpSetting.Size = new Size(953, 796);
            grpSetting.TabIndex = 0;
            grpSetting.TabStop = false;
            // 
            // groupBox4
            // 
            groupBox4.Location = new Point(520, 143);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(393, 222);
            groupBox4.TabIndex = 12;
            groupBox4.TabStop = false;
            groupBox4.Text = "groupBox4";
            // 
            // chkuseHV32
            // 
            chkuseHV32.AutoSize = true;
            chkuseHV32.Location = new Point(533, 569);
            chkuseHV32.Name = "chkuseHV32";
            chkuseHV32.Size = new Size(84, 19);
            chkuseHV32.TabIndex = 11;
            chkuseHV32.Text = "checkBox1";
            chkuseHV32.UseVisualStyleBackColor = true;
            // 
            // chkSequence
            // 
            chkSequence.AutoSize = true;
            chkSequence.Location = new Point(726, 757);
            chkSequence.Name = "chkSequence";
            chkSequence.Size = new Size(200, 19);
            chkSequence.TabIndex = 10;
            chkSequence.Text = "Sequence Test -> 접촉순서 표시";
            chkSequence.UseVisualStyleBackColor = true;
            chkSequence.Visible = false;
            // 
            // grpBarcode
            // 
            grpBarcode.Controls.Add(label7);
            grpBarcode.Controls.Add(label6);
            grpBarcode.Controls.Add(rdBarcodeAfterFinish);
            grpBarcode.Controls.Add(rdBarcodeBeforeStart);
            grpBarcode.Controls.Add(txtBarcodeMatchCharacter);
            grpBarcode.Controls.Add(textBox11);
            grpBarcode.Location = new Point(520, 434);
            grpBarcode.Name = "grpBarcode";
            grpBarcode.Size = new Size(427, 108);
            grpBarcode.TabIndex = 9;
            grpBarcode.TabStop = false;
            grpBarcode.Text = "Barcode";
            grpBarcode.Visible = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(239, 43);
            label7.Name = "label7";
            label7.Size = new Size(102, 15);
            label7.TabIndex = 7;
            label7.Text = "Wait Timer : 5Sec";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(239, 25);
            label6.Name = "label6";
            label6.Size = new Size(102, 15);
            label6.TabIndex = 6;
            label6.Text = "Wait Timer : 5Sec";
            // 
            // rdBarcodeAfterFinish
            // 
            rdBarcodeAfterFinish.AutoSize = true;
            rdBarcodeAfterFinish.Location = new Point(16, 41);
            rdBarcodeAfterFinish.Name = "rdBarcodeAfterFinish";
            rdBarcodeAfterFinish.Size = new Size(196, 19);
            rdBarcodeAfterFinish.TabIndex = 4;
            rdBarcodeAfterFinish.TabStop = true;
            rdBarcodeAfterFinish.Text = "Barcode input after completion.";
            rdBarcodeAfterFinish.UseVisualStyleBackColor = true;
            // 
            // rdBarcodeBeforeStart
            // 
            rdBarcodeBeforeStart.AutoSize = true;
            rdBarcodeBeforeStart.Location = new Point(16, 22);
            rdBarcodeBeforeStart.Name = "rdBarcodeBeforeStart";
            rdBarcodeBeforeStart.Size = new Size(182, 19);
            rdBarcodeBeforeStart.TabIndex = 3;
            rdBarcodeBeforeStart.TabStop = true;
            rdBarcodeBeforeStart.Text = "Barcode input before starting";
            rdBarcodeBeforeStart.UseVisualStyleBackColor = true;
            // 
            // txtBarcodeMatchCharacter
            // 
            txtBarcodeMatchCharacter.Location = new Point(218, 72);
            txtBarcodeMatchCharacter.Name = "txtBarcodeMatchCharacter";
            txtBarcodeMatchCharacter.Size = new Size(188, 23);
            txtBarcodeMatchCharacter.TabIndex = 2;
            // 
            // textBox11
            // 
            textBox11.Location = new Point(16, 72);
            textBox11.Name = "textBox11";
            textBox11.ReadOnly = true;
            textBox11.Size = new Size(196, 23);
            textBox11.TabIndex = 1;
            textBox11.Text = "Barcode character match";
            // 
            // grpFileSetting
            // 
            grpFileSetting.Controls.Add(picProductPicturePath);
            grpFileSetting.Controls.Add(txtPartPicPath);
            grpFileSetting.Controls.Add(textBox10);
            grpFileSetting.Location = new Point(14, 635);
            grpFileSetting.Name = "grpFileSetting";
            grpFileSetting.Size = new Size(912, 100);
            grpFileSetting.TabIndex = 8;
            grpFileSetting.TabStop = false;
            grpFileSetting.Text = "FIle Setting";
            // 
            // picProductPicturePath
            // 
            picProductPicturePath.Location = new Point(826, 22);
            picProductPicturePath.Name = "picProductPicturePath";
            picProductPicturePath.Size = new Size(67, 23);
            picProductPicturePath.TabIndex = 19;
            picProductPicturePath.TabStop = false;
            // 
            // txtPartPicPath
            // 
            txtPartPicPath.Location = new Point(153, 22);
            txtPartPicPath.Name = "txtPartPicPath";
            txtPartPicPath.Size = new Size(654, 23);
            txtPartPicPath.TabIndex = 18;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(33, 22);
            textBox10.Name = "textBox10";
            textBox10.ReadOnly = true;
            textBox10.Size = new Size(114, 23);
            textBox10.TabIndex = 17;
            textBox10.Text = "Part Picture";
            // 
            // grpResistorSetting
            // 
            grpResistorSetting.Controls.Add(label5);
            grpResistorSetting.Controls.Add(txtConductorHi);
            grpResistorSetting.Controls.Add(textBox9);
            grpResistorSetting.Controls.Add(label4);
            grpResistorSetting.Controls.Add(textBox7);
            grpResistorSetting.Controls.Add(txtConductorLo);
            grpResistorSetting.Location = new Point(14, 529);
            grpResistorSetting.Name = "grpResistorSetting";
            grpResistorSetting.Size = new Size(500, 100);
            grpResistorSetting.TabIndex = 7;
            grpResistorSetting.TabStop = false;
            grpResistorSetting.Text = "Resistor (R) Setting";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(259, 63);
            label5.Name = "label5";
            label5.Size = new Size(32, 15);
            label5.TabIndex = 16;
            label5.Text = "ohm";
            // 
            // txtConductorHi
            // 
            txtConductorHi.Location = new Point(153, 60);
            txtConductorHi.Name = "txtConductorHi";
            txtConductorHi.Size = new Size(100, 23);
            txtConductorHi.TabIndex = 15;
            txtConductorHi.Text = "3000";
            // 
            // textBox9
            // 
            textBox9.Location = new Point(33, 60);
            textBox9.Name = "textBox9";
            textBox9.ReadOnly = true;
            textBox9.Size = new Size(114, 23);
            textBox9.TabIndex = 14;
            textBox9.Text = "Conductor Hi";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(259, 34);
            label4.Name = "label4";
            label4.Size = new Size(32, 15);
            label4.TabIndex = 13;
            label4.Text = "ohm";
            // 
            // textBox7
            // 
            textBox7.Location = new Point(33, 31);
            textBox7.Name = "textBox7";
            textBox7.ReadOnly = true;
            textBox7.Size = new Size(114, 23);
            textBox7.TabIndex = 11;
            textBox7.Text = "Conductor Lo";
            // 
            // txtConductorLo
            // 
            txtConductorLo.Location = new Point(153, 31);
            txtConductorLo.Name = "txtConductorLo";
            txtConductorLo.Size = new Size(100, 23);
            txtConductorLo.TabIndex = 12;
            txtConductorLo.Text = "0";
            // 
            // grpWireSetting
            // 
            grpWireSetting.Controls.Add(label3);
            grpWireSetting.Controls.Add(txtThrohm);
            grpWireSetting.Controls.Add(textBox4);
            grpWireSetting.Location = new Point(14, 464);
            grpWireSetting.Name = "grpWireSetting";
            grpWireSetting.Size = new Size(500, 59);
            grpWireSetting.TabIndex = 6;
            grpWireSetting.TabStop = false;
            grpWireSetting.Text = "Wire (R) Setting";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(259, 25);
            label3.Name = "label3";
            label3.Size = new Size(32, 15);
            label3.TabIndex = 10;
            label3.Text = "ohm";
            // 
            // txtThrohm
            // 
            txtThrohm.Location = new Point(153, 22);
            txtThrohm.Name = "txtThrohm";
            txtThrohm.Size = new Size(100, 23);
            txtThrohm.TabIndex = 1;
            txtThrohm.Text = "2000";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(33, 22);
            textBox4.Name = "textBox4";
            textBox4.ReadOnly = true;
            textBox4.Size = new Size(114, 23);
            textBox4.TabIndex = 0;
            textBox4.Text = "Threshold";
            // 
            // grpTestMode
            // 
            grpTestMode.Controls.Add(chkNGRelease);
            grpTestMode.Controls.Add(label2);
            grpTestMode.Controls.Add(rdTestModeCycle);
            grpTestMode.Controls.Add(chkViewWireOhm);
            grpTestMode.Controls.Add(label1);
            grpTestMode.Controls.Add(rdTestModeOnceFree);
            grpTestMode.Controls.Add(nuNoWAutoStart);
            grpTestMode.Controls.Add(chkMiswire);
            grpTestMode.Controls.Add(chktwice);
            grpTestMode.Controls.Add(nuTestCycle);
            grpTestMode.Location = new Point(16, 223);
            grpTestMode.Name = "grpTestMode";
            grpTestMode.Size = new Size(498, 235);
            grpTestMode.TabIndex = 5;
            grpTestMode.TabStop = false;
            grpTestMode.Text = "Test Mode";
            // 
            // chkNGRelease
            // 
            chkNGRelease.AutoSize = true;
            chkNGRelease.Location = new Point(20, 149);
            chkNGRelease.Name = "chkNGRelease";
            chkNGRelease.Size = new Size(218, 19);
            chkNGRelease.TabIndex = 12;
            chkNGRelease.Text = "Fail Release -> 불량발생시 SW 입력";
            chkNGRelease.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(419, 83);
            label2.Name = "label2";
            label2.Size = new Size(41, 15);
            label2.TabIndex = 9;
            label2.Text = "Cycles";
            // 
            // rdTestModeCycle
            // 
            rdTestModeCycle.AutoSize = true;
            rdTestModeCycle.Location = new Point(20, 56);
            rdTestModeCycle.Name = "rdTestModeCycle";
            rdTestModeCycle.Size = new Size(409, 19);
            rdTestModeCycle.TabIndex = 8;
            rdTestModeCycle.TabStop = true;
            rdTestModeCycle.Text = "All connection need to stay connected for->설정 사이클만큼 연결 유지";
            rdTestModeCycle.UseVisualStyleBackColor = true;
            // 
            // chkViewWireOhm
            // 
            chkViewWireOhm.AutoSize = true;
            chkViewWireOhm.Location = new Point(20, 131);
            chkViewWireOhm.Name = "chkViewWireOhm";
            chkViewWireOhm.Size = new Size(111, 19);
            chkViewWireOhm.TabIndex = 6;
            chkViewWireOhm.Tag = "";
            chkViewWireOhm.Text = "View Wire Ohm";
            chkViewWireOhm.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(91, 195);
            label1.Name = "label1";
            label1.Size = new Size(139, 15);
            label1.TabIndex = 4;
            label1.Text = "number of starting wires";
            // 
            // rdTestModeOnceFree
            // 
            rdTestModeOnceFree.AutoSize = true;
            rdTestModeOnceFree.Location = new Point(20, 34);
            rdTestModeOnceFree.Name = "rdTestModeOnceFree";
            rdTestModeOnceFree.Size = new Size(438, 19);
            rdTestModeOnceFree.TabIndex = 7;
            rdTestModeOnceFree.TabStop = true;
            rdTestModeOnceFree.Text = "Each connection only nedds to be made once -> 연결이 유지되지 않아도 됨";
            rdTestModeOnceFree.UseVisualStyleBackColor = true;
            // 
            // nuNoWAutoStart
            // 
            nuNoWAutoStart.Location = new Point(21, 193);
            nuNoWAutoStart.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            nuNoWAutoStart.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nuNoWAutoStart.Name = "nuNoWAutoStart";
            nuNoWAutoStart.Size = new Size(64, 23);
            nuNoWAutoStart.TabIndex = 3;
            nuNoWAutoStart.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // chkMiswire
            // 
            chkMiswire.AutoSize = true;
            chkMiswire.Location = new Point(20, 108);
            chkMiswire.Name = "chkMiswire";
            chkMiswire.Size = new Size(258, 19);
            chkMiswire.TabIndex = 5;
            chkMiswire.Tag = "";
            chkMiswire.Text = "MisWire All Pin : Net list에 없는 Pin도 검사";
            chkMiswire.UseVisualStyleBackColor = true;
            // 
            // chktwice
            // 
            chktwice.AutoSize = true;
            chktwice.Location = new Point(20, 166);
            chktwice.Name = "chktwice";
            chktwice.Size = new Size(218, 19);
            chktwice.TabIndex = 2;
            chktwice.Tag = "Twice Test";
            chktwice.Text = "Twice Test : RUN->패스->다시 RUN";
            chktwice.UseVisualStyleBackColor = true;
            // 
            // nuTestCycle
            // 
            nuTestCycle.Location = new Point(349, 81);
            nuTestCycle.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nuTestCycle.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nuTestCycle.Name = "nuTestCycle";
            nuTestCycle.Size = new Size(64, 23);
            nuTestCycle.TabIndex = 3;
            nuTestCycle.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // grpTimer
            // 
            grpTimer.Controls.Add(textBox3);
            grpTimer.Controls.Add(textBox2);
            grpTimer.Controls.Add(textBox1);
            grpTimer.Controls.Add(nuTimerCr);
            grpTimer.Controls.Add(nuTimerFinishDelay);
            grpTimer.Controls.Add(nuTimerDelayStart);
            grpTimer.Location = new Point(520, 22);
            grpTimer.Name = "grpTimer";
            grpTimer.Size = new Size(393, 115);
            grpTimer.TabIndex = 3;
            grpTimer.TabStop = false;
            grpTimer.Text = "Timer";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(16, 80);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(177, 23);
            textBox3.TabIndex = 8;
            textBox3.Text = "Circuit Delay Timer";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(16, 53);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(177, 23);
            textBox2.TabIndex = 7;
            textBox2.Text = "Finish Delay Timer";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(16, 24);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(177, 23);
            textBox1.TabIndex = 6;
            textBox1.Text = "Start Delay Timer";
            // 
            // nuTimerCr
            // 
            nuTimerCr.Location = new Point(199, 80);
            nuTimerCr.Name = "nuTimerCr";
            nuTimerCr.Size = new Size(77, 23);
            nuTimerCr.TabIndex = 5;
            // 
            // nuTimerFinishDelay
            // 
            nuTimerFinishDelay.Location = new Point(199, 52);
            nuTimerFinishDelay.Name = "nuTimerFinishDelay";
            nuTimerFinishDelay.Size = new Size(77, 23);
            nuTimerFinishDelay.TabIndex = 4;
            // 
            // nuTimerDelayStart
            // 
            nuTimerDelayStart.Location = new Point(199, 24);
            nuTimerDelayStart.Name = "nuTimerDelayStart";
            nuTimerDelayStart.Size = new Size(77, 23);
            nuTimerDelayStart.TabIndex = 3;
            // 
            // grpStartMode
            // 
            grpStartMode.Controls.Add(groupBox3);
            grpStartMode.Controls.Add(rdStartModeManual);
            grpStartMode.Controls.Add(rdStartModeAuto);
            grpStartMode.Location = new Point(16, 22);
            grpStartMode.Name = "grpStartMode";
            grpStartMode.Size = new Size(498, 195);
            grpStartMode.TabIndex = 0;
            grpStartMode.TabStop = false;
            grpStartMode.Text = "Start Select";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(rdNGStopCancelAuto);
            groupBox3.Controls.Add(rdNGStopCancelReq);
            groupBox3.Controls.Add(rdOKWait);
            groupBox3.Location = new Point(17, 82);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(412, 100);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            groupBox3.Text = "Mode Select";
            // 
            // rdNGStopCancelAuto
            // 
            rdNGStopCancelAuto.AutoSize = true;
            rdNGStopCancelAuto.Location = new Point(19, 68);
            rdNGStopCancelAuto.Name = "rdNGStopCancelAuto";
            rdNGStopCancelAuto.Size = new Size(145, 19);
            rdNGStopCancelAuto.TabIndex = 2;
            rdNGStopCancelAuto.TabStop = true;
            rdNGStopCancelAuto.Text = "NG Stop(Auto Cancel)";
            rdNGStopCancelAuto.UseVisualStyleBackColor = true;
            // 
            // rdNGStopCancelReq
            // 
            rdNGStopCancelReq.AutoSize = true;
            rdNGStopCancelReq.Location = new Point(19, 43);
            rdNGStopCancelReq.Name = "rdNGStopCancelReq";
            rdNGStopCancelReq.Size = new Size(190, 19);
            rdNGStopCancelReq.TabIndex = 1;
            rdNGStopCancelReq.TabStop = true;
            rdNGStopCancelReq.Text = "NG Stop(Cancelation required)";
            rdNGStopCancelReq.UseVisualStyleBackColor = true;
            // 
            // rdOKWait
            // 
            rdOKWait.AutoSize = true;
            rdOKWait.Location = new Point(19, 22);
            rdOKWait.Name = "rdOKWait";
            rdOKWait.Size = new Size(69, 19);
            rdOKWait.TabIndex = 0;
            rdOKWait.TabStop = true;
            rdOKWait.Text = "OK Wait";
            rdOKWait.UseVisualStyleBackColor = true;
            // 
            // rdStartModeManual
            // 
            rdStartModeManual.AutoSize = true;
            rdStartModeManual.Location = new Point(21, 44);
            rdStartModeManual.Name = "rdStartModeManual";
            rdStartModeManual.Size = new Size(341, 19);
            rdStartModeManual.TabIndex = 6;
            rdStartModeManual.TabStop = true;
            rdStartModeManual.Text = "Switch Start :  Start is button of a Pc switch or foot switch";
            rdStartModeManual.UseVisualStyleBackColor = true;
            // 
            // rdStartModeAuto
            // 
            rdStartModeAuto.AutoSize = true;
            rdStartModeAuto.Location = new Point(20, 22);
            rdStartModeAuto.Name = "rdStartModeAuto";
            rdStartModeAuto.Size = new Size(304, 19);
            rdStartModeAuto.TabIndex = 5;
            rdStartModeAuto.TabStop = true;
            rdStartModeAuto.Text = "Auto Start : Auto by insert Cable in fixture and start";
            rdStartModeAuto.UseVisualStyleBackColor = true;
            // 
            // tmCommTimer
            // 
            tmCommTimer.Enabled = true;
            tmCommTimer.Interval = 50;
            tmCommTimer.Tick += tmCommTimer_Tick;
            // 
            // chkResultView
            // 
            chkResultView.AutoSize = true;
            chkResultView.Location = new Point(533, 594);
            chkResultView.Name = "chkResultView";
            chkResultView.Size = new Size(84, 19);
            chkResultView.TabIndex = 13;
            chkResultView.Text = "checkBox1";
            chkResultView.UseVisualStyleBackColor = true;
            chkResultView.CheckedChanged += chkResultView_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1667, 851);
            Controls.Add(splitContainerAA);
            Controls.Add(splitterBottom);
            Controls.Add(stMainStatus);
            Controls.Add(splitterTop);
            Controls.Add(toolStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = " ";
            Activated += Form1_Activated;
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            splitContainerAA.Panel1.ResumeLayout(false);
            splitContainerAA.Panel1.PerformLayout();
            splitContainerAA.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerAA).EndInit();
            splitContainerAA.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nuCards).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            grpComPort.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picProduct).EndInit();
            splitComponent.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitComponent).EndInit();
            splitComponent.ResumeLayout(false);
            grpSetting.ResumeLayout(false);
            grpSetting.PerformLayout();
            grpBarcode.ResumeLayout(false);
            grpBarcode.PerformLayout();
            grpFileSetting.ResumeLayout(false);
            grpFileSetting.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picProductPicturePath).EndInit();
            grpResistorSetting.ResumeLayout(false);
            grpResistorSetting.PerformLayout();
            grpWireSetting.ResumeLayout(false);
            grpWireSetting.PerformLayout();
            grpTestMode.ResumeLayout(false);
            grpTestMode.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nuNoWAutoStart).EndInit();
            ((System.ComponentModel.ISupportInitialize)nuTestCycle).EndInit();
            grpTimer.ResumeLayout(false);
            grpTimer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nuTimerCr).EndInit();
            ((System.ComponentModel.ISupportInitialize)nuTimerFinishDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)nuTimerDelayStart).EndInit();
            grpStartMode.ResumeLayout(false);
            grpStartMode.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ToolStrip toolStrip1;
        private Splitter splitterTop;
        private StatusStrip stMainStatus;
        private Splitter splitterBottom;
        private SplitContainer splitContainerAA;
        private SplitContainer splitComponent;
        private GroupBox grpSetting;
        private GroupBox grpStartMode;
        private GroupBox grpTimer;
        private CheckBox chktwice;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private NumericUpDown nuTimerCr;
        private NumericUpDown nuTimerFinishDelay;
        private NumericUpDown nuTimerDelayStart;
        private NumericUpDown nuNoWAutoStart;
        private GroupBox grpTestMode;
        private CheckBox chkViewWireOhm;
        private CheckBox chkMiswire;
        private NumericUpDown nuTestCycle;
        private Label label1;
        private CheckedListBox checkedListBox2;
        private CheckedListBox checkedListBox1;
        private RadioButton rdBarcodeAfterFinish;
        private RadioButton rdStartModeAuto;
        private RadioButton rdTestModeCycle;
        private RadioButton rdTestModeOnceFree;
        private GroupBox grpResistorSetting;
        private GroupBox grpWireSetting;
        private Label label3;
        private TextBox txtThrohm;
        private TextBox textBox4;
        private Label label2;
        private Label label5;
        private TextBox txtConductorHi;
        private TextBox textBox9;
        private Label label4;
        private TextBox textBox7;
        private TextBox txtConductorLo;
        private GroupBox grpFileSetting;
        private PictureBox picProductPicturePath;
        private TextBox txtPartPicPath;
        private TextBox textBox10;
        private RadioButton rdStartModeManual;
        private PictureBox picProduct;
        private GroupBox grpComPort;
        private ComboBox cmbSerialPort;
        private Button btnSerialOpen;
        private GroupBox grpBarcode;
        private TextBox textBox11;
        private Label label7;
        private Label label6;
        private RadioButton rdBarcodeBeforeStart;
        private TextBox txtBarcodeMatchCharacter;
        private GroupBox groupBox1;
        private TextBox txtBarcodeInput;
        private CheckBox chkOpenwithbarcode;
        private CheckBox chkBarCodeNameContains;
        private CheckBox chkModeBarCode;
        private CheckBox chkSequence;
        private ComboBox cmbSerialPortHV;
        private NumericUpDown nuCards;
        private TextBox txtFCount;
        private TextBox txtPCount;
        private TextBox txtTCount;
        private TextBox txtPoints;
        private TextBox txtLines;
        private TextBox txtPartNumber;
        private TextBox txtPartName;
        private CheckBox chkNGRelease;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private RadioButton rdNGStopCancelAuto;
        private RadioButton rdNGStopCancelReq;
        private RadioButton rdOKWait;
        private System.Windows.Forms.Timer tmCommTimer;
        private CheckBox chkuseHV32;
        private TextBox textBox16;
        private TextBox textBox13;
        private TextBox textBox8;
        private TextBox lblLines;
        private TextBox lblPartNumber;
        private TextBox lblPartName;
        private TextBox txtAllCount;
        private TextBox textBox5;
        private TextBox textBox14;
        private GroupBox groupBox4;
        private CheckBox chkResultView;
    }
}
