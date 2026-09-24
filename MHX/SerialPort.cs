using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO.Ports;
using System.Management;
using System.Resources;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;


namespace MHX
{
    public partial class Form1 : Form
    {
        Connection_Serial comm = new Connection_Serial();
        CommStatus status = CommStatus.Initializing;
        private const string FTDI_VID = "VID_0403";

        private ManagementEventWatcher insertWatcher;
        private ManagementEventWatcher removeWatcher;

        private System.Windows.Forms.Timer portPollTimer;
        private string[] lastPorts = Array.Empty<string>();

        private void InitSerialPort()
        {
            btnSerialOpen.Click += BtnSerialOpen_Click;
        }

        private void BtnSerialOpen_Click(object? sender, EventArgs e)
        {
            if (firmwareUpdateOpen) return;
            if (comm.isthread() == true)
            {
                txtMsg.AppendText("\r\nComport is running");

                try
                {
                    //         string port = cmbSerialPort.Text;   // 사용자가 선택한 포트
                    //         comm.ChangePort(port);      // 위에서 만든 메서드 호출
                    //         Thread.Sleep(100);
                    //         AppendTextSafeDev("\r\n");
                    //     AppendTextSafeDev(port + " Close");
                }
                catch (Exception ex)
                {
                    AppendTextSafeDev("\r\nComMain Port Close Fail :" + ex.Message);
                    return;
                }
            }
            else
            {
                if (cmbSerialPort.Items.Count > 0)
                {
                    comm.Start(cmbSerialPort.Text);
                }
                else
                {
                    txtMsg.Text += "Com Port is not found\r\n";
                }

            }
        }

        private void InitSerialPortWatcher()
        {
            // ✅ Windows가 아니면 WMI 자체가 불가 → 타이머 폴백
            if (!OperatingSystem.IsWindows())
            {
                StartPortPollingFallback();
                return;
            }

            try
            {
                // 디바이스 추가 감시
                insertWatcher = new ManagementEventWatcher(
                    new WqlEventQuery("SELECT * FROM Win32_DeviceChangeEvent WHERE EventType = 2"));
                insertWatcher.EventArrived += (s, e) => RefreshSerialPortsSafe();
                insertWatcher.Start();

                // 디바이스 제거 감시
                removeWatcher = new ManagementEventWatcher(
                    new WqlEventQuery("SELECT * FROM Win32_DeviceChangeEvent WHERE EventType = 3"));
                removeWatcher.EventArrived += (s, e) => RefreshSerialPortsSafe();
                removeWatcher.Start();

                // 시작 시 1회 갱신
                RefreshSerialPortsSafe();
            }
            catch (PlatformNotSupportedException ex)
            {
                // ✅ TFM이 net8.0 (non-windows) 인 상태 등에서 여기로 들어옴
                Debug.WriteLine("WMI not supported: " + ex.Message);
                StartPortPollingFallback();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Watcher 시작 실패: " + ex);
                StartPortPollingFallback();
            }
        }

        private void StartPortPollingFallback()
        {
            if (portPollTimer != null) return;

            lastPorts = SerialPort.GetPortNames().OrderBy(x => x).ToArray();

            portPollTimer = new System.Windows.Forms.Timer { Interval = 800 }; // 0.8초 간격
            portPollTimer.Tick += (s, e) =>
            {
                var now = SerialPort.GetPortNames().OrderBy(x => x).ToArray();
                if (!now.SequenceEqual(lastPorts))
                {
                    lastPorts = now;
                    RefreshSerialPortsSafe();
                }
            };
            portPollTimer.Start();

            RefreshSerialPortsSafe();
        }

        private void RefreshSerialPortsSafe()
        {
            if (IsDisposed) return;

            if (InvokeRequired)
                BeginInvoke(new Action(RefreshSerialPorts));
            else
                RefreshSerialPorts();
        }

