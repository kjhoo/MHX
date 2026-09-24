
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

using static MHX.Form1;

namespace MHX
{
    public enum CommStatus
    {
        Initializing,
        NoDevice,
        NoMRX,
        Connected,
    }


    public class Packet
    {
        public byte mode;
        public short len;
        public byte[] data;
        public byte index = 0;


        public byte GetByte()
        {
            return data[index++];
        }

        public short GetShort()
        {
            short val = (short)BitConverter.ToInt16(data, index);
            index += 2;
            return val;
        }

        public float GetFloat()
        {
            float Result = BitConverter.ToSingle(data, index);
            index += 4;
            return Result;
        }

        public int GetInt()
        {
            int Result = BitConverter.ToInt32(data, index);
            index += 4;
            return Result;
        }
    }

    public delegate void ConnectionEvent();
    public delegate void DataGetEventHandler(string data);/// <summary>
    public delegate void TxRxPacketEvent(Packet packet);
    public class Connection_Serial 
    {
     //   public event ConnectionEvent ConnectionStarted;
        public event ConnectionEvent ConnectionEnded;
        public event DataGetEventHandler DataSendStringEvent;
        public event DataGetEventHandler ConnectionStarted;
        public event TxRxPacketEvent PacketSendEvent;
        public event TxRxEvent hexViewSendEventDevRec;

        SerialPort serial = null;
        volatile bool quit = false;
        volatile bool connected = false;
        volatile bool active = true;

        // 사용자가 선택한 포트 (null 이면 기존처럼 자동 검색)
        string selectedPortName = null;

        CommStatus commStat = CommStatus.NoDevice;

        byte[] txBuffer = new byte[32];
        byte[] rxBuffer = new byte[128];

        Packet[] packetsArray = new Packet[256];
        Packet currentPacket = null;
        UInt16 currentChecksum;

        int bytesRead = 0;
        int head = 0;
        int tail = 0;

        Thread thread = null;

        public bool Active
        {
            set { active = value; }
        }

        public bool Connected
        {
            get { return connected; }
        }


        public CommStatus Status
        {
            get { return commStat; }
        }

        public void Resume()
        {
            quit = false;
            //	thread.Resume();
        }

        bool flagstart = false;
        string serialport;
        public void Start(string port)
        {
            serialport = port;
            if (flagstart) return;
            flagstart = true;
            quit = false;
            connected = false;
            thread = new Thread(new ThreadStart(CommThread));
            thread.Start();
        }

        public void Stop()
        {
            quit = true;
            // A worker attempting the initial handshake also owns the COM port.
            // Do not hand the port to the firmware updater until that worker has exited.
            if (thread != null && thread.IsAlive && !thread.Join(5000))
                throw new TimeoutException("검사 통신 스레드가 종료되지 않았습니다. 업데이트를 시작할 수 없습니다.");
            thread = null;
            flagstart = false;
            connected = false;
            commStat = CommStatus.NoDevice;
            ResetAll();
            lock (packetsArray)
            {
                Array.Clear(packetsArray, 0, packetsArray.Length);
                head = tail = 0;
            }
        }

        public bool isthread()
        {
            if (thread == null)
            {
                flagstart = false;
                return false;
            }
            if (connected == true) return thread.IsAlive;
            else return false;
        }


        private void CommThread()
        {
            do
            {
                Thread.Sleep(50);
                if (active == false)
                {
                    continue;
                }

                if (!Connected && !quit)
                {
                    AttemptConnect();
                }
                else
                {// ★★ null 방어: 먼저 로컬 변수로 복사
                    SerialPort sp = serial;
                    if (sp == null)
                    {
                        // 포트가 변경/해제되는 중이면 다음 루프에서 다시 AttemptConnect 시도
                        connected = false;
                        continue;
                    }
                    bytesRead = 0;
                    try
                    {
                        lock (sp)
                        {   // read any available data
                            // ★ 4) sp 가 이미 Close 된 경우 처리
                            if (!sp.IsOpen)
                            {
                                try { sp.Close(); } catch { }
                                try { sp.Dispose(); } catch { }

                                serial = null;
                                connected = false;
                                if (ConnectionEnded != null) ConnectionEnded();
                                continue;
                            }

                            int bytesAvail = sp.BytesToRead;   // ★ 5) 여기서도 sp 사용
                            if (bytesAvail > 0 && !quit)
                            {
                                int toRead = Math.Min(bytesAvail, rxBuffer.Length);
                                if (toRead > 0)
                                {
                                    bytesRead = sp.Read(rxBuffer, 0, toRead);
                                    //	DataSendEvent("rdata n = " + bytesRead.ToString());
                                }
                            }
                        }
                    }
                    catch (ObjectDisposedException)
                    {
                        // 다른 스레드가 Dispose 한 경우
                        serial = null;
                        connected = false;
                        continue;
                    }
                    catch (NullReferenceException)
                    {
                        // 혹시라도 race condition으로 null이 된 경우
                        serial = null;
                        connected = false;
                        continue;
                    }
                    for (int i = 0; i < bytesRead; i++)
                    {                   //	DataSendEvent(rxBuffer[i].ToString("X2"));  // 수신데이터 확인 
                     //   DataSendStringEvent(rxBuffer[i].ToString());
                        ProcessByte(rxBuffer[i]);
                        if (quit) break;
                    }
                }
            } while (!quit);
            Disconnect();
        }


