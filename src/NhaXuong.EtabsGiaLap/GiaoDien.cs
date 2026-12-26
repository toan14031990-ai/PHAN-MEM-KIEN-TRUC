// Giao diện cùng tên với thư viện CSI ETABS API (ETABSv1) – chỉ phần mà NhaXuong dùng, tên tham số theo tài liệu CSI OAPI.
namespace ETABSv1
{
    public enum eUnits { lb_in_F = 1, lb_ft_F = 2, kip_in_F = 3, kip_ft_F = 4, kN_mm_C = 5, kN_m_C = 6, kgf_mm_C = 7, kgf_m_C = 8, N_mm_C = 9, N_m_C = 10, Ton_mm_C = 11, Ton_m_C = 12, kN_cm_C = 13, kgf_cm_C = 14, N_cm_C = 15, Ton_cm_C = 16 }
    public enum eMatType { Steel = 1, Concrete = 2, NoDesign = 3, Aluminum = 4, ColdFormed = 5, Rebar = 6, Tendon = 7 }
    public enum eItemType { Objects = 0, Group = 1, SelectedObjects = 2 }
    public enum eItemTypeElm { ObjectElm = 0, Element = 1, GroupElm = 2, SelectionElm = 3 }
    public enum eCNameType { LoadCase = 0, LoadCombo = 1 }
    public enum eLoadPatternType { Dead = 1, SuperDead = 2, Live = 3, ReduceLive = 4, Quake = 5, Wind = 6, Snow = 7, Other = 8, Move = 9, Temperature = 10, Rooflive = 11, Notional = 12 }

    public interface cHelper
    {
        cOAPI CreateObject(string fullPath);
        cOAPI CreateObjectProgID(string progID);
        cOAPI GetObject(string typeName);
    }

    public interface cOAPI
    {
        cSapModel SapModel { get; }
        int ApplicationStart();
        int ApplicationExit(bool FileSave);
        int Hide();
        int Unhide();
    }

    public interface cSapModel
    {
        cFile File { get; }
        cStory Story { get; }
        cPropMaterial PropMaterial { get; }
        cPropFrame PropFrame { get; }
        cPointObj PointObj { get; }
        cFrameObj FrameObj { get; }
        cLoadPatterns LoadPatterns { get; }
        cRespCombo RespCombo { get; }
        cAnalyze Analyze { get; }
        cAnalysisResults Results { get; }
        cDesignSteel DesignSteel { get; }
        cDesignConcrete DesignConcrete { get; }
        int InitializeNewModel(eUnits Units = eUnits.kip_in_F);
        int SetPresentUnits(eUnits Units);
        int SetModelIsLocked(bool LockIt);
        int GetVersion(ref string Version, ref double MyVersionNumber);
    }

    public interface cFile
    {
        int NewBlank();
        int Save(string FileName = "");
    }

    public interface cStory
    {
        int SetStories_2(double BaseElevation, int NumberStories, ref string[] StoryNames, ref double[] StoryHeights, ref bool[] IsMasterStory,
            ref string[] SimilarToStory, ref bool[] SpliceAbove, ref double[] SpliceHeight, ref int[] color);
    }

    public interface cPropMaterial
    {
        int SetMaterial(string Name, eMatType MatType, int Color = -1, string Notes = "", string GUID = "");
        int SetMPIsotropic(string Name, double E, double U, double A, double Temp = 0);
        int SetWeightAndMass(string Name, int MyOption, double Value, double Temp = 0);
        int SetOSteel_1(string Name, double Fy, double Fu, double EFy, double EFu, int SSType, int SSHysType, double StrainAtHardening, double StrainAtMaxStress, double StrainAtRupture, double FinalSlope, double Temp = 0);
        int SetOConcrete_1(string Name, double Fc, bool IsLightweight, double FcsFactor, int SSType, int SSHysType, double StrainAtFc, double StrainUltimate, double FinalSlope, double FrictionAngle = 0, double DilatationalAngle = 0, double Temp = 0);
        int SetORebar_1(string Name, double Fy, double Fu, double EFy, double EFu, int SSType, int SSHysType, double StrainAtHardening, double StrainUltimate, double FinalSlope, bool UseCaltransSSDefaults, double Temp = 0);
    }

    public interface cPropFrame
    {
        int SetISection(string Name, string MatProp, double T3, double T2, double Tf, double Tw, double T2b, double Tfb, int Color = -1, string Notes = "", string GUID = "");
        int SetChannel(string Name, string MatProp, double T3, double T2, double Tf, double Tw, int Color = -1, string Notes = "", string GUID = "");
        int SetAngle(string Name, string MatProp, double T3, double T2, double Tf, double Tw, int Color = -1, string Notes = "", string GUID = "");
        int SetDblAngle(string Name, string MatProp, double T3, double T2, double Tf, double Tw, double Dis, int Color = -1, string Notes = "", string GUID = "");
        int SetPipe(string Name, string MatProp, double T3, double TW, int Color = -1, string Notes = "", string GUID = "");
        int SetCircle(string Name, string MatProp, double T3, int Color = -1, string Notes = "", string GUID = "");
        int SetRectangle(string Name, string MatProp, double T3, double T2, int Color = -1, string Notes = "", string GUID = "");
        int SetAutoSelectSteel(string Name, int NumberItems, ref string[] SectName, string AutoStartSection = "Median", string Notes = "", string GUID = "");
        int SetRebarColumn(string Name, string MatPropLong, string MatPropConfine, int Pattern, int ConfineType, double Cover, int NumberCBars, int NumberR3Bars, int NumberR2Bars,
            string RebarSize, string TieSize, double TieSpacingLongit, int Number2DirTieBars, int Number3DirTieBars, bool ToBeDesigned);
        int SetModifiers(string Name, ref double[] Value);
        int SetRebarBeam(string Name, string MatPropLong, string MatPropConfine, double CoverTop, double CoverBot, double TopLeftArea, double TopRightArea, double BotLeftArea, double BotRightArea);
    }

