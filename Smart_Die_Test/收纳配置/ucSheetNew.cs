using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class ucSheetNew : UserControl
    {
        public ucSheetNew()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            this.UpdateStyles();

            panel1.MouseDown += new MouseEventHandler(MouseDown);
            panel1.MouseUp += new MouseEventHandler(MouseUp);
            panel1.MouseMove += new MouseEventHandler(MouseMove);
            ActiveColor.Add(1, lb1.BackColor);
            ActiveColor.Add(2, lb2.BackColor);
            ActiveColor.Add(3, lb3.BackColor);
            ActiveColor.Add(4, lb4.BackColor);
            ActiveColor.Add(5, lb5.BackColor);
            ActiveColor.Add(6, lb6.BackColor);
            ActiveColor.Add(7, lb7.BackColor);
            ActiveColor.Add(8, lb8.BackColor);



            StartCol.Add(1, txtStartCol1);
            StartCol.Add(2, txtStartCol2);
            StartCol.Add(3, txtStartCol3);
            StartCol.Add(4, txtStartCol4);
            StartCol.Add(5, txtStartCol5);
            StartCol.Add(6, txtStartCol6);
            StartCol.Add(7, txtStartCol7);
            StartCol.Add(8, txtStartCol8);

            StartRow.Add(1, txtStartRow1);
            StartRow.Add(2, txtStartRow2);
            StartRow.Add(3, txtStartRow3);
            StartRow.Add(4, txtStartRow4);
            StartRow.Add(5, txtStartRow5);
            StartRow.Add(6, txtStartRow6);
            StartRow.Add(7, txtStartRow7);
            StartRow.Add(8, txtStartRow8);

            EndCol.Add(1, txEndCol1);
            EndCol.Add(2, txEndCol2);
            EndCol.Add(3, txEndCol3);
            EndCol.Add(4, txEndCol4);
            EndCol.Add(5, txEndCol5);
            EndCol.Add(6, txEndCol6);
            EndCol.Add(7, txEndCol7);
            EndCol.Add(8, txEndCol8);


            EndRow.Add(1, txEndRow1);
            EndRow.Add(2, txEndRow2);
            EndRow.Add(3, txEndRow3);
            EndRow.Add(4, txEndRow4);
            EndRow.Add(5, txEndRow5);
            EndRow.Add(6, txEndRow6);
            EndRow.Add(7, txEndRow7);
            EndRow.Add(8, txEndRow8);

            TotalCount.Add(1, txTotalCount1);
            TotalCount.Add(2, txTotalCount2);
            TotalCount.Add(3, txTotalCount3);
            TotalCount.Add(4, txTotalCount4);
            TotalCount.Add(5, txTotalCount5);
            TotalCount.Add(6, txTotalCount6);
            TotalCount.Add(7, txTotalCount7);
            TotalCount.Add(8, txTotalCount8);




            for (int i = 0; i < EndCol.Keys.ToArray().Length; i++)
            {
                EndCol[EndCol.Keys.ToArray()[i]].KeyPress += UcSheetNew_KeyPress;
                EndRow[EndCol.Keys.ToArray()[i]].KeyPress += UcSheetNew_KeyPress;
                StartRow[EndCol.Keys.ToArray()[i]].KeyPress += UcSheetNew_KeyPress;
                StartCol[EndCol.Keys.ToArray()[i]].KeyPress += UcSheetNew_KeyPress;
            }
        }

        private void UcSheetNew_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar != 13) return;
                for (int i = 0; i < 8; i++)
                {
                    int X = Convert.ToInt32(StartCol[i + 1].Text);
                    int Y = Convert.ToInt32(StartRow[i + 1].Text);
                    int W = Convert.ToInt32(EndCol[i + 1].Text) - Convert.ToInt32(StartCol[i + 1].Text) + 1;
                    int H = Convert.ToInt32(EndRow[i + 1].Text) - Convert.ToInt32(StartRow[i + 1].Text) + 1;
                    if (W < 1 || H < 1)
                    {
                        MyMessageBox.Show("区域配置异常");
                        return;
                    }
                    Rectangle rec1 = new Rectangle(X, Y, W, H);
                    for (int j = i + 1; j < 8; j++)
                    {
                        int X1 = Convert.ToInt32(StartCol[j + 1].Text);
                        int Y1 = Convert.ToInt32(StartRow[j + 1].Text);
                        int W1 = Convert.ToInt32(EndCol[j + 1].Text) - Convert.ToInt32(StartCol[j + 1].Text) + 1;
                        int H1 = Convert.ToInt32(EndRow[j + 1].Text) - Convert.ToInt32(StartRow[j + 1].Text) + 1;
                        if (W1 < 1 || H1 < 1)
                        {
                            MyMessageBox.Show("区域配置异常");
                            return;
                        }
                        Rectangle rec2 = new Rectangle(X1, Y1, W1, H1);
                        if (IsConfrimRectOK(rec1, rec2) == false)
                        {
                            MyMessageBox.Show("区域配置异常");
                            return;
                        }
                    }
                }
                eachSheetInforNew = GetEachAreaInforNew();
                Intial();
                for (int i = 0; i < 8; i++)
                {
                    Dictionary<Point, Rectangle> tmp = new Dictionary<Point, Rectangle>();
                    List<int> Col = new List<int>();
                    List<int> Row = new List<int>();
                    foreach (Point item in AllControl.Keys)
                    {
                        if (AllControlColor[item] == ActiveColor[i + 1])
                        {
                            tmp.Add(item, AllControl[item]);
                            Col.Add(item.X);
                            Row.Add(item.Y);
                        }
                    }
                    try
                    {
                        StartCol[i + 1].Text = Col.Min().ToString();
                        StartRow[i + 1].Text = Row.Min().ToString();

                        EndCol[i + 1].Text = Col.Max().ToString();
                        EndRow[i + 1].Text = Row.Max().ToString();

                        TotalCount[i + 1].Text = tmp.Count.ToString();
                    }
                    catch
                    { }
                }
            }
            catch
            { }
        }

        public bool IsRectStorageOk()
        {
            for (int i = 0; i < 8; i++)
            {
                int X = Convert.ToInt32(StartCol[i + 1].Text);
                int Y = Convert.ToInt32(StartRow[i + 1].Text);
                int W = Convert.ToInt32(EndCol[i + 1].Text) - Convert.ToInt32(StartCol[i + 1].Text) + 1;
                int H = Convert.ToInt32(EndRow[i + 1].Text) - Convert.ToInt32(StartRow[i + 1].Text) + 1;
                if (W < 1 || H < 1)
                {
                    //  MyMessageBox.Show("区域配置异常");
                    return false;
                }
                Rectangle rec1 = new Rectangle(X, Y, W, H);
                for (int j = i + 1; j < 8; j++)
                {
                    int X1 = Convert.ToInt32(StartCol[j + 1].Text);
                    int Y1 = Convert.ToInt32(StartRow[j + 1].Text);
                    int W1 = Convert.ToInt32(EndCol[j + 1].Text) - Convert.ToInt32(StartCol[j + 1].Text) + 1;
                    int H1 = Convert.ToInt32(EndRow[j + 1].Text) - Convert.ToInt32(StartRow[j + 1].Text) + 1;
                    if (W1 < 1 || H1 < 1)
                    {
                        // MyMessageBox.Show("区域配置异常");
                        return false;
                    }
                    Rectangle rec2 = new Rectangle(X1, Y1, W1, H1);
                    if (IsConfrimRectOK(rec1, rec2) == false)
                    {
                        //MyMessageBox.Show("区域配置异常");
                        return false;
                    }
                }
            }
            return true;
        }

        public bool IsConfrimRectOK(Rectangle rec1, Rectangle rec2)
        {
            bool IsOk = false;
            IsOk = !rec1.IntersectsWith(rec2);
            return IsOk;
        }
        bool MouseIsDown = false;
        private Color CurrentActiveColor = Color.Gray;
        private int CurrentIndx = -1;
        Rectangle MouseRect = Rectangle.Empty; //矩形（为鼠标画出矩形选区）
        Dictionary<Point, Rectangle> AllControl = new Dictionary<Point, Rectangle>();
        Dictionary<Point, Color> AllControlColor = new Dictionary<Point, Color>();
        private Dictionary<int, Color> ActiveColor = new Dictionary<int, Color>();
        private Dictionary<int, TextBox> StartCol = new Dictionary<int, TextBox>();
        private Dictionary<int, TextBox> StartRow = new Dictionary<int, TextBox>();
        private Dictionary<int, TextBox> EndCol = new Dictionary<int, TextBox>();
        private Dictionary<int, TextBox> EndRow = new Dictionary<int, TextBox>();
        private Dictionary<int, TextBox> TotalCount = new Dictionary<int, TextBox>();
        public EachSheetInforNew eachSheetInforNew { set; get; } = null;
        public int NameIndex { set { label1.Text += value; } get { return 1; } }
        public int RowCount = 80;
        public int ColCount = 80;
        private void ucSheetNew_Load(object sender, EventArgs e)
        {


        }

        private Color GetDieColor(int i, int j)
        {
            if (eachSheetInforNew == null)
                return Color.Gray;
            if ((j + 1) >= eachSheetInforNew.AreaInfor1.StartCol && (j + 1) <= eachSheetInforNew.AreaInfor1.EndCol)
            {
                if ((i + 1) >= eachSheetInforNew.AreaInfor1.StartRow && (i + 1) <= eachSheetInforNew.AreaInfor1.EndRow)
                {
                    return ActiveColor[1];
                }
            }

            if ((j + 1) >= eachSheetInforNew.AreaInfor2.StartCol && (j + 1) <= eachSheetInforNew.AreaInfor2.EndCol)
            {
                if ((i + 1) >= eachSheetInforNew.AreaInfor2.StartRow && (i + 1) <= eachSheetInforNew.AreaInfor2.EndRow)
                {
                    return ActiveColor[2];
                }
            }

            if ((j + 1) >= eachSheetInforNew.AreaInfor3.StartCol && (j + 1) <= eachSheetInforNew.AreaInfor3.EndCol)
            {
                if ((i + 1) >= eachSheetInforNew.AreaInfor3.StartRow && (i + 1) <= eachSheetInforNew.AreaInfor3.EndRow)
                {
                    return ActiveColor[3];
                }
            }


            if ((j + 1) >= eachSheetInforNew.AreaInfor4.StartCol && (j + 1) <= eachSheetInforNew.AreaInfor4.EndCol)
            {
                if ((i + 1) >= eachSheetInforNew.AreaInfor4.StartRow && (i + 1) <= eachSheetInforNew.AreaInfor4.EndRow)
                {
                    return ActiveColor[4];
                }
            }

            if ((j + 1) >= eachSheetInforNew.AreaInfor5.StartCol && (j + 1) <= eachSheetInforNew.AreaInfor5.EndCol)
            {
                if ((i + 1) >= eachSheetInforNew.AreaInfor5.StartRow && (i + 1) <= eachSheetInforNew.AreaInfor5.EndRow)
                {
                    return ActiveColor[5];
                }
            }

            if ((j + 1) >= eachSheetInforNew.AreaInfor6.StartCol && (j + 1) <= eachSheetInforNew.AreaInfor6.EndCol)
            {
                if ((i + 1) >= eachSheetInforNew.AreaInfor6.StartRow && (i + 1) <= eachSheetInforNew.AreaInfor6.EndRow)
                {
                    return ActiveColor[6];
                }
            }


            if ((j + 1) >= eachSheetInforNew.AreaInfor7.StartCol && (j + 1) <= eachSheetInforNew.AreaInfor7.EndCol)
            {
                if ((i + 1) >= eachSheetInforNew.AreaInfor7.StartRow && (i + 1) <= eachSheetInforNew.AreaInfor7.EndRow)
                {
                    return ActiveColor[7];
                }
            }

            if ((j + 1) >= eachSheetInforNew.AreaInfor8.StartCol && (j + 1) <= eachSheetInforNew.AreaInfor8.EndCol)
            {
                if ((i + 1) >= eachSheetInforNew.AreaInfor8.StartRow && (i + 1) <= eachSheetInforNew.AreaInfor8.EndRow)
                {
                    return ActiveColor[8];
                }
            }
            return Color.Gray;
        }
        private void ResizeToRectangle(object sender, Point p)
        {
            DrawRectangle(sender);
            MouseRect.Width = p.X - MouseRect.Left;
            MouseRect.Height = p.Y - MouseRect.Top;
            DrawRectangle(sender);
        }
        private void DrawRectangle(object sender)
        {
            Rectangle rect = ((Panel)sender).RectangleToScreen(MouseRect);
            ControlPaint.DrawReversibleFrame(rect, Color.White, FrameStyle.Dashed);
        }

        private void DrawStart(object sender, Point StartPoint)
        {
            ((Panel)sender).Capture = true;
            Cursor.Clip = ((Panel)sender).RectangleToScreen(((Panel)sender).Bounds);
            MouseRect = new Rectangle(StartPoint.X, StartPoint.Y, 0, 0);
        }
        private void MouseDown(object sender, MouseEventArgs e)
        {
            if (CurrentActiveColor == Color.Gray)
            {
                return;
            }
            MouseIsDown = true;
            DrawStart(sender, e.Location);
        }
        private void MouseUp(object sender, MouseEventArgs e)
        {
            this.Capture = false;
            Cursor.Clip = Rectangle.Empty;
            MouseIsDown = false;
            DrawRectangle(sender);
            MouseRect = Rectangle.Empty;
            InitialMapping();

            for (int i = 0; i < 8; i++)
            {
                Dictionary<Point, Rectangle> tmp = new Dictionary<Point, Rectangle>();
                List<int> Col = new List<int>();
                List<int> Row = new List<int>();
                foreach (Point item in AllControl.Keys)
                {
                    if (AllControlColor[item] == ActiveColor[i + 1])
                    {
                        tmp.Add(item, AllControl[item]);
                        Col.Add(item.X);
                        Row.Add(item.Y);
                    }
                }
                try
                {
                    StartCol[i + 1].Text = Col.Min().ToString();
                    StartRow[i + 1].Text = Row.Min().ToString();

                    EndCol[i + 1].Text = Col.Max().ToString();
                    EndRow[i + 1].Text = Row.Max().ToString();

                    TotalCount[i + 1].Text = tmp.Count.ToString();
                }
                catch
                { }
            }
            label9.Visible = false;
            CurrentActiveColor = Color.Gray;
            label8.BackColor = CurrentActiveColor;
            label7.Text = "当前绘制颜色 ";
        }

        private void MouseMove(object sender, MouseEventArgs e)
        {
            if (MouseIsDown)
            {
                ResizeToRectangle(sender, e.Location);
                List<int> Col = new List<int>();
                List<int> Row = new List<int>();
                int Count = 0;
                foreach (Point item in AllControl.Keys)
                {
                    if (AllControlColor[item] == CurrentActiveColor)
                    {
                        AllControlColor[item] = Color.Gray;
                    }
                    if (MouseRect.IntersectsWith(AllControl[item])) //相交( MouseRect.Contains  完全包含)
                    {
                        AllControlColor[item] = CurrentActiveColor;
                        Col.Add(item.X);
                        Row.Add(item.Y);
                        Count++;
                    }

                }
                label9.Location = new Point(e.X - 40, e.Y);
                try
                {
                    label9.Text = "SX:" + Col.Min().ToString() + Environment.NewLine;
                    label9.Text += "EX:" + Col.Max().ToString() + Environment.NewLine;
                    label9.Text += "SY:" + Row.Min().ToString() + Environment.NewLine;
                    label9.Text += "EY:" + Row.Max().ToString() + Environment.NewLine;
                    label9.Text += "Count:" + Count.ToString() + Environment.NewLine;
                }
                catch
                { }
                label9.BackColor = Color.Transparent;
                label9.Parent = panel1;
                label9.Visible = true;

            }


        }


        public void Intial()
        {
            AllControlColor.Clear();
            AllControl.Clear();
            int tmp = RowCount;
            int _RowCount = ColCount;
            int _ColCount = tmp;
            int w = (panel1.Height - 20) / _RowCount;
            int h = (panel1.Width - 20) / _ColCount;

            for (int i = 0; i < _RowCount; i++)
            {
                for (int j = 0; j < _ColCount; j++)
                {
                    Rectangle tm = new Rectangle(new Point(20 + h * j, 20 + w * i), new Size(h, w));

                    AllControl.Add(new Point() { X = j + 1, Y = i + 1 }, tm);
                    AllControlColor.Add(new Point() { X = j + 1, Y = i + 1 }, GetDieColor(i, j));

                }
            }
            InitialMapping();
        }

        public void InitialMapping()
        {
            Bitmap map = new Bitmap(panel1.Width, panel1.Height);
            using (Graphics g = Graphics.FromImage(map))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                int tmp = RowCount;
                int _RowCount = ColCount;
                int _ColCount = tmp;
                int w = (panel1.Height - 20) / _RowCount;
                int h = (panel1.Width - 20) / _ColCount;

                for (int i = 0; i < _RowCount; i++)
                {
                    for (int j = 0; j < _ColCount; j++)
                    {
                        try
                        {
                            Rectangle tm = new Rectangle(new Point(20 + h * j, 20 + w * i), new Size(h, w));
                            g.FillRectangle(new SolidBrush(AllControlColor[new Point() { X = j + 1, Y = i + 1 }]), tm);
                        }
                        catch (Exception exp)
                        { }

                    }
                }
            }
            panel1.BackgroundImage = map;
            panel1.Invalidate();
        }

        public void Intial1()
        {
            AllControlColor.Clear();
            AllControl.Clear();
            int w = (panel1.Width - 20) / RowCount;
            int h = (panel1.Height - 20) / ColCount;

            for (int i = 0; i < RowCount; i++)
            {
                for (int j = 0; j < ColCount; j++)
                {
                    Rectangle tm = new Rectangle(new Point(20 + w * j, 20 + h * i), new Size(w - 1, h - 1));

                    AllControl.Add(new Point() { X = j + 1, Y = i + 1 }, tm);
                    AllControlColor.Add(new Point() { X = j + 1, Y = i + 1 }, GetDieColor(i, j));

                }
            }
            InitialMapping();
        }
        public void InitialMapping1()
        {
            Bitmap map = new Bitmap(panel1.Width, panel1.Height);
            using (Graphics g = Graphics.FromImage(map))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                int w = (panel1.Width - 20) / RowCount;
                int h = (panel1.Height - 20) / ColCount;

                for (int i = 0; i < RowCount; i++)
                {
                    for (int j = 0; j < ColCount; j++)
                    {
                        Rectangle tm = new Rectangle(new Point(20 + w * j, 20 + h * i), new Size(w - 1, h - 1));
                        g.FillRectangle(new SolidBrush(AllControlColor[new Point() { X = j + 1, Y = i + 1 }]), tm);

                    }
                }
            }
            panel1.BackgroundImage = map;
            panel1.Invalidate();
        }

        private void lb_Click(object sender, EventArgs e)
        {
            CurrentActiveColor = ((Label)sender).BackColor;
            label8.BackColor = CurrentActiveColor;
            for (int i = 0; i < ActiveColor.Keys.ToArray().Length; i++)
            {
                if (ActiveColor[ActiveColor.Keys.ToArray()[i]] == CurrentActiveColor)
                {
                    CurrentIndx = ActiveColor.Keys.ToArray()[i];
                    label7.Text = "当前绘制颜色 " + ActiveColor.Keys.ToArray()[i].ToString();
                }

            }

        }

        public EachSheetInforNew GetEachAreaInforNew()
        {
            EachSheetInforNew tmp = new EachSheetInforNew();
            int Index = 1;
            tmp.AreaInfor1.StartCol = Convert.ToInt32(StartCol[Index].Text);
            tmp.AreaInfor1.StartRow = Convert.ToInt32(StartRow[Index].Text);
            tmp.AreaInfor1.EndCol = Convert.ToInt32(EndCol[Index].Text);
            tmp.AreaInfor1.EndRow = Convert.ToInt32(EndRow[Index].Text);
            tmp.AreaInfor1.TotalCount = Convert.ToInt32(TotalCount[Index].Text);


            Index = 2;
            tmp.AreaInfor2.StartCol = Convert.ToInt32(StartCol[Index].Text);
            tmp.AreaInfor2.StartRow = Convert.ToInt32(StartRow[Index].Text);
            tmp.AreaInfor2.EndCol = Convert.ToInt32(EndCol[Index].Text);
            tmp.AreaInfor2.EndRow = Convert.ToInt32(EndRow[Index].Text);
            tmp.AreaInfor2.TotalCount = Convert.ToInt32(TotalCount[Index].Text);


            Index = 3;
            tmp.AreaInfor3.StartCol = Convert.ToInt32(StartCol[Index].Text);
            tmp.AreaInfor3.StartRow = Convert.ToInt32(StartRow[Index].Text);
            tmp.AreaInfor3.EndCol = Convert.ToInt32(EndCol[Index].Text);
            tmp.AreaInfor3.EndRow = Convert.ToInt32(EndRow[Index].Text);
            tmp.AreaInfor3.TotalCount = Convert.ToInt32(TotalCount[Index].Text);


            Index = 4;
            tmp.AreaInfor4.StartCol = Convert.ToInt32(StartCol[Index].Text);
            tmp.AreaInfor4.StartRow = Convert.ToInt32(StartRow[Index].Text);
            tmp.AreaInfor4.EndCol = Convert.ToInt32(EndCol[Index].Text);
            tmp.AreaInfor4.EndRow = Convert.ToInt32(EndRow[Index].Text);
            tmp.AreaInfor4.TotalCount = Convert.ToInt32(TotalCount[Index].Text);

            Index = 5;
            tmp.AreaInfor5.StartCol = Convert.ToInt32(StartCol[Index].Text);
            tmp.AreaInfor5.StartRow = Convert.ToInt32(StartRow[Index].Text);
            tmp.AreaInfor5.EndCol = Convert.ToInt32(EndCol[Index].Text);
            tmp.AreaInfor5.EndRow = Convert.ToInt32(EndRow[Index].Text);
            tmp.AreaInfor5.TotalCount = Convert.ToInt32(TotalCount[Index].Text);

            Index = 6;
            tmp.AreaInfor6.StartCol = Convert.ToInt32(StartCol[Index].Text);
            tmp.AreaInfor6.StartRow = Convert.ToInt32(StartRow[Index].Text);
            tmp.AreaInfor6.EndCol = Convert.ToInt32(EndCol[Index].Text);
            tmp.AreaInfor6.EndRow = Convert.ToInt32(EndRow[Index].Text);
            tmp.AreaInfor6.TotalCount = Convert.ToInt32(TotalCount[Index].Text);

            Index = 7;
            tmp.AreaInfor7.StartCol = Convert.ToInt32(StartCol[Index].Text);
            tmp.AreaInfor7.StartRow = Convert.ToInt32(StartRow[Index].Text);
            tmp.AreaInfor7.EndCol = Convert.ToInt32(EndCol[Index].Text);
            tmp.AreaInfor7.EndRow = Convert.ToInt32(EndRow[Index].Text);
            tmp.AreaInfor7.TotalCount = Convert.ToInt32(TotalCount[Index].Text);

            Index = 8;
            tmp.AreaInfor8.StartCol = Convert.ToInt32(StartCol[Index].Text);
            tmp.AreaInfor8.StartRow = Convert.ToInt32(StartRow[Index].Text);
            tmp.AreaInfor8.EndCol = Convert.ToInt32(EndCol[Index].Text);
            tmp.AreaInfor8.EndRow = Convert.ToInt32(EndRow[Index].Text);
            tmp.AreaInfor8.TotalCount = Convert.ToInt32(TotalCount[Index].Text);

            return tmp;
        }


        public void SetEachSheetInforNew(EachSheetInforNew tmp)
        {
            eachSheetInforNew = tmp;


            int Index = 1;
            StartCol[Index].Text = tmp.AreaInfor1.StartCol.ToString();
            StartRow[Index].Text = tmp.AreaInfor1.StartRow.ToString();
            EndCol[Index].Text = tmp.AreaInfor1.EndCol.ToString();
            EndRow[Index].Text = tmp.AreaInfor1.EndRow.ToString(); ;
            TotalCount[Index].Text = tmp.AreaInfor1.TotalCount.ToString();


            Index = 2;
            StartCol[Index].Text = tmp.AreaInfor2.StartCol.ToString();
            StartRow[Index].Text = tmp.AreaInfor2.StartRow.ToString();
            EndCol[Index].Text = tmp.AreaInfor2.EndCol.ToString();
            EndRow[Index].Text = tmp.AreaInfor2.EndRow.ToString(); ;
            TotalCount[Index].Text = tmp.AreaInfor2.TotalCount.ToString();


            Index = 3;
            StartCol[Index].Text = tmp.AreaInfor3.StartCol.ToString();
            StartRow[Index].Text = tmp.AreaInfor3.StartRow.ToString();
            EndCol[Index].Text = tmp.AreaInfor3.EndCol.ToString();
            EndRow[Index].Text = tmp.AreaInfor3.EndRow.ToString(); ;
            TotalCount[Index].Text = tmp.AreaInfor3.TotalCount.ToString();


            Index = 4;
            StartCol[Index].Text = tmp.AreaInfor4.StartCol.ToString();
            StartRow[Index].Text = tmp.AreaInfor4.StartRow.ToString();
            EndCol[Index].Text = tmp.AreaInfor4.EndCol.ToString();
            EndRow[Index].Text = tmp.AreaInfor4.EndRow.ToString(); ;
            TotalCount[Index].Text = tmp.AreaInfor4.TotalCount.ToString();

            Index = 5;
            StartCol[Index].Text = tmp.AreaInfor5.StartCol.ToString();
            StartRow[Index].Text = tmp.AreaInfor5.StartRow.ToString();
            EndCol[Index].Text = tmp.AreaInfor5.EndCol.ToString();
            EndRow[Index].Text = tmp.AreaInfor5.EndRow.ToString(); ;
            TotalCount[Index].Text = tmp.AreaInfor5.TotalCount.ToString();

            Index = 6;
            StartCol[Index].Text = tmp.AreaInfor6.StartCol.ToString();
            StartRow[Index].Text = tmp.AreaInfor6.StartRow.ToString();
            EndCol[Index].Text = tmp.AreaInfor6.EndCol.ToString();
            EndRow[Index].Text = tmp.AreaInfor6.EndRow.ToString(); ;
            TotalCount[Index].Text = tmp.AreaInfor6.TotalCount.ToString();

            Index = 7;
            StartCol[Index].Text = tmp.AreaInfor7.StartCol.ToString();
            StartRow[Index].Text = tmp.AreaInfor7.StartRow.ToString();
            EndCol[Index].Text = tmp.AreaInfor7.EndCol.ToString();
            EndRow[Index].Text = tmp.AreaInfor7.EndRow.ToString(); ;
            TotalCount[Index].Text = tmp.AreaInfor7.TotalCount.ToString();

            Index = 8;
            StartCol[Index].Text = tmp.AreaInfor8.StartCol.ToString();
            StartRow[Index].Text = tmp.AreaInfor8.StartRow.ToString();
            EndCol[Index].Text = tmp.AreaInfor8.EndCol.ToString();
            EndRow[Index].Text = tmp.AreaInfor8.EndRow.ToString(); ;
            TotalCount[Index].Text = tmp.AreaInfor8.TotalCount.ToString();

        }

        private void doubleCheck_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                double value = 0;
                TextBox txt = sender as TextBox;
                if (!double.TryParse(txt.Text, out value))
                {
                    MyMessageBox.Show(string.Format("数值输入异常 【{0}】，请重新输入！", new object[] { txt.Text }));
                    e.Cancel = true;
                }
            }
            catch (Exception exp)
            {
                MyMessageBox.Show(exp.Message);
            }
        }
    }
    [Serializable]
    public class EachAreaInforNew
    {
        public int StartCol { set; get; }
        public int StartRow { set; get; }
        public int EndCol { set; get; }
        public int EndRow { set; get; }
        public int TotalCount { set; get; }
        public double XPitch { set; get; } = 0.8;
        public double YPitch { set; get; } = 0.8;
        public int XMaxCount { set; get; } = 80;
        public int YMaxCount { set; get; } = 80;
    }
    [Serializable]
    public class EachSheetInforNew
    {
        public EachAreaInforNew AreaInfor1 { set; get; } = new EachAreaInforNew();
        public EachAreaInforNew AreaInfor2 { set; get; } = new EachAreaInforNew();
        public EachAreaInforNew AreaInfor3 { set; get; } = new EachAreaInforNew();
        public EachAreaInforNew AreaInfor4 { set; get; } = new EachAreaInforNew();
        public EachAreaInforNew AreaInfor5 { set; get; } = new EachAreaInforNew();
        public EachAreaInforNew AreaInfor6 { set; get; } = new EachAreaInforNew();
        public EachAreaInforNew AreaInfor7 { set; get; } = new EachAreaInforNew();
        public EachAreaInforNew AreaInfor8 { set; get; } = new EachAreaInforNew();
    }
    [Serializable]
    public class AllSheetInformation
    {
        public EachSheetInforNew SheetInfor1 { set; get; } = new EachSheetInforNew();
        public EachSheetInforNew SheetInfor2 { set; get; } = new EachSheetInforNew();
        public EachSheetInforNew SheetInfor3 { set; get; } = new EachSheetInforNew();
        public EachSheetInforNew SheetInfor4 { set; get; } = new EachSheetInforNew();
    }
}
