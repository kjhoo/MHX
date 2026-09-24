using DocumentFormat.OpenXml.Spreadsheet;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace MHX
{
    public partial class Form1 : Form
    {
        NETDATA sNETDATA = new NETDATA();

        private void  dataSendToUsbVer20(byte[] Buffer, int Size)
        {
            byte chksum = 0;
            int k = 0, i, DataSize;//, m; 

            if (Size == 0)
            {
                sNETDATA.CurrentIndex = 0;
                sNETDATA.Order = 0;
            }

            if (Size == 0)
            {
                sNETDATA.init();
                if (string.IsNullOrEmpty(spacerLabel.Text))
                {
                    AppendTextSafe("\r\nFile is none");
                    return;
                }

                unsafe
                {
                    sf.Countwire = (ushort)sf.wlist.Count;
                    sf.Countres = (ushort)sf.rlist.Count;
                    sf.Countcap = (ushort)sf.clist.Count;
                    sf.Countdiode = (ushort)sf.dlist.Count;
                    sf.CountCustom = (ushort)sf.culist.Count;
                    sf.CountRelay = (ushort)sf.relaylist.Count;
                    sf.CountThermistor = (ushort)sf.thlist.Count;

                    DataSize = 0;
                    sNETDATA.Data[DataSize++] = (byte)(sf.Lines); sNETDATA.Data[DataSize++] = (byte)(sf.Lines >> 8);          //2 Lines
                    sNETDATA.Data[DataSize++] = (byte)(sf.MaxCard); sNETDATA.Data[DataSize++] = (byte)(sf.MaxCard >> 8);      //2 MaxCard
                    sNETDATA.Data[DataSize++] = (byte)(sf.Point); sNETDATA.Data[DataSize++] = (byte)(sf.Point >> 8);          //2 Point
                    sNETDATA.Data[DataSize++] = (byte)(sf.Countwire); sNETDATA.Data[DataSize++] = (byte)(sf.Countwire >> 8);            //2 wire count
                    sNETDATA.Data[DataSize++] = (byte)(sf.Countres); sNETDATA.Data[DataSize++] = (byte)(sf.Countres >> 8);              //2 res count
                    sNETDATA.Data[DataSize++] = (byte)(sf.Countcap); sNETDATA.Data[DataSize++] = (byte)(sf.Countcap >> 8);              //2 cap count
                    sNETDATA.Data[DataSize++] = (byte)(sf.Countdiode); sNETDATA.Data[DataSize++] = (byte)(sf.Countdiode >> 8);          //2 diode count
                    sNETDATA.Data[DataSize++] = (byte)(sf.CountThermistor); sNETDATA.Data[DataSize++] = (byte)(sf.CountThermistor >> 8);          //2 diode count
                    sNETDATA.Data[DataSize++] = (byte)(sf.CountCustom); sNETDATA.Data[DataSize++] = (byte)(sf.CountCustom >> 8);          //2 diode count
                    sNETDATA.Data[DataSize++] = (byte)(sf.CountRelay); sNETDATA.Data[DataSize++] = (byte)(sf.CountRelay >> 8);          //2 diode count

                    float value = sf.threshold;
                    sNETDATA.Data[DataSize++] = ((byte*)&value)[0]; 
                    sNETDATA.Data[DataSize++] = ((byte*)&value)[1]; 
                    sNETDATA.Data[DataSize++] = ((byte*)&value)[2]; 
                    sNETDATA.Data[DataSize++] = ((byte*)&value)[3];

                    value = sf.condLo;
                    sNETDATA.Data[DataSize++] = ((byte*)&value)[0]; 
                    sNETDATA.Data[DataSize++] = ((byte*)&value)[1]; 
                    sNETDATA.Data[DataSize++] = ((byte*)&value)[2]; 
                    sNETDATA.Data[DataSize++] = ((byte*)&value)[3];

                    value = sf.condHi;
                    sNETDATA.Data[DataSize++] = ((byte*)&value)[0]; 
                    sNETDATA.Data[DataSize++] = ((byte*)&value)[1]; 
                    sNETDATA.Data[DataSize++] = ((byte*)&value)[2]; 
                    sNETDATA.Data[DataSize++] = ((byte*)&value)[3];

                    sNETDATA.Data[DataSize++] = sf.conCycle;

                    sNETDATA.Data[DataSize++] = sf.modeTest1;
                    sNETDATA.Data[DataSize++] = sf.modeTest2;
                    sNETDATA.Data[DataSize++] = sf.modeStart;
                    sNETDATA.Data[DataSize++] = sf.modeStop;
                    sNETDATA.Data[DataSize++] = sf.modeMd;
                    sNETDATA.Data[DataSize++] = sf.modeBarcode;
                    sNETDATA.Data[DataSize++] = sf.NumWireStart;
                    sNETDATA.Data[DataSize++] = sf.timerDlyStart;
                    sNETDATA.Data[DataSize++] = (byte)(sf.timerCr); 
                    sNETDATA.Data[DataSize++] = (byte)(sf.timerFinishDelay); 
                    sNETDATA.Data[DataSize++] = (byte)(sf.timer1); 
                    sNETDATA.Data[DataSize++] = (byte)(sf.timer2); 
                    sNETDATA.Data[DataSize++] = (byte)(sf.timer3); 
                    sNETDATA.Data[DataSize++] = (byte)(sf.timer4); 

              //      if (chkModeBarCode.Checked) sNETDATA.Data[DataSize++] = 1;
             //       else sNETDATA.Data[DataSize++] = 0;

            //        if (chktwice.Checked) sNETDATA.Data[DataSize++] = 1;
            //        else sNETDATA.Data[DataSize++] = 0;


                    ushort v;
                    for (i = 0; i < sf.wlist.Count; i++)
                    {
                        v = (ushort)(((sf.wlist[i].FCard-1) * 64) + (sf.wlist[i].FPin));
                        sNETDATA.Data[DataSize++] = (byte)(v);                                                  //PApin    2048   PA;
                        sNETDATA.Data[DataSize++] = (byte)(v >> 8);
                  
                        v = (ushort)(((sf.wlist[i].SCard-1) * 64) + (sf.wlist[i].SPin));
                        sNETDATA.Data[DataSize++] = (byte)(v);                                               //PBpin    2048   PB;
                        sNETDATA.Data[DataSize++] = (byte)(v >> 8);
                    }

                    for (i = 0; i < sf.rlist.Count ; i++)
                    {
                        v = (ushort)(((sf.wlist[i].FCard - 1) * 64) + (sf.rlist[i].FPin));
                        sNETDATA.Data[DataSize++] = (byte)(v);                                                  //PApin    2048   PA;
                        sNETDATA.Data[DataSize++] = (byte)(v >> 8);

                        v = (ushort)(((sf.wlist[i].SCard - 1) * 64) + (sf.rlist[i].SPin));
                        sNETDATA.Data[DataSize++] = (byte)(v);                                               //PBpin    2048   PB;
                        sNETDATA.Data[DataSize++] = (byte)(v >> 8);

                        float Value = 0;
                        Value = sf.rlist[i].RValue;

                        sNETDATA.Data[DataSize++] = ((byte*)&Value)[0];
                        sNETDATA.Data[DataSize++] = ((byte*)&Value)[1];
                        sNETDATA.Data[DataSize++] = ((byte*)&Value)[2];
                        sNETDATA.Data[DataSize++] = ((byte*)&Value)[3];

                        sNETDATA.Data[DataSize++] = sf.rlist[i].UnitValue;
                        sNETDATA.Data[DataSize++] = sf.rlist[i].kelvin;
                        sNETDATA.Data[DataSize++] = sf.rlist[i].Tolerance;
                    }

                    for (i = 0; i < sf.clist.Count;i++)
                    {
                        v = (ushort)(((sf.wlist[i].FCard - 1) * 64) + (sf.clist[i].FPin));
                        sNETDATA.Data[DataSize++] = (byte)(v);                                                  //PApin    2048   PA;
                        sNETDATA.Data[DataSize++] = (byte)(v >> 8);

                        v = (ushort)(((sf.wlist[i].SCard - 1) * 64) + (sf.clist[i].SPin));
                        sNETDATA.Data[DataSize++] = (byte)(v);                                               //PBpin    2048   PB;
                        sNETDATA.Data[DataSize++] = (byte)(v >> 8);

                        sNETDATA.Data[DataSize++] = (byte)sf.clist[i].CValue;
                        sNETDATA.Data[DataSize++] = sf.clist[i].Tolerance;
                        sNETDATA.Data[DataSize++] = sf.clist[i].Polarity;
                    }
                    for (i = 0; i < sf.dlist.Count; i++)
                    {
                        v = (ushort)(((sf.wlist[i].FCard - 1) * 64) + (sf.dlist[i].FPin));
                        sNETDATA.Data[DataSize++] = (byte)(v);                                                  //PApin    2048   PA;
                        sNETDATA.Data[DataSize++] = (byte)(v >> 8);

                        v = (ushort)((sf.dlist[i].SCard * 64) + (sf.dlist[i].SPin));
                        sNETDATA.Data[DataSize++] = (byte)(v);                                               //PBpin    2048   PB;
                        sNETDATA.Data[DataSize++] = (byte)(v >> 8);

                        sNETDATA.Data[DataSize++] = (byte)sf.dlist[i].Vf_mV;
                        sNETDATA.Data[DataSize++] = sf.dlist[i].Tolerance;
                        sNETDATA.Data[DataSize++] = sf.dlist[i].Polarity;
                    }
                    for (i = 0; i< sf.culist.Count;i++)
                    {

                        v = (ushort)(((sf.wlist[i].FCard - 1) * 64) + (sf.culist[i].FPin));
                        sNETDATA.Data[DataSize++] = (byte)(v);                                                  //PApin    2048   PA;
                        sNETDATA.Data[DataSize++] = (byte)(v >> 8);

                        v = (ushort)(((sf.wlist[i].SCard - 1) * 64) + (sf.culist[i].SPin));
                        sNETDATA.Data[DataSize++] = (byte)(v);                                               //PBpin    2048   PB;
                        sNETDATA.Data[DataSize++] = (byte)(v >> 8);

                        sNETDATA.Data[DataSize++] = (byte)sf.culist[i].Volt;
                        sNETDATA.Data[DataSize++] = sf.culist[i].Tolerance;
                        sNETDATA.Data[DataSize++] = sf.culist[i].Polarity;
                        sNETDATA.Data[DataSize++] = sf.culist[i].CurrentIndex;
                    }


                    for (i = 0; i < sf.thlist.Count;i++)
                    {
                        v = (ushort)(((sf.thlist[i].FCard - 1) * 64) + (sf.thlist[i].FPin));
                        sNETDATA.Data[DataSize++] = (byte)(v);                                                  //PApin    2048   PA;
                        sNETDATA.Data[DataSize++] = (byte)(v >> 8);

                        v = (ushort)(((sf.thlist[i].SCard - 1) * 64) + (sf.thlist[i].SPin));
                        sNETDATA.Data[DataSize++] = (byte)(v);                                               //PBpin    2048   PB;
                        sNETDATA.Data[DataSize++] = (byte)(v >> 8);

                   //     int thRMin = (int)sf.thlist[i].RMin * 100;
                  //      int thRMax = (int)sf.thlist[i].RMax * 100;
                  //      sNETDATA.Data[DataSize++] = (byte)thRMin;
                  //      sNETDATA.Data[DataSize++] = (byte)(thRMin >> 8);
                  //      sNETDATA.Data[DataSize++] = (byte)(thRMin >> 8);
                  //      sNETDATA.Data[DataSize++] = (byte)(thRMin >> 8);
                  //      sNETDATA.Data[DataSize++] = (byte)thRMax;
                  //      sNETDATA.Data[DataSize++] = (byte)(thRMax >> 8);
                   //     sNETDATA.Data[DataSize++] = (byte)(thRMax >> 8);
                   //     sNETDATA.Data[DataSize++] = (byte)(thRMax >> 8);

                        value = sf.thlist[i].RMin;
                        sNETDATA.Data[DataSize++] = ((byte*)&value)[0];
                        sNETDATA.Data[DataSize++] = ((byte*)&value)[1];
                        sNETDATA.Data[DataSize++] = ((byte*)&value)[2];
                        sNETDATA.Data[DataSize++] = ((byte*)&value)[3];

                        value = sf.thlist[i].RMax;
                        sNETDATA.Data[DataSize++] = ((byte*)&value)[0];
                        sNETDATA.Data[DataSize++] = ((byte*)&value)[1];
                        sNETDATA.Data[DataSize++] = ((byte*)&value)[2];
                        sNETDATA.Data[DataSize++] = ((byte*)&value)[3];


                        sNETDATA.Data[DataSize++] = (byte)sf.thlist[i].RUnitMin;
                        sNETDATA.Data[DataSize++] = (byte)sf.thlist[i].RUnitMax;
                        sNETDATA.Data[DataSize++] = (byte)sf.thlist[i].Tolerance;
                        sNETDATA.Data[DataSize++] = (byte)sf.thlist[i].Reference;
                    }
                    for (i = 0; i< sf.relaylist.Count;i++)
                    {
                    }
                    sNETDATA.Length = DataSize;
                }
            }

            byte[] wdata = new byte[300];

            int bytesToSend =
                (sNETDATA.Length - sNETDATA.CurrentIndex >= 256) ? 256 : (sNETDATA.Length - sNETDATA.CurrentIndex);     // 데이터가 있는 경우 256 바이트 패킷 송신
            Array.Copy(sNETDATA.Data, sNETDATA.CurrentIndex, wdata, 8, bytesToSend);
            sNETDATA.End = 1;
            if (sNETDATA.Length - sNETDATA.CurrentIndex < 256) sNETDATA.End = 0;
            int packetsize = bytesToSend + 8 + 2;
            wdata[0] = htype.HEADER1;               // stx         0
            wdata[1] = htype.HEADER2;               // ht300       1
            wdata[2] = htype.DATAN;                 // public byte DATAN = 0xAD;
            wdata[3] = (byte)packetsize;            // size        3
            wdata[4] = (byte)(packetsize >> 8);
            wdata[5] = (byte)(sNETDATA.Order);
            wdata[6] = (byte)(sNETDATA.Length);
            wdata[7] = (byte)(sNETDATA.Length >> 8);

            wdata[8 + bytesToSend] = sNETDATA.End;                      // Last packet sign 
            wdata[8 + bytesToSend + 1] = 0;   //    checksum 초기화
                                              //    wdata[8 + bytesToSend + 2] = GetCRC(wdata, bytesToSend + 8 + 1);
            for (k = 0; k < 8 + bytesToSend + 1; k++) { chksum ^= wdata[k]; }
            wdata[8 + bytesToSend + 1] = chksum;

            Comsend(wdata, 0, bytesToSend + 8 + 2);
            sNETDATA.CurrentIndex += bytesToSend;
            sNETDATA.Order += 1;
        }




        private void SendSmrxSig(byte sig)
        {
            byte[] wdata = new byte[300];
            byte chksum = 0;
            int length = 0, k;

            wdata[length++] = 0xAA;
            wdata[length++] = 0x53;
            wdata[length++] = sig;
            wdata[length++] = 6;
            wdata[length++] = 0;
            wdata[length++] = chksum;
            for (k = 0; k < length - 1; k++) { chksum ^= wdata[k]; }
            wdata[length - 1] = chksum;
            //  comm.Send(wdata, length);  //  FT_Write(wdata, 9);
            Comsend(wdata, length);
            setTimer_Response();
            //  txtMsg.AppendText("\r\nSend 0x" + sig.ToString("X2"));


            //   htype.BEAT;
        }

        private void Comsend(byte[] Buff, int Length)
        {
            if (firmwareUpdateOpen) return;
            comm.Send(Buff, Length);
            SetLastCommand(Buff[2]);
            SetLedStatusMrx(false);
            txtHexSendMessage(Buff, Length);
        }

    }




    public class NETDATA
    {
        //    public byte[] wdata = new byte[300];  //pin_number
        public byte[] Data = new byte[10000];  //pin_number
        public byte Order;
        public byte OrderCur;
        public int Length;
        public int LengthPacket;
        public int CurrentIndex;
        public byte End;
        public void init()
        {
            End = 0;
            LengthPacket = 0;
            CurrentIndex = 0;
            Order = 0;
            Length = 0;
            for (int i = 0; i < 10000; i++) Data[i] = 0;
        }
    }
}