    public interface cPointObj
    {
        int AddCartesian(double X, double Y, double Z, ref string Name, string UserName = "", string CSys = "Global", bool MergeOff = false, int MergeNumber = 0);
        int SetRestraint(string Name, ref bool[] Value, eItemType ItemType = eItemType.Objects);
        int SetLoadForce(string Name, string LoadPat, ref double[] Value, bool Replace = false, string CSys = "Global", eItemType ItemType = eItemType.Objects);
    }

    public interface cFrameObj
    {
        int AddByPoint(string Point1, string Point2, ref string Name, string PropName = "Default", string UserName = "");
        int GetPoints(string Name, ref string Point1, ref string Point2);
        int SetSection(string Name, string PropName, eItemType ItemType = eItemType.Objects, double SVarRelStartLoc = 0, double SVarTotalLength = 0);
        int SetReleases(string Name, ref bool[] II, ref bool[] JJ, ref double[] StartValue, ref double[] EndValue, eItemType ItemType = eItemType.Objects);
        int SetEndLengthOffset(string Name, bool AutoOffset, double Length1, double Length2, double RZ, eItemType ItemType = eItemType.Objects);
        int SetLocalAxes(string Name, double Ang, eItemType ItemType = eItemType.Objects);
        int SetLoadDistributed(string Name, string LoadPat, int MyType, int Dir, double Dist1, double Dist2, double Val1, double Val2, string CSys = "Global",
            bool RelDist = true, bool Replace = true, eItemType ItemType = eItemType.Objects);
    }

    public interface cLoadPatterns
    {
        int Add(string Name, eLoadPatternType MyType, double SelfWTMultiplier = 0, bool AddAnalysisCase = true);
        int Delete(string Name);
    }

    public interface cRespCombo
    {
        int Add(string Name, int ComboType);
        int SetCaseList(string Name, ref eCNameType CNameType, string CName, double SF);
    }

    public interface cAnalyze
    {
        int RunAnalysis();
        int SetRunCaseFlag(string Name, bool Run, bool All = false);
    }

    public interface cAnalysisResultsSetup
    {
        int DeselectAllCasesAndCombosForOutput();
        int SetCaseSelectedForOutput(string Name, bool Selected = true);
        int SetComboSelectedForOutput(string Name, bool Selected = true);
    }

    public interface cAnalysisResults
    {
        cAnalysisResultsSetup Setup { get; }
        int FrameForce(string Name, eItemTypeElm ItemTypeElm, ref int NumberResults, ref string[] Obj, ref double[] ObjSta, ref string[] Elm, ref double[] ElmSta,
            ref string[] LoadCase, ref string[] StepType, ref double[] StepNum, ref double[] P, ref double[] V2, ref double[] V3, ref double[] T, ref double[] M2, ref double[] M3);
        int JointDispl(string Name, eItemTypeElm ItemTypeElm, ref int NumberResults, ref string[] Obj, ref string[] Elm, ref string[] LoadCase, ref string[] StepType,
            ref double[] StepNum, ref double[] U1, ref double[] U2, ref double[] U3, ref double[] R1, ref double[] R2, ref double[] R3);
        int JointReact(string Name, eItemTypeElm ItemTypeElm, ref int NumberResults, ref string[] Obj, ref string[] Elm, ref string[] LoadCase, ref string[] StepType,
            ref double[] StepNum, ref double[] F1, ref double[] F2, ref double[] F3, ref double[] M1, ref double[] M2, ref double[] M3);
    }

    public interface cDesignSteel
    {
        int SetCode(string CodeName);
        int SetComboStrength(string Name, bool Selected);
        int StartDesign();
        int GetSummaryResults(string Name, ref int NumberItems, ref string[] FrameName, ref double[] Ratio, ref int[] RatioType, ref double[] Location,
            ref string[] ComboName, ref string[] ErrorSummary, ref string[] WarningSummary, eItemType ItemType = eItemType.Objects);
        int GetDesignSection(string Name, ref string PropName);
        int VerifySections(ref int NumberItems, ref string[] MyName);
    }

    public interface cDesignConcrete
    {
        int SetCode(string CodeName);
        int SetComboStrength(string Name, bool Selected);
        int StartDesign();
        int GetSummaryResultsColumn(string Name, ref int NumberItems, ref string[] FrameName, ref int[] MyOption, ref double[] Location, ref string[] PMMCombo,
            ref double[] PMMArea, ref double[] PMMRatio, ref string[] VmajorCombo, ref double[] AVmajor, ref string[] VminorCombo, ref double[] AVminor,
            ref string[] ErrorSummary, ref string[] WarningSummary, eItemType ItemType = eItemType.Objects);
        int GetSummaryResultsBeam(string Name, ref int NumberItems, ref string[] FrameName, ref double[] Location, ref string[] TopCombo, ref double[] TopArea,
            ref string[] BotCombo, ref double[] BotArea, ref string[] VmajorCombo, ref double[] VmajorArea, ref string[] TLCombo, ref double[] TLArea,
            ref string[] TTCombo, ref double[] TTArea, ref string[] ErrorSummary, ref string[] WarningSummary, eItemType ItemType = eItemType.Objects);
    }
}
