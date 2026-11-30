using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    private const int LongSorterFrames = 16;

    /// <summary>The Long Sorter Arm: a geared telescoping boom that swings an item over the top from two tiles behind to two tiles ahead.</summary>
    private static ModelDef LongSorterModel => new("long-sorter", 1, 1, 1.35f, LongSorterBuild, Frames: LongSorterFrames, Fps: 12, Turns: true, Glows: true, Reach: 0.6f, Drive: FrameSource.Progress, Overhang: 1.0f);

    private static void LongSorterBuild(Kit k, Color accent)
    {
        // Progress through the stroke: 0 = claw two tiles south, 1 = two tiles north.
        float t = Mathf.Clamp(k.Phase * LongSorterFrames / (LongSorterFrames - 1f), 0f, 1f);
        float eased = t - (Mathf.Sin(t * Mathf.Tau) / Mathf.Tau * 0.45f);
        const float amp = 1.74f;
        float swing = Mathf.Lerp(amp, -amp, eased);
        const float lmin = 0.62f;
        const float lmax = 1.32f;
        float len = lmin + ((lmax - lmin) * (swing / amp) * (swing / amp));
        const float py = 0.6f;
        Vector3 pivot = new Vector3(0.5f, py, 0.5f);

        Material paint = Palette.Weathered(LongSorterMuted(accent), 0.2f, 0.5f, rust: 0.25f, grime: 0.55f, streaks: 0.5f, wear: 0.8f, panel: 0.4f, wearColor: new Color(0.8f, 0.78f, 0.72f));
        Material frame = Palette.Weathered(new Color(0.3f, 0.31f, 0.3f), 0.5f, 0.5f, rust: 0.3f, grime: 0.55f, streaks: 0.5f, wear: 0.75f, panel: 0.3f);

        // Four concrete piers with anchor bolts, and a riveted steel base frame across them.
        foreach (float x in new[] { 0.14f, 0.72f })
        {
            foreach (float z in new[] { 0.2f, 0.66f })
            {
                k.Slab(x, z, 0.15f, 0.15f, 0.07f, Palette.Concrete);
                k.Cyl(new Vector3(x + 0.035f, 0.07f, z + 0.11f), 0.022f, 0.025f, Palette.Steel, -1, 6);
                k.Cyl(new Vector3(x + 0.115f, 0.07f, z + 0.11f), 0.022f, 0.025f, Palette.Steel, -1, 6);
            }
        }

        foreach (float x in new[] { 0.21f, 0.79f })
        {
            k.Box(new Vector3(x, 0.09f, 0.5f), new Vector3(0.06f, 0.04f, 0.66f), frame);
            k.Box(new Vector3(x, 0.115f, 0.5f), new Vector3(0.1f, 0.012f, 0.66f), Palette.DarkIron);
            k.Rivets(new Vector3(x, 0.125f, 0.22f), new Vector3(x, 0.125f, 0.78f), 5, 0.022f, Palette.Steel);
        }

        foreach (float z in new[] { 0.3f, 0.7f })
        {
            k.Box(new Vector3(0.5f, 0.1f, z), new Vector3(0.52f, 0.04f, 0.05f), frame);
        }

        // Hazard-striped guard plate on the south edge, where the boom sweeps low.
        k.Box(new Vector3(0.5f, 0.15f, 0.73f), new Vector3(0.3f, 0.06f, 0.015f), Palette.Hazard);

        // Two girder pedestal cheeks with X-bracing, bolted heads carrying the axle.
        foreach (float x in new[] { 0.37f, 0.63f })
        {
            k.Rod(new Vector3(x, 0.12f, 0.3f), new Vector3(x, py - 0.03f, 0.47f), 0.024f, frame, 8);
            k.Rod(new Vector3(x, 0.12f, 0.7f), new Vector3(x, py - 0.03f, 0.53f), 0.024f, frame, 8);
            k.Rod(new Vector3(x, 0.14f, 0.34f), new Vector3(x, 0.38f, 0.62f), 0.012f, Palette.DarkIron, 5);
            k.Rod(new Vector3(x, 0.14f, 0.66f), new Vector3(x, 0.38f, 0.38f), 0.012f, Palette.DarkIron, 5);
            k.Rod(new Vector3(x, 0.4f, 0.38f), new Vector3(x, 0.4f, 0.62f), 0.014f, frame, 6);
            k.Box(new Vector3(x, py - 0.03f, 0.5f), new Vector3(0.045f, 0.15f, 0.14f), Palette.DarkIron);
            k.Ball(new Vector3(x + (x < 0.5f ? -0.024f : 0.024f), py - 0.08f, 0.45f), 0.022f, Palette.Steel);
            k.Ball(new Vector3(x + (x < 0.5f ? -0.024f : 0.024f), py - 0.08f, 0.55f), 0.022f, Palette.Steel);
        }

        // The axle with its nuts, and the spur gear on the east end that turns with the boom.
        k.Rod(new Vector3(0.3f, py, 0.5f), new Vector3(0.86f, py, 0.5f), 0.026f, Palette.Steel, 10);
        k.Rod(new Vector3(0.29f, py, 0.5f), new Vector3(0.33f, py, 0.5f), 0.04f, Palette.DarkIron, 6);
        LongSorterGear(k.Group(new Vector3(0.79f, py, 0.5f), new Basis(Vector3.Right, swing)), 0.13f, 14, paint);

        // The geared electric motor on the east: a ribbed drum on a skid, a gearbox, and the pinion.
        Vector3 motor = new Vector3(0.8f, 0.24f, 0.6f);
        k.Slab(0.68f, 0.5f, 0.26f, 0.2f, 0.03f, Palette.DarkIron, 0.13f);
        k.Rod(motor + new Vector3(-0.1f, 0, 0), motor + new Vector3(0.11f, 0, 0), 0.075f, frame, 16);
        for (float dx = -0.07f; dx < 0.1f; dx += 0.04f)
        {
            k.Rod(motor + new Vector3(dx, 0, 0), motor + new Vector3(dx + 0.012f, 0, 0), 0.088f, Palette.DarkIron, 16);
        }

        k.Rod(motor + new Vector3(0.11f, 0, 0), motor + new Vector3(0.14f, 0, 0), 0.05f, Palette.Copper, 12);
        k.Box(new Vector3(0.79f, 0.38f, 0.56f), new Vector3(0.08f, 0.2f, 0.12f), Palette.Oxide);
        k.Rivets(new Vector3(0.835f, 0.45f, 0.51f), new Vector3(0.835f, 0.31f, 0.51f), 3, 0.022f, Palette.Steel);
        LongSorterGear(k.Group(new Vector3(0.86f, 0.45f, 0.5f), new Basis(Vector3.Right, swing * -2.6f)), 0.05f, 7, Palette.Steel);

        // Power entry on the west: conduit up a post into a junction box, status lamp on top.
        k.Rod(new Vector3(0.12f, 0.0f, 0.55f), new Vector3(0.12f, 0.36f, 0.55f), 0.022f, Palette.DarkIron, 6);
        k.Slab(0.05f, 0.47f, 0.15f, 0.13f, 0.14f, frame, 0.22f);
        k.Box(new Vector3(0.125f, 0.29f, 0.6f), new Vector3(0.11f, 0.1f, 0.012f), Palette.Hull);
        k.Slab(0.045f, 0.465f, 0.16f, 0.14f, 0.02f, Palette.DarkIron, 0.36f);
        k.Pipe(0.018f, Palette.Iron, new Vector3(0.2f, 0.28f, 0.52f), new Vector3(0.34f, 0.28f, 0.52f), new Vector3(0.34f, 0.18f, 0.6f));
        k.Cable(new Vector3(0.2f, 0.25f, 0.58f), motor + new Vector3(-0.1f, -0.04f, 0), 0.06f, Palette.Rubber);
        k.Cyl(new Vector3(0.12f, 0.38f, 0.53f), 0.028f, 0.03f, Palette.DarkIron, -1, 8);
        k.Ball(new Vector3(0.12f, 0.42f, 0.53f), 0.024f, Palette.Glow(accent, 2f));
        k.Light(new Vector3(0.12f, 0.48f, 0.58f), accent, 0.4f, 0.3f);

        // The boom: an outer painted box section (two webs, dark flanges) from the counterweight to the sheave.
        Kit boom = k.Group(pivot, new Basis(Vector3.Right, swing));
        const float outerLo = -0.3f;
        const float outerHi = 0.6f;
        float mid = (outerLo + outerHi) / 2;
        float outerLen = outerHi - outerLo;
        foreach (float x in new[] { -0.045f, 0.045f })
        {
            boom.Box(new Vector3(x, mid, 0), new Vector3(0.026f, outerLen, 0.09f), paint);
            boom.Rivets(new Vector3(x * 1.35f, outerLo + 0.08f, 0.03f), new Vector3(x * 1.35f, outerHi - 0.05f, 0.03f), 6, 0.022f, Palette.Steel);
        }

        foreach (float z in new[] { -0.048f, 0.048f })
        {
            boom.Box(new Vector3(0, mid + 0.05f, z), new Vector3(0.1f, outerLen - 0.1f, 0.014f), paint);
            boom.Box(new Vector3(0, mid + 0.05f, z * 1.17f), new Vector3(0.024f, outerLen - 0.2f, 0.01f), Palette.DarkIron);
            for (float y = -0.12f; y < outerHi - 0.1f; y += 0.16f)
            {
                boom.Box(new Vector3(0, y, z * 1.2f), new Vector3(0.11f, 0.026f, 0.012f), Palette.DarkIron);
                boom.Ball(new Vector3(-0.034f, y + 0.05f, z * 1.15f), 0.022f, Palette.Steel);
                boom.Ball(new Vector3(0.034f, y + 0.05f, z * 1.15f), 0.022f, Palette.Steel);
            }
        }

        // Collar and sheave at the mouth of the outer section, hub on the axle.
        boom.Box(new Vector3(0, outerHi - 0.02f, 0), new Vector3(0.13f, 0.05f, 0.115f), Palette.DarkIron);
        boom.Rod(new Vector3(0.065f, outerHi - 0.02f, 0), new Vector3(0.095f, outerHi - 0.02f, 0), 0.035f, Palette.Steel, 10);
        boom.Rod(new Vector3(-0.075f, 0, 0), new Vector3(0.075f, 0, 0), 0.055f, Palette.DarkIron, 12);
        boom.Rod(new Vector3(-0.085f, 0, 0), new Vector3(0.085f, 0, 0), 0.026f, LongSorterBright, 8);

        // The claw's power hose clipped along the west web.
        boom.Rod(new Vector3(-0.07f, 0.04f, 0.02f), new Vector3(-0.07f, outerHi - 0.04f, 0.02f), 0.012f, Palette.Rubber, 6);
        for (float y = 0.15f; y < outerHi - 0.05f; y += 0.2f)
        {
            boom.Box(new Vector3(-0.066f, y, 0.02f), new Vector3(0.02f, 0.024f, 0.034f), Palette.Steel);
        }

        // Cast counterweight on the short end, hazard-striped and bolted.
        boom.Box(new Vector3(0, -0.28f, 0), new Vector3(0.17f, 0.12f, 0.13f), Palette.DarkIron);
        boom.Box(new Vector3(0, -0.28f, 0.067f), new Vector3(0.15f, 0.08f, 0.01f), Palette.Hazard);
        boom.Rivets(new Vector3(-0.06f, -0.34f, 0.066f), new Vector3(0.06f, -0.34f, 0.066f), 3, 0.022f, Palette.Steel);

        // The inner steel section runs out of the collar; the extension cable runs from the sheave to its tip collar.
        const float innerLen = 0.85f;
        boom.Box(new Vector3(0, len - (innerLen / 2), 0), new Vector3(0.062f, innerLen, 0.062f), LongSorterInner);
        for (float y = len - 0.36f; y > len - innerLen + 0.05f; y -= 0.2f)
        {
            boom.Box(new Vector3(0, y, 0), new Vector3(0.074f, 0.026f, 0.074f), Palette.DarkIron);
        }

        boom.Box(new Vector3(0, len - 0.1f, 0), new Vector3(0.078f, 0.14f, 0.078f), Palette.Hazard);
        boom.Box(new Vector3(0, len - 0.015f, 0), new Vector3(0.085f, 0.03f, 0.085f), Palette.DarkIron);
        boom.Rod(new Vector3(0.08f, outerHi - 0.02f, 0.03f), new Vector3(0.045f, len - 0.06f, 0.03f), 0.01f, Palette.DarkIron, 5);

        // The claw hangs level from a pin at the tip and opens at either end of the stroke.
        Kit claw = boom.Group(new Vector3(0, len, 0), new Basis(Vector3.Right, -swing));
        float open = Mathf.Pow(Mathf.Abs((2 * t) - 1), 3);
        claw.Rod(new Vector3(-0.065f, 0, 0), new Vector3(0.065f, 0, 0), 0.022f, LongSorterBright, 8);
        claw.Box(new Vector3(0, -0.05f, 0), new Vector3(0.15f, 0.065f, 0.085f), paint);
        claw.Box(new Vector3(0, -0.02f, 0), new Vector3(0.09f, 0.02f, 0.09f), Palette.DarkIron);
        claw.Ball(new Vector3(-0.045f, -0.05f, 0.044f), 0.022f, Palette.Steel);
        claw.Ball(new Vector3(0.045f, -0.05f, 0.044f), 0.022f, Palette.Steel);
        foreach (float s in new[] { -1f, 1f })
        {
            Basis jaw = new Basis(Vector3.Back, s * (0.15f + (open * 0.45f)));
            claw.Box(new Vector3(s * 0.055f, -0.13f, 0), new Vector3(0.03f, 0.12f, 0.065f), LongSorterBright, jaw);
        }
    }

    /// <summary>A spur gear standing in the north-south plane, turning about the kit's X axis.</summary>
    private static void LongSorterGear(Kit k, float radius, int teeth, Material web)
    {
        k.Rod(new Vector3(-0.016f, 0, 0), new Vector3(0.016f, 0, 0), radius, web, 20);
        k.Rod(new Vector3(-0.022f, 0, 0), new Vector3(0.022f, 0, 0), radius * 0.35f, Palette.DarkIron, 10);
        for (int i = 0; i < teeth; i++)
        {
            float a = i * Mathf.Tau / teeth;
            Vector3 at = new Vector3(0, Mathf.Cos(a) * radius, Mathf.Sin(a) * radius);
            k.Box(at, new Vector3(0.03f, 0.024f, 0.026f), Palette.Steel, new Basis(Vector3.Right, a));
        }

        if (radius > 0.08f)
        {
            for (int i = 0; i < 5; i++)
            {
                float a = (i * Mathf.Tau / 5) + 0.3f;
                k.Ball(new Vector3(0.018f, Mathf.Cos(a) * radius * 0.62f, Mathf.Sin(a) * radius * 0.62f), 0.022f, Palette.Steel);
            }
        }
    }

    /// <summary>Machined steel, rubbed bright where it slides.</summary>
    private static Material LongSorterBright => Palette.Weathered(new Color(0.78f, 0.77f, 0.74f), 0.45f, 0.3f, rust: 0.05f, grime: 0.25f, streaks: 0.15f, wear: 0.6f);

    /// <summary>The inner sliding section: dark machined steel, worn bright on its edges.</summary>
    private static Material LongSorterInner => Palette.Weathered(new Color(0.42f, 0.42f, 0.41f), 0.6f, 0.35f, rust: 0.1f, grime: 0.4f, streaks: 0.3f, wear: 0.9f, wearColor: new Color(0.85f, 0.84f, 0.8f));

    /// <summary>The accent colour toned down to an industrial enamel.</summary>
    private static Color LongSorterMuted(Color c) => c.Lerp(new Color(0.45f, 0.36f, 0.28f), 0.08f);
}
