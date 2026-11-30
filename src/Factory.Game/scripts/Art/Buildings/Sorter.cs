using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    private const int SorterFrames = 16;

    /// <summary>The Sorter Arm: a salvaged rocker boom that swings an item over its top from the machine behind to the one in front.</summary>
    private static ModelDef SorterModel => new("sorter", 1, 1, 1.25f, SorterBuild, Frames: SorterFrames, Fps: 12, Turns: true, Glows: true, Reach: 0.6f, Drive: FrameSource.Progress, Overhang: 0.15f);

    private static void SorterBuild(Kit k, Color accent)
    {
        // Progress through the stroke: 0 on the first frame (claw over the south edge), 1 on the last (north).
        float t = Mathf.Clamp(k.Phase * SorterFrames / (SorterFrames - 1f), 0f, 1f);
        float eased = t - (Mathf.Sin(t * Mathf.Tau) / Mathf.Tau * 0.45f);
        const float reach = 2.15f;
        float swing = Mathf.Lerp(reach, -reach, eased);
        const float py = 0.52f;
        Vector3 pivot = new Vector3(0.5f, py, 0.5f);

        Material arm = Palette.Weathered(SorterMuted(accent), 0.2f, 0.45f, rust: 0.3f, grime: 0.5f, streaks: 0.45f, wear: 0.85f, panel: 0.3f, wearColor: new Color(0.85f, 0.83f, 0.78f));

        // Two timber sleepers across the tile with anchor bolts, and an iron bed plate between them.
        foreach (float z in new[] { 0.3f, 0.6f })
        {
            k.Slab(0.17f, z, 0.66f, 0.11f, 0.06f, Palette.Timber);
            foreach (float x in new[] { 0.22f, 0.78f })
            {
                k.Cyl(new Vector3(x, 0.06f, z + 0.055f), 0.026f, 0.025f, Palette.Steel, -1, 6);
            }
        }

        k.Bevel(0.3f, 0.33f, 0.4f, 0.34f, 0.06f, 0.05f, Palette.DarkIron, 0.06f);
        k.Slab(0.33f, 0.56f, 0.24f, 0.1f, 0.015f, SorterBright, 0.12f);
        k.Rivets(new Vector3(0.34f, 0.125f, 0.65f), new Vector3(0.66f, 0.125f, 0.65f), 4, 0.022f, Palette.Steel);

        // Two A-frame cheeks carrying the axle, riveted plates at their heads.
        foreach (float x in new[] { 0.4f, 0.6f })
        {
            k.Rod(new Vector3(x, 0.1f, 0.35f), new Vector3(x, py - 0.02f, 0.5f), 0.026f, Palette.Iron, 8);
            k.Rod(new Vector3(x, 0.1f, 0.65f), new Vector3(x, py - 0.02f, 0.5f), 0.026f, Palette.Iron, 8);
            k.Rod(new Vector3(x, 0.25f, 0.4f), new Vector3(x, 0.25f, 0.6f), 0.016f, Palette.DarkIron, 6);
            k.Box(new Vector3(x, py - 0.02f, 0.5f), new Vector3(0.04f, 0.13f, 0.12f), Palette.DarkIron);
            k.Ball(new Vector3(x + (x < 0.5f ? -0.02f : 0.02f), py - 0.06f, 0.5f), 0.022f, Palette.Steel);
        }

        // The axle, its nuts, and the big sprocket on the east end that turns with the boom.
        k.Rod(new Vector3(0.32f, py, 0.5f), new Vector3(0.86f, py, 0.5f), 0.026f, Palette.Steel, 10);
        k.Rod(new Vector3(0.31f, py, 0.5f), new Vector3(0.35f, py, 0.5f), 0.04f, Palette.DarkIron, 6);
        Kit sprocket = k.Group(new Vector3(0.8f, py, 0.5f), new Basis(Vector3.Right, swing));
        SorterWheel(sprocket, 0.1f, 10);

        // The salvaged motor on the east, low and south of the axle, with a lander-hull patch and a copper band.
        Vector3 motor = new Vector3(0.7f, 0.22f, 0.64f);
        k.Slab(0.6f, 0.56f, 0.24f, 0.16f, 0.06f, Palette.DarkIron, 0.06f);
        k.Rod(motor + new Vector3(-0.12f, 0, 0), motor + new Vector3(0.1f, 0, 0), 0.085f, Palette.Iron, 16);
        k.Rod(motor + new Vector3(-0.03f, 0, 0), motor + new Vector3(0.03f, 0, 0), 0.09f, Palette.Copper, 16);
        k.Box(motor + new Vector3(-0.08f, 0.04f, 0.075f), new Vector3(0.07f, 0.09f, 0.025f), Palette.Hull, new Basis(Vector3.Right, -0.5f));
        k.Box(motor + new Vector3(0.05f, 0.085f, 0), new Vector3(0.1f, 0.02f, 0.1f), Palette.Hull);
        k.Rivets(motor + new Vector3(0.02f, 0.1f, 0.035f), motor + new Vector3(0.08f, 0.1f, 0.035f), 2, 0.022f, Palette.Steel);
        k.Rivets(motor + new Vector3(0.06f, 0.09f, 0.0f), motor + new Vector3(0.06f, -0.06f, 0.07f), 3, 0.022f, Palette.Steel);
        Kit pulley = k.Group(new Vector3(0.84f, motor.Y, motor.Z), new Basis(Vector3.Right, swing * 3f));
        SorterWheel(pulley, 0.045f, 6);

        // The chain between them.
        foreach (float s in new[] { -1f, 1f })
        {
            k.Rod(new Vector3(0.83f, py + (s * 0.1f), 0.5f), new Vector3(0.83f, motor.Y + (s * 0.045f), motor.Z), 0.012f, Palette.DarkIron, 5);
        }

        // Power entry on the west: a junction box on a post, its cable to the ground, and the status lamp.
        k.Rod(new Vector3(0.24f, 0.06f, 0.55f), new Vector3(0.24f, 0.3f, 0.55f), 0.02f, Palette.DarkIron, 6);
        k.Slab(0.17f, 0.5f, 0.14f, 0.12f, 0.12f, Palette.Rust, 0.26f);
        k.Box(new Vector3(0.24f, 0.32f, 0.625f), new Vector3(0.1f, 0.08f, 0.015f), Palette.Hull);
        k.Slab(0.18f, 0.5f, 0.12f, 0.1f, 0.02f, Palette.HullDark, 0.38f);
        k.Cable(new Vector3(0.2f, 0.27f, 0.6f), new Vector3(0.12f, 0.02f, 0.72f), 0.04f, Palette.Rubber);
        k.Cable(new Vector3(0.3f, 0.3f, 0.6f), motor + new Vector3(-0.12f, 0, 0), 0.05f, Palette.Rubber);
        k.Cyl(new Vector3(0.24f, 0.38f, 0.56f), 0.03f, 0.03f, Palette.DarkIron, -1, 8);
        k.Ball(new Vector3(0.24f, 0.42f, 0.56f), 0.022f, Palette.Glow(accent, 2f));
        k.Light(new Vector3(0.24f, 0.46f, 0.6f), accent, 0.4f, 0.3f);

        // The boom: two painted flat bars with cross pins, a hub, a counterweight on the short end.
        Kit boom = k.Group(pivot, new Basis(Vector3.Right, swing));
        const float len = 0.5f;
        foreach (float x in new[] { -0.035f, 0.035f })
        {
            boom.Box(new Vector3(x, (len - 0.17f) / 2, 0), new Vector3(0.034f, len + 0.17f, 0.055f), arm);
        }

        // A dark web plate between the bars, with lightening holes punched along it, and pins through the bars.
        boom.Box(new Vector3(0, (len - 0.17f) / 2, -0.005f), new Vector3(0.05f, len + 0.12f, 0.014f), Palette.DarkIron);
        for (float y = 0.1f; y < len - 0.05f; y += 0.12f)
        {
            boom.Rod(new Vector3(0, y, -0.02f), new Vector3(0, y, 0.01f), 0.02f, Palette.Paint(new Color(0.05f, 0.045f, 0.04f), 0, 1), 10);
            boom.Rod(new Vector3(-0.055f, y + 0.06f, 0.012f), new Vector3(0.055f, y + 0.06f, 0.012f), 0.011f, Palette.Steel, 6);
        }

        boom.Rod(new Vector3(-0.06f, 0, 0), new Vector3(0.06f, 0, 0), 0.05f, Palette.DarkIron, 12);
        boom.Rod(new Vector3(-0.07f, 0, 0), new Vector3(0.07f, 0, 0), 0.024f, SorterBright, 8);
        boom.Box(new Vector3(0, -0.2f, 0), new Vector3(0.13f, 0.1f, 0.1f), Palette.Rust);
        boom.Box(new Vector3(0, -0.2f, 0), new Vector3(0.14f, 0.025f, 0.11f), Palette.Steel);
        boom.Rivets(new Vector3(-0.04f, -0.2f, 0.052f), new Vector3(0.04f, -0.2f, 0.052f), 2, 0.022f, Palette.Steel);

        // The claw hangs level from a pin at the boom's tip and opens at either end of the stroke.
        Kit claw = boom.Group(new Vector3(0, len, 0), new Basis(Vector3.Right, -swing));
        float open = Mathf.Pow(Mathf.Abs((2 * t) - 1), 3);
        claw.Rod(new Vector3(-0.05f, 0, 0), new Vector3(0.05f, 0, 0), 0.018f, SorterBright, 8);
        claw.Box(new Vector3(0, -0.04f, 0), new Vector3(0.1f, 0.05f, 0.06f), Palette.DarkIron);
        foreach (float s in new[] { -1f, 1f })
        {
            Basis jaw = new Basis(Vector3.Back, s * (0.15f + (open * 0.45f)));
            claw.Box(new Vector3(s * 0.04f, -0.11f, 0), new Vector3(0.024f, 0.1f, 0.05f), SorterBright, jaw);
        }
    }

    /// <summary>A toothed wheel standing in the north-south plane, turning about the kit's X axis.</summary>
    private static void SorterWheel(Kit k, float radius, int teeth)
    {
        k.Rod(new Vector3(-0.015f, 0, 0), new Vector3(0.015f, 0, 0), radius, Palette.DarkIron, 18);
        for (int i = 0; i < teeth; i++)
        {
            float a = i * Mathf.Tau / teeth;
            Vector3 at = new Vector3(0, Mathf.Cos(a) * radius, Mathf.Sin(a) * radius);
            k.Box(at, new Vector3(0.03f, 0.025f, 0.03f), SorterBright, new Basis(Vector3.Right, a));
        }

        k.Rod(new Vector3(-0.02f, radius * 0.55f, 0), new Vector3(0.02f, radius * 0.55f, 0), 0.022f, Palette.Steel, 6);
    }

    /// <summary>Polished steel, rubbed bright where the claw grips.</summary>
    private static Material SorterBright => Palette.Weathered(new Color(0.8f, 0.78f, 0.74f), 0.35f, 0.35f, rust: 0.05f, grime: 0.2f, streaks: 0.1f, wear: 0.6f);

    /// <summary>The accent colour toned down to a worn paint.</summary>
    private static Color SorterMuted(Color c) => c.Lerp(new Color(0.5f, 0.42f, 0.3f), 0.06f);
}