        // 시그니처: 0xAA 0x53
        private const byte SIG1 = 0xAA;
        private const byte SIG2 = 0x53;
        private const int MAX_LEN = 2048;

        // sigByteIndex: 0=SIG1 대기, 1=SIG2 대기, 2=패킷 수신중
        private int sigByteIndex = 0;

        // packetByteIndex: (원 코드 기준) mode/len(3바이트) 이후부터 카운트가 진행되는 구조였음
        // 여기서는 "payload에 몇 바이트를 썼는지"로 의미를 명확히 변경
        private int payloadIndex = 0;

      //  private Packet currentPacket;

        // 원 코드의 a1~a5(시그니처+헤더 저장)를 의미있는 이름으로 변경
        private byte sig1, sig2, modeByte, lenLo, lenHi;

        private void ProcessByte(byte b)
        {
            try
            {
                // 1) 시그니처 파싱 (0xAA, 0x53)
                if (sigByteIndex < 2)
                {
                    if (sigByteIndex == 0)
                    {
                        if (b != SIG1) return;

                        sig1 = b;
                        sigByteIndex = 1;
                        ResetPacketState();      // payloadIndex 초기화 등
                        return;
                    }

                    // sigByteIndex == 1
                    if (b != SIG2)
                    {
                        // 시그니처 실패 → 처음부터 다시
                        sigByteIndex = 0;
                        return;
                    }

                    sig2 = b;
                    sigByteIndex = 2;
                    ResetPacketState();
                    return;
                }

                // 2) 패킷 헤더 파싱: mode(1) + len(2 little-endian)
                if (sigByteIndex == 2 && currentPacket == null)
                {
                    currentPacket = new Packet();
                    // 다음 바이트부터 헤더 3바이트를 순서대로 받도록
                    currentPacket.mode = b;
                    modeByte = b;

                    // 다음 2바이트는 length
                    sigByteIndex = 3; // "lenLo 대기" 상태로 확장
                    return;
                }

                if (sigByteIndex == 3)
                {
                    // length low
                    lenLo = b;
                    currentPacket.len = (short)lenLo;

                    sigByteIndex = 4; // "lenHi 대기"
                    return;
                }

                if (sigByteIndex == 4)
                {
                    // length high
                    lenHi = b;
                    currentPacket.len |= (short)(lenHi << 8);

                    if (currentPacket.len < 1 || currentPacket.len > MAX_LEN)
                    {
                        ResetAll();
                        return;
                    }

                    currentPacket.data = new byte[currentPacket.len];

                    // 원 코드에서 data[0..4]에 a1~a5를 넣었으므로 동일하게 유지
                    currentPacket.data[0] = sig1;
                    currentPacket.data[1] = sig2;
                    currentPacket.data[2] = modeByte;
                    currentPacket.data[3] = lenLo;
                    currentPacket.data[4] = lenHi;

                    payloadIndex = 5;       // data[0..4] 채웠으니 다음은 data[5]부터
                    sigByteIndex = 5;       // payload 수집 상태
                    return;
                }

                // 3) payload + checksum 수집
                // 원 코드에서 packetByteIndex+2 등에 넣던 로직은 실제로 a1~a5를 나중에 data[0..4]에 넣었기 때문에
                // "data의 5번 인덱스부터 채운다"가 가장 자연스럽습니다.
                if (sigByteIndex == 5)
                {
                    currentPacket.data[payloadIndex++] = b;

                    // currentPacket.len 길이만큼 다 채우면 마지막 바이트는 sourceCheck(체크섬)로 사용
                    if (payloadIndex >= currentPacket.len)
                    {
                        if (IsChecksumValid(currentPacket.data, currentPacket.len))
                        {
                            EnqueuePacket(currentPacket);
#if DEBUG1
                    //        hexViewSendEventDevRec(currentPacket.data, currentPacket.len);
#endif
                            //txtHexSendMessage(currentPacket.data, currentPacket.len);
                        }

                        ResetAll();
                    }
                }
            }
            catch (Exception ex)
            {
                DataSendStringEvent("\r\nSerial Rcv Err:" + ex.Message);
                ResetAll();
            }
        }

