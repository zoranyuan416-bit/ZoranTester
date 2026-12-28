using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public class TestData1
    {
        public int ID { get; set; }
        public string SerialNumber { get; set; }
        public string TestLevel { get; set; }
        public int Elnum { get; set; }
        public string TesterID { get; set; }
        public string SpecDocNo { get; set; }
        public string ProgRev { get; set; }
        public DateTime ProgDate { get; set; } = DateTime.Now;
        public string OperatorID { get; set; }
        public string PartNumber { get; set; }
        public string ProductFamily { get; set; }
        public string TestRecipeName { get; set; }
        public string TestRecipeRev { get; set; }
        public string SpecRev { get; set; }
        public string AssemblyLot { get; set; }
        public string WaferID { get; set; }
        public DateTime DiscDate { get; set; } = DateTime.Now;
        public DateTime DiscTime { get; set; } = DateTime.Now;
        public double Fixt_temp { get; set; }
        public string MWRID { get; set; }
        public string CHIPID { get; set; }
        public double Thrsh_dc { get; set; } = -999;
        public double Eff_dc { get; set; } = -999;
        public double Lin_dc { get; set; } = -999;
        public double Vop1atIop1 { get; set; } = -999;
        public double Vop2atIop2 { get; set; } = -999;
        public double Vop_dc { get; set; } = -999;
        public double V_f_dc { get; set; } = -999;
        public double Reverse_Voltage { get; set; } = -999;
        public double Res_dc { get; set; } = -999;
        public double PCE1atIop1 { get; set; } = -999;
        public double PCE2atIop2 { get; set; } = -999;
        public double PCE_dc { get; set; } = -999;
        public double Iop1_atpdc1 { get; set; } = -999;
        public double Iop2_atpdc2 { get; set; } = -999;
        public double Iop_dc { get; set; } = -999;
        public double Idc_int { get; set; } = -999;
        public double Patfixed { get; set; } = -999;
        public double Patfixed2 { get; set; } = -999;
        public double Patfixed3 { get; set; } = -999;
        public double Patfixed4 { get; set; } = -999;
        public double MPDI_400MA { get; set; } = -999;
        public double MPDI_1000MA { get; set; } = -999;
        public double MPDI_1600MA { get; set; } = -999;
        public double MPD_RESP_400MA { get; set; } = -999;
        public double MPD_RESP_1000MA { get; set; } = -999;
        public double MPD_RESP_1600MA { get; set; } = -999;
        public double Kinkpwr { get; set; } = -999;
        public double Kinkcur { get; set; } = -999;
        public double Purg_pk_p { get; set; } = -999;
        public double Purg_pk_i { get; set; } = -999;
        public double PeakWL_at_Iop1 { get; set; } = -999;
        public double PeakWL_at_Iop2 { get; set; } = -999;
        public double PeakWL_at_Iop3 { get; set; } = -999;
        public double PeakWL_at_Iop4 { get; set; } = -999;
        public double SidePeakWL_at_Iop { get; set; } = -999;
        public double Amp_at_PKWL_Iop1 { get; set; } = -999;
        public double Amp_at_PKWL_Iop2 { get; set; } = -999;
        public double Amp_at_PKWL_Iop3 { get; set; } = -999;
        public double Amp_at_PKWL_Iop4 { get; set; } = -999;
        public double Amp_at_SidePKWL_Iop { get; set; } = -999;
        public double MeanWL { get; set; } = -999;
        public double Sigma { get; set; } = -999;
        public double SMSR_at_Iop1 { get; set; } = -999;
        public double SMSR_at_Iop2 { get; set; } = -999;
        public double SMSR_at_Iop3 { get; set; } = -999;
        public double SMSR_at_Iop4 { get; set; } = -999;
        public double Power_1 { get; set; } = -999;
        public double Current_1 { get; set; } = -999;
        public double SMSR_1 { get; set; } = -999;
        public double PKWL_1 { get; set; } = -999;
        public double SidePKWL_1 { get; set; } = -999;
        public double Amp_at_PKWL_1 { get; set; } = -999;
        public double Amp_at_SidePKWL_1 { get; set; } = -999;
        public double sigma_1 { get; set; } = -999;
        public double WL_Range { get; set; } = -999;
        public double Par_width_Iop { get; set; } = -999;
        public double Par_width_Iop1 { get; set; } = -999;
        public double Par_width_Iop2 { get; set; } = -999;
        public double Par_steer { get; set; } = -999;
        public double Par_cent_Iop { get; set; } = -999;
        public double Par_cent_Iop1 { get; set; } = -999;
        public double Par_cent_Iop2 { get; set; } = -999;
        public double Perp_width_Iop { get; set; } = -999;
        public double Perp_cent_Iop { get; set; } = -999;
        public double Par_rpl_Iop { get; set; } = -999;
        public double Par_rpl_Iop1 { get; set; } = -999;
        public double Par_rpl_Iop2 { get; set; } = -999;
        public double Perp_rpl_Iop { get; set; } = -999;
        public double Vector1 { get; set; } = -999;
        public double Vector2 { get; set; } = -999;
        public double Vector3 { get; set; } = -999;
        public double Vector4 { get; set; } = -999;
        public double I_lkg_dc_1 { get; set; } = -999;
        public double I_lkg_dc_2 { get; set; } = -999;
        public double DeltaIth_MA { get; set; } = -999;
        public double DeltaIth_PCT { get; set; } = -999;
        public double DeltaPWL_NM { get; set; } = -999;
        public double DeltaIop_PCT { get; set; } = -999;
        public double Fishbone_Load { get; set; } = 0;
        public double Fishbone_Unlock { get; set; } = 0;
        public double CoS_Locate { get; set; } = 0;
        public double CoS_OCR { get; set; } = 0;
        public double CoS_Load { get; set; } = 0;
        public double CoS_Move2Test { get; set; } = 0;
        public double CoS_Repositioning { get; set; } = 0;
        public double CoS_ProbeContact { get; set; } = 0;
        public double CoS_ContactCheck { get; set; } = 0;
        public double CoS_LIV { get; set; } = 0;
        public double CoS_TestHeadsSwitch { get; set; } = 0;
        public double CoS_Spectrum_xxW { get; set; } = 0;
        public double CoS_Spectrum_xxA { get; set; } = 0;
        public double CoS_FF { get; set; } = 0;
        public double CoS_Unload { get; set; } = 0;
        public double FishboneLock { get; set; } = 0;
        public double Fishbone_Unload { get; set; } = 0;
        public double Fh { get; set; } = -999;
        public double Fv { get; set; } = -999;
        public double dFh { get; set; } = -999;
        public double dFv { get; set; } = -999;
        public double AR { get; set; } = -999;

    }

}
