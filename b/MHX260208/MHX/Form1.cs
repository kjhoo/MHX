namespace MHX
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;

    using BrightIdeasSoftware;
    public partial class Form1 : Form
    {
        TextBox txtMsg;//1 = new TextBox();


        ToolStripComboBox cmbComponent1 = new ToolStripComboBox();
        ToolStripButton btnOpenFIle = new ToolStripButton("Open File");
        ToolStripLabel ff = new ToolStripLabel("Component:");
        ToolStripTextBox ggg = new ToolStripTextBox();
        ToolStripSeparator sp = new ToolStripSeparator();

        // 1. PictureBox 인스턴스 생성 및 설정
        PictureBox pb = new PictureBox();

        public Form1()
        {
            InitializeComponent();
            InitUI();
            InitComponentsUI();
            RefreshList();

            cmbComponent1.Items.AddRange(new string[]
{
                "Resistor", "Thermistor", "Diode", "Capacitor", "Custom", "Wire"
});
            cmbComponent1.SelectedIndex = 5;


          //  pb.Size = new Size(50, 20); // ToolStrip 내 적절한 크기 설정
          //  pb.Image = Image.FromFile("image_path.png"); // 이미지 로드


            // 2. ToolStripControlHost로 PictureBox 래핑
            ToolStripControlHost host = new ToolStripControlHost(pb);
            toolStrip1.Items.Add(btnOpenFIle);
            sp.Width = 10;
            toolStrip1.Items.Add(sp);
            // 3. ToolStrip에 추가
            //  toolStrip1.Items.Add(host);
            toolStrip1.Items.Add(cmbComponent1);

            toolStrip1.BackColor = Color.LightBlue;

            btnOpenFIle.Click += BtnOpenFIle_Click;
        }

        private void BtnOpenFIle_Click(object? sender, EventArgs e)
        {

        }

        private void InitUI()
        {
            txtMsg = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Location = new Point(10, 350),
                Size = new Size(400, 150),
                ReadOnly = true
            };


            txtMsg = new TextBox();
            splitComponent.Panel1.Controls.Add(txtMsg);
            txtMsg.ScrollBars = ScrollBars.Vertical;
            txtMsg.Multiline = true;
            txtMsg.Dock = DockStyle.Bottom;
     //       txtMsg.Location = new Point(140, 10);
            txtMsg.Size = new Size(160, 100);



        }
        private void AppendTextSafe(string text)
        {
            if (txtMsg.InvokeRequired)
            {
                // UI 스레드에서 실행되도록 대리자 호출
                txtMsg.Invoke(new Action<string>(AppendTextSafe), text);
            }
            else
            {
                // UI 스레드인 경우 바로 실행
                txtMsg.AppendText(text);
                txtMsg.Focus();
                txtMsg.SelectionStart = txtMsg.Text.Length;
                txtMsg.ScrollToCaret();



                //   txtMsg.Focus(false);
            }
        }

    }
}
