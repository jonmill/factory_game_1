using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>Where the tower stands (its axis on the ground).</summary>
    private static readonly Vector3 _windTurbineFoot = new Vector3(0.88f, 0, 0.78f);

    /// <summary>Top of the tower, where the yaw bearing and nacelle sit.</summary>
    private const float WindTurbineTop = 2.2f;

    /// <summary>Blade length from the hub axis to the tip.</summary>
    private const float WindTurbineBlade = 1.15f;

    /// <summary>The wind turbine: a guyed, tapered ceramic tower on a cast footing, a finned nacelle with a long-bladed rotor facing the wind, met instruments and a blinking aviation lamp, and a converter cabinet on a skid at its foot.</summary>
    private static ModelDef WindTurbineModel => new("wind-turbine", 2, 2, 3.6f, WindTurbineBuild, Frames: 16, Fps: 12, Glows: true, Reach: 1f, Overhang: 0.3f);

    private static Vector3 WindTurbineHub => _windTurbineFoot + new Vector3(0, WindTurbineTop + 0.17f, 0.4f);

    private static void WindTurbineBuild(Kit k, Color accent)
    {
        WindTurbineFooting(k);
        WindTurbineTower(k);
        WindTurbineGuys(k);
        WindTurbineCabinet(k, accent);
        WindTurbineNacelle(k);
        WindTurbineRotor(k);
    }

    /// <summary>The cast octagonal footing, the tower's bolted base flange and its door can with steps.</summary>
    private static void WindTurbineFooting(Kit k)
    {
        Vector3 f = _windTurbineFoot;
        k.Cyl(f, 0.36f, 0.07f, Palette.Concrete, 0.33f, 8);
        k.Cyl(f + new Vector3(0, 0.07f, 0), 0.22f, 0.04f, Palette.DarkIron, -1, 20);
        for (int i = 0; i < 14; i++)
        {
            float a = i * Mathf.Tau / 14;
            k.Cyl(f + new Vector3(Mathf.Cos(a) * 0.195f, 0.11f, Mathf.Sin(a) * 0.195f), 0.022f, 0.025f, Palette.Steel, -1, 6);
        }

        // Base can: dark composite, with gusset fins down to the flange.
        k.Cyl(f + new Vector3(0, 0.11f, 0), 0.165f, 0.36f, Palette.HullDark, 0.15f, 24);
        for (int i = 0; i < 6; i++)
        {
            float a = (i * Mathf.Tau / 6) + 0.3f;
            Vector3 n = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            k.Box(f + (n * 0.18f) + new Vector3(0, 0.17f, 0), new Vector3(0.03f, 0.12f, 0.06f), Palette.DarkIron, Basis.LookingAt(n, Vector3.Up));
        }

        // Sealed service hatch on the south side, with hinges, a handle and a stair of three treads.
        Vector3 door = f + new Vector3(0, 0.29f, 0.158f);
        k.Box(door, new Vector3(0.15f, 0.24f, 0.03f), Palette.Hull);
        k.Box(door + new Vector3(0, 0, 0.018f), new Vector3(0.11f, 0.2f, 0.01f), Palette.HullDark);
        k.Rivets(door + new Vector3(-0.065f, 0.08f, 0.02f), door + new Vector3(-0.065f, -0.08f, 0.02f), 2, 0.022f, Palette.Steel);
        k.Rod(door + new Vector3(0.04f, 0.0f, 0.03f), door + new Vector3(0.04f, 0.06f, 0.03f), 0.012f, Palette.Steel, 6);
        for (int i = 0; i < 3; i++)
        {
            float y = 0.04f + (i * 0.06f);
            k.Slab(f.X - 0.1f, f.Z + 0.2f + ((2 - i) * 0.07f), 0.2f, 0.08f, 0.025f, Palette.Steel, y);
        }

        k.Slab(f.X - 0.12f, f.Z + 0.19f, 0.025f, 0.24f, 0.2f, Palette.DarkIron);
        k.Slab(f.X + 0.095f, f.Z + 0.19f, 0.025f, 0.24f, 0.2f, Palette.DarkIron);
        k.Rod(new Vector3(f.X + 0.11f, 0.2f, f.Z + 0.42f), new Vector3(f.X + 0.11f, 0.4f, f.Z + 0.22f), 0.012f, Palette.Yellow, 6);
        k.Rod(new Vector3(f.X + 0.11f, 0.2f, f.Z + 0.42f), new Vector3(f.X + 0.11f, 0.02f, f.Z + 0.44f), 0.012f, Palette.Yellow, 6);
    }

    /// <summary>The tapered tower in three ceramic sections joined by bolted flanges, with a guy collar and a cable riser.</summary>
    private static void WindTurbineTower(Kit k)
    {
        Vector3 f = _windTurbineFoot;
        (float y0, float y1, float r0, float r1)[] sections = [(0.47f, 1.12f, 0.13f, 0.115f), (1.12f, 1.72f, 0.115f, 0.1f), (1.72f, WindTurbineTop, 0.1f, 0.085f)];
        foreach ((float y0, float y1, float r0, float r1) in sections)
        {
            k.Cyl(f + new Vector3(0, y0, 0), r0, y1 - y0, Palette.Hull, r1, 24);
            k.Cyl(f + new Vector3(0, y0 - 0.015f, 0), r0 + 0.02f, 0.03f, Palette.DarkIron, -1, 24);
            for (int i = 0; i < 7; i++)
            {
                float a = Mathf.Pi * (0.05f + (i * 0.15f));
                k.Ball(f + new Vector3(Mathf.Cos(a) * (r0 + 0.02f), y0 + 0.015f, Mathf.Sin(a) * (r0 + 0.02f)), 0.022f, Palette.Steel);
            }
        }

        // Guy collar with three lugs.
        k.Cyl(f + new Vector3(0, 1.4f, 0), 0.135f, 0.06f, Palette.DarkIron, -1, 20);
        foreach (Vector3 anchor in WindTurbineAnchors)
        {
            Vector3 n = (anchor - f) with { Y = 0 };
            n = n.Normalized();
            k.Box(f + (n * 0.15f) + new Vector3(0, 1.43f, 0), new Vector3(0.04f, 0.06f, 0.06f), Palette.Steel, Basis.LookingAt(n, Vector3.Up));
        }

        // Cable riser up the east side, clipped every half tile, into a junction box below the nacelle.
        float rx = f.X + 0.125f;
        k.Rod(new Vector3(rx + 0.02f, 0.47f, f.Z + 0.03f), new Vector3(rx - 0.02f, 2.1f, f.Z + 0.03f), 0.014f, Palette.Rubber, 6);
        for (int i = 0; i < 4; i++)
        {
            float y = 0.7f + (i * 0.38f);
            float x = Mathf.Lerp(rx + 0.02f, rx - 0.02f, (y - 0.47f) / 1.63f);
            k.Box(new Vector3(x, y, f.Z + 0.03f), new Vector3(0.04f, 0.025f, 0.045f), Palette.Steel);
        }

        // Maintenance lamp bracket and a stencilled panel low on the south face.
        k.Box(f + new Vector3(0, 0.82f, 0.128f), new Vector3(0.12f, 0.16f, 0.012f), Palette.HullDark);
        k.Box(f + new Vector3(0, 0.86f, 0.136f), new Vector3(0.08f, 0.025f, 0.006f), Palette.Paint(new Color(0.75f, 0.72f, 0.62f), 0, 0.6f));
        k.Box(f + new Vector3(0, 0.8f, 0.136f), new Vector3(0.06f, 0.025f, 0.006f), Palette.Paint(new Color(0.75f, 0.72f, 0.62f), 0, 0.6f));
    }

    /// <summary>Ground anchors of the three guy wires.</summary>
    private static Vector3[] WindTurbineAnchors => [new Vector3(0.14f, 0, 0.12f), new Vector3(1.86f, 0, 0.2f), new Vector3(0.16f, 0, 1.84f)];

    /// <summary>Three guy wires (thin air means a tall, light tower) to cast anchor blocks with turnbuckles.</summary>
    private static void WindTurbineGuys(Kit k)
    {
        Vector3 f = _windTurbineFoot;
        foreach (Vector3 a in WindTurbineAnchors)
        {
            Vector3 n = ((a - f) with { Y = 0 }).Normalized();
            Vector3 lug = f + (n * 0.17f) + new Vector3(0, 1.43f, 0);
            Vector3 eye = a + new Vector3(0, 0.1f, 0) - (n * 0.02f);
            k.Bevel(a.X - 0.08f, a.Z - 0.08f, 0.16f, 0.16f, 0.07f, 0.03f, Palette.Concrete);
            k.Box(a + new Vector3(0, 0.08f, 0), new Vector3(0.05f, 0.06f, 0.03f), Palette.DarkIron, Basis.LookingAt(n, Vector3.Up));
            k.BoltCircle(a + new Vector3(0, 0.07f, 0), 0.06f, 4, Palette.Steel);
            Vector3 tb = eye.Lerp(lug, 0.12f);
            k.Rod(eye, tb, 0.018f, Palette.Steel, 6);
            k.Rod(tb, lug, 0.011f, Palette.Iron, 5);
        }
    }

    /// <summary>The converter cabinet on its skid: doors, louvres, a cooling fan, indicator lamps, grid bushings and the conduit from the tower.</summary>
    private static void WindTurbineCabinet(Kit k, Color accent)
    {
        const float x = 1.2f, z = 1.22f, w = 0.66f, d = 0.42f, y = 0.07f, h = 0.46f;

        // Skid: two runners on feet with bolted ends.
        foreach (float sz in new[] { z + 0.04f, z + d - 0.1f })
        {
            k.Slab(x - 0.06f, sz, w + 0.12f, 0.06f, 0.05f, Palette.DarkIron, 0.02f);
            k.Slab(x - 0.04f, sz - 0.01f, 0.08f, 0.08f, 0.02f, Palette.Concrete);
            k.Slab(x + w - 0.04f, sz - 0.01f, 0.08f, 0.08f, 0.02f, Palette.Concrete);
            k.Rivets(new Vector3(x - 0.03f, 0.075f, sz + 0.03f), new Vector3(x + w + 0.03f, 0.075f, sz + 0.03f), 5, 0.022f, Palette.Steel);
        }

        k.Bevel(x, z, w, d, h, 0.05f, Palette.HullDark, y);

        // Two bone door panels on the south face with hinges and handles; one cleaner, replaced.
        Material fresh = Palette.Weathered(new Color(0.58f, 0.55f, 0.49f), 0.08f, 0.5f, rust: 0f, grime: 0.25f, streaks: 0.15f, wear: 0.3f, panel: 0.5f);
        for (int i = 0; i < 2; i++)
        {
            float dx = x + 0.08f + (i * 0.26f);
            k.Slab(dx, z + d, 0.24f, 0.015f, 0.34f, i == 0 ? Palette.Hull : fresh, y + 0.05f);
            k.Rivets(new Vector3(dx + 0.02f, y + 0.12f, z + d + 0.02f), new Vector3(dx + 0.02f, y + 0.32f, z + d + 0.02f), 2, 0.022f, Palette.Steel);
            k.Box(new Vector3(dx + 0.2f, y + 0.22f, z + d + 0.025f), new Vector3(0.022f, 0.07f, 0.02f), Palette.Steel);
        }

        // Rating plate and indicator lamps along the top of the doors.
        k.Slab(x + 0.12f, z + d + 0.01f, 0.12f, 0.01f, 0.05f, Palette.Steel, y + 0.33f);
        Material lamp = Palette.Glow(accent, 2.5f);
        for (int i = 0; i < 3; i++)
        {
            k.Ball(new Vector3(x + 0.42f + (i * 0.055f), y + 0.36f, z + d + 0.02f), 0.022f, lamp);
        }

        // Louvres on the east face.
        k.Vent(new Vector3(x + w + 0.005f, y + 0.22f, z + 0.21f), 0.26f, 0.2f, Vector3.Right, Palette.Steel);

        // Roof: radiator fins over the west half, a fan shroud to the east, and three grid bushings.
        float top = y + h;
        for (int i = 0; i < 6; i++)
        {
            k.Slab(x + 0.06f + (i * 0.045f), z + 0.06f, 0.022f, 0.3f, 0.07f, Palette.Steel, top);
        }

        k.Slab(x + 0.04f, z + 0.05f, 0.28f, 0.02f, 0.08f, Palette.DarkIron, top);
        Vector3 fan = new Vector3(x + 0.49f, top, z + 0.27f);
        k.Cyl(fan, 0.11f, 0.05f, Palette.DarkIron, -1, 20);
        k.Cyl(fan + new Vector3(0, 0.05f, 0), 0.09f, 0.004f, Palette.Paint(new Color(0.03f, 0.028f, 0.025f), 0, 1), -1, 20);
        Kit blades = k.Group(fan + new Vector3(0, 0.055f, 0), Yaw(k.Spin * 2));
        for (int i = 0; i < 4; i++)
        {
            blades.Box(Vector3.Zero, new Vector3(0.16f, 0.008f, 0.035f), Palette.Steel, Yaw(i * Mathf.Pi / 4) * Pitch(0.3f));
        }

        blades.Cyl(Vector3.Zero, 0.025f, 0.015f, Palette.HullDark, -1, 10);
        k.Rod(fan + new Vector3(-0.1f, 0.065f, 0), fan + new Vector3(0.1f, 0.065f, 0), 0.008f, Palette.Steel, 4);
        k.Rod(fan + new Vector3(0, 0.065f, -0.1f), fan + new Vector3(0, 0.065f, 0.1f), 0.008f, Palette.Steel, 4);

        Material glaze = Palette.Weathered(new Color(0.5f, 0.6f, 0.56f), 0.2f, 0.15f, rust: 0f, grime: 0.35f, streaks: 0.3f, wear: 0.6f, wearColor: new Color(0.8f, 0.86f, 0.82f));
        for (int i = 0; i < 3; i++)
        {
            Vector3 b = new Vector3(x + 0.43f + (i * 0.08f), top, z + 0.05f);
            k.Cyl(b, 0.03f, 0.03f, Palette.DarkIron, -1, 10);
            for (int s = 0; s < 3; s++)
            {
                k.Cyl(b + new Vector3(0, 0.03f + (s * 0.035f), 0), 0.03f, 0.022f, glaze, 0.022f, 12);
            }

            k.Cyl(b + new Vector3(0, 0.135f, 0), 0.015f, 0.04f, Palette.Copper, -1, 8);
        }

        // Conduit from the tower base into the cabinet's north face, and a rubber loom beside it.
        Vector3 f = _windTurbineFoot;
        k.Pipe(0.028f, Palette.Steel, f + new Vector3(0.15f, 0.25f, 0.06f), new Vector3(1.32f, 0.25f, f.Z + 0.06f), new Vector3(1.32f, 0.25f, z + 0.02f));
        k.Cable(f + new Vector3(0.12f, 0.16f, 0.12f), new Vector3(1.24f, 0.2f, z + 0.02f), 0.08f, Palette.Rubber);

        // Grid cable out the east side to a ground junction box.
        k.Cable(new Vector3(x + 0.59f, top + 0.15f, z + 0.05f), new Vector3(1.93f, 0.28f, 0.95f), 0.06f, Palette.Rubber);
        k.Slab(1.87f, 0.88f, 0.1f, 0.14f, 0.26f, Palette.HullDark, 0.02f);
        k.Slab(1.86f, 0.86f, 0.12f, 0.18f, 0.025f, Palette.Concrete);
        k.Rivets(new Vector3(1.9f, 0.22f, 1.025f), new Vector3(1.94f, 0.22f, 1.025f), 2, 0.022f, Palette.Steel);
    }

    /// <summary>The nacelle: a rounded composite housing on the yaw bearing, with cooling fins, a hatch, met instruments and an aviation lamp.</summary>
    private static void WindTurbineNacelle(Kit k)
    {
        Vector3 f = _windTurbineFoot;
        Vector3 hub = WindTurbineHub;
        float yb = WindTurbineTop;

        k.Cyl(f + new Vector3(0, yb, 0), 0.1f, 0.05f, Palette.DarkIron, -1, 20);
        k.BoltCircle(f + new Vector3(0, yb + 0.05f, 0), 0.085f, 8, Palette.Steel);

        float cy = yb + 0.17f;
        float zs = f.Z - 0.3f, ze = hub.Z - 0.1f;
        k.Box(new Vector3(f.X, yb + 0.12f, (zs + ze) / 2), new Vector3(0.26f, 0.12f, ze - zs), Palette.HullDark);
        k.Rod(new Vector3(f.X, cy, zs), new Vector3(f.X, cy, ze), 0.13f, Palette.Hull, 20);
        k.Ball(new Vector3(f.X, cy, zs), 0.13f, Palette.Hull);
        k.Cyl(new Vector3(f.X, cy, ze), 0.135f, 0.001f, Palette.DarkIron);
        k.Rod(new Vector3(f.X, cy, ze - 0.03f), new Vector3(f.X, cy, ze + 0.02f), 0.14f, Palette.DarkIron, 20);

        // Seam bands with rivets on the camera side.
        foreach (float sz in new[] { zs + 0.12f, zs + 0.34f })
        {
            k.Rod(new Vector3(f.X, cy, sz - 0.012f), new Vector3(f.X, cy, sz + 0.012f), 0.134f, Palette.HullDark, 20);
            for (int i = 0; i < 5; i++)
            {
                float a = Mathf.Pi * (0.1f + (i * 0.2f));
                k.Ball(new Vector3(f.X + (Mathf.Cos(a) * 0.136f), cy + (Mathf.Sin(a) * 0.136f), sz), 0.022f, Palette.Steel);
            }
        }

        // Cooling fins along the top rear, and a side hatch and louvre on the east.
        for (int i = 0; i < 5; i++)
        {
            k.Box(new Vector3(f.X, cy + 0.15f, zs + 0.04f + (i * 0.05f)), new Vector3(0.18f, 0.06f, 0.022f), Palette.Steel);
        }

        k.Box(new Vector3(f.X, cy + 0.13f, zs + 0.14f), new Vector3(0.025f, 0.03f, 0.25f), Palette.DarkIron);
        k.Box(new Vector3(f.X + 0.131f, cy - 0.01f, zs + 0.45f), new Vector3(0.015f, 0.12f, 0.14f), Palette.HullDark);
        k.Rivets(new Vector3(f.X + 0.14f, cy + 0.04f, zs + 0.4f), new Vector3(f.X + 0.14f, cy + 0.04f, zs + 0.5f), 2, 0.022f, Palette.Steel);
        k.Vent(new Vector3(f.X - 0.132f, cy - 0.02f, zs + 0.28f), 0.14f, 0.09f, Vector3.Left, Palette.Steel);

        // Met mast at the rear: cup anemometer and a wind vane, spinning and trailing.
        Vector3 m = new Vector3(f.X + 0.07f, cy + 0.12f, zs + 0.02f);
        k.Rod(m, m + new Vector3(0, 0.24f, 0), 0.012f, Palette.Steel, 6);
        Kit cups = k.Group(m + new Vector3(0, 0.24f, 0), Yaw(-k.Spin * 3));
        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.Tau / 3;
            Vector3 tip = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 0.08f;
            cups.Rod(Vector3.Zero, tip, 0.008f, Palette.Steel, 4);
            cups.Ball(tip, 0.026f, Palette.Hull);
        }

        cups.Cyl(new Vector3(0, -0.01f, 0), 0.018f, 0.03f, Palette.DarkIron, -1, 8);

        Vector3 v = new Vector3(f.X - 0.07f, cy + 0.12f, zs + 0.06f);
        k.Rod(v, v + new Vector3(0, 0.18f, 0), 0.012f, Palette.Steel, 6);
        k.Rod(v + new Vector3(0, 0.18f, 0.05f), v + new Vector3(0, 0.18f, -0.12f), 0.008f, Palette.Steel, 4);
        k.Box(v + new Vector3(0, 0.18f, -0.11f), new Vector3(0.012f, 0.06f, 0.07f), Palette.HullDark);

        // Aviation lamp on the crown: on for three frames in every eight.
        Vector3 lampAt = new Vector3(f.X, cy + 0.14f, zs + 0.3f);
        k.Cyl(lampAt - new Vector3(0, 0.02f, 0), 0.035f, 0.03f, Palette.DarkIron, -1, 10);
        Color red = new Color(1f, 0.22f, 0.12f);
        bool on = ((int)(k.Phase * 16) % 8) < 3;
        k.Ball(lampAt + new Vector3(0, 0.03f, 0), 0.03f, on ? Palette.Glow(red, 2f) : Palette.Paint(new Color(0.3f, 0.07f, 0.05f), 0.1f, 0.3f));
        if (on)
        {
            k.Light(lampAt + new Vector3(0, 0.07f, 0), red, 0.25f, 0.15f);
        }
    }

    /// <summary>The rotor: spinner, hub and three long tapered blades with twist and marked tips, a third of a turn per loop.</summary>
    private static void WindTurbineRotor(Kit k)
    {
        Vector3 hub = WindTurbineHub;

        // Main shaft from the nacelle nose to the hub.
        k.Rod(hub - new Vector3(0, 0, 0.12f), hub, 0.05f, Palette.Steel, 12);

        Kit rotor = k.Group(hub, Roll(-k.Spin / 3));
        rotor.Rod(new Vector3(0, 0, -0.05f), new Vector3(0, 0, 0.06f), 0.12f, Palette.HullDark, 20);
        Kit nose = rotor.Group(new Vector3(0, 0, 0.06f), Pitch(Mathf.Pi / 2));
        nose.Cyl(Vector3.Zero, 0.12f, 0.16f, Palette.Hull, 0.025f, 20);
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.Tau / 6;
            rotor.Ball(new Vector3(Mathf.Cos(a) * 0.09f, Mathf.Sin(a) * 0.09f, 0.07f), 0.022f, Palette.Steel);
        }

        Material skin = Palette.Weathered(new Color(0.6f, 0.57f, 0.5f), 0.1f, 0.4f, rust: 0f, grime: 0.45f, streaks: 0.4f, wear: 0.7f, panel: 0.3f, wearColor: new Color(0.88f, 0.86f, 0.8f));
        Material tip = Palette.Weathered(new Color(0.55f, 0.18f, 0.1f), 0.1f, 0.5f, rust: 0f, grime: 0.4f, streaks: 0.3f, wear: 0.6f);
        for (int b = 0; b < 3; b++)
        {
            Kit blade = rotor.Group(Vector3.Zero, Roll((-Mathf.Pi / 2) + (b * Mathf.Tau / 3)));

            // Root: a bolted pitch bearing and round root tube.
            blade.Rod(new Vector3(0.1f, 0, 0), new Vector3(0.15f, 0, 0), 0.06f, Palette.DarkIron, 14);
            blade.Rod(new Vector3(0.15f, 0, 0), new Vector3(0.26f, 0, 0), 0.045f, Palette.Hull, 12);

            // The aerofoil in tapering, twisting segments; the last one painted as a warning tip.
            const int segs = 8;
            for (int s = 0; s < segs; s++)
            {
                float r0 = 0.24f + (s * (WindTurbineBlade - 0.24f) / segs);
                float r1 = r0 + ((WindTurbineBlade - 0.24f) / segs) + 0.01f;
                float t = (s + 0.5f) / segs;
                float chord = Mathf.Lerp(0.22f, 0.07f, t);
                float twist = Mathf.Lerp(0.5f, 0.15f, t);
                Vector3 c = new Vector3((r0 + r1) / 2, chord * 0.18f, 0);
                blade.Box(c, new Vector3(r1 - r0, chord, 0.024f), s == segs - 1 ? tip : skin, Pitch(-twist));
            }

            // Leading-edge strip along the inner blade.
            blade.Rod(new Vector3(0.26f, -0.04f, 0), new Vector3(0.8f, -0.02f, 0), 0.012f, Palette.HullDark, 5);
        }
    }
}
