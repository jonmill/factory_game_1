using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    private static readonly Vector3 _latticePylonCore = new Vector3(0.5f, 0, 0.5f);

    private const float LatticePylonWaist = 2.3f;

    /// <summary>The lattice pylon: a galvanised steel tower on four concrete footings, with an asymmetric crossarm of suspension insulators, a peak insulator (the wire anchor), a blinking warning lamp, an anemometer and a breaker cabinet at its foot.</summary>
    private static ModelDef LatticePylonModel => new("lattice-pylon", 1, 1, 3.25f, LatticePylonBuild, Frames: 16, Fps: 8, Glows: true, Reach: 1.2f, Overhang: 0.2f, Anchor: _latticePylonCore + new Vector3(0, 2.98f, 0));

    private static Material LatticePylonGalv => Palette.Weathered(new Color(0.64f, 0.64f, 0.6f), 0.7f, 0.32f, rust: 0.3f, grime: 0.45f, streaks: 0.55f, wear: 0.8f, wearColor: new Color(0.86f, 0.86f, 0.82f));

    private static Material LatticePylonGlaze => Palette.Weathered(new Color(0.58f, 0.72f, 0.66f), 0.2f, 0.12f, rust: 0f, grime: 0.3f, streaks: 0.25f, wear: 0.6f, wearColor: new Color(0.82f, 0.9f, 0.86f));

    /// <summary>Where leg <paramref name="i"/> (0 NW, 1 NE, 2 SE, 3 SW) sits at height <paramref name="y"/>.</summary>
    private static Vector3 LatticePylonLeg(int i, float y)
    {
        float t = Mathf.Clamp(y / LatticePylonWaist, 0, 1);
        float h = Mathf.Lerp(0.35f, 0.085f, Mathf.Pow(t, 0.62f));
        if (y > LatticePylonWaist)
        {
            h = Mathf.Lerp(0.085f, 0.03f, (y - LatticePylonWaist) / 0.5f);
        }

        float sx = i is 0 or 3 ? -1 : 1;
        float sz = i is 0 or 1 ? -1 : 1;

        return _latticePylonCore + new Vector3(sx * h, y, sz * h);
    }

    private static void LatticePylonBuild(Kit k, Color accent)
    {
        Material galv = LatticePylonGalv;
        Vector3 c = _latticePylonCore;

        // Four concrete footings with stub angles and anchor bolts.
        for (int i = 0; i < 4; i++)
        {
            Vector3 f = LatticePylonLeg(i, 0);
            k.Bevel(f.X - 0.085f, f.Z - 0.085f, 0.17f, 0.17f, 0.07f, 0.03f, Palette.Concrete, -0.01f);
            k.Box(f + new Vector3(0, 0.075f, 0), new Vector3(0.09f, 0.025f, 0.09f), Palette.DarkIron);
            foreach ((float dx, float dz) in new[] { (-0.032f, -0.032f), (0.032f, -0.032f), (0.032f, 0.032f), (-0.032f, 0.032f) })
            {
                k.Cyl(f + new Vector3(dx, 0.085f, dz), 0.012f, 0.025f, Palette.Steel, -1, 6);
            }
        }

        // The four main legs, slightly heavier angle near the ground.
        float[] levels = [0.08f, 0.5f, 0.88f, 1.24f, 1.56f, 1.84f, 2.08f, LatticePylonWaist];
        for (int i = 0; i < 4; i++)
        {
            k.Rod(LatticePylonLeg(i, 0.06f), LatticePylonLeg(i, LatticePylonWaist), 0.024f, galv, 6);
            k.Rod(LatticePylonLeg(i, LatticePylonWaist), LatticePylonLeg(i, 2.8f), 0.018f, galv, 6);
        }

        // Horizontal struts and cross-bracing on every face; a gusset bolt at each south-face joint.
        for (int l = 0; l < levels.Length; l++)
        {
            float y = levels[l];
            for (int i = 0; i < 4; i++)
            {
                k.Rod(LatticePylonLeg(i, y), LatticePylonLeg((i + 1) % 4, y), 0.013f, galv, 5);
                if (l + 1 < levels.Length)
                {
                    float y2 = levels[l + 1];
                    k.Rod(LatticePylonLeg(i, y), LatticePylonLeg((i + 1) % 4, y2), 0.011f, galv, 4);
                    k.Rod(LatticePylonLeg((i + 1) % 4, y), LatticePylonLeg(i, y2), 0.011f, galv, 4);
                }
            }

            foreach (int i in new[] { 2, 3 })
            {
                k.Box(LatticePylonLeg(i, y) + new Vector3(0, 0, 0.012f), new Vector3(0.05f, 0.045f, 0.012f), Palette.DarkIron);
                k.Ball(LatticePylonLeg(i, y) + new Vector3(0, 0, 0.022f), 0.013f, Palette.Steel);
            }
        }

        // Head above the waist: bracing up to the peak.
        foreach (float y in new[] { 2.55f, 2.78f })
        {
            for (int i = 0; i < 4; i++)
            {
                k.Rod(LatticePylonLeg(i, y), LatticePylonLeg((i + 1) % 4, y), 0.011f, galv, 4);
            }
        }

        for (int i = 0; i < 4; i++)
        {
            k.Rod(LatticePylonLeg(i, LatticePylonWaist), LatticePylonLeg((i + 1) % 4, 2.55f), 0.01f, galv, 4);
        }

        k.Box(c + new Vector3(0, 2.82f, 0), new Vector3(0.11f, 0.03f, 0.11f), Palette.DarkIron);

        LatticePylonArms(k, galv);
        LatticePylonPeak(k);
        LatticePylonAntiClimb(k);
        LatticePylonLadder(k);
        LatticePylonCabinet(k, accent);

        // Ground: a spool of spare conductor and a stack of spare bracing angles.
        Vector3 spool = new Vector3(0.12f, 0, 0.5f);
        k.Cyl(spool, 0.075f, 0.022f, Palette.Timber, -1, 12);
        k.Cyl(spool + new Vector3(0, 0.022f, 0), 0.05f, 0.07f, Palette.Copper, -1, 12);
        k.Cyl(spool + new Vector3(0, 0.092f, 0), 0.075f, 0.022f, Palette.Timber, -1, 12);
        for (int j = 0; j < 3; j++)
        {
            k.Box(new Vector3(0.82f, 0.014f + (j * 0.024f), 0.5f + (j * 0.012f)), new Vector3(0.05f, 0.022f, 0.3f), j == 1 ? Palette.Rust : galv, new Basis(Vector3.Up, 0.12f * j));
        }
    }

    /// <summary>The crossarms: a long lower arm (east-heavy) with two suspension strings, and a short upper arm to the west with a third.</summary>
    private static void LatticePylonArms(Kit k, Material galv)
    {
        float y = 2.36f;
        float west = -0.07f;
        float east = 1.18f;
        foreach (float dz in new[] { -0.06f, 0.06f })
        {
            k.Rod(new Vector3(west, y, 0.5f + dz), new Vector3(east, y, 0.5f + dz), 0.016f, galv, 5);
        }

        k.Rod(new Vector3(0.33f, y + 0.17f, 0.5f), new Vector3(east, y + 0.02f, 0.5f), 0.014f, galv, 5);
        k.Rod(new Vector3(0.45f, y + 0.12f, 0.5f), new Vector3(west, y + 0.02f, 0.5f), 0.014f, galv, 5);
        for (float x = 0.0f; x < 1.14f; x += 0.15f)
        {
            if (x > 0.36f && x < 0.64f)
            {
                continue;
            }

            float top = x > 0.5f ? Mathf.Lerp(y + 0.17f, y + 0.02f, (x - 0.33f) / (east - 0.33f)) : Mathf.Lerp(y + 0.12f, y + 0.02f, (0.45f - x) / 0.52f);
            k.Rod(new Vector3(x, y, 0.44f), new Vector3(x + 0.07f, top, 0.5f), 0.009f, galv, 4);
            k.Rod(new Vector3(x, y, 0.56f), new Vector3(x + 0.07f, top, 0.5f), 0.009f, galv, 4);
            k.Rod(new Vector3(x, y, 0.44f), new Vector3(x, y, 0.56f), 0.009f, galv, 4);
        }

        // Upper short arm to the west.
        float uy = 2.64f;
        k.Rod(new Vector3(0.48f, uy, 0.5f), new Vector3(0.12f, uy, 0.5f), 0.015f, galv, 5);
        k.Rod(new Vector3(0.47f, uy - 0.18f, 0.5f), new Vector3(0.14f, uy - 0.01f, 0.5f), 0.011f, galv, 4);

        Vector3[] hangs = [new Vector3(east - 0.04f, y, 0.5f), new Vector3(west + 0.04f, y, 0.5f), new Vector3(0.14f, uy, 0.5f)];
        Vector3 anchor = _latticePylonCore + new Vector3(0, 2.94f, 0);
        foreach (Vector3 h in hangs)
        {
            Vector3 clamp = LatticePylonString(k, h, 5);
            k.Cable(clamp, new Vector3(0.5f + (Mathf.Sign(h.X - 0.5f) * 0.1f), 2.3f, 0.6f), 0.06f, Palette.Copper);
        }

        // The jumpers meet at a bus clamp on the south face; one copper riser climbs to the peak insulator.
        Vector3 bus = new Vector3(0.5f, 2.3f, 0.6f);
        k.Rod(bus + new Vector3(-0.11f, 0, 0), bus + new Vector3(0.11f, 0, 0), 0.016f, Palette.Copper, 6);
        k.Box(bus, new Vector3(0.07f, 0.05f, 0.04f), Palette.DarkIron);
        k.Pipe(0.013f, Palette.Copper, bus + new Vector3(0, 0.025f, 0), new Vector3(0.5f, 2.6f, 0.56f), new Vector3(0.5f, 2.84f, 0.53f), anchor + new Vector3(0, -0.03f, 0.03f));
    }

    /// <summary>A suspension string of glazed discs hanging from <paramref name="from"/>; returns the conductor clamp.</summary>
    private static Vector3 LatticePylonString(Kit k, Vector3 from, int discs)
    {
        k.Box(from + new Vector3(0, -0.015f, 0), new Vector3(0.04f, 0.03f, 0.04f), Palette.DarkIron);
        for (int d = 0; d < discs; d++)
        {
            Vector3 at = from + new Vector3(0, -0.06f - (d * 0.034f), 0);
            k.Cyl(at, 0.05f, 0.018f, LatticePylonGlaze, 0.034f, 12);
            k.Cyl(at + new Vector3(0, 0.016f, 0), 0.018f, 0.016f, LatticePylonGlaze, -1, 8);
        }

        Vector3 clamp = from + new Vector3(0, -0.1f - (discs * 0.034f), 0);
        k.Box(clamp + new Vector3(0, 0.02f, 0), new Vector3(0.06f, 0.03f, 0.03f), Palette.Steel);

        return clamp;
    }

    /// <summary>The peak: a tall insulator (the wire anchor), an earth spike, a caged warning lamp that blinks twice a loop and a cup anemometer that turns once.</summary>
    private static void LatticePylonPeak(Kit k)
    {
        Vector3 c = _latticePylonCore;
        Vector3 top = c + new Vector3(0, 2.835f, 0);

        // Anchor insulator: stacked glazed sheds on the cap.
        for (int d = 0; d < 3; d++)
        {
            k.Cyl(top + new Vector3(0, 0.01f + (d * 0.032f), 0), 0.04f, 0.018f, LatticePylonGlaze, 0.03f, 12);
        }

        k.Cyl(top + new Vector3(0, 0.1f, 0), 0.026f, 0.03f, Palette.Steel, 0.02f, 8);

        // Lamp mast, offset north-east, with a hooded aviation lamp.
        Vector3 mast = c + new Vector3(0.05f, 2.84f, -0.05f);
        k.Rod(mast, mast + new Vector3(0, 0.28f, 0), 0.012f, Palette.DarkIron, 6);
        Vector3 lamp = mast + new Vector3(0, 0.3f, 0);
        k.Cyl(lamp + new Vector3(0, -0.02f, 0), 0.035f, 0.02f, Palette.DarkIron, -1, 10);
        int frame = Mathf.RoundToInt(k.Phase * 16) % 16;
        bool lit = frame % 8 < 3;
        Color red = new Color(1f, 0.3f, 0.15f);
        k.Ball(lamp + new Vector3(0, 0.012f, 0), 0.03f, lit ? Palette.Glow(red, 3f) : Palette.Paint(new Color(0.35f, 0.1f, 0.06f), 0.1f, 0.3f));
        k.Cyl(lamp + new Vector3(0, 0.042f, 0), 0.03f, 0.015f, Palette.DarkIron, 0.012f, 10);
        if (lit)
        {
            k.Light(lamp, red, 0.9f, 0.8f);
        }

        // Anemometer on a side arm to the south-west: three cups, one full turn per loop.
        Vector3 hub = c + new Vector3(-0.17f, 2.86f, 0.06f);
        k.Rod(c + new Vector3(-0.03f, 2.8f, 0.03f), hub + new Vector3(0, -0.04f, 0), 0.01f, Palette.DarkIron, 5);
        k.Rod(hub + new Vector3(0, -0.05f, 0), hub + new Vector3(0, 0.04f, 0), 0.01f, Palette.DarkIron, 5);
        Kit spin = k.Group(hub + new Vector3(0, 0.04f, 0), new Basis(Vector3.Up, k.Spin));
        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.Tau / 3f;
            Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 side = new Vector3(-d.Z, 0, d.X);
            spin.Rod(Vector3.Zero, d * 0.1f, 0.007f, Palette.Steel, 4);
            spin.Ball((d * 0.1f) + (side * 0.012f), 0.024f, i == 0 ? Palette.Yellow : Palette.Steel, true);
        }

        spin.Cyl(new Vector3(0, -0.01f, 0), 0.018f, 0.025f, Palette.DarkIron, 0.012f, 8);
    }

    /// <summary>A band of barbed anti-climb spikes round the legs above head height, with a hazard plate on the south face.</summary>
    private static void LatticePylonAntiClimb(Kit k)
    {
        float y = 0.7f;
        for (int i = 0; i < 4; i++)
        {
            Vector3 a = LatticePylonLeg(i, y);
            Vector3 b = LatticePylonLeg((i + 1) % 4, y);
            Vector3 outward = ((a + b) * 0.5f) - (_latticePylonCore with { Y = y });
            outward = outward.Normalized();
            for (int s = 0; s <= 4; s++)
            {
                Vector3 p = a.Lerp(b, s / 4f);
                k.Rod(p, p + (outward * 0.07f) + new Vector3(0, 0.05f, 0), 0.008f, Palette.DarkIron, 4);
            }
        }

        // Danger plate on the south face, bolted to the strut.
        Vector3 plate = (LatticePylonLeg(2, 0.5f) + LatticePylonLeg(3, 0.5f)) * 0.5f;
        k.Box(plate + new Vector3(0, -0.06f, 0.015f), new Vector3(0.2f, 0.13f, 0.012f), Palette.Paint(new Color(0.78f, 0.74f, 0.64f), 0.1f, 0.6f));
        k.Box(plate + new Vector3(0, -0.02f, 0.023f), new Vector3(0.18f, 0.03f, 0.006f), Palette.Hazard);
        k.Box(plate + new Vector3(0, -0.085f, 0.023f), new Vector3(0.05f, 0.06f, 0.006f), Palette.Oxide, new Basis(Vector3.Back, 0.5f));
        k.Rivets(plate + new Vector3(-0.08f, 0.0f, 0.024f), plate + new Vector3(0.08f, 0.0f, 0.024f), 2, 0.012f, Palette.Steel);
    }

    /// <summary>Step bolts up the south-east leg to the crossarm.</summary>
    private static void LatticePylonLadder(Kit k)
    {
        for (float y = 0.85f; y < 2.3f; y += 0.13f)
        {
            Vector3 p = LatticePylonLeg(2, y);
            float s = Mathf.RoundToInt(y / 0.13f) % 2 == 0 ? 1 : -1;
            k.Rod(p, p + new Vector3(s * 0.06f, 0, 0.05f), 0.009f, Palette.Steel, 4);
        }

        // A linesman's rest platform cantilevered off the south-east corner, with a railing.
        float y0 = 1.24f;
        Vector3 corner = LatticePylonLeg(2, y0);
        Vector3 a = corner + new Vector3(-0.2f, 0, -0.02f);
        k.Box(corner + new Vector3(-0.02f, -0.012f, 0.06f), new Vector3(0.34f, 0.022f, 0.2f), Palette.DarkIron);
        for (int g = 0; g < 5; g++)
        {
            k.Box(corner + new Vector3(-0.17f + (g * 0.075f), 0.003f, 0.06f), new Vector3(0.022f, 0.012f, 0.19f), LatticePylonGalv);
        }

        k.Rod(a + new Vector3(0, -0.01f, 0), LatticePylonLeg(2, y0 - 0.3f) + new Vector3(-0.1f, 0, 0), 0.01f, LatticePylonGalv, 4);
        k.Rod(corner + new Vector3(0.14f, -0.01f, 0.15f), LatticePylonLeg(2, y0 - 0.3f), 0.01f, LatticePylonGalv, 4);
        Vector3[] posts = [corner + new Vector3(-0.18f, 0, 0.16f), corner + new Vector3(0.14f, 0, 0.16f), corner + new Vector3(0.14f, 0, -0.03f)];
        foreach (Vector3 q in posts)
        {
            k.Rod(q, q + new Vector3(0, 0.17f, 0), 0.009f, Palette.Yellow, 4);
        }

        k.Rod(posts[0] + new Vector3(0, 0.17f, 0), posts[1] + new Vector3(0, 0.17f, 0), 0.01f, Palette.Yellow, 4);
        k.Rod(posts[1] + new Vector3(0, 0.17f, 0), posts[2] + new Vector3(0, 0.17f, 0), 0.01f, Palette.Yellow, 4);
        k.Rod(posts[0] + new Vector3(0, 0.09f, 0), posts[1] + new Vector3(0, 0.09f, 0), 0.008f, Palette.Yellow, 4);
        k.Rivets(corner + new Vector3(-0.17f, -0.003f, 0.162f), corner + new Vector3(0.13f, -0.003f, 0.162f), 4, 0.011f, Palette.Steel);
    }

    /// <summary>A painted breaker cabinet on a frame at the south-west foot, fed by a conduit down the leg, with an indicator in the pylon's colour.</summary>
    private static void LatticePylonCabinet(Kit k, Color accent)
    {
        Vector3 c = new Vector3(0.5f, 0, 0.91f);
        Material paint = Palette.Oxide;
        k.Rod(c + new Vector3(-0.1f, 0, -0.02f), c + new Vector3(-0.1f, 0.12f, -0.02f), 0.012f, Palette.DarkIron, 5);
        k.Rod(c + new Vector3(0.1f, 0, -0.02f), c + new Vector3(0.1f, 0.12f, -0.02f), 0.012f, Palette.DarkIron, 5);
        k.Box(c + new Vector3(0, 0.25f, 0), new Vector3(0.24f, 0.28f, 0.12f), paint);
        k.Box(c + new Vector3(0, 0.4f, 0.005f), new Vector3(0.28f, 0.025f, 0.15f), Palette.DarkIron);
        k.Box(c + new Vector3(-0.005f, 0.24f, 0.063f), new Vector3(0.19f, 0.22f, 0.01f), Palette.Weathered(new Color(0.42f, 0.17f, 0.11f), 0.15f, 0.55f, rust: 0.4f, grime: 0.6f, streaks: 0.6f, wear: 0.6f));
        k.Box(c + new Vector3(0.11f, 0.24f, 0.06f), new Vector3(0.022f, 0.16f, 0.022f), Palette.DarkIron);
        k.Box(c + new Vector3(-0.06f, 0.18f, 0.072f), new Vector3(0.022f, 0.05f, 0.022f), Palette.Steel);
        k.Box(c + new Vector3(0.02f, 0.32f, 0.07f), new Vector3(0.09f, 0.04f, 0.008f), Palette.Hazard);
        k.Ball(c + new Vector3(-0.06f, 0.33f, 0.07f), 0.018f, Palette.Glow(accent, 1.8f));
        k.Light(c + new Vector3(-0.06f, 0.33f, 0.12f), accent, 0.5f, 0.35f);
        k.Rivets(c + new Vector3(-0.1f, 0.38f, 0.062f), c + new Vector3(0.1f, 0.38f, 0.062f), 4, 0.011f, Palette.Steel);

        // Conduit from the crossarm down the south-west leg into the cabinet top, and a ground run.
        Vector3 leg = LatticePylonLeg(3, 0.5f) + new Vector3(0.025f, 0, 0.025f);
        k.Rod(LatticePylonLeg(3, 2.3f) + new Vector3(0.02f, 0, 0.02f), leg, 0.014f, Palette.Rubber, 6);
        k.Pipe(0.018f, Palette.DarkIron, leg, leg + new Vector3(0, -0.04f, 0), new Vector3(c.X - 0.06f, 0.46f, c.Z), new Vector3(c.X - 0.06f, 0.4f, c.Z));
        k.Pipe(0.018f, Palette.DarkIron, c + new Vector3(0.06f, 0.11f, 0), c + new Vector3(0.06f, 0.02f, 0), c + new Vector3(0.06f, 0.02f, 0.26f));
        k.Box(c + new Vector3(0.06f, 0.01f, 0.27f), new Vector3(0.07f, 0.03f, 0.05f), Palette.Concrete);
    }
}
