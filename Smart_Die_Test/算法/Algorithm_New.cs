
using MathNet.Numerics.LinearRegression;
using NationalInstruments.DataInfrastructure.Primitives;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public enum TestItemName
    {
        Svf,
        Vr,
        Ir,

        EA_Ipdr1,
        EA_Ipdr2,
        EA_RS1,
        SOA_RS1,
        EA_RO1,
        EA_RO2,


        #region Lumentum COS

        Ith2P,
        Ith2P_Fine,//Ranman 精扫描
        Iop1,
        Iop2,
        Iop3,

        Iop4,//by YXG 20260103 添加Iop4，5，6
        Iop5,
        Iop6,

        Iop_dc_EqualZero,//YXG 20250731 判断Iop(Iop3)是否等于0
        Vop1,
        Vop2,
        Vop3,
        SEop1,
        SEop2,
        SEop3,
        Pf1,
        Pf2,
        Pf3,
        Pf4,
        Vf1,
        Vf2,
        Vf3,
        Vf4,
        SEf1,
        SEf2,
        SEf3,
        SEf4,
        Rd1,
        Rd2,
        Rd3,
        Rd4,
        Px1,
        Px2,
        Px3,
        Vx1,
        Vx2,
        Vx3,
        SEx1,
        SEx2,
        SEx3,
        Rdx1,
        Rdx2,
        Rdx3,
        SE1,
        SE2,
        SE3,
        Rs1,
        Rs2,
        Rs3,
        Pmax,
        Isat,
        Imax,
        LiPo1,
        Liop2,
        Kink2,
        Pk2,
        Ik2,

        PCE,
        PCE1,
        PCE2,
        PCE3,
        Iop_b,
        Vop_b,
        Pmax_b,
        Isat_b,
        Imax_b,
        BPo1,
        BPo2,
        BPo3,
        BPf1,
        BPf2,
        BPf3,
        BPf4,
        Pofb1,
        Pofb2,
        Pofb3,
        BPx1,
        BPx2,
        BPx3,

        BRspf1,
        BRspf2,
        BRspf3,
        BRspf4,
        SELMT,
        Rs,


        // zxf 20250116
        Reverse_Voltage,
        ConnectivityCheck_Short,
        ConnectivityCheck_Open,
        ConnectivityCheck_Voltage,
        ConnectivityCheck_Current,
        Idc_int,
        P_at_fixed_I,
        Kinkcur,
        ModeHop_Pwr_Low,
        ModeHop_Cur_Low,
        ModeHop_Pwr,
        ModeHop_Cur,

        SidePeakWL_at_Iop,
        Amp_at_SidePKWL_Iop,
        MeanWL, // 待客户确认
        Sigma, // Sigma(Spec_width)
        WL_Range,

        RolloverCur,
        RolloverPwr,

        //Par_cent_Iop, // 待客户确认
        //Perp_cent_Iop, // 待客户确认

        #endregion

        #region OSA1

        Lp1,
        LPPower1,
        LcTH1,
        LcE1,
        LcR1,
        dLTH1,
        dLE1,
        dLR1,
        Lm1,
        SMSR1,
        dLps1,
        STBND1,
        dLpBtm1,
        Ls1_S1,
        Ls1_S2,
        Ls1_S0,
        Lp1_S2_L,
        Lps1_S2_L,
        Lp1_S2_R,
        Lps1_S2_R,
        Lp1_S0_L,
        Lps1_S0_L,
        Lp1_S0_R,
        Lps1_S0_R,
        LpEL1,
        dLpEL1,
        DGain1,
        FPMeanWL1,
        FPPeakWL1,
        FPSpecWidth1,
        FPPeakPower1,
        FPModeNo1,
        FPTotalPower1,
        ModeHop1,
        HFP1,

        Power1,
        Current1,
        SidePKWL1,
        Amp_at_SidePKWL1,
        sigma1, // sigma(Spec_width)_1  // 待客户确认

        #endregion

        #region OSA2

        Lp2,
        LPPower2,
        LcTH2,
        LcE2,
        LcR2,
        dLTH2,
        dLE2,
        dLR2,
        Lm2,
        SMSR2,
        dLps2,
        STBND2,
        dLpBtm2,
        LpEL2,
        dLpEL2,
        DGain2,
        FPMeanWL2,
        FPPeakWL2,
        FPSpecWidth2,
        FPPeakPower2,
        FPModeNo2,
        FPTotalPower2,
        ModeHop2,
        HFP2,
        Ls2_S1,
        Ls2_S2,
        Ls2_S0,
        Lp2_S2_L,
        Lps2_S2_L,
        Lp2_S2_R,
        Lps2_S2_R,
        Lp2_S0_L,
        Lps2_S0_L,
        Lp2_S0_R,
        Lps2_S0_R,

        Power2,
        Current2,
        SidePKWL2,
        Amp_at_SidePKWL2,
        sigma_2, // sigma(Spec_width)_2  // 待客户确认

        #endregion

        #region OSA3

        Lp3,
        LPPower3,
        LcTH3,
        LcE3,
        LcR3,
        dLTH3,
        dLE3,
        dLR3,
        Lm3,
        SMSR3,
        dLps3,
        STBND3,
        dLpBtm3,
        Ls3_S1,
        Ls3_S2,
        Ls3_S0,
        Lp3_S2_L,
        Lps3_S2_L,
        Lp3_S2_R,
        Lps3_S2_R,
        Lp3_S0_L,
        Lps3_S0_L,
        Lp3_S0_R,
        Lps3_S0_R,
        LpEL3,
        dLpEL3,
        DGain3,
        FPMeanWL3,
        FPPeakWL3,
        FPSpecWidth3,
        FPPeakPower3,
        FPModeNo3,
        FPTotalPower3,
        ModeHop3,
        HFP3,

        Power3,
        Current3,
        SidePKWL3,
        Amp_at_SidePKWL3,
        sigma3, // sigma(Spec_width)_3  // 待客户确认

        #endregion

        #region OSA4

        Lp4,
        LPPower4,
        LcTH4,
        LcE4,
        LcR4,
        dLTH4,
        dLE4,
        dLR4,
        Lm4,
        SMSR4,
        dLps4,
        STBND4,
        dLpBtm4,
        Ls4_S1,
        Ls4_S2,
        Ls4_S0,
        Lp4_S2_L,
        Lps4_S2_L,
        Lp4_S2_R,
        Lps4_S2_R,
        Lp4_S0_L,
        Lps4_S0_L,
        Lp4_S0_R,
        Lps4_S0_R,
        LpEL4,
        dLpEL4,
        DGain4,
        FPMeanWL4,
        FPPeakWL4,
        FPSpecWidth4,
        FPPeakPower4,
        FPModeNo4,
        FPTotalPower4,
        ModeHop4,
        HFP4,

        Power4,
        Current4,
        SidePKWL4,
        Amp_at_SidePKWL4,
        sigma4, // sigma(Spec_width)_4  // 待客户确认

        #endregion

        #region OSA5

        Lp5,
        LPPower5,
        LcTH5,
        LcE5,
        LcR5,
        dLTH5,
        dLE5,
        dLR5,
        Lm5,
        SMSR5,
        dLps5,
        STBND5,
        dLpBtm5,
        Ls5_S1,
        Ls5_S2,
        Ls5_S0,
        Lp5_S2_L,
        Lps5_S2_L,
        Lp5_S2_R,
        Lps5_S2_R,
        Lp5_S0_L,
        Lps5_S0_L,
        Lp5_S0_R,
        Lps5_S0_R,
        LpEL5,
        dLpEL5,
        DGain5,
        FPMeanWL5,
        FPPeakWL5,
        FPSpecWidth5,
        FPPeakPower5,
        FPModeNo5,
        FPTotalPower5,
        ModeHop5,
        HFP5,

        Power5,
        Current5,
        SidePKWL5,
        Amp_at_SidePKWL5,
        sigma5, // sigma(Spec_width)_5  // 待客户确认

        #endregion

        #region FFP

        Fh,
        Fv,
        dFh,
        dFv,
        AR,
        FHCenter,
        FVCenter,
        #endregion

        //#region LIV1
        //Ith2P,
        //Pth2P,
        //Vth2P,
        //Ith4P,
        //Pth4P,
        //Vth4P,
        //IthD,
        //PthD,
        //VthD,
        //IthN,
        //PthN,
        //VthN,
        //Iop1,
        //Iop2,
        //Iop3,
        //Vop1,
        //Vop2,
        //Vop3,
        //SEop1,
        //SEop2,
        //SEop3,
        //Pf1,
        //Pf2,
        //Pf3,
        //Vf1,
        //Vf2,
        //Vf3,
        //SEf1,
        //SEf2,
        //SEf3,
        //Rd1,
        //Rd2,
        //Rd3,
        //Px1,
        //Px2,
        //Px3,
        //Vx1,
        //Vx2,
        //Vx3,
        //SEx1,
        //SEx2,
        //SEx3,
        //Rdx1,
        //Rdx2,
        //Rdx3,
        //SE1,
        //SE2,
        //SE3,
        //Rs1,
        //Rs2,
        //Rs3,
        //SE_max,
        //LiPo1,
        //LiPo2,
        //LiPo3,
        //Kink1,
        //Kink2,
        //Pk2,
        //Ik2,
        //Kink3,
        //Ik3,
        //Kink4,
        //Ik4,
        //Pmax,
        //Isat,
        //Imax,
        //Ith_B2P,
        //Pth_B2P,
        //Vth_B2P,
        //Ith_B4P,
        //Pth_B4P,
        //Vth_B4P,
        //Ith_bD,
        //Pth_bD,
        //Vth_bD,
        //Ith_bN,
        //Pth_bN,
        //Vth_bN,
        //Iop_b,
        //Vop_b,
        //Pmax_b,
        //Isat_b,
        //Imax_b,
        //BPo1,
        //BPo2,
        //BPo3,
        //BPf1,
        //BPf2,
        //BPf3,
        //Pofb1,
        //Pofb2,
        //Pofb3,
        //Pffb1,
        //Pffb2,
        //Pffb3,
        //BPx1,
        //BPx2,
        //BPx3,
        //BKink1,
        //BKink2,
        //BPk2,
        //BIk2,
        //BKink3,
        //BIk3,
        //Idop1,
        //Idop2,
        //Idop3,
        //Idop4,

        //SERation,
        //PfRation,
        //DITH,

        //#endregion

        //#region LIV2
        //Ith2P2,
        //Pth2P2,
        //Vth2P2,
        //Ith4P2,
        //Pth4P2,
        //Vth4P2,
        //IthD2,
        //PthD2,
        //VthD2,
        //IthN2,
        //PthN2,
        //VthN2,
        //Iop12,
        //Iop22,
        //Iop32,
        //Vop12,
        //Vop22,
        //Vop32,
        //SEop12,
        //SEop22,
        //SEop32,
        //Pf12,
        //Pf22,
        //Pf32,
        //Vf12,
        //Vf22,
        //Vf32,
        //SEf12,
        //SEf22,
        //SEf32,
        //Rd12,
        //Rd22,
        //Rd32,
        //Px12,
        //Px22,
        //Px32,
        //Vx12,
        //Vx22,
        //Vx32,
        //SEx12,
        //SEx22,
        //SEx32,
        //Rdx12,
        //Rdx22,
        //Rdx32,
        //SE12,
        //SE22,
        //SE32,
        //Rs12,
        //Rs22,
        //Rs32,
        //SE_max2,
        //LiPo12,
        //LiPo22,
        //LiPo32,
        //Kink12,
        //Kink22,
        //Pk22,
        //Ik22,
        //Kink32,
        //Ik32,
        //Kink42,
        //Pmax2,
        //Isat2,
        //Imax2,
        //Ith_B2P2,
        //Pth_B2P2,
        //Vth_B2P2,
        //Ith_B4P2,
        //Pth_B4P2,
        //Vth_B4P2,
        //Ith_bD2,
        //Pth_bD2,
        //Vth_bD2,
        //Ith_bN2,
        //Pth_bN2,
        //Vth_bN2,
        //Iop_b2,
        //Vop_b2,
        //Pmax_b2,
        //Isat_b2,
        //Imax_b2,
        //BPo12,
        //BPo22,
        //BPo32,
        //BPf12,
        //BPf22,
        //BPf32,
        //Pofb12,
        //Pofb22,
        //Pofb32,
        //Pffb12,
        //Pffb22,
        //Pffb32,
        //BPx12,
        //BPx22,
        //BPx32,
        //BKink12,
        //BKink22,
        //BPk22,
        //BIk22,
        //BKink32,
        //BIk32,
        //Idop12,
        //Idop22,
        //Idop32,
        //Idop42,
        //#endregion

        //#region LIV3
        //Ith2P3,
        //Pth2P3,
        //Vth2P3,
        //Ith4P3,
        //Pth4P3,
        //Vth4P3,
        //IthD3,
        //PthD3,
        //VthD3,
        //IthN3,
        //PthN3,
        //VthN3,
        //Iop13,
        //Iop23,
        //Iop33,
        //Vop13,
        //Vop23,
        //Vop33,
        //SEop13,
        //SEop23,
        //SEop33,
        //Pf13,
        //Pf23,
        //Pf33,
        //Vf13,
        //Vf23,
        //Vf33,
        //SEf13,
        //SEf23,
        //SEf33,
        //Rd13,
        //Rd23,
        //Rd33,
        //Px13,
        //Px23,
        //Px33,
        //Vx13,
        //Vx23,
        //Vx33,
        //SEx13,
        //SEx23,
        //SEx33,
        //Rdx13,
        //Rdx23,
        //Rdx33,
        //SE13,
        //SE23,
        //SE33,
        //Rs13,
        //Rs23,
        //Rs33,
        //SE_max3,
        //LiPo13,
        //LiPo23,
        //LiPo33,
        //Kink13,
        //Kink23,
        //Pk23,
        //Ik23,
        //Kink33,
        //Ik33,
        //Kink43,
        //Pmax3,
        //Isat3,
        //Imax3,
        //Ith_B2P3,
        //Pth_B2P3,
        //Vth_B2P3,
        //Ith_B4P3,
        //Pth_B4P3,
        //Vth_B4P3,
        //Ith_bD3,
        //Pth_bD3,
        //Vth_bD3,
        //Ith_bN3,
        //Pth_bN3,
        //Vth_bN3,
        //Iop_b3,
        //Vop_b3,
        //Pmax_b3,
        //Isat_b3,
        //Imax_b3,
        //BPo13,
        //BPo23,
        //BPo33,
        //BPf13,
        //BPf23,
        //BPf33,
        //Pofb13,
        //Pofb23,
        //Pofb33,
        //Pffb13,
        //Pffb23,
        //Pffb33,
        //BPx13,
        //BPx23,
        //BPx33,
        //BKink13,
        //BKink23,
        //BPk23,
        //BIk23,
        //BKink33,
        //BIk33,
        //Idop13,
        //Idop23,
        //Idop33,
        //Idop43,
        //#endregion

        //#region LIV4
        //Ith2P4,
        //Pth2P4,
        //Vth2P4,
        //Ith4P4,
        //Pth4P4,
        //Vth4P4,
        //IthD4,
        //PthD4,
        //VthD4,
        //IthN4,
        //PthN4,
        //VthN4,
        //Iop14,
        //Iop24,
        //Iop34,
        //Vop14,
        //Vop24,
        //Vop34,
        //SEop14,
        //SEop24,
        //SEop34,
        //Pf14,
        //Pf24,
        //Pf34,
        //Vf14,
        //Vf24,
        //Vf34,
        //SEf14,
        //SEf24,
        //SEf34,
        //Rd14,
        //Rd24,
        //Rd34,
        //Px14,
        //Px24,
        //Px34,
        //Vx14,
        //Vx24,
        //Vx34,
        //SEx14,
        //SEx24,
        //SEx34,
        //Rdx14,
        //Rdx24,
        //Rdx34,
        //SE14,
        //SE24,
        //SE34,
        //Rs14,
        //Rs24,
        //Rs34,
        //SE_max4,
        //LiPo14,
        //LiPo24,
        //LiPo34,
        //Kink14,
        //Kink24,
        //Pk24,
        //Ik24,
        //Kink34,
        //Ik34,
        //Kink44,
        //Pmax4,
        //Isat4,
        //Imax4,
        //Ith_B2P4,
        //Pth_B2P4,
        //Vth_B2P4,
        //Ith_B4P4,
        //Pth_B4P4,
        //Vth_B4P4,
        //Ith_bD4,
        //Pth_bD4,
        //Vth_bD4,
        //Ith_bN4,
        //Pth_bN4,
        //Vth_bN4,
        //Iop_b4,
        //Vop_b4,
        //Pmax_b4,
        //Isat_b4,
        //Imax_b4,
        //BPo14,
        //BPo24,
        //BPo34,
        //BPf14,
        //BPf24,
        //BPf34,
        //Pofb14,
        //Pofb24,
        //Pofb34,
        //Pffb14,
        //Pffb24,
        //Pffb34,
        //BPx14,
        //BPx24,
        //BPx34,
        //BKink14,
        //BKink24,
        //BPk24,
        //BIk24,
        //BKink34,
        //BIk34,
        //Idop14,
        //Idop24,
        //Idop34,
        //Idop44,
        //#endregion

        //#region EA1

        //DC_ER1,
        //DC_ER2,
        //DC_ER3,

        //EA_RIpd1,
        //EA_RIpd2,
        //PD_EACurrent1,
        //PD_EACurrent2,
        //PD_EACurrent3,
        //PD_EACurrent4,
        //PD_EAPower1,
        //PD_EAPower2,
        //PD_EAPower3,
        //PD_EAPower4,
        //PD_EAPower5,
        //PD_EARearPower1,
        //PD_EARearPower2,
        //PD_EARearPower3,
        //PD_EARearPower4,
        //PD_EA_DCER,

        //IpdMax,
        //VIpdop,
        //PIpdop,

        //DCER_b1,
        //DCER_b2,
        //DCER_b3,

        //EA_Pg1,
        //EA_Pg2,
        //EA_Pg3,
        //EA_Pg4,

        //EA_Rmod1,
        //EA_Rmod2,
        //EA_Rmod3,
        //EA_Rmod4,

        //EA_VX1,
        //EA_VX2,
        //EA_VX3,

        //EA_DEX,

        //EA_Vm1,
        //EA_Vm2,
        //EA_Vm3,
        //EA_Vm4,

        //EA_Pomin,
        //EA_Vmin,
        //EA_TE,

        //EA_Vinf,
        //EA_Pinf,
        //EA_Dem,

        //EA_Vop_Max,
        //EA_Pop_Max,
        //EA_P1_Max,
        //EA_P0_Max,
        //EA_V1_Max,
        //EA_V0_Max,
        //EA_ER_Max,
        //EA_OMA1_Max,
        //EA_OMA2_Max,

        //EA_Vop,
        //EA_Pop,
        //EA_P1,
        //EA_P0,
        //EA_V1,
        //EA_V0,
        //EA_ER,
        //EA_OMA1,
        //EA_OMA2,

        //#endregion

        //#region EA2

        //DC_ER12,
        //DC_ER22,
        //DC_ER32,

        //EA_RIpd12,
        //EA_RIpd22,
        //PD_EACurrent12,
        //PD_EACurrent22,
        //PD_EACurrent32,
        //PD_EACurrent42,
        //PD_EAPower12,
        //PD_EAPower22,
        //PD_EAPower32,
        //PD_EAPower42,
        //PD_EAPower52,
        //PD_EARearPower12,
        //PD_EARearPower22,
        //PD_EARearPower32,
        //PD_EARearPower42,
        //PD_EA_DCER2,

        //IpdMax2,
        //VIpdop2,
        //PIpdop2,

        //DCER_b12,
        //DCER_b22,
        //DCER_b32,

        //EA_Pg12,
        //EA_Pg22,
        //EA_Pg32,
        //EA_Pg42,

        //EA_Rmod12,
        //EA_Rmod22,
        //EA_Rmod32,
        //EA_Rmod42,

        //EA_VX12,
        //EA_VX22,
        //EA_VX32,

        //EA_DEX2,

        //EA_Vm12,
        //EA_Vm22,
        //EA_Vm32,
        //EA_Vm42,

        //EA_Pomin2,
        //EA_Vmin2,
        //EA_TE2,

        //EA_Vinf2,
        //EA_Pinf2,
        //EA_Dem2,

        //EA_Vop_Max2,
        //EA_Pop_Max2,
        //EA_P1_Max2,
        //EA_P0_Max2,
        //EA_V1_Max2,
        //EA_V0_Max2,
        //EA_ER_Max2,
        //EA_OMA1_Max2,
        //EA_OMA2_Max2,

        //EA_Vop2,
        //EA_Pop2,
        //EA_P12,
        //EA_P02,
        //EA_V12,
        //EA_V02,
        //EA_ER2,
        //EA_OMA12,
        //EA_OMA22,

        //#endregion

        //#region EA3

        //DC_ER13,
        //DC_ER23,
        //DC_ER33,

        //EA_RIpd13,
        //EA_RIpd23,
        //PD_EACurrent13,
        //PD_EACurrent23,
        //PD_EACurrent33,
        //PD_EACurrent43,
        //PD_EAPower13,
        //PD_EAPower23,
        //PD_EAPower33,
        //PD_EAPower43,
        //PD_EAPower53,
        //PD_EARearPower13,
        //PD_EARearPower23,
        //PD_EARearPower33,
        //PD_EARearPower43,
        //PD_EA_DCER3,

        //IpdMax3,
        //VIpdop3,
        //PIpdop3,

        //DCER_b13,
        //DCER_b23,
        //DCER_b33,

        //EA_Pg13,
        //EA_Pg23,
        //EA_Pg33,
        //EA_Pg43,

        //EA_Rmod13,
        //EA_Rmod23,
        //EA_Rmod33,
        //EA_Rmod43,

        //EA_VX13,
        //EA_VX23,
        //EA_VX33,

        //EA_DEX3,

        //EA_Vm13,
        //EA_Vm23,
        //EA_Vm33,
        //EA_Vm43,

        //EA_Pomin3,
        //EA_Vmin3,
        //EA_TE3,

        //EA_Vinf3,
        //EA_Pinf3,
        //EA_Dem3,

        //EA_Vop_Max3,
        //EA_Pop_Max3,
        //EA_P1_Max3,
        //EA_P0_Max3,
        //EA_V1_Max3,
        //EA_V0_Max3,
        //EA_ER_Max3,
        //EA_OMA1_Max3,
        //EA_OMA2_Max3,

        //EA_Vop3,
        //EA_Pop3,
        //EA_P13,
        //EA_P03,
        //EA_V13,
        //EA_V03,
        //EA_ER3,
        //EA_OMA13,
        //EA_OMA23,

        //#endregion

        //#region SOA1

        //SOA_Vf1,
        //SOA_Vf2,
        //SOA_Vf3,
        //SOA_Vf4,
        //SOA_Pf1,
        //SOA_Pf2,
        //SOA_Pf3,
        //SOA_Pf4,
        //SOA_BPf1,
        //SOA_BPf2,
        //SOA_BPf3,
        //SOA_BPf4,
        //SOA_Pmax,
        //SOA_Isat,
        //SOA_Rs,
        //SOA_SE,

        //#endregion

        //#region SOA2

        //SOA_Vf12,
        //SOA_Vf22,
        //SOA_Vf32,
        //SOA_Vf42,
        //SOA_Pf12,
        //SOA_Pf22,
        //SOA_Pf32,
        //SOA_Pf42,
        //SOA_BPf12,
        //SOA_BPf22,
        //SOA_BPf32,
        //SOA_BPf42,
        //SOA_Pmax2,
        //SOA_Isat2,
        //SOA_Rs2,
        //SOA_SE2,

        //#endregion

        //#region SOA3

        //SOA_Vf13,
        //SOA_Vf23,
        //SOA_Vf33,
        //SOA_Vf43,
        //SOA_Pf13,
        //SOA_Pf23,
        //SOA_Pf33,
        //SOA_Pf43,
        //SOA_BPf13,
        //SOA_BPf23,
        //SOA_BPf33,
        //SOA_BPf43,
        //SOA_Pmax3,
        //SOA_Isat3,
        //SOA_Rs3,
        //SOA_SE3,

        //#endregion

        // 老化后数据

        DeltaIth_MA,
        DeltaIth_PCT,
        DeltaPWL_NM,
        DeltaIop_PCT,


        mPDOrderCheck,
        mPDNoise,
        MPD_AT_M2V,
        Rs_MPD
    }

    #region Item

    public enum LIVItemName
    {
        #region Lumentum COS
        Ith2P,
        Ith2P_Fine,
        Iop1,
        Iop2,
        Iop3,

        Iop4,//YXG 20260103 添加Iop4，5，6
        Iop5,
        Iop6,

        Iop_dc_EqualZero,//YXG 20250731 判断Iop(Iop3)是否等于0
        Vop1,
        Vop2,
        Vop3,
        SEop1,
        SEop2,
        SEop3,
        Pf1,
        Pf2,
        Pf3,
        Vf1,
        Vf2,
        Vf3,
        SEf1,
        SEf2,
        SEf3,
        Rd1,
        Rd2,
        Rd3,
        Px1,
        Px2,
        Px3,
        Vx1,
        Vx2,
        Vx3,
        SEx1,
        SEx2,
        SEx3,
        Rdx1,
        Rdx2,
        Rdx3,
        SE1,
        SE2,
        SE3,
        Rs1,
        Rs2,
        Rs3,
        Pmax,
        Isat,
        Imax,
        // LiPo2,
        Kink2,
        Pk2,
        Ik2,

        PCE,
        PCE1,
        PCE2,
        PCE3,
        Iop_b,
        Vop_b,
        Pmax_b,
        Isat_b,
        Imax_b,
        BPo1,
        BPo2,
        BPo3,
        BPf1,
        BPf2,
        BPf3,
        Pofb1,
        Pofb2,
        Pofb3,
        BPx1,
        BPx2,
        BPx3,

        BRspf1,
        BRspf2,
        BRspf3,
        Liop2,
        SELMT,
        Rs,


        // zxf 20250116
        Reverse_Voltage,
        ConnectivityCheck_Short,
        ConnectivityCheck_Open,
        ConnectivityCheck_Voltage,
        ConnectivityCheck_Current,
        Idc_int,
        P_at_fixed_I,
        Kinkcur,
        ModeHop_Pwr_Low,
        ModeHop_Cur_Low,
        ModeHop_Pwr,
        ModeHop_Cur,
        RolloverCur,
        RolloverPwr,
        mPDOrderCheck,
        mPDNoise,
        MPD_AT_M2V,
        Rs_MPD
        #endregion
        //#region LIV1
        //Ith2P,
        //Pth2P,
        //Vth2P,
        //Ith4P,
        //Pth4P,
        //Vth4P,
        //IthD,
        //PthD,
        //VthD,
        //IthN,
        //PthN,
        //VthN,
        //Iop1,
        //Iop2,
        //Iop3,
        //Vop1,
        //Vop2,
        //Vop3,
        //SEop1,
        //SEop2,
        //SEop3,
        //Pf1,
        //Pf2,
        //Pf3,
        //Vf1,
        //Vf2,
        //Vf3,
        //SEf1,
        //SEf2,
        //SEf3,
        //Rd1,
        //Rd2,
        //Rd3,
        //Px1,
        //Px2,
        //Px3,
        //Vx1,
        //Vx2,
        //Vx3,
        //SEx1,
        //SEx2,
        //SEx3,
        //Rdx1,
        //Rdx2,
        //Rdx3,
        //SE1,
        //SE2,
        //SE3,
        //Rs1,
        //Rs2,
        //Rs3,
        //SE_max,
        //LiPo1,
        //LiPo2,
        //LiPo3,
        //Kink1,
        //Kink2,
        //Pk2,
        //Ik2,
        //Kink3,
        //Ik3,
        //Kink4,
        //Ik4,
        //Pmax,
        //Isat,
        //Imax,
        //Ith_B2P,
        //Pth_B2P,
        //Vth_B2P,
        //Ith_B4P,
        //Pth_B4P,
        //Vth_B4P,
        //Ith_bD,
        //Pth_bD,
        //Vth_bD,
        //Ith_bN,
        //Pth_bN,
        //Vth_bN,
        //Iop_b,
        //Vop_b,
        //Pmax_b,
        //Isat_b,
        //Imax_b,
        //BPo1,
        //BPo2,
        //BPo3,
        //BPf1,
        //BPf2,
        //BPf3,
        //Pofb1,
        //Pofb2,
        //Pofb3,
        //Pffb1,
        //Pffb2,
        //Pffb3,
        //BPx1,
        //BPx2,
        //BPx3,
        //BKink1,
        //BKink2,
        //BPk2,
        //BIk2,
        //BKink3,
        //BIk3,
        //Idop1,
        //Idop2,
        //Idop3,
        //Idop4,

        //SERation,
        //PfRation,
        //DITH,

        //#endregion
    }

    public enum LIVItemName2
    {
        //#region LIV2
        //Ith2P2,
        //Pth2P2,
        //Vth2P2,
        //Ith4P2,
        //Pth4P2,
        //Vth4P2,
        //IthD2,
        //PthD2,
        //VthD2,
        //IthN2,
        //PthN2,
        //VthN2,
        //Iop12,
        //Iop22,
        //Iop32,
        //Vop12,
        //Vop22,
        //Vop32,
        //SEop12,
        //SEop22,
        //SEop32,
        //Pf12,
        //Pf22,
        //Pf32,
        //Vf12,
        //Vf22,
        //Vf32,
        //SEf12,
        //SEf22,
        //SEf32,
        //Rd12,
        //Rd22,
        //Rd32,
        //Px12,
        //Px22,
        //Px32,
        //Vx12,
        //Vx22,
        //Vx32,
        //SEx12,
        //SEx22,
        //SEx32,
        //Rdx12,
        //Rdx22,
        //Rdx32,
        //SE12,
        //SE22,
        //SE32,
        //Rs12,
        //Rs22,
        //Rs32,
        //SE_max2,
        //LiPo12,
        //LiPo22,
        //LiPo32,
        //Kink12,
        //Kink22,
        //Pk22,
        //Ik22,
        //Kink32,
        //Ik32,
        //Kink42,
        //Pmax2,
        //Isat2,
        //Imax2,
        //Ith_B2P2,
        //Pth_B2P2,
        //Vth_B2P2,
        //Ith_B4P2,
        //Pth_B4P2,
        //Vth_B4P2,
        //Ith_bD2,
        //Pth_bD2,
        //Vth_bD2,
        //Ith_bN2,
        //Pth_bN2,
        //Vth_bN2,
        //Iop_b2,
        //Vop_b2,
        //Pmax_b2,
        //Isat_b2,
        //Imax_b2,
        //BPo12,
        //BPo22,
        //BPo32,
        //BPf12,
        //BPf22,
        //BPf32,
        //Pofb12,
        //Pofb22,
        //Pofb32,
        //Pffb12,
        //Pffb22,
        //Pffb32,
        //BPx12,
        //BPx22,
        //BPx32,
        //BKink12,
        //BKink22,
        //BPk22,
        //BIk22,
        //BKink32,
        //BIk32,
        //Idop12,
        //Idop22,
        //Idop32,
        //Idop42,
        //#endregion
    }

    public enum LIVItemName3
    {
        //#region LIV3
        //Ith2P3,
        //Pth2P3,
        //Vth2P3,
        //Ith4P3,
        //Pth4P3,
        //Vth4P3,
        //IthD3,
        //PthD3,
        //VthD3,
        //IthN3,
        //PthN3,
        //VthN3,
        //Iop13,
        //Iop23,
        //Iop33,
        //Vop13,
        //Vop23,
        //Vop33,
        //SEop13,
        //SEop23,
        //SEop33,
        //Pf13,
        //Pf23,
        //Pf33,
        //Vf13,
        //Vf23,
        //Vf33,
        //SEf13,
        //SEf23,
        //SEf33,
        //Rd13,
        //Rd23,
        //Rd33,
        //Px13,
        //Px23,
        //Px33,
        //Vx13,
        //Vx23,
        //Vx33,
        //SEx13,
        //SEx23,
        //SEx33,
        //Rdx13,
        //Rdx23,
        //Rdx33,
        //SE13,
        //SE23,
        //SE33,
        //Rs13,
        //Rs23,
        //Rs33,
        //SE_max3,
        //LiPo13,
        //LiPo23,
        //LiPo33,
        //Kink13,
        //Kink23,
        //Pk23,
        //Ik23,
        //Kink33,
        //Ik33,
        //Kink43,
        //Pmax3,
        //Isat3,
        //Imax3,
        //Ith_B2P3,
        //Pth_B2P3,
        //Vth_B2P3,
        //Ith_B4P3,
        //Pth_B4P3,
        //Vth_B4P3,
        //Ith_bD3,
        //Pth_bD3,
        //Vth_bD3,
        //Ith_bN3,
        //Pth_bN3,
        //Vth_bN3,
        //Iop_b3,
        //Vop_b3,
        //Pmax_b3,
        //Isat_b3,
        //Imax_b3,
        //BPo13,
        //BPo23,
        //BPo33,
        //BPf13,
        //BPf23,
        //BPf33,
        //Pofb13,
        //Pofb23,
        //Pofb33,
        //Pffb13,
        //Pffb23,
        //Pffb33,
        //BPx13,
        //BPx23,
        //BPx33,
        //BKink13,
        //BKink23,
        //BPk23,
        //BIk23,
        //BKink33,
        //BIk33,
        //Idop13,
        //Idop23,
        //Idop33,
        //Idop43,
        //#endregion
    }

    public enum LIVItemName4
    {
        //#region LIV4
        //Ith2P4,
        //Pth2P4,
        //Vth2P4,
        //Ith4P4,
        //Pth4P4,
        //Vth4P4,
        //IthD4,
        //PthD4,
        //VthD4,
        //IthN4,
        //PthN4,
        //VthN4,
        //Iop14,
        //Iop24,
        //Iop34,
        //Vop14,
        //Vop24,
        //Vop34,
        //SEop14,
        //SEop24,
        //SEop34,
        //Pf14,
        //Pf24,
        //Pf34,
        //Vf14,
        //Vf24,
        //Vf34,
        //SEf14,
        //SEf24,
        //SEf34,
        //Rd14,
        //Rd24,
        //Rd34,
        //Px14,
        //Px24,
        //Px34,
        //Vx14,
        //Vx24,
        //Vx34,
        //SEx14,
        //SEx24,
        //SEx34,
        //Rdx14,
        //Rdx24,
        //Rdx34,
        //SE14,
        //SE24,
        //SE34,
        //Rs14,
        //Rs24,
        //Rs34,
        //SE_max4,
        //LiPo14,
        //LiPo24,
        //LiPo34,
        //Kink14,
        //Kink24,
        //Pk24,
        //Ik24,
        //Kink34,
        //Ik34,
        //Kink44,
        //Pmax4,
        //Isat4,
        //Imax4,
        //Ith_B2P4,
        //Pth_B2P4,
        //Vth_B2P4,
        //Ith_B4P4,
        //Pth_B4P4,
        //Vth_B4P4,
        //Ith_bD4,
        //Pth_bD4,
        //Vth_bD4,
        //Ith_bN4,
        //Pth_bN4,
        //Vth_bN4,
        //Iop_b4,
        //Vop_b4,
        //Pmax_b4,
        //Isat_b4,
        //Imax_b4,
        //BPo14,
        //BPo24,
        //BPo34,
        //BPf14,
        //BPf24,
        //BPf34,
        //Pofb14,
        //Pofb24,
        //Pofb34,
        //Pffb14,
        //Pffb24,
        //Pffb34,
        //BPx14,
        //BPx24,
        //BPx34,
        //BKink14,
        //BKink24,
        //BPk24,
        //BIk24,
        //BKink34,
        //BIk34,
        //Idop14,
        //Idop24,
        //Idop34,
        //Idop44,

        //#endregion
    }

    public enum EAItemName
    {
        //#region EA1

        //DC_ER1,
        //DC_ER2,
        //DC_ER3,

        //EA_RIpd1,
        //EA_RIpd2,
        //PD_EACurrent1,
        //PD_EACurrent2,
        //PD_EACurrent3,
        //PD_EACurrent4,
        //PD_EAPower1,
        //PD_EAPower2,
        //PD_EAPower3,
        //PD_EAPower4,
        //PD_EAPower5,
        //PD_EARearPower1,
        //PD_EARearPower2,
        //PD_EARearPower3,
        //PD_EARearPower4,
        //PD_EA_DCER,

        //IpdMax,
        //VIpdop,
        //PIpdop,

        //DCER_b1,
        //DCER_b2,
        //DCER_b3,

        //EA_Pg1,
        //EA_Pg2,
        //EA_Pg3,
        //EA_Pg4,

        //EA_Rmod1,
        //EA_Rmod2,
        //EA_Rmod3,
        //EA_Rmod4,

        //EA_VX1,
        //EA_VX2,
        //EA_VX3,

        //EA_DEX,

        //EA_Vm1,
        //EA_Vm2,
        //EA_Vm3,
        //EA_Vm4,

        //EA_Pomin,
        //EA_Vmin,
        //EA_TE,

        //EA_Vinf,
        //EA_Pinf,
        //EA_Dem,

        //EA_Vop_Max,
        //EA_Pop_Max,
        //EA_P1_Max,
        //EA_P0_Max,
        //EA_V1_Max,
        //EA_V0_Max,
        //EA_ER_Max,
        //EA_OMA1_Max,
        //EA_OMA2_Max,

        //EA_Vop,
        //EA_Pop,
        //EA_P1,
        //EA_P0,
        //EA_V1,
        //EA_V0,
        //EA_ER,
        //EA_OMA1,
        //EA_OMA2,

        //#endregion
    }

    public enum EAItemName2
    {
        //#region EA2

        //DC_ER12,
        //DC_ER22,
        //DC_ER32,

        //EA_RIpd12,
        //EA_RIpd22,
        //PD_EACurrent12,
        //PD_EACurrent22,
        //PD_EACurrent32,
        //PD_EACurrent42,
        //PD_EAPower12,
        //PD_EAPower22,
        //PD_EAPower32,
        //PD_EAPower42,
        //PD_EAPower52,
        //PD_EARearPower12,
        //PD_EARearPower22,
        //PD_EARearPower32,
        //PD_EARearPower42,
        //PD_EA_DCER2,

        //IpdMax2,
        //VIpdop2,
        //PIpdop2,

        //DCER_b12,
        //DCER_b22,
        //DCER_b32,

        //EA_Pg12,
        //EA_Pg22,
        //EA_Pg32,
        //EA_Pg42,

        //EA_Rmod12,
        //EA_Rmod22,
        //EA_Rmod32,
        //EA_Rmod42,

        //EA_VX12,
        //EA_VX22,
        //EA_VX32,

        //EA_DEX2,

        //EA_Vm12,
        //EA_Vm22,
        //EA_Vm32,
        //EA_Vm42,

        //EA_Pomin2,
        //EA_Vmin2,
        //EA_TE2,

        //EA_Vinf2,
        //EA_Pinf2,
        //EA_Dem2,

        //EA_Vop_Max2,
        //EA_Pop_Max2,
        //EA_P1_Max2,
        //EA_P0_Max2,
        //EA_V1_Max2,
        //EA_V0_Max2,
        //EA_ER_Max2,
        //EA_OMA1_Max2,
        //EA_OMA2_Max2,

        //EA_Vop2,
        //EA_Pop2,
        //EA_P12,
        //EA_P02,
        //EA_V12,
        //EA_V02,
        //EA_ER2,
        //EA_OMA12,
        //EA_OMA22,

        //#endregion
    }

    public enum EAItemName3
    {
        //#region EA3

        //DC_ER13,
        //DC_ER23,
        //DC_ER33,

        //EA_RIpd13,
        //EA_RIpd23,
        //PD_EACurrent13,
        //PD_EACurrent23,
        //PD_EACurrent33,
        //PD_EACurrent43,
        //PD_EAPower13,
        //PD_EAPower23,
        //PD_EAPower33,
        //PD_EAPower43,
        //PD_EAPower53,
        //PD_EARearPower13,
        //PD_EARearPower23,
        //PD_EARearPower33,
        //PD_EARearPower43,
        //PD_EA_DCER3,

        //IpdMax3,
        //VIpdop3,
        //PIpdop3,

        //DCER_b13,
        //DCER_b23,
        //DCER_b33,

        //EA_Pg13,
        //EA_Pg23,
        //EA_Pg33,
        //EA_Pg43,

        //EA_Rmod13,
        //EA_Rmod23,
        //EA_Rmod33,
        //EA_Rmod43,

        //EA_VX13,
        //EA_VX23,
        //EA_VX33,

        //EA_DEX3,

        //EA_Vm13,
        //EA_Vm23,
        //EA_Vm33,
        //EA_Vm43,

        //EA_Pomin3,
        //EA_Vmin3,
        //EA_TE3,

        //EA_Vinf3,
        //EA_Pinf3,
        //EA_Dem3,

        //EA_Vop_Max3,
        //EA_Pop_Max3,
        //EA_P1_Max3,
        //EA_P0_Max3,
        //EA_V1_Max3,
        //EA_V0_Max3,
        //EA_ER_Max3,
        //EA_OMA1_Max3,
        //EA_OMA2_Max3,

        //EA_Vop3,
        //EA_Pop3,
        //EA_P13,
        //EA_P03,
        //EA_V13,
        //EA_V03,
        //EA_ER3,
        //EA_OMA13,
        //EA_OMA23,

        //#endregion
    }

    public enum SOAItemName
    {
        //#region SOA1

        //SOA_Vf1,
        //SOA_Vf2,
        //SOA_Vf3,
        //SOA_Vf4,
        //SOA_Pf1,
        //SOA_Pf2,
        //SOA_Pf3,
        //SOA_Pf4,
        //SOA_BPf1,
        //SOA_BPf2,
        //SOA_BPf3,
        //SOA_BPf4,
        //SOA_Pmax,
        //SOA_Isat,
        //SOA_Rs,
        //SOA_SE,

        //#endregion
    }

    public enum SOAItemName2
    {
        //#region SOA2

        //SOA_Vf12,
        //SOA_Vf22,
        //SOA_Vf32,
        //SOA_Vf42,
        //SOA_Pf12,
        //SOA_Pf22,
        //SOA_Pf32,
        //SOA_Pf42,
        //SOA_BPf12,
        //SOA_BPf22,
        //SOA_BPf32,
        //SOA_BPf42,
        //SOA_Pmax2,
        //SOA_Isat2,
        //SOA_Rs2,
        //SOA_SE2,

        //#endregion
    }
    public enum SOAItemName3
    {
        //#region SOA3

        //SOA_Vf13,
        //SOA_Vf23,
        //SOA_Vf33,
        //SOA_Vf43,
        //SOA_Pf13,
        //SOA_Pf23,
        //SOA_Pf33,
        //SOA_Pf43,
        //SOA_BPf13,
        //SOA_BPf23,
        //SOA_BPf33,
        //SOA_BPf43,
        //SOA_Pmax3,
        //SOA_Isat3,
        //SOA_Rs3,
        //SOA_SE3,

        //#endregion
    }
    public enum OSAItemName1
    {
        #region OSA1

        Lp1,
        LPPower1,
        LcTH1,
        LcE1,
        LcR1,
        dLTH1,
        dLE1,
        dLR1,
        Lm1,
        SMSR1,
        dLps1,
        STBND1,
        dLpBtm1,
        Ls1_S1,
        Ls1_S2,
        Ls1_S0,
        Lp1_S2_L,
        Lps1_S2_L,
        Lp1_S2_R,
        Lps1_S2_R,
        Lp1_S0_L,
        Lps1_S0_L,
        Lp1_S0_R,
        Lps1_S0_R,
        LpEL1,
        dLpEL1,
        DGain1,
        FPMeanWL1,
        FPPeakWL1,
        FPSpecWidth1,
        FPPeakPower1,
        FPModeNo1,
        FPTotalPower1,
        ModeHop1,
        HFP1,

        SidePeakWL_at_Iop,
        Amp_at_SidePKWL_Iop,
        MeanWL, // 待客户确认
        Sigma, // Sigma(Spec_width)


        Power1,
        Current1,
        SidePKWL1,
        Amp_at_SidePKWL1,
        sigma1, // sigma(Spec_width)_1  // 待客户确认
        WL_Range,

       
        #endregion
    }

    public enum OSAItemName2
    {
        #region OSA2

        Lp2,
        LPPower2,
        LcTH2,
        LcE2,
        LcR2,
        dLTH2,
        dLE2,
        dLR2,
        Lm2,
        SMSR2,
        dLps2,
        STBND2,
        dLpBtm2,
        LpEL2,
        dLpEL2,
        DGain2,
        FPMeanWL2,
        FPPeakWL2,
        FPSpecWidth2,
        FPPeakPower2,
        FPModeNo2,
        FPTotalPower2,
        ModeHop2,
        HFP2,
        Ls2_S1,
        Ls2_S2,
        Ls2_S0,
        Lp2_S2_L,
        Lps2_S2_L,
        Lp2_S2_R,
        Lps2_S2_R,
        Lp2_S0_L,
        Lps2_S0_L,
        Lp2_S0_R,
        Lps2_S0_R,

        Power2,
        Current2,
        SidePKWL2,
        Amp_at_SidePKWL2,
        sigma2, // sigma(Spec_width)_1  // 待客户确认
        #endregion
    }
    public enum OSAItemName3
    {
        #region OSA3

        Lp3,
        LPPower3,
        LcTH3,
        LcE3,
        LcR3,
        dLTH3,
        dLE3,
        dLR3,
        Lm3,
        SMSR3,
        dLps3,
        STBND3,
        dLpBtm3,
        Ls3_S1,
        Ls3_S2,
        Ls3_S0,
        Lp3_S2_L,
        Lps3_S2_L,
        Lp3_S2_R,
        Lps3_S2_R,
        Lp3_S0_L,
        Lps3_S0_L,
        Lp3_S0_R,
        Lps3_S0_R,
        LpEL3,
        dLpEL3,
        DGain3,
        FPMeanWL3,
        FPPeakWL3,
        FPSpecWidth3,
        FPPeakPower3,
        FPModeNo3,
        FPTotalPower3,
        ModeHop3,
        HFP3,
        Power3,
        Current3,
        SidePKWL3,
        Amp_at_SidePKWL3,
        sigma3, // sigma(Spec_width)_1  // 待客户确认
        #endregion
    }
    public enum OSAItemName4
    {
        #region OSA4

        Lp4,
        LPPower4,
        LcTH4,
        LcE4,
        LcR4,
        dLTH4,
        dLE4,
        dLR4,
        Lm4,
        SMSR4,
        dLps4,
        STBND4,
        dLpBtm4,
        Ls4_S1,
        Ls4_S2,
        Ls4_S0,
        Lp4_S2_L,
        Lps4_S2_L,
        Lp4_S2_R,
        Lps4_S2_R,
        Lp4_S0_L,
        Lps4_S0_L,
        Lp4_S0_R,
        Lps4_S0_R,
        LpEL4,
        dLpEL4,
        DGain4,
        FPMeanWL4,
        FPPeakWL4,
        FPSpecWidth4,
        FPPeakPower4,
        FPModeNo4,
        FPTotalPower4,
        ModeHop4,
        HFP4,
        Power4,
        Current4,
        SidePKWL4,
        Amp_at_SidePKWL4,
        sigma4, // sigma(Spec_width)_1  // 待客户确认
        #endregion
    }
    public enum OSAItemName5
    {
        #region OSA5

        Lp5,
        LPPower5,
        LcTH5,
        LcE5,
        LcR5,
        dLTH5,
        dLE5,
        dLR5,
        Lm5,
        SMSR5,
        dLps5,
        STBND5,
        dLpBtm5,
        Ls5_S1,
        Ls5_S2,
        Ls5_S0,
        Lp5_S2_L,
        Lps5_S2_L,
        Lp5_S2_R,
        Lps5_S2_R,
        Lp5_S0_L,
        Lps5_S0_L,
        Lp5_S0_R,
        Lps5_S0_R,
        LpEL5,
        dLpEL5,
        DGain5,
        FPMeanWL5,
        FPPeakWL5,
        FPSpecWidth5,
        FPPeakPower5,
        FPModeNo5,
        FPTotalPower5,
        ModeHop5,
        HFP5,
        Power5,
        Current5,
        SidePKWL5,
        Amp_at_SidePKWL5,
        sigma5, // sigma(Spec_width)_1  // 待客户确认
        #endregion
    }

    public enum FFPItemName
    {
        #region FFP

        Fh,
        Fv,
        dFh,
        dFv,
        AR,
        FHCenter,
        FVCenter,
        #endregion
    }

    public enum BiItemName
    {
        #region BI

        DeltaIth_MA,
        DeltaIth_PCT,
        DeltaPWL_NM,
        DeltaIop_PCT,

        #endregion
    }

    public enum NoneCalcItemName
    {
        // zxf 20250116
        SerialNumber,
        TestLevel,
        Elnum,
        TesterID,
        SpecDocNo,
        ProgRev,
        ProgDate,
        OperatorID,
        PartNumber,
        ProductFamily,
        TestRecipeName,
        TestRecipeRev,
        SpecRev,
        AssemblyLot,
        WaferID,
        DiscDate,
        DiscTime,
        Fixt_temp,
    }

    #endregion

    public class Algorithm_New
    {
        public DATAStation WorkType = DATAStation.LeftStage;
        public WorkStation WstStation = WorkStation.RightStageA;

        public List<double> SOA_CurrentData = new List<double>();
        public List<double> SOA_PowerData = new List<double>();
        public List<double> SOA_RearPowerData = new List<double>();
        public List<double> SOA_VoltageData = new List<double>();
        public List<double> PD_EACurrentData = new List<double>();
        public List<double> PD_EACurRoughData = new List<double>();
        public List<double> PD_EAPowerData = new List<double>();
        public List<double> PD_EARearPowerData = new List<double>();
        public List<double> PD_EAVoltageData = new List<double>();
        public List<double> PD_EADexData = new List<double>();
        public List<double> PD_EADexdBmData = new List<double>();
        public List<double> PD_EARmData = new List<double>();
        public List<double> PD_EAAttData = new List<double>();
        public List<double> PD_EAPo_dBmData = new List<double>();

        public List<double> CurrentData = new List<double>();
        public List<double> CurrentDataFine = new List<double>();

        public List<double> LIV_EACurData = new List<double>();
        public List<double> PowerData = new List<double>();
        public List<double> PowerDataFine = new List<double>();

        public List<double> RoughPowerData = new List<double>();
        public List<double> VoltageData = new List<double>();
        public List<double> RearPowerData = new List<double>();
        public Dictionary<string, double> TestValueDic = new Dictionary<string, double>();
        public List<double> SeList = new List<double>();
        public List<double> RdList = new List<double>();
        public List<double> BackSeList = new List<double>();
        public List<double> BackRdList = new List<double>();

        public List<double> PosXData = new List<double>();
        public List<double> ReadValueXData = new List<double>();
        public List<double> PosYData = new List<double>();
        public List<double> ReadValueYData = new List<double>();

        public List<double> EAIRCurrent = new List<double>();
        public List<double> EAIRVolts = new List<double>();

        public List<double> EAIPDRCurrent = new List<double>();
        public List<double> EAIPDRVolts = new List<double>();

        public List<double> EARSCurrent = new List<double>();
        public List<double> EARSVolts = new List<double>();

        public List<double> SOARSCurrent = new List<double>();
        public List<double> SOARSVolts = new List<double>();

        //   public ucChart Grap = null;
        public static Dictionary<string, double> CalculationItem = new Dictionary<string, double>();
        public static Dictionary<string, List<string>> CalculationCodition = new Dictionary<string, List<string>>();
        public static string FixString = "_2";
        public List<GlobleCorrelation> AllGlobleCorrelation = new List<GlobleCorrelation>();
        public List<TestItemCorrelation> AllCorrelation = new List<TestItemCorrelation>();
        public string TestStation = "A";

        public void InitialDataFormat(string[] TestItemFilePath)
        {
            CalculationItem.Clear();
            CalculationCodition.Clear();
            string[] readdata = TestItemFilePath;
            for (int i = 0; i < readdata.Length; i++)
            {
                string[] infor = readdata[i].Split(',');
                if (CalculationItem.ContainsKey(infor[2]) == false)
                    CalculationItem.Add(infor[2], -9999);
                if (CalculationCodition.ContainsKey(infor[2]) == false)
                {
                    CalculationCodition.Add(infor[2], new List<string>());
                    try
                    {
                        CalculationCodition[infor[2]].Add(infor[7]);
                    }
                    catch (Exception exp)
                    {
                    }
                    try
                    {
                        CalculationCodition[infor[2]].Add(infor[9]);
                    }
                    catch (Exception exp)
                    {
                    }
                    try
                    {
                        CalculationCodition[infor[2]].Add(infor[11]);
                    }
                    catch (Exception exp)
                    {
                    }
                    try
                    {
                        CalculationCodition[infor[2]].Add(infor[13]);
                    }
                    catch (Exception exp)
                    {
                    }
                    try
                    {
                        CalculationCodition[infor[2]].Add(infor[15]);
                    }
                    catch (Exception exp)
                    {
                    }
                    try
                    {
                        CalculationCodition[infor[2]].Add(infor[17]);
                    }
                    catch (Exception exp)
                    {
                    }
                }
            }
        }
        public void IntialGraph(string Index)
        {
            SeLinePoints();
            RdLinePoints();
            BackSeLinePoints();
            BackRdLinePoints();

        }
        public Dictionary<string, double> GetTestDic()
        {
            Dictionary<string, double> tm = new Dictionary<string, double>();
            try
            {
                var itemArray = CalculationItem.Keys.ToArray();
                var testNameList = Enum.GetNames(typeof(TestItemName)).ToList();
                if (WorkType == DATAStation.RightStage)
                {
                    for (int i = 0; i < itemArray.Length; i++)
                    {
                        if (testNameList.Contains(itemArray[i]))
                        {
                            if (!tm.ContainsKey(itemArray[i]))
                            {
                                tm.Add(itemArray[i], Math.Round(CalculationItem[itemArray[i]], 5));
                            }
                            CalculationItem[itemArray[i]] = -9999;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < itemArray.Length; i++)
                    {
                        if (!testNameList.Contains(itemArray[i]))
                        {
                            if (!tm.ContainsKey(itemArray[i]))
                            {
                                tm.Add(itemArray[i], Math.Round(CalculationItem[itemArray[i]], 5));
                            }
                            CalculationItem[itemArray[i]] = -9999;
                        }
                    }
                }

            }
            catch (Exception exp)
            {
            }
            return tm;
        }
        public void SeLinePoints()
        {
            try
            {
                SeList.Clear();
                SeList.Add(0);
                for (int i = 1; i < PowerData.Count; i++)
                {
                    SeList.Add((PowerData[i] - PowerData[i - 1]) / (CurrentData[i] - CurrentData[i - 1]));
                }
                //  smoothAvgCentered(SeList.ToArray(), 7).ToList();
            }
            catch (Exception exp)
            {
            }
        }
        public double[] smoothAvgCentered(double[] RawArray, int n)
        {
            try
            {
                double[] SmoothArray = new double[RawArray.Length];
                double temp;
                int start_i, stop_i;
                for (int i = 0; i < RawArray.Length; i++)
                {
                    temp = 0;
                    start_i = i - (int)(n / 2) + 1;
                    if (start_i > 0)
                    {

                    }
                    else start_i = 0;

                    stop_i = i + (int)(n / 2) + 1;
                    if (stop_i < RawArray.Length - 1)
                    {

                    }
                    else stop_i = RawArray.Length - 1;

                    for (int j = start_i; j <= stop_i; j++)
                        temp += RawArray[j];
                    SmoothArray[i] = temp / (stop_i - start_i + 1);

                }

                return SmoothArray;
            }
            catch (Exception exp)
            {
                return new double[RawArray.Length];
            }
        }
        public void RdLinePoints()
        {
            try
            {
                RdList.Clear();
                RdList.Add(0);
                for (int i = 1; i < VoltageData.Count; i++)
                {
                    RdList.Add((VoltageData[i] - VoltageData[i - 1]) / (CurrentData[i] / 1000 - CurrentData[i - 1] / 1000));
                }
            }
            catch (Exception exp)
            {

            }
        }
        public void BackSeLinePoints()
        {
            try
            {
                BackSeList.Clear();
                BackSeList.Add(0);
                for (int i = 1; i < RearPowerData.Count; i++)
                {
                    BackSeList.Add((RearPowerData[i] - RearPowerData[i - 1]) / (CurrentData[i] - CurrentData[i - 1]));
                }
            }
            catch (Exception exp)
            {
            }
        }
        public void BackRdLinePoints()
        {
            try
            {
                BackRdList.Clear();
                BackRdList.Add(0);
                for (int i = 1; i < VoltageData.Count; i++)
                {
                    BackRdList.Add((VoltageData[i] - VoltageData[i - 1]) / (CurrentData[i] / 1000 - CurrentData[i - 1] / 1000));
                }
            }
            catch (Exception exp)
            {
            }
        }
        private List<double> D1(List<double> XData, List<double> YData)
        {
            try
            {
                List<double> ReturnD1Data = new List<double>();
                ReturnD1Data.Add(0);
                for (int i = 1; i < YData.Count; i++)
                {
                    ReturnD1Data.Add((YData[i] - YData[i - 1]) / (XData[i] - XData[i - 1]));
                }
                return ReturnD1Data;
            }
            catch (Exception exp)
            {
                //.LogInfor(exp.ToString(), Color.Red);

            }
            return new List<double>();
        }

        public static PointF GetIntersection(PointF lineFirstStar, PointF lineFirstEnd, PointF lineSecondStar, PointF lineSecondEnd)
        {
            try
            {
                float a = 0, b = 0;

                if (lineFirstStar.X != lineFirstEnd.X)
                {

                    a = (lineFirstEnd.Y - lineFirstStar.Y) / (lineFirstEnd.X - lineFirstStar.X);

                }

                if (lineSecondStar.X != lineSecondEnd.X)
                {

                    b = (lineSecondEnd.Y - lineSecondStar.Y) / (lineSecondEnd.X - lineSecondStar.X);

                }

                float x = (a * lineFirstStar.X - b * lineSecondStar.X - lineFirstStar.Y + lineSecondStar.Y) / (a - b);
                float y = a * x - a * lineFirstStar.X + lineFirstStar.Y;

                return new PointF(x, y);
            }
            catch (Exception exp)
            {
                //.LogInfor(exp.ToString(), Color.Red);

            }
            return new PointF(999, 0);
        }
        #region 判断趋势
        public static double CalculateMA(List<double> prices, int period)
        {
            double sum = 0;
            for (int i = 0; i < period; i++)
            {
                sum += prices[i];
            }
            return sum / period;
        }

        public static Trend GetTrend(List<double> maList)
        {
            int upCount = 0;
            int downCount = 0;
            for (int i = 1; i < maList.Count; i++)
            {
                if (maList[i] > maList[i - 1])
                {
                    upCount++;
                }
                else if (maList[i] < maList[i - 1])
                {
                    downCount++;
                }
            }
            if (upCount > downCount)
            {
                return Trend.Up;
            }
            else if (upCount < downCount)
            {
                return Trend.Down;
            }
            return Trend.None;
        }

        public enum Trend
        {
            Up,
            Down,
            None
        }
        private static Trend TotalGetTrend(List<double> TagertLst)
        {
            int period = 3; // 移动平均周期

            List<double> maList = new List<double>();
            for (int i = 0; i < TagertLst.Count; i++)
            {
                if (i >= period)
                {
                    double ma = CalculateMA(TagertLst.GetRange(i - period + 1, period), period);
                    maList.Add(ma);
                }
            }
            Trend trend = GetTrend(maList);
            return trend;
        }
        #endregion
        public static double LinearInterpolationX(List<double> DataX, List<double> DataY, double fixX)
        {
            double RecY = 0;
            try
            {
                int fixIndex = 0;

                if (TotalGetTrend(DataX) == Trend.Down)//zxf 20241209
                {
                    for (int i = DataX.Count - 1; i > 0; i--)
                    {
                        if (DataX[i] >= fixX)
                        {
                            fixIndex = i; break;
                        }
                    }

                    if (fixIndex > 0 && fixIndex < DataX.Count - 1)
                    {
                        RecY = DataY[fixIndex + 1] + (fixX - DataX[fixIndex + 1]) * ((DataY[fixIndex] - DataY[fixIndex + 1]) / (DataX[fixIndex] - DataX[fixIndex + 1]));
                    }
                }
                else
                {
                    for (int i = 0; i < DataX.Count; i++)
                    {
                        if (DataX[i] >= fixX)
                        {
                            fixIndex = i; break;
                        }
                    }

                    if (fixIndex > 0)
                    {
                        RecY = DataY[fixIndex - 1] + (fixX - DataX[fixIndex - 1]) * ((DataY[fixIndex] - DataY[fixIndex - 1]) / (DataX[fixIndex] - DataX[fixIndex - 1]));
                    }
                }


            }
            catch (Exception e)
            {
            }
            return Math.Round(RecY, 4);
        }
        public double GetDisFrom2Points(PointF p1, PointF p2)
        {
            return Math.Sqrt((p1.X - p2.X) * (p1.X - p2.X) + (p1.Y - p2.Y) * (p1.Y - p2.Y));
        }
        /// <summary>
        /// Po 到线段P1,P2的距离
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        /// <param name="p0"></param>
        /// <returns></returns>
        public double GetDisFromPointToLine(PointF p1, PointF p2, PointF p0)
        {
            double space = 0;
            double a, b, c;
            a = GetDisFrom2Points(p1, p2);// lineSpace(x1, y1, x2, y2);// 线段的长度    
            b = GetDisFrom2Points(p1, p0);// (x1,y1)到点的距离    
            c = GetDisFrom2Points(p2, p0);// (x2,y2)到点的距离    
            if (c <= 0.000001 || b <= 0.000001)
            {
                space = 0;
                return space;
            }
            if (a <= 0.000001)
            {
                space = b;
                return space;
            }
            if (c * c >= a * a + b * b)
            {
                space = b;
                return space;
            }
            if (b * b >= a * a + c * c)
            {
                space = c;
                return space;
            }
            double p = (a + b + c) / 2;// 半周长    
            double s = Math.Sqrt(p * (p - a) * (p - b) * (p - c));// 海伦公式求面积    
            space = 2 * s / a;// 返回点到线的距离（利用三角形面积公式求高）    
            return space;
        }
        public void DisposeCollect()
        {
            GC.Collect();
        }
        public double TestItemCorrelation(string CorrelationItem, double TestValue)
        {
            double TmpTestValue = TestValue;
            if (double.IsInfinity(TmpTestValue) || double.IsNaN(TmpTestValue)) TmpTestValue = -9999;

            return TmpTestValue;
        }
        private Tuple<double[], double[]> GetArrayRange(List<double> IndexSourse, List<double> targetSourse1, List<double> targetSourse2, double minValue, double maxValue)
        {
            var tmpTarget1 = new List<double>();
            var tmpTarget2 = new List<double>();


            for (int i = 0; i < IndexSourse.Count(); i++)
            {
                if (IndexSourse[i] >= minValue && IndexSourse[i] <= maxValue)
                {
                    tmpTarget1.Add(targetSourse1[i]);
                    tmpTarget2.Add(targetSourse2[i]);
                }

                if (IndexSourse[i] > maxValue) break;
            }

            return new Tuple<double[], double[]>(tmpTarget1.ToArray(), tmpTarget2.ToArray());

        }
        public double GetTargetValueByIndex(List<double> SourceList, double CpValue, List<double> TargetArray)
        {
            if (SourceList.Count <= 1) return -9999;
            CpValue = Math.Round(CpValue, 4);
            if (SourceList[0] > SourceList[1])
            {
                for (int i = 0; i < SourceList.Count; i++)
                {
                    if (SourceList[i] <= CpValue)
                    {
                        return TargetArray[i];
                    }
                }
            }
            else
            {
                for (int i = 0; i < SourceList.Count; i++)
                {
                    if (SourceList[i] >= CpValue)
                    {
                        return TargetArray[i];
                    }
                }
            }
            return -9999;
        }

        #region 前光
        public double LIVTestCalIth(int Index)
        {
            string Indexstr = "";
            if (Index != 1)
                Indexstr = Index.ToString();
            return Ith2(Indexstr);
        }
        public double LIVTestCalIthFine(int Index)
        {
            string Indexstr = "";
            if (Index != 1) Indexstr = Index.ToString();
            return IthForFine(Indexstr);
        }
        public void LIVTestCalIth2(int Index)
        {
            string Indexstr = "";
            if (Index != 1) Indexstr = Index.ToString();
            Ith4(Indexstr);
            IthD(Indexstr);
            IthN(Indexstr);
        }
        public double LIVTestCalIthRough(int Index)
        {
            string Indexstr = "";
            if (Index != 1) Indexstr = Index.ToString();
            return IthRough2(Indexstr);
        }
        public void LIVTestCal(int Index,string OCR="")
        {
            string Indexstr = "";
            if (Index != 1) Indexstr = Index.ToString();
            SELMT(Indexstr);
            IopVopSeop(Indexstr);
            VfPfSef(Indexstr);
            VfxPfxSefx(Indexstr);
            PmaxIsatImax(Indexstr);
            SE1SE2SE3(Indexstr);
            SEMAX(Indexstr);
            Rs1Rs2Rs3(Indexstr);
            Liop1(Indexstr);
            Liop2(Indexstr);
            Kink1(Indexstr);
            Kink2(Indexstr);
            Kink3(Indexstr);
            Kink4(Indexstr);
            BIth2(Indexstr);
            BIth4(Indexstr);
            BIthD(Indexstr);
            BIthN(Indexstr);
            BIopVop(Indexstr);
            BKink1(Indexstr);
            BKink2(Indexstr);
            BKink3(Indexstr);
            BPmaxIsatImax(Indexstr);
            BPx1BPx2BPx3(Indexstr);
            //PCE(TestItemName.PCE.ToString(), Indexstr);
            //PCE(TestItemName.PCE1.ToString(), Indexstr);
            //PCE(TestItemName.PCE2.ToString(), Indexstr);
            //PCE(TestItemName.PCE3.ToString(), Indexstr);
            IdInt_PatFixedI(Indexstr); // zxf 20250116
            CalcModeHop(Indexstr); // zxf 20250116
            RsForLmt(Indexstr);
            mPDOrderCheck(Indexstr, OCR);
            //string Idop1 = WorkType == DATAStation.RightStage ? TestItemName.Idop1 + Indexstr : TestItemName.Idop1 + Indexstr + FixString;
            //string Idop2 = WorkType == DATAStation.RightStage ? TestItemName.Idop2 + Indexstr : TestItemName.Idop2 + Indexstr + FixString;
            //string Idop3 = WorkType == DATAStation.RightStage ? TestItemName.Idop3 + Indexstr : TestItemName.Idop3 + Indexstr + FixString;
            //string Idop4 = WorkType == DATAStation.RightStage ? TestItemName.Idop4 + Indexstr : TestItemName.Idop4 + Indexstr + FixString;
            //Idop(Idop1);
            //Idop(Idop2);
            //Idop(Idop3);
            //Idop(Idop4);

        }
        private double PCE(string TestName, string IndexStr)
        {
            double P = 0;
            double IopTmp = 1;
            double VopTmp = 1;
            try
            {
                string keyvalue = WorkType == DATAStation.RightStage ? TestName + IndexStr : TestName + IndexStr + FixString;
                P = Convert.ToDouble(CalculationCodition[keyvalue][0]);
                IopTmp = LinearInterpolationX(PowerData, CurrentData, P);
                VopTmp = LinearInterpolationX(PowerData, VoltageData, P);                
                CalculationItem[keyvalue] = 100 *( (P) / (IopTmp  * VopTmp));
                CalculationItem[keyvalue] = TestItemCorrelation(keyvalue, CalculationItem[keyvalue]);
                //CalculationItem[keyvalue1] = TestItemCorrelation(keyvalue1, CalculationItem[keyvalue1]);
                //CalculationItem[keyvalue2] = TestItemCorrelation(keyvalue2, CalculationItem[keyvalue2]);
                GlobalTool.UpdateReslutToView(WorkType, keyvalue, CalculationItem[keyvalue].ToString("0.000"));
            }
            catch
            { }

            return 100 * (P / 1000) / (IopTmp / 1000 * VopTmp);
        }

        /// <summary>
        /// 计算 Idc_int P_at_fixed I
        /// </summary>
        /// <param name="IndexStr"></param>
        /// <returns></returns>
        private void IdInt_PatFixedI(string IndexStr)
        {
            double P = 0;
            double I = 0;
            double dI = 1;
            double dP = 1;
            try
            {
                string Idc_int = WorkType == DATAStation.RightStage ? TestItemName.Idc_int.ToString() + IndexStr : TestItemName.Idc_int.ToString() + IndexStr + FixString;
                string P_at_fixed_I = WorkType == DATAStation.RightStage ? TestItemName.P_at_fixed_I.ToString() + IndexStr : TestItemName.P_at_fixed_I.ToString() + IndexStr + FixString;

                // Idc_int
                P = Convert.ToDouble(CalculationCodition[Idc_int][0]);
                dI = LinearInterpolationX(PowerData, CurrentData, P);

                // P_at_fixed_I
                I = Convert.ToDouble(CalculationCodition[P_at_fixed_I][0]);
                dP = LinearInterpolationX(CurrentData, PowerData,  I);

                CalculationItem[Idc_int] = dI;
                CalculationItem[Idc_int] = TestItemCorrelation(Idc_int, CalculationItem[Idc_int]);
                GlobalTool.UpdateReslutToView(WorkType, Idc_int, CalculationItem[Idc_int].ToString("0.000"));

                CalculationItem[P_at_fixed_I] = dP;
                CalculationItem[P_at_fixed_I] = TestItemCorrelation(P_at_fixed_I, CalculationItem[P_at_fixed_I]);
                GlobalTool.UpdateReslutToView(WorkType, P_at_fixed_I, CalculationItem[P_at_fixed_I].ToString("0.000"));
            }
            catch
            { }
        }

        /// <summary>
        /// 计算 Mode Hop
        /// </summary>
        /// <param name="IndexStr"></param>
        private void CalcModeHop(string IndexStr)
        {
            try
            {
                string ModeHop_Cur = WorkType == DATAStation.RightStage ? TestItemName.ModeHop_Cur.ToString() + IndexStr : TestItemName.ModeHop_Cur.ToString() + IndexStr + FixString;
                string ModeHop_Cur_Low = WorkType == DATAStation.RightStage ? TestItemName.ModeHop_Cur_Low.ToString() + IndexStr : TestItemName.ModeHop_Cur_Low.ToString() + IndexStr + FixString;
                string ModeHop_Pwr = WorkType == DATAStation.RightStage ? TestItemName.ModeHop_Pwr.ToString() + IndexStr : TestItemName.ModeHop_Pwr.ToString() + IndexStr + FixString;
                string ModeHop_Pwr_Low = WorkType == DATAStation.RightStage ? TestItemName.ModeHop_Pwr_Low.ToString() + IndexStr : TestItemName.ModeHop_Pwr_Low.ToString() + IndexStr + FixString;
                CalculationItem[ModeHop_Cur_Low] = -9999;
                CalculationItem[ModeHop_Pwr_Low] = -9999;
                CalculationItem[ModeHop_Cur] = -9999;
                CalculationItem[ModeHop_Pwr] = -9999;

                List<double> D1 = new List<double>();
                D1.Add(0);
                for (int i = 1; i < RearPowerData.Count; i++)
                {
                    D1.Add((RearPowerData[i] - RearPowerData[i - 1]) / (CurrentData[i] / 1000 - CurrentData[i - 1] / 1000));
                }
                List<double> D2 = new List<double>();
                D2.Add(0);
                for (int i = 1; i < D1.Count - 1; i++)
                {
                    D2.Add((D1[i + 1] - D1[i]) / (CurrentData[i + 1] / 1000 - CurrentData[i] / 1000));
                }

                // low mode hop
                string Point1Type = "MW";
                double Point1 = 5;
                string Point2Type = "MW";
                double Point2 = 400;
                string SearchType = "FORWARD";
                double Limit = 15;

                Point1Type = CalculationCodition[ModeHop_Cur_Low][0].ToUpper();
                Point1 = Convert.ToDouble(CalculationCodition[ModeHop_Cur_Low][1]);
                Point2Type = CalculationCodition[ModeHop_Cur_Low][2].ToUpper();
                Point2 = Convert.ToDouble(CalculationCodition[ModeHop_Cur_Low][3]);
                Limit = Convert.ToDouble(CalculationCodition[ModeHop_Cur_Low][4]);
                SearchType = CalculationCodition[ModeHop_Cur_Low][5].ToUpper();


                int StartIndex = 0;
                int EndIndex = 0;

                List<double> Point1SelectArray = Point1Type == "MW" ? PowerData : CurrentData;
                List<double> Point2SelectArray = Point2Type == "MW" ? PowerData : CurrentData;

                for (int i = 0; i < Point1SelectArray.Count - 1; i++)
                {
                    if (Point1SelectArray[i] > Point1)
                    {
                        StartIndex = i;
                        break;
                    }
                }

                for (int i = 0; i < Point2SelectArray.Count - 1; i++)
                {
                    if (Point2SelectArray[i] < Point2)
                    {
                        EndIndex = i;
                        continue;
                    }
                    else
                    {
                        break;
                    }
                }

                //正向搜索  Point1<range<Point2
                if (StartIndex == 0)
                    StartIndex = 1;

                CalculationItem[ModeHop_Cur_Low] = 0;
                CalculationItem[ModeHop_Pwr_Low] = 0;
                if (SearchType == "FORWARD")
                {
                    for (int i = StartIndex; i < D2.Count - 1; i++)
                    {
                        if (D2[i] > Limit && D2[i] > D2[i - 1] && D2[i] > D2[i + 1] && i <= EndIndex)
                        {
                            CalculationItem[ModeHop_Cur_Low] = CurrentData[i];
                            CalculationItem[ModeHop_Pwr_Low] = PowerData[i];
                            break;
                        }
                    }
                }
                //反向搜索 Point1>range>Point2
                else
                {
                    for (int i = EndIndex; i > StartIndex; i--)
                    {
                        if (D2[i] > Limit && D2[i] > D2[i - 1] && D2[i] > D2[i + 1])
                        {
                            CalculationItem[ModeHop_Cur_Low] = CurrentData[i];
                            CalculationItem[ModeHop_Pwr_Low] = PowerData[i];
                            break;
                        }
                    }
                }

                CalculationItem[ModeHop_Cur_Low] = TestItemCorrelation(ModeHop_Cur_Low, CalculationItem[ModeHop_Cur_Low]);
                CalculationItem[ModeHop_Pwr_Low] = TestItemCorrelation(ModeHop_Pwr_Low, CalculationItem[ModeHop_Pwr_Low]);

                // high mode hop
                List<double> smDeltP2 = smoothAvgCentered(D2.ToArray(), 7).ToList();
                string Point1HighType = "MA";
                double Point1High = 0;
                double LimitHigh = -2;
                string NeedCalculate = "TRUE";

                Point1HighType = CalculationCodition[ModeHop_Cur][0].ToUpper();
                Point1High = Convert.ToDouble(CalculationCodition[ModeHop_Cur][1]);
                LimitHigh = Convert.ToDouble(CalculationCodition[ModeHop_Cur][2]);
                NeedCalculate = CalculationCodition[ModeHop_Cur][3].ToUpper();

                if (NeedCalculate == "FALSE")
                {
                    string TmpKinkPwr = WorkType == DATAStation.RightStage ? TestItemName.Pk2.ToString() + IndexStr : TestItemName.Pk2.ToString() + IndexStr + FixString;
                    string TmpKinkCur = WorkType == DATAStation.RightStage ? TestItemName.Ik2.ToString() + IndexStr : TestItemName.Ik2.ToString() + IndexStr + FixString;

                    CalculationItem[ModeHop_Cur] = CalculationItem[TmpKinkCur];
                    CalculationItem[ModeHop_Pwr] = CalculationItem[TmpKinkPwr];
                }
                else
                {
                    if (Point1HighType == "MA")
                    {
                        for (int i = 1; i < smDeltP2.Count; i++)
                        {
                            if (CurrentData[i] >= Point1High && (smDeltP2[i] - smDeltP2[i - 1] < LimitHigh))
                            {
                                CalculationItem[ModeHop_Cur] = CurrentData[i];
                                CalculationItem[ModeHop_Pwr] = PowerData[i];
                                break;
                            }
                            else
                            {
                                CalculationItem[ModeHop_Cur] = CurrentData.Max();
                                CalculationItem[ModeHop_Pwr] = PowerData.Max();
                            }
                        }
                    }
                    else
                    {
                        for (int i = 1; i < smDeltP2.Count; i++)
                        {
                            if (PowerData[i] >= Point1High && (smDeltP2[i] - smDeltP2[i - 1] < LimitHigh))
                            {
                                CalculationItem[ModeHop_Cur] = CurrentData[i];
                                CalculationItem[ModeHop_Pwr] = PowerData[i];
                                break;
                            }
                            else
                            {
                                CalculationItem[ModeHop_Cur] = CurrentData.Max();
                                CalculationItem[ModeHop_Pwr] = PowerData.Max();
                            }
                        }
                    }
                }

                CalculationItem[ModeHop_Cur] = TestItemCorrelation(ModeHop_Cur, CalculationItem[ModeHop_Cur]);
                CalculationItem[ModeHop_Pwr] = TestItemCorrelation(ModeHop_Pwr, CalculationItem[ModeHop_Pwr]);
                GlobalTool.UpdateReslutToView(WorkType, ModeHop_Cur_Low, CalculationItem[ModeHop_Cur_Low].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, ModeHop_Pwr_Low, CalculationItem[ModeHop_Pwr_Low].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, ModeHop_Cur, CalculationItem[ModeHop_Cur].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, ModeHop_Pwr, CalculationItem[ModeHop_Pwr].ToString("0.000"));
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor(ex.ToString(), ex.ToString(), Color.Red);
            }
        }
        private double CalNewCorrIth(string IndexStr)
        {
            string keyvalue = WorkType == DATAStation.RightStage ? TestItemName.Ith2P.ToString() + IndexStr : TestItemName.Ith2P.ToString() + IndexStr + FixString;

            return CalculationItem[keyvalue];
        }
        private double CalNewCorrValue(string IndexStr, string RefTesItemtName)
        {
            string keyvalue = RefTesItemtName;
            //double RefValue = CalculationItem[keyvalue];
            //double K = 1;
            //double B = 0;
            //try
            //{
            //    if (AllGlobleCorrelation.Count > 0)
            //    {
            //        GlobleCorrelation tmp = AllGlobleCorrelation.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[keyvalue]);
            //        if (tmp != null)
            //        {
            //            K = tmp.CorrelationK;
            //            B = tmp.CorrelationB;
            //        }
            //    }
            //    RefValue = RefValue * K + B;
            //    if (AllCorrelation.Count > 0)
            //    {
            //        TestItemCorrelation tmpcorr = AllCorrelation.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[keyvalue]);
            //        if (tmpcorr != null)
            //        {
            //            K = (TestStation == "A" ? tmpcorr.ACorrelationK : tmpcorr.BCorrelationK);
            //            B = (TestStation == "A" ? tmpcorr.ACorrelationB : tmpcorr.BCorrelationB);
            //            RefValue = RefValue * K + B;
            //            return RefValue;
            //        }
            //    }
            //}
            //catch
            //{ }
            return CalculationItem[keyvalue];
        }
        private double SELMT(string IndexStr)
        {
            try
            {
                string keyvalue = WorkType == DATAStation.RightStage ? TestItemName.SELMT.ToString() + IndexStr : TestItemName.SELMT.ToString() + IndexStr + FixString;
                List<string> Parameter = CalculationCodition[keyvalue];
                CalculationItem[keyvalue] = -9999;
                double se = 0;
                string CalMode1 = "2Point";
                try
                {
                    CalMode1 = Parameter[3];
                }
                catch
                { }
                List<double> cur = new List<double>();
                List<double> pow = new List<double>();
                for (int i = 0; i < PowerData.Count; i++)
                {
                    if (PowerData[i] >= Convert.ToDouble(Parameter[1]) * Convert.ToDouble(Parameter[0]) / 100 && PowerData[i] <= Convert.ToDouble(Parameter[2]) / 100 * Convert.ToDouble(Parameter[0]))
                    {
                        cur.Add(CurrentData[i]);
                        pow.Add(PowerData[i]);
                    }
                    if (PowerData[i] > Convert.ToDouble(Parameter[0])) break;
                }
                if (cur.Count >= 2)
                {
                    var tuple = SimpleRegression.Fit(cur.ToArray(), pow.ToArray());
                    se = Math.Round(Math.Abs(tuple.Item2), 3);
                }
                CalculationItem[keyvalue] = se;
                CalculationItem[keyvalue] = TestItemCorrelation(keyvalue, CalculationItem[keyvalue]);
                GlobalTool.UpdateReslutToView(WorkType, keyvalue, CalculationItem[keyvalue].ToString("0.000"));
                return CalculationItem[keyvalue];
            }
            catch (Exception exp)
            {
                //.LogInfor(exp.ToString(), Color.Red);
            }
            return 0;
        }
        private double Ith2(string IndexStr)
        {
            try
            {
                string keyvalue = WorkType == DATAStation.RightStage ? TestItemName.Ith2P.ToString() + IndexStr : TestItemName.Ith2P.ToString() + IndexStr + FixString;
                //string keyvalue1 = WorkType == DATAStation.RightStage ? TestItemName.Vth2P.ToString() + IndexStr : TestItemName.Vth2P.ToString() + IndexStr + FixString;
                //string keyvalue2 = WorkType == DATAStation.RightStage ? TestItemName.Pth2P.ToString() + IndexStr : TestItemName.Pth2P.ToString() + IndexStr + FixString;
                List<string> Parameter = CalculationCodition[keyvalue];
                CalculationItem[keyvalue] = -9999;
                //CalculationItem[keyvalue1] = -9999;
                //CalculationItem[keyvalue2] = -9999;
                double Ith = 0;
                string CalMode1 = "2Point";
                try
                {
                    CalMode1 = Parameter[3];
                }
                catch
                { }
                double C1 = 0;
                double C2 = 0;
                double P1 = 0;
                double P2 = 0;

                switch (CalMode1)
                {
                    case "2Point":
                        {
                            #region 两点法
                            if (Parameter[2] == "If")
                            {
                                for (int i = 0; i < CurrentData.Count; i++)
                                {
                                    if (CurrentData[i] >= Convert.ToDouble(Parameter[0]))
                                    {
                                        C1 = CurrentData[i];
                                        P1 = PowerData[i];
                                        break;
                                    }
                                }
                                for (int i = 0; i < CurrentData.Count; i++)
                                {
                                    if (CurrentData[i] >= Convert.ToDouble(Parameter[1]))
                                    {
                                        C2 = CurrentData[i];
                                        P2 = PowerData[i];
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                for (int i = 0; i < PowerData.Count; i++)
                                {
                                    if (PowerData[i] >= Convert.ToDouble(Parameter[0]))
                                    {
                                        C1 = CurrentData[i];
                                        P1 = PowerData[i];
                                        break;
                                    }
                                }
                                for (int i = 0; i < PowerData.Count; i++)
                                {
                                    if (PowerData[i] >= Convert.ToDouble(Parameter[1]))
                                    {
                                        C2 = CurrentData[i];
                                        P2 = PowerData[i];
                                        break;
                                    }
                                }
                            }
                            double CoefK = (P2 - P1) / (C2 - C1);
                            double cOEFb = P1 - (C1 * CoefK);
                            Ith = Math.Round(Math.Abs(cOEFb) / CoefK, 3);
                            #endregion
                            break;
                        }
                    case "2Der":
                        {
                            #region 线性拟合
                            List<double> cur = new List<double>();
                            List<double> pow = new List<double>();
                            if (Parameter[2] == "Po")
                            {
                                for (int i = 0; i < PowerData.Count; i++)
                                {
                                    if (PowerData[i] >= Convert.ToDouble(Parameter[0]) && PowerData[i] <= Convert.ToDouble(Parameter[1]))
                                    {
                                        cur.Add(CurrentData[i]);
                                        pow.Add(PowerData[i]);
                                    }
                                    if (PowerData[i] > Convert.ToDouble(Parameter[1])) break;
                                }
                            }
                            else
                            {
                                for (int i = 0; i < CurrentData.Count; i++)
                                {
                                    if (CurrentData[i] >= Convert.ToDouble(Parameter[0]) && CurrentData[i] <= Convert.ToDouble(Parameter[1]))
                                    {
                                        cur.Add(CurrentData[i]);
                                        pow.Add(PowerData[i]);
                                    }
                                    if (CurrentData[i] > Convert.ToDouble(Parameter[1])) break;
                                }
                            }
                            if (cur.Count >= 2)
                            {
                                List<double> D1Array = new List<double>();
                                D1Array = D1(cur, pow);
                                List<double> D2Array = new List<double>();
                                D2Array = D1(cur, D1Array);
                                Ith = Math.Round(cur[D2Array.IndexOf(D2Array.Max())], 3);
                            }

                            #endregion
                            break;
                        }
                    case "Linear":
                        {
                            #region 线性拟合
                            List<double> cur = new List<double>();
                            List<double> pow = new List<double>();
                            if (Parameter[2] == "Po")
                            {
                                for (int i = 0; i < PowerData.Count; i++)
                                {
                                    if (PowerData[i] >= Convert.ToDouble(Parameter[0]) && PowerData[i] <= Convert.ToDouble(Parameter[1]))
                                    {
                                        cur.Add(CurrentData[i]);
                                        pow.Add(PowerData[i]);
                                    }
                                    if (PowerData[i] > Convert.ToDouble(Parameter[1])) break;
                                }
                            }
                            else
                            {
                                for (int i = 0; i < CurrentData.Count; i++)
                                {
                                    if (CurrentData[i] >= Convert.ToDouble(Parameter[0]) && CurrentData[i] <= Convert.ToDouble(Parameter[1]))
                                    {
                                        cur.Add(CurrentData[i]);
                                        pow.Add(PowerData[i]);
                                    }
                                    if (CurrentData[i] > Convert.ToDouble(Parameter[1])) break;
                                }
                            }
                            if (cur.Count >= 2)
                            {
                                var tuple = SimpleRegression.Fit(cur.ToArray(), pow.ToArray());
                                Ith = Math.Round(Math.Abs(tuple.Item1 / tuple.Item2), 3);
                            }

                            #endregion
                            break;
                        }
                    case "LMT":
                        {
                            List<double> cur = new List<double>();
                            List<double> pow = new List<double>();
                            for (int i = 0; i < PowerData.Count; i++)
                            {
                                if (PowerData[i] >= Convert.ToDouble(Parameter[1]) * Convert.ToDouble(Parameter[0]) / 100 && PowerData[i] <= Convert.ToDouble(Parameter[2]) / 100 * Convert.ToDouble(Parameter[0]))
                                {
                                    cur.Add(CurrentData[i]);
                                    pow.Add(PowerData[i]);
                                }
                                if (PowerData[i] > Convert.ToDouble(Parameter[0]))
                                    break;
                            }
                            if (cur.Count >= 2)
                            {
                                var tuple = SimpleRegression.Fit(cur.ToArray(), pow.ToArray());
                                Ith = Math.Round(Math.Abs(tuple.Item1 / tuple.Item2), 3);
                            }
                            break;
                        }
                }
                if (double.IsNaN(Ith))
                    Ith = -9999;

                if (Ith > CurrentData.Max() || Ith < CurrentData.Min())
                {
                    Ith = 0;
                }

                CalculationItem[keyvalue] = Ith;


                for (int i = 0; i < CurrentData.Count; i++)
                {
                    if (CurrentData[i] >= CalNewCorrIth(IndexStr))
                    {
                        //CalculationItem[keyvalue1] = VoltageData[i];
                        //CalculationItem[keyvalue2] = PowerData[i];
                        break;
                    }
                }
                CalculationItem[keyvalue] = TestItemCorrelation(keyvalue, CalculationItem[keyvalue]);
                //CalculationItem[keyvalue1] = TestItemCorrelation(keyvalue1, CalculationItem[keyvalue1]);
                //CalculationItem[keyvalue2] = TestItemCorrelation(keyvalue2, CalculationItem[keyvalue2]);
                GlobalTool.UpdateReslutToView(WorkType, keyvalue, CalculationItem[keyvalue].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, keyvalue1, CalculationItem[keyvalue1].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, keyvalue2, CalculationItem[keyvalue2].ToString("0.000"));
                return CalculationItem[keyvalue];
            }
            catch (Exception exp)
            {
                //.LogInfor(exp.ToString(), Color.Red);
            }
            return 0;
        }
        private  List<double> MovingAverage(List<double> data, int windowSize)
        {
            if (data == null || data.Count == 0 || windowSize <= 0)
                return new List<double>();

            List<double> result = new List<double>();

            for (int i = 0; i < data.Count; i++)
            {
                int start = Math.Max(0, i - windowSize + 1);

                double sum = 0;
                int count = 0;

                for (int j = start; j <= i; j++)
                {
                    sum += data[j];
                    count++;
                }

                result.Add(sum / count);
            }

            return result;
        }
        private  List<double> FirstDerivative5Point(
            List<double> current,
            List<double> power)
        {
            if (current.Count != power.Count)
                return new List<double>();

            int count = current.Count;

            if (count < 5)
                return Enumerable.Repeat(0.0, count).ToList();

            List<double> result = Enumerable.Repeat(0.0, count).ToList();

            for (int i = 2; i < count - 2; i++)
            {
                double sumX = 0;
                double sumY = 0;
                double sumXY = 0;
                double sumX2 = 0;

                for (int j = i - 2; j <= i + 2; j++)
                {
                    double x = current[j];
                    double y = power[j];

                    sumX += x;
                    sumY += y;
                    sumXY += x * y;
                    sumX2 += x * x;
                }

                const int n = 5;

                double denominator = n * sumX2 - sumX * sumX;

                result[i] = denominator == 0
                    ? 0
                    : (n * sumXY - sumX * sumY) / denominator;
            }

            return result;
        }
        private double IthForFine(string IndexStr)
        {
            try
            {
                string keyvalue = WorkType == DATAStation.RightStage ? TestItemName.Ith2P_Fine.ToString() + IndexStr : TestItemName.Ith2P_Fine.ToString() + IndexStr + FixString;
                List<string> Parameter = CalculationCodition[keyvalue];
                CalculationItem[keyvalue] = -9999;
                double Ith = 0;
                string CalMode1 = "2Point";
                try
                {
                    CalMode1 = Parameter[3];
                }
                catch (Exception ex)
                {
                    GlobalTool.LogView.LogInfor(ex.Message, ex.Message, Color.Red);
                }
                double C1 = 0;
                double C2 = 0;
                double P1 = 0;
                double P2 = 0;

                switch (CalMode1)
                {
                    case "2Point":
                        {
                            #region 两点法
                            if (Parameter[2] == "If")
                            {
                                for (int i = 0; i < CurrentDataFine.Count; i++)
                                {
                                    if (CurrentDataFine[i] >= Convert.ToDouble(Parameter[0]))
                                    {
                                        C1 = CurrentDataFine[i];
                                        P1 = PowerDataFine[i];
                                        break;
                                    }
                                }
                                for (int i = 0; i < CurrentDataFine.Count; i++)
                                {
                                    if (CurrentDataFine[i] >= Convert.ToDouble(Parameter[1]))
                                    {
                                        C2 = CurrentDataFine[i];
                                        P2 = PowerDataFine[i];
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                for (int i = 0; i < PowerDataFine.Count; i++)
                                {
                                    if (PowerDataFine[i] >= Convert.ToDouble(Parameter[0]))
                                    {
                                        C1 = CurrentDataFine[i];
                                        P1 = PowerDataFine[i];
                                        break;
                                    }
                                }
                                for (int i = 0; i < PowerDataFine.Count; i++)
                                {
                                    if (PowerDataFine[i] >= Convert.ToDouble(Parameter[1]))
                                    {
                                        C2 = CurrentDataFine[i];
                                        P2 = PowerDataFine[i];
                                        break;
                                    }
                                }
                            }
                            double CoefK = (P2 - P1) / (C2 - C1);
                            double cOEFb = P1 - (C1 * CoefK);
                            Ith = Math.Round(Math.Abs(cOEFb) / CoefK, 3);
                            #endregion
                            break;
                        }
                    case "2Der":
                        {
                            #region 线性拟合
                            List<double> cur = new List<double>();
                            List<double> pow = new List<double>();
                            if (Parameter[2] == "Po")
                            {
                                for (int i = 0; i < PowerDataFine.Count; i++)
                                {
                                    if (PowerDataFine[i] >= Convert.ToDouble(Parameter[0]) && PowerDataFine[i] <= Convert.ToDouble(Parameter[1]))
                                    {
                                        cur.Add(CurrentDataFine[i]);
                                        pow.Add(PowerDataFine[i]);
                                    }
                                    if (PowerDataFine[i] > Convert.ToDouble(Parameter[1])) break;
                                }
                            }
                            else
                            {
                                for (int i = 0; i < CurrentDataFine.Count; i++)
                                {
                                    if (CurrentDataFine[i] >= Convert.ToDouble(Parameter[0]) && CurrentDataFine[i] <= Convert.ToDouble(Parameter[1]))
                                    {
                                        cur.Add(CurrentDataFine[i]);
                                        pow.Add(PowerDataFine[i]);
                                    }
                                    if (CurrentDataFine[i] > Convert.ToDouble(Parameter[1])) break;
                                }
                            }
                            if (cur.Count >= 2)
                            {
                                //cur = new List<double>();
                                //pow = new List<double>();
                                //using (StreamReader sr = new StreamReader("C:\\Users\\xuguang.yuan\\Desktop\\AAVS组件_260502_Ver1.0.0.9\\JDJ364-IfSweepFine-2026-07-01_12_45_24.csv"))
                                //{
                                //    sr.ReadLine();
                                //    while (!sr.EndOfStream)
                                //    {
                                //        var msg = sr.ReadLine().Split(',');
                                //        cur.Add(Convert.ToDouble(msg[0]));
                                //        pow.Add(Convert.ToDouble(msg[1]));
                                //    }
                                //}
                                List<double> D1Array = new List<double>();

                                D1Array = FirstDerivative5Point(cur, pow);

                                List<double> D2Array = new List<double>();
                                D2Array = FirstDerivative5Point(cur, D1Array);


                                Ith = Math.Round(cur[D2Array.IndexOf(D2Array.Max())], 3);
                            }

                            #endregion
                            break;
                        }
                    case "Linear":
                        {
                            #region 线性拟合
                            List<double> cur = new List<double>();
                            List<double> pow = new List<double>();
                            if (Parameter[2] == "Po")
                            {
                                for (int i = 0; i < PowerDataFine.Count; i++)
                                {
                                    if (PowerDataFine[i] >= Convert.ToDouble(Parameter[0]) && PowerDataFine[i] <= Convert.ToDouble(Parameter[1]))
                                    {
                                        cur.Add(CurrentDataFine[i]);
                                        pow.Add(PowerDataFine[i]);
                                    }
                                    if (PowerDataFine[i] > Convert.ToDouble(Parameter[1])) break;
                                }
                            }
                            else
                            {
                                for (int i = 0; i < CurrentDataFine.Count; i++)
                                {
                                    if (CurrentDataFine[i] >= Convert.ToDouble(Parameter[0]) && CurrentDataFine[i] <= Convert.ToDouble(Parameter[1]))
                                    {
                                        cur.Add(CurrentDataFine[i]);
                                        pow.Add(PowerDataFine[i]);
                                    }
                                    if (CurrentDataFine[i] > Convert.ToDouble(Parameter[1])) break;
                                }
                            }
                            if (cur.Count >= 2)
                            {
                                var tuple = SimpleRegression.Fit(cur.ToArray(), pow.ToArray());
                                Ith = Math.Round(Math.Abs(tuple.Item1 / tuple.Item2), 3);
                            }

                            #endregion
                            break;
                        }
                    case "LMT":
                        {
                            List<double> cur = new List<double>();
                            List<double> pow = new List<double>();
                            for (int i = 0; i < PowerDataFine.Count; i++)
                            {
                                if (PowerDataFine[i] >= Convert.ToDouble(Parameter[1]) * Convert.ToDouble(Parameter[0]) / 100 && PowerDataFine[i] <= Convert.ToDouble(Parameter[2]) / 100 * Convert.ToDouble(Parameter[0]))
                                {
                                    cur.Add(CurrentDataFine[i]);
                                    pow.Add(PowerDataFine[i]);
                                }
                                if (PowerDataFine[i] > Convert.ToDouble(Parameter[0]))
                                    break;
                            }
                            if (cur.Count >= 2)
                            {
                                var tuple = SimpleRegression.Fit(cur.ToArray(), pow.ToArray());
                                Ith = Math.Round(Math.Abs(tuple.Item1 / tuple.Item2), 3);
                            }
                            break;
                        }
                }
                if (double.IsNaN(Ith))
                    Ith = -9999;

                if (Ith > CurrentDataFine.Max() || Ith < CurrentDataFine.Min())
                {
                    Ith = 0;
                }

                CalculationItem[keyvalue] = Ith;


                for (int i = 0; i < CurrentDataFine.Count; i++)
                {
                    if (CurrentDataFine[i] >= CalNewCorrIth(IndexStr))
                    {
                        break;
                    }
                }
                CalculationItem[keyvalue] = TestItemCorrelation(keyvalue, CalculationItem[keyvalue]);
                GlobalTool.UpdateReslutToView(WorkType, keyvalue, CalculationItem[keyvalue].ToString("0.000"));
                return CalculationItem[keyvalue];
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor(ex.Message, ex.Message, Color.Red);
            }
            return 0;
        }
        private double IthRough2(string IndexSt)
        {
            try
            {
                string keyvalue = WorkType == DATAStation.RightStage ? TestItemName.Ith2P.ToString() + IndexSt : TestItemName.Ith2P.ToString() + IndexSt + FixString;
                List<string> Parameter = CalculationCodition[keyvalue];
                double Ith = 0;
                string CalMode1 = "2Point";
                try
                {
                    CalMode1 = Parameter[3];
                }
                catch
                { }
                double C1 = 0;
                double C2 = 0;
                double P1 = 0;
                double P2 = 0;
                if (CalMode1 == "2Point" || CalMode1 == "")
                {
                    #region 两点法
                    if (Parameter[2] == "If")
                    {
                        for (int i = 0; i < CurrentData.Count; i++)
                        {
                            if (CurrentData[i] >= Convert.ToDouble(Parameter[0]))
                            {
                                C1 = CurrentData[i];
                                P1 = RoughPowerData[i];
                                break;
                            }
                        }
                        for (int i = 0; i < CurrentData.Count; i++)
                        {
                            if (CurrentData[i] >= Convert.ToDouble(Parameter[1]))
                            {
                                C2 = CurrentData[i];
                                P2 = RoughPowerData[i];
                                break;
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < PowerData.Count; i++)
                        {
                            if (RoughPowerData[i] >= Convert.ToDouble(Parameter[0]))
                            {
                                C1 = CurrentData[i];
                                P1 = RoughPowerData[i];
                                break;
                            }
                        }
                        for (int i = 0; i < PowerData.Count; i++)
                        {
                            if (RoughPowerData[i] >= Convert.ToDouble(Parameter[1]))
                            {
                                C2 = CurrentData[i];
                                P2 = RoughPowerData[i];
                                break;
                            }
                        }
                    }
                    double CoefK = (P2 - P1) / (C2 - C1);
                    double cOEFb = P1 - (C1 * CoefK);
                    Ith = Math.Round(Math.Abs(cOEFb) / CoefK, 3);
                    #endregion

                }
                else
                {
                    #region 线性拟合
                    List<double> cur = new List<double>();
                    List<double> pow = new List<double>();
                    if (Parameter[2] == "Po")
                    {
                        for (int i = 0; i < RoughPowerData.Count; i++)
                        {
                            if (RoughPowerData[i] >= Convert.ToDouble(Parameter[0]) && RoughPowerData[i] <= Convert.ToDouble(Parameter[1]))
                            {
                                cur.Add(CurrentData[i]);
                                pow.Add(RoughPowerData[i]);
                            }
                            if (RoughPowerData[i] > Convert.ToDouble(Parameter[1])) break;
                        }
                    }
                    else
                    {
                        for (int i = 0; i < CurrentData.Count; i++)
                        {
                            if (CurrentData[i] >= Convert.ToDouble(Parameter[0]) && CurrentData[i] <= Convert.ToDouble(Parameter[1]))
                            {
                                cur.Add(CurrentData[i]);
                                pow.Add(RoughPowerData[i]);
                            }
                            if (CurrentData[i] > Convert.ToDouble(Parameter[1])) break;
                        }
                    }
                    if (cur.Count >= 2)
                    {
                        var tuple = SimpleRegression.Fit(cur.ToArray(), pow.ToArray());
                        Ith = Math.Round(Math.Abs(tuple.Item1 / tuple.Item2), 3);
                    }

                    #endregion
                }

                if (double.IsNaN(Ith))
                    Ith = -9999;
                return Ith;
            }
            catch (Exception exp)
            {
                //.LogInfor(exp.ToString(), Color.Red);

            }
            return 0;
        }
        private void Ith4(string IndexSt)
        {
            //try
            //{
            //    string keyvalue = WorkType == DATAStation.RightStage ? TestItemName.Ith4P.ToString() + IndexSt : TestItemName.Ith4P.ToString() + IndexSt + FixString;
            //    string keyvalue1 = WorkType == DATAStation.RightStage ? TestItemName.Vth4P.ToString() + IndexSt : TestItemName.Vth4P.ToString() + IndexSt + FixString;
            //    string keyvalue2 = WorkType == DATAStation.RightStage ? TestItemName.Pth4P.ToString() + IndexSt : TestItemName.Pth4P.ToString() + IndexSt + FixString;
            //    List<string> Parameter = CalculationCodition[keyvalue];
            //    CalculationItem[keyvalue] = -9999;
            //    CalculationItem[keyvalue1] = -9999;
            //    CalculationItem[keyvalue2] = -9999;
            //    float C1 = 0;
            //    float C2 = 0;
            //    float P1 = 0;
            //    float P2 = 0;

            //    float C3 = 0;
            //    float C4 = 0;
            //    float P3 = 0;
            //    float P4 = 0;


            //    for (int i = 0; i < PowerData.Count; i++)
            //    {
            //        if (PowerData[i] >= Convert.ToDouble(Parameter[0]))
            //        {
            //            C1 = (float)CurrentData[i];
            //            P1 = (float)PowerData[i];
            //            break;
            //        }
            //    }
            //    for (int i = 0; i < PowerData.Count; i++)
            //    {
            //        if (PowerData[i] >= Convert.ToDouble(Parameter[1]))
            //        {
            //            C2 = (float)CurrentData[i];
            //            P2 = (float)PowerData[i];
            //            break;
            //        }
            //    }

            //    for (int i = 0; i < PowerData.Count; i++)
            //    {
            //        if (PowerData[i] >= Convert.ToDouble(Parameter[2]))
            //        {
            //            C3 = (float)CurrentData[i];
            //            P3 = (float)PowerData[i];
            //            break;
            //        }
            //    }

            //    for (int i = 0; i < PowerData.Count; i++)
            //    {
            //        if (PowerData[i] >= Convert.ToDouble(Parameter[3]))
            //        {
            //            C4 = (float)CurrentData[i];
            //            P4 = (float)PowerData[i];
            //            break;
            //        }
            //    }

            //    double Ith = GetIntersection(new PointF(C1, P1), new PointF(C2, P2), new PointF(C3, P3), new PointF(C4, P4)).X;
            //    if (double.IsNaN(Ith))
            //        Ith = -9999;
            //    for (int i = 0; i < CurrentData.Count; i++)
            //    {
            //        if (CurrentData[i] >= Ith)
            //        {
            //            CalculationItem[keyvalue1] = VoltageData[i];
            //            CalculationItem[keyvalue2] = PowerData[i];
            //            break;
            //        }
            //    }
            //    CalculationItem[keyvalue] = Math.Round(Ith, 3);

            //    CalculationItem[keyvalue] = TestItemCorrelation(keyvalue, CalculationItem[keyvalue]);
            //    CalculationItem[keyvalue1] = TestItemCorrelation(keyvalue1, CalculationItem[keyvalue1]);
            //    CalculationItem[keyvalue2] = TestItemCorrelation(keyvalue2, CalculationItem[keyvalue2]);


            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue, CalculationItem[keyvalue].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue1, CalculationItem[keyvalue1].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue2, CalculationItem[keyvalue2].ToString("0.000"));
            //}
            //catch (Exception exp)
            //{
            //    //.LogInfor(exp.ToString(), Color.Red);

            //}
        }
        private void IthD(string IndexStr)
        {
            //try
            //{
            //    string keyvalue = WorkType == DATAStation.RightStage ? TestItemName.IthD.ToString() + IndexStr : TestItemName.IthD.ToString() + IndexStr + FixString;
            //    string keyvalue1 = WorkType == DATAStation.RightStage ? TestItemName.VthD.ToString() + IndexStr : TestItemName.VthD.ToString() + IndexStr + FixString;
            //    string keyvalue2 = WorkType == DATAStation.RightStage ? TestItemName.PthD.ToString() + IndexStr : TestItemName.PthD.ToString() + IndexStr + FixString;
            //    List<string> Parameter = CalculationCodition[keyvalue];
            //    CalculationItem[keyvalue] = 9999;
            //    CalculationItem[keyvalue1] = 9999;
            //    CalculationItem[keyvalue2] = 9999;
            //    List<double> XDataArray = new List<double>();
            //    List<double> YDataArray = new List<double>();
            //    for (int i = 0; i < PowerData.Count; i++)
            //    {
            //        if (PowerData[i] <= Convert.ToDouble(CalculationCodition[keyvalue][0]))
            //        {
            //            XDataArray.Add(CurrentData[i]);
            //            YDataArray.Add(PowerData[i]);
            //        }
            //    }
            //    List<double> D1Array = new List<double>();
            //    D1Array = D1(XDataArray, YDataArray);
            //    List<double> D2Array = new List<double>();
            //    D2Array = D1(XDataArray, D1Array);
            //    CalculationItem[keyvalue] = Math.Round(XDataArray[D2Array.IndexOf(D2Array.Max())], 3);

            //    for (int i = 0; i < CurrentData.Count; i++)
            //    {
            //        if (CurrentData[i] >= CalculationItem[keyvalue])
            //        {
            //            CalculationItem[keyvalue1] = VoltageData[i];
            //            CalculationItem[keyvalue2] = PowerData[i];
            //            break;
            //        }
            //    }


            //    CalculationItem[keyvalue] = TestItemCorrelation(keyvalue, CalculationItem[keyvalue]);
            //    CalculationItem[keyvalue1] = TestItemCorrelation(keyvalue1, CalculationItem[keyvalue1]);
            //    CalculationItem[keyvalue2] = TestItemCorrelation(keyvalue2, CalculationItem[keyvalue2]);


            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue, CalculationItem[keyvalue].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue1, CalculationItem[keyvalue1].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue2, CalculationItem[keyvalue2].ToString("0.000"));
            //}
            //catch (Exception exp)
            //{
            //    //.LogInfor(exp.ToString(), Color.Red);

            //}
        }
        private void IthN(string IndexStr)
        {
            //try
            //{
            //    string keyvalue = WorkType == DATAStation.RightStage ? TestItemName.IthN.ToString() + IndexStr : TestItemName.IthN.ToString() + IndexStr + FixString;
            //    string keyvalue1 = WorkType == DATAStation.RightStage ? TestItemName.VthN.ToString() + IndexStr : TestItemName.VthN.ToString() + IndexStr + FixString;
            //    string keyvalue2 = WorkType == DATAStation.RightStage ? TestItemName.PthN.ToString() + IndexStr : TestItemName.PthN.ToString() + IndexStr + FixString;
            //    List<string> Parameter = CalculationCodition[keyvalue];
            //    CalculationItem[keyvalue] = -9999;
            //    CalculationItem[keyvalue1] = -9999;
            //    CalculationItem[keyvalue2] = -9999;

            //    List<double> XDataArray = new List<double>();
            //    List<double> YDataArray = new List<double>();
            //    for (int i = 0; i < PowerData.Count; i++)
            //    {
            //        XDataArray.Add(CurrentData[i]);
            //        YDataArray.Add(PowerData[i]);
            //    }
            //    List<double> D1Array = new List<double>();
            //    D1Array = D1(XDataArray, YDataArray);

            //    double SEN = D1Array.Max() / Convert.ToDouble(CalculationCodition[keyvalue][0]);
            //    for (int i = 0; i < D1Array.Count; i++)
            //    {
            //        if (D1Array[i] >= SEN)
            //        {
            //            CalculationItem[keyvalue] = XDataArray[i];
            //            break;
            //        }
            //    }

            //    for (int i = 0; i < CurrentData.Count; i++)
            //    {
            //        if (CurrentData[i] >= CalculationItem[keyvalue])
            //        {
            //            CalculationItem[keyvalue1] = VoltageData[i];
            //            CalculationItem[keyvalue2] = PowerData[i];
            //            break;
            //        }
            //    }

            //    CalculationItem[keyvalue] = TestItemCorrelation(keyvalue, CalculationItem[keyvalue]);
            //    CalculationItem[keyvalue1] = TestItemCorrelation(keyvalue1, CalculationItem[keyvalue1]);
            //    CalculationItem[keyvalue2] = TestItemCorrelation(keyvalue2, CalculationItem[keyvalue2]);

            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue, CalculationItem[keyvalue].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue1, CalculationItem[keyvalue1].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue2, CalculationItem[keyvalue2].ToString("0.000"));
            //}
            //catch (Exception exp)
            //{
            //    //.LogInfor(exp.ToString(), Color.Red);

            //}
        }
        private void IopVopSeop(string IndexStr)
        {
            string Iop1 = WorkType == DATAStation.RightStage ? TestItemName.Iop1.ToString() + IndexStr : TestItemName.Iop1.ToString() + IndexStr + FixString;
            string Iop2 = WorkType == DATAStation.RightStage ? TestItemName.Iop2.ToString() + IndexStr : TestItemName.Iop2.ToString() + IndexStr + FixString;
            string Iop3 = WorkType == DATAStation.RightStage ? TestItemName.Iop3.ToString() + IndexStr : TestItemName.Iop3.ToString() + IndexStr + FixString;
            string Iop4 = WorkType == DATAStation.RightStage ? TestItemName.Iop4.ToString() + IndexStr : TestItemName.Iop4.ToString() + IndexStr + FixString;
            string Iop5 = WorkType == DATAStation.RightStage ? TestItemName.Iop5.ToString() + IndexStr : TestItemName.Iop5.ToString() + IndexStr + FixString;
            string Iop6 = WorkType == DATAStation.RightStage ? TestItemName.Iop6.ToString() + IndexStr : TestItemName.Iop6.ToString() + IndexStr + FixString;

            string Iop_dc_EqualZero = WorkType == DATAStation.RightStage ? TestItemName.Iop_dc_EqualZero.ToString() + IndexStr : TestItemName.Iop_dc_EqualZero.ToString() + IndexStr + FixString;
            string Vop1 = WorkType == DATAStation.RightStage ? TestItemName.Vop1.ToString() + IndexStr : TestItemName.Vop1.ToString() + IndexStr + FixString;
            string Vop2 = WorkType == DATAStation.RightStage ? TestItemName.Vop2.ToString() + IndexStr : TestItemName.Vop2.ToString() + IndexStr + FixString;
            string Vop3 = WorkType == DATAStation.RightStage ? TestItemName.Vop3.ToString() + IndexStr : TestItemName.Vop3.ToString() + IndexStr + FixString;
            string Seop1 = WorkType == DATAStation.RightStage ? TestItemName.SEop1.ToString() + IndexStr : TestItemName.SEop1.ToString() + IndexStr + FixString;
            string Seop2 = WorkType == DATAStation.RightStage ? TestItemName.SEop2.ToString() + IndexStr : TestItemName.SEop2.ToString() + IndexStr + FixString;
            string Seop3 = WorkType == DATAStation.RightStage ? TestItemName.SEop3.ToString() + IndexStr : TestItemName.SEop3.ToString() + IndexStr + FixString;
            string BPo1 = WorkType == DATAStation.RightStage ? TestItemName.BPo1.ToString() + IndexStr : TestItemName.BPo1.ToString() + IndexStr + FixString;
            string BPo2 = WorkType == DATAStation.RightStage ? TestItemName.BPo2.ToString() + IndexStr : TestItemName.BPo2.ToString() + IndexStr + FixString;
            string BPo3 = WorkType == DATAStation.RightStage ? TestItemName.BPo3.ToString() + IndexStr : TestItemName.BPo3.ToString() + IndexStr + FixString;
            string Pofb1 = WorkType == DATAStation.RightStage ? TestItemName.Pofb1.ToString() + IndexStr : TestItemName.Pofb1.ToString() + IndexStr + FixString;
            string Pofb2 = WorkType == DATAStation.RightStage ? TestItemName.Pofb2.ToString() + IndexStr : TestItemName.Pofb2.ToString() + IndexStr + FixString;
            string Pofb3 = WorkType == DATAStation.RightStage ? TestItemName.Pofb3.ToString() + IndexStr : TestItemName.Pofb3.ToString() + IndexStr + FixString;

            //PCE_DC----400mW/270mW
            string Pce_DC = WorkType == DATAStation.RightStage ? TestItemName.PCE.ToString() + IndexStr : TestItemName.PCE.ToString() + IndexStr + FixString;
            string Pce1 = WorkType == DATAStation.RightStage ? TestItemName.PCE1.ToString() + IndexStr : TestItemName.PCE1.ToString() + IndexStr + FixString;
            string Pce2 = WorkType == DATAStation.RightStage ? TestItemName.PCE2.ToString() + IndexStr : TestItemName.PCE2.ToString() + IndexStr + FixString;


            try
            {
                CalculationItem[Pofb1] = -9999;
                CalculationItem[Pofb2] = -9999;
                CalculationItem[Pofb3] = -9999;
                CalculationItem[BPo1] = -9999;
                CalculationItem[BPo2] = -9999;
                CalculationItem[BPo3] = -9999;
                CalculationItem[Iop1] = -9999;
                CalculationItem[Vop1] = -9999;
                CalculationItem[Seop1] = -9999;
                CalculationItem[Iop2] = -9999;
                CalculationItem[Vop2] = -9999;
                CalculationItem[Seop2] = -9999;
                CalculationItem[Iop3] = -9999;
                CalculationItem[Iop_dc_EqualZero] = -9999;
                CalculationItem[Vop3] = -9999;
                CalculationItem[Seop3] = -9999;
                CalculationItem[Iop4] = -9999;
                CalculationItem[Iop5] = -9999;
                CalculationItem[Iop6] = -9999;

                CalculationItem[Pce_DC] = -9999;
                CalculationItem[Pce1] = -9999;
                CalculationItem[Pce2] = -9999;

                double FP1 = 0;
                double FP2 = 0;
                double FP3 = 0;
                double FP4 = 0;
                double FP5 = 0;
                double FP6 = 0;
                double iop1 = 0;
                double iop2 = 0;
                double iop3 = 0;
                double iop4 = 0;
                double iop5 = 0; 
                double iop6 = 0;
                double iop_dc_EqualZero = -1;//iop_dc_EqualZero=-1代表IOP3的值为0，iop_dc_EqualZero=1代表IOP3非0

                try
                {
                    FP1 = Convert.ToDouble(CalculationCodition[Iop1][0]);
                    iop1 = LinearInterpolationX(PowerData, CurrentData, FP1);
                    CalculationItem[Iop1] = iop1;
                    CalculationItem[Vop1] = LinearInterpolationX(CurrentData, VoltageData, iop1);
                    CalculationItem[Seop1] = LinearInterpolationX(CurrentData, SeList, iop1);
                    CalculationItem[BPo1] = LinearInterpolationX(CurrentData, RearPowerData, iop1);
                    CalculationItem[Pofb1] = Math.Round(FP1 / CalculationItem[BPo1], 4);
                }
                catch
                { }
                try
                {
                    FP2 = Convert.ToDouble(CalculationCodition[Iop2][0]);
                    iop2 = LinearInterpolationX(PowerData, CurrentData, FP2);
                    CalculationItem[Iop2] = iop2;
                    CalculationItem[Vop2] = LinearInterpolationX(CurrentData, VoltageData, iop2);
                    CalculationItem[Seop2] = LinearInterpolationX(CurrentData, SeList, iop2);
                    CalculationItem[BPo2] = LinearInterpolationX(CurrentData, RearPowerData, iop2);
                    CalculationItem[Pofb2] = Math.Round(FP2 / CalculationItem[BPo2], 4);
                }
                catch
                { }
                try
                {
                    FP3 = Convert.ToDouble(CalculationCodition[Iop3][0]);
                    iop3 = LinearInterpolationX(PowerData, CurrentData, FP3);
                    CalculationItem[Iop3] = iop3;
                    if (iop3==0)
                    {
                        iop_dc_EqualZero = 1;
                    }
                    else
                    {
                        iop_dc_EqualZero = 0;
                    }
                    CalculationItem[Iop_dc_EqualZero] = iop_dc_EqualZero;
                    CalculationItem[Vop3] = LinearInterpolationX(CurrentData, VoltageData, iop3);
                    CalculationItem[Seop3] = LinearInterpolationX(CurrentData, SeList, iop3);
                    CalculationItem[BPo3] = LinearInterpolationX(CurrentData, RearPowerData, iop3);
                    CalculationItem[Pofb3] = Math.Round(FP3 / CalculationItem[BPo3], 4);
                }
                catch
                { }

                try
                {
                    FP4 = Convert.ToDouble(CalculationCodition[Iop4][0]);
                    iop4 = LinearInterpolationX(PowerData, CurrentData, FP4);
                    CalculationItem[Iop4] = iop4;
                }
                catch (Exception)
                {

                }

                try
                {
                    FP5 = Convert.ToDouble(CalculationCodition[Iop5][0]);
                    iop5 = LinearInterpolationX(PowerData, CurrentData, FP5);
                    CalculationItem[Iop5] = iop5;
                }
                catch (Exception)
                {

                }

                try
                {
                    FP6 = Convert.ToDouble(CalculationCodition[Iop6][0]);
                    iop6 = LinearInterpolationX(PowerData, CurrentData, FP6);
                    CalculationItem[Iop6] = iop6;
                }
                catch (Exception)
                {

                }

                /*
                try
                {
                    for (int i = 0; i < PowerData.Count; i++)
                    {
                        if (PowerData[i] >= FP1 && CurrentData[i] <= CurrentData[PowerData.IndexOf(PowerData.Max())])
                        {

                            CalculationItem[Iop1] = CurrentData[i];
                            CalculationItem[Vop1] = VoltageData[i];
                            CalculationItem[Seop1] = SeList[i];
                            CalculationItem[BPo1] = RearPowerData[i];
                            CalculationItem[Pofb1] = PowerData[i] / CalNewCorrValue(IndexStr, BPo1);
                            break;
                        }
                    }
                }
                catch
                { }
                try
                {
                    for (int i = 0; i < PowerData.Count; i++)
                    {
                        if (PowerData[i] >= FP2 && CurrentData[i] <= CurrentData[PowerData.IndexOf(PowerData.Max())])
                        {
                            CalculationItem[Iop2] = CurrentData[i];
                            CalculationItem[Vop2] = VoltageData[i];
                            CalculationItem[Seop2] = SeList[i];
                            CalculationItem[BPo2] = RearPowerData[i];
                            CalculationItem[Pofb2] = PowerData[i] / CalNewCorrValue(IndexStr, BPo2);
                            break;
                        }
                    }
                }
                catch
                { }
                try
                {
                    for (int i = 0; i < PowerData.Count; i++)
                    {
                        if (PowerData[i] >= FP3 && CurrentData[i] <= CurrentData[PowerData.IndexOf(PowerData.Max())])
                        {
                            CalculationItem[Iop3] = CurrentData[i];
                            CalculationItem[Vop3] = VoltageData[i];
                            CalculationItem[Seop3] = SeList[i];
                            CalculationItem[BPo3] = RearPowerData[i];
                            CalculationItem[Pofb3] = PowerData[i] / CalNewCorrValue(IndexStr, BPo3);
                            break;
                        }
                    }
                }
                catch
                { }
                */

                CalculationItem[Iop1] = TestItemCorrelation(Iop1, CalculationItem[Iop1]);
                CalculationItem[Vop1] = TestItemCorrelation(Vop1, CalculationItem[Vop1]);
                CalculationItem[Seop1] = TestItemCorrelation(Seop1, CalculationItem[Seop1]);
                CalculationItem[BPo1] = TestItemCorrelation(BPo1, CalculationItem[BPo1]);
                CalculationItem[Pofb1] = TestItemCorrelation(Pofb1, CalculationItem[Pofb1]);

                CalculationItem[Iop2] = TestItemCorrelation(Iop2, CalculationItem[Iop2]);
                CalculationItem[Vop2] = TestItemCorrelation(Vop2, CalculationItem[Vop2]);
                CalculationItem[Seop2] = TestItemCorrelation(Seop2, CalculationItem[Seop2]);
                CalculationItem[BPo2] = TestItemCorrelation(BPo2, CalculationItem[BPo2]);
                CalculationItem[Pofb2] = TestItemCorrelation(Pofb2, CalculationItem[Pofb2]);

                CalculationItem[Iop3] = TestItemCorrelation(Iop3, CalculationItem[Iop3]);
                CalculationItem[Iop_dc_EqualZero] = TestItemCorrelation(Iop_dc_EqualZero, CalculationItem[Iop_dc_EqualZero]);
                CalculationItem[Vop3] = TestItemCorrelation(Vop3, CalculationItem[Vop3]);
                CalculationItem[Seop3] = TestItemCorrelation(Seop3, CalculationItem[Seop3]);
                CalculationItem[BPo3] = TestItemCorrelation(BPo3, CalculationItem[BPo3]);
                CalculationItem[Pofb3] = TestItemCorrelation(Pofb3, CalculationItem[Pofb3]);

                CalculationItem[Iop4] = TestItemCorrelation(Iop4, CalculationItem[Iop4]);
                CalculationItem[Iop5] = TestItemCorrelation(Iop5, CalculationItem[Iop5]);
                CalculationItem[Iop6] = TestItemCorrelation(Iop6, CalculationItem[Iop6]);

                //if (CallBack.UpdateReslutToView != null)
                //{

                    string iop_1 = GlobalTool.UpdateReslutToView(WorkType, Iop1, CalculationItem[Iop1].ToString("0.00000"));
                    string vop_1 = GlobalTool.UpdateReslutToView(WorkType, Vop1, CalculationItem[Vop1].ToString("0.00000"));
                    GlobalTool.UpdateReslutToView(WorkType, Seop1, CalculationItem[Seop1].ToString("0.000"));
                    GlobalTool.UpdateReslutToView(WorkType, BPo1, CalculationItem[BPo1].ToString("0.000"));
                    GlobalTool.UpdateReslutToView(WorkType, Pofb1, CalculationItem[Pofb1].ToString("0.000"));

                    string iop_2 = GlobalTool.UpdateReslutToView(WorkType, Iop2, CalculationItem[Iop2].ToString("0.00000"));
                    string vop_2 = GlobalTool.UpdateReslutToView(WorkType, Vop2, CalculationItem[Vop2].ToString("0.00000"));
                    GlobalTool.UpdateReslutToView(WorkType, Seop2, CalculationItem[Seop2].ToString("0.000"));
                    GlobalTool.UpdateReslutToView(WorkType, BPo2, CalculationItem[BPo2].ToString("0.000"));
                    GlobalTool.UpdateReslutToView(WorkType, Pofb2, CalculationItem[Pofb2].ToString("0.000"));

                    string iop_dc = GlobalTool.UpdateReslutToView(WorkType, Iop3, CalculationItem[Iop3].ToString("0.00000"));
                    string vop_dc = GlobalTool.UpdateReslutToView(WorkType, Vop3, CalculationItem[Vop3].ToString("0.00000"));
                    GlobalTool.UpdateReslutToView(WorkType, Seop3, CalculationItem[Seop3].ToString("0.000"));
                    GlobalTool.UpdateReslutToView(WorkType, BPo3, CalculationItem[BPo3].ToString("0.000"));
                    GlobalTool.UpdateReslutToView(WorkType, Pofb3, CalculationItem[Pofb3].ToString("0.000"));

                    GlobalTool.UpdateReslutToView(WorkType, Iop4, CalculationItem[Iop4].ToString("0.000"));
                    GlobalTool.UpdateReslutToView(WorkType, Iop5, CalculationItem[Iop5].ToString("0.000"));
                    GlobalTool.UpdateReslutToView(WorkType, Iop6, CalculationItem[Iop6].ToString("0.000"));

                    double parameter_dc = Convert.ToDouble(CalculationCodition[Pce_DC][0]);
                    double p_dc = Convert.ToDouble(iop_dc) * Convert.ToDouble(vop_dc);
                    CalculationItem[Pce_DC] = parameter_dc / p_dc * 100;

                    double parameter_1 = Convert.ToDouble(CalculationCodition[Pce1][0]);
                    double p_1 = Convert.ToDouble(iop_1) * Convert.ToDouble(vop_1);
                    CalculationItem[Pce1] = parameter_1 / p_1 * 100;

                    double parameter_2 = Convert.ToDouble(CalculationCodition[Pce2][0]);
                    double p_2 = Convert.ToDouble(iop_2) * Convert.ToDouble(vop_2);
                    CalculationItem[Pce2] = parameter_2 / p_2 * 100;

                    CalculationItem[Pce_DC] = TestItemCorrelation(Pce_DC, CalculationItem[Pce_DC]);
                    CalculationItem[Pce1] = TestItemCorrelation(Pce1, CalculationItem[Pce1]);
                    CalculationItem[Pce2] = TestItemCorrelation(Pce2, CalculationItem[Pce2]);

                    GlobalTool.UpdateReslutToView(WorkType, Pce_DC, CalculationItem[Pce_DC].ToString("0.00000"));
                    GlobalTool.UpdateReslutToView(WorkType, Pce1, CalculationItem[Pce1].ToString("0.00000"));
                    GlobalTool.UpdateReslutToView(WorkType, Pce2, CalculationItem[Pce2].ToString("0.00000"));
                //}

                //GlobalTool.UpdateReslutToView(WorkType, Iop1, CalculationItem[Iop1].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Vop1, CalculationItem[Vop1].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Seop1, CalculationItem[Seop1].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, BPo1, CalculationItem[BPo1].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Pofb1, CalculationItem[Pofb1].ToString("0.000"));

                //GlobalTool.UpdateReslutToView(WorkType, Iop2, CalculationItem[Iop2].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Vop2, CalculationItem[Vop2].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Seop2, CalculationItem[Seop2].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, BPo2, CalculationItem[BPo2].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Pofb2, CalculationItem[Pofb2].ToString("0.000"));

                //GlobalTool.UpdateReslutToView(WorkType, Iop3, CalculationItem[Iop3].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Vop3, CalculationItem[Vop3].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Seop3, CalculationItem[Seop3].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, BPo3, CalculationItem[BPo3].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Pofb3, CalculationItem[Pofb3].ToString("0.000"));


                //GlobalTool.UpdateReslutToView(WorkType, Iop4, CalculationItem[Iop4].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Iop5, CalculationItem[Iop5].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Iop6, CalculationItem[Iop6].ToString("0.000"));

            }
            catch (Exception exp)
            {
                //.LogInfor(exp.ToString(), Color.Red);
            }

        }

        private void RsForLmt(string IndexStr)
        {

            string Rs = WorkType == DATAStation.RightStage ? TestItemName.Rs.ToString() + IndexStr : TestItemName.Rs.ToString() + IndexStr + FixString;

            try
            {
                int K1 = 10;
                double FP1 = 0;
                double FP2 = 0;
                double FP3 = 0;
                try
                {
                    FP1 = Convert.ToDouble(CalculationCodition[Rs][0]) * CurrentData.Max() / 100; ;
                }
                catch
                { }
                try
                {
                    FP2 = CurrentData.Max();
                }
                catch
                { }
                CalculationItem[Rs] = -9999;
                List<double> CurrentLst = new List<double>();
                List<double> VoltList = new List<double>();
                for (int i = 0; i < CurrentData.Count; i++)
                {
                    if (CurrentData[i] >= FP1)
                    {
                        VoltList.Add(VoltageData[i]);
                        CurrentLst.Add(CurrentData[i]);
                    }
                }
                CalculationItem[Rs] = SimpleRegression.Fit(CurrentLst.ToArray(), VoltList.ToArray()).Item2 * 1000; //SimpleRegression.Fit(CurrentLst.ToArray(), VoltList.ToArray());
               
                GlobalTool.UpdateReslutToView(WorkType, Rs, CalculationItem[Rs].ToString("0.000"));
            }
            catch (Exception exp)
            {
                //.LogInfor(exp.ToString(), Color.Red);

            }

        }

        public void VfPfSef(string IndexStr)
        {
            string Vf1 = WorkType == DATAStation.RightStage ? TestItemName.Vf1.ToString() + IndexStr : TestItemName.Vf1.ToString() + IndexStr + FixString;
            string Vf2 = WorkType == DATAStation.RightStage ? TestItemName.Vf2.ToString() + IndexStr : TestItemName.Vf2.ToString() + IndexStr + FixString;
            string Vf3 = WorkType == DATAStation.RightStage ? TestItemName.Vf3.ToString() + IndexStr : TestItemName.Vf3.ToString() + IndexStr + FixString;
            string Vf4 = WorkType == DATAStation.RightStage ? TestItemName.Vf4.ToString() + IndexStr : TestItemName.Vf4.ToString() + IndexStr + FixString;

            string Pf1 = WorkType == DATAStation.RightStage ? TestItemName.Pf1.ToString() + IndexStr : TestItemName.Pf1.ToString() + IndexStr + FixString;
            string Pf2 = WorkType == DATAStation.RightStage ? TestItemName.Pf2.ToString() + IndexStr : TestItemName.Pf2.ToString() + IndexStr + FixString;
            string Pf3 = WorkType == DATAStation.RightStage ? TestItemName.Pf3.ToString() + IndexStr : TestItemName.Pf3.ToString() + IndexStr + FixString;
            string Pf4 = WorkType == DATAStation.RightStage ? TestItemName.Pf4.ToString() + IndexStr : TestItemName.Pf4.ToString() + IndexStr + FixString;

            string Sef1 = WorkType == DATAStation.RightStage ? TestItemName.SEf1.ToString() + IndexStr : TestItemName.SEf1.ToString() + IndexStr + FixString;
            string Sef2 = WorkType == DATAStation.RightStage ? TestItemName.SEf2.ToString() + IndexStr : TestItemName.SEf2.ToString() + IndexStr + FixString;
            string Sef3 = WorkType == DATAStation.RightStage ? TestItemName.SEf3.ToString() + IndexStr : TestItemName.SEf3.ToString() + IndexStr + FixString;
            string Sef4 = WorkType == DATAStation.RightStage ? TestItemName.SEf4.ToString() + IndexStr : TestItemName.SEf4.ToString() + IndexStr + FixString;

            string Rdf1 = WorkType == DATAStation.RightStage ? TestItemName.Rd1.ToString() + IndexStr : TestItemName.Rd1.ToString() + IndexStr + FixString;
            string Rdf2 = WorkType == DATAStation.RightStage ? TestItemName.Rd2.ToString() + IndexStr : TestItemName.Rd2.ToString() + IndexStr + FixString;
            string Rdf3 = WorkType == DATAStation.RightStage ? TestItemName.Rd3.ToString() + IndexStr : TestItemName.Rd3.ToString() + IndexStr + FixString;
            string Rdf4 = WorkType == DATAStation.RightStage ? TestItemName.Rd4.ToString() + IndexStr : TestItemName.Rd4.ToString() + IndexStr + FixString;


            string BPf1 = WorkType == DATAStation.RightStage ? TestItemName.BPf1.ToString() + IndexStr : TestItemName.BPf1.ToString() + IndexStr + FixString;
            string BPf2 = WorkType == DATAStation.RightStage ? TestItemName.BPf2.ToString() + IndexStr : TestItemName.BPf2.ToString() + IndexStr + FixString;
            string BPf3 = WorkType == DATAStation.RightStage ? TestItemName.BPf3.ToString() + IndexStr : TestItemName.BPf3.ToString() + IndexStr + FixString;
            string BPf4 = WorkType == DATAStation.RightStage ? TestItemName.BPf4.ToString() + IndexStr : TestItemName.BPf4.ToString() + IndexStr + FixString;


            string BRspf1 = WorkType == DATAStation.RightStage ? TestItemName.BRspf1.ToString() + IndexStr : TestItemName.BRspf1.ToString() + IndexStr + FixString;
            string BRspf2 = WorkType == DATAStation.RightStage ? TestItemName.BRspf2.ToString() + IndexStr : TestItemName.BRspf2.ToString() + IndexStr + FixString;
            string BRspf3 = WorkType == DATAStation.RightStage ? TestItemName.BRspf3.ToString() + IndexStr : TestItemName.BRspf3.ToString() + IndexStr + FixString;
            string BRspf4 = WorkType == DATAStation.RightStage ? TestItemName.BRspf4.ToString() + IndexStr : TestItemName.BRspf4.ToString() + IndexStr + FixString;
            //string Pffb1 = WorkType == DATAStation.RightStage ? TestItemName.Pffb1.ToString() + IndexStr : TestItemName.Pffb1.ToString() + IndexStr + FixString;
            //string Pffb2 = WorkType == DATAStation.RightStage ? TestItemName.Pffb2.ToString() + IndexStr : TestItemName.Pffb2.ToString() + IndexStr + FixString;
            //string Pffb3 = WorkType == DATAStation.RightStage ? TestItemName.Pffb3.ToString() + IndexStr : TestItemName.Pffb3.ToString() + IndexStr + FixString;

            try
            {
                CalculationItem[BPf1] = -9999;
                CalculationItem[BPf2] = -9999;
                CalculationItem[BPf3] = -9999;
                CalculationItem[BPf4] = -9999;


                CalculationItem[BRspf1] = -9999;
                CalculationItem[BRspf2] = -9999;
                CalculationItem[BRspf3] = -9999;
                CalculationItem[BRspf4] = -9999;
            }
            catch
            { }

            try
            {
                //CalculationItem[Pffb1] = -9999;
                //CalculationItem[Pffb2] = -9999;
                //CalculationItem[Pffb3] = -9999;
            }
            catch
            { }
            try
            {
                CalculationItem[Vf1] = -9999;
                CalculationItem[Vf2] = -9999;
                CalculationItem[Vf3] = -9999;
                CalculationItem[Vf4] = -9999;

                CalculationItem[Pf1] = -9999;
                CalculationItem[Pf2] = -9999;
                CalculationItem[Pf3] = -9999;
                CalculationItem[Pf4] = -9999;

                CalculationItem[Sef1] = -9999;
                CalculationItem[Sef2] = -9999;
                CalculationItem[Sef3] = -9999;
                CalculationItem[Sef4] = -9999;

                CalculationItem[Rdf1] = -9999;
                CalculationItem[Rdf2] = -9999;
                CalculationItem[Rdf3] = -9999;
                CalculationItem[Rdf4] = -9999;

                double Ith1 = 0;
                double Ith2 = 0;
                double Ith3 = 0;
                double Ith4 = 0;
                try
                {
                    Ith1 = CalNewCorrIth(IndexStr);
                }
                catch
                { }
                try
                {
                    Ith2 = CalNewCorrIth(IndexStr);
                }
                catch
                { }
                try
                {
                    Ith3 = CalNewCorrIth(IndexStr);
                }
                catch
                { }
                try
                {
                    Ith4 = CalNewCorrIth(IndexStr);
                }
                catch
                { }
                double FP1 = 0;
                double FP2 = 0;
                double FP3 = 0;
                double FP4 = 0;
                try
                {
                    FP1 = Convert.ToDouble(CalculationCodition[Pf1][0]) + Ith1 * Convert.ToDouble(CalculationCodition[Pf1][2]);
                }
                catch
                { }
                try
                {
                    FP2 = Convert.ToDouble(CalculationCodition[Pf2][0]) + Ith2 * Convert.ToDouble(CalculationCodition[Pf2][2]);
                }
                catch
                { }
                try
                {
                    FP3 = Convert.ToDouble(CalculationCodition[Pf3][0]) + Ith3 * Convert.ToDouble(CalculationCodition[Pf3][2]);
                }
                catch
                { }
                try
                {
                    FP4 = Convert.ToDouble(CalculationCodition[Pf4][0]) + Ith4 * Convert.ToDouble(CalculationCodition[Pf4][2]);
                }
                catch
                { }
                //for (int i = 0; i < CurrentData.Count; i++)
                //{
                //    if (CurrentData[i] >= FP1)
                //    {
                //        FP1 = CurrentData[i];
                //        break;
                //    }
                //}

                //for (int i = 0; i < CurrentData.Count; i++)
                //{
                //    if (CurrentData[i] >= FP2)
                //    {
                //        FP2 = CurrentData[i];
                //        break;
                //    }
                //}

                //for (int i = 0; i < CurrentData.Count; i++)
                //{
                //    if (CurrentData[i] >= FP3)
                //    {
                //        FP3 = CurrentData[i];
                //        break;
                //    }
                //}
                //for (int i = 0; i < CurrentData.Count; i++)
                //{
                //    if (CurrentData[i] >= FP4)
                //    {
                //        FP4 = CurrentData[i];
                //        break;
                //    }
                //}
                CalculationItem[Vf1] = LinearInterpolationX(CurrentData, VoltageData, FP1);//VoltageData[CurrentData.IndexOf(FP1)];
                CalculationItem[Pf1] = LinearInterpolationX(CurrentData, PowerData, FP1);// PowerData[CurrentData.IndexOf(FP1)];
                CalculationItem[Sef1] = LinearInterpolationX(CurrentData, SeList, FP1);//SeList[CurrentData.IndexOf(FP1)];
                CalculationItem[Rdf1] = LinearInterpolationX(CurrentData, RdList, FP1);//RdList[CurrentData.IndexOf(FP1)];
                CalculationItem[BPf1] = LinearInterpolationX(CurrentData, RearPowerData, FP1);// RearPowerData[CurrentData.IndexOf(FP1)];
                double result = LinearInterpolationX(CurrentData, RearPowerData, FP1) / (LinearInterpolationX(CurrentData, PowerData, FP1) / 1000);
                if (double.IsNaN(result) || double.IsInfinity(result))
                {
                    result = 0;
                }
                CalculationItem[BRspf1] = result;//;// RearPowerData[CurrentData.IndexOf(FP1)]/ (PowerData[CurrentData.IndexOf(FP1)]/1000);

                CalculationItem[Vf2] = LinearInterpolationX(CurrentData, VoltageData, FP2);//VoltageData[CurrentData.IndexOf(FP1)];
                CalculationItem[Pf2] = LinearInterpolationX(CurrentData, PowerData, FP2);// PowerData[CurrentData.IndexOf(FP1)];
                CalculationItem[Sef2] = LinearInterpolationX(CurrentData, SeList, FP2);//SeList[CurrentData.IndexOf(FP1)];
                CalculationItem[Rdf2] = LinearInterpolationX(CurrentData, RdList, FP2);//RdList[CurrentData.IndexOf(FP1)];
                CalculationItem[BPf2] = LinearInterpolationX(CurrentData, RearPowerData, FP2);// RearPowerData[CurrentData.IndexOf(FP1)];
                result = LinearInterpolationX(CurrentData, RearPowerData, FP2) / (LinearInterpolationX(CurrentData, PowerData, FP2) / 1000);
                if (double.IsNaN(result) || double.IsInfinity(result))
                {
                    result = 0;
                }
                CalculationItem[BRspf2] = result;//;// RearPowerData[CurrentData.IndexOf(FP1)]/ (PowerData[CurrentData.IndexOf(FP1)]/1000);


                //CalculationItem[Vf2] = VoltageData[CurrentData.IndexOf(FP2)];
                //CalculationItem[Pf2] = PowerData[CurrentData.IndexOf(FP2)];
                //CalculationItem[Sef2] = SeList[CurrentData.IndexOf(FP2)];
                //CalculationItem[Rdf2] = RdList[CurrentData.IndexOf(FP2)];
                //CalculationItem[BPf2] = RearPowerData[CurrentData.IndexOf(FP2)];
                //CalculationItem[BRspf2] = RearPowerData[CurrentData.IndexOf(FP2)] / (PowerData[CurrentData.IndexOf(FP2)]/1000);

                CalculationItem[Vf3] = LinearInterpolationX(CurrentData, VoltageData, FP3);//VoltageData[CurrentData.IndexOf(FP1)];
                CalculationItem[Pf3] = LinearInterpolationX(CurrentData, PowerData, FP3);// PowerData[CurrentData.IndexOf(FP1)];
                CalculationItem[Sef3] = LinearInterpolationX(CurrentData, SeList, FP3);//SeList[CurrentData.IndexOf(FP1)];
                CalculationItem[Rdf3] = LinearInterpolationX(CurrentData, RdList, FP3);//RdList[CurrentData.IndexOf(FP1)];
                CalculationItem[BPf3] = LinearInterpolationX(CurrentData, RearPowerData, FP3);// RearPowerData[CurrentData.IndexOf(FP1)];
                result = LinearInterpolationX(CurrentData, RearPowerData, FP3) / (LinearInterpolationX(CurrentData, PowerData, FP3) / 1000);
                if (double.IsNaN(result) || double.IsInfinity(result))
                {
                    result = 0;
                }
                CalculationItem[BRspf3] =result;//;// RearPowerData[CurrentData.IndexOf(FP1)]/ (PowerData[CurrentData.IndexOf(FP1)]/1000);

                //CalculationItem[Vf3] = VoltageData[CurrentData.IndexOf(FP3)];
                //CalculationItem[Pf3] = PowerData[CurrentData.IndexOf(FP3)];
                //CalculationItem[Sef3] = SeList[CurrentData.IndexOf(FP3)];
                //CalculationItem[Rdf3] = RdList[CurrentData.IndexOf(FP3)];
                //CalculationItem[BPf3] = RearPowerData[CurrentData.IndexOf(FP3)];
                //CalculationItem[BRspf3] = RearPowerData[CurrentData.IndexOf(FP3)] / (PowerData[CurrentData.IndexOf(FP3)]/1000);


                CalculationItem[Vf4] = LinearInterpolationX(CurrentData, VoltageData, FP4);//VoltageData[CurrentData.IndexOf(FP1)];
                CalculationItem[Pf4] = LinearInterpolationX(CurrentData, PowerData, FP4);// PowerData[CurrentData.IndexOf(FP1)];
                CalculationItem[Sef4] = LinearInterpolationX(CurrentData, SeList, FP4);//SeList[CurrentData.IndexOf(FP1)];
                CalculationItem[Rdf4] = LinearInterpolationX(CurrentData, RdList, FP4);//RdList[CurrentData.IndexOf(FP1)];
                CalculationItem[BPf4] = LinearInterpolationX(CurrentData, RearPowerData, FP4);// RearPowerData[CurrentData.IndexOf(FP1)];
                result = LinearInterpolationX(CurrentData, RearPowerData, FP4) / (LinearInterpolationX(CurrentData, PowerData, FP4) / 1000);
                if (double.IsNaN(result) || double.IsInfinity(result))
                {
                    result = 0;
                }
                CalculationItem[BRspf4] = result;//;// RearPowerData[CurrentData.IndexOf(FP1)]/ (PowerData[CurrentData.IndexOf(FP1)]/1000);

                //CalculationItem[Vf4] = VoltageData[CurrentData.IndexOf(FP4)];
                //CalculationItem[Pf4] = PowerData[CurrentData.IndexOf(FP4)];
                //CalculationItem[Sef4] = SeList[CurrentData.IndexOf(FP4)];
                //CalculationItem[Rdf4] = RdList[CurrentData.IndexOf(FP4)];
                //CalculationItem[BPf4] = RearPowerData[CurrentData.IndexOf(FP4)];
                //CalculationItem[BRspf4] = RearPowerData[CurrentData.IndexOf(FP4)] /( PowerData[CurrentData.IndexOf(FP4)]/1000);

                CalculationItem[Vf1] = TestItemCorrelation(Vf1, CalculationItem[Vf1]);
                CalculationItem[Pf1] = TestItemCorrelation(Pf1, CalculationItem[Pf1]);
                CalculationItem[Sef1] = TestItemCorrelation(Sef1, CalculationItem[Sef1]);
                CalculationItem[Rdf1] = TestItemCorrelation(Rdf1, CalculationItem[Rdf1]);
                CalculationItem[BPf1] = TestItemCorrelation(BPf1, CalculationItem[BPf1]);
               
                //CalculationItem[Pffb1] = TestItemCorrelation(Pffb1, CalNewCorrValue(IndexStr, Pf1) / CalNewCorrValue(IndexStr, BPf1));


                CalculationItem[Vf2] = TestItemCorrelation(Vf2, CalculationItem[Vf2]);
                CalculationItem[Pf2] = TestItemCorrelation(Pf2, CalculationItem[Pf2]);
                CalculationItem[Sef2] = TestItemCorrelation(Sef2, CalculationItem[Sef2]);
                CalculationItem[Rdf2] = TestItemCorrelation(Rdf2, CalculationItem[Rdf2]);
                CalculationItem[BPf2] = TestItemCorrelation(BPf2, CalculationItem[BPf2]);
                //CalculationItem[Pffb2] = TestItemCorrelation(Pffb2, CalNewCorrValue(IndexStr, Pf2) / CalNewCorrValue(IndexStr, BPf2));

                CalculationItem[Vf3] = TestItemCorrelation(Vf3, CalculationItem[Vf3]);
                CalculationItem[Pf3] = TestItemCorrelation(Pf3, CalculationItem[Pf3]);
                CalculationItem[Sef3] = TestItemCorrelation(Sef3, CalculationItem[Sef3]);
                CalculationItem[Rdf3] = TestItemCorrelation(Rdf3, CalculationItem[Rdf3]);
                CalculationItem[BPf3] = TestItemCorrelation(BPf3, CalculationItem[BPf3]);
                //CalculationItem[Pffb3] = TestItemCorrelation(Pffb3, CalNewCorrValue(IndexStr, Pf3) / CalNewCorrValue(IndexStr, BPf3));

                CalculationItem[Vf4] = TestItemCorrelation(Vf4, CalculationItem[Vf4]);
                CalculationItem[Pf4] = TestItemCorrelation(Pf4, CalculationItem[Pf4]);
                CalculationItem[Sef4] = TestItemCorrelation(Sef4, CalculationItem[Sef4]);
                CalculationItem[Rdf4] = TestItemCorrelation(Rdf4, CalculationItem[Rdf4]);
                CalculationItem[BPf4] = TestItemCorrelation(BPf4, CalculationItem[BPf4]);


                if (CalculationItem[Vf1] < 0)
                    CalculationItem[Vf1] = 0;
                if (CalculationItem[Pf1] < 0)
                    CalculationItem[Pf1] = 0;
                if (CalculationItem[Sef1] < 0)
                    CalculationItem[Sef1] = 0;

                if (CalculationItem[Vf2] < 0)
                    CalculationItem[Vf2] = 0;
                if (CalculationItem[Pf2] < 0)
                    CalculationItem[Pf2] = 0;
                if (CalculationItem[Sef2] < 0)
                    CalculationItem[Sef2] = 0;
                if (CalculationItem[Vf3] < 0)
                    CalculationItem[Vf3] = 0;
                if (CalculationItem[Pf3] < 0)
                    CalculationItem[Pf3] = 0;
                if (CalculationItem[Sef3] < 0)
                    CalculationItem[Sef3] = 0;

                if (CalculationItem[Rdf1] < 0)
                    CalculationItem[Rdf1] = 0;
                if (CalculationItem[Rdf2] < 0)
                    CalculationItem[Rdf2] = 0;
                if (CalculationItem[Rdf3] < 0)
                    CalculationItem[Rdf3] = 0;

                if (CalculationItem[Rdf4] < 0)
                    CalculationItem[Rdf4] = 0;




                GlobalTool.UpdateReslutToView(WorkType, Vf1, CalculationItem[Vf1].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Pf1, CalculationItem[Pf1].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Sef1, CalculationItem[Sef1].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Rdf1, CalculationItem[Rdf1].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, BPf1, CalculationItem[BPf1].ToString("0.000"));
                // GlobalTool.UpdateReslutToView(WorkType, Pffb1, CalculationItem[Pffb1].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, BRspf1, CalculationItem[BRspf1].ToString("0.000"));


                GlobalTool.UpdateReslutToView(WorkType, Vf2, CalculationItem[Vf2].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Pf2, CalculationItem[Pf2].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Sef2, CalculationItem[Sef2].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Rdf2, CalculationItem[Rdf2].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, BPf2, CalculationItem[BPf2].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, BRspf2, CalculationItem[BRspf2].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Pffb2, CalculationItem[Pffb2].ToString("0.000"));


                GlobalTool.UpdateReslutToView(WorkType, Vf3, CalculationItem[Vf3].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Pf3, CalculationItem[Pf3].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Sef3, CalculationItem[Sef3].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Rdf3, CalculationItem[Rdf3].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, BPf3, CalculationItem[BPf3].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, BRspf3, CalculationItem[BRspf3].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Pffb3, CalculationItem[Pffb3].ToString("0.000"));


                GlobalTool.UpdateReslutToView(WorkType, Vf4, CalculationItem[Vf4].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Pf4, CalculationItem[Pf4].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Sef4, CalculationItem[Sef4].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Rdf4, CalculationItem[Rdf4].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, BPf4, CalculationItem[BPf4].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, BRspf4, CalculationItem[BRspf4].ToString("0.000"));






            }
            catch (Exception exp)
            {
                //.LogInfor(exp.ToString(), Color.Red);

            }

        }
        private void VfxPfxSefx(string IndexStr)
        {
            string Vfx1 = WorkType == DATAStation.RightStage ? TestItemName.Vx1.ToString() + IndexStr : TestItemName.Vx1.ToString() + IndexStr + FixString;
            string Vfx2 = WorkType == DATAStation.RightStage ? TestItemName.Vx2.ToString() + IndexStr : TestItemName.Vx2.ToString() + IndexStr + FixString;
            string Vfx3 = WorkType == DATAStation.RightStage ? TestItemName.Vx3.ToString() + IndexStr : TestItemName.Vx3.ToString() + IndexStr + FixString;

            string Pfx1 = WorkType == DATAStation.RightStage ? TestItemName.Px1.ToString() + IndexStr : TestItemName.Px1.ToString() + IndexStr + FixString;
            string Pfx2 = WorkType == DATAStation.RightStage ? TestItemName.Px2.ToString() + IndexStr : TestItemName.Px2.ToString() + IndexStr + FixString;
            string Pfx3 = WorkType == DATAStation.RightStage ? TestItemName.Px3.ToString() + IndexStr : TestItemName.Px3.ToString() + IndexStr + FixString;

            string Sefx1 = WorkType == DATAStation.RightStage ? TestItemName.SEx1.ToString() + IndexStr : TestItemName.SEx1.ToString() + IndexStr + FixString;
            string Sefx2 = WorkType == DATAStation.RightStage ? TestItemName.SEx2.ToString() + IndexStr : TestItemName.SEx2.ToString() + IndexStr + FixString;
            string Sefx3 = WorkType == DATAStation.RightStage ? TestItemName.SEx3.ToString() + IndexStr : TestItemName.SEx3.ToString() + IndexStr + FixString;


            string Rdx1 = WorkType == DATAStation.RightStage ? TestItemName.Rdx1.ToString() + IndexStr : TestItemName.Rdx1.ToString() + IndexStr + FixString;
            string Rdx2 = WorkType == DATAStation.RightStage ? TestItemName.Rdx2.ToString() + IndexStr : TestItemName.Rdx2.ToString() + IndexStr + FixString;
            string Rdx3 = WorkType == DATAStation.RightStage ? TestItemName.Rdx3.ToString() + IndexStr : TestItemName.Rdx3.ToString() + IndexStr + FixString;

            try
            {
                int K1 = 1;
                int K2 = 1;
                int K3 = 1;


                double Ith1 = 1;
                double Ith2 = 1;
                double Ith3 = 1;


                try
                {
                    K1 = Convert.ToInt16(CalculationCodition[Pfx1][2]);

                }
                catch
                { }
                try
                {
                    K2 = Convert.ToInt16(CalculationCodition[Pfx2][2]);

                }
                catch
                { }
                try
                { K3 = Convert.ToInt16(CalculationCodition[Pfx3][2]); }
                catch
                { }
                try
                {
                    Ith1 = CalNewCorrIth(IndexStr);
                }
                catch
                { Ith1 = CalculationItem[WorkType == DATAStation.RightStage ? TestItemName.Ith2P.ToString() + IndexStr : TestItemName.Ith2P.ToString() + IndexStr + FixString]; }
                try
                {
                    Ith2 = CalNewCorrIth(IndexStr);
                }
                catch
                { Ith2 = CalculationItem[WorkType == DATAStation.RightStage ? TestItemName.Ith2P.ToString() + IndexStr : TestItemName.Ith2P.ToString() + IndexStr + FixString]; }
                try
                {
                    Ith3 = CalNewCorrIth(IndexStr);
                }
                catch
                { Ith3 = CalculationItem[WorkType == DATAStation.RightStage ? TestItemName.Ith2P.ToString() + IndexStr : TestItemName.Ith2P.ToString() + IndexStr + FixString]; }
                double FP1 = 0;
                double FP2 = 0;
                double FP3 = 0;
                try
                {
                    FP1 = Convert.ToDouble(CalculationCodition[Pfx1][0]) + Ith1 * K1;
                }
                catch
                { }
                try
                {
                    FP2 = Convert.ToDouble(CalculationCodition[Pfx2][0]) + Ith2 * K2;
                }
                catch
                { }
                try
                {
                    FP3 = Convert.ToDouble(CalculationCodition[Pfx3][0]) + Ith3 * K3;
                }
                catch
                { }


                CalculationItem[Vfx1] = -9999;
                CalculationItem[Vfx2] = -9999;
                CalculationItem[Vfx3] = -9999;


                CalculationItem[Pfx1] = -9999;
                CalculationItem[Pfx2] = -9999;
                CalculationItem[Pfx3] = -9999;

                CalculationItem[Sefx1] = -9999;
                CalculationItem[Sefx2] = -9999;
                CalculationItem[Sefx3] = -9999;


                CalculationItem[Rdx1] = -9999;
                CalculationItem[Rdx2] = -9999;
                CalculationItem[Rdx3] = -9999;

                //for (int i = 0; i < CurrentData.Count; i++)
                //{
                //    if (CurrentData[i] >= FP1)
                //    {
                //        CalculationItem[Vfx1] = VoltageData[i];
                //        CalculationItem[Pfx1] = PowerData[i];
                //        CalculationItem[Sefx1] = SeList[i];
                //        CalculationItem[Rdx1] = RdList[i];
                //        break;
                //    }
                //}

                CalculationItem[Vfx1] = LinearInterpolationX(CurrentData, VoltageData, FP1);
                CalculationItem[Pfx1] = LinearInterpolationX(CurrentData, PowerData, FP1);
                CalculationItem[Sefx1] = LinearInterpolationX(CurrentData, SeList, FP1);
                CalculationItem[Rdx1] = LinearInterpolationX(CurrentData, RdList, FP1);




                //for (int i = 0; i < CurrentData.Count; i++)
                //{
                //    if (CurrentData[i] >= FP2)
                //    {
                //        CalculationItem[Vfx2] = VoltageData[i];
                //        CalculationItem[Pfx2] = PowerData[i];
                //        CalculationItem[Sefx2] = SeList[i];
                //        CalculationItem[Rdx2] = RdList[i];
                //        break;
                //    }
                //}


                CalculationItem[Vfx2] = LinearInterpolationX(CurrentData, VoltageData, FP2);
                CalculationItem[Pfx2] = LinearInterpolationX(CurrentData, PowerData, FP2);
                CalculationItem[Sefx2] = LinearInterpolationX(CurrentData, SeList, FP2);
                CalculationItem[Rdx2] = LinearInterpolationX(CurrentData, RdList, FP2);

                //for (int i = 0; i < CurrentData.Count; i++)
                //{
                //    if (CurrentData[i] >= FP3)
                //    {
                //        CalculationItem[Vfx3] = VoltageData[i];
                //        CalculationItem[Pfx3] = PowerData[i];
                //        CalculationItem[Sefx3] = SeList[i];
                //        CalculationItem[Rdx3] = RdList[i];
                //        break;
                //    }
                //}
                CalculationItem[Vfx3] = LinearInterpolationX(CurrentData, VoltageData, FP3);
                CalculationItem[Pfx3] = LinearInterpolationX(CurrentData, PowerData, FP3);
                CalculationItem[Sefx3] = LinearInterpolationX(CurrentData, SeList, FP3);
                CalculationItem[Rdx3] = LinearInterpolationX(CurrentData, RdList, FP3);

                CalculationItem[Vfx1] = TestItemCorrelation(Vfx1, CalculationItem[Vfx1]);
                CalculationItem[Pfx1] = TestItemCorrelation(Pfx1, CalculationItem[Pfx1]);
                CalculationItem[Sefx1] = TestItemCorrelation(Sefx1, CalculationItem[Sefx1]);
                if (CalculationItem[Vfx1] < 0)
                    CalculationItem[Vfx1] = 0;
                if (CalculationItem[Pfx1] < 0)
                    CalculationItem[Pfx1] = 0;
                if (CalculationItem[Sefx1] < 0)
                    CalculationItem[Sefx1] = 0;
                GlobalTool.UpdateReslutToView(WorkType, Vfx1, CalculationItem[Vfx1].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Pfx1, CalculationItem[Pfx1].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Sefx1, CalculationItem[Sefx1].ToString("0.000"));


                CalculationItem[Vfx2] = TestItemCorrelation(Vfx2, CalculationItem[Vfx2]);
                CalculationItem[Pfx2] = TestItemCorrelation(Pfx1, CalculationItem[Pfx2]);
                CalculationItem[Sefx2] = TestItemCorrelation(Sefx2, CalculationItem[Sefx2]);
                if (CalculationItem[Vfx2] < 0)
                    CalculationItem[Vfx2] = 0;
                if (CalculationItem[Pfx2] < 0)
                    CalculationItem[Pfx2] = 0;
                if (CalculationItem[Sefx2] < 0)
                    CalculationItem[Sefx2] = 0;
                GlobalTool.UpdateReslutToView(WorkType, Vfx2, CalculationItem[Vfx2].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Pfx2, CalculationItem[Pfx2].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Sefx2, CalculationItem[Sefx2].ToString("0.000"));


                CalculationItem[Vfx3] = TestItemCorrelation(Vfx3, CalculationItem[Vfx3]);
                CalculationItem[Pfx3] = TestItemCorrelation(Pfx3, CalculationItem[Pfx3]);
                CalculationItem[Sefx3] = TestItemCorrelation(Sefx3, CalculationItem[Sefx3]);
                if (CalculationItem[Vfx3] < 0)
                    CalculationItem[Vfx3] = 0;
                if (CalculationItem[Pfx3] < 0)
                    CalculationItem[Pfx3] = 0;
                if (CalculationItem[Sefx3] < 0)
                    CalculationItem[Sefx3] = 0;
                GlobalTool.UpdateReslutToView(WorkType, Vfx3, CalculationItem[Vfx3].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Pfx3, CalculationItem[Pfx3].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Sefx3, CalculationItem[Sefx3].ToString("0.000"));


                CalculationItem[Rdx1] = TestItemCorrelation(Rdx1, CalculationItem[Rdx1]);
                CalculationItem[Rdx2] = TestItemCorrelation(Rdx2, CalculationItem[Rdx2]);
                CalculationItem[Rdx3] = TestItemCorrelation(Rdx3, CalculationItem[Rdx3]);
                if (CalculationItem[Rdx1] < 0)
                    CalculationItem[Rdx1] = 0;
                if (CalculationItem[Rdx2] < 0)
                    CalculationItem[Rdx2] = 0;
                if (CalculationItem[Rdx3] < 0)
                    CalculationItem[Rdx3] = 0;
                GlobalTool.UpdateReslutToView(WorkType, Rdx1, CalculationItem[Rdx1].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Rdx2, CalculationItem[Rdx2].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Rdx3, CalculationItem[Rdx3].ToString("0.000"));
            }
            catch (Exception exp)
            {
                //.LogInfor(exp.ToString(), Color.Red);

            }

        }
        private void PmaxIsatImax(string IndexStr)
        {
            try
            {
                string Pmax1 = WorkType == DATAStation.RightStage ? TestItemName.Pmax.ToString() + IndexStr : TestItemName.Pmax.ToString() + IndexStr + FixString;
                string Isat1 = WorkType == DATAStation.RightStage ? TestItemName.Isat.ToString() + IndexStr : TestItemName.Isat.ToString() + IndexStr + FixString;
                string Imax1 = WorkType == DATAStation.RightStage ? TestItemName.Imax.ToString() + IndexStr : TestItemName.Imax.ToString() + IndexStr + FixString;
                CalculationItem[Pmax1] = -9999;
                CalculationItem[Isat1] = -9999;
                CalculationItem[Imax1] = -9999;

                CalculationItem[Pmax1] = PowerData.Max();
                CalculationItem[Isat1] = CurrentData[PowerData.IndexOf(PowerData.Max())];
                CalculationItem[Imax1] = CurrentData.Max();


                CalculationItem[Pmax1] = TestItemCorrelation(Pmax1, CalculationItem[Pmax1]);
                CalculationItem[Isat1] = TestItemCorrelation(Isat1, CalculationItem[Isat1]);
                CalculationItem[Imax1] = TestItemCorrelation(Imax1, CalculationItem[Imax1]);
                GlobalTool.UpdateReslutToView(WorkType, Pmax1, CalculationItem[Pmax1].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Isat1, CalculationItem[Isat1].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Imax1, CalculationItem[Imax1].ToString("0.000"));
            }
            catch (Exception exp)
            {
                //.LogInfor(exp.ToString(), Color.Red);

            }
        }
        private void SE1SE2SE3(string IndexStr)
        {
            try
            {
                //  string LiPo2 = WorkType == DATAStation.RightStage ? TestItemName.LiPo2.ToString() + IndexStr : TestItemName.LiPo2.ToString() + IndexStr + FixString;
                string SE1 = WorkType == DATAStation.RightStage ? TestItemName.SE1.ToString() + IndexStr : TestItemName.SE1.ToString() + IndexStr + FixString;
                string SE2 = WorkType == DATAStation.RightStage ? TestItemName.SE2.ToString() + IndexStr : TestItemName.SE2.ToString() + IndexStr + FixString;
                string SE3 = WorkType == DATAStation.RightStage ? TestItemName.SE3.ToString() + IndexStr : TestItemName.SE3.ToString() + IndexStr + FixString;

                double FP1 = 0;
                double FP2 = 0;
                double FP3 = 0;

                double FP12 = 0;
                double FP22 = 0;
                double FP32 = 0;

                try
                {
                    FP1 = Convert.ToDouble(CalculationCodition[SE1][0]);
                }
                catch
                { }
                try
                {
                    FP2 = Convert.ToDouble(CalculationCodition[SE2][0]);
                }
                catch
                { }
                try
                {
                    FP3 = Convert.ToDouble(CalculationCodition[SE3][0]);
                }
                catch
                { }
                try
                {
                    FP12 = Convert.ToDouble(CalculationCodition[SE1][1]);
                }
                catch
                { }
                try
                {
                    FP22 = Convert.ToDouble(CalculationCodition[SE2][1]);
                }
                catch
                { }
                try

                {
                    FP32 = Convert.ToDouble(CalculationCodition[SE3][1]);
                }
                catch
                { }
                double if1 = 0;
                double if2 = 0;

                string CalMode1 = "2Point";
                string CalMode2 = "2Point";
                string CalMode3 = "2Point";
                try
                {
                    CalMode1 = CalculationCodition[SE1][3];
                    CalMode2 = CalculationCodition[SE2][3];
                    CalMode3 = CalculationCodition[SE3][3];

                }
                catch
                { }

                string Ith = WorkType == DATAStation.RightStage ? TestItemName.Ith2P.ToString() : TestItemName.Ith2P.ToString() + FixString;
                try
                {
                    double ith1 = 0;
                    double ith2 = 0;
                    string ithModel = CalculationCodition[SE1][4];
                    if (ithModel.ToLower() == "ith1")
                    {
                        ith1 = CalNewCorrIth(IndexStr);
                    }
                    if (ithModel.ToLower() == "ith2")
                    {
                        ith1 = CalNewCorrIth(IndexStr);
                        ith2 = CalNewCorrIth(IndexStr);
                    }

                    FP1 += ith1;
                    FP12 += ith2;
                }
                catch { }

                try
                {
                    double ith1 = 0;
                    double ith2 = 0;
                    string ithModel = CalculationCodition[SE2][4];
                    if (ithModel.ToLower() == "ith1")
                    {
                        ith1 = CalNewCorrIth(IndexStr);
                    }
                    if (ithModel.ToLower() == "ith2")
                    {
                        ith1 = CalNewCorrIth(IndexStr);
                        ith2 = CalNewCorrIth(IndexStr);
                    }

                    FP2 += ith1;
                    FP22 += ith2;
                }
                catch { }

                try
                {
                    double ith1 = 0;
                    double ith2 = 0;
                    string ithModel = CalculationCodition[SE3][4];
                    if (ithModel.ToLower() == "ith1")
                    {
                        ith1 = CalNewCorrIth(IndexStr);
                    }
                    if (ithModel.ToLower() == "ith2")
                    {
                        ith1 = CalNewCorrIth(IndexStr);
                        ith2 = CalNewCorrIth(IndexStr);
                    }

                    FP3 += ith1;
                    FP32 += ith2;
                }
                catch { }


                if (CalMode1 == "2Point" || CalMode1 == "")
                {
                    if (CalculationCodition[SE1][2] == "If")
                    {
                        for (int i = 0; i < CurrentData.Count; i++)
                        {
                            if (CurrentData[i] >= FP1)
                            {
                                if1 = CurrentData[i];
                                FP1 = PowerData[i];
                                break;
                            }
                        }

                        for (int i = 0; i < CurrentData.Count; i++)
                        {
                            if (CurrentData[i] >= FP12)
                            {
                                if2 = CurrentData[i];
                                FP12 = PowerData[i];
                                break;
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < PowerData.Count; i++)
                        {
                            if (PowerData[i] >= FP1)
                            {
                                if1 = CurrentData[i];
                                FP1 = PowerData[i];
                                break;
                            }
                        }

                        for (int i = 0; i < PowerData.Count; i++)
                        {
                            if (PowerData[i] >= FP12)
                            {
                                if2 = CurrentData[i];
                                FP12 = PowerData[i];
                                break;
                            }
                        }
                    }

                    CalculationItem[SE1] = -9999;
                    CalculationItem[SE1] = (FP1 - FP12) / (if1 - if2);
                    if (double.IsNaN(CalculationItem[SE1]))
                        CalculationItem[SE1] = 9;
                    if (CalculationItem[SE1] < 0)
                        CalculationItem[SE1] = 0;
                    CalculationItem[SE1] = TestItemCorrelation(SE1, CalculationItem[SE1]);
                    GlobalTool.UpdateReslutToView(WorkType, SE1, CalculationItem[SE1].ToString("0.000"));
                }
                else
                {
                    List<double> cur = new List<double>();
                    List<double> p = new List<double>();

                    if (CalculationCodition[SE1][2] == "If")
                    {
                        for (int i = 0; i < CurrentData.Count; i++)
                        {
                            if (CurrentData[i] >= FP1 && CurrentData[i] <= FP12)
                            {
                                cur.Add(CurrentData[i]);
                                p.Add(PowerData[i]);
                            }
                            if (CurrentData[i] > FP12) break;
                        }
                    }
                    else
                    {
                        for (int i = 0; i < PowerData.Count; i++)
                        {
                            if (PowerData[i] >= FP1 && PowerData[i] <= FP12)
                            {
                                cur.Add(CurrentData[i]);
                                p.Add(PowerData[i]);
                            }
                            if (PowerData[i] > FP12) break;
                        }
                    }

                    CalculationItem[SE1] = -9999;
                    if (cur.Count >= 2)
                        CalculationItem[SE1] = SimpleRegression.Fit(cur.ToArray(), p.ToArray()).Item2;
                    if (double.IsNaN(CalculationItem[SE1]))
                        CalculationItem[SE1] = 9;
                    CalculationItem[SE1] = TestItemCorrelation(SE1, CalculationItem[SE1]);
                    if (CalculationItem[SE1] < 0)
                        CalculationItem[SE1] = 0;
                    GlobalTool.UpdateReslutToView(WorkType, SE1, CalculationItem[SE1].ToString("0.000"));
                }
                if1 = 0;
                if2 = 0;
                if (CalMode2 == "2Point" || CalMode2 == "")
                {
                    if (CalculationCodition[SE2][2] == "If")
                    {
                        for (int i = 0; i < CurrentData.Count; i++)
                        {
                            if (CurrentData[i] >= FP2)
                            {
                                if1 = CurrentData[i];
                                FP2 = PowerData[i];
                                break;
                            }
                        }

                        for (int i = 0; i < CurrentData.Count; i++)
                        {
                            if (CurrentData[i] >= FP22)
                            {
                                if2 = CurrentData[i];
                                FP22 = PowerData[i];
                                break;
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < PowerData.Count; i++)
                        {
                            if (PowerData[i] >= FP2)
                            {
                                if1 = CurrentData[i];
                                FP2 = PowerData[i];
                                break;
                            }
                        }

                        for (int i = 0; i < PowerData.Count; i++)
                        {
                            if (PowerData[i] >= FP22)
                            {
                                if2 = CurrentData[i];
                                FP22 = PowerData[i];
                                break;
                            }
                        }
                    }

                    CalculationItem[SE2] = -9999;
                    CalculationItem[SE2] = (FP2 - FP22) / (if1 - if2);
                    if (double.IsNaN(CalculationItem[SE2]))
                        CalculationItem[SE2] = 9;
                    CalculationItem[SE2] = TestItemCorrelation(SE2, CalculationItem[SE2]);
                    if (CalculationItem[SE2] < 0)
                        CalculationItem[SE2] = 0;
                    GlobalTool.UpdateReslutToView(WorkType, SE2, CalculationItem[SE2].ToString("0.000"));
                }
                else
                {
                    List<double> cur = new List<double>();
                    List<double> p = new List<double>();
                    if (CalculationCodition[SE2][2] == "If")
                    {
                        for (int i = 0; i < CurrentData.Count; i++)
                        {
                            if (CurrentData[i] >= FP2 && CurrentData[i] <= FP22)
                            {
                                cur.Add(CurrentData[i]);
                                p.Add(PowerData[i]);
                            }
                            if (CurrentData[i] > FP22) break;
                        }
                    }
                    else
                    {
                        for (int i = 0; i < PowerData.Count; i++)
                        {
                            if (PowerData[i] >= FP2 && PowerData[i] <= FP22)
                            {
                                cur.Add(CurrentData[i]);
                                p.Add(PowerData[i]);
                            }
                            if (PowerData[i] > FP22) break;
                        }
                    }

                    CalculationItem[SE2] = -9999;
                    if (cur.Count >= 2)
                        CalculationItem[SE2] = SimpleRegression.Fit(cur.ToArray(), p.ToArray()).Item2;
                    if (double.IsNaN(CalculationItem[SE2]))
                        CalculationItem[SE2] = 9;
                    CalculationItem[SE2] = TestItemCorrelation(SE2, CalculationItem[SE2]);
                    if (CalculationItem[SE2] < 0)
                        CalculationItem[SE2] = 0;
                    GlobalTool.UpdateReslutToView(WorkType, SE2, CalculationItem[SE2].ToString("0.000"));
                }

                if1 = 0;
                if2 = 0;
                if (CalMode3 == "2Point" || CalMode3 == "")
                {
                    if (CalculationCodition[SE3][2] == "If")
                    {
                        for (int i = 0; i < CurrentData.Count; i++)
                        {
                            if (CurrentData[i] >= FP3)
                            {
                                if1 = CurrentData[i];
                                FP3 = PowerData[i];
                                break;
                            }
                        }

                        for (int i = 0; i < CurrentData.Count; i++)
                        {
                            if (CurrentData[i] >= FP32)
                            {
                                if2 = CurrentData[i];
                                FP32 = PowerData[i];
                                break;
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < PowerData.Count; i++)
                        {
                            if (PowerData[i] >= FP3)
                            {
                                if1 = CurrentData[i];
                                FP3 = PowerData[i];
                                break;
                            }
                        }

                        for (int i = 0; i < PowerData.Count; i++)
                        {
                            if (PowerData[i] >= FP3)
                            {
                                if2 = CurrentData[i];
                                FP3 = PowerData[i];
                                break;
                            }
                        }
                    }

                    CalculationItem[SE3] = -9999;
                    CalculationItem[SE3] = (FP3 - FP32) / (if1 - if2);
                    if (double.IsNaN(CalculationItem[SE3]))
                        CalculationItem[SE3] = 9;
                    if (CalculationItem[SE3] < 0)
                        CalculationItem[SE3] = 0;
                    CalculationItem[SE3] = TestItemCorrelation(SE3, CalculationItem[SE3]);
                    GlobalTool.UpdateReslutToView(WorkType, SE3, CalculationItem[SE3].ToString("0.000"));
                }
                else
                {
                    List<double> cur = new List<double>();
                    List<double> p = new List<double>();
                    if (CalculationCodition[SE3][2] == "If")
                    {
                        for (int i = 0; i < CurrentData.Count; i++)
                        {
                            if (CurrentData[i] >= FP3 && CurrentData[i] <= FP32)
                            {
                                cur.Add(CurrentData[i]);
                                p.Add(PowerData[i]);
                            }
                            if (CurrentData[i] > FP32) break;
                        }
                    }
                    else
                    {
                        for (int i = 0; i < PowerData.Count; i++)
                        {
                            if (PowerData[i] >= FP3 && PowerData[i] <= FP32)
                            {
                                cur.Add(CurrentData[i]);
                                p.Add(PowerData[i]);
                            }
                            if (PowerData[i] > FP32) break;
                        }
                    }

                    CalculationItem[SE3] = -9999;
                    if (cur.Count >= 2)
                        CalculationItem[SE3] = SimpleRegression.Fit(cur.ToArray(), p.ToArray()).Item2;
                    if (double.IsNaN(CalculationItem[SE3]))
                        CalculationItem[SE3] = 9;
                    CalculationItem[SE3] = TestItemCorrelation(SE3, CalculationItem[SE2]);
                    if (CalculationItem[SE3] < 0)
                        CalculationItem[SE3] = 0;
                    GlobalTool.UpdateReslutToView(WorkType, SE3, CalculationItem[SE2].ToString("0.000"));
                }
                //   CalculationItem[LiPo2] = -9999;
                //  CalculationItem[LiPo2] = (CalculationItem[SE2] / CalculationItem[SE1]) * 100;
                // if (double.IsNaN(CalculationItem[LiPo2]))
                //    CalculationItem[LiPo2] = 9;
                //if (CalculationItem[LiPo2] < 0)
                //   CalculationItem[LiPo2] = 0;
                // CalculationItem[LiPo2] = TestItemCorrelation(LiPo2, CalculationItem[LiPo2]);
                // GlobalTool.UpdateReslutToView(WorkType, LiPo2, CalculationItem[LiPo2].ToString("0.000"));

            }
            catch (Exception exp)
            {
            }
        }
        private void SEMAX(string IndexStr)
        {
            //try
            //{
            //    string SeMax = WorkType == DATAStation.RightStage ? TestItemName.SE_max.ToString() + IndexStr : TestItemName.SE_max.ToString() + IndexStr + FixString;
            //    string ithstr = WorkType == DATAStation.RightStage ? TestItemName.Ith2P.ToString() + IndexStr : TestItemName.Ith2P.ToString() + IndexStr + FixString;
            //    double FP1 = Convert.ToDouble(CalculationCodition[SeMax][0]);
            //    double FP2 = Convert.ToDouble(CalculationCodition[SeMax][1]);
            //    List<double> se = new List<double>();
            //    for (int i = 0; i < CurrentData.Count; i++)
            //    {
            //        if (CurrentData[i] > CalculationItem[ithstr] + FP1 && CurrentData[i] < FP2)
            //        {
            //            se.Add(SeList[i]);
            //        }
            //    }

            //    try
            //    {
            //        CalculationItem[SeMax] = -9999;
            //        CalculationItem[SeMax] = se.Max();
            //        CalculationItem[SeMax] = TestItemCorrelation(SeMax, CalculationItem[SeMax]);
            //        GlobalTool.UpdateReslutToView(WorkType, SeMax, CalculationItem[SeMax].ToString("0.000"));
            //    }
            //    catch
            //    {
            //        CalculationItem[SeMax] = 0;
            //        CalculationItem[SeMax] = TestItemCorrelation(SeMax, CalculationItem[SeMax]);
            //        GlobalTool.UpdateReslutToView(WorkType, SeMax, CalculationItem[SeMax].ToString("0.000"));
            //    }

            //}
            //catch (Exception exp)
            //{
            //    //.LogInfor(exp.ToString(), Color.Red);

            //}
        }
        private void Rs1Rs2Rs3(string IndexStr)
        {
            string Rs1 = WorkType == DATAStation.RightStage ? TestItemName.Rs1.ToString() + IndexStr : TestItemName.Rs1.ToString() + IndexStr + FixString;

            string Rs2 = WorkType == DATAStation.RightStage ? TestItemName.Rs2.ToString() + IndexStr : TestItemName.Rs2.ToString() + IndexStr + FixString;

            string Rs3 = WorkType == DATAStation.RightStage ? TestItemName.Rs3.ToString() + IndexStr : TestItemName.Rs3.ToString() + IndexStr + FixString;
            try
            {
                CalculationItem[Rs1] = -9999;
                CalculationItem[Rs2] = -9999;
                CalculationItem[Rs3] = -9999;
                double FP1 = 0;
                double FP2 = 0;
                double FP3 = 0;
                double FP12 = 0;
                double FP22 = 0;
                double FP32 = 0;

                try
                {
                    FP1 = Convert.ToDouble(CalculationCodition[Rs1][0]);
                }
                catch
                { }
                try
                {
                    FP2 = Convert.ToDouble(CalculationCodition[Rs2][0]);
                }
                catch
                { }
                try
                {
                    FP3 = Convert.ToDouble(CalculationCodition[Rs3][0]);
                }
                catch
                { }
                try
                {
                    FP12 = Convert.ToDouble(CalculationCodition[Rs1][1]);
                }
                catch
                { }
                try
                {
                    FP22 = Convert.ToDouble(CalculationCodition[Rs2][1]);
                }
                catch
                { }
                try
                {
                    FP32 = Convert.ToDouble(CalculationCodition[Rs3][1]);
                }
                catch
                { }
                string CalMode1 = "2Point";
                string CalMode2 = "2Point";
                string CalMode3 = "2Point";
                try
                {
                    CalMode1 = CalculationCodition[Rs1][3];
                    CalMode2 = CalculationCodition[Rs2][3];
                    CalMode3 = CalculationCodition[Rs3][3];
                }
                catch
                { }

                string Ith = WorkType == DATAStation.RightStage ? TestItemName.Ith2P.ToString() : TestItemName.Ith2P.ToString() + FixString;
                try
                {
                    double ith1 = 0;
                    double ith2 = 0;
                    string ithModel = CalculationCodition[Rs1][4];
                    if (ithModel.ToLower() == "ith1")
                    {
                        ith1 = CalNewCorrIth(IndexStr);
                    }
                    if (ithModel.ToLower() == "ith2")
                    {
                        ith1 = CalNewCorrIth(IndexStr);
                        ith2 = CalNewCorrIth(IndexStr);
                    }

                    FP1 += ith1;
                    FP12 += ith2;
                }
                catch { }

                try
                {
                    double ith1 = 0;
                    double ith2 = 0;
                    string ithModel = CalculationCodition[Rs2][4];
                    if (ithModel.ToLower() == "ith1")
                    {
                        ith1 = CalNewCorrIth(IndexStr);
                    }
                    if (ithModel.ToLower() == "ith2")
                    {

                        ith1 = CalNewCorrIth(IndexStr);
                        ith2 = CalNewCorrIth(IndexStr);
                    }

                    FP2 += ith1;
                    FP22 += ith2;
                }
                catch { }

                try
                {
                    double ith1 = 0;
                    double ith2 = 0;
                    string ithModel = CalculationCodition[Rs3][4];
                    if (ithModel.ToLower() == "ith1")
                    {
                        ith1 = CalNewCorrIth(IndexStr);
                    }
                    if (ithModel.ToLower() == "ith2")
                    {

                        ith1 = CalNewCorrIth(IndexStr);
                        ith2 = CalNewCorrIth(IndexStr);
                    }

                    FP3 += ith1;
                    FP32 += ith2;
                }
                catch { }

                double V1 = 0;
                double V2 = 0;
                double I1 = 0;
                double I2 = 0;
                try
                {
                    //rs1
                    V1 = 0;
                    V2 = 0;
                    I1 = 0;
                    I2 = 0;
                    if (CalMode1 == "2Point" || CalMode1 == "")
                    {

                        #region 两点法
                        if (CalculationCodition[Rs1][2] == "Po")
                        {
                            for (int i = 0; i < PowerData.Count; i++)
                            {
                                if (PowerData[i] >= FP1)
                                {
                                    V1 = VoltageData[i];
                                    I1 = CurrentData[i];
                                    break;
                                }
                            }
                            for (int i = 0; i < PowerData.Count; i++)
                            {
                                if (PowerData[i] >= FP12)
                                {
                                    V2 = VoltageData[i];
                                    I2 = CurrentData[i];
                                    break;
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < CurrentData.Count; i++)
                            {
                                if (CurrentData[i] >= FP1)
                                {
                                    V1 = VoltageData[i];
                                    I1 = CurrentData[i];
                                    break;
                                }
                            }
                            for (int i = 0; i < CurrentData.Count; i++)
                            {
                                if (CurrentData[i] >= FP12)
                                {
                                    V2 = VoltageData[i];
                                    I2 = CurrentData[i];
                                    break;
                                }
                            }
                        }
                        CalculationItem[Rs1] = Math.Abs((V1 - V2) / (I1 / 1000 - I2 / 1000));
                        if (double.IsNaN(CalculationItem[Rs1]))
                        {
                            CalculationItem[Rs1] = 300;
                        }
                        CalculationItem[Rs1] = TestItemCorrelation(Rs1, CalculationItem[Rs1]);
                        GlobalTool.UpdateReslutToView(WorkType, Rs1, CalculationItem[Rs1].ToString("0.000"));
                        #endregion

                    }
                    else
                    {
                        #region 线性拟合
                        List<double> cur = new List<double>();
                        List<double> vol = new List<double>();
                        if (CalculationCodition[Rs1][2] == "Po")
                        {
                            for (int i = 0; i < PowerData.Count; i++)
                            {
                                if (PowerData[i] >= FP1 && PowerData[i] <= FP12)
                                {
                                    cur.Add(CurrentData[i]);
                                    vol.Add(VoltageData[i]);
                                }
                                if (PowerData[i] > FP12) break;
                            }
                        }
                        else
                        {
                            for (int i = 0; i < CurrentData.Count; i++)
                            {
                                if (CurrentData[i] >= FP1 && CurrentData[i] <= FP12)
                                {
                                    cur.Add(CurrentData[i]);
                                    vol.Add(VoltageData[i]);
                                }
                                if (CurrentData[i] > FP12) break;
                            }
                        }
                        if (cur.Count >= 2)
                            CalculationItem[Rs1] = SimpleRegression.Fit(cur.ToArray(), vol.ToArray()).Item2 * 1000;
                        if (double.IsNaN(CalculationItem[Rs1]))
                        {
                            CalculationItem[Rs1] = 300;
                        }
                        CalculationItem[Rs1] = TestItemCorrelation(Rs1, CalculationItem[Rs1]);
                        GlobalTool.UpdateReslutToView(WorkType, Rs1, CalculationItem[Rs1].ToString("0.000"));
                        #endregion
                    }
                }
                catch
                { }
                try
                {
                    //rs2
                    V1 = 0;
                    V2 = 0;
                    I1 = 0;
                    I2 = 0;
                    if (CalMode2 == "2Point" || CalMode2 == "")
                    {
                        #region 两点法
                        if (CalculationCodition[Rs2][2] == "Po")
                        {
                            for (int i = 0; i < PowerData.Count; i++)
                            {
                                if (PowerData[i] >= FP2)
                                {
                                    V1 = VoltageData[i];
                                    I1 = CurrentData[i];
                                    break;
                                }
                            }
                            for (int i = 0; i < PowerData.Count; i++)
                            {
                                if (PowerData[i] >= FP22)
                                {
                                    V2 = VoltageData[i];
                                    I2 = CurrentData[i];
                                    break;
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < CurrentData.Count; i++)
                            {
                                if (CurrentData[i] >= FP2)
                                {
                                    V1 = VoltageData[i];
                                    I1 = CurrentData[i];
                                    break;
                                }
                            }
                            for (int i = 0; i < CurrentData.Count; i++)
                            {
                                if (CurrentData[i] >= FP22)
                                {
                                    V2 = VoltageData[i];
                                    I2 = CurrentData[i];
                                    break;
                                }
                            }
                        }

                        CalculationItem[Rs2] = Math.Abs((V1 - V2) / (I1 / 1000 - I2 / 1000));
                        if (double.IsNaN(CalculationItem[Rs2]))
                        {
                            CalculationItem[Rs2] = 300;
                        }
                        CalculationItem[Rs2] = TestItemCorrelation(Rs2, CalculationItem[Rs2]);
                        GlobalTool.UpdateReslutToView(WorkType, Rs2, CalculationItem[Rs2].ToString("0.000"));
                        #endregion

                    }
                    else
                    {
                        #region 线性拟合
                        List<double> cur = new List<double>();
                        List<double> vol = new List<double>();
                        if (CalculationCodition[Rs2][2] == "Po")
                        {
                            for (int i = 0; i < PowerData.Count; i++)
                            {
                                if (PowerData[i] >= FP2 && PowerData[i] <= FP22)
                                {
                                    cur.Add(CurrentData[i]);
                                    vol.Add(VoltageData[i]);
                                }
                                if (PowerData[i] > FP22) break;
                            }
                        }
                        else
                        {
                            for (int i = 0; i < CurrentData.Count; i++)
                            {
                                if (CurrentData[i] >= FP2 && CurrentData[i] <= FP22)
                                {
                                    cur.Add(CurrentData[i]);
                                    vol.Add(VoltageData[i]);
                                }
                                if (CurrentData[i] > FP22) break;
                            }
                        }
                        if (cur.Count >= 2)
                            CalculationItem[Rs2] = SimpleRegression.Fit(cur.ToArray(), vol.ToArray()).Item2 * 1000;
                        if (double.IsNaN(CalculationItem[Rs2]))
                        {
                            CalculationItem[Rs2] = 300;
                        }
                        CalculationItem[Rs2] = TestItemCorrelation(Rs2, CalculationItem[Rs2]);
                        GlobalTool.UpdateReslutToView(WorkType, Rs2, CalculationItem[Rs2].ToString("0.000"));
                        #endregion
                    }
                }
                catch
                { }
                try
                {
                    //rs3
                    V1 = 0;
                    V2 = 0;
                    I1 = 0;
                    I2 = 0;
                    if (CalMode3 == "2Point" || CalMode3 == "")
                    {
                        #region 两点法
                        if (CalculationCodition[Rs3][2] == "Po")
                        {
                            for (int i = 0; i < PowerData.Count; i++)
                            {
                                if (PowerData[i] >= FP3)
                                {
                                    V1 = VoltageData[i];
                                    I1 = CurrentData[i];
                                    break;
                                }
                            }
                            for (int i = 0; i < PowerData.Count; i++)
                            {
                                if (PowerData[i] >= FP32)
                                {
                                    V2 = VoltageData[i];
                                    I2 = CurrentData[i];
                                    break;
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < CurrentData.Count; i++)
                            {
                                if (CurrentData[i] >= FP3)
                                {
                                    V1 = VoltageData[i];
                                    I1 = CurrentData[i];
                                    break;
                                }
                            }
                            for (int i = 0; i < CurrentData.Count; i++)
                            {
                                if (CurrentData[i] >= FP32)
                                {
                                    V2 = VoltageData[i];
                                    I2 = CurrentData[i];
                                    break;
                                }
                            }
                        }
                        CalculationItem[Rs3] = Math.Abs((V1 - V2) / (I1 / 1000 - I2 / 1000));
                        if (double.IsNaN(CalculationItem[Rs3]))
                        {
                            CalculationItem[Rs3] = 300;
                        }
                        CalculationItem[Rs3] = TestItemCorrelation(Rs3, CalculationItem[Rs3]);
                        GlobalTool.UpdateReslutToView(WorkType, Rs3, CalculationItem[Rs3].ToString("0.000"));
                        #endregion
                    }
                    else
                    {
                        #region 线性拟合
                        List<double> cur = new List<double>();
                        List<double> vol = new List<double>();
                        if (CalculationCodition[Rs3][2] == "Po")
                        {
                            for (int i = 0; i < PowerData.Count; i++)
                            {
                                if (PowerData[i] >= FP3 && PowerData[i] <= FP32)
                                {
                                    cur.Add(CurrentData[i]);
                                    vol.Add(VoltageData[i]);
                                }
                                if (PowerData[i] > FP32) break;
                            }
                        }
                        else
                        {
                            for (int i = 0; i < CurrentData.Count; i++)
                            {
                                if (CurrentData[i] >= FP3 && CurrentData[i] <= FP32)
                                {
                                    cur.Add(CurrentData[i]);
                                    vol.Add(VoltageData[i]);
                                }
                                if (CurrentData[i] > FP32) break;
                            }
                        }
                        if (cur.Count >= 2)
                            CalculationItem[Rs3] = SimpleRegression.Fit(cur.ToArray(), vol.ToArray()).Item2 * 1000;
                        if (double.IsNaN(CalculationItem[Rs3]))
                        {
                            CalculationItem[Rs3] = 300;
                        }
                        CalculationItem[Rs3] = TestItemCorrelation(Rs3, CalculationItem[Rs3]);
                        GlobalTool.UpdateReslutToView(WorkType, Rs3, CalculationItem[Rs3].ToString("0.000"));
                        #endregion
                    }
                }
                catch
                { }

            }
            catch (Exception exp)
            {
                //.LogInfor(exp.ToString(), Color.Red);

            }
        }
        private void Liop1(string IndexStr)
        {
            try
            {
                string keyvalue = WorkType == DATAStation.RightStage ? TestItemName.LiPo1.ToString() + IndexStr : TestItemName.LiPo1.ToString() + IndexStr + FixString;
                string SE2 = WorkType == DATAStation.RightStage ? TestItemName.SE2.ToString() : TestItemName.SE2.ToString() + FixString;
                string SE1 = WorkType == DATAStation.RightStage ? TestItemName.SE1.ToString() : TestItemName.SE1.ToString() + FixString;
                CalculationItem[keyvalue] = 100 * CalculationItem[SE2] / CalculationItem[SE1];
                CalculationItem[keyvalue] = TestItemCorrelation(keyvalue, CalculationItem[keyvalue]);
                GlobalTool.UpdateReslutToView(WorkType, keyvalue, CalculationItem[keyvalue].ToString("0.000"));

            }
            catch
            { }
        }


        private void Liop2(string IndexStr)
        {
            try
            {
                string LiPo2 = WorkType == DATAStation.RightStage ? TestItemName.Liop2.ToString() : TestItemName.Liop2.ToString() + FixString;

                double FP1 = Convert.ToDouble(CalculationCodition[LiPo2][0]);
                double FP2 = Convert.ToDouble(CalculationCodition[LiPo2][1]);
                double Pcrust = Convert.ToDouble(CalculationCodition[LiPo2][2]);
                List<double> selsttmp = smoothAvgCentered(SeList.ToArray(), 7).ToList();
                List<double> CalPowerLst = new List<double>();
                List<double> CalCurrentLst = new List<double>();
                for (int i = 0; i < PowerData.Count; i++)
                {
                    if (PowerData[i] >= (Pcrust * FP1 / 100) && PowerData[i] <= (Pcrust * FP2 / 100))
                    {
                        if (CurrentData[i] < CurrentData[PowerData.IndexOf(PowerData.Max())])
                        {
                            CalPowerLst.Add(PowerData[i]);
                            CalCurrentLst.Add(CurrentData[i]);
                        }
                        // break;
                    }
                }
                double SELMT = WorkType == DATAStation.RightStage ? CalculationItem[TestItemName.SELMT.ToString()]:CalculationItem[TestItemName.SELMT.ToString()+ FixString];
                List<double> DeltaLst = new List<double>();
                for (int i = 0; i < CalPowerLst.Count; i++)
                {
                    DeltaLst.Add(CalPowerLst[i] - SELMT * CalCurrentLst[i]);
                }
                CalculationItem[LiPo2] = -9999;
                CalculationItem[LiPo2] = DeltaLst.Max() - DeltaLst.Min();
                CalculationItem[LiPo2] = TestItemCorrelation(LiPo2, CalculationItem[LiPo2]);
                GlobalTool.UpdateReslutToView(WorkType, LiPo2, CalculationItem[LiPo2].ToString("0.000"));
            }
            catch (Exception exp)
            { }
        }
        private void Kink1(string IndexStr)
        {
            //try
            //{
            //    string Kink1 = WorkType == DATAStation.RightStage ? TestItemName.Kink1.ToString() + IndexStr : TestItemName.Kink1.ToString() + IndexStr + FixString;
            //    string Ith = WorkType == DATAStation.RightStage ? TestItemName.Ith2P.ToString() + IndexStr : TestItemName.Ith2P.ToString() + IndexStr + FixString;

            //    double P = Convert.ToDouble(CalculationCodition[Kink1][0]);
            //    double If1 = Convert.ToDouble(CalculationCodition[Kink1][1]);
            //    double If2 = Convert.ToDouble(CalculationCodition[Kink1][2]);
            //    CalculationItem[Kink1] = -9999;

            //    try
            //    {
            //        List<double> CurList = new List<double>();
            //        List<double> SeList1 = new List<double>();
            //        for (int i = 0; i < CurrentData.Count; i++)
            //        {
            //            if (CurrentData[i] >= If1 - CalculationItem[Ith]
            //                && CurrentData[i] <= If1 + CalculationItem[Ith])
            //            {
            //                CurList.Add(CurrentData[i]);
            //                SeList1.Add(SeList[i]);

            //            }
            //        }

            //        double C1 = 0;
            //        double C2 = 0;
            //        double S1 = 0;
            //        double S2 = 0;
            //        for (int i = 0; i < PowerData.Count; i++)
            //        {
            //            if (PowerData[i] >= P)
            //            {
            //                C1 = CurrentData[i];
            //                S1 = SeList[i];
            //                break;
            //            }
            //        }

            //        for (int I = 0; I < CurrentData.Count; I++)
            //        {
            //            if (CurrentData[I] >= If2 + CalculationItem[Ith])
            //            {
            //                C2 = CurrentData[I];
            //                S2 = SeList[I];
            //                break;
            //            }
            //        }

            //        if (C1 > 0 && C2 > 0)
            //        {
            //            double K = (S2 - S1) / (C2 - C1);
            //            double B = S2 - C2 * K;

            //            List<double> SeList2 = new List<double>();
            //            for (int i = 0; i < CurList.Count; i++)
            //            {
            //                SeList2.Add(CurList[i] * K + B);
            //            }
            //            double x = -1;
            //            double y = -1;
            //            if (CurList.Count > 2)
            //            {
            //                //for (int i = CurList.Count - 2; i > 0; i--)
            //                //{
            //                //    double x1 = CurList[i + 1];
            //                //    double x2 = CurList[i];
            //                //    double y1 = SeList1[i + 1];
            //                //    double y2 = SeList1[i];
            //                //    double y3 = SeList2[i + 1];
            //                //    double y4 = SeList2[i];

            //                //    var rec = GetIntersectionPoint(x1, x2, y1, y2, y3, y4, ref x, ref y);
            //                //    if (rec) break;
            //                //}

            //                for (int i = 0; i < CurList.Count - 2; i++)
            //                {
            //                    double x1 = CurList[i + 1];
            //                    double x2 = CurList[i];
            //                    double y1 = SeList1[i + 1];
            //                    double y2 = SeList1[i];
            //                    double y3 = SeList2[i + 1];
            //                    double y4 = SeList2[i];

            //                    var rec = GetIntersectionPoint(x1, x2, y1, y2, y3, y4, ref x, ref y);
            //                    if (rec) break;
            //                }

            //            }

            //            if (x > 0)
            //            {
            //                double SeMax = SeList1.Max();
            //                double Se0 = y;
            //                CalculationItem[Kink1] = Math.Round(SeMax / Se0, 4);
            //            }
            //            else
            //            {
            //                CalculationItem[Kink1] = 0;
            //            }
            //        }
            //    }
            //    catch (Exception e)
            //    {

            //    }

            //    CalculationItem[Kink1] = TestItemCorrelation(Kink1, CalculationItem[Kink1]);
            //    GlobalTool.UpdateReslutToView(WorkType, Kink1, CalculationItem[Kink1].ToString("0.000"));

            //}
            //catch (Exception exp)
            //{
            //}
        }

        private bool GetIntersectionPoint(double x1, double x2, double y1, double y2, double y3, double y4, ref double x, ref double y)
        {
            try
            {
                var a = (y2 - y1) / (x2 - x1);
                var b = (y4 - y3) / (x2 - x1);
                if (a == b)
                {
                    return false;
                }

                double x11 = (a * x1 - y1 + y3 - b * x1) / (a - b);
                double y11 = a * x11 - a * x1 + y1;

                if (x1 > x2)
                {
                    if (x11 >= x2 && x11 <= x1)
                    {
                        x = x11;
                        y = y11;
                        return true;
                    }
                }
                else
                {
                    if (x11 >= x1 && x11 <= x2)
                    {
                        x = x11;
                        y = y11;
                        return true;
                    }
                }

            }
            catch (Exception e)
            {
            }

            return false;
        }

        #region New Soomth
        public static double LOESS_Smooth(double[] xData, double[] yData, double targetX, double span)
        {
            int n = xData.Length;

            // 计算每个点的权重（三次立方核函数）
            double[] weights = new double[n];
            double maxDistance ; // 局部窗口的最大距离
            maxDistance = -999999;
                double maxDistance1 = 0;
            for (int i = 0; i < n; i++)
            {
                maxDistance1 = xData[i] - targetX;
                if (maxDistance1 > maxDistance)
                {
                    maxDistance = maxDistance1;
                }
            }
            maxDistance = span * maxDistance;
            // 若窗口内无数据，返回空值
            if (maxDistance == 0)
            {
                throw new InvalidOperationException("窗口内无数据，无法计算平滑值。");
            }

            for (int i = 0; i < n; i++)
            {
                double distance = Math.Abs(xData[i] - targetX);
                // 三次立方权重函数
                if (distance <= maxDistance)
                {
                    weights[i] = Math.Pow(1 - Math.Pow(distance / maxDistance, 3), 3);
                }
                else
                {
                    weights[i] = 0; // 超出窗口的点权重为0
                }
            }

            // 加权最小二乘法求解局部回归系数
            double sumW = 0, sumWX = 0, sumWY = 0, sumWX2 = 0, sumWXY = 0;

            for (int i = 0; i < n; i++)
            {
                if (weights[i] > 0)
                {
                    double xi = xData[i];
                    double yi = yData[i];
                    double wi = weights[i];

                    sumW += wi;
                    sumWX += wi * xi;
                    sumWY += wi * yi;
                    sumWX2 += wi * xi * xi;
                    sumWXY += wi * xi * yi;
                }
            }

            // 计算回归系数 (beta = slope, alpha = intercept)
            double denominator = sumW * sumWX2 - sumWX * sumWX;

            if (denominator == 0)
            {
                return -9999;
            }

            double beta = (sumW * sumWXY - sumWX * sumWY) / denominator;
            double alpha = (sumWY - beta * sumWX) / sumW;

            // 返回平滑后的Y值
            return alpha + beta * targetX;
        }

        /// <summary>
        /// 批量计算LOESS平滑结果
        /// </summary>
        /// <param name="xData">X值数组</param>
        /// <param name="yData">Y值数组</param>
        /// <param name="span">平滑系数（0.1~1.0）</param>
        /// <returns>平滑后的Y值数组</returns>
        public static double[] CalculateLOESS(double[] xData, double[] yData, double span)
        {
            int n = xData.Length;
            double[] results = new double[n];

            // 遍历每个点计算平滑值
            for (int i = 0; i < n; i++)
            {
                try
                {
                    results[i] = LOESS_Smooth(xData, yData, xData[i], span);
                    if (results[i] == -9999)
                    {
                        results[i] = 0;
                    }
                }
                catch (Exception ex)
                {
                    results[i] = 0; // 如果计算失败，返回NaN
                }
            }

            return results;
        }
        #endregion



        private void mPDOrderCheck(string IndexStr, string OCR)
        {

            //Brain 20250706
            try
            {
                string mPDNoise = WorkType == DATAStation.RightStage ? TestItemName.mPDNoise.ToString() + IndexStr : TestItemName.mPDNoise.ToString() + IndexStr + FixString;
                CalculationItem[mPDNoise] = -9999;
                string ConditionParam = "0.3";
                try
                {
                    ConditionParam = CalculationCodition[mPDNoise][0];//参数1的OPERATIONNAME}
                }
                catch
                { }
                GlobalTool.LogView.LogInfor($"mPDNoise ConditionParam={ConditionParam}", $"mPDNoise RearPowerData.Max()={RearPowerData.Max()}", Color.Black);
                if (RearPowerData.Max() < Convert.ToDouble(ConditionParam))
                {
                    CalculationItem[mPDNoise] = -1;
                }
                else
                {
                    CalculationItem[mPDNoise] = 1;
                }
                CalculationItem[mPDNoise] = TestItemCorrelation(mPDNoise, CalculationItem[mPDNoise]);
                GlobalTool.UpdateReslutToView(WorkType, mPDNoise, CalculationItem[mPDNoise].ToString("0.000"));
            }
            catch
            { }


            try
            {
                string mPDOrderCheck = WorkType == DATAStation.RightStage ? TestItemName.mPDOrderCheck.ToString() + IndexStr : TestItemName.mPDOrderCheck.ToString() + IndexStr + FixString;

                bool IsGetOPERATIONNAME2ValueFormDataBase = true;
                try
                {
                    var isok = CalculationCodition[mPDOrderCheck][3];
                    IsGetOPERATIONNAME2ValueFormDataBase = CalculationCodition[mPDOrderCheck][3] == "1" ?/*1:From DataBase 2:From Local Data*/true : false;
                }
                catch
                { }

                string OPERATIONNAME1Value = "9999";
                string OPERATIONNAME2Value = "9999";
                   CalculationItem[mPDOrderCheck] = -9999;
                string OPERATIONNAME1 = CalculationCodition[mPDOrderCheck][0];//参数1的OPERATIONNAME

                string targetField = CalculationCodition[mPDOrderCheck][2].Replace("_L", "");//以第三个输入参数为测试标志

                cLMTWebApi.GetTargetValue(OCR, OPERATIONNAME1, targetField, ref OPERATIONNAME1Value);
                GlobalTool.LogView.LogInfor($"{OCR}_{OPERATIONNAME1}{targetField}:{OPERATIONNAME1Value}", $"{OCR}_{OPERATIONNAME1}{targetField}:{OPERATIONNAME1Value}", Color.Black);

                string CurrentName = CalculationCodition[mPDOrderCheck][2];//参数2的OPERATIONNAME        
                if (IsGetOPERATIONNAME2ValueFormDataBase)
                {
                    string OPERATIONNAME2 = CalculationCodition[mPDOrderCheck][1];//参数2的OPERATIONNAME
                    cLMTWebApi.GetTargetValue(OCR, OPERATIONNAME2, targetField, ref OPERATIONNAME2Value);
                    GlobalTool.LogView.LogInfor($"{OCR}_{OPERATIONNAME2}{targetField}:{OPERATIONNAME2Value}", $"{OCR}_{OPERATIONNAME2}{targetField}:{OPERATIONNAME2Value}", Color.Black);
                }
                else
                {
                    try
                    {
                        string rightName = CalculationCodition[mPDOrderCheck][1];//YXG 20250726
                        string CurrentName1 = "";

                        cPartInformation cPartInformation = WorkFlow.LeftATestInfor.Peek();
                        for (int i = 0; i < GlobalTool.CalculationItemUserDefName.Keys.ToArray().Length; i++)
                        {
                            if (GlobalTool.CalculationItemUserDefName[GlobalTool.CalculationItemUserDefName.Keys.ToArray()[i]] == rightName)
                            {
                                CurrentName1 = GlobalTool.CalculationItemUserDefName.Keys.ToArray()[i];
                            }
                        }

                        if (cPartInformation.RightCalculationItem.ContainsKey(CurrentName1))
                            OPERATIONNAME2Value = cPartInformation.RightCalculationItem[CurrentName1].ToString();
                        else
                            OPERATIONNAME2Value = "0";
                        GlobalTool.LogView.LogInfor($"CurrentName={CurrentName}CurrentName1={CurrentName1} OPERATIONNAME2Value={OPERATIONNAME2Value}", $"CurrentName={CurrentName}CurrentName1={CurrentName1} OPERATIONNAME2Value={OPERATIONNAME2Value}", Color.Black);
                    }
                    catch(Exception exp)
                    { GlobalTool.LogView.LogInfor($"Q OPERATIONNAME2Value={OPERATIONNAME2Value}", $"Q OPERATIONNAME2Value={OPERATIONNAME2Value}", Color.Red); }
                }

               
                bool IsPass = false;
                try
                {
                    double V1 = Convert.ToDouble(OPERATIONNAME1Value);
                    double V2 = Convert.ToDouble(OPERATIONNAME2Value);
                    for (int i = 0; i < GlobalTool.CalculationItemUserDefName.Keys.ToArray().Length; i++)
                    {
                        if (GlobalTool.CalculationItemUserDefName[GlobalTool.CalculationItemUserDefName.Keys.ToArray()[i]] == CurrentName)
                        {
                            CurrentName = GlobalTool.CalculationItemUserDefName.Keys.ToArray()[i];
                        }
                    }
                    double CV1 = Convert.ToDouble(CalculationItem[CurrentName]);

                    if (CV1 > V1 && CV1 > V2 && V1 > V2)
                        IsPass = true;
                    if (CV1 == -9999 || V1 == -9999 || V2 == -9999)
                    {
                        IsPass = false;
                    }
                    CalculationItem[mPDOrderCheck] = IsPass ? 1 : -1;
                }
                catch
                { }
              
                CalculationItem[mPDOrderCheck] = TestItemCorrelation(mPDOrderCheck, CalculationItem[mPDOrderCheck]);
                GlobalTool.UpdateReslutToView(WorkType, mPDOrderCheck, CalculationItem[mPDOrderCheck].ToString("0.000"));
            }
            catch
            { }

        }
        private object _kink2Lock = new object();
        private void Kink2(string IndexStr)
        {
            try
            {
                string Kink2 = WorkType == DATAStation.RightStage ? TestItemName.Kink2.ToString() + IndexStr : TestItemName.Kink2.ToString() + IndexStr + FixString;
                string Ith = WorkType == DATAStation.RightStage ? TestItemName.Ith2P.ToString() + IndexStr : TestItemName.Ith2P.ToString() + IndexStr + FixString;
                string PK = WorkType == DATAStation.RightStage ? TestItemName.Pk2.ToString() + IndexStr : TestItemName.Pk2.ToString() + IndexStr + FixString;
                string IK = WorkType == DATAStation.RightStage ? TestItemName.Ik2.ToString() + IndexStr : TestItemName.Ik2.ToString() + IndexStr + FixString;
                CalculationItem[PK] = -9999;
                CalculationItem[IK] = -9999;

                double If1 = Convert.ToDouble(CalculationCodition[PK][0]);//45mw
                double If2 = Convert.ToDouble(CalculationCodition[PK][1]);//100000
                double Xk = Convert.ToDouble(CalculationCodition[PK][2]);//0.1
                int StartIndex = 0;
                for (int i = 0; i < PowerData.Count - 1; i++)
                {
                    if (PowerData[i] > If1)
                    {
                        StartIndex = i - 1;
                        break;
                    }
                }

                #region New
                string Pmax1 = WorkType == DATAStation.RightStage ? TestItemName.RolloverPwr.ToString() + IndexStr : TestItemName.RolloverPwr.ToString() + IndexStr + FixString;
                string Isat1 = WorkType == DATAStation.RightStage ? TestItemName.RolloverCur.ToString() + IndexStr : TestItemName.RolloverCur.ToString() + IndexStr + FixString;
                CalculationItem[Pmax1] = -9999;
                CalculationItem[Isat1] = -9999;
                double Iro = 0;
                double Lro = 0;
                double KinkCur = 0;
                double KinkPwr = 0;
                List<double> SeNew = new List<double>();
                List<double> CurrentLst = new List<double>();
                List<double> PoweLst = new List<double>();
                for (int i = 0; i < CurrentData.Count; i++)
                {
                    CurrentLst.Add(CurrentData[i] / 1000);
                }
                for (int i = 0; i < CurrentData.Count; i++)
                {
                    PoweLst.Add(PowerData[i] / 1000);
                }
                bool IsError = false;
                for (int i = 0; i < CurrentLst.Count - 1; i++)
                {
                    if (CurrentLst[i + 1] == CurrentLst[i])
                    { 
                        IsError = true; 
                        return;
                    }
                    SeNew.Add((PoweLst[i + 1] - PoweLst[i]) / (CurrentLst[i + 1] - CurrentLst[i]));
                }
                string IopCust = WorkType == DATAStation.RightStage ? TestItemName.Iop3.ToString() + IndexStr : TestItemName.Iop3.ToString() + IndexStr + FixString;
              
                if (IsError == false && SeNew.FindAll(e => e == 0).Count < 2 && PowerData.Max()>If1)
                {
                    GlobalTool.LogView.LogInfor("InteropAssembly.LabVIEWExports.Get_La_Kink_Auto", "InteropAssembly.LabVIEWExports.Get_La_Kink_Auto Start", Color.Black);
                    string Msg = string.Empty;
                    Msg = $"CurrentLst={string.Join(",", CurrentLst.ToArray())}";
                    GlobalTool.LogView.LogInfor(Msg, Msg, Color.Black);
                    Msg = $"PoweLst={string.Join(",", PoweLst.ToArray())}";
                    GlobalTool.LogView.LogInfor(Msg, Msg, Color.Black);
                    Msg = $"SeNew={string.Join(",", SeNew.ToArray())}";
                    GlobalTool.LogView.LogInfor(Msg, Msg, Color.Black);
                    if (PowerData.Count >2&& CurrentLst.Count>2&& PoweLst.Count > 2 && SeNew.Count > 2 )
                    {
                        lock (_kink2Lock)
                        {
                            InteropAssembly.LabVIEWExports.Get_La_Kink_Auto(CurrentLst.ToArray(), PoweLst.ToArray(), SeNew.ToArray(), 0.3, 0.1, out Iro, out Lro, out KinkPwr, out KinkCur);
                        }
                    }
                }

                GlobalTool.LogView.LogInfor($"Iro={Iro} Lro={Lro}  ", "InteropAssembly.LabVIEWExports.Get_La_Kink_Auto Over", Color.Black);
                CalculationItem[PK] = KinkPwr * 1000;
                CalculationItem[IK] = KinkCur * 1000;
                CalculationItem[PK] = TestItemCorrelation(PK, CalculationItem[PK]);
                CalculationItem[IK] = TestItemCorrelation(IK, CalculationItem[IK]);
                GlobalTool.UpdateReslutToView(WorkType, IK, CalculationItem[IK].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, PK, CalculationItem[PK].ToString("0.000"));


                CalculationItem[Pmax1] =Lro * 1000;
                CalculationItem[Isat1] = Iro * 1000;
                CalculationItem[Pmax1] = TestItemCorrelation(PK, CalculationItem[Pmax1]);
                CalculationItem[Isat1] = TestItemCorrelation(IK, CalculationItem[Isat1]);
                GlobalTool.UpdateReslutToView(WorkType, Isat1, CalculationItem[Isat1].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Pmax1, CalculationItem[Pmax1].ToString("0.000"));
                #endregion


            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }
        private void Kink4(string IndexStr)
        {
            //try
            //{
            //    string Kink4 = WorkType == DATAStation.RightStage ? TestItemName.Kink4.ToString() + IndexStr : TestItemName.Kink4.ToString() + IndexStr + FixString;
            //    string IK = WorkType == DATAStation.RightStage ? TestItemName.Ik4.ToString() + IndexStr : TestItemName.Ik4.ToString() + IndexStr + FixString;
            //    CalculationItem[IK] = -9999;
            //    CalculationItem[Kink4] = -9999;
            //    try
            //    {
            //        double If1 = Convert.ToDouble(CalculationCodition[Kink4][0]);
            //        double If2 = Convert.ToDouble(CalculationCodition[Kink4][1]);

            //        List<double> SelstTmp = new List<double>();
            //        List<double> ClstTmp = new List<double>();
            //        List<double> PoTmp = new List<double>();
            //        for (int i = 0; i < CurrentData.Count; i++)
            //        {
            //            if (CurrentData[i] >= If1 && CurrentData[i] <= If2)
            //            {
            //                SelstTmp.Add(SeList[i]);
            //                ClstTmp.Add(CurrentData[i]);
            //                PoTmp.Add(PowerData[i]);
            //            }
            //        }

            //        if (ClstTmp.Count > 2)
            //        {
            //            // List<double> dpdv1 = GlobalTool.CalculateDerivative(ClstTmp, PoTmp);
            //            var D2 = D1(ClstTmp, SelstTmp);
            //            int index = D2.IndexOf(D2.Max());
            //            CalculationItem[Kink4] = 100.0 * D2.Max();
            //            CalculationItem[IK] = ClstTmp[index];

            //            if (double.IsNaN(CalculationItem[Kink4]))
            //            {
            //                CalculationItem[Kink4] = 999.9;
            //            }
            //        }
            //    }
            //    catch (Exception e)
            //    {
            //    }

            //    CalculationItem[Kink4] = TestItemCorrelation(Kink4, CalculationItem[Kink4]);
            //    CalculationItem[IK] = TestItemCorrelation(IK, CalculationItem[IK]);
            //    GlobalTool.UpdateReslutToView(WorkType, Kink4, CalculationItem[Kink4].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, IK, CalculationItem[IK].ToString("0.000"));

            //}
            //catch (Exception exp)
            //{
            //}
        }


        private void Kink3(string IndexStr)
        {
            //try
            //{
            //    string Kink3 = WorkType == DATAStation.RightStage ? TestItemName.Kink3.ToString() + IndexStr : TestItemName.Kink3.ToString() + IndexStr + FixString;
            //    string IK = WorkType == DATAStation.RightStage ? TestItemName.Ik3.ToString() + IndexStr : TestItemName.Ik3.ToString() + IndexStr + FixString;
            //    CalculationItem[IK] = -9999;
            //    CalculationItem[Kink3] = -9999;
            //    try
            //    {
            //        double If1 = Convert.ToDouble(CalculationCodition[Kink3][0]);
            //        double If2 = Convert.ToDouble(CalculationCodition[Kink3][1]);

            //        //try
            //        //{
            //        //    double ith1 = CalNewCorrIth(IndexStr);
            //        //    If1 += ith1;
            //        //}
            //        //catch { }

            //        #region KINK3

            //        List<double> SelstTmp = new List<double>();
            //        List<double> ClstTmp = new List<double>();
            //        List<double> PoTmp = new List<double>();
            //        for (int i = 0; i < CurrentData.Count; i++)
            //        {
            //            if (CurrentData[i] >= If1 && CurrentData[i] <= If2)
            //            {
            //                SelstTmp.Add(SeList[i]);
            //                ClstTmp.Add(CurrentData[i]);
            //                PoTmp.Add(PowerData[i]);
            //            }
            //        }

            //        if (CurrentData.Count > 2)
            //        {
            //            double IthK = SimpleRegression.Fit(ClstTmp.ToArray(), PoTmp.ToArray()).Item2;

            //            List<double> deltalSe = new List<double>();

            //            double[] res = MathNet.Numerics.Fit.Polynomial(ClstTmp.ToArray(), SelstTmp.ToArray(), 2);
            //            for (int i = 0; i < SelstTmp.Count; i++)
            //            {
            //                var val = res[2] * ClstTmp[i] * ClstTmp[i] + res[1] * ClstTmp[i] + res[0];
            //                deltalSe.Add(Math.Abs(SelstTmp[i] - val));
            //            }

            //            int index = deltalSe.IndexOf(deltalSe.Max());
            //            CalculationItem[Kink3] = 100.0 * (deltalSe.Max() / IthK);
            //            if (double.IsNaN(CalculationItem[Kink3]))
            //            {
            //                CalculationItem[Kink3] = 999.9;
            //            }
            //            CalculationItem[IK] = ClstTmp[index];

            //        }
            //    }
            //    catch (Exception e)
            //    {

            //    }
            //    CalculationItem[Kink3] = TestItemCorrelation(Kink3, CalculationItem[Kink3]);
            //    CalculationItem[IK] = TestItemCorrelation(IK, CalculationItem[IK]);
            //    GlobalTool.UpdateReslutToView(WorkType, Kink3, CalculationItem[Kink3].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, IK, CalculationItem[IK].ToString("0.000"));

            //    #endregion
            //}
            //catch (Exception exp)
            //{
            //}
        }

        
        private void Idop(string Item)
        {
            try
            {
                CalculationItem[Item] = -9999;
                double targetVal1 = Convert.ToDouble(CalculationCodition[Item][0]);
                CalculationItem[Item] = GetTargetValueByIndex(PowerData, targetVal1, LIV_EACurData);
                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));
            }
            catch (Exception exp)
            {
            }
        }

        #endregion

        #region 背光
        private double BIth2(string IndexStr)
        {
            //try
            //{
            //    string keyvalue = WorkType == DATAStation.RightStage ? TestItemName.Ith_B2P.ToString() + IndexStr : TestItemName.Ith_B2P.ToString() + IndexStr + FixString;
            //    string keyvalue1 = WorkType == DATAStation.RightStage ? TestItemName.Vth_B2P.ToString() + IndexStr : TestItemName.Vth_B2P.ToString() + IndexStr + FixString;
            //    string keyvalue2 = WorkType == DATAStation.RightStage ? TestItemName.Pth_B2P.ToString() + IndexStr : TestItemName.Pth_B2P.ToString() + IndexStr + FixString;
            //    List<string> Parameter = CalculationCodition[keyvalue];
            //    CalculationItem[keyvalue] = -9999;
            //    CalculationItem[keyvalue1] = -9999;
            //    CalculationItem[keyvalue2] = -9999;
            //    double C1 = 0;
            //    double C2 = 0;
            //    double P1 = 0;
            //    double P2 = 0;
            //    for (int i = 0; i < RearPowerData.Count; i++)
            //    {
            //        if (RearPowerData[i] >= Convert.ToDouble(Parameter[0]))
            //        {
            //            C1 = CurrentData[i];
            //            P1 = RearPowerData[i];
            //            break;
            //        }
            //    }
            //    for (int i = 0; i < RearPowerData.Count; i++)
            //    {
            //        if (RearPowerData[i] >= Convert.ToDouble(Parameter[1]))
            //        {
            //            C2 = CurrentData[i];
            //            P2 = RearPowerData[i];
            //            break;
            //        }
            //    }
            //    double CoefK = (P2 - P1) / (C2 - C1);
            //    double cOEFb = P1 - (C1 * CoefK);
            //    double Ith = Math.Round(Math.Abs(cOEFb) / CoefK, 3);
            //    CalculationItem[keyvalue] = Ith;
            //    for (int i = 0; i < CurrentData.Count; i++)
            //    {
            //        if (CurrentData[i] >= Ith)
            //        {
            //            CalculationItem[keyvalue1] = VoltageData[i];
            //            CalculationItem[keyvalue2] = PowerData[i];
            //            break;
            //        }
            //    }
            //    CalculationItem[keyvalue] = TestItemCorrelation(keyvalue, CalculationItem[keyvalue]);
            //    CalculationItem[keyvalue1] = TestItemCorrelation(keyvalue1, CalculationItem[keyvalue1]);
            //    CalculationItem[keyvalue2] = TestItemCorrelation(keyvalue2, CalculationItem[keyvalue2]);

            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue, CalculationItem[keyvalue].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue1, CalculationItem[keyvalue1].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue2, CalculationItem[keyvalue2].ToString("0.000"));
            //    return CalculationItem[keyvalue];
            //}
            //catch (Exception exp)
            //{
            //    //.LogInfor(exp.ToString(), Color.Red);

            //}
            return 0;
        }
        private void BIth4(string IndexStr)
        {
            //try
            //{
            //    string keyvalue = WorkType == DATAStation.RightStage ? TestItemName.Ith_B4P.ToString() + IndexStr : TestItemName.Ith_B4P.ToString() + IndexStr + FixString;
            //    string keyvalue1 = WorkType == DATAStation.RightStage ? TestItemName.Vth_B4P.ToString() + IndexStr : TestItemName.Vth_B4P.ToString() + IndexStr + FixString;
            //    string keyvalue2 = WorkType == DATAStation.RightStage ? TestItemName.Pth_B4P.ToString() + IndexStr : TestItemName.Pth_B4P.ToString() + IndexStr + FixString;
            //    List<string> Parameter = CalculationCodition[keyvalue];
            //    CalculationItem[keyvalue] = -9999;
            //    CalculationItem[keyvalue1] = -9999;
            //    CalculationItem[keyvalue2] = -9999;
            //    float C1 = 0;
            //    float C2 = 0;
            //    float P1 = 0;
            //    float P2 = 0;

            //    float C3 = 0;
            //    float C4 = 0;
            //    float P3 = 0;
            //    float P4 = 0;


            //    for (int i = 0; i < RearPowerData.Count; i++)
            //    {
            //        if (RearPowerData[i] >= Convert.ToDouble(Parameter[0]))
            //        {
            //            C1 = (float)CurrentData[i];
            //            P1 = (float)RearPowerData[i];
            //            break;
            //        }
            //    }
            //    for (int i = 0; i < PowerData.Count; i++)
            //    {
            //        if (RearPowerData[i] >= Convert.ToDouble(Parameter[1]))
            //        {
            //            C2 = (float)CurrentData[i];
            //            P2 = (float)RearPowerData[i];
            //            break;
            //        }
            //    }

            //    for (int i = 0; i < RearPowerData.Count; i++)
            //    {
            //        if (RearPowerData[i] >= Convert.ToDouble(Parameter[2]))
            //        {
            //            C3 = (float)CurrentData[i];
            //            P3 = (float)RearPowerData[i];
            //            break;
            //        }
            //    }

            //    for (int i = 0; i < RearPowerData.Count; i++)
            //    {
            //        if (RearPowerData[i] >= Convert.ToDouble(Parameter[3]))
            //        {
            //            C4 = (float)CurrentData[i];
            //            P4 = (float)RearPowerData[i];
            //            break;
            //        }
            //    }

            //    double Ith = GetIntersection(new PointF(C1, P1), new PointF(C2, P2), new PointF(C3, P3), new PointF(C4, P4)).X;
            //    for (int i = 0; i < CurrentData.Count; i++)
            //    {
            //        if (CurrentData[i] >= Ith)
            //        {
            //            CalculationItem[keyvalue1] = VoltageData[i];
            //            CalculationItem[keyvalue2] = PowerData[i];
            //            break;
            //        }
            //    }
            //    CalculationItem[keyvalue] = Math.Round(Ith, 3);
            //    CalculationItem[keyvalue] = TestItemCorrelation(keyvalue, CalculationItem[keyvalue]);
            //    CalculationItem[keyvalue1] = TestItemCorrelation(keyvalue1, CalculationItem[keyvalue1]);
            //    CalculationItem[keyvalue2] = TestItemCorrelation(keyvalue2, CalculationItem[keyvalue2]);
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue, CalculationItem[keyvalue].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue1, CalculationItem[keyvalue1].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue2, CalculationItem[keyvalue2].ToString("0.000"));
            //}
            //catch (Exception exp)
            //{
            //    //.LogInfor(exp.ToString(), Color.Red);

            //}
        }
        private void BIthD(string IndexStr)
        {
            //try
            //{
            //    string keyvalue = WorkType == DATAStation.RightStage ? TestItemName.Ith_bD.ToString() + IndexStr : TestItemName.Ith_bD.ToString() + IndexStr + FixString;
            //    string keyvalue1 = WorkType == DATAStation.RightStage ? TestItemName.Pth_bD.ToString() + IndexStr : TestItemName.Pth_bD.ToString() + IndexStr + FixString;
            //    string keyvalue2 = WorkType == DATAStation.RightStage ? TestItemName.Vth_bD.ToString() + IndexStr : TestItemName.Vth_bD.ToString() + IndexStr + FixString;
            //    List<string> Parameter = CalculationCodition[keyvalue];
            //    CalculationItem[keyvalue] = -9999;
            //    CalculationItem[keyvalue1] = -9999;
            //    CalculationItem[keyvalue2] = -9999;
            //    List<double> XDataArray = new List<double>();
            //    List<double> YDataArray = new List<double>();
            //    for (int i = 0; i < RearPowerData.Count; i++)
            //    {
            //        if (PowerData[i] <= Convert.ToDouble(CalculationCodition[keyvalue][0]))
            //        {
            //            XDataArray.Add(CurrentData[i]);
            //            YDataArray.Add(RearPowerData[i]);
            //        }
            //    }
            //    List<double> D1Array = new List<double>();
            //    D1Array = D1(XDataArray, YDataArray);
            //    List<double> D2Array = new List<double>();
            //    D2Array = D1(XDataArray, D1Array);
            //    CalculationItem[keyvalue] = Math.Round(XDataArray[D2Array.IndexOf(D2Array.Max())], 3);

            //    for (int i = 0; i < CurrentData.Count; i++)
            //    {
            //        if (CurrentData[i] >= CalculationItem[keyvalue])
            //        {
            //            CalculationItem[keyvalue1] = VoltageData[i];
            //            CalculationItem[keyvalue2] = PowerData[i];
            //            break;
            //        }
            //    }
            //    CalculationItem[keyvalue] = TestItemCorrelation(keyvalue, CalculationItem[keyvalue]);
            //    CalculationItem[keyvalue1] = TestItemCorrelation(keyvalue1, CalculationItem[keyvalue1]);
            //    CalculationItem[keyvalue2] = TestItemCorrelation(keyvalue2, CalculationItem[keyvalue2]);
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue, CalculationItem[keyvalue].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue1, CalculationItem[keyvalue1].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue2, CalculationItem[keyvalue2].ToString("0.000"));
            //}
            //catch (Exception exp)
            //{
            //    //.LogInfor(exp.ToString(), Color.Red);

            //}
        }
        private void BIthN(string IndexStr)
        {
            //try
            //{
            //    string keyvalue = WorkType == DATAStation.RightStage ? TestItemName.Ith_bN.ToString() + IndexStr : TestItemName.Ith_bN.ToString() + IndexStr + FixString;
            //    string keyvalue1 = WorkType == DATAStation.RightStage ? TestItemName.Vth_bN.ToString() + IndexStr : TestItemName.Vth_bN.ToString() + IndexStr + FixString;
            //    string keyvalue2 = WorkType == DATAStation.RightStage ? TestItemName.Pth_bN.ToString() + IndexStr : TestItemName.Pth_bN.ToString() + IndexStr + FixString;
            //    List<string> Parameter = CalculationCodition[keyvalue];
            //    CalculationItem[keyvalue] = -9999;
            //    CalculationItem[keyvalue1] = -9999;
            //    CalculationItem[keyvalue2] = -9999;

            //    List<double> XDataArray = new List<double>();
            //    List<double> YDataArray = new List<double>();
            //    for (int i = 0; i < RearPowerData.Count; i++)
            //    {
            //        XDataArray.Add(CurrentData[i]);
            //        YDataArray.Add(RearPowerData[i]);
            //    }
            //    List<double> D1Array = new List<double>();
            //    D1Array = D1(XDataArray, YDataArray);

            //    double SEN = D1Array.Max() / Convert.ToDouble(CalculationCodition[keyvalue][0]);
            //    for (int i = 0; i < D1Array.Count; i++)
            //    {
            //        if (D1Array[i] >= SEN)
            //        {
            //            CalculationItem[keyvalue] = XDataArray[i];
            //            break;
            //        }
            //    }

            //    for (int i = 0; i < CurrentData.Count; i++)
            //    {
            //        if (CurrentData[i] >= CalculationItem[keyvalue])
            //        {
            //            CalculationItem[keyvalue1] = VoltageData[i];
            //            CalculationItem[keyvalue2] = PowerData[i];
            //            break;
            //        }
            //    }
            //    CalculationItem[keyvalue] = TestItemCorrelation(keyvalue, CalculationItem[keyvalue]);
            //    CalculationItem[keyvalue1] = TestItemCorrelation(keyvalue1, CalculationItem[keyvalue1]);
            //    CalculationItem[keyvalue2] = TestItemCorrelation(keyvalue2, CalculationItem[keyvalue2]);
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue, CalculationItem[keyvalue].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue1, CalculationItem[keyvalue1].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, keyvalue2, CalculationItem[keyvalue2].ToString("0.000"));
            //}
            //catch (Exception exp)
            //{
            //    //.LogInfor(exp.ToString(), Color.Red);

            //}
        }
        private void BIopVop(string IndexStr)
        {
            string Iop1 = WorkType == DATAStation.RightStage ? TestItemName.Iop_b.ToString() + IndexStr : TestItemName.Iop_b.ToString() + IndexStr + FixString;

            string Vop1 = WorkType == DATAStation.RightStage ? TestItemName.Vop_b.ToString() + IndexStr : TestItemName.Vop_b.ToString() + IndexStr + FixString;

            try
            {
                CalculationItem[Iop1] = -9999;
                CalculationItem[Vop1] = -9999;

                double FP1 = Convert.ToDouble(CalculationCodition[Iop1][0]);

                for (int i = 0; i < RearPowerData.Count; i++)
                {
                    if (RearPowerData[i] >= FP1)
                    {
                        CalculationItem[Iop1] = CurrentData[i];
                        CalculationItem[Vop1] = VoltageData[i];
                        break;
                    }
                }
                CalculationItem[Iop1] = TestItemCorrelation(Iop1, CalculationItem[Iop1]);
                CalculationItem[Vop1] = TestItemCorrelation(Vop1, CalculationItem[Vop1]);
                GlobalTool.UpdateReslutToView(WorkType, Iop1, CalculationItem[Iop1].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Vop1, CalculationItem[Vop1].ToString("0.000"));
            }
            catch (Exception exp)
            {
                //.LogInfor(exp.ToString(), Color.Red);

            }

        }
        private void BPmaxIsatImax(string IndexStr)
        {
            try
            {
                string Pmax1 = WorkType == DATAStation.RightStage ? TestItemName.Pmax_b.ToString() + IndexStr : TestItemName.Pmax_b.ToString() + IndexStr + FixString;
                string Isat1 = WorkType == DATAStation.RightStage ? TestItemName.Isat_b.ToString() + IndexStr : TestItemName.Isat_b.ToString() + IndexStr + FixString;
                string Imax1 = WorkType == DATAStation.RightStage ? TestItemName.Imax_b.ToString() + IndexStr : TestItemName.Imax_b.ToString() + IndexStr + FixString;
                CalculationItem[Pmax1] = -9999;
                CalculationItem[Isat1] = -9999;
                CalculationItem[Imax1] = -9999;

                CalculationItem[Pmax1] = RearPowerData.Max();
                CalculationItem[Isat1] = CurrentData[RearPowerData.IndexOf(RearPowerData.Max())];
                CalculationItem[Imax1] = CurrentData.Max();
                CalculationItem[Pmax1] = TestItemCorrelation(Pmax1, CalculationItem[Pmax1]);
                CalculationItem[Isat1] = TestItemCorrelation(Isat1, CalculationItem[Isat1]);
                CalculationItem[Imax1] = TestItemCorrelation(Imax1, CalculationItem[Imax1]);
                GlobalTool.UpdateReslutToView(WorkType, Pmax1, CalculationItem[Pmax1].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Isat1, CalculationItem[Isat1].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, Imax1, CalculationItem[Imax1].ToString("0.000"));
            }
            catch (Exception exp)
            {
                //.LogInfor(exp.ToString(), Color.Red);

            }
        }

        private void BPx1BPx2BPx3(string IndexStr)
        {
            string BPx1 = WorkType == DATAStation.RightStage ? TestItemName.BPx1.ToString() + IndexStr : TestItemName.BPx1.ToString() + IndexStr + FixString;

            string BPx2 = WorkType == DATAStation.RightStage ? TestItemName.BPx2.ToString() + IndexStr : TestItemName.BPx2.ToString() + IndexStr + FixString;

            string BPx3 = WorkType == DATAStation.RightStage ? TestItemName.BPx3.ToString() + IndexStr : TestItemName.BPx3.ToString() + IndexStr + FixString;
            try
            {
                CalculationItem[BPx1] = -9999;
                CalculationItem[BPx2] = -9999;
                CalculationItem[BPx3] = -9999;
                double FP1 = Convert.ToDouble(CalculationCodition[BPx1][0]);
                double FP2 = Convert.ToDouble(CalculationCodition[BPx2][0]);
                double FP3 = Convert.ToDouble(CalculationCodition[BPx3][0]);
                if (CalculationItem.ContainsKey(CalculationCodition[BPx1][1]))
                {
                    //if (IsRefIth == false)
                    //{
                    //    FP1 = FP1 + CalculationItem[CalculationCodition[BPx1][1]];
                    //}
                    //else
                    //{
                    //    FP1 = FP1 + CalculationItem[CalculationCodition[BPx1][1]] + RefIth;
                    //}

                    FP1 = FP1 + CalNewCorrIth(IndexStr);
                }
                if (CalculationItem.ContainsKey(CalculationCodition[BPx2][1]))
                {
                    FP2 = FP2 + CalNewCorrIth(IndexStr);
                }
                if (CalculationItem.ContainsKey(CalculationCodition[BPx3][1]))
                {
                    FP3 = FP3 + CalNewCorrIth(IndexStr);
                }
                for (int i = 0; i < CurrentData.Count; i++)
                {
                    if (CurrentData[i] >= FP1)
                    {
                        CalculationItem[BPx1] = RearPowerData[i];

                        break;
                    }
                }
                for (int i = 0; i < CurrentData.Count; i++)
                {
                    if (CurrentData[i] >= FP2)
                    {
                        CalculationItem[BPx2] = RearPowerData[i];

                        break;
                    }
                }
                for (int i = 0; i < CurrentData.Count; i++)
                {
                    if (CurrentData[i] >= FP3)
                    {
                        CalculationItem[BPx3] = RearPowerData[i];

                        break;
                    }
                }
                CalculationItem[BPx1] = TestItemCorrelation(BPx1, CalculationItem[BPx1]);
                CalculationItem[BPx2] = TestItemCorrelation(BPx2, CalculationItem[BPx2]);
                CalculationItem[BPx3] = TestItemCorrelation(BPx3, CalculationItem[BPx3]);
                GlobalTool.UpdateReslutToView(WorkType, BPx1, CalculationItem[BPx1].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, BPx2, CalculationItem[BPx2].ToString("0.000"));
                GlobalTool.UpdateReslutToView(WorkType, BPx3, CalculationItem[BPx3].ToString("0.000"));
            }
            catch
            { }
        }

        private void BKink1(string IndexStr)
        {
            //try
            //{
            //    string BKink1 = WorkType == DATAStation.RightStage ? TestItemName.BKink1.ToString() + IndexStr : TestItemName.BKink1.ToString() + IndexStr + FixString;
            //    string Ith = WorkType == DATAStation.RightStage ? TestItemName.Ith_B2P.ToString() + IndexStr : TestItemName.Ith_B2P.ToString() + IndexStr + FixString;

            //    double P = Convert.ToDouble(CalculationCodition[BKink1][0]);
            //    double If1 = Convert.ToDouble(CalculationCodition[BKink1][1]);
            //    double If2 = Convert.ToDouble(CalculationCodition[BKink1][2]);
            //    CalculationItem[BKink1] = -9999;
            //    List<double> PLst = new List<double>();
            //    List<double> CLst = new List<double>();
            //    double C1 = 0;
            //    double C2 = 0;
            //    double S1 = 0;
            //    double S2 = 0;
            //    for (int i = 0; i < RearPowerData.Count; i++)
            //    {
            //        if (RearPowerData[i] >= P)
            //        {
            //            C1 = CurrentData[i];
            //            break;
            //        }
            //    }
            //    S1 = SeList[CurrentData.IndexOf(C1)];
            //    for (int I = 0; I < CurrentData.Count; I++)
            //    {
            //        if (CurrentData[I] >= If2 + CalculationItem[Ith])
            //        {
            //            S2 = SeList[I];
            //            C2 = CurrentData[I];
            //            break;
            //        }
            //    }

            //    double K = (S2 - S1) / (C2 - C1);
            //    double B = S2 - C2 * K;
            //    List<double> DIS = new List<double>();
            //    List<double> SelstTmp = new List<double>();
            //    for (int i = 0; i < CurrentData.Count; i++)
            //    {
            //        if (CurrentData[i] >= If1 + CalculationItem[Ith])
            //        {
            //            SelstTmp.Add(SeList[i]);
            //            break;
            //        }
            //    }
            //    for (int i = 0; i < SeList.Count; i++)
            //    {
            //        DIS.Add((CurrentData[i] * K + B) - SeList[i]);
            //    }
            //    try
            //    {
            //        if (DIS.Min() == 0)
            //        {
            //            double SeMax = SelstTmp.Max();
            //            double Se0 = SeList[DIS.IndexOf(DIS.Min())];
            //            CalculationItem[BKink1] = SeMax * 100 / Se0;
            //            if (!(CalculationItem[BKink1] < 999.9 & CalculationItem[BKink1] > 0))
            //                CalculationItem[BKink1] = 999.9;
            //            CalculationItem[BKink1] = TestItemCorrelation(BKink1, CalculationItem[BKink1]);
            //            GlobalTool.UpdateReslutToView(WorkType, BKink1, CalculationItem[BKink1].ToString("0.000"));
            //        }
            //        else
            //        {
            //            CalculationItem[BKink1] = 0;
            //            CalculationItem[BKink1] = TestItemCorrelation(BKink1, CalculationItem[BKink1]);
            //            GlobalTool.UpdateReslutToView(WorkType, BKink1, CalculationItem[BKink1].ToString("0.000"));
            //        }
            //    }
            //    catch
            //    {
            //        CalculationItem[BKink1] = 0;
            //        CalculationItem[BKink1] = TestItemCorrelation(BKink1, CalculationItem[BKink1]);
            //        GlobalTool.UpdateReslutToView(WorkType, BKink1, CalculationItem[BKink1].ToString("0.000"));
            //    }
            //}
            //catch (Exception exp)
            //{
            //}
        }
        private void BKink2(string IndexStr)
        {
            //try
            //{
            //    string BKink2 = WorkType == DATAStation.RightStage ? TestItemName.BKink2.ToString() + IndexStr : TestItemName.BKink2.ToString() + IndexStr + FixString;
            //    string Ith = WorkType == DATAStation.RightStage ? TestItemName.Ith_B2P.ToString() + IndexStr : TestItemName.Ith_B2P.ToString() + IndexStr + FixString;
            //    string BPK = WorkType == DATAStation.RightStage ? TestItemName.BPk2.ToString() + IndexStr : TestItemName.BPk2.ToString() + IndexStr + FixString;
            //    string BIK = WorkType == DATAStation.RightStage ? TestItemName.BIk2.ToString() + IndexStr : TestItemName.BIk2.ToString() + IndexStr + FixString;
            //    CalculationItem[BPK] = -9999;
            //    CalculationItem[BIK] = -9999;

            //    double If1 = Convert.ToDouble(CalculationCodition[BKink2][0]);
            //    double If2 = Convert.ToDouble(CalculationCodition[BKink2][1]);
            //    double Xk = Convert.ToDouble(CalculationCodition[BKink2][2]);

            //    try
            //    {
            //        double ith1 = 0;
            //        double ith2 = 0;
            //        string ithModel = CalculationCodition[BKink2][3];

            //        if (ithModel.ToLower() == "ith2")
            //        {
            //            ith1 = CalNewCorrIth(IndexStr);
            //            ith2 = CalNewCorrIth(IndexStr);
            //        }
            //        else
            //        {
            //            ith1 = CalNewCorrIth(IndexStr);
            //        }

            //        If1 += ith1;
            //        If2 += ith2;
            //    }
            //    catch { }

            //    #region KINK2
            //    CalculationItem[BKink2] = -9999;
            //    List<double> SelstTmp = new List<double>();
            //    List<double> ClstTmp = new List<double>();
            //    for (int i = 0; i < CurrentData.Count; i++)
            //    {
            //        if (CurrentData[i] >= If1 && CurrentData[i] <= If2)
            //        {
            //            SelstTmp.Add(SeList[i]);
            //            ClstTmp.Add(CurrentData[i]);
            //        }
            //    }
            //    double Sep = 0;
            //    for (int i = 0; i < CurrentData.Count; i++)
            //    {
            //        if (CurrentData[i] >= If1)
            //        {
            //            Sep = SeList[i];
            //            break;
            //        }
            //    }
            //    double[] res = MathNet.Numerics.Fit.Polynomial(ClstTmp.ToArray(), SelstTmp.ToArray(), 2);
            //    List<double> deltalSe = new List<double>();
            //    for (int i = 0; i < SelstTmp.Count; i++)
            //    {
            //        deltalSe.Add(SelstTmp[i] - (res[2] * ClstTmp[i] * ClstTmp[i] + res[1] * ClstTmp[i] + res[0]));
            //    }

            //    CalculationItem[BKink2] = 100 * (deltalSe.Max() - deltalSe.Min()) / Sep;

            //    if (double.IsNaN(CalculationItem[BKink2]))
            //    {
            //        CalculationItem[BKink2] = 999.9;
            //    }
            //    else
            //    {
            //        if (!(CalculationItem[BKink2] > 0 && CalculationItem[BKink2] < 999.9))
            //        {
            //            CalculationItem[BKink2] = 999.9;
            //        }
            //    }
            //    CalculationItem[BKink2] = TestItemCorrelation(BKink2, CalculationItem[BKink2]);
            //    GlobalTool.UpdateReslutToView(WorkType, BKink2, CalculationItem[BKink2].ToString("0.000"));

            //    #endregion

            //    #region PK/IK
            //    double SepMax = Sep * (1 + Xk / 100);
            //    double SepMin = Sep * (1 - Xk / 100);
            //    deltalSe = deltalSe.ToArray().Select(e => (e + Sep)).ToList();
            //    double IKvAlue = 0;
            //    if (deltalSe.Max() > SepMax)
            //    {
            //        for (int i = 0; i < deltalSe.Count; i++)
            //        {
            //            if (deltalSe[i] >= SepMax)
            //            {
            //                IKvAlue = ClstTmp[i];
            //                break;
            //            }
            //        }
            //        double PKValue = PowerData[CurrentData.IndexOf(IKvAlue)];
            //        CalculationItem[BPK] = PKValue;
            //        CalculationItem[BIK] = IKvAlue;
            //        CalculationItem[BPK] = TestItemCorrelation(BPK, CalculationItem[BPK]);
            //        CalculationItem[BIK] = TestItemCorrelation(BIK, CalculationItem[BIK]);
            //        GlobalTool.UpdateReslutToView(WorkType, BIK, CalculationItem[BIK].ToString("0.000"));
            //        GlobalTool.UpdateReslutToView(WorkType, BPK, CalculationItem[BPK].ToString("0.000"));
            //    }
            //    else
            //    {
            //        IKvAlue = CurrentData.Max();
            //        double PKValue = PowerData[CurrentData.IndexOf(IKvAlue)];
            //        CalculationItem[BPK] = PKValue;
            //        CalculationItem[BIK] = IKvAlue;
            //        CalculationItem[BPK] = TestItemCorrelation(BPK, CalculationItem[BPK]);
            //        CalculationItem[BIK] = TestItemCorrelation(BIK, CalculationItem[BIK]);
            //        GlobalTool.UpdateReslutToView(WorkType, BIK, CalculationItem[BIK].ToString("0.000"));
            //        GlobalTool.UpdateReslutToView(WorkType, BPK, CalculationItem[BPK].ToString("0.000"));
            //    }

            //    #endregion


            //}
            //catch (Exception exp)
            //{
            //}
        }

        private void BKink3(string IndexStr)
        {
            //try
            //{
            //    string BKink3 = WorkType == DATAStation.RightStage ? TestItemName.BKink3.ToString() + IndexStr : TestItemName.BKink3.ToString() + IndexStr + FixString;
            //    string Ith = WorkType == DATAStation.RightStage ? TestItemName.Ith2P.ToString() + IndexStr : TestItemName.Ith2P.ToString() + IndexStr + FixString;
            //    string IK = WorkType == DATAStation.RightStage ? TestItemName.BIk3.ToString() + IndexStr : TestItemName.BIk3.ToString() + IndexStr + FixString;
            //    CalculationItem[IK] = -9999;
            //    double If1 = Convert.ToDouble(CalculationCodition[BKink3][0]);
            //    double If2 = Convert.ToDouble(CalculationCodition[BKink3][1]);

            //    try
            //    {
            //        double ith1 = 0;
            //        double ith2 = 0;
            //        string ithModel = CalculationCodition[BKink3][3];

            //        if (ithModel.ToLower() == "ith2")
            //        {
            //            ith1 = CalNewCorrIth(IndexStr);
            //            ith2 = CalNewCorrIth(IndexStr);
            //        }
            //        else
            //        {
            //            ith1 = CalNewCorrIth(IndexStr);
            //        }

            //        If1 += ith1;
            //        If2 += ith2;
            //    }
            //    catch { }

            //    #region KINK3
            //    CalculationItem[BKink3] = -9999;
            //    List<double> SelstTmp = new List<double>();
            //    List<double> ClstTmp = new List<double>();
            //    List<double> PoTmp = new List<double>();
            //    for (int i = 0; i < CurrentData.Count; i++)
            //    {
            //        if (CurrentData[i] >= If1 && CurrentData[i] <= If2)
            //        {
            //            SelstTmp.Add(BackSeList[i]);
            //            ClstTmp.Add(CurrentData[i]);
            //            PoTmp.Add(RearPowerData[i]);
            //        }
            //    }

            //    List<double> deltalSe = new List<double>();
            //    List<double> SeNewLine = new List<double>();
            //    string count = "2";
            //    try
            //    {
            //        count = CalculationCodition[BKink3][4];
            //    }
            //    catch
            //    {
            //    }

            //    if (count == "4")
            //    {
            //        double[] res = MathNet.Numerics.Fit.Polynomial(ClstTmp.ToArray(), SelstTmp.ToArray(), 4);
            //        for (int i = 0; i < SelstTmp.Count; i++)
            //        {
            //            var val = res[4] * ClstTmp[i] * ClstTmp[i] * ClstTmp[i] * ClstTmp[i] +
            //                      res[3] * ClstTmp[i] * ClstTmp[i] * ClstTmp[i] +
            //                      res[2] * ClstTmp[i] * ClstTmp[i] +
            //                      res[1] * ClstTmp[i] +
            //                      res[0];
            //            deltalSe.Add(Math.Abs(SelstTmp[i] - val));
            //            SeNewLine.Add(val);
            //        }
            //    }
            //    else
            //    {
            //        double[] res = MathNet.Numerics.Fit.Polynomial(ClstTmp.ToArray(), SelstTmp.ToArray(), 2);
            //        for (int i = 0; i < SelstTmp.Count; i++)
            //        {
            //            var val = res[2] * ClstTmp[i] * ClstTmp[i] + res[1] * ClstTmp[i] + res[0];
            //            deltalSe.Add(Math.Abs(SelstTmp[i] - val));
            //            SeNewLine.Add(val);
            //        }
            //    }


            //    int index = deltalSe.IndexOf(deltalSe.Max());
            //    CalculationItem[BKink3] = 100 * (deltalSe.Max() / SeNewLine[index]);
            //    if (double.IsNaN(CalculationItem[BKink3]))
            //    {
            //        CalculationItem[BKink3] = 999.9;
            //    }
            //    else
            //    {
            //        if (!(CalculationItem[BKink3] > 0 && CalculationItem[BKink3] < 999.9))
            //        {
            //            CalculationItem[BKink3] = 999.9;
            //        }
            //    }
            //    CalculationItem[BKink3] = TestItemCorrelation(BKink3, CalculationItem[BKink3]);
            //    GlobalTool.UpdateReslutToView(WorkType, BKink3, CalculationItem[BKink3].ToString("0.000"));

            //    CalculationItem[IK] = ClstTmp[index];
            //    CalculationItem[IK] = TestItemCorrelation(IK, CalculationItem[IK]);
            //    GlobalTool.UpdateReslutToView(WorkType, IK, CalculationItem[IK].ToString("0.000"));

            //    #endregion
            //}
            //catch (Exception exp)
            //{
            //}
        }


        #endregion

        #region SOA Sweep
        public void SOATestCal(int Index)
        {
            //string Indexstr = "";
            //if (Index != 1) Indexstr = Index.ToString();
            //string fixStr = FixString;
            //if (WorkType == DATAStation.RightStage)
            //    fixStr = "";
            //string pf1 = TestItemName.SOA_Pf1 + Indexstr + fixStr;
            //string pf2 = TestItemName.SOA_Pf2 + Indexstr + fixStr;
            //string pf3 = TestItemName.SOA_Pf3 + Indexstr + fixStr;
            //string pf4 = TestItemName.SOA_Pf4 + Indexstr + fixStr;
            //SOA_Pf(pf1);
            //SOA_Pf(pf2);
            //SOA_Pf(pf3);
            //SOA_Pf(pf4);
            //string bpf1 = TestItemName.SOA_BPf1 + Indexstr + fixStr;
            //string bpf2 = TestItemName.SOA_BPf2 + Indexstr + fixStr;
            //string bpf3 = TestItemName.SOA_BPf3 + Indexstr + fixStr;
            //string bpf4 = TestItemName.SOA_BPf4 + Indexstr + fixStr;
            //SOA_BPf(bpf1);
            //SOA_BPf(bpf2);
            //SOA_BPf(bpf3);
            //SOA_BPf(bpf4);
            //string vf1 = TestItemName.SOA_Vf1 + Indexstr + fixStr;
            //string vf2 = TestItemName.SOA_Vf2 + Indexstr + fixStr;
            //string vf3 = TestItemName.SOA_Vf3 + Indexstr + fixStr;
            //string vf4 = TestItemName.SOA_Vf4 + Indexstr + fixStr;
            //SOA_Vf(vf1);
            //SOA_Vf(vf2);
            //SOA_Vf(vf3);
            //SOA_Vf(vf4);
            //string rs = TestItemName.SOA_Rs + Indexstr + fixStr;
            //string se = TestItemName.SOA_SE + Indexstr + fixStr;

            //SOA_Rs(rs);
            //SOA_SE(se);
            //SOA_PmaxIsat(Indexstr);
        }
        private void SOA_Vf(string Item)
        {
            try
            {
                double targetVal1 = Convert.ToDouble(CalculationCodition[Item][0]);
                CalculationItem[Item] = -9999;
                if (CalculationCodition[Item][1] == "Po")
                {
                    int index = IndexOfValue(SOA_PowerData, targetVal1);
                    CalculationItem[Item] = SOA_VoltageData[index];
                }
                else
                {
                    int index = IndexOfValue(SOA_CurrentData, targetVal1);
                    CalculationItem[Item] = SOA_VoltageData[index];
                }

                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));

            }
            catch (Exception exp)
            {

            }

        }
        private int IndexOfValue(List<double> DataList, double val)
        {
            int index = 0;
            double dist = 9999;

            for (int i = 0; i < DataList.Count; i++)
            {
                if (Math.Abs(DataList[i] - val) < dist)
                {
                    dist = Math.Abs(DataList[i] - val);
                    index = i;
                }
            }

            return index;
        }
        private void SOA_Pf(string Item)
        {
            try
            {
                double targetVal1 = Convert.ToDouble(CalculationCodition[Item][0]);
                CalculationItem[Item] = -9999;
                if (CalculationCodition[Item][1] == "Po")
                {
                    int index = IndexOfValue(SOA_PowerData, targetVal1);
                    CalculationItem[Item] = SOA_PowerData[index];
                }
                else
                {
                    int index = IndexOfValue(SOA_CurrentData, targetVal1);
                    CalculationItem[Item] = SOA_PowerData[index];
                }

                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));

            }
            catch (Exception exp)
            {

            }
        }
        private void SOA_BPf(string Item)
        {
            try
            {
                double targetVal1 = Convert.ToDouble(CalculationCodition[Item][0]);
                CalculationItem[Item] = -9999;
                if (CalculationCodition[Item][1] == "Po")
                {
                    int index = IndexOfValue(SOA_PowerData, targetVal1);
                    CalculationItem[Item] = SOA_RearPowerData[index];
                }
                else
                {
                    int index = IndexOfValue(SOA_CurrentData, targetVal1);
                    CalculationItem[Item] = SOA_RearPowerData[index];
                }

                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));

            }
            catch (Exception exp)
            {

            }
        }
        private void SOA_PmaxIsat(string Indexstr)
        {
            //try
            //{
            //    string Pmax = WorkType == DATAStation.RightStage ? TestItemName.SOA_Pmax.ToString() + Indexstr : TestItemName.SOA_Pmax.ToString() + Indexstr + FixString;
            //    string Isat = WorkType == DATAStation.RightStage ? TestItemName.SOA_Isat.ToString() + Indexstr : TestItemName.SOA_Isat.ToString() + Indexstr + FixString;
            //    CalculationItem[Pmax] = -9999;
            //    CalculationItem[Isat] = -9999;

            //    CalculationItem[Pmax] = SOA_PowerData.Max();
            //    CalculationItem[Isat] = SOA_CurrentData[SOA_PowerData.IndexOf(SOA_PowerData.Max())];

            //    CalculationItem[Pmax] = TestItemCorrelation(Pmax, CalculationItem[Pmax]);
            //    CalculationItem[Isat] = TestItemCorrelation(Isat, CalculationItem[Isat]);

            //    GlobalTool.UpdateReslutToView(WorkType, Pmax, CalculationItem[Pmax].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Isat, CalculationItem[Isat].ToString("0.000"));

            //}
            //catch (Exception exp)
            //{
            //    //GlobalTool.LogView.LogInfor(exp.ToString(), Color.Red);

            //}
        }
        private void SOA_Rs(string Item)
        {
            try
            {
                // if (!CalItemIsTest[Item]) return;
                CalculationItem[Item] = -9999;
                double FP1 = Convert.ToDouble(CalculationCodition[Item][0]);
                double FP12 = Convert.ToDouble(CalculationCodition[Item][1]);
                string CalMode1 = "2Point";
                try
                {
                    CalMode1 = CalculationCodition[Item][3];
                }
                catch
                { }
                double V1 = 0;
                double V2 = 0;
                double I1 = 0;
                double I2 = 0;

                if (CalMode1 == "2Point" || CalMode1 == "")
                {
                    #region 两点法
                    if (CalculationCodition[Item][2] == "Po")
                    {
                        for (int i = 0; i < SOA_PowerData.Count; i++)
                        {
                            if (SOA_PowerData[i] >= FP1)
                            {
                                V1 = SOA_VoltageData[i];
                                I1 = SOA_CurrentData[i];
                                break;
                            }
                        }
                        for (int i = 0; i < SOA_PowerData.Count; i++)
                        {
                            if (SOA_PowerData[i] >= FP12)
                            {
                                V2 = SOA_VoltageData[i];
                                I2 = SOA_CurrentData[i];
                                break;
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < SOA_CurrentData.Count; i++)
                        {
                            if (SOA_CurrentData[i] >= FP1)
                            {
                                V1 = SOA_VoltageData[i];
                                I1 = SOA_CurrentData[i];
                                break;
                            }
                        }
                        for (int i = 0; i < SOA_CurrentData.Count; i++)
                        {
                            if (SOA_CurrentData[i] >= FP12)
                            {
                                V2 = SOA_VoltageData[i];
                                I2 = SOA_CurrentData[i];
                                break;
                            }
                        }
                    }
                    CalculationItem[Item] = Math.Abs((V1 - V2) / (I1 / 1000 - I2 / 1000));
                    if (double.IsNaN(CalculationItem[Item]))
                    {
                        CalculationItem[Item] = 300;
                    }
                    CalculationItem[Item] = TestItemCorrelation(Item, CalculationItem[Item]);
                    GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));
                    #endregion

                }
                else
                {
                    #region 线性拟合
                    List<double> cur = new List<double>();
                    List<double> vol = new List<double>();
                    if (CalculationCodition[Item][2] == "Po")
                    {
                        for (int i = 0; i < SOA_PowerData.Count; i++)
                        {
                            if (SOA_PowerData[i] >= FP1 && SOA_PowerData[i] <= FP12)
                            {
                                cur.Add(SOA_CurrentData[i]);
                                vol.Add(SOA_VoltageData[i]);
                            }
                            if (SOA_PowerData[i] > FP12) break;
                        }
                    }
                    else
                    {
                        for (int i = 0; i < SOA_CurrentData.Count; i++)
                        {
                            if (SOA_CurrentData[i] >= FP1 && SOA_CurrentData[i] <= FP12)
                            {
                                cur.Add(SOA_CurrentData[i]);
                                vol.Add(SOA_VoltageData[i]);
                            }
                            if (SOA_CurrentData[i] > FP12) break;
                        }
                    }
                    if (cur.Count >= 2)
                        CalculationItem[Item] = SimpleRegression.Fit(cur.ToArray(), vol.ToArray()).Item2 * 1000;
                    if (double.IsNaN(CalculationItem[Item]))
                    {
                        CalculationItem[Item] = 300;
                    }
                    CalculationItem[Item] = TestItemCorrelation(Item, CalculationItem[Item]);
                    GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));

                    #endregion
                }

            }
            catch (Exception exp)
            {
                ////GlobalTool.LogView.LogInfor(exp.ToString(), Color.Red);
            }
        }
        private void SOA_SE(string Item)
        {
            //try
            //{
            //    // if (!CalItemIsTest[Item]) return;
            //    CalculationItem[Item] = -9999;
            //    double FP1 = Convert.ToDouble(CalculationCodition[Item][0]);
            //    double FP2 = Convert.ToDouble(CalculationCodition[Item][1]);
            //    string CalMode1 = "2Point";
            //    try
            //    {
            //        CalMode1 = CalculationCodition[Item][3];
            //    }
            //    catch
            //    { }
            //    double P1 = 0;
            //    double P2 = 0;
            //    double I1 = 0;
            //    double I2 = 0;

            //    if (CalMode1 == "2Point" || CalMode1 == "")
            //    {
            //        #region 两点法
            //        if (CalculationCodition[Item][2] == "Po")
            //        {
            //            for (int i = 0; i < SOA_PowerData.Count; i++)
            //            {
            //                if (SOA_PowerData[i] >= FP1)
            //                {
            //                    P1 = SOA_PowerData[i];
            //                    I1 = SOA_CurrentData[i];
            //                    break;
            //                }
            //            }
            //            for (int i = 0; i < SOA_PowerData.Count; i++)
            //            {
            //                if (SOA_PowerData[i] >= FP2)
            //                {
            //                    P2 = SOA_VoltageData[i];
            //                    I2 = SOA_CurrentData[i];
            //                    break;
            //                }
            //            }
            //        }
            //        else
            //        {
            //            for (int i = 0; i < SOA_CurrentData.Count; i++)
            //            {
            //                if (SOA_CurrentData[i] >= FP1)
            //                {
            //                    P1 = SOA_PowerData[i];
            //                    I1 = SOA_CurrentData[i];
            //                    break;
            //                }
            //            }
            //            for (int i = 0; i < SOA_CurrentData.Count; i++)
            //            {
            //                if (SOA_CurrentData[i] >= FP2)
            //                {
            //                    P2 = SOA_PowerData[i];
            //                    I2 = SOA_CurrentData[i];
            //                    break;
            //                }
            //            }
            //        }
            //        CalculationItem[Item] = Math.Abs((P1 - P2) / (I1 / 1000 - I2 / 1000));
            //        if (double.IsNaN(CalculationItem[Item]))
            //        {
            //            CalculationItem[Item] = 300;
            //        }
            //        CalculationItem[Item] = TestItemCorrelation(Item, CalculationItem[Item]);
            //        GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));
            //        #endregion

            //    }
            //    else
            //    {
            //        #region 线性拟合
            //        List<double> cur = new List<double>();
            //        List<double> pow = new List<double>();
            //        if (CalculationCodition[Item][2] == "Po")
            //        {
            //            for (int i = 0; i < SOA_PowerData.Count; i++)
            //            {
            //                if (SOA_PowerData[i] >= FP1 && SOA_PowerData[i] <= FP2)
            //                {
            //                    cur.Add(SOA_CurrentData[i]);
            //                    pow.Add(SOA_PowerData[i]);
            //                }
            //                if (SOA_PowerData[i] > FP2) break;
            //            }
            //        }
            //        else
            //        {
            //            for (int i = 0; i < SOA_CurrentData.Count; i++)
            //            {
            //                if (SOA_CurrentData[i] >= FP1 && SOA_CurrentData[i] <= FP2)
            //                {
            //                    cur.Add(SOA_CurrentData[i]);
            //                    pow.Add(SOA_PowerData[i]);
            //                }
            //                if (SOA_CurrentData[i] > FP2) break;
            //            }
            //        }
            //        if (cur.Count >= 2)
            //            CalculationItem[Item] = SimpleRegression.Fit(cur.ToArray(), pow.ToArray()).Item2 * 1000;
            //        if (double.IsNaN(CalculationItem[Item]))
            //        {
            //            CalculationItem[Item] = 300;
            //        }
            //        CalculationItem[Item] = TestItemCorrelation(Item, CalculationItem[Item]);
            //        GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));

            //        #endregion
            //    }

            //}
            //catch (Exception exp)
            //{
            //    //GlobalTool.LogView.LogInfor(exp.ToString(), Color.Red);
            //}
        }
        #endregion

        #region PD_EA
        public void EATestCal(int Index)
        {
            //string Indexstr = "";
            //if (Index != 1) Indexstr = Index.ToString();
            //string suffix = (WorkType == DATAStation.RightStage ? Indexstr : Indexstr + FixString);

            //EA_Po1Po2Po3Po4Pos(Indexstr);
            //string RIpd1 = (WorkType == DATAStation.RightStage ? TestItemName.EA_RIpd1.ToString() + Indexstr : TestItemName.EA_RIpd1.ToString() + Indexstr + FixString);
            //string RIpd2 = (WorkType == DATAStation.RightStage ? TestItemName.EA_RIpd2.ToString() + Indexstr : TestItemName.EA_RIpd2.ToString() + Indexstr + FixString);

            //EA_RIpd(RIpd1, suffix);
            //EA_RIpd(RIpd2, suffix);


            //string DC_ER1 = (WorkType == DATAStation.RightStage ? TestItemName.DC_ER1.ToString() + Indexstr : TestItemName.DC_ER1.ToString() + Indexstr + FixString);
            //string DC_ER2 = (WorkType == DATAStation.RightStage ? TestItemName.DC_ER2.ToString() + Indexstr : TestItemName.DC_ER2.ToString() + Indexstr + FixString);
            //string DC_ER3 = (WorkType == DATAStation.RightStage ? TestItemName.DC_ER3.ToString() + Indexstr : TestItemName.DC_ER3.ToString() + Indexstr + FixString);
            //DC_ER(DC_ER1, suffix);
            //DC_ER(DC_ER2, suffix);
            //DC_ER(DC_ER3, suffix);

            //PD_DCER(Indexstr);
            //EA_Vinf(Indexstr);

            //string VX1 = WorkType == DATAStation.RightStage ? TestItemName.EA_VX1 + Indexstr : TestItemName.EA_VX1 + Indexstr + FixString;
            //string VX2 = WorkType == DATAStation.RightStage ? TestItemName.EA_VX2 + Indexstr : TestItemName.EA_VX2 + Indexstr + FixString;
            //string VX3 = WorkType == DATAStation.RightStage ? TestItemName.EA_VX3 + Indexstr : TestItemName.EA_VX3 + Indexstr + FixString;
            //EA_Vx_Att(VX1);
            //EA_Vx_Att(VX2);
            //EA_Vx_Att(VX3);

            //string DEX = WorkType == DATAStation.RightStage ? TestItemName.EA_DEX + Indexstr : TestItemName.EA_DEX + Indexstr + FixString;
            //EA_DEX(DEX);

            //string Vm1 = (WorkType == DATAStation.RightStage ? TestItemName.EA_Vm1 + Indexstr : TestItemName.EA_Vm1 + Indexstr + FixString);
            //string Vm2 = (WorkType == DATAStation.RightStage ? TestItemName.EA_Vm2 + Indexstr : TestItemName.EA_Vm2 + Indexstr + FixString);
            //string Vm3 = (WorkType == DATAStation.RightStage ? TestItemName.EA_Vm3 + Indexstr : TestItemName.EA_Vm3 + Indexstr + FixString);
            //string Vm4 = (WorkType == DATAStation.RightStage ? TestItemName.EA_Vm4 + Indexstr : TestItemName.EA_Vm4 + Indexstr + FixString);
            //EA_Vm(Vm1);
            //EA_Vm(Vm2);
            //EA_Vm(Vm3);
            //EA_Vm(Vm4);

            //EA_TE(Indexstr);

            //var EACal = EA_OMAMaxCal(Indexstr);
            //EA_OMACal(Indexstr, EACal);

            //EA_CurInflection(Indexstr);

            //string DCER_b1 = (WorkType == DATAStation.RightStage ? TestItemName.DCER_b1.ToString() + Indexstr : TestItemName.DCER_b1.ToString() + Indexstr + FixString);
            //string DCER_b2 = (WorkType == DATAStation.RightStage ? TestItemName.DCER_b2.ToString() + Indexstr : TestItemName.DCER_b2.ToString() + Indexstr + FixString);
            //string DCER_b3 = (WorkType == DATAStation.RightStage ? TestItemName.DCER_b3.ToString() + Indexstr : TestItemName.DCER_b3.ToString() + Indexstr + FixString);
            //DC_ER_BPo_V(DCER_b1);
            //DC_ER_BPo_V(DCER_b2);
            //DC_ER_BPo_V(DCER_b3);


        }
        private void PD_EACurrent(string Item)
        {
            try
            {
                CalculationItem[Item] = -9999;
                double targetVal1 = Convert.ToDouble(CalculationCodition[Item][0]);
                CalculationItem[Item] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EACurrentData);
                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));
            }
            catch (Exception exp)
            {
            }
        }

        public static double CalMPD_AT_M2V(List<double> VF_MPD_Current, List<double> VF_MPD_Volt)
        {
            try
            {
                double res = LinearInterpolationX(VF_MPD_Volt, VF_MPD_Current, -2);
                return res;
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor(ex.ToString(),ex.ToString(),Color.Red);
                return -99999;
            }
        }
        public static double CalMPD_Rs_MPD(List<double> VF_MPD_Current, List<double> VF_MPD_Volt)
        {
            try
            {
                double FP1 = 0.65;
                double FP2 = 0.85;

                List<double> CurrentLst = new List<double>();
                List<double> VoltList = new List<double>();
                for (int i = 0; i < VF_MPD_Volt.Count; i++)
                {
                    if (VF_MPD_Volt[i] >= FP1&& VF_MPD_Volt[i] <= FP2)
                    {
                        VoltList.Add(VF_MPD_Volt[i]);
                        CurrentLst.Add(VF_MPD_Current[i]);
                    }

                }
                var RS= SimpleRegression.Fit(CurrentLst.ToArray(), VoltList.ToArray()).Item2 * 1000; //SimpleRegression.Fit(CurrentLst.ToArray(), VoltList.ToArray());
                return RS;
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor(ex.ToString(), ex.ToString(), Color.Red);
                return -99999;
            }
        }


        public void EA_CurInflection(string Indexstr)
        {
            ////string fixStr = WorkType == DATAStation.RightStage ? Indexstr : Indexstr + FixString;
            ////try
            ////{
            ////    string CurMax = TestItemName.IpdMax.ToString() + fixStr;
            ////    CalculationItem[CurMax] = -9999;
            ////    CalculationItem[CurMax] = PD_EACurrentData.Max();
            ////    GlobalTool.UpdateReslutToView(WorkType, CurMax, CalculationItem[CurMax].ToString("0.000"));
            ////}
            ////catch (Exception exp)
            ////{
            ////}

            //try
            //{

            //    string VI = TestItemName.VIpdop.ToString() + fixStr;
            //    string PI = TestItemName.PIpdop.ToString() + fixStr;

            //    CalculationItem[VI] = -9999;
            //    CalculationItem[PI] = -9999;

            //    try
            //    {
            //        double Val1 = Convert.ToDouble(CalculationCodition[VI][0]);
            //        double Val2 = Convert.ToDouble(CalculationCodition[VI][1]);
            //        List<double> VoltList = new List<double>();
            //        List<double> PoList = new List<double>();
            //        List<double> CurList = new List<double>();
            //        for (int i = 0; i < PD_EAVoltageData.Count; i++)
            //        {
            //            if (Val1 >= Val2)
            //            {
            //                if (PD_EAVoltageData[i] >= Val2 && PD_EAVoltageData[i] <= Val1)
            //                {
            //                    VoltList.Add(PD_EAVoltageData[i] * 1000);
            //                    PoList.Add(PD_EAPowerData[i]);
            //                    CurList.Add(-1 * PD_EACurrentData[i]);
            //                }
            //            }
            //            else
            //            {
            //                if (PD_EAVoltageData[i] <= Val2 && PD_EAVoltageData[i] >= Val1)
            //                {
            //                    VoltList.Add(PD_EAVoltageData[i] * 1000);
            //                    PoList.Add(PD_EAPowerData[i]);
            //                    CurList.Add(-1 * PD_EACurrentData[i]);
            //                }
            //            }
            //        }

            //        List<double> dpdv1 = GlobalTool.CalculateDerivative(VoltList, CurList);
            //        int index0 = dpdv1.IndexOf(dpdv1.Max());

            //        double peakV = VoltList[index0];
            //        // double tempCur = CurList[index0];
            //        double tempPower = PoList[index0];
            //        double peakDpdv = dpdv1[index0];

            //        if (index0 > 0 && index0 < (dpdv1.Count - 1))
            //        {
            //            FindPeakPoint(VoltList[index0 - 1], dpdv1[index0 - 1], VoltList[index0],
            //                dpdv1[index0], VoltList[index0 + 1], dpdv1[index0 + 1],
            //                out peakV, out peakDpdv);
            //            double k = (PoList[index0 + 1] - PoList[index0 - 1]) / (VoltList[index0 + 1] - VoltList[index0 - 1]);
            //            tempPower = k * (peakV - VoltList[index0 - 1]) + PoList[index0 - 1];

            //        }
            //        CalculationItem[VI] = Math.Round(peakV / 1000, 3);
            //        CalculationItem[PI] = Math.Round(tempPower, 3);
            //    }
            //    catch (Exception e)
            //    {
            //    }
            //    GlobalTool.UpdateReslutToView(WorkType, VI, CalculationItem[VI].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, PI, CalculationItem[PI].ToString("0.000"));

            //}
            //catch (Exception exp)
            //{
            //}
        }


        private void PD_EAPower(string Item)
        {
            try
            {
                CalculationItem[Item] = -9999;
                double targetVal1 = Convert.ToDouble(CalculationCodition[Item][0]);
                CalculationItem[Item] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EAPowerData);
                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));
            }
            catch (Exception exp)
            {
            }
        }

        private void DC_ER(string Item, string suffix)
        {
            try
            {
                CalculationItem[Item] = -9999;
                try
                {

                    string Item1 = GlobalTool.GetUserTestNameKey(CalculationCodition[Item][0] + YjSuffix) + suffix;
                    string Item2 = GlobalTool.GetUserTestNameKey(CalculationCodition[Item][1] + YjSuffix) + suffix;

                    if (CalculationItem.ContainsKey(Item1) && CalculationItem.ContainsKey(Item2))
                    {
                        double ErValue1 = CalculationItem[Item1];
                        double ErValue2 = CalculationItem[Item2];

                        ErValue1 = GlobalTool.GetCompensationValue(Item1, ErValue1, WstStation);
                        ErValue2 = GlobalTool.GetCompensationValue(Item2, ErValue2, WstStation);

                        string offset = CalculationCodition[Item][2];
                        if (offset.ToUpper() == "TRUE")
                        {
                            string Item3 = GlobalTool.GetUserTestNameKey(CalculationCodition[Item][3] + YjSuffix) + suffix;
                            if (CalculationItem.ContainsKey(Item3))
                            {
                                double ErValue3 = CalculationItem[Item3];
                                ErValue3 = GlobalTool.GetCompensationValue(Item3, ErValue3, WstStation);
                                ErValue1 -= ErValue3;
                                ErValue2 -= ErValue3;
                            }
                        }
                        CalculationItem[Item] = Math.Round(10 * Math.Log10(ErValue1 / ErValue2), 1);
                    }
                }
                catch (Exception e)
                {
                }
                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.###"));
            }
            catch (Exception exp)
            {
            }
        }


        private void DC_ER_V(string Item)
        {
            try
            {
                CalculationItem[Item] = -9999;
                try
                {
                    double targetVal1 = Convert.ToDouble(CalculationCodition[Item][0]);
                    double targetVal2 = Convert.ToDouble(CalculationCodition[Item][1]);
                    var ErValue1 = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EAPowerData);
                    var ErValue2 = GetTargetValueByIndex(PD_EAVoltageData, targetVal2, PD_EAPowerData);
                    string offset = CalculationCodition[Item][2];
                    if (offset.ToUpper() == "TRUE")
                    {
                        double targetVal3 = Convert.ToDouble(CalculationCodition[Item][3]);
                        var ErValue3 = GetTargetValueByIndex(PD_EAVoltageData, targetVal3, PD_EAPowerData);

                        ErValue1 -= ErValue3;
                        ErValue2 -= ErValue3;
                    }
                    CalculationItem[Item] = 10 * Math.Log10(ErValue1 / ErValue2);
                }
                catch (Exception e)
                {
                }
                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));
            }
            catch (Exception exp)
            {
            }
        }

        private void DC_ER_BPo_V(string Item)
        {
            try
            {
                CalculationItem[Item] = -9999;
                try
                {
                    double targetVal1 = Convert.ToDouble(CalculationCodition[Item][0]);
                    double targetVal2 = Convert.ToDouble(CalculationCodition[Item][1]);
                    var ErValue1 = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EARearPowerData);
                    var ErValue2 = GetTargetValueByIndex(PD_EAVoltageData, targetVal2, PD_EARearPowerData);
                    string offset = CalculationCodition[Item][2];
                    if (offset.ToUpper() == "TRUE")
                    {
                        double targetVal3 = Convert.ToDouble(CalculationCodition[Item][3]);
                        var ErValue3 = GetTargetValueByIndex(PD_EAVoltageData, targetVal3, PD_EARearPowerData);

                        ErValue1 -= ErValue3;
                        ErValue2 -= ErValue3;
                    }
                    CalculationItem[Item] = 10 * Math.Log10(ErValue1 / ErValue2);
                }
                catch (Exception e)
                {
                }
                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));
            }
            catch (Exception exp)
            {
            }
        }

        private void PD_EARearPower(string Item)
        {
            try
            {
                CalculationItem[Item] = -9999;
                double targetVal1 = Convert.ToDouble(CalculationCodition[Item][0]);
                CalculationItem[Item] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EARearPowerData);
                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));
            }
            catch (Exception exp)
            {
            }
        }
        private void PD_DCER(string Indexstr)
        {
            //try
            //{
            //    string PD_DCER = (WorkType == DATAStation.RightStage ? TestItemName.PD_EA_DCER.ToString() + Indexstr : TestItemName.PD_EA_DCER.ToString() + Indexstr + FixString); ;
            //    CalculationItem[PD_DCER] = -9999;
            //    CalculationItem[PD_DCER] = 10 * Math.Log10(PD_EAPowerData.Max() / PD_EAPowerData.Min());
            //    GlobalTool.UpdateReslutToView(WorkType, PD_DCER, CalculationItem[PD_DCER].ToString("0.000"));
            //}
            //catch (Exception exp)
            //{
            //}
        }

        public void EA_Vinf(string Indexstr)
        {
            try
            {
                //string fixStr = WorkType == DATAStation.RightStage ? Indexstr : Indexstr + FixString;
                //string Vinf = TestItemName.EA_Vinf.ToString() + fixStr;
                //string Pinf = TestItemName.EA_Pinf.ToString() + fixStr;
                //string Dem = TestItemName.EA_Dem.ToString() + fixStr;

                //CalculationItem[Vinf] = -9999;
                //CalculationItem[Pinf] = -9999;
                //CalculationItem[Dem] = -9999;

                //try
                //{
                //    double Val1 = Convert.ToDouble(CalculationCodition[Vinf][0]);
                //    double Val2 = Convert.ToDouble(CalculationCodition[Vinf][1]);
                //    List<double> VoltList = new List<double>();
                //    List<double> PoList = new List<double>();
                //    List<double> SeList = new List<double>();
                //    for (int i = 0; i < PD_EAVoltageData.Count; i++)
                //    {
                //        if (Val1 >= Val2)
                //        {
                //            if (PD_EAVoltageData[i] >= Val2 && PD_EAVoltageData[i] <= Val1)
                //            {
                //                VoltList.Add(PD_EAVoltageData[i] * 1000);
                //                PoList.Add(PD_EAPowerData[i]);
                //                SeList.Add(PD_EADexData[i]);
                //            }
                //        }
                //        else
                //        {
                //            if (PD_EAVoltageData[i] <= Val2 && PD_EAVoltageData[i] >= Val1)
                //            {
                //                VoltList.Add(PD_EAVoltageData[i] * 1000);
                //                PoList.Add(PD_EAPowerData[i]);
                //                SeList.Add(PD_EADexData[i]);
                //            }
                //        }
                //    }

                //    //List<double> dpdv1 = GlobalTool.CalculateDerivative(VoltList, PoList);
                //    List<double> dpdv1 = SeList.ToList();
                //    int index0 = dpdv1.IndexOf(dpdv1.Max());

                //    double peakV = VoltList[index0];
                //    double tempPower = PoList[index0];
                //    double peakDpdv = dpdv1[index0];

                //    if (index0 > 0 && index0 < (dpdv1.Count - 1))
                //    {
                //        FindPeakPoint(VoltList[index0 - 1], dpdv1[index0 - 1], VoltList[index0],
                //            dpdv1[index0], VoltList[index0 + 1], dpdv1[index0 + 1],
                //            out peakV, out peakDpdv);
                //        double k = (PoList[index0 + 1] - PoList[index0 - 1]) / (VoltList[index0 + 1] - VoltList[index0 - 1]);
                //        tempPower = k * (peakV - VoltList[index0 - 1]) + PoList[index0 - 1];

                //    }

                //    CalculationItem[Vinf] = Math.Round(peakV / 1000, 3);
                //    CalculationItem[Pinf] = Math.Round(tempPower, 3);
                //    CalculationItem[Dem] = Math.Round(peakDpdv, 3);
                //}
                //catch (Exception e)
                //{
                //}

                //GlobalTool.UpdateReslutToView(WorkType, Vinf, CalculationItem[Vinf].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Pinf, CalculationItem[Pinf].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Dem, CalculationItem[Dem].ToString("0.000"));

            }
            catch (Exception exp)
            {
            }
        }


        public void EA_Pg(string Item)
        {
            try
            {
                CalculationItem[Item] = -9999;
                try
                {
                    double targetVal1 = Convert.ToDouble(CalculationCodition[Item][0]);
                    double targetVal2 = Convert.ToDouble(CalculationCodition[Item][1]);
                    var ErValue1 = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EAPowerData);
                    var ErValue2 = GetTargetValueByIndex(PD_EAVoltageData, targetVal2, PD_EAPowerData);

                    CalculationItem[Item] = Math.Round(ErValue1 - ErValue2, 3);
                }
                catch (Exception e)
                {
                }
                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));
            }
            catch (Exception exp)
            {
            }

        }

        private void EA_Rm(string Item)
        {
            try
            {
                CalculationItem[Item] = -9999;
                double targetVal1 = Convert.ToDouble(CalculationCodition[Item][0]);
                CalculationItem[Item] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EARmData);
                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));
            }
            catch (Exception exp)
            {
            }
        }


        public void EA_Po1Po2Po3Po4Pos(string Indexstr)
        {

            //string Po1 = (WorkType == DATAStation.RightStage ? TestItemName.PD_EAPower1.ToString() + Indexstr : TestItemName.PD_EAPower1.ToString() + Indexstr + FixString);
            //string Po2 = (WorkType == DATAStation.RightStage ? TestItemName.PD_EAPower2.ToString() + Indexstr : TestItemName.PD_EAPower2.ToString() + Indexstr + FixString);
            //string Po3 = (WorkType == DATAStation.RightStage ? TestItemName.PD_EAPower3.ToString() + Indexstr : TestItemName.PD_EAPower3.ToString() + Indexstr + FixString);
            //string Po4 = (WorkType == DATAStation.RightStage ? TestItemName.PD_EAPower4.ToString() + Indexstr : TestItemName.PD_EAPower4.ToString() + Indexstr + FixString);
            //string Pos = (WorkType == DATAStation.RightStage ? TestItemName.PD_EAPower5.ToString() + Indexstr : TestItemName.PD_EAPower5.ToString() + Indexstr + FixString);

            //string Pg1 = (WorkType == DATAStation.RightStage ? TestItemName.EA_Pg1 + Indexstr : TestItemName.EA_Pg1 + Indexstr + FixString);
            //string Pg2 = (WorkType == DATAStation.RightStage ? TestItemName.EA_Pg2 + Indexstr : TestItemName.EA_Pg2 + Indexstr + FixString);
            //string Pg3 = (WorkType == DATAStation.RightStage ? TestItemName.EA_Pg3 + Indexstr : TestItemName.EA_Pg3 + Indexstr + FixString);
            //string Pg4 = (WorkType == DATAStation.RightStage ? TestItemName.EA_Pg4 + Indexstr : TestItemName.EA_Pg4 + Indexstr + FixString);

            //string Rm1 = (WorkType == DATAStation.RightStage ? TestItemName.EA_Rmod1 + Indexstr : TestItemName.EA_Rmod1 + Indexstr + FixString);
            //string Rm2 = (WorkType == DATAStation.RightStage ? TestItemName.EA_Rmod2 + Indexstr : TestItemName.EA_Rmod2 + Indexstr + FixString);
            //string Rm3 = (WorkType == DATAStation.RightStage ? TestItemName.EA_Rmod3 + Indexstr : TestItemName.EA_Rmod3 + Indexstr + FixString);
            //string Rm4 = (WorkType == DATAStation.RightStage ? TestItemName.EA_Rmod4 + Indexstr : TestItemName.EA_Rmod4 + Indexstr + FixString);

            //string Ipd1 = WorkType == DATAStation.RightStage ? TestItemName.PD_EACurrent1.ToString() + Indexstr : TestItemName.PD_EACurrent1.ToString() + Indexstr + FixString;
            //string Ipd2 = WorkType == DATAStation.RightStage ? TestItemName.PD_EACurrent2.ToString() + Indexstr : TestItemName.PD_EACurrent2.ToString() + Indexstr + FixString;
            //string Ipd3 = WorkType == DATAStation.RightStage ? TestItemName.PD_EACurrent3.ToString() + Indexstr : TestItemName.PD_EACurrent3.ToString() + Indexstr + FixString;
            //string Ipd4 = WorkType == DATAStation.RightStage ? TestItemName.PD_EACurrent4.ToString() + Indexstr : TestItemName.PD_EACurrent4.ToString() + Indexstr + FixString;

            //try
            //{
            //    CalculationItem[Po1] = -9999;
            //    CalculationItem[Ipd1] = -9999;
            //    CalculationItem[Rm1] = -9999;
            //    double targetVal1 = Convert.ToDouble(CalculationCodition[Po1][0]);
            //    CalculationItem[Po1] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EAPowerData);
            //    CalculationItem[Ipd1] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EACurrentData);
            //    CalculationItem[Rm1] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EARmData);
            //    GlobalTool.UpdateReslutToView(WorkType, Po1, CalculationItem[Po1].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Ipd1, CalculationItem[Ipd1].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Rm1, CalculationItem[Rm1].ToString("0.000"));
            //}
            //catch (Exception exp)
            //{
            //}

            //try
            //{
            //    CalculationItem[Po2] = -9999;
            //    CalculationItem[Ipd2] = -9999;
            //    CalculationItem[Rm2] = -9999;
            //    double targetVal1 = Convert.ToDouble(CalculationCodition[Po2][0]);
            //    CalculationItem[Po2] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EAPowerData);
            //    CalculationItem[Ipd2] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EACurrentData);
            //    CalculationItem[Rm2] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EARmData);
            //    GlobalTool.UpdateReslutToView(WorkType, Po2, CalculationItem[Po2].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Ipd2, CalculationItem[Ipd2].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Rm2, CalculationItem[Rm2].ToString("0.000"));
            //}
            //catch (Exception exp)
            //{
            //}
            //try
            //{
            //    CalculationItem[Po3] = -9999;
            //    CalculationItem[Ipd3] = -9999;
            //    CalculationItem[Rm3] = -9999;
            //    double targetVal1 = Convert.ToDouble(CalculationCodition[Po3][0]);
            //    CalculationItem[Po3] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EAPowerData);
            //    CalculationItem[Ipd3] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EACurrentData);
            //    CalculationItem[Rm3] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EARmData);
            //    GlobalTool.UpdateReslutToView(WorkType, Po3, CalculationItem[Po3].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Ipd3, CalculationItem[Ipd3].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Rm3, CalculationItem[Rm3].ToString("0.000"));
            //}
            //catch (Exception exp)
            //{
            //}

            //try
            //{
            //    CalculationItem[Po4] = -9999;
            //    CalculationItem[Ipd4] = -9999;
            //    CalculationItem[Rm4] = -9999;
            //    double targetVal1 = Convert.ToDouble(CalculationCodition[Po4][0]);
            //    CalculationItem[Po4] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EAPowerData);
            //    CalculationItem[Ipd4] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EACurrentData);
            //    CalculationItem[Rm4] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EARmData);
            //    GlobalTool.UpdateReslutToView(WorkType, Po4, CalculationItem[Po4].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Ipd4, CalculationItem[Ipd4].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Rm4, CalculationItem[Rm4].ToString("0.000"));
            //}
            //catch (Exception exp)
            //{
            //}


            //try
            //{
            //    CalculationItem[Pos] = -9999;
            //    CalculationItem[Pg1] = -9999;
            //    CalculationItem[Pg2] = -9999;
            //    CalculationItem[Pg3] = -9999;
            //    CalculationItem[Pg4] = -9999;

            //    double targetVal1 = Convert.ToDouble(CalculationCodition[Pos][0]);
            //    CalculationItem[Pos] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EAPowerData);
            //    CalculationItem[Pg1] = CalculationItem[Po1] - CalculationItem[Pos];
            //    CalculationItem[Pg2] = CalculationItem[Po2] - CalculationItem[Pos];
            //    CalculationItem[Pg3] = CalculationItem[Po3] - CalculationItem[Pos];
            //    CalculationItem[Pg4] = CalculationItem[Po4] - CalculationItem[Pos];
            //    GlobalTool.UpdateReslutToView(WorkType, Pos, CalculationItem[Po4].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Pg1, CalculationItem[Pg1].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Pg2, CalculationItem[Pg2].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Pg3, CalculationItem[Pg3].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Pg4, CalculationItem[Pg4].ToString("0.000"));
            //}
            //catch (Exception exp)
            //{
            //}
        }

        string YjSuffix = "_1";
        private void EA_RIpd(string Item, string suffix)
        {
            try
            {
                CalculationItem[Item] = -9999;
                string Item1 = GlobalTool.GetUserTestNameKey(CalculationCodition[Item][0] + YjSuffix) + suffix;
                string Item2 = GlobalTool.GetUserTestNameKey(CalculationCodition[Item][1] + YjSuffix) + suffix;
                if (CalculationItem.ContainsKey(Item1) && CalculationItem.ContainsKey(Item2))
                {
                    //CalculationItem[Item] = Math.Round(CalculationItem[Item2] / CalculationItem[Item1], 3);

                    double value1 = CalculationItem[Item1];
                    double value2 = CalculationItem[Item2];

                    try
                    {
                        value1 = GlobalTool.GetCompensationValue(Item1, value1, WstStation);
                        value2 = GlobalTool.GetCompensationValue(Item2, value2, WstStation);
                    }
                    catch (Exception e)
                    {

                    }


                    CalculationItem[Item] = Math.Round(value1 / value2, 3);
                }
                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));
            }
            catch (Exception exp)
            {
            }
        }


        private void EA_Vm(string Item)
        {
            try
            {
                CalculationItem[Item] = -9999;
                double targetVal1 = Convert.ToDouble(CalculationCodition[Item][0]);
                CalculationItem[Item] = GetTargetValueByIndex(PD_EAPo_dBmData, targetVal1, PD_EAVoltageData);
                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));
            }
            catch (Exception exp)
            {
            }
        }

        private void EA_Vx_Att(string Item)
        {
            try
            {
                CalculationItem[Item] = -9999;
                double targetVal1 = Convert.ToDouble(CalculationCodition[Item][0]);
                CalculationItem[Item] = GetTargetValueByIndex(PD_EAAttData, targetVal1, PD_EAVoltageData);
                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));
            }
            catch (Exception exp)
            {
            }
        }

        private void EA_DEX(string Item)
        {
            try
            {
                CalculationItem[Item] = -9999;
                double targetVal1 = Convert.ToDouble(CalculationCodition[Item][0]);
                CalculationItem[Item] = GetTargetValueByIndex(PD_EAVoltageData, targetVal1, PD_EADexData);
                GlobalTool.UpdateReslutToView(WorkType, Item, CalculationItem[Item].ToString("0.000"));
            }
            catch (Exception exp)
            {
            }
        }

        public void EA_TE(string Indexstr)
        {
            try
            {
                //string fixStr = WorkType == DATAStation.RightStage ? Indexstr : Indexstr + FixString;
                //string Pomin = TestItemName.EA_Pomin.ToString() + fixStr;
                //string Vmin = TestItemName.EA_Vmin.ToString() + fixStr;
                //string TE = TestItemName.EA_TE.ToString() + fixStr;

                //CalculationItem[Pomin] = -9999;
                //CalculationItem[Vmin] = -9999;
                //CalculationItem[TE] = -9999;

                //int index0 = PD_EAPowerData.IndexOf(PD_EAPowerData.Min());
                //CalculationItem[Pomin] = PD_EAPowerData[index0];
                //CalculationItem[Vmin] = PD_EAVoltageData[index0];
                //CalculationItem[TE] = PD_EAAttData[index0];

                //GlobalTool.UpdateReslutToView(WorkType, Pomin, CalculationItem[Pomin].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Vmin, CalculationItem[Vmin].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, TE, CalculationItem[TE].ToString("0.000"));

            }
            catch (Exception exp)
            {
            }
        }


        public void RS_EA()
        {
            try
            {
                string fixStr = WorkType == DATAStation.RightStage ? "" : FixString;
                string RS_EA1 = TestItemName.EA_RS1.ToString() + fixStr;
                CalculationItem[RS_EA1] = -9999;

                try
                {
                    double targetVal1_1 = Convert.ToDouble(CalculationCodition[RS_EA1][0]);
                    double targetVal1_2 = Convert.ToDouble(CalculationCodition[RS_EA1][1]);

                    double V2 = -9999;
                    double V1 = -9999;

                    for (int i = 0; i < EARSCurrent.Count; i++)
                    {
                        if (EARSCurrent[i] >= targetVal1_1)
                        {
                            V1 = EARSVolts[i]; break;
                        }
                    }

                    for (int i = 0; i < EARSCurrent.Count; i++)
                    {
                        if (EARSCurrent[i] >= targetVal1_2)
                        {
                            V2 = EARSVolts[i]; break;
                        }
                    }

                    CalculationItem[RS_EA1] = Math.Round(1000 * (V2 - V1) / (targetVal1_2 - targetVal1_1), 3);
                }
                catch (Exception e)
                {
                }

                GlobalTool.UpdateReslutToView(WorkType, RS_EA1, CalculationItem[RS_EA1].ToString("0.000"));

            }
            catch (Exception exp)
            {
            }
        }

        public void RS_SOA()
        {
            try
            {
                string fixStr = WorkType == DATAStation.RightStage ? "" : FixString;
                string RS_SOA1 = TestItemName.SOA_RS1.ToString() + fixStr;
                CalculationItem[RS_SOA1] = -9999;


                try
                {
                    double targetVal1_1 = Convert.ToDouble(CalculationCodition[RS_SOA1][0]);
                    double targetVal1_2 = Convert.ToDouble(CalculationCodition[RS_SOA1][1]);
                    double V2 = -9999;
                    double V1 = -9999;

                    for (int i = 0; i < SOARSCurrent.Count; i++)
                    {
                        if (SOARSCurrent[i] >= targetVal1_1)
                        {
                            V1 = EARSVolts[i]; break;
                        }
                    }

                    for (int i = 0; i < SOARSCurrent.Count; i++)
                    {
                        if (SOARSCurrent[i] >= targetVal1_2)
                        {
                            V2 = EARSVolts[i]; break;
                        }
                    }

                    CalculationItem[RS_SOA1] = Math.Round(1000 * (V2 - V1) / (targetVal1_2 - targetVal1_1), 3);
                }
                catch (Exception e)
                {
                }

                GlobalTool.UpdateReslutToView(WorkType, RS_SOA1, CalculationItem[RS_SOA1].ToString("0.000"));

            }
            catch (Exception exp)
            {
            }
        }


        public void EA_Ipdr()
        {
            try
            {
                string fixStr = WorkType == DATAStation.RightStage ? "" : FixString;
                string Ipdr1 = TestItemName.EA_Ipdr1.ToString() + fixStr;
                CalculationItem[Ipdr1] = -9999;
                try
                {
                    double targetVal11 = Convert.ToDouble(CalculationCodition[Ipdr1][0]);
                    double value1 = GetTargetValueByIndex(EAIPDRVolts, targetVal11, EAIPDRCurrent);
                    CalculationItem[Ipdr1] = Math.Round(value1, 3);
                }
                catch (Exception exp)
                {
                }
                GlobalTool.UpdateReslutToView(WorkType, Ipdr1, CalculationItem[Ipdr1].ToString("0.000"));
            }
            catch (Exception exp)
            {
            }
        }

        public void EA_RO()
        {
            try
            {
                string fixStr = WorkType == DATAStation.RightStage ? "" : FixString;
                string RO1 = TestItemName.EA_RO1.ToString() + fixStr;
                CalculationItem[RO1] = -9999;
                try
                {
                    double targetVal11 = Convert.ToDouble(CalculationCodition[RO1][0]);
                    double value1 = GetTargetValueByIndex(EAIRVolts, targetVal11, EAIRCurrent);
                    double targetVal12 = Convert.ToDouble(CalculationCodition[RO1][1]);
                    double value2 = GetTargetValueByIndex(EAIRVolts, targetVal12, EAIRCurrent);

                    CalculationItem[RO1] = Math.Round(1e3 * (targetVal12 - targetVal11) / (value2 - value1), 3);
                }
                catch (Exception exp)
                {
                }
                GlobalTool.UpdateReslutToView(WorkType, RO1, CalculationItem[RO1].ToString("0.000"));
            }
            catch (Exception exp)
            {
            }
        }


        public List<EACalItemModel> EA_OMAMaxCal(string Indexstr)
        {
            return new List<EACalItemModel>();
            //List<EACalItemModel> ERItemList = new List<EACalItemModel>();
            //try
            //{
            //    string fixStr = WorkType == DATAStation.RightStage ? Indexstr : Indexstr + FixString;

            //    string Vop_Max = TestItemName.EA_Vop_Max.ToString() + fixStr;
            //    string Pop_Max = TestItemName.EA_Pop_Max.ToString() + fixStr;
            //    string P1_Max = TestItemName.EA_P1_Max.ToString() + fixStr;
            //    string P0_Max = TestItemName.EA_P0_Max.ToString() + fixStr;
            //    string V1_Max = TestItemName.EA_V1_Max.ToString() + fixStr;
            //    string V0_Max = TestItemName.EA_V0_Max.ToString() + fixStr;
            //    string ER_Max = TestItemName.EA_ER_Max.ToString() + fixStr;
            //    string OMA1_Max = TestItemName.EA_OMA1_Max.ToString() + fixStr;
            //    string OMA2_Max = TestItemName.EA_OMA2_Max.ToString() + fixStr;

            //    CalculationItem[Vop_Max] = -9999;
            //    CalculationItem[Pop_Max] = -9999;
            //    CalculationItem[P1_Max] = -9999;
            //    CalculationItem[P0_Max] = -9999;
            //    CalculationItem[V1_Max] = -9999;
            //    CalculationItem[V0_Max] = -9999;
            //    CalculationItem[ER_Max] = -9999;
            //    CalculationItem[OMA1_Max] = -9999;
            //    CalculationItem[OMA2_Max] = -9999;

            //    string Vop = TestItemName.EA_Vop.ToString() + fixStr;
            //    string Pop = TestItemName.EA_Pop.ToString() + fixStr;
            //    string P1 = TestItemName.EA_P1.ToString() + fixStr;
            //    string P0 = TestItemName.EA_P0.ToString() + fixStr;
            //    string V1 = TestItemName.EA_P1.ToString() + fixStr;
            //    string V0 = TestItemName.EA_P0.ToString() + fixStr;
            //    string ER = TestItemName.EA_ER.ToString() + fixStr;
            //    string OMA1 = TestItemName.EA_OMA1.ToString() + fixStr;
            //    string OMA2 = TestItemName.EA_OMA2.ToString() + fixStr;

            //    CalculationItem[Vop] = -9999;
            //    CalculationItem[Pop] = -9999;
            //    CalculationItem[P1] = -9999;
            //    CalculationItem[P0] = -9999;
            //    CalculationItem[V1] = -9999;
            //    CalculationItem[V0] = -9999;
            //    CalculationItem[ER] = -9999;
            //    CalculationItem[OMA1] = -9999;
            //    CalculationItem[OMA2] = -9999;

            //    try
            //    {
            //        double Val1 = Convert.ToDouble(CalculationCodition[Vop_Max][0]);
            //        double Val2 = Convert.ToDouble(CalculationCodition[Vop_Max][1]);
            //        double DeltaVolt = Convert.ToDouble(CalculationCodition[Vop_Max][2]);
            //        double VoltStep = Convert.ToDouble(CalculationCodition[Vop_Max][3]);

            //        List<double> VoltList = new List<double>();
            //        List<double> PoList = new List<double>();
            //        List<double> SeList = new List<double>();

            //        List<double> PoList_dBm = PD_EAPowerData.Select(x => 10 * Math.Log10(x)).ToList();
            //        List<double> seList_dBm = GlobalTool.CalculateDerivative(PD_EAVoltageData.Select(t => t * 1000).ToList(), PoList_dBm);

            //        for (int i = 0; i < PD_EAVoltageData.Count; i++)
            //        {
            //            if (Val1 >= Val2)
            //            {
            //                if (PD_EAVoltageData[i] >= Val2 && PD_EAVoltageData[i] <= Val1)
            //                {
            //                    VoltList.Add(PD_EAVoltageData[i]);
            //                    PoList.Add(PoList_dBm[i]);
            //                    SeList.Add(seList_dBm[i]);
            //                }
            //            }
            //            else
            //            {
            //                if (PD_EAVoltageData[i] <= Val2 && PD_EAVoltageData[i] >= Val1)
            //                {
            //                    VoltList.Add(PD_EAVoltageData[i]);
            //                    PoList.Add(PoList_dBm[i]);
            //                    SeList.Add(seList_dBm[i]);
            //                }
            //            }
            //        }

            //        //List<double> dpdv1 = GlobalTool.CalculateDerivative(VoltList, PoList);
            //        List<double> dpdv1 = SeList.ToList();
            //        int index0 = dpdv1.IndexOf(dpdv1.Max());

            //        double peakV = VoltList[index0];
            //        double peakPo = PoList[index0];
            //        double peakDpdv = dpdv1[index0];
            //        double peakV0 = peakV - DeltaVolt / 2;
            //        double peakV1 = peakV + DeltaVolt / 2;

            //        if (index0 > 0 && index0 < (dpdv1.Count - 1))
            //        {
            //            FindPeakPoint(VoltList[index0 - 1], dpdv1[index0 - 1], VoltList[index0],
            //                dpdv1[index0], VoltList[index0 + 1], dpdv1[index0 + 1],
            //                out peakV, out peakDpdv);
            //            double k = (PoList[index0 + 1] - PoList[index0 - 1]) / (VoltList[index0 + 1] - VoltList[index0 - 1]);
            //            peakPo = k * (peakV - VoltList[index0 - 1]) + PoList[index0 - 1];
            //        }

            //        double peakP0 = GetTargetValueByIndex(VoltList, peakV0, PoList_dBm);
            //        double peakP1 = GetTargetValueByIndex(VoltList, peakV1, PoList_dBm);
            //        double peakER = Math.Round(peakP1 - peakP0, 3);
            //        double p1 = Math.Pow(10, peakP1 / 10);
            //        double p0 = Math.Pow(10, peakP0 / 10);
            //        double peakOMA1 = Math.Round(10 * Math.Log10(p1 - p0), 3);
            //        double peakOMA2 = Math.Round(p1 - p0, 3);


            //        CalculationItem[Vop_Max] = Math.Round(peakV, 3);
            //        CalculationItem[Pop_Max] = Math.Round(peakPo, 3);
            //        CalculationItem[P0_Max] = Math.Round(peakP0, 3);
            //        CalculationItem[P1_Max] = Math.Round(peakP1, 3);
            //        CalculationItem[V0_Max] = peakV0;
            //        CalculationItem[V1_Max] = peakV1;
            //        CalculationItem[ER_Max] = peakER;
            //        CalculationItem[OMA1_Max] = peakOMA1;
            //        CalculationItem[OMA2_Max] = peakOMA2;


            //        ERItemList.Add(new EACalItemModel()
            //        {
            //            index = 0,
            //            Vop = Math.Round(peakV, 3),
            //            Pop = Math.Round(peakPo, 3),
            //            P0 = Math.Round(peakP0, 3),
            //            P1 = Math.Round(peakP1, 3),
            //            V0 = peakV0,
            //            V1 = peakV1,
            //            ER = peakER,
            //            OMA1 = peakOMA1,
            //            OMA2 = peakOMA2,
            //        });

            //        for (int n = 1; n < index0; n++)
            //        {
            //            double newV1 = peakV1 + VoltStep * n;
            //            if (newV1 > 0) break;
            //            try
            //            {
            //                double newV0 = peakV0 + VoltStep * n;
            //                double newVop = peakV + VoltStep * n;
            //                double newPop = GetTargetValueByIndex(VoltList, newVop, PoList_dBm);
            //                double newP0 = GetTargetValueByIndex(VoltList, newV0, PoList_dBm);
            //                double newP1 = GetTargetValueByIndex(VoltList, newV1, PoList_dBm);

            //                double p11 = Math.Pow(10, newP1 / 10);
            //                double p00 = Math.Pow(10, newP0 / 10);

            //                ERItemList.Add(new EACalItemModel()
            //                {
            //                    index = n,
            //                    Vop = Math.Round(newVop, 3),
            //                    Pop = Math.Round(newPop, 3),
            //                    P0 = Math.Round(newP0, 3),
            //                    P1 = Math.Round(newP1, 3),
            //                    V0 = newV0,
            //                    V1 = newV1,

            //                    ER = Math.Round(newP1 - newP0, 3),
            //                    OMA1 = Math.Round(10 * Math.Log10(p11 - p00), 3),
            //                    OMA2 = Math.Round(p11 - p00, 3),

            //                });
            //            }
            //            catch (Exception ex)
            //            {
            //            }

            //        }

            //    }
            //    catch (Exception e)
            //    {
            //    }

            //    GlobalTool.UpdateReslutToView(WorkType, Vop_Max, CalculationItem[Vop_Max].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Pop_Max, CalculationItem[Pop_Max].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, P0_Max, CalculationItem[P0_Max].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, P1_Max, CalculationItem[P1_Max].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, V0_Max, CalculationItem[V0_Max].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, V1_Max, CalculationItem[V1_Max].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, ER_Max, CalculationItem[ER_Max].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, OMA1_Max, CalculationItem[OMA1_Max].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, OMA2_Max, CalculationItem[OMA2_Max].ToString("0.000"));

            //}
            //catch (Exception exp)
            //{
            //}
            //return ERItemList;
        }

        public void EA_OMACal(string Indexstr, List<EACalItemModel> ERItemList)
        {
            try
            {
                //string fixStr = WorkType == DATAStation.RightStage ? Indexstr : Indexstr + FixString;

                //string Vop = TestItemName.EA_Vop.ToString() + fixStr;
                //string Pop = TestItemName.EA_Pop.ToString() + fixStr;
                //string P1 = TestItemName.EA_P1.ToString() + fixStr;
                //string P0 = TestItemName.EA_P0.ToString() + fixStr;
                //string V1 = TestItemName.EA_V1.ToString() + fixStr;
                //string V0 = TestItemName.EA_V0.ToString() + fixStr;
                //string ER = TestItemName.EA_ER.ToString() + fixStr;
                //string OMA1 = TestItemName.EA_OMA1.ToString() + fixStr;
                //string OMA2 = TestItemName.EA_OMA2.ToString() + fixStr;

                //CalculationItem[Vop] = -9999;
                //CalculationItem[Pop] = -9999;
                //CalculationItem[P1] = -9999;
                //CalculationItem[P0] = -9999;
                //CalculationItem[V1] = -9999;
                //CalculationItem[V0] = -9999;
                //CalculationItem[ER] = -9999;
                //CalculationItem[OMA1] = -9999;
                //CalculationItem[OMA2] = -9999;

                //try
                //{
                //    string JudgeStr = CalculationCodition[Vop][0];
                //    //double targetValue = Convert.ToDouble(CalculationCodition[Vop][1]);

                //    switch (JudgeStr.ToUpper())
                //    {
                //        case "ER":
                //            {
                //                string strParam = CalculationCodition[Vop][1];
                //                #region test

                //                //strParam = "4.5;4.5-5.5;5.5-6;6-6.5;6.5-7;7";

                //                // 按从大到小进行排序（测试用）
                //                //ERItemList.Sort((x, y) =>
                //                //{
                //                //    if (x.ER - y.ER == 0) return 0;
                //                //    else if (x.ER - y.ER > 0) return -1;
                //                //    else return 1;
                //                //});

                //                #endregion

                //                List <TestItemSpec> specList = new List<TestItemSpec>();
                //                string[] strSplit = strParam.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                //                if (strSplit?.Length > 0)
                //                {
                //                    for (int i = 0; i < strSplit.Length; i++)
                //                    {
                //                        if (strSplit[i].Contains("-"))
                //                        {
                //                            double param1 = 0, param2 = 0;
                //                            int idx = strSplit[i].IndexOf("-");
                //                            double.TryParse(strSplit[i].Substring(0, idx), out param1);
                //                            double.TryParse(strSplit[i].Substring(idx + 1, strSplit[i].Length - idx - 1), out param2);
                //                            specList.Add(new TestItemSpec { UpperSpec = Math.Max(param1, param2), LowerSpec = Math.Min(param1, param2) });
                //                        }
                //                        else
                //                        {
                //                            double param1 = 0;
                //                            double.TryParse(strSplit[i], out param1);
                //                            specList.Add(new TestItemSpec { UpperSpec = param1, LowerSpec = param1 });
                //                        }
                //                    }
                //                }

                //                if (specList.Count > 0 && ERItemList?.Count > 0)
                //                {
                //                    // 按从大到小进行排序
                //                    specList.Sort((x, y) =>
                //                    {
                //                        if (x.UpperSpec - y.UpperSpec == 0 && x.LowerSpec - y.LowerSpec == 0) return 0;
                //                        else if (x.UpperSpec - y.UpperSpec > 0 || x.LowerSpec - y.LowerSpec > 0) return -1;
                //                        else return 1;
                //                    });

                //                    // 找最接近ER的值
                //                    for (int i = 0; i < specList.Count; i++)
                //                    {
                //                        EACalItemModel tmp1;
                //                        if (specList[i].LowerSpec == specList[i].UpperSpec)
                //                        {
                //                            tmp1 = ERItemList.Where(x => x.ER >= specList[i].LowerSpec)?.ToList()?.OrderBy(x => x.ER)?.FirstOrDefault(); // 取最小值
                //                        }
                //                        else
                //                        {
                //                            tmp1 = ERItemList.Where(x => x.ER >= specList[i].LowerSpec && x.ER <= specList[i].UpperSpec)?.ToList()?.OrderBy(x => x.ER)?.FirstOrDefault(); // 取最小值
                //                        }

                //                        if (tmp1 != null)
                //                        {
                //                            CalculationItem[Vop] = tmp1.Vop;
                //                            CalculationItem[Pop] = tmp1.Pop;
                //                            CalculationItem[P0] = tmp1.P0;
                //                            CalculationItem[P1] = tmp1.P1;
                //                            CalculationItem[V0] = tmp1.V0;
                //                            CalculationItem[V1] = tmp1.V1;
                //                            CalculationItem[ER] = tmp1.ER;
                //                            CalculationItem[OMA1] = tmp1.OMA1;
                //                            CalculationItem[OMA2] = tmp1.OMA2;
                //                            break;
                //                        }
                //                    }
                //                }

                //                /*
                //                for (int i = 0; i < ERItemList.Count; i++)
                //                {
                //                    if (ERItemList[i].ER >= targetValue)
                //                    {
                //                        CalculationItem[Vop] = ERItemList[i].Vop;
                //                        CalculationItem[Pop] = ERItemList[i].Pop;
                //                        CalculationItem[P0] = ERItemList[i].P0;
                //                        CalculationItem[P1] = ERItemList[i].P1;
                //                        CalculationItem[V0] = ERItemList[i].V0;
                //                        CalculationItem[V1] = ERItemList[i].V1;
                //                        CalculationItem[ER] = ERItemList[i].ER;
                //                        CalculationItem[OMA1] = ERItemList[i].OMA1;
                //                        CalculationItem[OMA2] = ERItemList[i].OMA2;
                //                        break;
                //                    }
                //                }
                //                */
                //                break;
                //            }
                //        case "OMA":
                //            {
                //                double targetValue = Convert.ToDouble(CalculationCodition[Vop][1]);
                //                for (int i = 0; i < ERItemList.Count; i++)
                //                {
                //                    if (ERItemList[i].OMA1 >= targetValue)
                //                    {
                //                        CalculationItem[Vop] = ERItemList[i].Vop;
                //                        CalculationItem[Pop] = ERItemList[i].Pop;
                //                        CalculationItem[P0] = ERItemList[i].P0;
                //                        CalculationItem[P1] = ERItemList[i].P1;
                //                        CalculationItem[V0] = ERItemList[i].V0;
                //                        CalculationItem[V1] = ERItemList[i].V1;
                //                        CalculationItem[ER] = ERItemList[i].ER;
                //                        CalculationItem[OMA1] = ERItemList[i].OMA1;
                //                        CalculationItem[OMA2] = ERItemList[i].OMA2;
                //                    }
                //                }
                //                break;
                //            }
                //    }
                //}
                //catch (Exception e)
                //{
                //}

                //GlobalTool.UpdateReslutToView(WorkType, Vop, CalculationItem[Vop].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, Pop, CalculationItem[Pop].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, P0, CalculationItem[P0].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, P1, CalculationItem[P1].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, V0, CalculationItem[V0].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, V1, CalculationItem[V1].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, ER, CalculationItem[ER].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, OMA1, CalculationItem[OMA1].ToString("0.000"));
                //GlobalTool.UpdateReslutToView(WorkType, OMA2, CalculationItem[OMA2].ToString("0.000"));

            }
            catch (Exception exp)
            {
            }
        }


        public List<EACalItemModel> EA_OMAMaxCal1(string Indexstr)
        {
            List<EACalItemModel> ERItemList = new List<EACalItemModel>();
            //try
            //{
            //    string fixStr = WorkType == DATAStation.RightStage ? Indexstr : Indexstr + FixString;

            //    string Vop_Max = TestItemName.EA_Vop_Max.ToString() + fixStr;
            //    string Pop_Max = TestItemName.EA_Pop_Max.ToString() + fixStr;
            //    string P1_Max = TestItemName.EA_P1_Max.ToString() + fixStr;
            //    string P0_Max = TestItemName.EA_P0_Max.ToString() + fixStr;
            //    string ER_Max = TestItemName.EA_ER_Max.ToString() + fixStr;
            //    string OMA1_Max = TestItemName.EA_OMA1_Max.ToString() + fixStr;
            //    string OMA2_Max = TestItemName.EA_OMA2_Max.ToString() + fixStr;

            //    CalculationItem[Vop_Max] = -9999;
            //    CalculationItem[Pop_Max] = -9999;
            //    CalculationItem[P1_Max] = -9999;
            //    CalculationItem[P0_Max] = -9999;
            //    CalculationItem[ER_Max] = -9999;
            //    CalculationItem[OMA1_Max] = -9999;
            //    CalculationItem[OMA2_Max] = -9999;



            //    string Vop = TestItemName.EA_Vop.ToString() + fixStr;
            //    string Pop = TestItemName.EA_Pop.ToString() + fixStr;
            //    string P1 = TestItemName.EA_P1.ToString() + fixStr;
            //    string P0 = TestItemName.EA_P0.ToString() + fixStr;
            //    string ER = TestItemName.EA_ER.ToString() + fixStr;
            //    string OMA1 = TestItemName.EA_OMA1.ToString() + fixStr;
            //    string OMA2 = TestItemName.EA_OMA2.ToString() + fixStr;

            //    CalculationItem[Vop] = -9999;
            //    CalculationItem[Pop] = -9999;
            //    CalculationItem[P1] = -9999;
            //    CalculationItem[P0] = -9999;
            //    CalculationItem[ER] = -9999;
            //    CalculationItem[OMA1] = -9999;
            //    CalculationItem[OMA2] = -9999;

            //    try
            //    {
            //        double Val1 = Convert.ToDouble(CalculationCodition[Vop_Max][0]);
            //        double Val2 = Convert.ToDouble(CalculationCodition[Vop_Max][1]);
            //        double DeltaVolt = Convert.ToDouble(CalculationCodition[Vop_Max][2]);
            //        double VoltStep = Convert.ToDouble(CalculationCodition[Vop_Max][3]);


            //        List<double> VoltList = new List<double>();
            //        List<double> PoList = new List<double>();
            //        List<double> SeList = new List<double>();
            //        for (int i = 0; i < PD_EAVoltageData.Count; i++)
            //        {
            //            if (Val1 >= Val2)
            //            {
            //                if (PD_EAVoltageData[i] >= Val2 && PD_EAVoltageData[i] <= Val1)
            //                {
            //                    VoltList.Add(PD_EAVoltageData[i]);
            //                    PoList.Add(PD_EAPowerData[i]);
            //                    SeList.Add(PD_EADexData[i]);
            //                }
            //            }
            //            else
            //            {
            //                if (PD_EAVoltageData[i] <= Val2 && PD_EAVoltageData[i] >= Val1)
            //                {
            //                    VoltList.Add(PD_EAVoltageData[i]);
            //                    PoList.Add(PD_EAPowerData[i]);
            //                    SeList.Add(PD_EADexData[i]);
            //                }
            //            }
            //        }

            //        //List<double> dpdv1 = GlobalTool.CalculateDerivative(VoltList, PoList);
            //        List<double> dpdv1 = SeList.ToList();
            //        int index0 = dpdv1.IndexOf(dpdv1.Max());

            //        double peakV = VoltList[index0];
            //        double peakPo = PoList[index0];
            //        double peakDpdv = dpdv1[index0];
            //        double peakV0 = peakV - DeltaVolt;
            //        double peakV1 = peakV + DeltaVolt;

            //        if (index0 > 0 && index0 < (dpdv1.Count - 1))
            //        {
            //            FindPeakPoint(VoltList[index0 - 1], dpdv1[index0 - 1], VoltList[index0],
            //                dpdv1[index0], VoltList[index0 + 1], dpdv1[index0 + 1],
            //                out peakV, out peakDpdv);
            //            double k = (PoList[index0 + 1] - PoList[index0 - 1]) / (VoltList[index0 + 1] - VoltList[index0 - 1]);
            //            peakPo = k * (peakV - VoltList[index0 - 1]) + PoList[index0 - 1];
            //        }
            //        double peakP0 = GetTargetValueByIndex(PD_EAVoltageData, peakV0, PD_EAPowerData);
            //        double peakP1 = GetTargetValueByIndex(PD_EAVoltageData, peakV1, PD_EAPowerData);
            //        double peakER = Math.Round(10 * Math.Log10(peakP1 / peakP0), 3);
            //        double peakOMA1 = Math.Round(peakP1 - peakP0, 3);
            //        double peakOMA2 = Math.Round(10 * Math.Log10(peakP1 - peakP0), 3);

            //        CalculationItem[Vop_Max] = Math.Round(peakV, 3);
            //        CalculationItem[Pop_Max] = Math.Round(peakPo, 3);
            //        CalculationItem[P0_Max] = Math.Round(peakP0, 3);
            //        CalculationItem[P1_Max] = Math.Round(peakP1, 3);
            //        CalculationItem[ER_Max] = peakER;
            //        CalculationItem[OMA1_Max] = peakOMA1;
            //        CalculationItem[OMA2_Max] = peakOMA2;


            //        ERItemList.Add(new EACalItemModel()
            //        {
            //            index = 0,
            //            Vop = Math.Round(peakV, 3),
            //            Pop = Math.Round(peakPo, 3),
            //            P0 = Math.Round(peakP0, 3),
            //            P1 = Math.Round(peakP1, 3),
            //            ER = peakER,
            //            OMA1 = peakOMA1,
            //            OMA2 = peakOMA2,
            //        });

            //        for (int n = 1; n < index0; n++)
            //        {
            //            double newV1 = peakV1 + VoltStep * n;
            //            if (newV1 > 0) break;
            //            double newV0 = peakV0 + VoltStep * n;
            //            double newVop = peakV + VoltStep * n;
            //            double newPop = GetTargetValueByIndex(PD_EAVoltageData, newVop, PD_EAPowerData);
            //            double newP0 = GetTargetValueByIndex(PD_EAVoltageData, newV0, PD_EAPowerData);
            //            double newP1 = GetTargetValueByIndex(PD_EAVoltageData, newV1, PD_EAPowerData);
            //            ERItemList.Add(new EACalItemModel()
            //            {
            //                index = n,
            //                Vop = Math.Round(newVop, 3),
            //                //Pop = Math.Round(newPop, 3),
            //                Pop = Math.Round(10 * Math.Log10(newPop), 3),

            //                P0 = Math.Round(newP0, 3),
            //                P1 = Math.Round(newP1, 3),
            //                ER = Math.Round(10 * Math.Log10(newP1 / newP0), 3),
            //                OMA1 = Math.Round(newP1 - newP0, 3),
            //                OMA2 = Math.Round(10 * Math.Log10(newP1 - newP0), 3),
            //            });
            //        }

            //    }
            //    catch (Exception e)
            //    {
            //    }

            //    GlobalTool.UpdateReslutToView(WorkType, Vop_Max, CalculationItem[Vop_Max].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Pop_Max, CalculationItem[Pop_Max].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, P0_Max, CalculationItem[P0_Max].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, P1_Max, CalculationItem[P1_Max].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, ER_Max, CalculationItem[ER_Max].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, OMA1_Max, CalculationItem[OMA1_Max].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, OMA2_Max, CalculationItem[OMA2_Max].ToString("0.000"));

            //}
            //catch (Exception exp)
            //{
            //}
            return ERItemList;
        }

        public void EA_OMACal1(string Indexstr, List<EACalItemModel> ERItemList)
        {
            //try
            //{
            //    string fixStr = WorkType == DATAStation.RightStage ? Indexstr : Indexstr + FixString;

            //    string Vop = TestItemName.EA_Vop.ToString() + fixStr;
            //    string Pop = TestItemName.EA_Pop.ToString() + fixStr;
            //    string P1 = TestItemName.EA_P1.ToString() + fixStr;
            //    string P0 = TestItemName.EA_P0.ToString() + fixStr;
            //    string ER = TestItemName.EA_ER.ToString() + fixStr;
            //    string OMA1 = TestItemName.EA_OMA1.ToString() + fixStr;
            //    string OMA2 = TestItemName.EA_OMA2.ToString() + fixStr;

            //    CalculationItem[Vop] = -9999;
            //    CalculationItem[Pop] = -9999;
            //    CalculationItem[P1] = -9999;
            //    CalculationItem[P0] = -9999;
            //    CalculationItem[ER] = -9999;
            //    CalculationItem[OMA1] = -9999;
            //    CalculationItem[OMA2] = -9999;

            //    try
            //    {
            //        string JudgeStr = CalculationCodition[Vop][0];
            //        double targetValue = Convert.ToDouble(CalculationCodition[Vop][1]);

            //        switch (JudgeStr.ToUpper())
            //        {
            //            case "ER":
            //                {
            //                    for (int i = 0; i < ERItemList.Count; i++)
            //                    {
            //                        if (ERItemList[i].ER >= targetValue)
            //                        {
            //                            CalculationItem[Vop] = ERItemList[i].Vop;
            //                            CalculationItem[Pop] = ERItemList[i].Pop;
            //                            CalculationItem[P0] = ERItemList[i].P0;
            //                            CalculationItem[P1] = ERItemList[i].P1;
            //                            CalculationItem[ER] = ERItemList[i].ER;
            //                            CalculationItem[OMA1] = ERItemList[i].OMA1;
            //                            CalculationItem[OMA2] = ERItemList[i].OMA2;
            //                        }
            //                    }
            //                    break;
            //                }
            //            case "OMA":
            //                {
            //                    for (int i = 0; i < ERItemList.Count; i++)
            //                    {
            //                        if (ERItemList[i].OMA1 >= targetValue)
            //                        {
            //                            CalculationItem[Vop] = ERItemList[i].Vop;
            //                            CalculationItem[Pop] = ERItemList[i].Pop;
            //                            CalculationItem[P0] = ERItemList[i].P0;
            //                            CalculationItem[P1] = ERItemList[i].P1;
            //                            CalculationItem[ER] = ERItemList[i].ER;
            //                            CalculationItem[OMA1] = ERItemList[i].OMA1;
            //                            CalculationItem[OMA2] = ERItemList[i].OMA2;
            //                        }
            //                    }
            //                    break;
            //                }
            //        }
            //    }
            //    catch (Exception e)
            //    {
            //    }

            //    GlobalTool.UpdateReslutToView(WorkType, Vop, CalculationItem[Vop].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, Pop, CalculationItem[Pop].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, P0, CalculationItem[P0].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, P1, CalculationItem[P1].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, ER, CalculationItem[ER].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, OMA1, CalculationItem[OMA1].ToString("0.000"));
            //    GlobalTool.UpdateReslutToView(WorkType, OMA2, CalculationItem[OMA2].ToString("0.000"));

            //}
            //catch (Exception exp)
            //{
            //}
        }


        #endregion

        #region FFP

        //Fh,
        //Fv,
        //dFh,
        //dFv,
        //AR,

        public void Fhv(string item1, string item2, string item3,List<double> posXData, List<double> readValueData,string IndexStr="")
        {
            try
            {
                try
                {
                    List<string> Parameter1 = CalculationCodition[item1+ IndexStr];
                    CalculationItem[item1 + IndexStr] = -9999;
                    double Ratio = Convert.ToDouble(Parameter1[0]);
                    double MaxValue = readValueData.Max();
                    int MidIndex = readValueData.IndexOf(MaxValue);
                    double PeakPos = posXData[MidIndex];
                    try
                    {
                        if (MidIndex > 0 && MidIndex < readValueData.Count - 1)
                        {
                            FindPeakPoint(posXData[MidIndex - 1], readValueData[MidIndex - 1], posXData[MidIndex],
                                readValueData[MidIndex], posXData[MidIndex + 1], readValueData[MidIndex + 1],
                                out PeakPos, out MaxValue);
                        }
                    }
                    catch (Exception e)
                    {
                    }
                    double TargetValue = MaxValue * Ratio * 0.01;
                    double PosX1 = 0;
                    double PosX2 = 0;

                    for (int i = 0; i < MidIndex; i++)
                    {
                        if (readValueData[i] >= TargetValue)
                        {
                            PosX1 = posXData[i];
                            if (i > 0)
                            {
                                PosX1 = posXData[i - 1] + (TargetValue - readValueData[i - 1]) / ((readValueData[i] - readValueData[i - 1]) / (posXData[i] - posXData[i - 1]));
                            }
                            break;
                        }
                    }


                    for (int i = readValueData.Count - 1; i >= MidIndex; i--)
                    {
                        if (readValueData[i] >= TargetValue)
                        {
                            PosX2 = posXData[i];
                            if (i > 0)
                            {
                                PosX2 = posXData[i - 1] + (TargetValue - readValueData[i - 1]) / ((readValueData[i] - readValueData[i - 1]) / (posXData[i] - posXData[i - 1]));
                            }
                            break;
                        }
                    }

                    CalculationItem[item1 + IndexStr] = Math.Abs(PosX1 - PosX2);
                }
                catch (Exception e)
                {
                }
                GlobalTool.UpdateReslutToView(WorkType, item1 + IndexStr, CalculationItem[item1 + IndexStr].ToString("0.00"));
            }
            catch (Exception exp)
            {
            }

            try
            {
                List<string> Parameter2 = CalculationCodition[item2 + IndexStr];
                CalculationItem[item2 + IndexStr] = -9999;
                try
                {
                    double Ratio = Convert.ToDouble(Parameter2[0]);
                    double MaxValue = readValueData.Max();
                    int MidIndex = readValueData.IndexOf(MaxValue);
                    double PeakPos = posXData[MidIndex];
                    try
                    {
                        if (MidIndex > 0 && MidIndex < readValueData.Count - 1)
                        {
                            FindPeakPoint(posXData[MidIndex - 1], readValueData[MidIndex - 1], posXData[MidIndex],
                                readValueData[MidIndex], posXData[MidIndex + 1], readValueData[MidIndex + 1],
                                out PeakPos, out MaxValue);
                        }
                    }
                    catch (Exception e)
                    {
                    }


                    double TargetValue = MaxValue * Ratio * 0.01;
                    double PosX1 = 0;
                    double PosX2 = 0;

                    for (int i = 0; i < MidIndex; i++)
                    {
                        if (readValueData[i] >= TargetValue)
                        {
                            PosX1 = posXData[i];
                            if (i > 0)
                            {
                                PosX1 = posXData[i - 1] + (TargetValue - readValueData[i - 1]) / ((readValueData[i] - readValueData[i - 1]) / (posXData[i] - posXData[i - 1]));
                            }
                            break;
                        }
                    }


                    for (int i = readValueData.Count - 1; i >= MidIndex; i--)
                    {
                        if (readValueData[i] >= TargetValue)
                        {
                            PosX2 = posXData[i];
                            if (i > 0)
                            {
                                PosX2 = posXData[i - 1] + (TargetValue - readValueData[i - 1]) / ((readValueData[i] - readValueData[i - 1]) / (posXData[i] - posXData[i - 1]));
                            }
                            break;
                        }
                    }

                    CalculationItem[item2 + IndexStr] = (PosX1 + PosX2) / 2;

                }
                catch (Exception e)
                {
                }
                GlobalTool.UpdateReslutToView(WorkType, item2 + IndexStr, CalculationItem[item2 + IndexStr].ToString("0.00"));
            }
            catch (Exception e)
            {
            }



            try
            {
                try
                {
                    CalculationItem[item3 + IndexStr] = -9999;
                    double range = Math.Abs((posXData[0] - posXData[posXData.Count - 1]) / 2);
                    int intRange = Convert.ToInt16(Math.Ceiling(range));
                    if (readValueData.Count > 2)
                    {
                        GussianFit.LabVIEWExports.Gussian___32fit___32and___32far___32field___32center(readValueData.ToArray(), -intRange, intRange, out double Center);
                        CalculationItem[item3 + IndexStr] = Math.Abs(Center);
                    }
                }
                catch
                { }
                GlobalTool.UpdateReslutToView(WorkType, item3 + IndexStr, CalculationItem[item3 + IndexStr].ToString("0.00"));
            }
            catch
            { }
        }


        public void AR(string IndexStr = "")
        {
            try
            {
                string item = TestItemName.AR.ToString() + IndexStr;
                string item1 = TestItemName.Fv.ToString() + IndexStr;
                string item2 = TestItemName.Fh.ToString() + IndexStr;
                CalculationItem[item] = -9999;
                try
                {
                    if (CalculationItem.ContainsKey(item1) && CalculationItem.ContainsKey(item2))
                    {
                        CalculationItem[item] = Math.Round(CalculationItem[item1] / CalculationItem[item2], 3);
                    }
                }
                catch (Exception e)
                {
                }
                GlobalTool.UpdateReslutToView(WorkType, item, CalculationItem[item].ToString("0.000"));
            }
            catch (Exception e)
            {
            }



          
        }

        public void FindPeakPoint(double X1, double Y1, double X2, double Y2, double X3, double Y3, out double X_out, out double Y_out)
        {
            double[,] A = new double[3, 4];
            X_out = X2;
            Y_out = Y2;
            if ((Y1 == Y2 && Y2 == Y3) || (X1 == X2) || (X2 == X3) || (X1 == X3))
            { return; }
            A[0, 0] = X1 * X1;
            A[0, 1] = X1;
            A[0, 2] = 1.0;
            A[0, 3] = Y1;
            A[1, 0] = X2 * X2;
            A[1, 1] = X2;
            A[1, 2] = 1.0;
            A[1, 3] = Y2;
            A[2, 0] = X3 * X3;
            A[2, 1] = X3;
            A[2, 2] = 1.0;
            A[2, 3] = Y3;

            if (A[0, 0] == 0)
            {
                for (int j = 0; j < 4; j++)
                {
                    double temp = A[0, j];
                    A[0, j] = A[2, j];
                    A[2, j] = temp;
                }
            }
            if (A[1, 0] == 0)
            {
                for (int j = 0; j < 4; j++)
                {
                    double temp = A[1, j];
                    A[1, j] = A[2, j];
                    A[2, j] = temp;
                }
            }
            for (int i = 1; i < 3; i++)
            {
                for (int j = 1; j < 4; j++)
                {
                    A[i, j] = A[i, j] - A[i, 0] / A[0, 0] * A[0, j];
                }
                A[i, 0] = 0;
            }
            for (int j = 2; j < 4; j++)
            {
                A[2, j] = A[2, j] - A[2, 1] / A[1, 1] * A[1, j];
            }
            A[2, 1] = 0;

            for (int i = 0; i < 3; i++)
            {
                double divisor = A[i, i];
                for (int j = i; j < 4; j++)
                {
                    A[i, j] = A[i, j] / divisor;
                }
            }
            double Cc = A[2, 3];
            double Bb = A[1, 3] - Cc * A[1, 2];
            double Aa = A[0, 3] - Bb * A[0, 1] - Cc * A[0, 2];
            X_out = -0.5 * Bb / (Aa + 1E-99);
            Y_out = Aa * X_out * X_out + Bb * X_out + Cc;
        }

        #endregion

        public void CalcBI(cPartInformation partInfo, string IndexStr)
        {
            try
            {
                if (partInfo != null)
                {
                    double pre_Ith2P = 0;
                    double post_Ith2P = 0;

                    // DeltaIth_MA
                    string keyvalue = WorkType == DATAStation.RightStage ? TestItemName.DeltaIth_MA.ToString() + IndexStr : TestItemName.DeltaIth_MA.ToString() + IndexStr + FixString;
                    List<string> Parameter = CalculationCodition[keyvalue];
                    if (Parameter?.Count > 0)
                    {
                        pre_Ith2P = partInfo.RightCalculationItem.ContainsKey(Parameter[0]) ? partInfo.RightCalculationItem[Parameter[0]] : 0;
                        post_Ith2P = Algorithm_New.CalculationItem.ContainsKey(Parameter[0]) ? Algorithm_New.CalculationItem[Parameter[0]] : 0;
                    }

                    Algorithm_New.CalculationItem[keyvalue] = post_Ith2P - pre_Ith2P;
                    Algorithm_New.CalculationItem[keyvalue] = GlobalTool.RightAlgorithm.TestItemCorrelation(keyvalue, Algorithm_New.CalculationItem[keyvalue]);
                    GlobalTool.UpdateReslutToView(WorkType, keyvalue, Algorithm_New.CalculationItem[keyvalue].ToString("0.000"));

                    // DeltaIth_PCT
                    keyvalue = WorkType == DATAStation.RightStage ? TestItemName.DeltaIth_PCT.ToString() + IndexStr : TestItemName.DeltaIth_PCT.ToString() + IndexStr + FixString;
                    CalculationItem[keyvalue] = -9999;
                    Parameter = CalculationCodition[keyvalue];
                    if (Parameter?.Count > 0)
                    {
                        pre_Ith2P = partInfo.RightCalculationItem.ContainsKey(Parameter[0]) ? partInfo.RightCalculationItem[Parameter[0]] : 0;
                        post_Ith2P = Algorithm_New.CalculationItem.ContainsKey(Parameter[0]) ? Algorithm_New.CalculationItem[Parameter[0]] : 0;
                    }
                    if (pre_Ith2P != 0)
                    {
                        Algorithm_New.CalculationItem[keyvalue] = (post_Ith2P / pre_Ith2P - 1);
                        Algorithm_New.CalculationItem[keyvalue] = GlobalTool.RightAlgorithm.TestItemCorrelation(keyvalue, Algorithm_New.CalculationItem[keyvalue]);
                        GlobalTool.UpdateReslutToView(WorkType, keyvalue, Algorithm_New.CalculationItem[keyvalue].ToString("0.000"));
                    }

                    // DeltaPWL_NM
                    double pre_Lp1 = 0;
                    double post_Lp1 = 0;
                    keyvalue = WorkType == DATAStation.RightStage ? TestItemName.DeltaPWL_NM.ToString() + IndexStr : TestItemName.DeltaPWL_NM.ToString() + IndexStr + FixString;
                    Parameter = CalculationCodition[keyvalue];
                    if (Parameter?.Count > 0)
                    {
                        pre_Lp1 = partInfo.RightCalculationItem.ContainsKey(Parameter[0]) ? partInfo.RightCalculationItem[Parameter[0]] : 0;
                        post_Lp1 = Algorithm_New.CalculationItem.ContainsKey(Parameter[0]) ? Algorithm_New.CalculationItem[Parameter[0]] : 0;
                    }

                    Algorithm_New.CalculationItem[keyvalue] = post_Lp1 - pre_Lp1;
                    Algorithm_New.CalculationItem[keyvalue] = GlobalTool.RightAlgorithm.TestItemCorrelation(keyvalue, Algorithm_New.CalculationItem[keyvalue]);
                    GlobalTool.UpdateReslutToView(WorkType, keyvalue, Algorithm_New.CalculationItem[keyvalue].ToString("0.000"));

                    // DeltaIop_PCT
                    double pre_Iop1 = 0;
                    double post_Iop1 = 0;
                    keyvalue = WorkType == DATAStation.RightStage ? TestItemName.DeltaIop_PCT.ToString() + IndexStr : TestItemName.DeltaIop_PCT.ToString() + IndexStr + FixString;
                    Parameter = CalculationCodition[keyvalue];
                    if (Parameter?.Count > 0)
                    {
                        pre_Iop1 = partInfo.RightCalculationItem.ContainsKey(Parameter[0]) ? partInfo.RightCalculationItem[Parameter[0]] : 0;
                        post_Iop1 = Algorithm_New.CalculationItem.ContainsKey(Parameter[0]) ? Algorithm_New.CalculationItem[Parameter[0]] : 0;
                    }

                    Algorithm_New.CalculationItem[keyvalue] = post_Iop1 - pre_Iop1;
                    Algorithm_New.CalculationItem[keyvalue] = GlobalTool.RightAlgorithm.TestItemCorrelation(keyvalue, Algorithm_New.CalculationItem[keyvalue]);
                    GlobalTool.UpdateReslutToView(WorkType, keyvalue, Algorithm_New.CalculationItem[keyvalue].ToString("0.000"));
                }
            }
            catch (Exception ex)
            {

            }
        }
    }

    public class EACalItemModel
    {
        public int index { get; set; }
        public double Vop { get; set; }
        public double Pop { get; set; }
        public double P0 { get; set; }
        public double P1 { get; set; }

        public double V0 { get; set; }
        public double V1 { get; set; }

        public double ER { get; set; }
        public double OMA1 { get; set; }
        public double OMA2 { get; set; }

    }
}
