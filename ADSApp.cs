// =====================================================================
// PHONE APP DISABLED FOR PRODUCTION
// To re-enable: uncomment everything below and rebuild.
// S1API auto-discovers PhoneApp subclasses via reflection.
// =====================================================================

/*
using System;
using Il2CppInterop.Runtime;
using MelonLoader;
using S1API.PhoneApp;
using UnityEngine;

namespace ADSMod;

public sealed class ADSApp : PhoneApp
{
    protected override string AppName => "ads_config";
    protected override string AppTitle => "ADS Config";
    protected override string IconLabel => "ADS";
    protected override string IconFileName => "ads_icon";

    private GameObject? _textObj;

    protected override void OnCreatedUI(GameObject container)
    {
        if (container == null)
        {
            MelonLogger.Warning("ADSApp.OnCreatedUI called with null container");
            return;
        }

        try
        {
            var textObj = new GameObject("ADSText");
            textObj.transform.SetParent(container.transform, false);
            _textObj = textObj;

            var tmp = textObj.AddComponent(Il2CppType.Of<Il2CppTMPro.TextMeshProUGUI>()).Cast<Il2CppTMPro.TextMeshProUGUI>();
            tmp.fontSize = 18f;
            tmp.color = Color.white;
            tmp.alignment = Il2CppTMPro.TextAlignmentOptions.TopLeft;
            tmp.enableWordWrapping = true;
            tmp.text = BuildStatusText();

            var rt = textObj.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0, 0);
                rt.anchorMax = new Vector2(1, 1);
                rt.offsetMin = new Vector2(15, 15);
                rt.offsetMax = new Vector2(-15, -15);
            }
        }
        catch (Exception ex)
        {
            MelonLogger.Error($"ADSApp UI failed: {ex.Message}");
        }
    }

    private void RefreshText()
    {
        if (_textObj == null) return;
        var tmp = _textObj.GetComponent<Il2CppTMPro.TextMeshProUGUI>();
        if (tmp != null)
            tmp.text = BuildStatusText();
    }

    private string BuildStatusText()
    {
        var core = Core.Instance;
        if (core == null)
            return "ADS Mod not loaded";

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("<b>=== ADS Config ===</b>");
        sb.AppendLine();

        if (core.ActiveProfile != null)
        {
            sb.AppendLine($"<color=green>Active: {core.ActiveProfile.WeaponType}</color>");
            sb.AppendLine($"Pos: {Core.FormatVec(core.ActiveProfile.PositionOffset)}");
            sb.AppendLine($"Rot: {Core.FormatVec(core.ActiveProfile.RotationOffset)}");
        }
        else
        {
            sb.AppendLine("<color=gray>No weapon equipped</color>");
        }

        sb.AppendLine();
        sb.AppendLine("<b>--- Weapon Profiles ---</b>");
        foreach (var kv in core.Profiles)
        {
            sb.AppendLine($"<color=yellow>{kv.Key}</color>");
            sb.AppendLine($"  Pos: {Core.FormatVec(kv.Value.PositionOffset)}");
            sb.AppendLine($"  Rot: {Core.FormatVec(kv.Value.RotationOffset)}");
        }

        sb.AppendLine();
        sb.AppendLine("<color=gray>Custom offsets can be set via</color>");
        sb.AppendLine("<color=gray>UserData/ADSMod_profiles.json</color>");

        return sb.ToString();
    }
}
*/
