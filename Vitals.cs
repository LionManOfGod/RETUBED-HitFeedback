using System;

internal static class Vitals
{
    internal static float Recover(float health, float max, float seconds, float percent)
    {
        if (!(health > 0 && health < max && seconds > 0 && percent > 0)) return health;
        return Math.Min(max, health + max * percent / 100 * seconds);
    }

    // Give small hits audible separation while keeping even lethal hits bounded.
    internal static float Severity(float loss, float max)
    {
        if (!(max > 0 && loss > 0)) return 0;
        float fraction = Math.Min(loss / max, 1f);
        return 1.15f * fraction / (fraction + 0.15f);
    }

    internal static float Gain(float severity) => 0.30f + 0.90f * severity;
    internal static float Pitch(float severity) => 1.25f - 0.53f * severity;
}
