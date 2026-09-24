using System.IO.Ports;

namespace MHX.Firmware;

internal sealed class FirmwareUpdateDialog : Form
{
    private readonly ComboBox ports = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 125 };
    private readonly ComboBox baud = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
    private readonly Button refresh = new() { Text = "포트 새로고침", AutoSize = true };
    private readonly Button browse = new() { Text = "파일 선택...", AutoSize = true };
    private readonly TextBox file = new() { ReadOnly = true, Dock = DockStyle.Fill };
    private readonly TextBox info = new() { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill, WordWrap = true };
    private readonly CheckBox ready = new() { Text = "장치 검사를 중지했으며 업데이트 중 전원과 케이블을 유지하겠습니다.", AutoSize = true };
    private readonly Button start = new() { Text = "장치 확인 / 업데이트", AutoSize = true };
    private readonly Button close = new() { Text = "닫기", AutoSize = true };
    private readonly ProgressBar progress = new() { Dock = DockStyle.Fill };
    private readonly Label status = new() { Text = "펌웨어 파일과 COM 포트를 선택하세요.", Dock = DockStyle.Fill, AutoSize = true };
    private FirmwareImage? selectedImage;
    private bool busy;

    public FirmwareUpdateDialog(string selectedPort)
    {
        Text = "펌웨어 업데이트 — STM32F767";
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(740, 500);
        MinimumSize = new Size(680, 520);
        MaximizeBox = false;
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 8
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Text = "1. 장치 검사를 중지하세요. 이 창이 열린 동안 기존 검사 통신은 중지됩니다.\r\n" +
                "2. 장치를 평소처럼 켜 두세요. PC 명령으로 업데이트 모드에 자동 진입합니다.\r\n" +
                "3. USART1(PA9/PA10)에 연결된 COM 포트와 전체 Flash .bin 파일을 선택하세요.\r\n" +
                "내부 Flash 전체를 지웁니다. 내부 Flash에 별도 저장한 설정도 삭제됩니다.\r\n" +
                "BOOT0 조작 없이 기록·검증 후 자동 재시작합니다. 최초 지원 펌웨어 설치는 ST-LINK가 필요합니다."
        });
        var portRow = new FlowLayoutPanel { Dock = DockStyle.Fill };
        portRow.Controls.AddRange([new Label { Text = "COM", AutoSize = true, Padding = new Padding(0, 7, 0, 0) },
            ports, new Label { Text = "속도 (8E1)", AutoSize = true, Padding = new Padding(8, 7, 0, 0) }, baud, refresh]);
        layout.Controls.Add(portRow);
        var fileRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        fileRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        fileRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fileRow.Controls.Add(file, 0, 0);
        fileRow.Controls.Add(browse, 1, 0);
        layout.Controls.Add(fileRow);
        layout.Controls.Add(info);
        layout.Controls.Add(ready);
        layout.Controls.Add(progress);
        layout.Controls.Add(status);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        actions.Controls.AddRange([close, start]);
        layout.Controls.Add(actions);
        Controls.Add(layout);
        baud.Items.AddRange([115200, 57600, 38400, 19200, 9600]);
        baud.SelectedIndex = 0;
        RefreshPorts(selectedPort);
        refresh.Click += (_, _) => RefreshPorts(ports.Text);
        browse.Click += Browse;
        start.Click += StartUpdate;
        close.Click += (_, _) => Close();
        FormClosing += (_, e) => { if (busy) e.Cancel = true; };
    }

    private void RefreshPorts(string selection)
    {
        try
        {
            ports.Items.Clear();
            ports.Items.AddRange(SerialPort.GetPortNames().OrderBy(p => p).ToArray());
            if (ports.Items.Contains(selection)) ports.SelectedItem = selection;
            else if (ports.Items.Count > 0) ports.SelectedIndex = 0;
        }
        catch (Exception ex) { status.Text = "COM 포트 조회 실패: " + ex.Message; }
    }

    private void Browse(object? sender, EventArgs e)
    {
        using var picker = new OpenFileDialog { Filter = "STM32 Flash binary (*.bin)|*.bin", CheckFileExists = true };
        if (picker.ShowDialog(this) != DialogResult.OK) return;
        selectedImage = null;
        file.Text = picker.FileName;
        info.Clear();
        progress.Value = 0;
        try
        {
            selectedImage = FirmwareImage.Load(picker.FileName);
            if (!selectedImage.SupportsSoftwareBoot)
            {
                selectedImage = null;
                throw new System.IO.InvalidDataException("자동 부트로더 진입을 지원하지 않는 파일입니다. 수정된 펌웨어의 .bin을 선택하세요.");
            }
            info.Text = $"대상: HT2026MHX / STM32F767\r\n주소: 0x08000000\r\n" +
                $"파일 크기: {selectedImage.FileSize:N0} bytes\r\nSHA-256: {selectedImage.Sha256}\r\n" +
                "벡터/크기 검사 통과. 장비 모델에 맞는 파일인지는 배포본을 확인하세요.";
            status.Text = "자동 진입 지원 파일 확인 완료. 장치를 켠 상태에서 업데이트를 시작하세요.";
        }
        catch (Exception ex) { status.Text = "파일 확인 실패: " + ex.Message; }
    }

    private async void StartUpdate(object? sender, EventArgs e)
    {
        if (busy) return;
        if (selectedImage == null || ports.SelectedItem == null || !ready.Checked)
        {
            status.Text = "유효한 파일, COM 포트 및 검사 중지 확인이 필요합니다.";
            return;
        }
        var image = selectedImage;
        string portName = ports.Text;
        int speed = (int)baud.SelectedItem!;
        bool eraseStarted = false;
        bool verified = false;
        if (MessageBox.Show(this,
            $"대상: HT2026MHX / STM32F767\r\n포트: {portName}\r\n파일: {file.Text}\r\n" +
            $"크기: {image.FileSize:N0} bytes\r\n\r\n장치를 업데이트 모드로 전환하고 내부 Flash 전체를 삭제합니다.\r\n" +
            "내부 Flash의 별도 설정도 삭제됩니다. 시작 후에는 중단할 수 없습니다.\r\n계속하시겠습니까?",
            "펌웨어 기록 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        busy = true;
        foreach (Control control in new Control[] { ports, baud, refresh, browse, ready, start, close }) control.Enabled = false;
        progress.Value = 0;
        status.Text = "자동 부트로더 진입 요청 중 (최대 30초)...";
        try
        {
            // Keep ownership until confirmation/programming completes; normal traffic stays stopped.
            using var transport = await Task.Run(() => SerialBootloaderTransport.OpenAutomatic(portName, speed));
            var bootloader = new Stm32Bootloader(transport);
            string device = await Task.Run(() => bootloader.Prepare(image));
            info.AppendText("\r\n연결: " + device);
            var reporter = new Progress<FirmwareProgress>(p => { progress.Value = p.Percent; status.Text = p.Message; });
            eraseStarted = true;
            await Task.Run(() => bootloader.Program(image, reporter));
            verified = true;
            status.Text = "검증 완료. 장치 자동 재시작 중...";
            await Task.Run(() => bootloader.RestartApplication());
            progress.Value = 100;
            status.Text = "기록·검증 완료, 재시작 명령 전송 완료. 창을 닫고 COM 연결을 여세요.";
        }
        catch (Exception ex)
        {
            status.Text = (verified ? "펌웨어 검증 완료, 재시작 실패. " :
                eraseStarted ? "업데이트 실패. " : "장치 확인 실패 (Flash 변경 없음). ") + ex.Message;
            string recovery = verified || !eraseStarted
                ? "장치 전원을 다시 켜고 연결을 확인하세요. 구형 펌웨어에는 최초 ST-LINK 설치가 필요합니다."
                : "전원을 유지하세요. ROM 부트로더에서 복구하거나 ST-LINK로 다시 기록해야 합니다.";
            info.AppendText("\r\n" + status.Text + "\r\n" + recovery);
            MessageBox.Show(this, status.Text + "\r\n" + recovery,
                "펌웨어 업데이트", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            busy = false;
            ready.Checked = false;
            foreach (Control control in new Control[] { ports, baud, refresh, browse, ready, start, close }) control.Enabled = true;
        }
    }
}
