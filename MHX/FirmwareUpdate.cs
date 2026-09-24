using MHX.Firmware;

namespace MHX;

public partial class Form1
{
    private bool firmwareUpdateOpen;

    private void InitFirmwareUpdate()
    {
        var button = new ToolStripButton("펌웨어 업데이트");
        button.Click += OpenFirmwareUpdate;
        toolStrip1.Items.Add(button);
    }

    private async void OpenFirmwareUpdate(object? sender, EventArgs e)
    {
        if (firmwareUpdateOpen) return;
        firmwareUpdateOpen = true;
        string port = cmbSerialPort.Text;
        bool timerEnabled = tmCommTimer.Enabled;
        tmCommTimer.Stop();
        Enabled = false;
        try
        {
            // Await off the UI thread: serial callbacks may need the WinForms message loop.
            await Task.Run(() => comm.Stop());
            sFlag.BeatBrdOkMrx = false;
            sFlag.Timer_Response = 0;
            Enabled = true;
            using var dialog = new FirmwareUpdateDialog(port);
            dialog.ShowDialog(this);
            tssStatusText.Text = "업데이트 결과를 확인한 후 COM 연결을 여세요.";
            cmbSerialPort.Enabled = true;
            btnSerialOpen.Enabled = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "펌웨어 업데이트 준비 실패: " + ex.Message, "펌웨어 업데이트",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Enabled = true;
            firmwareUpdateOpen = false;
            if (timerEnabled) tmCommTimer.Start();
        }
    }
}
