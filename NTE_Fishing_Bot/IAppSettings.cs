using System.ComponentModel;

namespace NTE_Fishing_Bot
{
    public interface IAppSettings
    {
        [DefaultValue(222)]
        int FishStaminaColor_A { get; set; }
        [DefaultValue(222)]
        int FishStaminaColor_R { get; set; }
        [DefaultValue(222)]
        int FishStaminaColor_G { get; set; }
        [DefaultValue(222)]
        int FishStaminaColor_B { get; set; }
        [DefaultValue(0)]
        int FishStaminaPoint_X { get; set; }
        [DefaultValue(0)]
        int FishStaminaPoint_Y { get; set; }
        [DefaultValue(222)]
        int MiddleBarColor_A { get; set; }
        [DefaultValue(222)]
        int MiddleBarColor_R { get; set; }
        [DefaultValue(222)]
        int MiddleBarColor_G { get; set; }
        [DefaultValue(222)]
        int MiddleBarColor_B { get; set; }
        [DefaultValue(222)]
        int PlayerStaminaColor_A { get; set; }
        [DefaultValue(222)]
        int PlayerStaminaColor_R { get; set; }
        [DefaultValue(222)]
        int PlayerStaminaColor_G { get; set; }
        [DefaultValue(222)]
        int PlayerStaminaColor_B { get; set; }
        [DefaultValue(0)]
        int PlayerStaminaPoint_X { get; set; }
        [DefaultValue(0)]
        int PlayerStaminaPoint_Y { get; set; }
        [DefaultValue(0)]
        int UpperLeftBarPoint_X { get; set; }
        [DefaultValue(0)]
        int UpperLeftBarPoint_Y { get; set; }
        [DefaultValue(0)]
        int LowerRightBarPoint_X { get; set; }
        [DefaultValue(0)]
        int LowerRightBarPoint_Y { get; set; }

        // Fishing cursor color (the indicator that moves left/right during minigame).
        [DefaultValue(255)]
        int CursorColor_A { get; set; }
        [DefaultValue(254)]
        int CursorColor_R { get; set; }
        [DefaultValue(234)]
        int CursorColor_G { get; set; }
        [DefaultValue(135)]
        int CursorColor_B { get; set; }

        // Hook prompt detection region (the on-screen sentence that appears
        // when a fish has bitten and is ready to be engaged with F).
        [DefaultValue(255)]
        int HookPromptColor_A { get; set; }
        [DefaultValue(255)]
        int HookPromptColor_R { get; set; }
        [DefaultValue(255)]
        int HookPromptColor_G { get; set; }
        [DefaultValue(255)]
        int HookPromptColor_B { get; set; }
        [DefaultValue(0)]
        int HookPromptUpperLeft_X { get; set; }
        [DefaultValue(0)]
        int HookPromptUpperLeft_Y { get; set; }
        [DefaultValue(0)]
        int HookPromptLowerRight_X { get; set; }
        [DefaultValue(0)]
        int HookPromptLowerRight_Y { get; set; }
        [DefaultValue(40.0)]
        double HookPromptColorDetectionThreshold { get; set; }
        [DefaultValue(30)]
        int HookPromptMinPixelMatches { get; set; }

        [DefaultValue(0)]
        int IsDarkMode { get; set; }
        [DefaultValue(300)]
        int ZoomSize_X { get; set; }
        [DefaultValue(300)]
        int ZoomSize_Y { get; set; }
        [DefaultValue(4)]
        int ZoomFactor { get; set; }
        [DefaultValue("HTGame")]
        string GameProcessName { get; set; }
        [DefaultValue(40.0)]
        double StaminaColorDetectionThreshold { get; set; }
        [DefaultValue(10.0)]
        double MiddlebarColorDetectionThreshold { get; set; }
        [DefaultValue(5000)]
        int Delay_LagCompensation { get; set; }
        [DefaultValue(3000)]
        int Delay_FishCapture { get; set; }
        [DefaultValue(4000)]
        int Delay_DismissFishCaptureDialogue { get; set; }
        [DefaultValue(2000)]
        int Delay_Restart { get; set; }
        [DefaultValue(1500)]
        int Delay_AfterCast { get; set; }
        [DefaultValue(1000)]
        int Delay_AfterHook { get; set; }
        [DefaultValue(5)]
        int MinimumMiddleBarHeight { get; set; }
        [DefaultValue(70)]
        int KeyCode_CastAndHook { get; set; }
        [DefaultValue(65)]
        int KeyCode_MoveLeft { get; set; }
        [DefaultValue(68)]
        int KeyCode_MoveRight { get; set; }

        [DefaultValue("")]
        string DiscordHookUrl { get; set; }
        [DefaultValue("")]
        string DiscordUserId { get; set; } // Put value here if you want the tool mention you
        [DefaultValue(0)]
        int DefaultAdapter { get; set; }
        [DefaultValue(0)]
        int DefaultDevice { get; set; }
    }
}
