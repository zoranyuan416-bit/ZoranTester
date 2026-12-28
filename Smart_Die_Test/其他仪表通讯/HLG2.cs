using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EasyModbus;

namespace Smart_Die_Test
{
    /// <summary>
    /// 松下HLG2测高仪
    /// </summary>
    [Serializable]
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class HLG2
    {
        public enum eHState
        {
            Normal,
            Alarm
        }
        [DisplayName("1.Name")]
        public string Name { get; set; } = "Unnamed";
        [DisplayName("2.Enable")]
        public bool Enable { get; set; } = false;
        [DisplayName("3.PreUnSrecwEnable")]
        public bool PreUnscrewEnable { get; set; } = false;
        [DisplayName("4.UnSrecwEnable")]
        public bool UnscrewEnable { get; set; } = false;
        [DisplayName("5.TightEnable")]
        public bool TightEnable { get; set; } = true;
        [DisplayName("6.IP")]
        public string IP { get; set; } = "192.168.0.6";
        [DisplayName("7.Port")]
        public int Port { get; set; } = 502;
        private object LOCK = new object();
        public HLG2()
        {

        }
        public bool Connect()
        {
            try
            {
                EasyModBus.UpdateClientSetting(IP, Port);
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"HLG2 {IP}_{Port} connect failed :{ex}", $"HLG2 connect failed :{ex}", Color.Red);

                return  false;
            }
            return  true;
        }

        public void Dispose()
        {
            EasyModBus.DisConnect(IP, Convert.ToInt32(Port));
        }

        public eHState GetState()
        {
            if (!Enable) return eHState.Normal;

            return eHState.Normal;
        }