        private void RefreshSerialPorts()
        {
            cmbSerialPort.BeginUpdate();
            cmbSerialPortHV.BeginUpdate();
            try
            {
                cmbSerialPort.Items.Clear();
                cmbSerialPortHV.Items.Clear();

                foreach (var port in GetSerialPortInfo())
                {
                    // 모든 포트
                    cmbSerialPortHV.Items.Add(port.PortName);

                    // FTDI만
                    if (!string.IsNullOrEmpty(port.PnpDeviceId) &&
                        port.PnpDeviceId.IndexOf(FTDI_VID, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        cmbSerialPort.Items.Add(port.PortName);
                    }
                }

                if (cmbSerialPort.Items.Count > 0) cmbSerialPort.SelectedIndex = 0;
                if (cmbSerialPortHV.Items.Count > 0) cmbSerialPortHV.SelectedIndex = 0;

                if (cmbSerialPort.Items.Count == 0)
                {
                    cmbSerialPort.Enabled = true;
                    cmbSerialPort.Text = "";
                    btnSerialOpen.Enabled = true;
                    sFlag.comportCloseEvent = true;
                }
            }
            finally
            {
                cmbSerialPort.EndUpdate();
                cmbSerialPortHV.EndUpdate();
            }
        }

        private List<SerialPortInfo> GetSerialPortInfo()
        {
            // ✅ Windows + WMI 가능한 경우: PNPDeviceID까지 얻어서 FTDI 필터 정확
            if (OperatingSystem.IsWindows())
            {
                try
                {
                    var list = new List<SerialPortInfo>();

                    using (var searcher = new ManagementObjectSearcher(
                        "SELECT Name, PNPDeviceID FROM Win32_PnPEntity WHERE Name LIKE '%(COM%'"))
                    {
                        foreach (ManagementBaseObject obj in searcher.Get())
                        {
                            using (obj)
                            {
                                string name = obj["Name"]?.ToString();
                                string pnpId = obj["PNPDeviceID"]?.ToString();

                                if (string.IsNullOrEmpty(name)) continue;

                                var m = Regex.Match(name, @"\(COM(?<num>\d+)\)");
                                if (!m.Success) continue;

                                string portName = "COM" + m.Groups["num"].Value;

                                list.Add(new SerialPortInfo
                                {
                                    PortName = portName,
                                    PnpDeviceId = pnpId ?? ""
                                });
                            }
                        }
                    }

                    // COM번호 정렬(원하면)
                    return list.OrderBy(x => int.TryParse(x.PortName.Substring(3), out var n) ? n : 9999).ToList();
                }
                catch (PlatformNotSupportedException)
                {
                    // WMI가 막힌 빌드/런타임이면 아래 폴백으로
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"WMI 쿼리 오류: {ex.Message}");
                }
            }

            // ✅ 폴백: 포트명만 (PNPDeviceId 없음 → FTDI 필터는 여기선 불가)
            return SerialPort.GetPortNames()
                .Select(p => new SerialPortInfo { PortName = p, PnpDeviceId = "" })
                .OrderBy(p => p.PortName)
                .ToList();
        }

        private class SerialPortInfo
        {
            public string PortName { get; set; }
            public string PnpDeviceId { get; set; }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            try { insertWatcher?.Stop(); } catch { }
            try { removeWatcher?.Stop(); } catch { }
            insertWatcher?.Dispose();
            removeWatcher?.Dispose();

            if (portPollTimer != null)
            {
                portPollTimer.Stop();
                portPollTimer.Dispose();
                portPollTimer = null;
            }
        }

        private bool Comsend(byte[] buffer, int offset, int count)
        {
            if (firmwareUpdateOpen) return false;
            //    if (ComMain == null) return false;
            //    if (!ComMain.IsOpen) return false;
            SetLedStatusMrx(false);
            comm.Send(buffer, offset, (int)count);
            SetLastCommand(buffer[2]);
            return true;
        }

        public void SetLastCommand(byte c)
        {
            sFlag.byLastCmd = c;
        }


    }
}