        private void ResetPacketState()
        {
            payloadIndex = 0;
            currentPacket = null;
        }

        private void ResetAll()
        {
            sigByteIndex = 0;
            ResetPacketState();
        }

        private static bool IsChecksumValid(byte[] data, int len)
        {
            // 원 코드: for (i = 0; i < len - 1; i++) check ^= data[i];
            // 마지막 바이트(data[len-1])가 sourceCheck
            byte check = 0;
            for (int i = 0; i < len - 1; i++)
                check ^= data[i];

            byte sourceCheck = data[len - 1];
            return check == sourceCheck;
        }

        private void EnqueuePacket(Packet packet)
        {
            packetsArray[head] = packet;

            lock (packetsArray)
            {
                head = (head + 1) % packetsArray.Length;

                // 버퍼가 가득 차면 가장 오래된 것 버림
                if (tail == head)
                    tail = (tail + 1) % packetsArray.Length;
            }
        }

     
        public Packet GetPacket()
        {
            lock (packetsArray)
            {
                if (head == tail) return null;

                Packet p = packetsArray[tail];
                tail = (tail + 1) % packetsArray.Length;
                return p;
            }
        }


        public void Send(byte[] bytes, int Count)
        {
            if (connected == false) return;
            lock (serial)
            {
                serial.Write(bytes, 0, Count);
            }
        }
        public void Send(byte[] bytes, int offset, int Count)
        {
            if (connected == false) return;
            lock (serial)
            {
                serial.Write(bytes, offset, Count);
            }
        }

        private void AttemptConnect()
        {
            connected = false;
            string[] names = SerialPort.GetPortNames();

            // 사용자가 특정 포트를 지정해놓았으면 그 포트만 시도
            if (!string.IsNullOrEmpty(selectedPortName))
            {
                names = new string[] { selectedPortName };
            }
            else
            {
                // 기존처럼 전체 포트 스캔
                names = SerialPort.GetPortNames();
            }

            List<string> Ports = new List<string>();
            foreach (string name in names)
            {
                if (name != "COM1" && name != "COM2")
                    Ports.Add(name);
            }

            // Check status
            if (Ports.Count == 0)
            {
                commStat = CommStatus.NoDevice;
                return;
            }

            commStat = CommStatus.NoMRX;

            try
            {
                CleanupSerial();
                serial = new SerialPort(serialport, 115200, Parity.None, 8, StopBits.One);
                serial.ReadTimeout = 200;
                serial.WriteTimeout = 200;
                serial.Open();
                bool Mrx2 = false;
                while (!Mrx2 && !quit)
                {
                 //   serial = new SerialPort(Ports[i], 115200, Parity.None, 8, StopBits.One);
                 //   if( serial == null) break;
                    if (serial == null) serial = new SerialPort(serialport, 115200, Parity.None, 8, StopBits.One);
                    if ( serial.IsOpen==false) serial.Open();
                    txBuffer[0] = (byte)'M';
                    txBuffer[1] = (byte)'R';
                    txBuffer[2] = (byte)'Z';

                    for (int j = 0; j < 10 && !Mrx2 && !quit; j++) // Keep pinging until it replies, or we give up
                    {
                        serial.Write(txBuffer, 0, 3);
                        System.Threading.Thread.Sleep(50);
                        int bytesAvail = serial.BytesToRead;
                        if (bytesAvail > 0)
                        {
                            int TestVal = 0;
                            while (bytesAvail > 0 && !quit)
                            {
                                int bytesRead = serial.Read(rxBuffer, 0, 1);
                                if (bytesRead == 1)
                                {
                                    TestVal = (TestVal << 8) | rxBuffer[0];
                                    if (TestVal == (int)(('2' << 0) | ('x' << 8) | ('R' << 16) | ('M' << 24)))
                                    {
                                        Mrx2 = true;
                                        commStat = CommStatus.Connected;
                                   //     serial.PortName
                                        break;
                                    }
                                }
                                bytesAvail = serial.BytesToRead;
                            }
                        }
                    }

                    if (Mrx2 && !quit)
                    {
                        connected = true;
                        if (ConnectionStarted != null)
                        {
                            ConnectionStarted(serial.PortName);
                          //  ConnectionStarted();
                        }
                        break;
                    }
                    else
                    {
                        serial.Close();
                        serial.Dispose();
                        serial = null;
                    }
                }
            }

            catch (Exception e)
            {
                DataSendStringEvent("\r\nSerial Rcv Err:" + e.Message);
             //   MessageBox.Show(e.Message);
                return;
            }
        }
        void CleanupSerial()
        {
            if (serial == null) return;

            try
            {
                if (serial.IsOpen)
                    serial.Close();
            }
            catch { }

            try
            {
                serial.Dispose();
            }
            catch { }

            serial = null;
            Thread.Sleep(200); // ★ 매우 중요
        }
        void Disconnect()
        {
            if (serial != null)
            {
                lock (serial)
                {
                    try
                    {
                        if (serial.IsOpen)
                            serial.Close();
                        serial.Dispose();
                    }
                    catch { /* 필요시 로그 */ }
                    finally
                    {
                        serial = null;
                    }
                }
            }

            connected = false;
            ConnectionEnded?.Invoke();
        }
        void Disconnect_()
        {
            if (serial.IsOpen)
            {
                serial.Close();
                serial.Dispose();
                serial = null;
                connected = false;
            }
        }