        public double MeasureHigh()
        {
            if (!Enable) return -9999;
            lock (LOCK)
            {
                try
                {
                    var registers = EasyModBus.ReadHoldingRegister(IP, Port, 19, 2);
                    int high = registers[1];
                    int low = registers[0];
                    int measurementRaw = (high << 16) | (low & 0xFFFF);
                    double measurementUm = measurementRaw / 10000.0;//mm
                    return Math.Round(measurementUm, 3);
                }
                catch (Exception ex)
                {
                    return -9999;
                }
            }
        }
    }

    public class EasyModBus
    {
        private static Dictionary<string, ModbusClient> dicModbus = new Dictionary<string, ModbusClient>();
        private static int sleepMs = 300;
        private static int trytimes = 3;
        public static ModbusClient GetModbusClinet(string ipAdr, int port)
        {
            if (dicModbus.ContainsKey(ipAdr))
            {
                return dicModbus[ipAdr];
            }
            //
            var modbusClient = new ModbusClient(ipAdr, port);
            //{
            //    UnitIdentifier = (byte)port,
            //    Baudrate = 19200,
            //    StopBits = StopBits.One,
            //    Parity = Parity.Even,
            //    ConnectionTimeout = 1000,
            //    // NumberOfRetries = 5,
            //};
            //回调
            modbusClient.ReceiveDataChanged += new ModbusClient.ReceiveDataChangedHandler(UpdateReceiveData);
            modbusClient.SendDataChanged += new ModbusClient.SendDataChangedHandler(UpdateSendData);
            modbusClient.ConnectedChanged += new ModbusClient.ConnectedChangedHandler(UpdateConnectedChanged);
            dicModbus.Add(ipAdr, modbusClient);
            return dicModbus[ipAdr];
        }

        static void UpdateReceiveData(object sender)
        {

        }
        static void UpdateSendData(object sender)
        {

        }
        static void UpdateConnectedChanged(object sender)
        {

        }

        public static void UpdateClientSetting(string ipAdr, int Port, int timeout = 300)
        {
            var client = GetModbusClinet(ipAdr, Port);
            if (client != null)
            {
                client.ConnectionTimeout = timeout;
                sleepMs = timeout;
            }
        }

        public static void DisConnect(string ipAdr, int Port)
        {
            if (dicModbus.ContainsKey(ipAdr))
            {
                var client = dicModbus[ipAdr];
                if (client.Connected)
                {
                    client.UnitIdentifier = (byte)Port;
                    client.Disconnect();
                }
            }
        }

        //public static void WriteSingleCoil(string ipAdr, int Port, int regAddr, bool value)
        //{
        //    var clinet = GetModbusClinet(ipAdr, Port);
        //    if (!clinet.Connected)
        //    {
        //        clinet.UnitIdentifier = (byte)Port;
        //        clinet.Connect();
        //    }
        //    lock (clinet)
        //    {
        //        for (int i = 1; i <= trytimes; i++)
        //        {
        //            try
        //            {
        //                clinet.UnitIdentifier = (byte)Port;
        //                clinet.WriteSingleCoil(regAddr, value);
        //                break;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (i == trytimes)
        //                {
        //                    throw ex;
        //                }
        //                System.Threading.Thread.Sleep(sleepMs);
        //                continue;
        //            }
        //        }
        //    }
        //}

        //public static void WriteMultipleCoils(string ipAdr, int Port, int startRegAddr, bool[] values)
        //{
        //    var clinet = GetModbusClinet(ipAdr, Port);
        //    if (!clinet.Connected)
        //    {
        //        clinet.UnitIdentifier = (byte)Port;
        //        clinet.Connect();
        //    }
        //    lock (clinet)
        //    {
        //        for (int i = 1; i <= trytimes; i++)
        //        {
        //            try
        //            {
        //                clinet.UnitIdentifier = (byte)Port;
        //                clinet.WriteMultipleCoils(startRegAddr, values);
        //                break;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (i == trytimes)
        //                {
        //                    throw ex;
        //                }
        //                System.Threading.Thread.Sleep(sleepMs);
        //                continue;
        //            }
        //        }
        //    }
        //}

        //public static bool[] ReadCoils(string ipAdr, int Port, int startRegAddr, int quantity)
        //{
        //    var clinet = GetModbusClinet(ipAdr, Port);
        //    if (!clinet.Connected)
        //    {
        //        clinet.UnitIdentifier = (byte)Port;
        //        clinet.Connect();
        //    }
        //    lock (clinet)
        //    {
        //        for (int i = 1; i <= trytimes; i++)
        //        {
        //            try
        //            {
        //                clinet.UnitIdentifier = (byte)Port;
        //                return clinet.ReadCoils(startRegAddr, quantity);
        //            }
        //            catch (Exception ex)
        //            {
        //                if (i == trytimes)
        //                {
        //                    throw ex;
        //                }
        //                System.Threading.Thread.Sleep(sleepMs);
        //                continue;
        //            }

        //        }
        //        return new bool[] { };
        //    }
        //}




        //public static void WriteHoldingRegister(string ipAdr, int Port, int startRegAddr, int[] values)
        //{
        //    var clinet = GetModbusClinet(ipAdr, Port);
        //    if (!clinet.Connected)
        //    {
        //        clinet.UnitIdentifier = (byte)Port;
        //        clinet.Connect();
        //    }
        //    lock (clinet)
        //    {
        //        for (int i = 1; i <= trytimes; i++)
        //        {
        //            try
        //            {
        //                clinet.UnitIdentifier = (byte)Port;
        //                clinet.WriteMultipleRegisters(startRegAddr, values);
        //                break;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (i == trytimes)
        //                {
        //                    throw ex;
        //                }
        //                System.Threading.Thread.Sleep(sleepMs);
        //                continue;
        //            }
        //        }
        //    }
        //}

        public static int[] ReadHoldingRegister(string ipAdr, int Port, int startRegAddr, int quantity)
        {
            int[] resp = new int[quantity];
            var clinet = GetModbusClinet(ipAdr, Port);
            if (!clinet.Connected)
            {
                clinet.UnitIdentifier = (byte)Port;
                clinet.Connect();
            }
            lock (clinet)
            {
                for (int i = 1; i <= trytimes; i++)
                {
                    try
                    {
                        resp = new int[quantity];
                        clinet.UnitIdentifier = (byte)Port;
                        if (quantity > 123)
                        {
                            int count = quantity / 123 + 1;
                            for (int qty = 0; qty < count; qty++)
                            {
                                clinet.ReadHoldingRegisters(startRegAddr, quantity - 123 * qty).CopyTo(resp, qty * 123);
                                System.Threading.Thread.Sleep(sleepMs);
                            }
                        }
                        else
                        {
                            clinet.ReadHoldingRegisters(startRegAddr, quantity).CopyTo(resp, 0);
                        }
                        return resp;
                    }
                    catch (Exception ex)
                    {
                        if (i == trytimes)
                        {
                            //throw ex;
                        }
                        System.Threading.Thread.Sleep(sleepMs);
                        continue;
                    }
                }
                return new int[] { };
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ipAdr"></param>
        /// <param name="Port"></param>
        /// <param name="startRegAddr"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        //public static int[] ReadInputRegister(string ipAdr, int Port, int startRegAddr, int quantity)
        //{
        //    int[] resp = new int[quantity];
        //    var clinet = GetModbusClinet(ipAdr, Port);
        //    if (!clinet.Connected)
        //    {
        //        clinet.UnitIdentifier = (byte)Port;
        //        clinet.Connect();
        //    }
        //    lock (clinet)
        //    {
        //        for (int i = 1; i <= trytimes; i++)
        //        {
        //            try
        //            {
        //                resp = new int[quantity];
        //                clinet.UnitIdentifier = (byte)Port;
        //                if (quantity > 123)
        //                {
        //                    int count = quantity / 123 + 1;
        //                    for (int qty = 0; qty < count; qty++)
        //                    {
        //                        clinet.ReadInputRegisters(startRegAddr, quantity - 123 * qty).CopyTo(resp, qty * 123);
        //                        System.Threading.Thread.Sleep(sleepMs);
        //                    }
        //                }
        //                else
        //                {
        //                    clinet.ReadInputRegisters(startRegAddr, quantity).CopyTo(resp, 0);
        //                }
        //                return resp;
        //            }
        //            catch (Exception ex)
        //            {
        //                if (i == trytimes)
        //                {
        //                    throw ex;
        //                }
        //                System.Threading.Thread.Sleep(sleepMs);
        //                continue;
        //            }
        //        }
        //        return new int[] { };
        //    }
        //}

        ///// <summary>
        ///// 读取离散量输入  Function: 02 Input Status(1x)
        ///// </summary>
        ///// <param name="ipAdr"></param>
        ///// <param name="Port"></param>
        ///// <param name="startRegAddr"></param>
        ///// <param name="quantity"></param>
        ///// <returns></returns>
        //public static bool[] ReadDiscreteInputs(string ipAdr, int Port, int startRegAddr, int quantity)
        //{
        //    var clinet = GetModbusClinet(ipAdr, Port);
        //    if (!clinet.Connected)
        //    {
        //        clinet.UnitIdentifier = (byte)Port;
        //        clinet.Connect();
        //    }
        //    lock (clinet)
        //    {
        //        for (int i = 1; i <= trytimes; i++)
        //        {
        //            try
        //            {
        //                clinet.UnitIdentifier = (byte)Port;
        //                return clinet.ReadDiscreteInputs(startRegAddr, quantity);
        //            }
        //            catch (Exception ex)
        //            {
        //                if (i == trytimes)
        //                {
        //                    throw ex;
        //                }
        //                System.Threading.Thread.Sleep(sleepMs);
        //                continue;
        //            }

        //        }
        //        return new bool[] { };
        //    }
        //}




    }


}
