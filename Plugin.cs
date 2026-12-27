using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx;
using FMOD.Studio;
using FMODUnity;
using Footlong;
using Footlong.Damage;
using HarmonyLib;
using UnityEngine;

[BepInPlugin("local.retubed.hitfeedback", "Hit Feedback & Regen", "1.3.1")]
[HarmonyPatch]
public sealed class HitFeedback : BaseUnityPlugin
{
    void Awake()
    {
        Regeneration.Bind(Config);
        new Harmony("local.retubed.hitfeedback").PatchAll(typeof(HitFeedback).Assembly);
        Logger.LogInfo("Hit feedback and regeneration ready.");
    }

    void Update() => Regeneration.Save();
    void OnApplicationQuit() => Regeneration.Save(true);

    [HarmonyPostfix, HarmonyPatch(typeof(Player), "Update")]
    static void Recover(Player __instance)
    {
        if (!Regeneration.Here) return;
        var facility = Singleton<Facility>.I;
        if (!facility || facility.State != Facility.GameState.Playing || Pause.IsPaused ||
            __instance.IsDead || __instance.IsResetting) return;
        float current = __instance.CurrentHealth;
        float next = Vitals.Recover(current, __instance.MaxHealth, Time.deltaTime, Regeneration.Local(), Regeneration.Limit());
        // Passive recovery must not spam Heal events or reset fall protection.
        if (next > current) __instance.SetHealth(next);
    }

    sealed class HitSound : SoundParams
    {
        internal float severity;
        public override void Apply(EventInstance evt)
        {
            base.Apply(evt);
            evt.setVolume(Vitals.Gain(severity));
            evt.setPitch(Vitals.Pitch(severity));
        }
    }

    static IPlayingSound PlayHit(Audio audio, EventReference sound, Transform location,
        Player player, float before)
    {
        if (!Regeneration.On) return audio.PlaySound(sound, location);
        var parameters = new HitSound {
            Transform = location,
            severity = Vitals.Severity(before - player.CurrentHealth, player.MaxHealth)
        };
        return audio.PlaySound(sound, parameters);
    }

    // Every hit is heard, however soon after the last one. The game waits a moment.
    static bool Waiting(bool timer) => timer && !Regeneration.On;

    // Each damage path plays its own cue. Keep the original damage checks,
    // spatial transform and armor event. Store pre-hit HP locally for nested hits.
    [HarmonyPatch]
    static class SoundPatch
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(Player), "Damage", new Type[] {
                typeof(DamageSummary), typeof(bool), typeof(bool), typeof(bool), typeof(bool) });
            yield return AccessTools.Method(typeof(Player), "ProjectileHit");
            yield return AccessTools.Method(typeof(Player), "MeleeHit");
        }

        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            var play = AccessTools.Method(typeof(Audio), "PlaySound", new Type[] { typeof(EventReference), typeof(Transform) });
            var code = new List<CodeInstruction>(instructions);
            if (code.FindAll(i => i.Calls(play)).Count != 1)
            {
                Debug.LogWarning("Hit Feedback: unfamiliar sound path, preserving original audio.");
                return code;
            }
            // Change only hurt-audio timer checks. Invincibility and other
            // gameplay timers keep their original branches.
            for (int n = 0; n + 2 < code.Count; ++n)
            {
                if (code[n].opcode != OpCodes.Ldfld || !(code[n].operand is FieldInfo f) ||
                    f.DeclaringType != typeof(Player) || f.FieldType != typeof(BoolTimer) ||
                    (f.Name != "_hurtSoundTimer" && f.Name != "_hurtArmorBlockedSoundTimer" &&
                     f.Name != "_hurtArmorPenetratedSoundTimer")) continue;
                if (!(code[n+1].operand is MethodInfo convert) || convert.Name != "op_Implicit" ||
                    convert.ReturnType != typeof(bool)) continue;
                var branch = code[n+2];
                if (branch.opcode != OpCodes.Brtrue && branch.opcode != OpCodes.Brtrue_S) continue;
                code.Insert(n + 2, new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(HitFeedback), nameof(Waiting))));
            }
            var before = generator.DeclareLocal(typeof(float));
            code.InsertRange(0, new[] {
                new CodeInstruction(OpCodes.Ldarg_0),
                new CodeInstruction(OpCodes.Call, AccessTools.PropertyGetter(typeof(Player), "CurrentHealth")),
                new CodeInstruction(OpCodes.Stloc, before)
            });
            int index = code.FindIndex(i => i.Calls(play));
            // Retain any incoming branch labels on the first new instruction.
            code[index].opcode = OpCodes.Ldarg_0;
            code[index].operand = null;
            code.InsertRange(index + 1, new[] {
                new CodeInstruction(OpCodes.Ldloc, before),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(HitFeedback), nameof(PlayHit)))
            });
            return code;
        }
    }
}