        /// <summary>
        /// 현재 연결된 시리얼을 해제하고, 지정한 포트로 다시 연결하도록 설정
        /// (실제 연결은 CommThread 의 다음 루프에서 AttemptConnect() 가 수행)
        /// </summary>
        public void ChangePort(string newPortName)
        {
            // 사용자가 선택한 포트를 기록
            selectedPortName = newPortName;

            // 현재 포트가 열려 있으면 안전하게 닫기
            if (serial != null)
            {
                lock (serial)
                {
                    try
                    {
                        if (serial.IsOpen)
                        {
                            serial.Close();
                        }
                        serial.Dispose();
                    }
                    catch { /* 필요하면 로그 */ }
                    finally
                    {
                        serial = null;
                    }
                }
            }

            // 상태 갱신
            connected = false;
            commStat = CommStatus.NoDevice;

            // 이벤트 알리기
            ConnectionEnded?.Invoke();
        }









        /*
        int sigByteIndex = 0;
		int packetByteIndex = 0;

		private void ProcessByte( byte b )
		{
			if(sigByteIndex < 2)
			{
				if(sigByteIndex == 0)
				{
					if(b == 0x55)
					{
						sigByteIndex++;
						packetByteIndex = 0;
					}
					return;
				}


				if(sigByteIndex == 1)
				{
					if(b == 0xAA)
					{
						sigByteIndex++;
						packetByteIndex = 0;
					}
					else
					{
						sigByteIndex = 0;
					}
					return;
				}
			}


			switch(packetByteIndex)
			{
				case 0:
					currentPacket = new Packet();
					currentPacket.mode = b;
					if(b > 0x20)
					{	// No such mode - bad data
						sigByteIndex = 0;
						packetByteIndex = 0;
						return;
					}
					packetByteIndex++;
					return;

				case 1:
					if(b != 0)
					{	// No such mode - bad data
						sigByteIndex = 0;
						packetByteIndex = 0;
						return;
					}
					packetByteIndex++;
					currentChecksum = Checksum( 0, (UInt16)0xaa55 );
					currentChecksum = Checksum( currentChecksum, (UInt16)currentPacket.mode );
					return;

				case 2:
					currentPacket.len = (short)b;
					packetByteIndex++;
					return;

				case 3:
					currentPacket.len |= (short)(b << 8);
					currentChecksum = Checksum( currentChecksum, (UInt16)currentPacket.len );

					if(currentPacket.len > 1024)
					{	// unreasonable packet size (> 1kb)
						sigByteIndex = 0;
						packetByteIndex = 0;
						return;
					}

					currentPacket.len -= 6;		// Subtract off signature and header size
					if(currentPacket.len < 1)
					{	// Can't have a zero length packet - bad data
						sigByteIndex = 0;
						packetByteIndex = 0;
						return;
					}
					currentPacket.data = new byte[currentPacket.len];
					packetByteIndex++;
					return;

				default:
					currentPacket.data[packetByteIndex - 4] = b;
					break;
			}

			packetByteIndex++;
			if(packetByteIndex == (currentPacket.data.Length + 4))	// length + header bytes
			{
				sigByteIndex = 0;
				packetByteIndex = 0;

				// Validate the checksum
				// only keep the packet if they match
				int len = currentPacket.data.Length - 2;

				UInt16 check = Checksum( currentChecksum, currentPacket.data, len );
				UInt16 sourceCheck = (UInt16)(currentPacket.data[len] | (currentPacket.data[len + 1] << 8));

				if(check == sourceCheck)
				{
				//	hexDataSendEvent(currentPacket);
                    packetsArray[head] = currentPacket;

					lock(packetsArray)
					{
						head = (head + 1) % packetsArray.Length;

						if(tail == head) {
							tail = (tail + 1) % packetsArray.Length;		// Throw away oldest data if we fill the buffer
						}
					}
				}
			}
		}
		*/

