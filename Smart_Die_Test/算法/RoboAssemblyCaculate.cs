using Emgu.CV;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public static class RoboAssemblyCaculate
    {

        private static IniFiles Ini = new IniFiles(System.Windows.Forms.Application.StartupPath + "//" + "CaculateParameter.ini");
        static float A = 0;
        static float B = 0;
        static float C = 0;
        static float D = 0;
        static float E = 0;
        static float F = 0;
        public static void CalRobot(PointF[] points_camera, PointF[] points_robot)
        {
            Mat warpMat;
            warpMat = CvInvoke.EstimateRigidTransform(points_camera, points_robot, true);
            Image<Gray, float> img = warpMat.ToImage<Gray, float>();
            A = img.Data[0, 0, 0];
            B = img.Data[0, 1, 0];
            C = img.Data[0, 2, 0];
            D = img.Data[1, 0, 0];
            E = img.Data[1, 1, 0];
            F = img.Data[1, 2, 0];
        }
        public static PointF TransformPoint(PointF pPoint)
        {
            PointF tPoint = new PointF();
            tPoint.X = Convert.ToSingle(A * pPoint.X + B * pPoint.Y + C);
            tPoint.Y = Convert.ToSingle(D * pPoint.X + E * pPoint.Y + F);
            return tPoint;
        }
        public static void LoadCaculateParameter()
        {
            A = Convert.ToSingle(Ini.IniReadValue("CaculateParameter", "A"));
            B = Convert.ToSingle(Ini.IniReadValue("CaculateParameter", "B"));
            C = Convert.ToSingle(Ini.IniReadValue("CaculateParameter", "C"));
            D = Convert.ToSingle(Ini.IniReadValue("CaculateParameter", "D"));
            E = Convert.ToSingle(Ini.IniReadValue("CaculateParameter", "E"));
            F = Convert.ToSingle(Ini.IniReadValue("CaculateParameter", "F"));
        }
        public static void SaveCaculateParameter()
        {
            Ini.IniWriteValue("CaculateParameter", "A", A.ToString());
            Ini.IniWriteValue("CaculateParameter", "B", B.ToString());
            Ini.IniWriteValue("CaculateParameter", "C", C.ToString());
            Ini.IniWriteValue("CaculateParameter", "D", D.ToString());
            Ini.IniWriteValue("CaculateParameter", "E", E.ToString());
            Ini.IniWriteValue("CaculateParameter", "F", F.ToString());
        }

        public static void LoadCaculateRotationParameter()
        {
            CenterX = Convert.ToSingle(Ini.IniReadValue("CaculateParameter", "CenterX"));
            CenterY = Convert.ToSingle(Ini.IniReadValue("CaculateParameter", "CenterY"));
            RotationR = Convert.ToSingle(Ini.IniReadValue("CaculateParameter", "RotationR"));

        }

        public static void SaveCaculateRotationParameter()
        {
            Ini.IniWriteValue("CaculateParameter", "CenterX", CenterX.ToString());
            Ini.IniWriteValue("CaculateParameter", "CenterY", CenterY.ToString());
            Ini.IniWriteValue("CaculateParameter", "RotationR", RotationR.ToString());
        }
        public static void SaveBlueTapeCaculateRotationParameter()
        {
            Ini.IniWriteValue("CaculateParameter", "BlueTapeCenterX", BlueTapeCenterX.ToString());
            Ini.IniWriteValue("CaculateParameter", "BlueTapeCenterY", BlueTapeCenterY.ToString());
            Ini.IniWriteValue("CaculateParameter", "BlueTapeRotationR", BlueTapeRotationR.ToString());
        }
        public static void LoadBlueTapeCaculateRotationParameter()
        {
            try
            {
                BlueTapeCenterX = Convert.ToSingle(Ini.IniReadValue("CaculateParameter", "BlueTapeCenterX"));
                BlueTapeCenterY = Convert.ToSingle(Ini.IniReadValue("CaculateParameter", "BlueTapeCenterY"));
                BlueTapeRotationR = Convert.ToSingle(Ini.IniReadValue("CaculateParameter", "BlueTapeRotationR"));
            }
            catch (Exception)
            {

                //throw;
            }


        }

        /// <summary>
        /// 一个点跟随任意一点旋转获取新点位置
        /// </summary>
        /// <returns> 新X Y的位置 </returns>
        public static Tuple<double, double> CalcRotationPositionFunction(double posX, double posY, double centerX, double CenterY, double angle = 1)
        {
            var angelPosX = (posX - centerX) * Math.Cos(angle * Math.PI / 180) - (posY - CenterY) * Math.Sin(angle * Math.PI / 180) + centerX;
            var angelPosY = (posX - centerX) * Math.Sin(angle * Math.PI / 180) + (posY - CenterY) * Math.Cos(angle * Math.PI / 180) + CenterY;
            return new Tuple<double, double>(angelPosX, angelPosY);
        }

        public static double CenterX = 0;
        public static double CenterY = 0;
        public static double RotationR = 0;

        public static double BlueTapeCenterX = 0;
        public static double BlueTapeCenterY = 0;
        public static double BlueTapeRotationR = 0;
        public static void CaculateRotationCenter(PointF P1, PointF P2, double Angle)
        {
            double Dis = Math.Sqrt((P1.X - P2.X)) + Math.Sqrt(P1.Y - P2.Y);
            RotationR = (Dis / 2) / Math.Sin((Angle * Math.PI / 180) / 2);
            PointF t = new PointF();
            t.X = Convert.ToSingle((1 - RotationR / Dis) * P1.X + (RotationR / Dis) * P2.X);
            t.Y = Convert.ToSingle((1 - RotationR / Dis) * P1.Y + (RotationR / Dis) * P2.Y);
            CenterX = Math.Cos((90 - Angle / 2) * Math.PI / 180) * (t.X - P1.X) - Math.Sin((90 - Angle / 2) * Math.PI / 180) * (t.Y - P1.Y) + P1.X;
            CenterY = Math.Cos((90 - Angle / 2) * Math.PI / 180) * (t.Y - P1.Y) - Math.Sin((90 - Angle / 2) * Math.PI / 180) * (t.X - P1.X) + P1.Y;

        }
        public static void CaculateRotationCenter(PointF P1, PointF P2, PointF P3)
        {
            double a = P1.X - P2.X;// X1-X2
            double b = P1.Y - P2.Y;//Y1-Y2
            double c = P1.X - P3.X;//X1-X3
            double d = P1.Y - P3.Y;//Y1-Y3
            double aa = Math.Pow(P1.X, 2) - Math.Pow(P2.X, 2);//X1^2-X2^2
            double bb = Math.Pow(P2.Y, 2) - Math.Pow(P1.Y, 2);//Y2^2-Y1^2
            double cc = Math.Pow(P1.X, 2) - Math.Pow(P3.X, 2);//X1^2-X3^2
            double dd = Math.Pow(P3.Y, 2) - Math.Pow(P1.Y, 2);//Y3^2-Y1^2
            double E = (aa - bb) / 2;
            double F = (cc - dd) / 2;
            double resultY = (a * F - c * E) / (a * d - b * c);
            double resultX = (F * b - E * d) / (b * c - a * d);
            double resultR = Math.Sqrt((Math.Pow((P1.X - resultX), 2)) + (Math.Pow((P1.Y - resultY), 2)));
            CenterX = resultX;
            CenterY = resultY;
            RotationR = resultR;

        }

        public static void BlueTapeCaculateRotationCenter(PointF P1, PointF P2, PointF P3)
        {
            double a = P1.X - P2.X;// X1-X2
            double b = P1.Y - P2.Y;//Y1-Y2
            double c = P1.X - P3.X;//X1-X3
            double d = P1.Y - P3.Y;//Y1-Y3
            double aa = Math.Pow(P1.X, 2) - Math.Pow(P2.X, 2);//X1^2-X2^2
            double bb = Math.Pow(P2.Y, 2) - Math.Pow(P1.Y, 2);//Y2^2-Y1^2
            double cc = Math.Pow(P1.X, 2) - Math.Pow(P3.X, 2);//X1^2-X3^2
            double dd = Math.Pow(P3.Y, 2) - Math.Pow(P1.Y, 2);//Y3^2-Y1^2
            double E = (aa - bb) / 2;
            double F = (cc - dd) / 2;
            double resultY = (a * F - c * E) / (a * d - b * c);
            double resultX = (F * b - E * d) / (b * c - a * d);
            double resultR = Math.Sqrt((Math.Pow((P1.X - resultX), 2)) + (Math.Pow((P1.Y - resultY), 2)));
            BlueTapeCenterX = resultX;
            BlueTapeCenterY = resultY;
            BlueTapeRotationR = resultR;
        }      
    }
   

    public class PointInfor
    {
        public double X { set; get; }
        public double Y { set; get; }
        public double R { set; get; }
    }
}
