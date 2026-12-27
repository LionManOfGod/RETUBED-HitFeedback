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
    internal const int Most = 10, Initial = 1, Least = 5, Half = 50;
    const string Page = "local.retubed.hitfeedback", Name = "Health regen";

    // RETUBED Co-op sets this. While it answers true, the co-op host heals
    // everybody at the host's own setting and this mod leaves health alone.
    internal static Func<bool> Shared = null;
    internal static float Local() => !On ? 0 : percent == null ? Initial : percent.Value;
    // The share of full health where the healing stops.
    internal static float Limit() => limit == null ? Half : limit.Value;
    internal static bool Here => Shared == null || !Shared();

    static ConfigFile file;
    static ConfigEntry<int> percent, limit;
    static ConfigEntry<bool> power;
    internal static bool On => power == null || power.Value;
    static Slider slider, limitSlider;
    static float saveAt;

    internal static void Bind(ConfigFile config)
    {
        file = config;
        file.SaveOnConfigSet = false;
        power = file.Bind("General", "On", true, "Off gives the game's own hurt sounds and no healing.");
        percent = file.Bind("Regeneration", "Percent per second", Initial, new ConfigDescription(
            "How much of your full health you regain each second during a facility run. 0 turns it off. In co-op the host's setting counts for everybody.",
            new AcceptableValueRange<int>(0, Most)));
        limit = file.Bind("Regeneration", "Regenerate up to percent", Half, new ConfigDescription(
            "Healing stops at this share of your full health. Health above it stays. In co-op the host's setting counts for everybody.",
            new AcceptableValueRange<int>(Least, 100)));
        file.Save();
        ConfigPage.PortPagesRequested += Add;
    }

    static void Add(ConfigPage page)
    {
        if (page.PortTabs.ContainsKey(Page)) return;
        page.PortAddPage(Page, Name);
        var row = page.PortAddRow(Page, page.PortTogglePrefab);
        row.SetValues("Hit Feedback & Regen", "Off", "On", () => power.Value ? 1 : 0);
        row.OnChange.AddListener(v => { power.Value = v; saveAt = Time.unscaledTime + .5f; });
        slider = Row(page, "Health per second (%), 0 = off", 0, Most, percent);
        limitSlider = Row(page, "Regenerate up to (%)", Least, 100, limit);
        var reset = page.PortAddRow(Page, page.PortSettingButtonPrefab);
        reset.GetComponentInChildren<TMP_Text>(true).text = "Reset to default";
        reset.onClick.AddListener(() =>
        {
            Change(percent, Initial);
            Change(limit, Half);
            if (slider) slider.value = Initial;
            if (limitSlider) limitSlider.value = Half;
        });
        Debug.Log("[Hit Feedback] Health regen settings page added.");
    }

    static Slider Row(ConfigPage page, string name, int from, int to, ConfigEntry<int> entry)
    {
        var row = page.PortAddRow(Page, page.PortFreeSliderPrefab);
        var made = row.GetComponentInChildren<Slider>(true);
        made.wholeNumbers = true;
        row.RoundToInt = true;
        row.SetOptions(name, from, to, () => entry.Value);
        // The number beside the slider is only drawn when the value changes.
        made.SetValueWithoutNotify(made.value == from ? to : from);
        made.value = entry.Value;
        row.OnChange.AddListener(v => Change(entry, Mathf.RoundToInt(v)));
        return made;
    }

    static void Change(ConfigEntry<int> entry, int value)
    {
        entry.Value = value;
        saveAt = Time.unscaledTime + .5f;
    }

    internal static void Save(bool now = false)
    {
        if (saveAt <= 0 || !now && Time.unscaledTime < saveAt) return;
        saveAt = 0;
        file.Save();
    }
}