        UInt16 Checksum(UInt16 checksum, byte[] buf, int Length)
        {
            for (int i = 0; i < Length; i += 2)
            {
                UInt16 val = (UInt16)((buf[i] << 0) | (buf[i + 1] << 8));
                checksum = (UInt16)(((checksum << 5) | (checksum >> (16 - 5))) ^ val);
            }
            return checksum;
        }

        UInt16 Checksum(UInt16 checksum, UInt16 val)
        {
            checksum = (UInt16)(((checksum << 5) | (checksum >> (16 - 5))) ^ val);
            return checksum;
        }



        /*
     int sigByteIndex = 0;
     int packetByteIndex = 0;
     byte check = 0, sourceCheck = 0;
     byte a1, a2, a3, a4, a5;//, b;
     private void ProcessByte(byte b)
     {
         try
         {
             if (sigByteIndex < 2)
             {
                 if (sigByteIndex == 0)
                 {
                     if (b == 0xAA)
                     {
                         sigByteIndex++;
                         packetByteIndex = 0;
                         a1 = b;
                     }
                     return;
                 }

                 if (sigByteIndex == 1)
                 {
                     if (b == 0x53)
                     {
                         sigByteIndex++;
                         packetByteIndex = 0;
                         a2 = b;
                     }
                     else
                     {
                         sigByteIndex = 0;
                     }
                     return;
                 }
             }

             if (sigByteIndex == 2)
             {
                 switch (packetByteIndex)
                 {
                     case 0:                   
                         currentPacket = new Packet();
                         currentPacket.mode = b;
                         packetByteIndex++;
                         a3 = b;
                         return;

                     case 1:                 
                         currentPacket.len = (short)b;
                         packetByteIndex++;
                         a4 = b;
                         return;

                     case 2:                 
                         currentPacket.len |= (short)(b << 8);

                         if (currentPacket.len > 2048)
                         {   
                             sigByteIndex = 0;
                             packetByteIndex = 0;
                             return;
                         }

                         if (currentPacket.len < 1)
                         {   
                             sigByteIndex = 0;
                             packetByteIndex = 0;
                             return;
                         }
                         currentPacket.data = new byte[currentPacket.len];
                         packetByteIndex++;
                         a5 = b;
                         return;

                     default:
                         break;
                 }

                 currentPacket.data[packetByteIndex + 2] = b;
                 packetByteIndex++;                                     //packetByteIndex 는   TRESULT 부터 카운트
                 int llen = currentPacket.data.Length;
                 if (packetByteIndex == (currentPacket.data.Length - 2)) // length + header bytes
                 {
                     check = 0; sourceCheck = 0; int i;
                     currentPacket.data[0] = a1; currentPacket.data[1] = a2;
                     currentPacket.data[2] = a3; currentPacket.data[3] = a4; currentPacket.data[4] = a5;
                     for (i = 0; i < currentPacket.len - 1; i++) { check ^= currentPacket.data[i]; }
                     sourceCheck = currentPacket.data[i];
                     if (check == sourceCheck)
                     {
                       //  PacketSendEvent(currentPacket);
                         packetsArray[head] = currentPacket;
                         lock (packetsArray)
                         {
                             head = (head + 1) % packetsArray.Length;
                             //		DataSendEvent("\r\n" +"head = " + head.ToString() + "  tail = " + tail.ToString() + "\r\n");  // 수신데이터 확인 
                             if (tail == head)
                             {
                                 tail = (tail + 1) % packetsArray.Length;        // Throw away oldest data if we fill the buffer
                             }
                         }
                     }
                     sigByteIndex = 0;
                     packetByteIndex = 0;
                 }
             }
         }
         catch (Exception ex)
         {
             DataSendStringEvent("\r\nSerial Rcv Err:"+ ex.Message);
             sigByteIndex = 0;
             packetByteIndex = 0;
         }
     }
     */




    }
}
