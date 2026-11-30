using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    private static readonly Vector3 _powerPoleFoot = new Vector3(0.42f, 0, 0.44f);

    /// <summary>The power pole: a timber mast in a rubble cairn, with a braced crossarm of ceramic insulators, a drop cable to a scrap junction box, a lamp and a guy wire.</summary>
    private static ModelDef PowerPoleModel => new("power-pole", 1, 1, 2.1f, PowerPoleBuild, Glows: true, Reach: 1.0f, Anchor: _powerPoleFoot + new Vector3(0, 1.98f, 0));

    private static Material PowerPoleCeramic => Palette.Weathered(new Color(0.84f, 0.8f, 0.7f), 0f, 0.25f, rust: 0f, grime: 0.4f, streaks: 0.4f, wear: 0.3f);

    private static void PowerPoleBuild(Kit k, Color accent)
    {
        Vector3 p = _powerPoleFoot;
        Material lash = Palette.Weathered(new Color(0.36f, 0.3f, 0.2f), 0f, 0.9f, rust: 0f, grime: 0.6f, streaks: 0.3f, wear: 0.2f);

        // Rubble cairn and timber wedges holding the mast plumb.
        PowerPoleCairn(k, p);

        // The mast: a hand-cut log, thinner at the top, with an iron band where it was split and bound.
        k.Cyl(p, 0.076f, 1.86f, Palette.Timber, 0.052f, 9);
        foreach (float y in new[] { 0.42f, 0.47f })
        {
            k.Cyl(p + new Vector3(0, y, 0), 0.074f, 0.03f, Palette.DarkIron, 0.073f, 12);
        }

        k.Rivets(p + new Vector3(-0.02f, 0.445f, 0.075f), p + new Vector3(0.03f, 0.445f, 0.075f), 2, 0.022f, Palette.Steel);

        // Pole cap: a rusted plate cone against the rain, with the top insulator (the wire anchor).
        k.Cyl(p + new Vector3(0, 1.84f, 0), 0.07f, 0.04f, Palette.Rust, 0.035f, 8);
        PowerPoleInsulator(k, p + new Vector3(0, 1.88f, 0), 3);

        // Crossarm: offset east, braced on the long side only.
        float arm = 1.66f;
        k.Box(new Vector3(p.X + 0.1f, arm, p.Z), new Vector3(0.8f, 0.065f, 0.075f), Palette.Timber);
        k.Box(new Vector3(p.X, arm, p.Z), new Vector3(0.16f, 0.1f, 0.09f), Palette.DarkIron);
        k.Rivets(new Vector3(p.X - 0.05f, arm, p.Z + 0.048f), new Vector3(p.X + 0.05f, arm, p.Z + 0.048f), 3, 0.02f, Palette.Steel);
        k.Rod(new Vector3(p.X + 0.05f, 1.32f, p.Z + 0.02f), new Vector3(p.X + 0.38f, arm - 0.03f, p.Z + 0.02f), 0.016f, Palette.Iron, 6);
        k.Rod(new Vector3(p.X - 0.04f, 1.44f, p.Z + 0.02f), new Vector3(p.X - 0.22f, arm - 0.03f, p.Z + 0.02f), 0.014f, lash, 5);
        float[] pins = [p.X - 0.26f, p.X + 0.2f, p.X + 0.46f];
        foreach (float x in pins)
        {
            PowerPoleInsulator(k, new Vector3(x, arm + 0.033f, p.Z), 2);
        }

        // Copper jumpers from the arm insulators to the top one, binding wire round the arm.
        Vector3 top = p + new Vector3(0, 1.96f, 0);
        foreach (float x in pins)
        {
            k.Cable(new Vector3(x, arm + 0.12f, p.Z), top, 0.06f, Palette.Copper);
        }

        foreach (float x in new[] { p.X - 0.14f, p.X + 0.32f })
        {
            k.Cyl(new Vector3(x, arm - 0.04f, p.Z), 0.047f, 0.022f, Palette.Copper, -1, 8);
        }

        // Drop cable down the camera side of the mast to a scavenged junction box, then into the ground.
        Material rubber = Palette.Rubber;
        float face = p.Z + 0.072f;
        k.Cable(top + new Vector3(0, -0.02f, 0.02f), new Vector3(p.X + 0.03f, 1.45f, face + 0.01f), 0.05f, rubber);
        k.Rod(new Vector3(p.X + 0.03f, 1.45f, face + 0.01f), new Vector3(p.X + 0.03f, 1.06f, face + 0.01f), 0.016f, rubber, 6);
        PowerPoleJunction(k, new Vector3(p.X + 0.03f, 0.92f, face + 0.055f), accent);
        k.Rod(new Vector3(p.X - 0.03f, 0.8f, face + 0.01f), new Vector3(p.X - 0.03f, 0.08f, face + 0.01f), 0.016f, rubber, 6);
        k.Pipe(0.02f, Palette.DarkIron, new Vector3(p.X - 0.03f, 0.3f, face + 0.012f), new Vector3(p.X - 0.03f, 0.02f, face + 0.012f), new Vector3(p.X - 0.03f, 0.02f, face + 0.14f));
        foreach (float y in new[] { 0.62f, 1.25f, 1.4f })
        {
            k.Box(new Vector3(p.X + 0.0f, y, face + 0.012f), new Vector3(0.1f, 0.022f, 0.025f), Palette.DarkIron);
        }

        // Climbing pegs, alternating sides.
        for (int i = 0; i < 4; i++)
        {
            float y = 0.62f + (i * 0.24f);
            float s = i % 2 == 0 ? -1 : 1;
            k.Rod(p + new Vector3(s * 0.05f, y, -0.02f), p + new Vector3(s * 0.17f, y + 0.02f, -0.03f), 0.014f, Palette.Iron, 5);
        }

        // Lamp on a bracket toward the camera.
        Vector3 lamp = new Vector3(p.X - 0.06f, 1.2f, p.Z + 0.25f);
        k.Rod(new Vector3(p.X - 0.03f, 1.3f, face), lamp + new Vector3(0, 0.08f, 0), 0.014f, Palette.DarkIron, 6);
        k.Rod(new Vector3(p.X - 0.03f, 1.16f, face), new Vector3(p.X - 0.05f, 1.27f, lamp.Z - 0.05f), 0.011f, Palette.DarkIron, 5);
        k.Cyl(lamp + new Vector3(0, 0.02f, 0), 0.058f, 0.055f, Palette.DarkIron, 0.022f, 10);
        k.Ball(lamp + new Vector3(0, 0.01f, 0), 0.032f, Palette.Glow(accent, 2.2f));
        k.Light(lamp + new Vector3(0, -0.06f, 0.03f), accent, 1.0f, 0.7f);

        // Guy wire to a staked anchor in the south-east corner, with a turnbuckle.
        Vector3 stake = new Vector3(0.86f, 0.1f, 0.86f);
        Vector3 hook = p + new Vector3(0.05f, 1.5f, 0.04f);
        k.Rod(hook, stake + new Vector3(0, 0.04f, 0), 0.011f, Palette.Iron, 5);
        Vector3 buckle = hook.Lerp(stake, 0.82f);
        k.Rod(buckle - ((stake - hook).Normalized() * 0.07f), buckle + ((stake - hook).Normalized() * 0.07f), 0.016f, Palette.DarkIron, 6);
        k.Cyl(new Vector3(stake.X, 0, stake.Z), 0.035f, 0.15f, Palette.Timber, 0.028f, 7);
        k.Cyl(new Vector3(stake.X, 0.1f, stake.Z), 0.04f, 0.025f, Palette.DarkIron, -1, 8);
        k.Box(new Vector3(stake.X - 0.06f, 0.02f, stake.Z + 0.04f), new Vector3(0.09f, 0.045f, 0.07f), Palette.Concrete, new Basis(Vector3.Up, 0.7f));

        // Ground: a coil of spare cable and a scrap of hull plate.
        k.Ring(new Vector3(0.2f, 0.025f, 0.78f), 0.07f, 0.11f, rubber);
        k.Ring(new Vector3(0.21f, 0.05f, 0.77f), 0.065f, 0.1f, rubber);
        k.Box(new Vector3(0.74f, 0.012f, 0.26f), new Vector3(0.16f, 0.022f, 0.12f), Palette.HullDark, new Basis(Vector3.Up, 0.4f));
        k.Rivets(new Vector3(0.69f, 0.026f, 0.23f), new Vector3(0.79f, 0.026f, 0.29f), 3, 0.014f, Palette.Steel);
    }

    /// <summary>A rubble cairn of stones round the mast foot, with driven timber wedges.</summary>
    private static void PowerPoleCairn(Kit k, Vector3 p)
    {
        (float A, float R, float S)[] stones =
        [
            (0.2f, 0.12f, 0.07f), (1.3f, 0.13f, 0.06f), (2.3f, 0.12f, 0.075f), (3.2f, 0.13f, 0.06f),
            (4.2f, 0.12f, 0.07f), (5.2f, 0.13f, 0.065f), (0.75f, 0.19f, 0.045f), (2.8f, 0.2f, 0.05f), (4.7f, 0.19f, 0.04f),
        ];
        int i = 0;
        foreach ((float a, float r, float sz) in stones)
        {
            Material m = i % 4 == 0 ? Palette.Brick : Palette.Concrete;
            float h = (sz * 0.9f) + (i % 3 * 0.015f);
            Basis turn = new Basis(Vector3.Up, (a * 1.7f) + i) * new Basis(Vector3.Right, ((i % 2) - 0.5f) * 0.35f);
            k.Box(p + new Vector3(Mathf.Cos(a) * r, h * 0.4f, Mathf.Sin(a) * r), new Vector3(sz * 2f, h, sz * 1.5f), m, turn);
            i++;
        }

        foreach (float a in new[] { 0.6f, 2.6f, 4.4f })
        {
            Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            k.Box(p + (d * 0.085f) + new Vector3(0, 0.09f, 0), new Vector3(0.04f, 0.15f, 0.035f), Palette.Timber, new Basis(Vector3.Up, -a) * new Basis(Vector3.Back, 0.3f));
        }
    }

    /// <summary>A stacked-disc insulator on an iron pin.</summary>
    private static void PowerPoleInsulator(Kit k, Vector3 at, int discs)
    {
        k.Cyl(at, 0.018f, 0.03f, Palette.DarkIron, -1, 6);
        for (int d = 0; d < discs; d++)
        {
            Vector3 c = at + new Vector3(0, 0.025f + (d * 0.032f), 0);
            k.Cyl(c, 0.046f, 0.02f, PowerPoleCeramic, 0.036f, 12);
            k.Cyl(c + new Vector3(0, 0.02f, 0), 0.026f, 0.012f, PowerPoleCeramic, -1, 10);
        }

        k.Ball(at + new Vector3(0, 0.03f + (discs * 0.032f), 0), 0.024f, PowerPoleCeramic);
    }

    /// <summary>A junction box cut from lander hull plate, with a fuse lever and a small lamp of the pole's colour.</summary>
    private static void PowerPoleJunction(Kit k, Vector3 c, Color accent)
    {
        k.Box(c, new Vector3(0.2f, 0.24f, 0.08f), Palette.Hull);
        k.Box(c + new Vector3(0, 0.13f, 0.008f), new Vector3(0.23f, 0.025f, 0.1f), Palette.Rust);
        k.Box(c + new Vector3(0, -0.02f, 0.042f), new Vector3(0.14f, 0.15f, 0.012f), Palette.HullDark);
        foreach ((float x, float y) in new[] { (-0.08f, 0.095f), (0.08f, 0.095f), (-0.08f, -0.1f), (0.08f, -0.1f) })
        {
            k.Ball(c + new Vector3(x, y, 0.04f), 0.022f, Palette.Steel);
        }

        k.Rod(c + new Vector3(0.1f, 0.02f, 0), c + new Vector3(0.15f, 0.06f, 0.02f), 0.012f, Palette.DarkIron, 5);
        k.Ball(c + new Vector3(0.15f, 0.06f, 0.02f), 0.022f, Palette.Paint(Muted(accent), 0.2f, 0.5f));
    }
}
