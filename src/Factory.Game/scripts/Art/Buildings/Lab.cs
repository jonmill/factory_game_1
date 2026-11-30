using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Research Station: the lander's instrument pod on timber skids, fed research cores by a hopper, with a relay mast.</summary>
    private static ModelDef LabModel => new("lab", 2, 2, 1.75f, LabBuild, Frames: 16, Fps: 10, Glows: true, Reach: 1.3f);

    private const float LabR = 0.6f;

    private static readonly Vector3 LabC = new Vector3(0.8f, 0f, 0.88f);

    /// <summary>A basis turning a part's +z (its face) toward the octagon face at angle <paramref name="theta"/>.</summary>
    private static Basis LabFace(float theta) => Yaw((Mathf.Pi / 2) - theta);

    /// <summary>The outward direction of the drum at angle <paramref name="theta"/>.</summary>
    private static Vector3 LabDir(float theta) => new Vector3(Mathf.Cos(theta), 0, Mathf.Sin(theta));

    private static void LabBuild(Kit k, Color accent)
    {
        LabBase(k);
        LabDrum(k, accent);
        LabRoof(k, accent);
        LabMast(k, accent);
        LabHopper(k, accent);
        LabBench(k, accent);
        LabPower(k);
    }

    /// <summary>Two timber sleepers with iron feet, so the pod stands off the ground.</summary>
    private static void LabBase(Kit k)
    {
        foreach (float z in new[] { 0.42f, 1.18f })
        {
            k.Slab(0.14f, z, 1.36f, 0.2f, 0.08f, Palette.Timber);
            k.Rivets(new Vector3(0.2f, 0.08f, z + 0.1f), new Vector3(1.44f, 0.08f, z + 0.1f), 2, 0.024f, Palette.DarkIron);
        }

        foreach ((float x, float z) in new[] { (0.42f, 0.52f), (1.18f, 0.52f), (0.42f, 1.28f), (1.18f, 1.28f) })
        {
            k.Cyl(new Vector3(x, 0.08f, z), 0.06f, 0.02f, Palette.DarkIron, -1, 8);
            k.Rod(new Vector3(x, 0.09f, z), new Vector3(x + ((LabC.X - x) * 0.25f), 0.2f, z + ((LabC.Z - z) * 0.25f)), 0.035f, Palette.DarkIron, 8);
        }
    }

    /// <summary>The octagonal hull drum with bands, riveted seams, patches and glowing portholes.</summary>
    private static void LabDrum(Kit k, Color accent)
    {
        Kit d = k.Group(LabC, Yaw(Mathf.Pi / 8));
        d.Cyl(new Vector3(0, 0.17f, 0), LabR + 0.04f, 0.07f, Palette.DarkIron, -1, 8);
        d.Cyl(new Vector3(0, 0.24f, 0), LabR, 0.5f, Palette.Hull, LabR - 0.02f, 8);
        d.Cyl(new Vector3(0, 0.24f, 0), LabR + 0.015f, 0.05f, Palette.DarkIron, -1, 8);
        d.Cyl(new Vector3(0, 0.69f, 0), LabR - 0.005f, 0.05f, Palette.DarkIron, -1, 8);

        float apothem = LabR * Mathf.Cos(Mathf.Pi / 8);

        // Riveted vertical seams at the eight corners.
        for (int i = 0; i < 8; i++)
        {
            float a = (Mathf.Pi / 8) + (i * Mathf.Pi / 4);
            Vector3 o = LabC + (LabDir(a) * (LabR + 0.005f));
            k.Rivets(o + new Vector3(0, 0.33f, 0), o + new Vector3(0, 0.64f, 0), 4, 0.022f, Palette.DarkIron);
        }

        // A rusted patch plate on the south-west face and a cleaner replacement panel on the east.
        float sw = 3 * Mathf.Pi / 4;
        k.Box(LabC + (LabDir(sw) * (apothem + 0.012f)) + new Vector3(0, 0.42f, 0), new Vector3(0.3f, 0.26f, 0.02f), Palette.Rust, LabFace(sw));
        for (int i = 0; i < 4; i++)
        {
            float sx = ((i % 2) - 0.5f) * 0.24f, sy = ((i / 2) - 0.5f) * 0.2f;
            k.Ball(LabC + (LabDir(sw) * (apothem + 0.025f)) + (LabFace(sw) * new Vector3(sx, 0, 0)) + new Vector3(0, 0.42f + sy, 0), 0.022f, Palette.Steel);
        }

        k.Box(LabC + (LabDir(0) * (apothem + 0.01f)) + new Vector3(0, 0.46f, 0), new Vector3(0.28f, 0.3f, 0.015f), Palette.Weathered(new Color(0.6f, 0.57f, 0.5f), 0.1f, 0.45f, 0.02f, 0.3f, 0.2f, 0.5f), LabFace(0));

        // A ladder up the west face to the roof, with a polished grab rail at the top.
        Vector3 west = LabDir(Mathf.Pi) * (apothem + 0.05f);
        k.Ladder(LabC + west + new Vector3(0, 0.08f, 0.05f), LabC + west + new Vector3(0, 0.82f, 0.05f), Vector3.Left, Palette.Steel);
        k.Pipe(0.016f, Palette.Steel, LabC + new Vector3(-apothem + 0.06f, 0.77f, -0.12f), LabC + new Vector3(-apothem + 0.06f, 0.92f, -0.12f), LabC + new Vector3(-apothem + 0.06f, 0.92f, 0.2f), LabC + new Vector3(-apothem + 0.06f, 0.77f, 0.2f));

        // Two portholes on the faces the camera sees, glowing with the analyser inside.
        float pulse = 0.5f + (0.5f * Mathf.Sin(k.Spin * 2));
        foreach (float a in new[] { Mathf.Pi / 4, Mathf.Pi / 2 })
        {
            Basis f = LabFace(a);
            Vector3 p = LabC + (LabDir(a) * apothem) + new Vector3(0, 0.47f, 0);
            k.Box(p, new Vector3(0.17f, 0.17f, 0.02f), Palette.Glow(accent, 1.1f + (0.7f * pulse)), f);
            k.Ring(p + (LabDir(a) * 0.012f), 0.085f, 0.11f, Palette.DarkIron, f * Pitch(Mathf.Pi / 2));
            for (int i = 0; i < 6; i++)
            {
                float b = i * Mathf.Tau / 6;
                k.Ball(p + (LabDir(a) * 0.03f) + (f * new Vector3(Mathf.Cos(b) * 0.098f, Mathf.Sin(b) * 0.098f, 0)), 0.022f, Palette.Steel);
            }
        }

        k.Light(LabC + (LabDir(Mathf.Pi * 0.4f) * (apothem + 0.2f)) + new Vector3(0, 0.45f, 0), accent, 0.7f, 0.2f + (0.15f * pulse));
    }

    /// <summary>The roof: a glass viewport over the turning sample carousel, a cooling fan and roof fittings.</summary>
    private static void LabRoof(Kit k, Color accent)
    {
        const float top = 0.74f;
        Kit r = k.Group(LabC, Yaw(Mathf.Pi / 8));
        r.Cyl(new Vector3(0, top, 0), LabR - 0.02f, 0.03f, Palette.Hull, LabR - 0.05f, 8);

        // A ring of bolts round the roof rim and a riveted seam across its south-west quarter.
        k.BoltCircle(LabC + new Vector3(0, top + 0.03f, 0), LabR - 0.1f, 20, Palette.DarkIron);
        k.Rivets(LabC + new Vector3(-0.5f, top + 0.035f, 0.22f), LabC + new Vector3(-0.2f, top + 0.035f, 0.5f), 5, 0.022f, Palette.DarkIron);

        // A rusted patch plate bolted over the east of the roof, and a hatch on the north-west.
        k.Box(LabC + new Vector3(0.38f, top + 0.04f, 0.08f), new Vector3(0.16f, 0.02f, 0.34f), Palette.Rust, Yaw(0.4f));
        k.Rivets(LabC + new Vector3(0.33f, top + 0.05f, -0.06f), LabC + new Vector3(0.45f, top + 0.05f, 0.22f), 4, 0.022f, Palette.Steel);
        k.Slab(LabC.X - 0.42f, LabC.Z - 0.2f, 0.14f, 0.18f, 0.03f, Palette.DarkIron, top + 0.03f);
        k.Rod(new Vector3(LabC.X - 0.4f, top + 0.08f, LabC.Z - 0.11f), new Vector3(LabC.X - 0.3f, top + 0.08f, LabC.Z - 0.11f), 0.01f, Palette.Steel, 4);

        // Viewport collar, bolted, with the carousel and analyser under a glass dome.
        Vector3 v = LabC + new Vector3(-0.1f, top + 0.03f, 0.06f);
        k.Cyl(v, 0.32f, 0.05f, Palette.DarkIron, 0.31f, 24);
        k.BoltCircle(v + new Vector3(0, 0.05f, 0), 0.29f, 12, Palette.Steel);
        Kit car = k.Group(v + new Vector3(0, 0.05f, 0), Yaw(k.Spin));
        car.Cyl(Vector3.Zero, 0.22f, 0.025f, Palette.Iron, -1, 18);
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.Tau / 6;
            Vector3 at = new Vector3(Mathf.Cos(a) * 0.15f, 0.025f, Mathf.Sin(a) * 0.15f);
            car.Cyl(at, 0.035f, 0.1f, Palette.Glass, -1, 10);
            car.Cyl(at, 0.028f, 0.06f, i % 2 == 0 ? Palette.Glow(accent, 1.6f) : Palette.Copper, -1, 10);
        }

        float throb = 0.5f + (0.5f * Mathf.Sin(k.Spin * 2));
        k.Cyl(v + new Vector3(0, 0.05f, 0), 0.05f, 0.08f, Palette.DarkIron, 0.035f, 10);
        k.Ball(v + new Vector3(0, 0.16f, 0), 0.05f, Palette.Glow(accent.Lightened(0.35f), 2.2f + (1f * throb)));
        k.Light(v + new Vector3(0, 0.3f, 0), accent, 0.6f, 0.25f + (0.15f * throb));
        k.Ball(v + new Vector3(0, 0.04f, 0), 0.27f, Palette.ClearGlass, true);
        k.Ring(v + new Vector3(0, 0.04f, 0), 0.27f, 0.295f, Palette.Steel, Pitch(Mathf.Pi / 2));
        k.Ring(v + new Vector3(0, 0.04f, 0), 0.27f, 0.295f, Palette.Steel, Roll(Mathf.Pi / 2));
        k.Ball(v + new Vector3(0, 0.33f, 0), 0.035f, Palette.Steel);

        // Cooling fan in a ring housing, to the north-east of the dome.
        Vector3 fan = LabC + new Vector3(0.3f, top + 0.03f, -0.3f);
        k.Cyl(fan, 0.11f, 0.05f, Palette.DarkIron, -1, 16);
        k.Ring(fan + new Vector3(0, 0.05f, 0), 0.1f, 0.125f, Palette.Steel);
        k.Cyl(fan + new Vector3(0, 0.01f, 0), 0.09f, 0.045f, Palette.Paint(new Color(0.04f, 0.035f, 0.03f), 0, 1), -1, 16);
        Kit blades = k.Group(fan + new Vector3(0, 0.05f, 0), Yaw(k.Spin * 3));
        for (int i = 0; i < 4; i++)
        {
            blades.Box(new Vector3(0, 0, 0), new Vector3(0.17f, 0.01f, 0.04f), Palette.Steel, Yaw(i * Mathf.Pi / 4) * Pitch(0.35f));
        }

        blades.Cyl(Vector3.Zero, 0.025f, 0.02f, Palette.Iron, -1, 8);
        k.Rod(fan + new Vector3(-0.1f, 0.06f, 0), fan + new Vector3(0.1f, 0.06f, 0), 0.008f, Palette.DarkIron, 4);

        // A polished coolant line from the fan housing down the roof to the junction box.
        k.Pipe(0.024f, Palette.Steel, fan + new Vector3(0.02f, 0.05f, 0.11f), LabC + new Vector3(0.34f, top + 0.07f, 0.12f), LabC + new Vector3(0.22f, top + 0.07f, 0.34f));

        // A junction box and a pipe stub at the south-east of the roof.
        k.Slab(LabC.X + 0.14f, LabC.Z + 0.3f, 0.14f, 0.12f, 0.08f, Palette.DarkIron, top + 0.03f);
        k.Rivets(new Vector3(LabC.X + 0.16f, top + 0.11f, LabC.Z + 0.42f), new Vector3(LabC.X + 0.26f, top + 0.11f, LabC.Z + 0.42f), 2, 0.022f, Palette.Steel);
    }

    /// <summary>The relay mast: a three-legged lattice with a copper coil, a sweeping salvaged dish and a blinking beacon.</summary>
    private static void LabMast(Kit k, Color accent)
    {
        Vector3 m = new Vector3(1.68f, 0, 0.36f);
        const float h = 1.42f;
        Vector3[] feet = new Vector3[3];
        for (int i = 0; i < 3; i++)
        {
            float a = (i * Mathf.Tau / 3) + 0.4f;
            feet[i] = m + new Vector3(Mathf.Cos(a) * 0.17f, 0, Mathf.Sin(a) * 0.17f);
            k.Slab(feet[i].X - 0.05f, feet[i].Z - 0.05f, 0.1f, 0.1f, 0.05f, Palette.Concrete);
            k.Rod(feet[i] + new Vector3(0, 0.04f, 0), m + new Vector3(0, h, 0), 0.018f, Palette.DarkIron, 6);
        }

        for (int j = 1; j <= 4; j++)
        {
            float f0 = (j - 1) / 5f, f1 = j / 5f;
            for (int i = 0; i < 3; i++)
            {
                Vector3 a0 = feet[i].Lerp(m + new Vector3(0, h, 0), f0) + new Vector3(0, f0 > 0 ? 0 : 0.04f, 0);
                Vector3 b1 = feet[(i + 1) % 3].Lerp(m + new Vector3(0, h, 0), f1);
                k.Rod(a0, b1, 0.009f, Palette.Iron, 4);
            }
        }

        k.Ring(m + new Vector3(0, h * 0.72f, 0), 0.05f, 0.08f, Palette.Copper);
        k.Ring(m + new Vector3(0, (h * 0.72f) + 0.045f, 0), 0.05f, 0.08f, Palette.Copper);

        // The dish sweeps back and forth once per loop.
        Kit dish = k.Group(m + new Vector3(0, h, 0), Yaw(0.2f + (Mathf.Sin(k.Spin) * 0.7f)));
        dish.Cyl(Vector3.Zero, 0.03f, 0.08f, Palette.DarkIron, -1, 8);
        Kit bowl = dish.Group(new Vector3(0, 0.1f, 0.02f), Pitch(1.0f));
        bowl.Cyl(new Vector3(0, -0.04f, 0), 0.05f, 0.06f, Palette.Hull, 0.16f, 20);
        bowl.Ring(new Vector3(0, 0.02f, 0), 0.155f, 0.175f, Palette.Steel);
        bowl.Rod(Vector3.Zero, new Vector3(0, 0.16f, 0), 0.01f, Palette.Steel, 4);
        bowl.Ball(new Vector3(0, 0.17f, 0), 0.025f, Palette.Copper);

        // Beacon on a stalk: on for one frame in four.
        bool on = ((int)(k.Phase * 16) % 4) == 0;
        k.Rod(m + new Vector3(0, h - 0.3f, 0), m + new Vector3(0.12f, h - 0.15f, 0.02f), 0.01f, Palette.DarkIron, 4);
        k.Ball(m + new Vector3(0.12f, h - 0.13f, 0.02f), 0.035f, Palette.Glow(accent, on ? 4f : 0.6f));
        if (on)
        {
            k.Light(m + new Vector3(0.12f, h - 0.13f, 0.02f), accent, 0.8f, 0.8f);
        }
    }

    /// <summary>The core hopper: a riveted iron funnel on a timber frame, with a chute into the drum and cores waiting in a tray.</summary>
    private static void LabHopper(Kit k, Color accent)
    {
        Vector3 hp = new Vector3(1.6f, 0, 1.42f);
        foreach ((float dx, float dz) in new[] { (-0.17f, -0.15f), (0.17f, -0.15f), (-0.17f, 0.15f), (0.17f, 0.15f) })
        {
            k.Slab(hp.X + dx - 0.03f, hp.Z + dz - 0.03f, 0.06f, 0.06f, 0.5f, Palette.Timber);
        }

        k.Rod(hp + new Vector3(-0.17f, 0.12f, 0.15f), hp + new Vector3(0.17f, 0.4f, 0.15f), 0.018f, Palette.Timber, 4);
        // A square funnel of four riveted iron plates, leaning out, with a steel lip.
        k.Slab(hp.X - 0.06f, hp.Z - 0.06f, 0.12f, 0.12f, 0.06f, Palette.Iron, 0.32f);
        k.Slab(hp.X - 0.17f, hp.Z - 0.17f, 0.34f, 0.34f, 0.02f, Palette.Paint(new Color(0.05f, 0.045f, 0.04f), 0, 1), 0.4f);
        for (int i = 0; i < 4; i++)
        {
            Basis turn = Yaw(i * Mathf.Pi / 2);
            k.Box(hp + (turn * new Vector3(0, 0.48f, 0.15f)), new Vector3(0.36f, 0.24f, 0.025f), i == 0 ? Palette.Rust : Palette.Iron, turn * Pitch(-0.35f));
            k.Box(hp + (turn * new Vector3(0, 0.6f, 0.19f)), new Vector3(0.4f, 0.025f, 0.035f), Palette.Steel, turn);
        }

        k.Rivets(hp + new Vector3(-0.14f, 0.52f, 0.19f), hp + new Vector3(0.14f, 0.52f, 0.19f), 4, 0.022f, Palette.Steel);
        k.Rivets(hp + new Vector3(0.19f, 0.52f, -0.14f), hp + new Vector3(0.19f, 0.52f, 0.14f), 4, 0.022f, Palette.Steel);

        // Two cores sitting in the hopper mouth.
        k.Box(hp + new Vector3(-0.05f, 0.46f, 0.02f), new Vector3(0.07f, 0.07f, 0.07f), Palette.Paint(new Color(0.35f, 0.45f, 0.5f), 0.4f, 0.4f), Yaw(0.3f));
        k.Box(hp + new Vector3(0.06f, 0.45f, -0.04f), new Vector3(0.07f, 0.07f, 0.07f), Palette.Paint(new Color(0.5f, 0.38f, 0.2f), 0.4f, 0.4f), Yaw(-0.4f));

        // Chute from the hopper's base into the drum's south-east face.
        float se = Mathf.Pi / 4;
        Vector3 into = LabC + (LabDir(se) * (LabR - 0.02f)) + new Vector3(0, 0.32f, 0);
        k.Pipe(0.05f, Palette.Rust, hp + new Vector3(0, 0.36f, 0), hp + new Vector3(-0.12f, 0.36f, -0.12f), into);
        k.Ball(hp + new Vector3(-0.06f, 0.36f, -0.06f), 0.03f, Palette.Glow(accent, 1.2f + (1.4f * Mathf.Max(0, Mathf.Sin(k.Spin * 4)))));
    }

    /// <summary>The bench: a timber work table with a salvaged console, an instrument case and a crate of empties.</summary>
    private static void LabBench(Kit k, Color accent)
    {
        const float x = 0.12f, z = 1.52f, w = 0.72f, d = 0.32f, h = 0.34f;
        foreach ((float lx, float lz) in new[] { (x + 0.03f, z + 0.03f), (x + w - 0.07f, z + 0.03f), (x + 0.03f, z + d - 0.07f), (x + w - 0.07f, z + d - 0.07f) })
        {
            k.Slab(lx, lz, 0.04f, 0.04f, h, Palette.Timber);
        }

        k.Slab(x, z, w, d, 0.035f, Palette.Timber, h);
        k.Rod(new Vector3(x + 0.05f, 0.08f, z + d - 0.05f), new Vector3(x + w - 0.05f, 0.08f, z + d - 0.05f), 0.012f, Palette.Timber, 4);

        // Console: a hull box with a screen tilted up at the camera.
        float cy = h + 0.035f;
        k.Slab(x + 0.06f, z + 0.04f, 0.32f, 0.2f, 0.16f, Palette.HullDark, cy);
        Basis tilt = Pitch(-0.7f);
        Vector3 sc = new Vector3(x + 0.22f, cy + 0.17f, z + 0.15f);
        k.Box(sc, new Vector3(0.28f, 0.16f, 0.03f), Palette.DarkIron, tilt);
        k.Box(sc + (tilt * new Vector3(0, 0, 0.018f)), new Vector3(0.22f, 0.11f, 0.01f), Palette.Glow(accent.Darkened(0.2f), 1.2f + (0.5f * Mathf.Sin(k.Spin * 4))), tilt);
        k.Rivets(new Vector3(x + 0.1f, cy + 0.04f, z + 0.245f), new Vector3(x + 0.34f, cy + 0.04f, z + 0.245f), 4, 0.022f, Palette.Steel);
        k.Gauge(new Vector3(x + 0.48f, cy, z + 0.12f));
        k.Slab(x + 0.44f, z + 0.18f, 0.22f, 0.12f, 0.08f, Palette.Rust, cy);
        k.Ball(new Vector3(x + 0.62f, cy + 0.1f, z + 0.24f), 0.024f, Palette.Glow(new Color(0.4f, 1f, 0.5f), ((int)(k.Phase * 16) % 5) < 3 ? 2.5f : 0.5f));

        // Cable from the console up into the drum.
        k.Cable(new Vector3(x + 0.2f, cy + 0.08f, z + 0.04f), LabC + (LabDir(3 * Mathf.Pi / 4) * (LabR * 0.95f)) + new Vector3(0, 0.3f, 0), 0.08f, Palette.Rubber);

        // A crate of spent cores beside the bench.
        k.Slab(0.9f, 1.66f, 0.24f, 0.2f, 0.16f, Palette.Timber);
        k.Box(new Vector3(0.97f, 0.19f, 1.74f), new Vector3(0.07f, 0.06f, 0.07f), Palette.Paint(new Color(0.3f, 0.3f, 0.32f), 0.4f, 0.5f), Yaw(0.5f));
    }

    /// <summary>A power post with an insulator to the west, its cable dropping into the drum.</summary>
    private static void LabPower(Kit k)
    {
        Vector3 p = new Vector3(0.12f, 0, 0.3f);
        k.Slab(p.X - 0.05f, p.Z - 0.05f, 0.1f, 0.1f, 0.04f, Palette.Concrete);
        k.Cyl(p, 0.035f, 0.9f, Palette.Timber, 0.03f, 8);
        k.Rod(p + new Vector3(-0.1f, 0.82f, 0), p + new Vector3(0.1f, 0.82f, 0), 0.02f, Palette.Timber, 6);
        k.Cyl(p + new Vector3(0.08f, 0.84f, 0), 0.025f, 0.06f, Palette.Paint(new Color(0.55f, 0.5f, 0.42f), 0.1f, 0.3f), 0.018f, 8);
        Vector3 entry = LabC + (LabDir(Mathf.Pi * 1.2f) * (LabR * 0.95f)) + new Vector3(0, 0.6f, 0);
        k.Cable(p + new Vector3(0.08f, 0.88f, 0), entry, 0.1f, Palette.Rubber);
        k.Cyl(entry + new Vector3(0, -0.04f, 0), 0.04f, 0.06f, Palette.DarkIron, -1, 8);
    }
}
