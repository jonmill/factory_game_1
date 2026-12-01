using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Space Elevator: a tether anchored in a coil-wound ground socket under a four-legged lattice cage, with climbers carrying settlers and cargo up the line.</summary>
    private static ModelDef SpaceElevatorModel => new("space-elevator", 5, 5, 6.0f, SpaceElevatorBuild, Frames: 16, Fps: 8, Glows: true, Reach: 1.6f, Puffs: [(new Vector3(0.42f, 1.5f, 1.95f), Emit.Vapor)]);

    /// <summary>Where the tether meets the ground (centre of the anchor socket).</summary>
    private static readonly Vector3 _spaceElevatorAnchor = new Vector3(2.5f, 0, 2.0f);

    /// <summary>Height of the cage collar where the four legs meet.</summary>
    private const float SpaceElevatorCollarY = 3.7f;

    /// <summary>Height of the socket cap the climbers rise out of.</summary>
    private const float SpaceElevatorCapY = 1.42f;

    /// <summary>Vertical spacing between climbers on the line.</summary>
    private const float SpaceElevatorGap = 2.0f;

    /// <summary>Stellar hull: darker, denser composite than the clean age.</summary>
    private static Material SpaceElevatorHull => Palette.Weathered(new Color(0.19f, 0.18f, 0.17f), 0.5f, 0.4f, rust: 0.03f, grime: 0.4f, streaks: 0.35f, wear: 0.75f, panel: 0.45f, wearColor: new Color(0.62f, 0.6f, 0.57f));

    /// <summary>Girder steel for the cage legs: blued grey, polished where hands and cables rub.</summary>
    private static Material SpaceElevatorGirder => Palette.Weathered(new Color(0.5f, 0.5f, 0.5f), 0.5f, 0.35f, rust: 0.05f, grime: 0.35f, streaks: 0.4f, wear: 0.8f, wearColor: new Color(0.8f, 0.79f, 0.77f));

    /// <summary>The tether: a polished, braided steel-grey ribbon.</summary>
    private static Material SpaceElevatorTether => Palette.Weathered(new Color(0.68f, 0.67f, 0.66f), 0.35f, 0.3f, rust: 0f, grime: 0.2f, streaks: 0.15f, wear: 0.7f, wearColor: new Color(0.85f, 0.84f, 0.84f));

    /// <summary>Violet plasma light on the working core.</summary>
    private static readonly Color _spaceElevatorPlasma = new Color(0.72f, 0.45f, 1f);

    /// <summary>A whole-loop frame index, 0–15.</summary>
    private static int SpaceElevatorFrame(Kit k) => Mathf.RoundToInt(k.Phase * 16) % 16;

    private static void SpaceElevatorBuild(Kit k, Color accent)
    {
        Material hole = Palette.Paint(new Color(0.04f, 0.035f, 0.03f), 0, 1);

        SpaceElevatorCage(k);
        SpaceElevatorSocket(k, accent, hole);
        SpaceElevatorLine(k, accent);
        SpaceElevatorTerminal(k, accent, hole);
        SpaceElevatorSubstation(k, accent);
        SpaceElevatorRadiators(k);
        SpaceElevatorCargo(k, accent);
    }

    /// <summary>A rectangular beam from <paramref name="a"/> to <paramref name="b"/>.</summary>
    private static void SpaceElevatorBeam(Kit k, Vector3 a, Vector3 b, float w, float h, Material mat)
    {
        Vector3 d = b - a;
        Vector3 up = Mathf.Abs(d.Normalized().Y) > 0.95f ? Vector3.Back : Vector3.Up;
        k.Box((a + b) / 2, new Vector3(w, h, d.Length()), mat, Basis.LookingAt(d, up));
    }

    /// <summary>The four lattice legs leaning in from concrete piers to the collar, braced by two rings of struts.</summary>
    private static void SpaceElevatorCage(Kit k)
    {
        Vector3 a = _spaceElevatorAnchor;
        (float dx, float dz)[] corners = [(-1.62f, -1.48f), (1.62f, -1.48f), (1.62f, 1.5f), (-1.62f, 1.5f)];
        Vector3[] feet = new Vector3[4];
        Vector3[] heads = new Vector3[4];
        for (int i = 0; i < 4; i++)
        {
            (float dx, float dz) = corners[i];
            feet[i] = a + new Vector3(dx, 0.24f, dz);
            heads[i] = a + new Vector3(Mathf.Sign(dx) * 0.44f, SpaceElevatorCollarY, Mathf.Sign(dz) * 0.44f);
        }

        for (int i = 0; i < 4; i++)
        {
            Vector3 f = feet[i];
            Vector3 h = heads[i];

            // Concrete pier, steel base shoe and anchor bolts.
            k.Bevel(f.X - 0.24f, f.Z - 0.24f, 0.48f, 0.48f, 0.16f, 0.07f, Palette.Concrete);
            k.Bevel(f.X - 0.16f, f.Z - 0.16f, 0.32f, 0.32f, 0.08f, 0.04f, SpaceElevatorHull, 0.16f);
            k.Bevel(f.X - 0.18f, f.Z - 0.18f, 0.36f, 0.36f, 0.025f, 0.04f, Palette.Steel, 0.14f);
            foreach ((float bx, float bz) in new[] { (-0.12f, -0.12f), (0.12f, -0.12f), (-0.12f, 0.12f), (0.12f, 0.12f) })
            {
                k.Cyl(new Vector3(f.X + bx, 0.16f, f.Z + bz), 0.026f, 0.05f, Palette.Steel, -1, 6);
            }

            // Two chords with zig-zag lacing: an open lattice leg.
            Vector3 dir = h - f;
            Vector3 side = dir.Cross(Vector3.Up).Normalized();
            float w0 = 0.17f, w1 = 0.06f;
            k.Rod(f + (side * w0), h + (side * w1), 0.048f, SpaceElevatorGirder, 8);
            k.Rod(f - (side * w0), h - (side * w1), 0.048f, SpaceElevatorGirder, 8);
            const int laces = 11;
            for (int j = 0; j < laces; j++)
            {
                float t0 = (float)j / laces, t1 = (float)(j + 1) / laces;
                float s0 = Mathf.Lerp(w0, w1, t0) * (j % 2 == 0 ? 1 : -1);
                float s1 = Mathf.Lerp(w0, w1, t1) * (j % 2 == 0 ? -1 : 1);
                k.Rod(f + (dir * t0) + (side * s0), f + (dir * t1) + (side * s1), 0.02f, Palette.Steel, 5);
            }

            // A solid lower sheath where the leg meets the shoe, with a polished band.
            Vector3 low = f + (dir * 0.16f);
            SpaceElevatorBeam(k, f + new Vector3(0, 0.08f, 0), low, 0.38f, 0.2f, Palette.Hull);
            k.Rivets(f + new Vector3(0, 0.22f, 0) + (side * 0.12f), low + (side * 0.12f), 3, 0.022f, Palette.Steel);
        }

        // Bracing struts between the legs at two heights, and cross braces on the visible south face.
        foreach (float t in new[] { 0.3f, 0.64f })
        {
            for (int i = 0; i < 4; i++)
            {
                Vector3 p = feet[i].Lerp(heads[i], t);
                Vector3 q = feet[(i + 1) % 4].Lerp(heads[(i + 1) % 4], t);
                k.Rod(p, q, t < 0.5f ? 0.03f : 0.024f, SpaceElevatorHull, 8);
                k.Rod(p + new Vector3(0, 0.05f, 0), q + new Vector3(0, 0.05f, 0), 0.012f, Palette.Steel, 5);
                k.Cyl(p - new Vector3(0, 0.05f, 0), 0.05f, 0.1f, Palette.Steel, -1, 8);
            }
        }

        Vector3 sw = feet[3].Lerp(heads[3], 0.3f), se = feet[2].Lerp(heads[2], 0.3f);
        Vector3 sw2 = feet[3].Lerp(heads[3], 0.64f), se2 = feet[2].Lerp(heads[2], 0.64f);
        k.Rod(sw, se2, 0.016f, Palette.Steel, 5);
        k.Rod(se, sw2, 0.016f, Palette.Steel, 5);

        // Service ladder up the south-east leg.
        k.Ladder(feet[2] + new Vector3(-0.1f, -0.2f, 0.06f), feet[2].Lerp(heads[2], 0.3f) + new Vector3(-0.1f, 0, 0.06f), Vector3.Back, Palette.Steel);

        // The collar: a heavy steel ring where the legs meet, a copper containment ring above with plasma segments turning.
        Vector3 c = a + new Vector3(0, SpaceElevatorCollarY, 0);
        k.Ring(c, 0.42f, 0.6f, SpaceElevatorHull);
        k.Ring(c + new Vector3(0, 0.07f, 0), 0.5f, 0.58f, Palette.Steel);
        for (int i = 0; i < 4; i++)
        {
            k.Box(heads[i] + new Vector3(0, 0.02f, 0), new Vector3(0.14f, 0.12f, 0.14f), SpaceElevatorHull);
        }

        k.BoltCircle(c + new Vector3(0, 0.12f, 0), 0.54f, 14, Palette.Steel);
        Vector3 ring = c + new Vector3(0, 0.26f, 0);
        foreach (float y in new[] { 0.14f, 0.36f })
        {
            k.Ring(c + new Vector3(0, y, 0), 0.43f, 0.52f, Palette.Copper);
        }

        for (int i = 0; i < 4; i++)
        {
            float ang = (i * Mathf.Tau / 4) + (Mathf.Pi / 4);
            k.Rod(c + new Vector3(Mathf.Cos(ang) * 0.53f, 0.12f, Mathf.Sin(ang) * 0.53f), c + new Vector3(Mathf.Cos(ang) * 0.53f, 0.4f, Mathf.Sin(ang) * 0.53f), 0.03f, SpaceElevatorHull, 6);
        }

        Kit spin = k.Group(ring, Yaw(k.Spin / 4));
        for (int i = 0; i < 8; i++)
        {
            float ang = i * Mathf.Tau / 8;
            Vector3 p = new Vector3(Mathf.Cos(ang) * 0.475f, 0, Mathf.Sin(ang) * 0.475f);
            spin.Box(p, new Vector3(0.1f, 0.06f, 0.06f), i % 2 == 0 ? Palette.Glow(_spaceElevatorPlasma, 2.6f) : Palette.Steel, Yaw(-ang + (Mathf.Pi / 2)));
        }

        k.Light(ring + new Vector3(0, 0.1f, 0.5f), _spaceElevatorPlasma, 0.5f, 0.45f);

        // Beacon stalks on the collar: red, blinking twice a loop.
        bool on = SpaceElevatorFrame(k) % 8 < 2;
        foreach (float dx in new[] { -0.42f, 0.42f })
        {
            Vector3 b = c + new Vector3(dx * 1.2f, 0.1f, 0.3f);
            k.Rod(b, b + new Vector3(dx * 0.4f, 0.5f, 0), 0.014f, Palette.Steel, 6);
            Vector3 tip = b + new Vector3(dx * 0.42f, 0.53f, 0);
            k.Ball(tip, 0.04f, on ? Palette.Glow(new Color(1f, 0.3f, 0.2f), 3f) : Palette.Paint(new Color(0.35f, 0.1f, 0.08f), 0.1f, 0.4f));
            if (on)
            {
                k.Light(tip + new Vector3(0, 0.05f, 0.05f), new Color(1f, 0.3f, 0.2f), 0.9f, 0.7f);
            }
        }
    }

    /// <summary>The anchor socket: a faceted foundation drum wound with copper tensioner coils, plasma between the turns, and an iris cap.</summary>
    private static void SpaceElevatorSocket(Kit k, Color accent, Material hole)
    {
        Vector3 a = _spaceElevatorAnchor;
        k.Cyl(a, 1.0f, 0.07f, Palette.Concrete, 0.96f, 8);
        k.Cyl(a + new Vector3(0, 0.07f, 0), 0.86f, 0.5f, SpaceElevatorHull, 0.78f, 8);
        k.Cyl(a + new Vector3(0, 0.57f, 0), 0.8f, 0.05f, Palette.Steel, 0.76f, 8);
        k.Cyl(a + new Vector3(0, 0.62f, 0), 0.72f, 0.06f, Palette.Hull, 0.62f, 8);
        k.BoltCircle(a + new Vector3(0, 0.07f, 0), 0.92f, 16, Palette.Steel);
        k.BoltCircle(a + new Vector3(0, 0.68f, 0), 0.6f, 12, Palette.Steel);

        // Faceted panels with seams and rivets on the visible south faces; an access hatch and vents.
        for (int i = 0; i < 8; i++)
        {
            float ang = (i + 0.5f) * Mathf.Tau / 8;
            Vector3 n = new Vector3(Mathf.Cos(ang), 0, Mathf.Sin(ang));
            if (n.Z < -0.3f)
            {
                continue;
            }

            Vector3 p = a + (n * 0.8f) + new Vector3(0, 0.12f, 0);
            Vector3 t = new Vector3(-n.Z, 0, n.X);
            k.Rivets(p - (t * 0.24f), p + (t * 0.24f), 5, 0.022f, Palette.Steel);
            k.Rivets(p - (t * 0.24f) + new Vector3(0, 0.36f, -0.0f) - (n * 0.06f), p + (t * 0.24f) + new Vector3(0, 0.36f, 0) - (n * 0.06f), 5, 0.022f, Palette.Steel);
        }

        Vector3 hatch = a + new Vector3(0.2f, 0.3f, 0.79f);
        k.Box(hatch, new Vector3(0.3f, 0.36f, 0.04f), SpaceElevatorHull);
        k.Box(hatch + new Vector3(0, 0, 0.02f), new Vector3(0.24f, 0.3f, 0.01f), hole);
        k.Box(hatch + new Vector3(0, 0, 0.03f), new Vector3(0.22f, 0.28f, 0.012f), Palette.HullDark);
        k.Rod(hatch + new Vector3(0.08f, -0.06f, 0.05f), hatch + new Vector3(0.08f, 0.06f, 0.05f), 0.012f, Palette.Steel, 6);
        k.Box(hatch + new Vector3(0, 0.21f, 0.02f), new Vector3(0.18f, 0.03f, 0.02f), Palette.Glow(accent, 1.6f));
        k.Vent(a + new Vector3(-0.42f, 0.3f, 0.69f), 0.24f, 0.18f, new Vector3(-0.5f, 0, 0.87f).Normalized(), Palette.Steel);

        // Core column wound with copper tensioner coils; plasma glows between the turns, pulsing on a 4-frame beat.
        Vector3 core = a + new Vector3(0, 0.68f, 0);
        k.Cyl(core, 0.44f, 0.64f, SpaceElevatorHull, 0.42f, 16);
        // Each plasma band is a ring of short segments, so the glow lights only the coils, not a wide haze.
        float pulse = SpaceElevatorFrame(k) % 4 < 2 ? 2.4f : 1.8f;
        for (int i = 0; i < 4; i++)
        {
            float y = 0.08f + (i * 0.14f);
            for (int j = 0; j < 18; j++)
            {
                float ang = j * Mathf.Tau / 18;
                Vector3 sp = core + new Vector3(Mathf.Cos(ang) * 0.45f, y + 0.07f, Mathf.Sin(ang) * 0.45f);
                k.Box(sp, new Vector3(0.15f, 0.035f, 0.04f), Palette.Glow(_spaceElevatorPlasma, pulse), Yaw(-ang + (Mathf.Pi / 2)));
            }

            k.Ring(core + new Vector3(0, y, 0), 0.44f, 0.54f, Palette.Copper);
        }

        foreach (float ang in new[] { 0.3f, 1.9f, 3.5f, 5.1f })
        {
            Vector3 p = core + new Vector3(Mathf.Cos(ang) * 0.55f, 0, Mathf.Sin(ang) * 0.55f);
            k.Box(p + new Vector3(0, 0.3f, 0), new Vector3(0.07f, 0.62f, 0.07f), SpaceElevatorHull, Yaw(-ang));
        }

        k.Light(core + new Vector3(0, 0.35f, 0.5f), _spaceElevatorPlasma, 0.5f, 0.45f);

        // Iris cap: a polished steel lip around a dark throat the climbers rise from.
        Vector3 cap = a + new Vector3(0, 1.32f, 0);
        k.Cyl(cap, 0.58f, 0.1f, SpaceElevatorHull, 0.54f, 16);
        k.Ring(cap + new Vector3(0, 0.1f, 0), 0.36f, 0.45f, Palette.Steel);
        k.Cyl(cap + new Vector3(0, 0.09f, 0), 0.37f, 0.02f, hole, -1, 16);
        for (int i = 0; i < 6; i++)
        {
            float ang = i * Mathf.Tau / 6;
            k.Box(cap + new Vector3(Mathf.Cos(ang) * 0.5f, 0.12f, Mathf.Sin(ang) * 0.5f), new Vector3(0.08f, 0.04f, 0.05f), Palette.Steel, Yaw(-ang));
        }
    }

    /// <summary>The tether out of the socket into the sky, with marker lamps and climbers riding up it.</summary>
    private static void SpaceElevatorLine(Kit k, Color accent)
    {
        Vector3 a = _spaceElevatorAnchor;
        k.Rod(a + new Vector3(0, 1.3f, 0), a + new Vector3(0, 10f, 0), 0.06f, SpaceElevatorTether, 10);

        // Marker lamps fixed on the line above the collar.
        for (int i = 0; i < 9; i++)
        {
            float y = 4.5f + (i * 0.6f);
            k.Cyl(a + new Vector3(0, y, 0), 0.07f, 0.035f, i % 2 == 0 ? Palette.Glow(accent, 1.6f) : Palette.Steel, -1, 10);
        }

        // Climbers: alternate passenger and cargo, two spacings of travel per loop so the loop closes.
        for (int i = -2; i < 5; i++)
        {
            float y = SpaceElevatorCapY + (k.Phase * 2 * SpaceElevatorGap) + (i * SpaceElevatorGap);
            if (y < SpaceElevatorCapY - 0.7f || y > 9.8f)
            {
                continue;
            }

            Vector3 p = a + new Vector3(0, y, 0);
            if ((i & 1) == 0)
            {
                SpaceElevatorPassengerPod(k, p, accent);
            }
            else
            {
                SpaceElevatorCargoPod(k, p, accent);
            }
        }
    }

    /// <summary>A passenger climber: a faceted capsule with lit windows, gripping the line top and bottom.</summary>
    private static void SpaceElevatorPassengerPod(Kit k, Vector3 p, Color accent)
    {
        k.Cyl(p, 0.14f, 0.08f, Palette.Steel, 0.26f, 8);
        k.Cyl(p + new Vector3(0, 0.08f, 0), 0.3f, 0.42f, SpaceElevatorHull, 0.3f, 8);
        k.Cyl(p + new Vector3(0, 0.5f, 0), 0.3f, 0.14f, Palette.Hull, 0.15f, 8);
        k.Cyl(p + new Vector3(0, 0.64f, 0), 0.12f, 0.06f, Palette.Steel, 0.09f, 8);
        for (int i = 0; i < 8; i++)
        {
            float ang = (i + 0.5f) * Mathf.Tau / 8;
            Vector3 n = new Vector3(Mathf.Cos(ang), 0, Mathf.Sin(ang));
            k.Box(p + (n * 0.28f) + new Vector3(0, 0.33f, 0), new Vector3(0.13f, 0.11f, 0.02f), Palette.Glow(accent, 1.5f), Yaw(-ang + (Mathf.Pi / 2)));
        }

        k.Ring(p + new Vector3(0, 0.18f, 0), 0.27f, 0.315f, Palette.Steel);
        k.Ring(p + new Vector3(0, 0.48f, 0), 0.27f, 0.315f, Palette.Steel);
        k.Light(p + new Vector3(0, 0.28f, 0.4f), accent, 0.8f, 0.4f);
    }

    /// <summary>A cargo climber: an open steel frame round a stack of sealed crates.</summary>
    private static void SpaceElevatorCargoPod(Kit k, Vector3 p, Color accent)
    {
        k.Cyl(p, 0.14f, 0.08f, Palette.Steel, -1, 8);
        k.Box(p + new Vector3(0, 0.08f, 0), new Vector3(0.56f, 0.05f, 0.56f), SpaceElevatorHull);
        k.Box(p + new Vector3(0, 0.56f, 0), new Vector3(0.56f, 0.05f, 0.56f), SpaceElevatorHull);
        k.Box(p + new Vector3(0, 0.59f, 0.27f), new Vector3(0.5f, 0.02f, 0.03f), Palette.Steel);
        foreach ((float dx, float dz) in new[] { (-0.26f, -0.26f), (0.26f, -0.26f), (-0.26f, 0.26f), (0.26f, 0.26f) })
        {
            k.Rod(p + new Vector3(dx, 0.08f, dz), p + new Vector3(dx, 0.56f, dz), 0.022f, Palette.Steel, 6);
        }

        Material crate = Palette.Weathered(new Color(0.38f, 0.33f, 0.28f), 0.2f, 0.6f, rust: 0.1f, grime: 0.5f, streaks: 0.4f, wear: 0.6f, panel: 0.6f);
        k.Box(p + new Vector3(-0.1f, 0.22f, 0.08f), new Vector3(0.26f, 0.24f, 0.3f), crate);
        k.Box(p + new Vector3(0.14f, 0.22f, -0.04f), new Vector3(0.2f, 0.24f, 0.36f), Palette.HullDark);
        k.Box(p + new Vector3(0.02f, 0.42f, 0.02f), new Vector3(0.36f, 0.16f, 0.28f), crate);
        k.Box(p + new Vector3(0.26f, 0.48f, 0.27f), new Vector3(0.04f, 0.04f, 0.02f), Palette.Glow(accent, 1.8f));
        k.Cyl(p + new Vector3(0, 0.58f, 0), 0.12f, 0.07f, Palette.Steel, 0.07f, 8);
    }

    /// <summary>The settler terminal in the south-west: a long low hall with lit windows and a boarding bridge up to the socket.</summary>
    private static void SpaceElevatorTerminal(Kit k, Color accent, Material hole)
    {
        const float x = 0.22f, z = 3.86f, w = 1.62f, d = 0.84f;

        // Footings, body, roof deck with bone edge trim.
        foreach (float fx in new[] { x + 0.1f, x + (w / 2), x + w - 0.1f })
        {
            k.Slab(fx - 0.1f, z - 0.04f, 0.2f, d + 0.08f, 0.06f, Palette.Concrete);
        }

        k.Bevel(x, z, w, d, 0.62f, 0.08f, SpaceElevatorHull, 0.06f);
        k.Bevel(x + 0.04f, z + 0.04f, w - 0.08f, d - 0.08f, 0.05f, 0.06f, Palette.Hull, 0.68f);
        k.Slab(x, z + d - 0.05f, w, 0.05f, 0.05f, Palette.Hull, 0.64f);
        k.Slab(x + w - 0.05f, z, 0.05f, d, 0.05f, Palette.Hull, 0.64f);
        k.Clutter(x + 0.1f, z + 0.1f, 0.6f, 0.3f, 0.73f, 5, 5, SpaceElevatorHull);
        k.Vent(new Vector3(x + 1.2f, 0.75f, z + 0.5f), 0.3f, 0.06f, Vector3.Up, Palette.Steel);

        // Skylights over the boarding hall.
        for (int i = 0; i < 5; i++)
        {
            Vector3 sl = new Vector3(x + 0.86f + (i * 0.15f), 0.74f, z + 0.66f);
            k.Box(sl, new Vector3(0.11f, 0.03f, 0.16f), Palette.Steel);
            k.Box(sl + new Vector3(0, 0.017f, 0), new Vector3(0.08f, 0.01f, 0.12f), Palette.Glow(accent, 1.1f));
        }

        // Window band on the south face: lit cabins, one dark every few, flicking on a slow beat.
        int f = SpaceElevatorFrame(k);
        for (int i = 0; i < 9; i++)
        {
            float wx = x + 0.14f + (i * 0.16f);
            bool lit = ((i * 3) + (f / 4)) % 4 != 0;
            k.Box(new Vector3(wx, 0.44f, z + d + 0.005f), new Vector3(0.1f, 0.11f, 0.02f), lit ? Palette.Glow(accent, 1.4f) : Palette.Glass);
        }

        k.Slab(x + 0.06f, z + d, w - 0.12f, 0.03f, 0.025f, Palette.Steel, 0.36f);
        k.Slab(x + 0.06f, z + d, w - 0.12f, 0.03f, 0.025f, Palette.Steel, 0.51f);
        k.Rivets(new Vector3(x + 0.1f, 0.16f, z + d + 0.01f), new Vector3(x + w - 0.1f, 0.16f, z + d + 0.01f), 9, 0.022f, Palette.Steel);
        k.Light(new Vector3(x + (w / 2), 0.45f, z + d + 0.1f), accent, 0.5f, 0.4f);

        // Door at the east end with a canopy, and settlers waiting outside.
        Vector3 door = new Vector3(x + w - 0.12f, 0.24f, z + d);
        k.Box(door + new Vector3(0, 0, 0.01f), new Vector3(0.16f, 0.36f, 0.02f), hole);
        k.Box(door + new Vector3(0, 0.22f, 0.08f), new Vector3(0.24f, 0.025f, 0.16f), Palette.Hull);
        k.Rod(door + new Vector3(-0.1f, -0.2f, 0.15f), door + new Vector3(-0.1f, 0.21f, 0.15f), 0.012f, Palette.Steel, 5);
        k.Rod(door + new Vector3(0.1f, -0.2f, 0.15f), door + new Vector3(0.1f, 0.21f, 0.15f), 0.012f, Palette.Steel, 5);
        Color[] coats = [new Color(0.55f, 0.42f, 0.3f), new Color(0.3f, 0.36f, 0.42f), new Color(0.6f, 0.56f, 0.5f), new Color(0.42f, 0.25f, 0.2f)];
        Vector3[] people = [new Vector3(x + w - 0.36f, 0, z + d + 0.16f), new Vector3(x + w - 0.5f, 0, z + d + 0.22f), new Vector3(x + w + 0.1f, 0, z + d + 0.2f), new Vector3(x + w - 0.62f, 0, z + d + 0.14f)];
        for (int i = 0; i < people.Length; i++)
        {
            Vector3 pp = people[i];
            k.Cyl(pp, 0.032f, 0.11f, Palette.Paint(coats[i], 0.05f, 0.8f), 0.026f, 8);
            k.Ball(pp + new Vector3(0, 0.135f, 0), 0.026f, Palette.Paint(new Color(0.72f, 0.66f, 0.58f), 0f, 0.7f));
        }

        k.Box(new Vector3(x + w - 0.28f, 0.03f, z + d + 0.2f), new Vector3(0.08f, 0.06f, 0.06f), Palette.Paint(new Color(0.45f, 0.38f, 0.28f), 0.1f, 0.8f));

        // Boarding bridge: an enclosed walkway rising from the hall roof to the socket's south-west flank.
        Vector3 b0 = new Vector3(x + 1.05f, 0.62f, z + 0.3f);
        Vector3 b1 = _spaceElevatorAnchor + new Vector3(-0.52f, 1.05f, 0.52f);
        SpaceElevatorBeam(k, b0, b1, 0.22f, 0.2f, SpaceElevatorHull);
        SpaceElevatorBeam(k, b0 + new Vector3(0, 0.11f, 0), b1 + new Vector3(0, 0.11f, 0), 0.24f, 0.03f, Palette.HullDark);
        SpaceElevatorBeam(k, b0 + new Vector3(0, 0.13f, 0), b1 + new Vector3(0, 0.13f, 0), 0.06f, 0.02f, Palette.Steel);
        Vector3 along = b1 - b0;
        Vector3 side = along.Cross(Vector3.Up).Normalized() * -0.115f;
        for (int i = 1; i < 6; i++)
        {
            Vector3 p = b0 + (along * (i / 6f));
            k.Box(p + side, new Vector3(0.06f, 0.07f, 0.02f), Palette.Glow(accent, 1.2f), Basis.LookingAt(side, Vector3.Up));
        }

        Vector3 mid = b0.Lerp(b1, 0.45f);
        k.Rod(new Vector3(mid.X, 0, mid.Z), mid - new Vector3(0, 0.1f, 0), 0.04f, SpaceElevatorHull, 8);
        k.Cyl(new Vector3(mid.X, 0, mid.Z), 0.08f, 0.05f, Palette.Concrete, -1, 8);
        k.Box(b1, new Vector3(0.26f, 0.26f, 0.26f), SpaceElevatorHull);
    }

    /// <summary>The power substation on the east: two glass plasma columns crowned with copper coils, busbar to the socket.</summary>
    private static void SpaceElevatorSubstation(Kit k, Color accent)
    {
        const float x = 4.36f, z = 1.2f;
        k.Slab(x, z, 0.08f, 1.5f, 0.08f, Palette.DarkIron);
        k.Slab(x + 0.5f, z, 0.08f, 1.5f, 0.08f, Palette.DarkIron);
        k.Slab(x - 0.02f, z + 0.05f, 0.62f, 1.4f, 0.06f, SpaceElevatorHull, 0.08f);
        k.Rivets(new Vector3(x + 0.04f, 0.1f, z + 1.52f), new Vector3(x + 0.54f, 0.1f, z + 1.52f), 4, 0.022f, Palette.Steel);

        float pulse = SpaceElevatorFrame(k) % 4 < 2 ? 2.6f : 1.9f;
        foreach (float cz in new[] { z + 0.38f, z + 1.08f })
        {
            Vector3 c = new Vector3(x + 0.29f, 0.14f, cz);
            k.Cyl(c, 0.24f, 0.18f, SpaceElevatorHull, 0.2f, 12);
            k.BoltCircle(c + new Vector3(0, 0.18f, 0), 0.17f, 8, Palette.Steel);
            // The plasma column is a stack of short beads, so it lights its own glass rather than a wide haze.
            for (int j = 0; j < 9; j++)
            {
                k.Cyl(c + new Vector3(0, 0.185f + (j * 0.087f), 0), 0.045f, 0.075f, Palette.Glow(_spaceElevatorPlasma, pulse), -1, 12);
            }

            k.Cyl(c + new Vector3(0, 0.18f, 0), 0.13f, 0.78f, Palette.ClearGlass, -1, 16);
            foreach (float y in new[] { 0.3f, 0.6f })
            {
                k.Rod(c + new Vector3(-0.14f, y, 0), c + new Vector3(0.14f, y, 0), 0.012f, Palette.Steel, 5);
            }

            for (int i = 0; i < 5; i++)
            {
                k.Ring(c + new Vector3(0, 0.98f + (i * 0.05f), 0), 0.1f, 0.18f, Palette.Copper);
            }

            k.Cyl(c + new Vector3(0, 0.96f, 0), 0.12f, 0.3f, SpaceElevatorHull, -1, 12);
            k.Cyl(c + new Vector3(0, 1.26f, 0), 0.16f, 0.05f, Palette.Steel, 0.12f, 12);
            k.Ball(c + new Vector3(0, 1.31f, 0), 0.06f, Palette.Steel);
            k.Light(c + new Vector3(-0.15f, 0.6f, 0.15f), _spaceElevatorPlasma, 0.5f, 0.4f);
        }

        // Busbar along the ground to the socket, and a control post with a lit screen.
        Material bus = Palette.Copper;
        k.Pipe(0.04f, bus, new Vector3(x + 0.05f, 0.2f, z + 0.74f), new Vector3(3.6f, 0.2f, z + 0.74f), new Vector3(3.36f, 0.2f, 1.94f));
        k.Pipe(0.03f, SpaceElevatorHull, new Vector3(x + 0.05f, 0.12f, z + 0.6f), new Vector3(3.5f, 0.12f, z + 0.6f), new Vector3(3.3f, 0.12f, 1.7f));
        foreach (float px in new[] { 3.75f, 4.05f })
        {
            k.Box(new Vector3(px, 0.1f, z + 0.74f), new Vector3(0.06f, 0.2f, 0.1f), SpaceElevatorHull);
        }

        Vector3 post = new Vector3(4.66f, 0, 3.18f);
        k.Slab(post.X - 0.14f, post.Z - 0.1f, 0.28f, 0.2f, 0.04f, Palette.Concrete);
        k.Bevel(post.X - 0.1f, post.Z - 0.06f, 0.2f, 0.12f, 0.5f, 0.03f, SpaceElevatorHull, 0.04f);
        k.Box(post + new Vector3(0, 0.42f, 0.07f), new Vector3(0.14f, 0.1f, 0.01f), Palette.Glow(accent, 1.3f), Pitch(-0.3f));
        k.Cable(post + new Vector3(0, 0.5f, -0.05f), new Vector3(x + 0.3f, 0.3f, z + 1.48f), 0.08f, Palette.Rubber);
    }

    /// <summary>The coolant radiators in the west: a tall bank of fins carrying the tensioner coils' heat, copper lines to the socket.</summary>
    private static void SpaceElevatorRadiators(Kit k)
    {
        const float x = 0.14f, z = 1.1f;
        k.Slab(x - 0.02f, z - 0.06f, 0.08f, 1.8f, 0.08f, Palette.DarkIron);
        k.Slab(x + 0.4f, z - 0.06f, 0.08f, 1.8f, 0.08f, Palette.DarkIron);
        k.Slab(x, z, 0.46f, 1.68f, 0.12f, SpaceElevatorHull, 0.08f);
        for (int i = 0; i < 9; i++)
        {
            float fz = z + 0.08f + (i * 0.19f);
            k.Box(new Vector3(x + 0.23f, 0.8f, fz), new Vector3(0.38f, 1.2f, 0.04f), i % 2 == 1 ? Palette.Steel : Palette.HullDark);
        }

        foreach (float fx in new[] { x + 0.02f, x + 0.44f })
        {
            k.Box(new Vector3(fx, 0.5f, z + 0.84f), new Vector3(0.04f, 0.7f, 1.7f), SpaceElevatorHull);
            k.Rivets(new Vector3(fx + 0.025f, 0.8f, z + 0.1f), new Vector3(fx + 0.025f, 0.8f, z + 1.58f), 7, 0.022f, Palette.Steel);
        }

        k.Rivets(new Vector3(x + 0.05f, 0.25f, z + 1.69f), new Vector3(x + 0.41f, 0.25f, z + 1.69f), 3, 0.022f, Palette.Steel);
        k.Cyl(new Vector3(0.42f, 1.33f, 1.95f), 0.06f, 0.16f, Palette.Steel, 0.05f, 10);

        // Copper coolant lines from the socket into the bank.
        k.Pipe(0.035f, Palette.Copper, new Vector3(1.75f, 0.3f, 1.86f), new Vector3(0.9f, 0.3f, 1.86f), new Vector3(0.9f, 0.9f, 1.86f), new Vector3(0.64f, 0.9f, 1.86f));
        k.Pipe(0.035f, Palette.Copper, new Vector3(1.72f, 0.2f, 2.3f), new Vector3(0.8f, 0.2f, 2.3f), new Vector3(0.8f, 0.5f, 2.3f), new Vector3(0.64f, 0.5f, 2.3f));
        k.Valve(new Vector3(1.2f, 0.36f, 1.86f), Palette.Steel);
        k.Gauge(new Vector3(0.8f, 0.66f, 2.36f));
    }

    /// <summary>Cargo staging in the south-east: crates on a pallet skid beside a loading rail.</summary>
    private static void SpaceElevatorCargo(Kit k, Color accent)
    {
        const float x = 2.95f, z = 4.0f;
        Material crate = Palette.Weathered(new Color(0.38f, 0.33f, 0.28f), 0.2f, 0.6f, rust: 0.1f, grime: 0.5f, streaks: 0.4f, wear: 0.6f, panel: 0.6f);
        k.Slab(x, z, 0.08f, 0.76f, 0.06f, Palette.DarkIron);
        k.Slab(x + 0.84f, z, 0.08f, 0.76f, 0.06f, Palette.DarkIron);
        k.Slab(x - 0.02f, z + 0.02f, 0.96f, 0.72f, 0.05f, SpaceElevatorHull, 0.06f);
        k.Box(new Vector3(x + 0.22f, 0.25f, z + 0.22f), new Vector3(0.34f, 0.28f, 0.3f), crate);
        k.Box(new Vector3(x + 0.24f, 0.25f, z + 0.54f), new Vector3(0.3f, 0.28f, 0.26f), Palette.HullDark);
        k.Box(new Vector3(x + 0.62f, 0.23f, z + 0.38f), new Vector3(0.3f, 0.24f, 0.5f), crate);
        k.Box(new Vector3(x + 0.24f, 0.47f, z + 0.36f), new Vector3(0.28f, 0.16f, 0.36f), crate);
        k.Box(new Vector3(x + 0.62f, 0.37f, z + 0.63f), new Vector3(0.06f, 0.04f, 0.02f), Palette.Glow(accent, 1.6f));
        k.Rivets(new Vector3(x + 0.05f, 0.08f, z + 0.75f), new Vector3(x + 0.9f, 0.08f, z + 0.75f), 5, 0.022f, Palette.Steel);
        k.Slab(x + 0.5f, z + 0.12f, 0.03f, 0.5f, 0.03f, Palette.Hazard, 0.36f);

        // Hazard-marked loading rail from the skid to the socket.
        k.Slab(x + 0.32f, 2.98f, 0.06f, 1.02f, 0.05f, Palette.Steel);
        k.Slab(x + 0.58f, 2.98f, 0.06f, 1.02f, 0.05f, Palette.Steel);
        for (int i = 0; i < 5; i++)
        {
            k.Slab(x + 0.28f, 3.04f + (i * 0.2f), 0.4f, 0.06f, 0.03f, SpaceElevatorHull);
        }

        k.Slab(x + 0.24f, 2.88f, 0.48f, 0.08f, 0.04f, Palette.Hazard);
    }
}
