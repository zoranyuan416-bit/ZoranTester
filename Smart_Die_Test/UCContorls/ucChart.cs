using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZedGraph;

namespace Smart_Die_Test
{
    public partial class ucChart : UserControl
    {
        private GraphPane myPane;
        public ucChart()
        {
            InitializeComponent();
            myPane = this.zedGraphControl1.GraphPane;
            myPane.YAxis.MajorGrid.IsVisible = true;
            //设置竖直参考线
            myPane.XAxis.MajorGrid.IsVisible = true;
        }

        public void SaveImage(string ImageName)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(ImageName)) return;
                zedGraphControl1.GraphPane.GetImage().Save(ImageName);
            }
            catch (Exception ex)
            {
            }
        }

        public void InitialPanel()
        {
            zedGraphControl1.GraphPane.CurveList.Clear();
            zedGraphControl1.GraphPane.Y2AxisList.Add("SE  [W/A]");
            zedGraphControl1.GraphPane.Y2AxisList.Add("Rd  [ohm]");
            //zedGraphControl1.GraphPane.Y2AxisList.Add("Imod  [mA]");
            zedGraphControl1.GraphPane.Y2Axis.IsVisible = true;
            zedGraphControl1.GraphPane.Y2AxisList[1].IsVisible = true;
            zedGraphControl1.GraphPane.Y2AxisList[2].IsVisible = true;
            //zedGraphControl1.GraphPane.Y2AxisList[3].IsVisible = true;

            zedGraphControl1.GraphPane.XAxis.Title.Text = "If  [mA]";
            zedGraphControl1.GraphPane.YAxis.Title.Text = "Vf  [V]";
            zedGraphControl1.GraphPane.YAxis.Scale.Min = 0;
            zedGraphControl1.GraphPane.Y2AxisList[0].Title.Text = "Po  [mW]";
            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = 0;
        }

        public void InitialFFPPanel()
        {
            zedGraphControl1.GraphPane.CurveList.Clear();
            zedGraphControl1.GraphPane.XAxis.Title.Text = "Position  [°]";
            zedGraphControl1.GraphPane.YAxis.Title.Text = "ReadValue  []";
            zedGraphControl1.GraphPane.Y2AxisList[0].Title.Text = "FitValue  []";
            zedGraphControl1.GraphPane.Y2Axis.IsVisible = true;

        }


        public void InitialLIVBILPanel()
        {
            zedGraphControl1.GraphPane.XAxis.Title.Text = "If  [mA]";
            zedGraphControl1.GraphPane.YAxis.Title.Text = "Vf  [V]";
            zedGraphControl1.GraphPane.YAxis.Scale.Min = 0;
            zedGraphControl1.GraphPane.Y2AxisList[0].Title.Text = "Mpd  [mA]";
            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = 0;
            zedGraphControl1.GraphPane.Y2Axis.IsVisible = true;
            //zedGraphControl1.GraphPane.Y2AxisList.Add("SE  []");
            //zedGraphControl1.GraphPane.Y2AxisList[1].IsVisible = true;
        }


        public void InitialPanel1()
        {
            zedGraphControl1.GraphPane.CurveList.Clear();
            zedGraphControl1.GraphPane.XAxis.Title.Text = "WaveLength  [nm]";
            zedGraphControl1.GraphPane.YAxis.Title.Text = "Power  [dBm]";
        }


        public void InitialSOAPanel()
        {

            zedGraphControl1.GraphPane.CurveList.Clear();
            // zedGraphControl1.GraphPane.Y2AxisList[3].IsVisible = false;

            zedGraphControl1.GraphPane.XAxis.Title.Text = "If  [mA]";
            zedGraphControl1.GraphPane.YAxis.Title.Text = "Vf  [V]";
            // zedGraphControl1.GraphPane.YAxis.Scale.Min = 0;

            zedGraphControl1.GraphPane.Y2AxisList[0].Title.Text = "Po  [mW]";
            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = 0;
            zedGraphControl1.GraphPane.Y2AxisList.Add("BPo  [mW]");
            zedGraphControl1.GraphPane.Y2Axis.IsVisible = true;
            zedGraphControl1.GraphPane.Y2AxisList[1].IsVisible = true;
        }


        public void InitialEA_PDPanel()
        {
            zedGraphControl1.GraphPane.CurveList.Clear();
            zedGraphControl1.GraphPane.XAxis.Scale.IsReverse = true;
            zedGraphControl1.GraphPane.XAxis.Title.Text = "Vm  [V]";
            zedGraphControl1.GraphPane.YAxis.Title.Text = "Imod  [mA]";
            zedGraphControl1.GraphPane.Y2AxisList[0].Title.Text = "Po  [mW]";
            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = 0;
            zedGraphControl1.GraphPane.Y2AxisList.Add("ATT  [dB]");
            zedGraphControl1.GraphPane.Y2Axis.IsVisible = true;
            zedGraphControl1.GraphPane.Y2AxisList[1].IsVisible = true;

            zedGraphControl1.GraphPane.Y2AxisList.Add("Dex  [W/V]");
            zedGraphControl1.GraphPane.Y2AxisList[2].IsVisible = true;

            zedGraphControl1.GraphPane.Y2AxisList.Add("Rm  [ohm]");
            zedGraphControl1.GraphPane.Y2AxisList[3].IsVisible = true;
        }


        public void RD_InitialIRPanel()
        {
            zedGraphControl1.GraphPane.CurveList.Clear();
            zedGraphControl1.GraphPane.XAxis.Title.Text = "Count";
            zedGraphControl1.GraphPane.YAxis.Title.Text = "LDCurrent(nA)";
            zedGraphControl1.GraphPane.Y2AxisList[0].Title.Text = "EACurrent(nA)";
            zedGraphControl1.GraphPane.Y2Axis.IsVisible = true;
        }

        public void RD_InitialSOAPanel()
        {

            zedGraphControl1.GraphPane.CurveList.Clear();

            zedGraphControl1.GraphPane.XAxis.Title.Text = "Current(mA)";
            zedGraphControl1.GraphPane.YAxis.Title.Text = "Voltage(V)";

            zedGraphControl1.GraphPane.Y2AxisList[0].Title.Text = "Power(mW)";
            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = 0;
            zedGraphControl1.GraphPane.Y2AxisList.Add("RearPower(mW)");
            zedGraphControl1.GraphPane.Y2Axis.IsVisible = true;
            zedGraphControl1.GraphPane.Y2AxisList[1].IsVisible = true;
        }


        public void RD_InitialEA_PDPanel()
        {
            zedGraphControl1.GraphPane.CurveList.Clear();

            zedGraphControl1.GraphPane.XAxis.Title.Text = "Voltage(V)";
            zedGraphControl1.GraphPane.YAxis.Title.Text = "Current(mA)";

            zedGraphControl1.GraphPane.Y2AxisList[0].Title.Text = "Power";
            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = 0;
            zedGraphControl1.GraphPane.Y2AxisList.Add("RearPower(mW)");
            zedGraphControl1.GraphPane.Y2Axis.IsVisible = true;
            zedGraphControl1.GraphPane.Y2AxisList[1].IsVisible = true;
        }
        public void RD_InitialPanel()
        {

            zedGraphControl1.GraphPane.CurveList.Clear();
            zedGraphControl1.GraphPane.Y2AxisList.Add("RearPower(mW)");
            zedGraphControl1.GraphPane.Y2AxisList.Add("Rd");
            zedGraphControl1.GraphPane.Y2AxisList.Add("SE");
            zedGraphControl1.GraphPane.Y2Axis.IsVisible = true;

            zedGraphControl1.GraphPane.Y2AxisList[1].IsVisible = true;
            zedGraphControl1.GraphPane.Y2AxisList[2].IsVisible = false;
            zedGraphControl1.GraphPane.Y2AxisList[3].IsVisible = false;



            zedGraphControl1.GraphPane.XAxis.Title.Text = "Current(mA)";

            zedGraphControl1.GraphPane.YAxis.Title.Text = "Voltage(mV)";
            zedGraphControl1.GraphPane.YAxis.Scale.Min = 0;
            zedGraphControl1.GraphPane.Y2AxisList[0].Title.Text = "Power(mW)";
            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = 0;
        }
        public void RD_InitialPanel1()
        {
            zedGraphControl1.GraphPane.CurveList.Clear();
            zedGraphControl1.GraphPane.XAxis.Title.Text = "WaveLength(nm)";
            zedGraphControl1.GraphPane.YAxis.Title.Text = "Power(dBm)";

        }



        public void UpdateMultiLinesChart(string ImageName, string Index, List<double[]> WLList, List<double[]> Power, List<bool> IsShow = null, string Titile = "", string AxisName = "WL  [nm]", string AxisYName = "Power  [dBm]")
        {
            try
            {
                this.BeginInvoke(new MethodInvoker(() =>
                {
                    zedGraphControl1.GraphPane.CurveList.Clear();
                    zedGraphControl1.GraphPane.XAxis.Title.Text = AxisName;
                    double MaxWl = 0;
                    double MinWl = 0;
                    try
                    {
                        MaxWl = WLList[0].Max();
                        MinWl = WLList[0].Min();
                        for (int i = 1; i < WLList.Count; i++)
                        {
                            double WlMax = WLList[i].Max();
                            double wlMin = WLList[i].Min();
                            if (WlMax > MaxWl)
                                MaxWl = WlMax;
                            if (wlMin < MinWl)
                                MinWl = wlMin;
                        }
                    }
                    catch
                    { }
                    zedGraphControl1.GraphPane.YAxis.Title.Text = AxisYName;
                    zedGraphControl1.GraphPane.Title.Text = Titile + Index;
                    for (int i = 0; i < WLList.Count; i++)
                    {
                        Color SetColor = Color.Red;
                        switch (i)
                        {
                            case 0: SetColor = Color.Red; break;
                            case 1: SetColor = Color.Black; break;
                            case 2: SetColor = Color.Green; break;
                            case 3: SetColor = Color.Orange; break;
                            case 4: SetColor = Color.Purple; break;
                        }
                        zedGraphControl1.GraphPane.AddCurve("Spectrum" + Index, WLList[i], Power[i], SetColor, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.YAxisList[0].Scale.Min = -100;
                        zedGraphControl1.GraphPane.YAxisList[0].Scale.Max = 10;
                        zedGraphControl1.GraphPane.XAxis.Scale.Max = MaxWl;
                        zedGraphControl1.GraphPane.XAxis.Scale.Min = MinWl;

                        zedGraphControl1.GraphPane.CurveList[i].IsVisible = true;
                    }

                    zedGraphControl1.AxisChange();
                    zedGraphControl1.Invalidate();
                    if (string.IsNullOrEmpty(ImageName) == false)
                        SaveImage(ImageName);
                }));
            }
            catch (Exception ex)
            {
            }
        }
        public void Update_Chart(IfSweepGraphModel LIVGraph, string ImageName, string index, double[] Array_Current, double[] Array_Power, double[] Array_Voltage, double[] Array_RearPower, double[] SePoint, double[] _2DData)
        {
            try
            {
                this.BeginInvoke(new MethodInvoker(() =>
                {

                    zedGraphControl1.GraphPane.CurveList.Clear();
                    zedGraphControl1.GraphPane.Title.Text = index;
                    zedGraphControl1.GraphPane.AddCurve("Vf", Array_Current, Array_Voltage, Color.Green, ZedGraph.SymbolType.None);
                    zedGraphControl1.GraphPane.AddCurve("Po", Array_Current, Array_Power, Color.Red, ZedGraph.SymbolType.None);
                    zedGraphControl1.GraphPane.AddCurve("Rd", Array_Current, _2DData, Color.SkyBlue, ZedGraph.SymbolType.None);
                    zedGraphControl1.GraphPane.AddCurve("SE", Array_Current, SePoint, Color.Black, ZedGraph.SymbolType.None);

                    zedGraphControl1.GraphPane.CurveList[1].IsY2Axis = true;
                    zedGraphControl1.GraphPane.CurveList[2].IsVisible = true;
                    zedGraphControl1.GraphPane.CurveList[2].IsY2Axis = true;
                    zedGraphControl1.GraphPane.CurveList[2].YAxisIndex = 2;

                    zedGraphControl1.GraphPane.CurveList[3].IsVisible = true;
                    zedGraphControl1.GraphPane.CurveList[3].IsY2Axis = true;
                    zedGraphControl1.GraphPane.CurveList[3].YAxisIndex = 1;


                    try
                    {
                        if (LIVGraph != null)
                        {
                            zedGraphControl1.GraphPane.XAxis.Scale.MajorStep = LIVGraph.LdCurDiv;
                            zedGraphControl1.GraphPane.XAxis.Scale.Min = 0;
                            zedGraphControl1.GraphPane.XAxis.Scale.Max = LIVGraph.LdCurDiv * LIVGraph.LdCurScale;

                            zedGraphControl1.GraphPane.YAxis.Scale.MajorStep = LIVGraph.VfDiv;
                            zedGraphControl1.GraphPane.YAxis.Scale.Min = 0;
                            zedGraphControl1.GraphPane.YAxis.Scale.Max = LIVGraph.VfDiv * LIVGraph.VfScale;

                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.MajorStep = LIVGraph.PoDiv;
                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = 0;
                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = LIVGraph.PoDiv * LIVGraph.PoScale;


                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.MajorStep = LIVGraph.SeDiv;
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = 0;
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = LIVGraph.SeDiv * LIVGraph.SeScale;


                            zedGraphControl1.GraphPane.Y2AxisList[2].Scale.MajorStep = LIVGraph.RdDiv;
                            zedGraphControl1.GraphPane.Y2AxisList[2].Scale.Min = 0;
                            zedGraphControl1.GraphPane.Y2AxisList[2].Scale.Max = LIVGraph.RdDiv * LIVGraph.RdScale;

                        }
                    }
                    catch
                    { }

                    myPane.Chart.Fill = new Fill(Color.White, Color.White, 1.0f);

                    zedGraphControl1.AxisChange();
                    zedGraphControl1.Invalidate();
                    SaveImage(ImageName);

                }));
            }
            catch (Exception ex)
            {
                throw new Exception("Show LIV Chart error_" + ex.Message);
            }


        }
        public void Update_BILChart(IfSweepGraphModel LIVGraph, string ImageName, string index, double[] Array_Current, double[] Array_Power, double[] Array_Voltage, double[] Array_RearPower, double[] SePoint, double[] _2DData)
        {
            try
            {
                this.BeginInvoke(new MethodInvoker(() =>
                {
                    try
                    {
                        zedGraphControl1.GraphPane.CurveList.Clear();
                        zedGraphControl1.GraphPane.Title.Text = (index);
                        zedGraphControl1.GraphPane.AddCurve("Vf", Array_Current, Array_Voltage, Color.Green, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("Mpd", Array_Current, Array_RearPower, Color.Red, ZedGraph.SymbolType.None);
                        //zedGraphControl1.GraphPane.AddCurve("SE", Array_Current, SePoint, Color.Black, ZedGraph.SymbolType.None);
                        //zedGraphControl1.GraphPane.CurveList[2].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[1].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[1].YAxisIndex = 0;
                        //zedGraphControl1.GraphPane.CurveList[2].YAxisIndex = 1;

                        try
                        {
                            if (LIVGraph != null)
                            {
                                zedGraphControl1.GraphPane.XAxis.Scale.MajorStep = LIVGraph.LdCurDiv;
                                zedGraphControl1.GraphPane.XAxis.Scale.Min = 0;
                                zedGraphControl1.GraphPane.XAxis.Scale.Max = LIVGraph.LdCurDiv * LIVGraph.LdCurScale;

                                zedGraphControl1.GraphPane.YAxis.Scale.MajorStep = LIVGraph.VfDiv;
                                zedGraphControl1.GraphPane.YAxis.Scale.Min = 0;
                                zedGraphControl1.GraphPane.YAxis.Scale.Max = LIVGraph.VfDiv * LIVGraph.VfScale;

                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.MajorStep = LIVGraph.RearPoDiv;
                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = 0;
                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = LIVGraph.RearPoDiv * LIVGraph.RearPoScale;

                                //zedGraphControl1.GraphPane.Y2AxisList[1].Scale.MajorStep = LIVGraph.RearSeDiv;
                                //zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = 0;
                                //zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = LIVGraph.RearSeDiv * LIVGraph.RearSeScale;
                            }
                        }
                        catch
                        { }


                        myPane.Chart.Fill = new Fill(Color.White, Color.White, 1.0f);

                        zedGraphControl1.AxisChange();
                        zedGraphControl1.Invalidate();
                        SaveImage(ImageName);
                    }
                    catch (Exception ex)
                    {

                    }

                }));
            }
            catch (Exception ex)
            {

            }


        }

        public void Update_ChartWithEACur(IfSweepGraphModel LIVGraph, string ImageName, string index, double[] Array_Current, double[] Array_Power, double[] Array_Voltage, double[] Array_RearPower, double[] SePoint, double[] _2DData, double[] EACur)
        {
            try
            {
                this.BeginInvoke(new MethodInvoker(() =>
                {
                    try
                    {
                        zedGraphControl1.GraphPane.CurveList.Clear();
                        zedGraphControl1.GraphPane.Title.Text = (index);
                        zedGraphControl1.GraphPane.AddCurve("Vf", Array_Current, Array_Voltage, Color.Green, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("Po", Array_Current, Array_Power, Color.Red, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("SE", Array_Current, SePoint, Color.Black, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("Rd", Array_Current, _2DData, Color.SkyBlue, ZedGraph.SymbolType.None);
                        //zedGraphControl1.GraphPane.AddCurve("Imd", Array_Current, EACur, Color.Orange, ZedGraph.SymbolType.None);

                        zedGraphControl1.GraphPane.CurveList[1].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[1].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[1].YAxisIndex = 0;

                        zedGraphControl1.GraphPane.CurveList[2].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[2].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[2].YAxisIndex = 1;

                        zedGraphControl1.GraphPane.CurveList[3].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[3].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[3].YAxisIndex = 2;

                        //zedGraphControl1.GraphPane.CurveList[4].IsVisible = true;
                        //zedGraphControl1.GraphPane.CurveList[4].IsY2Axis = true;
                        //zedGraphControl1.GraphPane.CurveList[4].YAxisIndex = 3;

                        try
                        {
                            if (LIVGraph != null)
                            {
                                zedGraphControl1.GraphPane.XAxis.Scale.MajorStep = LIVGraph.LdCurDiv;
                                zedGraphControl1.GraphPane.XAxis.Scale.Min = 0;
                                zedGraphControl1.GraphPane.XAxis.Scale.Max = LIVGraph.LdCurDiv * LIVGraph.LdCurScale;

                                zedGraphControl1.GraphPane.YAxis.Scale.MajorStep = LIVGraph.VfDiv;
                                zedGraphControl1.GraphPane.YAxis.Scale.Min = 0;
                                zedGraphControl1.GraphPane.YAxis.Scale.Max = LIVGraph.VfDiv * LIVGraph.VfScale;

                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.MajorStep = LIVGraph.PoDiv;
                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = 0;
                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = LIVGraph.PoDiv * LIVGraph.PoScale;


                                zedGraphControl1.GraphPane.Y2AxisList[1].Scale.MajorStep = LIVGraph.SeDiv;
                                zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = 0;
                                zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = LIVGraph.SeDiv * LIVGraph.SeScale;


                                zedGraphControl1.GraphPane.Y2AxisList[2].Scale.MajorStep = LIVGraph.RdDiv;
                                zedGraphControl1.GraphPane.Y2AxisList[2].Scale.Min = 0;
                                zedGraphControl1.GraphPane.Y2AxisList[2].Scale.Max = LIVGraph.RdDiv * LIVGraph.RdScale;

                                //zedGraphControl1.GraphPane.Y2AxisList[3].Scale.Min = 0;
                                //zedGraphControl1.GraphPane.Y2AxisList[3].Scale.MajorStep = LIVGraph.EACurDiv;
                                //zedGraphControl1.GraphPane.Y2AxisList[3].Scale.Max = LIVGraph.EACurDiv * LIVGraph.EACurScale;
                                //zedGraphControl1.GraphPane.Y2AxisList[3].IsVisible = false;
                                //zedGraphControl1.GraphPane.CurveList[4].IsVisible = false;

                            }
                        }
                        catch
                        { }

                        myPane.Chart.Fill = new Fill(Color.White, Color.White, 1.0f);
                        zedGraphControl1.AxisChange();
                        zedGraphControl1.Invalidate();
                    }
                    catch (Exception ex)
                    {
                    }

                }));
            }
            catch (Exception ex)
            {

            }


        }

        public void Update_EAChart(EASweepGraphModel EAGraph, string index, double[] Array_Current, double[] Array_Power, double[] Array_RearPower, double[] Array_Voltage, double[] SePoint, double[] LD_Rd, double[] EA_Rd, double[] ATT)
        {
            try
            {
                this.BeginInvoke(new MethodInvoker(() =>
                {
                    try
                    {
                        zedGraphControl1.GraphPane.CurveList.Clear();
                        zedGraphControl1.GraphPane.Title.Text = (index);
                        zedGraphControl1.GraphPane.AddCurve("Imd", Array_Voltage, Array_Current, Color.Green, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("Po", Array_Voltage, Array_Power, Color.Red, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("ATT", Array_Voltage, ATT, Color.Orange, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("Dex", Array_Voltage, SePoint, Color.Black, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("Rm", Array_Voltage, EA_Rd, Color.SkyBlue, ZedGraph.SymbolType.None);

                        zedGraphControl1.GraphPane.CurveList[1].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[1].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[1].YAxisIndex = 0;

                        zedGraphControl1.GraphPane.CurveList[2].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[2].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[2].YAxisIndex = 1;

                        zedGraphControl1.GraphPane.CurveList[3].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[3].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[3].YAxisIndex = 2;

                        zedGraphControl1.GraphPane.CurveList[4].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[4].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[4].YAxisIndex = 3;


                        if (Array_Power.Min() > 0)
                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = Array_Power.Min() * 0.9;
                        else
                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = Array_Power.Min() * 1.1;

                        if (Array_Power.Max() > 0)
                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = Array_Power.Max() * 1.1;
                        else
                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = Array_Power.Max() * 0.9;

                        if (ATT.Min() > 0)
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = ATT.Min() * 0.9;
                        else
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = ATT.Min() * 1.1;

                        if (ATT.Max() > 0)
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = ATT.Max() * 1.1;
                        else
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = ATT.Max() * 0.9;

                        if (SePoint.Min() > 0)
                            zedGraphControl1.GraphPane.Y2AxisList[2].Scale.Min = SePoint.Min() * 0.9;
                        else
                            zedGraphControl1.GraphPane.Y2AxisList[2].Scale.Min = SePoint.Min() * 1.1;

                        if (SePoint.Max() > 0)
                            zedGraphControl1.GraphPane.Y2AxisList[2].Scale.Max = SePoint.Max() * 1.1;
                        else
                            zedGraphControl1.GraphPane.Y2AxisList[2].Scale.Max = SePoint.Max() * 0.9;

                        if (EA_Rd.Min() > 0)
                            zedGraphControl1.GraphPane.Y2AxisList[3].Scale.Min = EA_Rd.Min() * 0.9;
                        else
                            zedGraphControl1.GraphPane.Y2AxisList[3].Scale.Min = EA_Rd.Min() * 1.1;

                        if (EA_Rd.Max() > 0)
                            zedGraphControl1.GraphPane.Y2AxisList[3].Scale.Max = EA_Rd.Max() * 1.1;
                        else
                            zedGraphControl1.GraphPane.Y2AxisList[3].Scale.Max = EA_Rd.Max() * 0.9;

                        if (EAGraph != null)
                        {
                            try
                            {
                                zedGraphControl1.GraphPane.XAxis.Scale.MajorStep = EAGraph.VfDiv;
                                zedGraphControl1.GraphPane.XAxis.Scale.Min = EAGraph.VfDiv * EAGraph.VfScale;
                                zedGraphControl1.GraphPane.XAxis.Scale.Max = Array_Voltage.Max();

                                zedGraphControl1.GraphPane.YAxis.Scale.MajorStep = EAGraph.EACurDiv;
                                zedGraphControl1.GraphPane.YAxis.Scale.Min = 0;
                                zedGraphControl1.GraphPane.YAxis.Scale.Max = EAGraph.EACurDiv * EAGraph.EACurScale;

                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.MajorStep = EAGraph.PoDiv;
                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = 0;
                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = EAGraph.PoDiv * EAGraph.PoScale;

                                zedGraphControl1.GraphPane.Y2AxisList[1].Scale.MajorStep = EAGraph.AttDiv;
                                zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = EAGraph.AttDiv * EAGraph.AttScale;
                                zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = ATT.Max();

                                zedGraphControl1.GraphPane.Y2AxisList[2].Scale.MajorStep = EAGraph.DexDiv;
                                zedGraphControl1.GraphPane.Y2AxisList[2].Scale.Min = 0;
                                zedGraphControl1.GraphPane.Y2AxisList[2].Scale.Max = EAGraph.DexDiv * EAGraph.DexScale;

                                zedGraphControl1.GraphPane.Y2AxisList[3].Scale.MajorStep = EAGraph.EARmDiv;
                                zedGraphControl1.GraphPane.Y2AxisList[3].Scale.Min = 0;
                                zedGraphControl1.GraphPane.Y2AxisList[3].Scale.Max = EAGraph.EARmDiv * EAGraph.EARmScale;
                            }
                            catch (Exception e)
                            {
                            }

                        }

                        myPane.Chart.Fill = new Fill(Color.White, Color.White, 1.0f);

                        zedGraphControl1.AxisChange();
                        zedGraphControl1.Invalidate();
                    }
                    catch (Exception exp)
                    {
                        GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Black);
                    }

                }));
            }
            catch (Exception exp)
            {
            }

        }

        public void Update_SOAChart(IfSweepGraphModel SOAGraph, string index, double[] Array_Current, double[] Array_Power, double[] Array_RearPower, double[] Array_Voltage)
        {
            try
            {
                this.BeginInvoke(new MethodInvoker(() =>
                {
                    try
                    {
                        zedGraphControl1.GraphPane.CurveList.Clear();
                        zedGraphControl1.GraphPane.Title.Text = (index);
                        zedGraphControl1.GraphPane.AddCurve("Vf", Array_Current, Array_Voltage, Color.Red, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("Po", Array_Current, Array_Power, Color.Green, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("BPo", Array_Current, Array_RearPower, Color.Orange, ZedGraph.SymbolType.None);

                        zedGraphControl1.GraphPane.CurveList[1].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[1].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[1].YAxisIndex = 0;

                        zedGraphControl1.GraphPane.CurveList[2].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[2].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[2].YAxisIndex = 1;

                        if (Array_Power.Min() > 0)
                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = Array_Power.Min() * 0.9;
                        else
                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = Array_Power.Min() * 1.1;

                        if (Array_Power.Max() > 0)
                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = Array_Power.Max() * 1.1;
                        else
                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = Array_Power.Max() * 0.9;

                        if (Array_RearPower.Min() > 0)
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = Array_RearPower.Min() * 0.9;
                        else
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = Array_RearPower.Min() * 1.1;

                        if (Array_RearPower.Max() > 0)
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = Array_RearPower.Max() * 1.1;
                        else
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = Array_RearPower.Max() * 0.9;

                        if (SOAGraph != null)
                        {
                            try
                            {
                                zedGraphControl1.GraphPane.XAxis.Scale.MajorStep = SOAGraph.LdCurDiv;
                                zedGraphControl1.GraphPane.XAxis.Scale.Min = 0;
                                zedGraphControl1.GraphPane.XAxis.Scale.Max = SOAGraph.LdCurDiv * SOAGraph.LdCurScale;

                                zedGraphControl1.GraphPane.YAxis.Scale.MajorStep = SOAGraph.VfDiv;
                                zedGraphControl1.GraphPane.YAxis.Scale.Min = 0;
                                zedGraphControl1.GraphPane.YAxis.Scale.Max = SOAGraph.VfDiv * SOAGraph.VfScale;

                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.MajorStep = SOAGraph.PoScale;
                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = 0;
                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = SOAGraph.PoDiv * SOAGraph.PoScale;


                                zedGraphControl1.GraphPane.Y2AxisList[1].Scale.MajorStep = SOAGraph.SeDiv;
                                zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = 0;
                                zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = SOAGraph.SeDiv * SOAGraph.SeScale;

                                zedGraphControl1.GraphPane.Y2AxisList[2].Scale.MajorStep = SOAGraph.RearPoDiv;
                                zedGraphControl1.GraphPane.Y2AxisList[2].Scale.Min = 0;
                                zedGraphControl1.GraphPane.Y2AxisList[2].Scale.Max = SOAGraph.RearPoDiv * SOAGraph.RearPoScale;

                            }
                            catch (Exception e)
                            {
                            }
                        }

                        myPane.Chart.Fill = new Fill(Color.White, Color.White, 1.0f);

                        zedGraphControl1.AxisChange();
                        zedGraphControl1.Invalidate();
                    }
                    catch (Exception ex)
                    {
                    }

                }));
            }
            catch (Exception ex)
            {
            }

        }


        public void Update_Chart(string index, double[] Array_Current, double[] Array_Power, double[] Array_Voltage, double[] Array_RearPower, double[] SePoint, double[] SeCurrent, double[] _2DData, double[] DerivativeCurrent)
        {
            try
            {
                this.BeginInvoke(new MethodInvoker(() =>
                {

                    try
                    {
                        Func<double[], double[]> romoveElement = new Func<double[], double[]>((array) =>
                        {

                            var lst = array.ToList();
                            lst.RemoveRange(array.Count() - 8, 8);

                            return lst.ToArray();
                        });
                        Array_Current = romoveElement.Invoke(Array_Current);
                        Array_Power = romoveElement.Invoke(Array_Power);
                        Array_Voltage = romoveElement.Invoke(Array_Voltage);
                        Array_RearPower = romoveElement.Invoke(Array_RearPower);

                        SePoint = romoveElement.Invoke(SePoint);
                        SeCurrent = romoveElement.Invoke(SeCurrent);
                        _2DData = romoveElement.Invoke(_2DData);
                        DerivativeCurrent = romoveElement.Invoke(DerivativeCurrent);


                        zedGraphControl1.GraphPane.CurveList.Clear();


                        try
                        {
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = Array_RearPower.Min();
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = Array_RearPower.Max();
                        }
                        catch
                        { }
                        try
                        {
                            zedGraphControl1.GraphPane.Y2AxisList[2].Scale.Min = _2DData.Min();
                            zedGraphControl1.GraphPane.Y2AxisList[2].Scale.Max = 30;
                        }
                        catch
                        { }
                        try
                        {
                            zedGraphControl1.GraphPane.Y2AxisList[3].Scale.Min = 0;
                            zedGraphControl1.GraphPane.Y2AxisList[3].Scale.Max = SePoint.Max();

                        }
                        catch
                        { }


                        zedGraphControl1.GraphPane.Title.Text = (index);
                        zedGraphControl1.GraphPane.AddCurve("Voltage", Array_Current, Array_Voltage, Color.Red, ZedGraph.SymbolType.None);

                        zedGraphControl1.GraphPane.AddCurve("Power", Array_Current, Array_Power, Color.Green, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.CurveList[1].IsY2Axis = true;


                        zedGraphControl1.GraphPane.AddCurve("RearPower", Array_Current, Array_RearPower, Color.Orange, ZedGraph.SymbolType.None);

                        zedGraphControl1.GraphPane.AddCurve("Rd", DerivativeCurrent, _2DData, Color.SkyBlue, ZedGraph.SymbolType.None);

                        zedGraphControl1.GraphPane.AddCurve("SE", SeCurrent, SePoint, Color.Black, ZedGraph.SymbolType.None);

                        zedGraphControl1.GraphPane.CurveList[2].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[2].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[2].YAxisIndex = 1;


                        zedGraphControl1.GraphPane.CurveList[3].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[3].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[3].YAxisIndex = 2;

                        zedGraphControl1.GraphPane.CurveList[4].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[4].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[4].YAxisIndex = 3;

                        myPane.Chart.Fill = new Fill(Color.White, Color.White, 1.0f);

                        zedGraphControl1.AxisChange();
                        zedGraphControl1.Invalidate();
                    }
                    catch (Exception exp)
                    {
                        GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Black);
                    }

                }));
            }
            catch (Exception ex)
            {
                //       throw new Exception("Show LIV Chart error_" + ex.Message);
            }


        }

        public void UpdateMultiLinesChart(string Index, List<double[]> WLList, List<double[]> Power, List<bool> IsShow = null, string Titile = "", string AxisName = "WL  [nm]", string AxisYName = "Power  [dBm]")
        {
            try
            {
                this.BeginInvoke(new MethodInvoker(() =>
                {

                    zedGraphControl1.GraphPane.CurveList.Clear();
                    zedGraphControl1.GraphPane.XAxis.Title.Text = AxisName;
                    double MaxWl = 0;
                    double MinWl = 0;
                    try
                    {
                        MaxWl = WLList[0].Max();
                        MinWl = WLList[0].Min();
                        for (int i = 1; i < WLList.Count; i++)
                        {
                            double WlMax = WLList[i].Max();
                            double wlMin = WLList[i].Min();
                            if (WlMax > MaxWl)
                                MaxWl = WlMax;
                            if (wlMin < MinWl)
                                MinWl = wlMin;
                        }

                    }
                    catch
                    { }
                    zedGraphControl1.GraphPane.YAxis.Title.Text = AxisYName;
                    zedGraphControl1.GraphPane.Title.Text = Titile + Index;
                    for (int i = 0; i < WLList.Count; i++)
                    {
                        Color SetColor = Color.Red;
                        switch (i)
                        {
                            case 0: SetColor = Color.Red; break;
                            case 1: SetColor = Color.Black; break;
                            case 2: SetColor = Color.Green; break;
                            case 3: SetColor = Color.Orange; break;
                            case 4: SetColor = Color.Purple; break;
                        }
                        zedGraphControl1.GraphPane.AddCurve("Spectrum" + i.ToString(), WLList[i], Power[i], SetColor, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.YAxisList[0].Scale.Min = -100;
                        zedGraphControl1.GraphPane.YAxisList[0].Scale.Max = 10;
                        zedGraphControl1.GraphPane.XAxis.Scale.Max = MaxWl;
                        zedGraphControl1.GraphPane.XAxis.Scale.Min = MinWl;

                        zedGraphControl1.GraphPane.CurveList[i].IsVisible = true;
                    }


                    // zedGraphControl1.GraphPane.YAxis.Scale.MaxAuto = true;
                    zedGraphControl1.AxisChange();
                    zedGraphControl1.Invalidate();
                }));
            }
            catch (Exception ex)
            {

                //    throw new Exception("Show LIV Chart error_" + ex.Message);
            }
        }
        public void Update_IrChart(string index, double[] Array_Current, double[] Array_LDCurrent, double[] Array_EACurrent)
        {
            try
            {
                this.BeginInvoke(new MethodInvoker(() =>
                {
                    try
                    {
                        zedGraphControl1.GraphPane.CurveList.Clear();
                        zedGraphControl1.GraphPane.Title.Text = "IL- " + (index + 1);
                        zedGraphControl1.GraphPane.AddCurve("LDCurrent", Array_Current, Array_LDCurrent, Color.Red, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("EACurrent", Array_Current, Array_EACurrent, Color.Green, ZedGraph.SymbolType.None);

                        zedGraphControl1.GraphPane.CurveList[1].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[1].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[1].YAxisIndex = 0;

                        zedGraphControl1.GraphPane.CurveList[2].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[2].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[2].YAxisIndex = 1;



                        myPane.Chart.Fill = new Fill(Color.White, Color.White, 1.0f);

                        zedGraphControl1.AxisChange();
                        zedGraphControl1.Invalidate();
                    }
                    catch (Exception ex)
                    {
                        //    throw new Exception("Show SOA Chart error_" + ex.Message);
                    }

                }));
            }
            catch (Exception ex)
            {
            }

        }

        public void Update_FFPChart(string Name, double[] Array_Pos, double[] Array_readValue, double[] Array_Integration)
        {
            try
            {
                this.BeginInvoke(new MethodInvoker(() =>
                {
                    try
                    {
                        zedGraphControl1.GraphPane.CurveList.Clear();
                        zedGraphControl1.GraphPane.Title.Text = Name;
                        zedGraphControl1.GraphPane.AddCurve("ReadValue", Array_Pos, Array_readValue, Color.DeepSkyBlue, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("FitValue", Array_Pos, Array_Integration, Color.Red, ZedGraph.SymbolType.None);

                        zedGraphControl1.GraphPane.CurveList[1].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[1].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[1].YAxisIndex = 0;

                        zedGraphControl1.GraphPane.XAxis.Scale.Min = Array_Pos.Min();
                        zedGraphControl1.GraphPane.XAxis.Scale.MajorStep = 5;
                        zedGraphControl1.GraphPane.XAxis.Scale.Max = Array_Pos.Max();

                        zedGraphControl1.GraphPane.YAxis.Scale.MajorStep = 0.2;
                        zedGraphControl1.GraphPane.YAxis.Scale.Min = 0;
                        zedGraphControl1.GraphPane.YAxis.Scale.Max = 1;

                        zedGraphControl1.GraphPane.Y2AxisList[0].Scale.MajorStep = 0.2;
                        zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = 0;
                        zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = 1;


                        //if (Array_readValue.Min() > 0)
                        //    zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = Array_readValue.Min() * 0.9;
                        //else
                        //    zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = Array_readValue.Min() * 1.1;

                        //if (Array_readValue.Max() > 0)
                        //    zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = Array_readValue.Max() * 1.1;
                        //else
                        //    zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = Array_readValue.Max() * 0.9;

                        //if (Array_Integration.Min() > 0)
                        //    zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = Array_Integration.Min() * 0.9;
                        //else
                        //    zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = Array_Integration.Min() * 1.1;

                        //if (Array_Integration.Max() > 0)
                        //    zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = Array_Integration.Max() * 1.1;
                        //else
                        //    zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = Array_Integration.Max() * 0.9;


                        myPane.Chart.Fill = new Fill(Color.White, Color.White, 1.0f);

                        zedGraphControl1.AxisChange();
                        zedGraphControl1.Invalidate();
                    }
                    catch (Exception exp)
                    {
                        GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Black);
                    }

                }));
            }
            catch (Exception ex)
            {
            }

        }



        public void Update_EAChart(string index, double[] Array_Current, double[] Array_Power, double[] Array_RearPower, double[] Array_Voltage)
        {
            try
            {
                this.BeginInvoke(new MethodInvoker(() =>
                {
                    try
                    {
                        zedGraphControl1.GraphPane.CurveList.Clear();

                        zedGraphControl1.GraphPane.Title.Text = "EA " + (index + 1);

                        zedGraphControl1.GraphPane.AddCurve("Current", Array_Voltage, Array_Current, Color.Red, ZedGraph.SymbolType.None);

                        zedGraphControl1.GraphPane.AddCurve("Power", Array_Voltage, Array_Power, Color.Green, ZedGraph.SymbolType.None);

                        zedGraphControl1.GraphPane.AddCurve("RearPower", Array_Voltage, Array_RearPower, Color.Orange, ZedGraph.SymbolType.None);


                        zedGraphControl1.GraphPane.CurveList[1].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[1].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[1].YAxisIndex = 0;

                        zedGraphControl1.GraphPane.CurveList[2].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[2].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[2].YAxisIndex = 1;

                        if (Array_Power.Min() > 0)

                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = Array_Power.Min() * 0.8;

                        else

                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = Array_Power.Min() * 1.2;


                        if (Array_Power.Max() > 0)
                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = Array_Power.Max() * 1.2;
                        else
                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = Array_Power.Max() * 0.8;

                        if (Array_RearPower.Min() > 0)
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = Array_RearPower.Min() * 0.8;
                        else
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = Array_RearPower.Min() * 1.2;

                        if (Array_RearPower.Max() > 0)
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = Array_RearPower.Max() * 1.2;
                        else
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = Array_RearPower.Max() * 0.8;

                        myPane.Chart.Fill = new Fill(Color.White, Color.White, 1.0f);

                        zedGraphControl1.AxisChange();
                        zedGraphControl1.Invalidate();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Show EA Chart error_" + ex.Message);
                    }

                }));
            }
            catch (Exception ex)
            {
                throw new Exception("Show EA Chart error_" + ex.Message);
            }

        }


        public void Update_SOAChart(string index, double[] Array_Current, double[] Array_Power, double[] Array_RearPower, double[] Array_Voltage)
        {
            try
            {
                this.BeginInvoke(new MethodInvoker(() =>
                {
                    try
                    {
                        zedGraphControl1.GraphPane.CurveList.Clear();
                        zedGraphControl1.GraphPane.Title.Text = "SOA " + (index + 1);
                        zedGraphControl1.GraphPane.AddCurve("Voltage", Array_Current, Array_Voltage, Color.Red, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("Power", Array_Current, Array_Power, Color.Green, ZedGraph.SymbolType.None);
                        zedGraphControl1.GraphPane.AddCurve("RearPower", Array_Current, Array_RearPower, Color.Orange, ZedGraph.SymbolType.None);

                        zedGraphControl1.GraphPane.CurveList[1].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[1].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[1].YAxisIndex = 0;

                        zedGraphControl1.GraphPane.CurveList[2].IsVisible = true;
                        zedGraphControl1.GraphPane.CurveList[2].IsY2Axis = true;
                        zedGraphControl1.GraphPane.CurveList[2].YAxisIndex = 1;
                        if (Array_Power.Max() == 0)
                        {
                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = 10;
                            zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = 0;
                        }
                        else
                        {
                            if (Array_Power.Min() > 0)
                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = Array_Power.Min() * 0.8;
                            else
                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Min = Array_Power.Min() * 1.2;

                            if (Array_Power.Max() > 0)
                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = Array_Power.Max() * 1.2;
                            else
                                zedGraphControl1.GraphPane.Y2AxisList[0].Scale.Max = Array_Power.Max() * 0.8;
                        }

                        if (Array_RearPower.Max() == 0)
                        {
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = 10;
                            zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = 0;
                        }
                        else
                        {
                            if (Array_RearPower.Min() > 0)
                                zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = Array_RearPower.Min() * 0.8;
                            else
                                zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Min = Array_RearPower.Min() * 1.2;

                            if (Array_RearPower.Max() > 0)
                                zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = Array_RearPower.Max() * 1.2;
                            else
                                zedGraphControl1.GraphPane.Y2AxisList[1].Scale.Max = Array_RearPower.Max() * 0.8;
                        }

                        myPane.Chart.Fill = new Fill(Color.White, Color.White, 1.0f);

                        zedGraphControl1.AxisChange();
                        zedGraphControl1.Invalidate();
                    }
                    catch (Exception ex)
                    {
                        //    throw new Exception("Show SOA Chart error_" + ex.Message);
                    }

                }));
            }
            catch (Exception ex)
            {
                throw new Exception("Show SOA Chart error_" + ex.Message);
            }

        }



    }
}
