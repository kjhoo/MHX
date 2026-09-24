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
        public stype htype = new stype();
        public Flags sFlag = new Flags();
        public sData hData = new sData();
    }


    public struct INIFile
    {
        public int UDBarcodeInputRangeBegin;//{ get; set; }
        public int UDBarcodeInputRangeEnd;//{ get; set; }

        public string WorkerID;
        public string Plant;
        public string Linenum;
        public string LotNumber;
        public string Lang;

        public string FilenameLast;

        public DateTime dt;

        public string passwordAdmin;

        public uint CumulativeQty;

    }
    public class stype
    {
        public const byte MAXCARD = 64;
        public byte HEADER_BASE = 0;
        public ushort MAXADD = 256;
        public uint MAXBUFFER = 25000;
        public uint RPTSIZE = 10000;
        //  stx,ht300,type,size,body,etx
        public byte HT300 = 0x55;
        //---------------------------------------------------------------
        //           PC <-> Board                                     
        //---------------------------------------------------------------
        public byte STX = 0x02;
        public byte ETX = 0x03;
        public byte HEADER1 = 0xAA;
        public byte HEADER2 = 0x53;

        public byte SDATA = 0xAB;
        public byte ECHO = 0xAC;
        public byte DATAN = 0xAD;
        public byte DATATH = 0xAE;           // Thermistor only
        public byte DATARE = 0xAF;           // Relay only
        public byte OK = 0x4F;
        //   public byte MULTIRX = 0x55;
        public byte STEPLIST = 0x5A;

        /**************************************************************/
        /*           MRX -> HV32BRD                                      */
        /**************************************************************/
        public byte HV32DATA = 0x5B;
        public byte HV32_BRD_CONTROL = 0x5C;
        public byte HV32_BRD_CONTROL_OUT = 0x5D;
        public byte HV32_ONEPIN_CONTROL = 0x5E;
        public byte HV32_BRD_CLEARALL = 0x5F;


        //---------------------------------------------------------------
        //           PC -> Board                                      
        //---------------------------------------------------------------
        public byte START = 0x50;
        public byte STOP = 0x51;   //{0x02,0x01,STOP,0x03};
        public byte STANDARD = 0x52;
        public byte POINTSEARCHSTART = 0x54;
        //  public byte POINTSEARCHSTOP = 0x55;
        public byte USBCONNECT = 0x56;
        public byte USBCONNECTOUT = 0x57;
        public byte CHKMISW = 0x58;
        public byte FINISH = 0x59;
        public byte HV32_ERR = 0x60;
        public byte REQDATA = 0x61;
        public byte CAPZERO = 0x64;     // 빈 치구 커패시터 영점 측정
        public byte CAPCAL = 0x65;      // 골든 샘플 커패시터 이득 보정
        //---------------------------------------------------------------
        //           Board  -> PC                                     
        //---------------------------------------------------------------

        public byte CPASS = 0x10;   //  finish pass
        public byte CFAIL = 0x11;   //  finish fail
        public byte CERROR = 0x12;   //stx,0x11,0x00,ETX
        public byte ERROPEN = 0x13;    //stx,0x13,0x04,0x0034,0x0099,0x0088,ETX
        public byte ERRSHORT = 0x14;   //stx,0x14,0x04,0x0022,0x0066,etx
        public byte ERRIN = 0x15;      //stx,0x15,0x04,0x0011,0x0033,etx
        public byte ERRPU = 0x16;      //stx,0x16,0x04,0x2222,0x4444,etx
        public byte ERRNANO = 0x17;    //stx,0x17,0x0x,,,,,,,,,,,,,,,etx
        public byte POINTSEARCH = 0x18;   //stx,0x18,0x02,0x3322,etx
        public byte CMAXCARD = 0x19;   //stx,0x19,0x02,0x3322,etx
        public byte CRTIMER = 0x1A;   //stx,0x1A,0x02,0x3322,etx
        public byte RSTDISPLAY = 0x1B;   //stx,0x1B,0x02,0x3322,etx
        public byte PASSLINE = 0x1C;   //stx,0x1C,0x04,0x0022,0x0066,etx
        public byte ERRRES = 0x1D;   //stx,0x1C,0x04,0x0022,0x0066,etx
        public byte TEXTT = 0x1E;   //stx,0x1C,0x04,0x0022,0x0066,etx
        public byte TSTART = 0x1F;  //stx,0x78,0x00,ETX
        public byte POINT = 0x20;   //stx,0x78,0x00,ETX
        public byte FCIR = 0x21;    //stx,0x78,0x00,ETX
        public byte FIN = 0x22;     //stx,0x78,0x00,ETX
        public byte FPU = 0x23;     //stx,0x78,0x00,ETX
        public byte FRE = 0x24;     //stx,0x78,0x00,ETX
        public byte FNANO = 0x25;   //stx,0x78,0x00,ETX
        public byte HARNESSR = 0x26;   //remove Harness
        public byte HARNESSI = 0x27;   //Insert Harness 
        public byte ERRSTANDARD = 0x28;   //STANDARD TEST FAIL 
        public byte FINISHSTANDARD = 0x29;   //STANDARD TEST FAIL 
        public byte POINTSTART = 0x2A;   //STANDARD TEST FAIL 
        public byte POINTFINISH = 0x2B;   //STANDARD TEST FAIL 

        //     public byte CIRPASS = 0x2C;   //STANDARD TEST FAIL 
        //     public byte INSPASS = 0x2D;   //STANDARD TEST FAIL 
        //     public byte PUNPASS = 0x2E;   //STANDARD TEST FAIL 
        //     public byte RESPASS = 0x2F;   //STANDARD TEST FAIL 
        //    public byte NANPASS = 0x30;   //STANDARD TEST FAIL 

        public byte MISWRESOLVE = 0x35;
        public byte ERRMISW = 0x36;
        public byte TRESULT = 0x37;   //stx,0x14,0x04,0x0022,0x0066,etx
        public byte STARTLINE = 0x38;
        public byte STARTBYKEY = 0x39;
        //    public byte GOOD1LINE = 0x38;   //1 line test good
        public byte CLOSE = 0x79;
        public byte PF = 0;


        public byte PASS = 0x50;
        public byte FAIL = 0x46;
        public byte OKQ = 0x4F;
        public byte BEAT = 0x7B;
        public byte BEATOK = 0x7C;
        public byte BEATERR = 0x7D;

        public byte CHKBAR = 0x81;  //stx,0x78,0x00,ETX
        public byte BARINPUTMATCHOK = 0x82; //stx,0x78,0x00,ETX
        public byte BARINPUTFAIL = 0x83;
        public byte BARINPUTREADY = 0x84;
        public byte BARINPUT = 0x85;
        public byte TH9310 = 0x86;
        public byte CHECK = 0x87;
        public byte VER = 0x88;

        public ushort MaxPoint = 2048;
        public ushort TimerBeat = 60; //10sec



        //    const char STX = (char)0x02;
        //    const char ETX = (char)0x03; //End Text [응답용Asc]
        const char EOT = (char)0x04; //End of Text[요구용 Asc]
        const char ENQ = (char)0x05; //Enquire[프레임시작코드]
        const char ACK = (char)0x06; //Acknowledge[응답 시작]
        const char NAK = (char)0x15; //Not Acknoledge[에러응답시작]





    }

    public class Flags
    {
        public bool comportOpenFalg;
        public bool comportCloseEvent;
        public bool fileOpen;
        public bool ScanDataRflag;
        public bool ComTH9310OpenFlag;
        //    public bool FinishFlag;
        public bool bEnableBarceFocus;
        //   public bool BarRecFlag;

        public bool fFinishNXTesterFinish;
        //     public bool flagStepStartReady;
        public bool learnflag = false;
        //     public bool recPassFail;
        public bool startFlag;
        public bool BeatBrdOkMrx;
        public bool BeatBrdOkHV32;
        public bool PassOK_CIR;
        public bool PassOK_HV9310;
        public bool PassOK_BarMatched;

        public byte CMaxcard;
        public byte byLastCmd;
        //   public byte byWaitCmd;
        public int TimerBeat;
        public int Timer_Response;
        public int VerFw;
        public int VerHw;
        public bool VersionRflag;
        public string VersionRflagStr;


        public bool isDatagridview1;
        public bool pointflag ;
      //  public bool msgrflag ;
        public int seq;
        public bool flagStepResponseR;
        public string miswire;
        public Flags()
        {
             flagStepResponseR = false;
            seq = 0;
         //   msgrflag = false;
            pointflag = false;
            comportOpenFalg = false;
            fileOpen = false;
            ScanDataRflag = false;
            ComTH9310OpenFlag = false;
            //       FinishFlag = false;
            bEnableBarceFocus = false;

            fFinishNXTesterFinish = false;
            //     flagStepStartReady = false;
            learnflag = false;
            //    recPassFail = false;
            startFlag = false;
            BeatBrdOkMrx = false;
            BeatBrdOkHV32 = false;
            PassOK_CIR = false;
            PassOK_HV9310 = false;
            PassOK_BarMatched = false;
            VersionRflag = false;
            
        }

        public void Clear()
        {
            fileOpen = false;
            ScanDataRflag = false;
            ComTH9310OpenFlag = false;
            //      FinishFlag = false;
            bEnableBarceFocus = false;

            fFinishNXTesterFinish = false;
            //     flagStepStartReady = false;
            learnflag = false;
            //  recPassFail = false;
            startFlag = false;
            //  /    BarRecFlag = false;
            PassOK_CIR = false;
            PassOK_BarMatched = false;
            PassOK_HV9310 = false;
        }
    }



   
    public class sData
    {
        public uint DataSize;
        public ushort Lines;
        public ushort MaxCard;
        public ushort Point;
        public List<ushort> PointA = new List<ushort>();
        public List<ushort> PointB = new List<ushort>();
        public List<float> rValue = new List<float>();
    }
    









}
