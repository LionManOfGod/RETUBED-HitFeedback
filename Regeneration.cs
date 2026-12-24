using System;
using BepInEx.Configuration;
using Footlong;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ConfigPage = Footlong.VendOS.ConfiguR.ConfiguR;

// How fast players recover, with its own page in the game's options.
internal static class Regeneration
{
    internal const int Most = 10, Initial = 1;
    const string Page = "local.retubed.hitfeedback", Name = "Health regen";

    // RETUBED Co-op sets this. While it answers true, the co-op host heals
    // everybody at the host's own setting and this mod leaves health alone.
    internal static Func<bool> Shared = null;
    internal static float Local() => percent == null ? Initial : percent.Value;
    internal static bool Here => Shared == null || !Shared();

    static ConfigFile file;
    static ConfigEntry<int> percent;
    static Slider slider;
    static float saveAt;

    internal static void Bind(ConfigFile config)
    {
        file = config;
        file.SaveOnConfigSet = false;
        percent = file.Bind("Regeneration", "Percent per second", Initial, new ConfigDescription(
            "How much of your full health you regain each second during a facility run. 0 turns it off. In co-op the host's setting counts for everybody.",
            new AcceptableValueRange<int>(0, Most)));
        file.Save();
        ConfigPage.PortPagesRequested += Add;
    }

    static void Add(ConfigPage page)
    {
        if (page.PortTabs.ContainsKey(Page)) return;
        page.PortAddPage(Page, Name);
        var row = page.PortAddRow(Page, page.PortFreeSliderPrefab);
        slider = row.GetComponentInChildren<Slider>(true);
        slider.wholeNumbers = true;
        row.RoundToInt = true;
        row.SetOptions("Health per second (%), 0 = off", 0, Most, () => percent.Value);
        // The number beside the slider is only drawn when the value changes.
        slider.SetValueWithoutNotify(slider.value == 0 ? Most : 0);
        slider.value = percent.Value;
        row.OnChange.AddListener(v => Change(Mathf.RoundToInt(v)));
        var reset = page.PortAddRow(Page, page.PortSettingButtonPrefab);
        reset.GetComponentInChildren<TMP_Text>(true).text = "Reset to default";
        reset.onClick.AddListener(() => { Change(Initial); if (slider) slider.value = Initial; });
        Debug.Log("[Hit Feedback] Health regen settings page added.");
    }

    static void Change(int value)
    {
        percent.Value = Mathf.Clamp(value, 0, Most);
        saveAt = Time.unscaledTime + .5f;
    }

    internal static void Save(bool now = false)
    {
        if (saveAt <= 0 || !now && Time.unscaledTime < saveAt) return;
        saveAt = 0;
        file.Save();
    }
}
