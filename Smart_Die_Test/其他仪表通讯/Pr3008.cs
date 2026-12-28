using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
  public  class Pr3008
    {
        private byte[] crcHi = new byte[]
{
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64,
        1,
        192,
        128,
        65,
        1,
        192,
        128,
        65,
        0,
        193,
        129,
        64
};
        private byte[] crcLo = new byte[]
        {
        0,
        192,
        193,
        1,
        195,
        3,
        2,
        194,
        198,
        6,
        7,
        199,
        5,
        197,
        196,
        4,
        204,
        12,
        13,
        205,
        15,
        207,
        206,
        14,
        10,
        202,
        203,
        11,
        201,
        9,
        8,
        200,
        216,
        24,
        25,
        217,
        27,
        219,
        218,
        26,
        30,
        222,
        223,
        31,
        221,
        29,
        28,
        220,
        20,
        212,
        213,
        21,
        215,
        23,
        22,
        214,
        210,
        18,
        19,
        211,
        17,
        209,
        208,
        16,
        240,
        48,
        49,
        241,
        51,
        243,
        242,
        50,
        54,
        246,
        247,
        55,
        245,
        53,
        52,
        244,
        60,
        252,
        253,
        61,
        byte.MaxValue,
        63,
        62,
        254,
        250,
        58,
        59,
        251,
        57,
        249,
        248,
        56,
        40,
        232,
        233,
        41,
        235,
        43,
        42,
        234,
        238,
        46,
        47,
        239,
        45,
        237,
        236,
        44,
        228,
        36,
        37,
        229,
        39,
        231,
        230,
        38,
        34,
        226,
        227,
        35,
        225,
        33,
        32,
        224,
        160,
        96,
        97,
        161,
        99,
        163,
        162,
        98,
        102,
        166,
        167,
        103,
        165,
        101,
        100,
        164,
        108,
        172,
        173,
        109,
        175,
        111,
        110,
        174,
        170,
        106,
        107,
        171,
        105,
        169,
        168,
        104,
        120,
        184,
        185,
        121,
        187,
        123,
        122,
        186,
        190,
        126,
        127,
        191,
        125,
        189,
        188,
        124,
        180,
        116,
        117,
        181,
        119,
        183,
        182,
        118,
        114,
        178,
        179,
        115,
        177,
        113,
        112,
        176,
        80,
        144,
        145,
        81,
        147,
        83,
        82,
        146,
        150,
        86,
        87,
        151,
        85,
        149,
        148,
        84,
        156,
        92,
        93,
        157,
        95,
        159,
        158,
        94,
        90,
        154,
        155,
        91,
        153,
        89,
        88,
        152,
        136,
        72,
        73,
        137,
        75,
        139,
        138,
        74,
        78,
        142,
        143,
        79,
        141,
        77,
        76,
        140,
        68,
        132,
        133,
        69,
        135,
        71,
        70,
        134,
        130,
        66,
        67,
        131,
        65,
        129,
        128,
        64
        };
       public SerialPort sp = new SerialPort();
        string _ComPort = "";
        public void InitialHumTepPort(string ComPort)
        {
            sp.BaudRate = 9600;
            sp.DataBits = 8;
            sp.Handshake = Handshake.None;
            sp.Parity = Parity.None;
            sp.PortName = ComPort;
            sp.StopBits = StopBits.One;
            _ComPort = ComPort;
            sp.Open();
        }
        public byte[] ReadRegister(ushort add, ushort start, ushort count)
        {
            if (sp.IsOpen == false)
            {
                InitialHumTepPort(_ComPort);
            }
            byte[] array = new byte[8];
            array[0] = byte.Parse(add.ToString());
            array[1] = 3;
            array[2] = (byte)(start >> 8);
            array[3] = (byte)(start & 255);
            array[4] = (byte)(count >> 8);
            array[5] = (byte)(count & 255);
            byte[] array2 = calculateCRC(ref array, 6);
            if (array2 == null || array2.Length < 2)
            {
                array2 = new byte[2];
            }
            array[6] = array2[0];
            array[7] = array2[1];
            return array;
        }
        public byte[] calculateCRC(ref byte[] messageArray, int dataLength)
        {
            byte b = byte.MaxValue;
            byte b2 = byte.MaxValue;
            byte[] array = new byte[3];
            byte[] array2 = array;
            int num = 0;
            while (dataLength > 0)
            {
                int num2 = (int)(b2 ^ messageArray[num]);
                b2 = Convert.ToByte((int)(b ^ this.crcHi[num2]));
                b = this.crcLo[num2];
                num++;
                dataLength--;
            }
            array2[0] = b2;
            array2[1] = b;
            return array2;
        }
        private int writePort(byte[] cmd, ref byte[] buff, int retLen, int timeout)
        {
            int result;
            if (sp == null)
            {
                result = 0;
            }
            else if (!sp.IsOpen)
            {
                result = 0;
            }
            else
            {
                lock (sp)
                {
                    int num = 0;
                    sp.DtrEnable = true;
                    sp.DiscardOutBuffer();
                    sp.DiscardInBuffer();
                    sp.Write(cmd, 0, cmd.Length);
                    int bytesToRead;
                    do
                    {
                        bytesToRead = sp.BytesToRead;
                        Thread.Sleep(20);
                        num++;
                        if (num >= timeout || retLen == bytesToRead)
                        {
                            break;
                        }
                    }
                    while (bytesToRead <= retLen);
                    if (bytesToRead > 0)
                    {
                        buff = new byte[bytesToRead];
                        sp.Read(buff, 0, bytesToRead);
                        result = bytesToRead;
                    }
                    else
                    {
                        result = 0;
                    }
                }
            }
            return result;
        }
        public bool checkCRC(ref byte[] messageToCheck, int numberOfBytes)
        {
            byte[] array = this.calculateCRC(ref messageToCheck, numberOfBytes - 2);
            return array[0] == messageToCheck[numberOfBytes - 2] && array[1] == messageToCheck[numberOfBytes - 1];
        }

        public void ReadRs485Value(ushort add, ref double TempValue, ref double HumiValue)
        {
            byte[] cmd = new byte[6];
            cmd = ReadRegister(add, 0, 6);
            byte[] array = new byte[17];
            int num = writePort(cmd, ref array, 17, 100);
            Thread.Sleep(20);
            if (array != null && array.Length == 17)
            {
                if (checkCRC(ref array, array.Length))
                {
                    ushort Tmpnum = (ushort)(array[3] & 127);
                    Tmpnum = (ushort)(Tmpnum << 8);
                    Tmpnum |= (ushort)array[4];
                    HumiValue = (float)Tmpnum;
                    HumiValue /= 10f;


                    float num2;
                    if ((array[5] & 240) == 240)
                    {
                        num = (ushort)(((int)array[5] << 8) + (int)array[6]);
                        num2 = (float)((int)num - 65536);
                    }
                    else
                    {
                        num = (ushort)(((int)array[5] << 8) + (int)array[6]);
                        num2 = (float)num;
                    }
                    TempValue = num2 / 10f;

                }
            }
        }
    }
}
