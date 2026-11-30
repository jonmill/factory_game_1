using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Precision Fabricator: a rotary index table feeding four jigs past an articulated robot arm.</summary>
    private static ModelDef AssemblerMk2Model => new("assembler-mk2", 3, 3, 2.3f, AssemblerMk2Build, Frames: 16, Fps: 10, Glows: true, Reach: 1.3f, Puffs: [(new Vector3(1.45f, 0.75f, 1.45f), Emit.Sparks)]);

    private static readonly Vector3 AssemblerMk2TableC = new Vector3(1.2f, 0, 1.62f);

    private static readonly Vector3 AssemblerMk2Pedestal = new Vector3(2.3f, 0, 0.8f);

    private const float AssemblerMk2Deck = 0.16f;

    private const float AssemblerMk2TableTop = 0.6f;

    /// <summary>Polished steel where parts and tools rub it bright.</summary>
    private static Material AssemblerMk2Polished => Palette.Weathered(new Color(0.8f, 0.79f, 0.76f), 0.4f, 0.3f, rust: 0f, grime: 0.15f, streaks: 0.1f, wear: 0.6f);

    private static Material AssemblerMk2Black => Palette.Paint(new Color(0.045f, 0.042f, 0.04f), 0, 1);

    private static void AssemblerMk2Build(Kit k, Color accent)
    {
        int frame = Mathf.RoundToInt(k.Phase * 16) % 16;

        AssemblerMk2Ground(k);
        AssemblerMk2Table(k, accent);
        AssemblerMk2Cabinet(k, accent, frame);
        AssemblerMk2Magazine(k, accent);
        AssemblerMk2Output(k, accent, frame);
        AssemblerMk2Radiator(k);
        AssemblerMk2Guards(k, accent, frame);
        AssemblerMk2Arm(k, accent);
    }

    /// <summary>Index cycle: 0..4 across the loop; the fractional part is the step within one index.</summary>
    private static float AssemblerMk2Step(Kit k) => k.Phase * 4;

    /// <summary>The table angle: a quarter turn in the first half of each index, then a dwell.</summary>
    private static float AssemblerMk2TableAngle(Kit k)
    {
        float s = AssemblerMk2Step(k);
        float i = Mathf.Floor(s), t = s - i;
        float m = Mathf.Clamp(t / 0.45f, 0, 1);
        m = m * m * (3 - (2 * m));
        return (i + m) * Mathf.Pi / 2;
    }

    /// <summary>How far the tool is down: 0 while the table turns, 1 at the bottom of the dwell.</summary>
    private static float AssemblerMk2Dip(Kit k)
    {
        float s = AssemblerMk2Step(k);
        float t = s - Mathf.Floor(s);
        return t < 0.4f ? 0 : Mathf.Sin(Mathf.Pi * (t - 0.4f) / 0.6f);
    }

    /// <summary>Two steel skids on concrete footings and the composite deck plate between them.</summary>
    private static void AssemblerMk2Ground(Kit k)
    {
        // Oil and dust stain under the table.
        k.Cyl(new Vector3(1.4f, 0, 1.7f), 0.75f, 0.005f, Palette.Paint(new Color(0.1f, 0.085f, 0.07f), 0.2f, 0.6f), -1, 20);

        foreach (float z in new[] { 0.32f, 2.5f })
        {
            foreach (float x in new[] { 0.22f, 1.5f, 2.78f })
            {
                k.Slab(x - 0.14f, z - 0.12f, 0.28f, 0.24f, 0.05f, Palette.Concrete);
            }

            // An I-beam skid: flanges and web.
            k.Slab(0.1f, z - 0.08f, 2.8f, 0.16f, 0.025f, Palette.DarkIron, 0.05f);
            k.Slab(0.1f, z - 0.025f, 2.8f, 0.05f, 0.06f, Palette.DarkIron, 0.075f);
            k.Slab(0.1f, z - 0.08f, 2.8f, 0.16f, 0.025f, Palette.Steel, 0.135f);
            k.Rivets(new Vector3(0.16f, 0.165f, z + 0.06f), new Vector3(2.84f, 0.165f, z + 0.06f), 16, 0.014f, Palette.Steel);
            foreach (float x in new[] { 0.22f, 1.5f, 2.78f })
            {
                k.Cyl(new Vector3(x - 0.09f, 0.05f, z + 0.09f), 0.025f, 0.04f, Palette.Steel, -1, 6);
                k.Cyl(new Vector3(x + 0.09f, 0.05f, z + 0.09f), 0.025f, 0.04f, Palette.Steel, -1, 6);
            }
        }

        // Deck plate: dark composite, in bolted sections, short of the footprint so ground shows.
        for (int i = 0; i < 4; i++)
        {
            float x = 0.2f + (i * 0.64f);
            float d = i == 3 ? 0.86f : 1.98f;
            k.Slab(x, 0.42f, 0.62f, d, 0.03f, Palette.HullDark, 0.13f);
            if (i == 3)
            {
                continue;
            }

            k.Rivets(new Vector3(x + 0.04f, AssemblerMk2Deck + 0.003f, 2.36f), new Vector3(x + 0.58f, AssemblerMk2Deck + 0.003f, 2.36f), 4, 0.013f, Palette.Steel);
        }

        // A spare-blank tote left on the ground by the south-west footing, and the power conduit coming in at the north-west.
        k.Bevel(0.62f, 2.64f, 0.36f, 0.26f, 0.14f, 0.04f, Palette.HullDark);
        k.Slab(0.66f, 2.68f, 0.28f, 0.18f, 0.01f, AssemblerMk2Black, 0.14f);
        for (int i = 0; i < 3; i++)
        {
            k.Cyl(new Vector3(0.71f + (i * 0.09f), 0.1f, 2.77f), 0.04f, 0.05f, i == 1 ? Palette.Copper : Palette.Iron, -1, 10);
        }

        k.Slab(0.04f, 0.1f, 0.14f, 0.2f, 0.05f, Palette.Concrete);
        k.Pipe(0.035f, Palette.Rubber, new Vector3(0.1f, 0.05f, 0.2f), new Vector3(0.1f, 0.4f, 0.2f), new Vector3(0.22f, 0.4f, 0.2f));
        k.Slab(0.2f, 0.14f, 0.06f, 0.16f, 0.14f, Palette.Oxide, 0.33f);

        // Hazard edge on the south lip, where people walk up to the cell.
        k.Slab(0.2f, 2.38f, 2.54f, 0.04f, 0.035f, Palette.Hazard, 0.13f);
    }

    /// <summary>The rotary index table: a drum, a polished turntable and four jigs carrying parts.</summary>
    private static void AssemblerMk2Table(Kit k, Color accent)
    {
        Vector3 c = AssemblerMk2TableC;
        float top = AssemblerMk2TableTop;

        // Fixed drum with a bolted base ring and an access hatch facing the camera.
        k.Cyl(new Vector3(c.X, AssemblerMk2Deck, c.Z), 0.6f, 0.05f, Palette.DarkIron, -1, 24);
        k.BoltCircle(new Vector3(c.X, AssemblerMk2Deck + 0.05f, c.Z), 0.56f, 12, Palette.Steel);
        k.Cyl(new Vector3(c.X, AssemblerMk2Deck + 0.05f, c.Z), 0.52f, top - AssemblerMk2Deck - 0.1f, Palette.Hull, 0.54f, 24);
        k.Box(new Vector3(c.X + 0.12f, 0.36f, c.Z + 0.52f), new Vector3(0.34f, 0.2f, 0.03f), Palette.HullDark, Yaw(-0.1f));
        k.Vent(new Vector3(c.X + 0.12f, 0.36f, c.Z + 0.54f), 0.26f, 0.12f, Vector3.Back, Palette.Steel);
        k.Box(new Vector3(c.X - 0.38f, 0.38f, c.Z + 0.38f), new Vector3(0.04f, 0.04f, 0.03f), Palette.Glow(accent, 2.5f), Yaw(0.78f));

        // Index ring between drum and turntable.
        k.Cyl(new Vector3(c.X, top - 0.05f, c.Z), 0.56f, 0.03f, Palette.DarkIron, -1, 28);

        Kit t = k.Group(new Vector3(c.X, top, c.Z), Yaw(AssemblerMk2TableAngle(k)));
        t.Cyl(new Vector3(0, -0.02f, 0), 0.6f, 0.04f, AssemblerMk2Polished, -1, 32);
        t.Cyl(new Vector3(0, 0.02f, 0), 0.5f, 0.012f, Palette.HullDark, -1, 28);
        t.Cyl(new Vector3(0, 0.02f, 0), 0.16f, 0.08f, Palette.Steel, 0.12f, 16);
        t.BoltCircle(new Vector3(0, 0.1f, 0), 0.08f, 6, Palette.DarkIron);
        t.BoltCircle(new Vector3(0, 0.032f, 0), 0.55f, 16, Palette.Steel);

        // Four jigs: a clamp block each, holding a part at a different stage.
        for (int j = 0; j < 4; j++)
        {
            float a = j * Mathf.Pi / 2;
            Vector3 p = new Vector3(Mathf.Cos(a) * 0.37f, 0.032f, Mathf.Sin(a) * 0.37f);
            t.Box(p + new Vector3(0, 0.025f, 0), new Vector3(0.22f, 0.05f, 0.22f), Palette.DarkIron, Yaw(-a));
            t.Box(p + (Yaw(-a) * new Vector3(0.12f, 0.06f, 0)), new Vector3(0.04f, 0.07f, 0.16f), Palette.Steel, Yaw(-a));
            t.Box(p + (Yaw(-a) * new Vector3(-0.12f, 0.06f, 0)), new Vector3(0.04f, 0.07f, 0.16f), Palette.Steel, Yaw(-a));
            Vector3 q = p + new Vector3(0, 0.05f, 0);
            switch (j)
            {
                case 0:
                    AssemblerMk2Cog(t, q, 0.08f);
                    break;

                case 1:
                    t.Box(q + new Vector3(0, 0.012f, 0), new Vector3(0.16f, 0.024f, 0.12f), Palette.Paint(new Color(0.12f, 0.3f, 0.2f), 0.2f, 0.5f), Yaw(-a));
                    t.Box(q + new Vector3(0.02f, 0.03f, 0), new Vector3(0.05f, 0.015f, 0.05f), Palette.DarkIron, Yaw(-a));
                    break;

                case 2:
                    t.Cyl(q, 0.05f, 0.1f, Palette.Copper, -1, 12);
                    t.Cyl(q + new Vector3(0, 0.1f, 0), 0.03f, 0.02f, Palette.Steel, -1, 10);
                    break;

                default:
                    t.Box(q + new Vector3(0, 0.015f, 0), new Vector3(0.15f, 0.03f, 0.15f), Palette.Iron, Yaw(-a));
                    break;
            }
        }
    }

    /// <summary>Light-curtain posts on the open south side of the table: the cell's guard, read by the controller.</summary>
    private static void AssemblerMk2Guards(Kit k, Color accent, int frame)
    {
        foreach ((float x, float z, int seed) in new[] { (0.58f, 2.22f, 0), (1.62f, 2.3f, 2) })
        {
            k.Slab(x - 0.06f, z - 0.06f, 0.12f, 0.12f, 0.03f, Palette.DarkIron, AssemblerMk2Deck);
            k.Slab(x - 0.035f, z - 0.035f, 0.07f, 0.07f, 0.72f, Palette.HullDark, AssemblerMk2Deck + 0.03f);
            k.Slab(x - 0.045f, z - 0.045f, 0.09f, 0.09f, 0.04f, Palette.Hull, AssemblerMk2Deck + 0.75f);
            for (int i = 0; i < 4; i++)
            {
                bool lit = ((frame + seed + i) % 6) != 0;
                k.Box(new Vector3(x, AssemblerMk2Deck + 0.18f + (i * 0.15f), z + 0.038f), new Vector3(0.03f, 0.03f, 0.012f), lit ? Palette.Glow(accent, 2.2f) : AssemblerMk2Black);
            }
        }
    }

    /// <summary>A drive cog lying flat: a disc with teeth.</summary>
    private static void AssemblerMk2Cog(Kit k, Vector3 at, float r)
    {
        k.Cyl(at, r, 0.035f, Palette.Steel, -1, 16);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Tau / 8;
            k.Box(at + new Vector3(Mathf.Cos(a) * r, 0.0175f, Mathf.Sin(a) * r), new Vector3(0.035f, 0.035f, 0.028f), Palette.Steel, Yaw(-a));
        }

        k.Cyl(at + new Vector3(0, 0.035f, 0), r * 0.35f, 0.01f, Palette.DarkIron, -1, 10);
    }

    /// <summary>The control cabinet at the north-west: a chamfered composite housing, screen, fan and sensor mast.</summary>
    private static void AssemblerMk2Cabinet(Kit k, Color accent, int frame)
    {
        const float x = 0.2f, z = 0.18f, w = 0.82f, d = 0.6f, h = 1.3f;
        float y0 = AssemblerMk2Deck;

        // Feet, then the housing.
        k.Slab(x + 0.04f, z + 0.04f, w - 0.08f, d - 0.08f, 0.06f, Palette.DarkIron, y0);
        k.Bevel(x, z, w, d, h - y0 - 0.06f, 0.09f, Palette.HullDark, y0 + 0.06f);

        // Bone hull door panels on the south face, with hinges and a latch.
        float fz = z + d + 0.012f;
        k.Box(new Vector3(x + 0.22f, 0.62f, fz), new Vector3(0.34f, 0.72f, 0.025f), Palette.Hull);
        for (int i = 0; i < 3; i++)
        {
            k.Box(new Vector3(x + 0.06f, 0.36f + (i * 0.26f), fz + 0.015f), new Vector3(0.03f, 0.07f, 0.03f), Palette.Steel);
        }

        k.Box(new Vector3(x + 0.36f, 0.62f, fz + 0.02f), new Vector3(0.03f, 0.12f, 0.025f), AssemblerMk2Polished);
        k.Vent(new Vector3(x + 0.22f, 0.38f, fz + 0.015f), 0.26f, 0.12f, Vector3.Back, Palette.Steel);
        k.Rivets(new Vector3(x + 0.08f, 1.0f, fz + 0.014f), new Vector3(x + 0.36f, 1.0f, fz + 0.014f), 4, 0.013f, Palette.Steel);

        // The screen on the east half, a bar graph rising with the cycle.
        Vector3 scr = new Vector3(x + 0.6f, 0.86f, fz);
        k.Box(scr, new Vector3(0.3f, 0.3f, 0.03f), Palette.Hull);
        k.Box(scr + new Vector3(0, 0, 0.015f), new Vector3(0.24f, 0.22f, 0.02f), AssemblerMk2Black);
        k.Box(scr + new Vector3(0, 0, 0.022f), new Vector3(0.2f, 0.18f, 0.02f), Palette.Glow(accent.Darkened(0.55f), 1f));
        for (int b = 0; b < 4; b++)
        {
            float bh = 0.04f + (0.12f * ((frame + (b * 3)) % 8) / 7f);
            k.Box(scr + new Vector3(-0.075f + (b * 0.05f), -0.09f + (bh / 2), 0.03f), new Vector3(0.03f, bh, 0.015f), Palette.Glow(accent, 2.6f));
        }

        k.Light(scr + new Vector3(0, 0, 0.2f), accent, 0.8f, 0.4f);

        // Status lamps and a key switch under the screen.
        k.Ball(new Vector3(x + 0.52f, 0.62f, fz + 0.02f), 0.026f, Palette.Glow(accent, 3f));
        k.Ball(new Vector3(x + 0.6f, 0.62f, fz + 0.02f), 0.026f, (frame % 5) < 2 ? Palette.Glow(new Color(1f, 0.6f, 0.2f), 3f) : Palette.Paint(new Color(0.3f, 0.16f, 0.07f), 0.1f, 0.4f));
        k.Cyl(new Vector3(x + 0.68f, 0.6f, fz + 0.01f), 0.025f, 0.03f, Palette.Steel, -1, 8);
        k.Gauge(new Vector3(x + 0.6f, 0.44f, fz + 0.01f));

        // Roof: a lip, a cooling fan in a shroud, a hatch, and the sensor mast.
        k.Slab(x - 0.02f, z - 0.02f, w + 0.04f, d + 0.04f, 0.04f, Palette.DarkIron, h);
        k.Rivets(new Vector3(x + 0.03f, h + 0.042f, z + d - 0.01f), new Vector3(x + w - 0.03f, h + 0.042f, z + d - 0.01f), 9, 0.013f, Palette.Steel);
        AssemblerMk2Fan(k, new Vector3(x + 0.56f, h + 0.04f, z + 0.3f));
        k.Slab(x + 0.06f, z + 0.3f, 0.24f, 0.22f, 0.03f, Palette.Hull, h + 0.04f);
        k.BoltCircle(new Vector3(x + 0.18f, h + 0.07f, z + 0.41f), 0.08f, 6, Palette.Steel);

        Vector3 m = new Vector3(x + 0.14f, h + 0.04f, z + 0.14f);
        k.Cyl(m, 0.05f, 0.08f, Palette.DarkIron, -1, 10);
        k.Cyl(m + new Vector3(0, 0.08f, 0), 0.025f, 0.72f, AssemblerMk2Polished, 0.018f, 8);
        k.Ring(m + new Vector3(0, 0.45f, 0), 0.02f, 0.045f, Palette.DarkIron);
        k.Box(m + new Vector3(0.08f, 0.58f, 0), new Vector3(0.16f, 0.025f, 0.025f), Palette.DarkIron);
        k.Cyl(m + new Vector3(0.15f, 0.52f, 0), 0.035f, 0.1f, Palette.Hull, 0.03f, 10);
        bool on = (frame % 8) < 3;
        Vector3 bea = m + new Vector3(0, 0.84f, 0);
        k.Ball(bea, 0.04f, on ? Palette.Glow(accent, 3.2f) : Palette.Paint(accent.Darkened(0.6f), 0.1f, 0.3f));
        k.Cyl(bea + new Vector3(0, 0.035f, 0), 0.035f, 0.02f, Palette.DarkIron, -1, 10);
        if (on)
        {
            k.Light(bea, accent, 0.9f, 0.6f);
        }

        // Cable loom in a tray along the north edge to the arm pedestal.
        k.Slab(x + w, 0.26f, 2.12f - x - w, 0.12f, 0.03f, Palette.Steel, AssemblerMk2Deck);
        k.Rod(new Vector3(x + w, AssemblerMk2Deck + 0.05f, 0.29f), new Vector3(2.08f, AssemblerMk2Deck + 0.05f, 0.29f), 0.022f, Palette.Rubber, 6);
        k.Rod(new Vector3(x + w, AssemblerMk2Deck + 0.05f, 0.34f), new Vector3(2.08f, AssemblerMk2Deck + 0.05f, 0.34f), 0.018f, Palette.Paint(new Color(0.12f, 0.24f, 0.22f), 0.1f, 0.6f), 6);
        k.Rivets(new Vector3(x + w + 0.05f, AssemblerMk2Deck + 0.03f, 0.39f), new Vector3(2.05f, AssemblerMk2Deck + 0.03f, 0.39f), 6, 0.013f, Palette.DarkIron);
    }

    /// <summary>A cooling fan in a round shroud, turning once a loop.</summary>
    private static void AssemblerMk2Fan(Kit k, Vector3 at)
    {
        k.Cyl(at, 0.17f, 0.08f, Palette.Hull, 0.16f, 20);
        k.Ring(at + new Vector3(0, 0.08f, 0), 0.14f, 0.175f, AssemblerMk2Polished);
        k.Cyl(at + new Vector3(0, 0.05f, 0), 0.135f, 0.02f, AssemblerMk2Black, -1, 18);
        Kit fan = k.Group(at + new Vector3(0, 0.07f, 0), Yaw(-k.Spin));
        for (int i = 0; i < 3; i++)
        {
            fan.Box(Vector3.Zero, new Vector3(0.24f, 0.012f, 0.06f), Palette.Steel, Yaw(i * Mathf.Tau / 3) * Pitch(0.4f));
        }

        fan.Cyl(Vector3.Zero, 0.035f, 0.03f, Palette.DarkIron, -1, 10);
        k.Rod(at + new Vector3(-0.16f, 0.09f, 0), at + new Vector3(0.16f, 0.09f, 0), 0.01f, Palette.DarkIron, 4);
    }

    /// <summary>The feed magazine on the west: a glass tube of stacked blanks and a tray onto the table.</summary>
    private static void AssemblerMk2Magazine(Kit k, Color accent)
    {
        Vector3 b = new Vector3(0.38f, AssemblerMk2Deck, 1.72f);
        k.Bevel(b.X - 0.17f, b.Z - 0.17f, 0.34f, 0.34f, 0.32f, 0.06f, Palette.HullDark, b.Y);
        k.Rivets(new Vector3(b.X - 0.12f, b.Y + 0.28f, b.Z + 0.175f), new Vector3(b.X + 0.12f, b.Y + 0.28f, b.Z + 0.175f), 3, 0.013f, Palette.Steel);
        Vector3 g = b + new Vector3(0, 0.32f, 0);
        k.Cyl(g, 0.15f, 0.03f, Palette.DarkIron, -1, 16);

        // Stacked blanks inside the glass, then the glass and its cage straps.
        for (int i = 0; i < 9; i++)
        {
            k.Cyl(g + new Vector3(0, 0.03f + (i * 0.07f), 0), 0.1f, 0.05f, i % 3 == 1 ? Palette.Copper : Palette.Iron, -1, 12);
        }

        k.Cyl(g + new Vector3(0, 0.03f, 0), 0.13f, 0.66f, Palette.ClearGlass, -1, 16);
        foreach (float a in new[] { 0.4f, 2.0f, 3.6f, 5.2f })
        {
            Vector3 o = new Vector3(Mathf.Cos(a) * 0.135f, 0, Mathf.Sin(a) * 0.135f);
            k.Rod(g + o + new Vector3(0, 0.03f, 0), g + o + new Vector3(0, 0.7f, 0), 0.015f, Palette.Steel, 5);
        }

        k.Cyl(g + new Vector3(0, 0.69f, 0), 0.16f, 0.06f, Palette.Hull, 0.14f, 16);
        k.Cyl(g + new Vector3(0, 0.75f, 0), 0.06f, 0.04f, Palette.DarkIron, -1, 10);
        k.Ball(g + new Vector3(0.1f, 0.4f, 0.11f), 0.022f, Palette.Glow(accent, 2.5f));

        // Feed tray from the magazine foot to the table rim.
        k.Box(new Vector3(0.6f, 0.56f, 1.7f), new Vector3(0.26f, 0.025f, 0.14f), AssemblerMk2Polished);
        k.Box(new Vector3(0.6f, 0.59f, 1.63f), new Vector3(0.26f, 0.05f, 0.02f), Palette.DarkIron);
        k.Box(new Vector3(0.6f, 0.59f, 1.77f), new Vector3(0.26f, 0.05f, 0.02f), Palette.DarkIron);
        k.Cyl(new Vector3(0.62f, 0.572f, 1.7f), 0.05f, 0.03f, Palette.Iron, -1, 10);
    }

    /// <summary>The output: a chute off the table's south-east into a lidded tote with a ready lamp.</summary>
    private static void AssemblerMk2Output(Kit k, Color accent, int frame)
    {
        Vector3 a = new Vector3(1.7f, 0.58f, 2.0f), b = new Vector3(2.32f, 0.36f, 2.44f);
        Vector3 mid = (a + b) / 2;
        Basis turn = Basis.LookingAt((b - a).Normalized(), Vector3.Up);
        float len = a.DistanceTo(b);
        k.Box(mid, new Vector3(0.22f, 0.025f, len), AssemblerMk2Polished, turn);
        k.Box(mid + (turn * new Vector3(0.11f, 0.04f, 0)), new Vector3(0.025f, 0.08f, len), Palette.HullDark, turn);
        k.Box(mid + (turn * new Vector3(-0.11f, 0.04f, 0)), new Vector3(0.025f, 0.08f, len), Palette.HullDark, turn);
        k.Rod(new Vector3(mid.X, AssemblerMk2Deck, mid.Z), mid - new Vector3(0, 0.02f, 0), 0.022f, Palette.Steel, 6);

        // The tote: hull walls, dark inside, finished parts and a ready lamp.
        const float tx = 2.22f, tz = 2.3f, tw = 0.6f, td = 0.48f, th = 0.3f;
        k.Slab(tx, tz, tw, td, 0.03f, Palette.DarkIron, 0.13f);
        k.Bevel(tx + 0.02f, tz + 0.02f, tw - 0.04f, td - 0.04f, th, 0.05f, Palette.Hull, 0.16f);
        k.Slab(tx + 0.06f, tz + 0.06f, tw - 0.12f, td - 0.12f, 0.01f, AssemblerMk2Black, 0.16f + th);
        AssemblerMk2Cog(k, new Vector3(tx + 0.2f, 0.16f + th - 0.02f, tz + 0.22f), 0.06f);
        k.Cyl(new Vector3(tx + 0.4f, 0.16f + th - 0.02f, tz + 0.3f), 0.045f, 0.05f, Palette.Copper, -1, 10);
        k.Box(new Vector3(tx + 0.38f, 0.16f + th + 0.01f, tz + 0.15f), new Vector3(0.12f, 0.02f, 0.09f), Palette.Paint(new Color(0.12f, 0.3f, 0.2f), 0.2f, 0.5f), Yaw(0.3f));
        k.Rivets(new Vector3(tx + 0.06f, 0.24f, tz + td - 0.005f), new Vector3(tx + tw - 0.06f, 0.24f, tz + td - 0.005f), 5, 0.013f, Palette.Steel);
        k.Slab(tx + 0.18f, tz + td - 0.02f, 0.24f, 0.03f, 0.06f, Palette.DarkIron, 0.34f);
        bool ready = frame % 4 == 3;
        k.Ball(new Vector3(tx + tw - 0.06f, 0.16f + th + 0.03f, tz + td - 0.06f), 0.03f, ready ? Palette.Glow(accent, 3f) : Palette.Paint(accent.Darkened(0.6f), 0.1f, 0.3f));
    }

    /// <summary>Radiator fins on the east edge, piped to the arm pedestal.</summary>
    private static void AssemblerMk2Radiator(Kit k)
    {
        const float x = 2.56f, z0 = 1.2f, z1 = 2.1f, y0 = 0.16f, hgt = 0.62f;
        k.Slab(x, z0, 0.3f, z1 - z0, 0.06f, Palette.DarkIron, y0);
        k.Slab(x + 0.02f, z0, 0.26f, 0.04f, hgt, Palette.HullDark, y0 + 0.06f);
        k.Slab(x + 0.02f, z1 - 0.04f, 0.26f, 0.04f, hgt, Palette.HullDark, y0 + 0.06f);
        for (int i = 0; i < 11; i++)
        {
            float z = z0 + 0.08f + (i * 0.072f);
            k.Slab(x + 0.03f, z, 0.24f, 0.025f, hgt - 0.04f, i % 2 == 0 ? Palette.Steel : Palette.DarkIron, y0 + 0.08f);
        }

        k.Slab(x, z0, 0.04f, z1 - z0, 0.04f, Palette.Hull, y0 + 0.06f + hgt);
        k.Slab(x + 0.26f, z0, 0.04f, z1 - z0, 0.04f, Palette.Hull, y0 + 0.06f + hgt);
        k.Rivets(new Vector3(x + 0.04f, y0 + 0.1f + hgt, z1 - 0.02f), new Vector3(x + 0.26f, y0 + 0.1f + hgt, z1 - 0.02f), 3, 0.013f, Palette.Steel);
        k.Rivets(new Vector3(x + 0.15f, y0 + 0.1f + hgt, z0 + 0.06f), new Vector3(x + 0.15f, y0 + 0.1f + hgt, z1 - 0.06f), 7, 0.013f, Palette.Steel);

        // Coolant lines up to the pedestal.
        k.Pipe(0.035f, Palette.Copper, new Vector3(x + 0.08f, y0 + 0.4f, z0), new Vector3(x + 0.08f, y0 + 0.4f, 1.0f), new Vector3(2.42f, y0 + 0.4f, 1.0f));
        k.Pipe(0.03f, AssemblerMk2Polished, new Vector3(x + 0.2f, y0 + 0.25f, z0), new Vector3(x + 0.2f, y0 + 0.25f, 0.95f), new Vector3(2.5f, y0 + 0.25f, 0.95f));
        k.Valve(new Vector3(x + 0.08f, y0 + 0.4f, 1.1f), Palette.Steel);
    }

    /// <summary>The articulated arm on its pedestal: yaws, reaches and dips its tool into the jig in front of it.</summary>
    private static void AssemblerMk2Arm(Kit k, Color accent)
    {
        Vector3 p = AssemblerMk2Pedestal;
        float y0 = AssemblerMk2Deck;

        // Pedestal: a bolted base plate, a chamfered housing and the turret.
        k.Bevel(p.X - 0.3f, p.Z - 0.3f, 0.6f, 0.6f, 0.06f, 0.08f, Palette.DarkIron, y0);
        foreach ((float dx, float dz) in new[] { (-0.24f, -0.24f), (0.24f, -0.24f), (-0.24f, 0.24f), (0.24f, 0.24f) })
        {
            k.Cyl(new Vector3(p.X + dx, y0 + 0.06f, p.Z + dz), 0.03f, 0.03f, Palette.Steel, -1, 6);
        }

        k.Bevel(p.X - 0.22f, p.Z - 0.22f, 0.44f, 0.44f, 0.56f, 0.1f, Palette.Hull, y0 + 0.06f);
        k.Vent(new Vector3(p.X, y0 + 0.34f, p.Z + 0.225f), 0.24f, 0.12f, Vector3.Back, Palette.Steel);
        k.Cyl(new Vector3(p.X, y0 + 0.62f, p.Z), 0.2f, 0.06f, Palette.DarkIron, -1, 20);
        k.BoltCircle(new Vector3(p.X, y0 + 0.68f, p.Z), 0.17f, 10, Palette.Steel);

        // Where it reaches: the jig nearest the pedestal, swept a little either side once per loop.
        Vector3 c = AssemblerMk2TableC;
        Vector3 toC = new Vector3(c.X - p.X, 0, c.Z - p.Z);
        Vector3 target = new Vector3(c.X, 0, c.Z) - (toC.Normalized() * 0.37f);
        Vector3 reach = (target - new Vector3(p.X, 0, p.Z)).Rotated(Vector3.Up, 0.16f * Mathf.Sin(k.Spin));
        float dip = AssemblerMk2Dip(k);
        float tipY = AssemblerMk2TableTop + 0.12f + ((1 - dip) * 0.32f);
        Vector3 wrist = new Vector3(p.X + reach.X, tipY + 0.3f, p.Z + reach.Z);
        Vector3 shoulder = new Vector3(p.X, y0 + 0.92f, p.Z);

        // Turret yawing with the arm.
        float yaw = Mathf.Atan2(-reach.Z, reach.X);
        Kit tur = k.Group(new Vector3(p.X, y0 + 0.68f, p.Z), Yaw(yaw));
        tur.Cyl(Vector3.Zero, 0.17f, 0.14f, Palette.HullDark, 0.15f, 20);
        tur.Box(new Vector3(0, 0.24f, 0.11f), new Vector3(0.18f, 0.2f, 0.05f), Palette.HullDark);
        tur.Box(new Vector3(0, 0.24f, -0.11f), new Vector3(0.18f, 0.2f, 0.05f), Palette.HullDark);
        tur.Box(new Vector3(-0.17f, 0.1f, 0), new Vector3(0.12f, 0.12f, 0.16f), Palette.DarkIron);

        // Two-link reach, elbow up.
        const float l1 = 0.86f, l2 = 0.8f;
        Vector3 dv = wrist - shoulder;
        float r = new Vector2(dv.X, dv.Z).Length();
        float dist = Mathf.Min(dv.Length(), l1 + l2 - 0.01f);
        float ang = Mathf.Atan2(dv.Y, r) + Mathf.Acos(Mathf.Clamp(((l1 * l1) + (dist * dist) - (l2 * l2)) / (2 * l1 * dist), -1, 1));
        Vector3 hdir = new Vector3(dv.X, 0, dv.Z).Normalized();
        Vector3 elbow = shoulder + (hdir * (Mathf.Cos(ang) * l1)) + new Vector3(0, Mathf.Sin(ang) * l1, 0);
        Vector3 side = hdir.Cross(Vector3.Up).Normalized();

        // Shoulder joint, upper arm (bone casing on a dark spine), elbow, forearm.
        k.Rod(shoulder - (side * 0.12f), shoulder + (side * 0.12f), 0.1f, Palette.DarkIron, 16);
        k.Cyl(shoulder + (side * 0.12f), 0.07f, 0.01f, Palette.Steel, -1, 12);
        k.Rod(shoulder, elbow, 0.09f, Palette.Hull, 12);
        k.Rod(shoulder + new Vector3(0, -0.06f, 0), elbow + new Vector3(0, -0.06f, 0), 0.04f, Palette.HullDark, 8);
        k.Rivets(shoulder + ((elbow - shoulder) * 0.2f) + new Vector3(0, 0.08f, 0), shoulder + ((elbow - shoulder) * 0.8f) + new Vector3(0, 0.08f, 0), 4, 0.013f, Palette.Steel);
        k.Rod(elbow - (side * 0.09f), elbow + (side * 0.09f), 0.075f, Palette.DarkIron, 14);
        k.Ball(elbow + (side * 0.1f), 0.035f, Palette.Glow(accent, 2.5f));
        k.Rod(elbow, wrist, 0.065f, Palette.Hull, 12);
        k.Rod(elbow + new Vector3(0, 0.05f, 0), wrist + new Vector3(0, 0.05f, 0), 0.022f, AssemblerMk2Polished, 6);

        // Cable loom along the arm.
        k.Cable(shoulder + (side * 0.14f) + new Vector3(0, -0.05f, 0), elbow + (side * 0.1f), 0.06f, Palette.Rubber);
        k.Cable(elbow + (side * 0.08f), wrist + (side * 0.05f) + new Vector3(0, 0.04f, 0), 0.05f, Palette.Rubber);

        // Wrist and the tool hanging plumb into the jig.
        k.Ball(wrist, 0.065f, Palette.DarkIron);
        k.Cyl(new Vector3(wrist.X, tipY + 0.1f, wrist.Z), 0.065f, 0.18f, Palette.HullDark, 0.07f, 14);
        k.Ring(new Vector3(wrist.X, tipY + 0.2f, wrist.Z), 0.06f, 0.08f, AssemblerMk2Polished);
        k.Cyl(new Vector3(wrist.X, tipY + 0.02f, wrist.Z), 0.025f, 0.08f, Palette.Copper, 0.04f, 10);
        k.Cyl(new Vector3(wrist.X, tipY - 0.01f, wrist.Z), 0.008f, 0.03f, Palette.Steel, 0.02f, 8);
        if (dip > 0.75f)
        {
            Vector3 arc = new Vector3(wrist.X, tipY - 0.03f, wrist.Z);
            k.Ball(arc, 0.04f, Palette.Glow(new Color(0.8f, 1f, 0.95f), 4f));
            k.Ball(arc, 0.07f, Palette.Glow(accent, 1.6f));
            k.Light(arc + new Vector3(0, 0.08f, 0), accent.Lightened(0.4f), 1.4f, 1.4f);
        }
    }
}
