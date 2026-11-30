using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The launch pad (a concrete deck with a flame trench, service gantry and kerogen tanks) and the ferry rocket standing on it.</summary>
    private static ModelDef[] LaunchPadModels =>
    [
        new("launch-pad", 3, 3, 3.3f, LaunchPadBuild, Frames: 16, Fps: 8, Glows: true, Reach: 1.3f, Puffs: [(new Vector3(2.62f, 0.95f, 0.42f), Emit.Vapor), (new Vector3(1.5f, 0.2f, 2.85f), Emit.Steam)]),
        new("rocket-on-pad", 3, 3, 3.85f, LaunchPadRocketBuild),
    ];

    /// <summary>Top of the deck, where the rocket's ring and the trench curbs sit.</summary>
    private const float LaunchPadDeck = 0.16f;

    /// <summary>Centre of the launch ring (and the rocket's axis).</summary>
    private static readonly Vector3 LaunchPadAxis = new Vector3(1.5f, 0, 1.45f);

    /// <summary>Height of the launch ring's top face, where the rocket's skirt rests.</summary>
    private const float LaunchPadRingTop = 0.42f;

    private static Material LaunchPadDark => Palette.Paint(new Color(0.035f, 0.03f, 0.025f), 0, 1);

    private static Material LaunchPadScorch => Palette.Weathered(new Color(0.1f, 0.085f, 0.07f), 0f, 0.95f, rust: 0.1f, grime: 0.5f, streaks: 0.2f, wear: 0.1f);

    private static Material LaunchPadPaintSteel => Palette.Weathered(new Color(0.54f, 0.53f, 0.5f), 0.35f, 0.42f, rust: 0.2f, grime: 0.6f, streaks: 0.6f, wear: 0.6f, panel: 0.5f);

    private static void LaunchPadBuild(Kit k, Color accent)
    {
        LaunchPadDeckBuild(k);
        LaunchPadTrench(k);
        LaunchPadRing(k, accent);
        LaunchPadGantry(k, accent);
        LaunchPadFuel(k, accent);
        LaunchPadYard(k, accent);
    }

    /// <summary>The cast deck: chamfered concrete, expansion joints, scorch round the ring and anchor bolts.</summary>
    private static void LaunchPadDeckBuild(Kit k)
    {
        k.Bevel(0.04f, 0.04f, 2.92f, 2.92f, LaunchPadDeck, 0.32f, Palette.Concrete);

        // Expansion joints: dark strips across the deck.
        foreach (float x in new[] { 0.78f, 2.22f })
        {
            k.Slab(x - 0.012f, 0.12f, 0.024f, 2.76f, 0.006f, LaunchPadDark, LaunchPadDeck);
        }

        foreach (float z in new[] { 0.7f, 2.3f })
        {
            k.Slab(0.12f, z - 0.012f, 2.76f, 0.024f, 0.006f, LaunchPadDark, LaunchPadDeck);
        }

        // Scorch fanning out round the ring and down the trench.
        k.Cyl(LaunchPadAxis + new Vector3(0, LaunchPadDeck, 0), 0.95f, 0.008f, LaunchPadScorch, -1, 13);
        k.Cyl(LaunchPadAxis + new Vector3(0.1f, LaunchPadDeck, 0.25f), 0.8f, 0.01f, LaunchPadScorch, -1, 11);

        // Painted alignment ticks round the ring and walkway lines along the north and east edges, worn bone paint.
        Material mark = Palette.Weathered(new Color(0.8f, 0.77f, 0.68f), 0f, 0.7f, rust: 0f, grime: 0.55f, streaks: 0.2f, wear: 0.4f);
        for (int i = 0; i < 8; i++)
        {
            float a = (i * Mathf.Tau / 8) + (Mathf.Pi / 8);
            Vector3 mid = LaunchPadAxis + new Vector3(Mathf.Cos(a) * 0.98f, LaunchPadDeck + 0.012f, Mathf.Sin(a) * 0.98f);
            k.Box(mid, new Vector3(0.2f, 0.008f, 0.04f), mark, Yaw(-a));
        }

        k.Slab(0.95f, 0.14f, 1.22f, 0.035f, 0.01f, mark, LaunchPadDeck + 0.006f);
        k.Slab(2.86f, 0.42f, 0.035f, 2.2f, 0.01f, mark, LaunchPadDeck + 0.006f);
        k.Slab(1.98f, 2.72f, 0.5f, 0.035f, 0.01f, mark, LaunchPadDeck + 0.006f);

        // Edge kerb of steel angle on the south and east lips, bolted down.
        k.Slab(0.36f, 2.9f, 2.28f, 0.05f, 0.04f, Palette.DarkIron, LaunchPadDeck - 0.02f);
        k.Rivets(new Vector3(0.45f, LaunchPadDeck + 0.02f, 2.925f), new Vector3(1.05f, LaunchPadDeck + 0.02f, 2.925f), 4, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(1.95f, LaunchPadDeck + 0.02f, 2.925f), new Vector3(2.55f, LaunchPadDeck + 0.02f, 2.925f), 4, 0.022f, Palette.Steel);
    }

    /// <summary>The flame trench running south from under the ring, with raised curbs, a steel deflector and drain grating.</summary>
    private static void LaunchPadTrench(Kit k)
    {
        const float x0 = 1.22f, x1 = 1.78f, z0 = 1.6f, z1 = 2.96f;
        k.Slab(x0, z0, x1 - x0, z1 - z0, 0.025f, LaunchPadDark, LaunchPadDeck);

        // Curbs either side, cast in, with steel facing on the inner lips.
        foreach (float x in new[] { x0 - 0.12f, x1 })
        {
            k.Slab(x, z0 - 0.05f, 0.12f, z1 - z0 + 0.03f, 0.1f, Palette.Concrete, LaunchPadDeck);
            k.Slab(x + (x < 1.5f ? 0.1f : 0f), z0, 0.025f, z1 - z0 - 0.02f, 0.11f, Palette.DarkIron, LaunchPadDeck);
            k.Slab(x + 0.01f, z0, 0.1f, z1 - z0 - 0.04f, 0.015f, Palette.Steel, LaunchPadDeck + 0.1f);
        }

        // Hazard-striped guard posts at the trench mouth, where blast comes out.
        foreach (float x in new[] { x0 - 0.06f, x1 + 0.06f })
        {
            k.Cyl(new Vector3(x, LaunchPadDeck + 0.1f, 2.86f), 0.035f, 0.22f, Palette.Hazard, -1, 10);
            k.Cyl(new Vector3(x, LaunchPadDeck + 0.32f, 2.86f), 0.04f, 0.02f, Palette.DarkIron, -1, 10);
        }

        k.Rod(new Vector3(x0 - 0.06f, LaunchPadDeck + 0.28f, 2.86f), new Vector3(x1 + 0.06f, LaunchPadDeck + 0.28f, 2.86f), 0.008f, Palette.Steel, 4);

        // Two steel tie-beams spanning the curbs.
        foreach (float z in new[] { 1.98f, 2.4f })
        {
            k.Box(new Vector3(1.5f, LaunchPadDeck + 0.11f, z), new Vector3(x1 - x0 + 0.16f, 0.04f, 0.05f), Palette.Steel);
            k.Rivets(new Vector3(x0 - 0.06f, LaunchPadDeck + 0.13f, z), new Vector3(x1 + 0.06f, LaunchPadDeck + 0.13f, z), 2, 0.022f, Palette.DarkIron);
        }

        // Drain grating at the mouth, with its bars.
        k.Slab(x0 + 0.02f, 2.62f, x1 - x0 - 0.04f, 0.28f, 0.03f, Palette.DarkIron, LaunchPadDeck);
        for (int i = 0; i < 4; i++)
        {
            float z = 2.66f + (i * 0.065f);
            k.Box(new Vector3(1.5f, LaunchPadDeck + 0.035f, z), new Vector3(x1 - x0 - 0.06f, 0.022f, 0.022f), Palette.Iron);
        }

        // Water deluge pipe along the east curb, with spray nozzles into the trench.
        k.Pipe(0.03f, Palette.Iron, new Vector3(1.86f, LaunchPadDeck + 0.13f, 2.9f), new Vector3(1.86f, LaunchPadDeck + 0.13f, 1.7f), new Vector3(1.72f, LaunchPadDeck + 0.13f, 1.62f));
        for (int i = 0; i < 4; i++)
        {
            float z = 1.9f + (i * 0.25f);
            k.Rod(new Vector3(1.86f, LaunchPadDeck + 0.13f, z), new Vector3(1.77f, LaunchPadDeck + 0.11f, z), 0.014f, Palette.Copper, 6);
        }

        k.Valve(new Vector3(1.97f, LaunchPadDeck, 2.78f), Palette.Oxide);
    }

    /// <summary>The launch ring: a riveted steel collar on four pedestals over the trench, with swinging hold-down clamps.</summary>
    private static void LaunchPadRing(Kit k, Color accent)
    {
        Vector3 c = LaunchPadAxis;

        // Four splayed concrete pedestals with bolted steel caps.
        foreach (float a in new[] { 0.785f, 2.356f, 3.927f, 5.498f })
        {
            Vector3 p = c + new Vector3(Mathf.Cos(a) * 0.5f, LaunchPadDeck, Mathf.Sin(a) * 0.5f);
            k.Bevel(p.X - 0.13f, p.Z - 0.13f, 0.26f, 0.26f, 0.16f, 0.05f, Palette.Concrete, LaunchPadDeck);
            k.Slab(p.X - 0.11f, p.Z - 0.11f, 0.22f, 0.22f, 0.03f, Palette.DarkIron, LaunchPadDeck + 0.16f);
            k.BoltCircle(p + new Vector3(0, 0.19f, 0), 0.08f, 4, Palette.Steel);
        }

        // The ring itself: heavy collar with a dark bore, rivets round its top.
        float ry = LaunchPadRingTop - 0.08f;
        k.Cyl(c + new Vector3(0, ry, 0), 0.56f, 0.08f, Palette.DarkIron, -1, 32);
        k.Cyl(c + new Vector3(0, ry + 0.081f, 0), 0.4f, 0.004f, LaunchPadDark, -1, 32);
        k.Ring(c + new Vector3(0, LaunchPadRingTop, 0), 0.43f, 0.5f, Palette.Steel);
        for (int i = 0; i < 16; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 16;
            k.Ball(c + new Vector3(Mathf.Cos(a) * 0.53f, LaunchPadRingTop, Mathf.Sin(a) * 0.53f), 0.022f, Palette.Steel);
        }

        // Hold-down clamps: yellow arms that tip back and forth as the pad cycles (hazardous moving parts).
        float swing = 0.25f * (1 - Mathf.Cos(k.Spin));
        foreach (float a in new[] { 0f, Mathf.Pi / 2, Mathf.Pi, Mathf.Pi * 1.5f })
        {
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 hinge = c + (dir * 0.56f) + new Vector3(0, ry + 0.04f, 0);
            k.Box(hinge, new Vector3(0.12f, 0.1f, 0.12f), Palette.DarkIron, Yaw(-a));
            Kit arm = k.Group(hinge, Yaw(-a) * Roll(0.35f + swing));
            arm.Box(new Vector3(-0.06f, 0.1f, 0), new Vector3(0.06f, 0.2f, 0.07f), Palette.Yellow);
            arm.Box(new Vector3(-0.1f, 0.2f, 0), new Vector3(0.1f, 0.04f, 0.08f), Palette.Yellow);
            arm.Ball(new Vector3(0, 0, 0.045f), 0.024f, Palette.Steel);

            // Hydraulic ram behind each clamp.
            k.Rod(c + (dir * 0.78f) + new Vector3(0, LaunchPadDeck + 0.02f, 0), hinge + (dir * 0.02f) + new Vector3(0, 0.08f, 0), 0.02f, Palette.Steel, 6);
            k.Cyl(c + (dir * 0.8f) + new Vector3(0, LaunchPadDeck, 0), 0.04f, 0.06f, Palette.DarkIron, -1, 8);
        }

        // Tail-service mast at the ring's north-east: the fuel umbilical stands ready.
        Vector3 mast = c + new Vector3(0.55f, LaunchPadDeck, -0.58f);
        k.Slab(mast.X - 0.1f, mast.Z - 0.1f, 0.2f, 0.2f, 0.05f, Palette.DarkIron, LaunchPadDeck);
        k.Box(mast + new Vector3(0, 0.3f, 0), new Vector3(0.1f, 0.55f, 0.1f), Palette.Oxide);
        k.Rivets(mast + new Vector3(0.052f, 0.1f, 0.03f), mast + new Vector3(0.052f, 0.5f, 0.03f), 4, 0.022f, Palette.Steel);
        k.Pipe(0.03f, Palette.Rubber, mast + new Vector3(-0.05f, 0.5f, 0.02f), mast + new Vector3(-0.22f, 0.4f, 0.17f), mast + new Vector3(-0.3f, 0.3f, 0.22f));
        k.Box(mast + new Vector3(0, 0.6f, 0), new Vector3(0.14f, 0.06f, 0.14f), Palette.DarkIron);
        k.Ball(mast + new Vector3(0, 0.66f, 0), 0.03f, Palette.Glow(accent, LaunchPadBlink(k, 0) ? 3f : 0.6f));
    }

    /// <summary>True on the frames a lamp with the given offset is lit (a 4-frame-on, 4-off beat).</summary>
    private static bool LaunchPadBlink(Kit k, int offset) => (((int)(k.Phase * 16) + offset) % 8) < 4;

    /// <summary>The service gantry: a riveted girder tower in the north-west with platforms, ladder, swing arm and beacon.</summary>
    private static void LaunchPadGantry(Kit k, Color accent)
    {
        const float gx = 0.22f, gz = 0.2f, gs = 0.56f, top = 3.0f;
        Material paint = Palette.Oxide;

        // Footings with anchor bolts.
        foreach ((float x, float z) in new[] { (gx, gz), (gx + gs, gz), (gx, gz + gs), (gx + gs, gz + gs) })
        {
            k.Slab(x - 0.07f, z - 0.07f, 0.14f, 0.14f, 0.06f, Palette.Concrete, LaunchPadDeck);
            k.Cyl(new Vector3(x, LaunchPadDeck + 0.06f, z), 0.025f, 0.03f, Palette.Steel, -1, 6);

            // Box-section columns.
            k.Box(new Vector3(x, LaunchPadDeck + ((top - LaunchPadDeck) / 2), z), new Vector3(0.06f, top - LaunchPadDeck, 0.06f), paint);
        }

        // Bracing: horizontal girts and X-braces between levels on each face.
        float[] levels = [LaunchPadDeck + 0.06f, 0.85f, 1.55f, 2.25f, top - 0.04f];
        for (int l = 0; l < levels.Length; l++)
        {
            float y = levels[l];
            k.Box(new Vector3(gx + (gs / 2), y, gz), new Vector3(gs, 0.045f, 0.04f), paint);
            k.Box(new Vector3(gx + (gs / 2), y, gz + gs), new Vector3(gs, 0.045f, 0.04f), paint);
            k.Box(new Vector3(gx, y, gz + (gs / 2)), new Vector3(0.04f, 0.045f, gs), paint);
            k.Box(new Vector3(gx + gs, y, gz + (gs / 2)), new Vector3(0.04f, 0.045f, gs), paint);
            if (l == 0)
            {
                continue;
            }

            float y0 = levels[l - 1];
            k.Rod(new Vector3(gx, y0, gz + gs), new Vector3(gx + gs, y, gz + gs), 0.014f, Palette.DarkIron, 5);
            k.Rod(new Vector3(gx + gs, y0, gz + gs), new Vector3(gx, y, gz + gs), 0.014f, Palette.DarkIron, 5);
            k.Rod(new Vector3(gx + gs, y0, gz), new Vector3(gx + gs, y, gz + gs), 0.014f, Palette.DarkIron, 5);
            k.Rod(new Vector3(gx + gs, y0, gz + gs), new Vector3(gx + gs, y, gz), 0.014f, Palette.DarkIron, 5);

            // Gusset rivets at each level's corners on the south face.
            k.Ball(new Vector3(gx + 0.05f, y + 0.035f, gz + gs + 0.03f), 0.022f, Palette.Steel);
            k.Ball(new Vector3(gx + gs - 0.05f, y + 0.035f, gz + gs + 0.03f), 0.022f, Palette.Steel);
        }

        // Grated platforms with railings at two working levels, cantilevered out toward the rocket.
        foreach (float y in new[] { 1.55f, 2.25f })
        {
            k.Slab(gx - 0.04f, gz - 0.04f, gs + 0.26f, gs + 0.26f, 0.03f, Palette.DarkIron, y + 0.02f);
            for (int i = 0; i < 6; i++)
            {
                float z = gz + (i * 0.14f);
                k.Box(new Vector3(gx + (gs / 2) + 0.09f, y + 0.055f, z), new Vector3(gs + 0.22f, 0.01f, 0.025f), Palette.Iron);
            }

            float rx = gx + gs + 0.22f, rz = gz + gs + 0.22f;
            k.Rod(new Vector3(gx - 0.04f, y + 0.25f, rz), new Vector3(rx, y + 0.25f, rz), 0.012f, Palette.Yellow, 5);
            k.Rod(new Vector3(rx, y + 0.25f, gz - 0.04f), new Vector3(rx, y + 0.25f, rz), 0.012f, Palette.Yellow, 5);
            foreach ((float px, float pz) in new[] { (gx - 0.04f, rz), (gx + 0.36f, rz), (rx, rz), (rx, gz + 0.3f), (rx, gz - 0.04f) })
            {
                k.Rod(new Vector3(px, y + 0.05f, pz), new Vector3(px, y + 0.25f, pz), 0.011f, Palette.Yellow, 5);
            }
        }

        // Ladder up the west face.
        k.Ladder(new Vector3(gx - 0.06f, LaunchPadDeck, gz + 0.3f), new Vector3(gx - 0.06f, 2.3f, gz + 0.3f), Vector3.Left, Palette.Steel);

        // Swing arm at the upper level reaching to the rocket's hatch, with a hinged walkway and umbilical hose.
        Vector3 armRoot = new Vector3(gx + gs + 0.04f, 2.27f, gz + gs + 0.04f);
        Vector3 toward = (LaunchPadAxis + new Vector3(0, armRoot.Y, 0) - armRoot).Normalized();
        Vector3 armTip = armRoot + (toward * 0.66f);
        k.Cyl(armRoot - new Vector3(0, 0.12f, 0), 0.05f, 0.3f, Palette.DarkIron, -1, 10);
        k.Rod(armRoot, armTip, 0.04f, Palette.Yellow, 8);
        k.Rod(armRoot + new Vector3(0, 0.18f, 0), armTip + new Vector3(0, 0.02f, 0), 0.016f, Palette.Steel, 6);
        k.Box(armTip, new Vector3(0.14f, 0.12f, 0.14f), Palette.DarkIron);
        k.Cable(armRoot + new Vector3(0.03f, -0.06f, 0.03f), armTip + new Vector3(0, -0.06f, 0), 0.08f, Palette.Rubber);

        // Crane jib on the crown, turning slowly round once per loop, its hook block swinging below.
        Vector3 crown = new Vector3(gx + (gs / 2), top, gz + (gs / 2));
        k.Slab(gx - 0.02f, gz - 0.02f, gs + 0.04f, gs + 0.04f, 0.04f, Palette.DarkIron, top);
        k.Cyl(crown + new Vector3(0, 0.04f, 0), 0.08f, 0.1f, Palette.DarkIron, -1, 12);
        Kit jib = k.Group(crown + new Vector3(0, 0.14f, 0), Yaw(-0.4f + (0.5f * Mathf.Sin(k.Spin))));
        jib.Box(new Vector3(0.32f, 0.02f, 0), new Vector3(0.84f, 0.05f, 0.06f), Palette.Yellow);
        jib.Box(new Vector3(-0.16f, 0.0f, 0), new Vector3(0.16f, 0.1f, 0.12f), Palette.Concrete);
        jib.Rod(new Vector3(0, 0.2f, 0), new Vector3(0.7f, 0.04f, 0), 0.01f, Palette.Steel, 4);
        jib.Rod(new Vector3(0, 0.2f, 0), new Vector3(-0.2f, 0.05f, 0), 0.01f, Palette.Steel, 4);
        jib.Rod(new Vector3(0, 0, 0), new Vector3(0, 0.22f, 0), 0.02f, Palette.DarkIron, 6);
        jib.Rod(new Vector3(0.66f, 0, 0), new Vector3(0.66f, -0.35f, 0), 0.007f, Palette.Steel, 4);
        jib.Box(new Vector3(0.66f, -0.37f, 0), new Vector3(0.05f, 0.06f, 0.04f), Palette.Yellow);

        // Aviation beacon on a short spike at the corner of the crown, flashing.
        Vector3 beacon = new Vector3(gx + gs, top + 0.04f, gz + gs);
        k.Rod(beacon, beacon + new Vector3(0, 0.2f, 0), 0.015f, Palette.DarkIron, 6);
        bool flash = LaunchPadBlink(k, 2);
        k.Ball(beacon + new Vector3(0, 0.24f, 0), 0.045f, Palette.Glow(new Color(1f, 0.25f, 0.15f), flash ? 4f : 0.5f));
        k.Cyl(beacon + new Vector3(0, 0.28f, 0), 0.05f, 0.02f, Palette.DarkIron, 0.03f, 8);
        if (flash)
        {
            k.Light(beacon + new Vector3(0, 0.24f, 0.1f), new Color(1f, 0.3f, 0.2f), 1.2f, 1.2f);
        }

        // Floodlight on the upper platform, aimed at the ring.
        Vector3 flood = new Vector3(gx + gs + 0.16f, 2.32f, gz + 0.06f);
        k.Box(flood, new Vector3(0.12f, 0.09f, 0.1f), Palette.DarkIron, Yaw(-0.8f) * Pitch(0.4f));
        k.Box(flood + new Vector3(0.04f, -0.02f, 0.04f), new Vector3(0.08f, 0.06f, 0.02f), Palette.Glow(new Color(1f, 0.92f, 0.75f), 3f), Yaw(-0.8f) * Pitch(0.4f));
        k.Light(new Vector3(1.2f, 1.6f, 1.0f), new Color(1f, 0.9f, 0.72f), 1.8f, 1.1f);

        // Cable tray down the east column into a junction box at the foot.
        k.Box(new Vector3(gx + gs + 0.05f, 1.1f, gz + gs - 0.05f), new Vector3(0.04f, 1.9f, 0.06f), Palette.DarkIron);
        k.Slab(gx + gs + 0.03f, gz + gs + 0.02f, 0.14f, 0.1f, 0.22f, Palette.Paint(Muted(accent), 0.3f, 0.5f), LaunchPadDeck);
        k.Rivets(new Vector3(gx + gs + 0.06f, LaunchPadDeck + 0.2f, gz + gs + 0.125f), new Vector3(gx + gs + 0.14f, LaunchPadDeck + 0.2f, gz + gs + 0.125f), 2, 0.022f, Palette.Steel);
    }

    /// <summary>Kerogen fuel: two horizontal tanks on concrete saddles in the east, a pump with a turning flywheel, and the feed line to the mast.</summary>
    private static void LaunchPadFuel(Kit k, Color accent)
    {
        Material tank = LaunchPadPaintSteel;
        foreach (float x in new[] { 2.38f, 2.74f })
        {
            Vector3 a = new Vector3(x, 0.44f, 0.36f), b = new Vector3(x, 0.44f, 1.32f);
            foreach (float z in new[] { 0.52f, 1.16f })
            {
                k.Slab(x - 0.14f, z - 0.06f, 0.28f, 0.12f, 0.18f, Palette.Concrete, LaunchPadDeck);
            }

            k.Rod(a, b, 0.16f, tank, 20);
            k.Ball(a, 0.16f, tank);
            k.Ball(b, 0.16f, tank);
            foreach (float z in new[] { 0.52f, 1.16f })
            {
                k.Rod(new Vector3(x, 0.44f, z - 0.025f), new Vector3(x, 0.44f, z + 0.025f), 0.172f, Palette.DarkIron, 20);
            }

            // Seam rivets along the crown, manhole and a relief valve.
            k.Rivets(new Vector3(x, 0.605f, 0.6f), new Vector3(x, 0.605f, 1.08f), 5, 0.022f, Palette.Steel);
            k.Cyl(new Vector3(x, 0.58f, 0.84f), 0.065f, 0.04f, Palette.DarkIron, -1, 12);
            k.BoltCircle(new Vector3(x, 0.62f, 0.84f), 0.05f, 6, Palette.Steel);

            // Fuel-line band in the building's colour (what flows in the pipe).
            k.Rod(new Vector3(x, 0.44f, 1.24f), new Vector3(x, 0.44f, 1.28f), 0.165f, Palette.Paint(Muted(accent), 0.4f, 0.4f), 20);
        }

        // Relief stack venting fuel vapour, between the tanks.
        k.Pipe(0.022f, Palette.Steel, new Vector3(2.56f, 0.44f, 0.42f), new Vector3(2.62f, 0.44f, 0.42f), new Vector3(2.62f, 0.92f, 0.42f));
        k.Cyl(new Vector3(2.62f, 0.92f, 0.42f), 0.035f, 0.04f, Palette.DarkIron, 0.025f, 8);

        // Level gauges on the south ends.
        k.Gauge(new Vector3(2.38f, 0.44f, 1.48f));
        k.Gauge(new Vector3(2.74f, 0.44f, 1.48f));

        // Pump skid south of the tanks: motor, pump casing, and a flywheel facing the camera turning twice per loop.
        k.Slab(2.24f, 1.6f, 0.62f, 0.34f, 0.05f, Palette.DarkIron, LaunchPadDeck);
        k.Rivets(new Vector3(2.28f, LaunchPadDeck + 0.05f, 1.92f), new Vector3(2.82f, LaunchPadDeck + 0.05f, 1.92f), 5, 0.022f, Palette.Steel);
        float sy = LaunchPadDeck + 0.2f;
        k.Rod(new Vector3(2.32f, sy, 1.77f), new Vector3(2.6f, sy, 1.77f), 0.11f, Palette.HullDark, 14);
        k.Vent(new Vector3(2.46f, sy, 1.885f), 0.18f, 0.1f, Vector3.Back, Palette.Steel);
        k.Cyl(new Vector3(2.72f, LaunchPadDeck + 0.05f, 1.77f), 0.11f, 0.24f, Palette.Iron, 0.09f, 14);
        k.BoltCircle(new Vector3(2.72f, LaunchPadDeck + 0.29f, 1.77f), 0.07f, 6, Palette.Steel);
        Kit wheel = k.Group(new Vector3(2.32f, sy, 1.96f), Roll(-k.Spin * 2));
        wheel.Ring(Vector3.Zero, 0.09f, 0.12f, Palette.DarkIron, Pitch(Mathf.Pi / 2));
        for (int i = 0; i < 4; i++)
        {
            wheel.Box(Vector3.Zero, new Vector3(0.2f, 0.025f, 0.02f), Palette.Steel, Roll(i * Mathf.Pi / 4));
        }

        wheel.Box(new Vector3(0.1f, 0, 0.015f), new Vector3(0.04f, 0.04f, 0.02f), Palette.Yellow);

        // Suction from the tanks, delivery to the tail-service mast.
        k.Pipe(0.035f, Palette.Iron, new Vector3(2.38f, 0.3f, 1.4f), new Vector3(2.38f, 0.3f, 1.55f), new Vector3(2.72f, 0.3f, 1.55f), new Vector3(2.72f, LaunchPadDeck + 0.29f, 1.68f));
        k.Pipe(0.035f, Palette.Iron, new Vector3(2.62f, LaunchPadDeck + 0.18f, 1.77f), new Vector3(2.12f, LaunchPadDeck + 0.18f, 1.77f), new Vector3(2.12f, LaunchPadDeck + 0.18f, 0.87f), new Vector3(2.05f, LaunchPadDeck + 0.25f, 0.87f));
        k.Valve(new Vector3(2.12f, LaunchPadDeck + 0.22f, 1.3f), Palette.Oxide);
        foreach (float z in new[] { 1.05f, 1.55f })
        {
            k.Slab(2.07f, z - 0.03f, 0.1f, 0.06f, 0.15f, Palette.DarkIron, LaunchPadDeck);
        }

        // Pump running lamp.
        k.Ball(new Vector3(2.46f, sy + 0.13f, 1.77f), 0.03f, Palette.Glow(accent, LaunchPadBlink(k, 5) ? 3f : 0.8f));
    }

    /// <summary>The rest of the yard: deck lamps, a blast-shielded control hut in the south-west, fuel drums and a hose reel.</summary>
    private static void LaunchPadYard(Kit k, Color accent)
    {
        // Low deck lamps at the cut corners, chasing round.
        int n = 0;
        foreach ((float x, float z) in new[] { (2.62f, 0.2f), (2.8f, 2.6f), (0.2f, 2.6f), (1.5f, 0.12f) })
        {
            k.Cyl(new Vector3(x, LaunchPadDeck, z), 0.045f, 0.05f, Palette.DarkIron, -1, 8);
            k.Ball(new Vector3(x, LaunchPadDeck + 0.07f, z), 0.035f, Palette.Glow(new Color(1f, 0.55f, 0.2f), (((int)(k.Phase * 16) / 4) == n++) ? 3.2f : 0.5f));
        }

        // Control hut: a sloped concrete blast shield with a slit window, hunkered in the south-west.
        k.Bevel(0.2f, 1.86f, 0.62f, 0.56f, 0.34f, 0.06f, Palette.Concrete, LaunchPadDeck);
        k.Box(new Vector3(0.51f, LaunchPadDeck + 0.38f, 2.14f), new Vector3(0.66f, 0.05f, 0.6f), Palette.Concrete, Roll(0.12f));
        k.Box(new Vector3(0.82f, LaunchPadDeck + 0.24f, 2.14f), new Vector3(0.02f, 0.05f, 0.34f), Palette.Glow(new Color(1f, 0.85f, 0.55f), 2.2f));
        k.Box(new Vector3(0.82f, LaunchPadDeck + 0.24f, 2.14f), new Vector3(0.025f, 0.08f, 0.4f), Palette.DarkIron);
        k.Box(new Vector3(0.51f, LaunchPadDeck + 0.15f, 2.43f), new Vector3(0.2f, 0.28f, 0.025f), Palette.Oxide);
        k.Ball(new Vector3(0.58f, LaunchPadDeck + 0.15f, 2.45f), 0.022f, Palette.Steel);
        k.Rivets(new Vector3(0.3f, LaunchPadDeck + 0.3f, 2.43f), new Vector3(0.72f, LaunchPadDeck + 0.3f, 2.43f), 4, 0.022f, Palette.Steel);

        // Roof fittings: an access hatch, a vent and sandbags along the trench-side edge.
        float roof = LaunchPadDeck + 0.38f;
        k.Cyl(new Vector3(0.36f, roof - 0.02f, 2.26f), 0.09f, 0.04f, Palette.HullDark, -1, 14);
        k.BoltCircle(new Vector3(0.36f, roof + 0.02f, 2.26f), 0.07f, 6, Palette.Steel);
        k.Rod(new Vector3(0.3f, roof + 0.045f, 2.26f), new Vector3(0.42f, roof + 0.045f, 2.26f), 0.012f, Palette.Steel, 5);
        k.Slab(0.5f, 2.22f, 0.14f, 0.12f, 0.08f, Palette.DarkIron, roof - 0.03f);
        k.Vent(new Vector3(0.57f, roof + 0.02f, 2.345f), 0.12f, 0.06f, Vector3.Back, Palette.Steel);
        Material bag = Palette.Weathered(new Color(0.42f, 0.36f, 0.26f), 0f, 0.95f, rust: 0f, grime: 0.6f, streaks: 0.3f, wear: 0.3f);
        for (int i = 0; i < 4; i++)
        {
            k.Box(new Vector3(0.84f, LaunchPadDeck + 0.04f, 1.94f + (i * 0.13f)), new Vector3(0.1f, 0.08f, 0.12f), bag, Yaw(0.1f * (i - 1.5f)));
        }

        // Periscope and an antenna on the hut roof.
        k.Cyl(new Vector3(0.36f, LaunchPadDeck + 0.4f, 2.0f), 0.03f, 0.18f, Palette.DarkIron, -1, 8);
        k.Box(new Vector3(0.39f, LaunchPadDeck + 0.58f, 2.0f), new Vector3(0.08f, 0.05f, 0.05f), Palette.DarkIron);
        k.Rod(new Vector3(0.66f, LaunchPadDeck + 0.4f, 1.96f), new Vector3(0.66f, LaunchPadDeck + 0.95f, 1.96f), 0.01f, Palette.Steel, 4);
        k.Ball(new Vector3(0.66f, LaunchPadDeck + 0.96f, 1.96f), 0.022f, Palette.Glow(accent, LaunchPadBlink(k, 6) ? 3f : 0.6f));
        k.Cable(new Vector3(0.82f, LaunchPadDeck + 0.12f, 1.95f), new Vector3(1.08f, LaunchPadDeck + 0.05f, 1.72f), 0.03f, Palette.Rubber);

        // Kerogen drums by the hut, one on its side.
        Material drum = LaunchPadPaintSteel;
        foreach ((float x, float z) in new[] { (0.3f, 2.72f), (0.46f, 2.78f) })
        {
            k.Cyl(new Vector3(x, LaunchPadDeck, z), 0.075f, 0.2f, drum, -1, 14);
            k.Cyl(new Vector3(x, LaunchPadDeck + 0.1f, z), 0.078f, 0.025f, Palette.Paint(Muted(accent), 0.4f, 0.4f), -1, 14);
            k.Cyl(new Vector3(x + 0.03f, LaunchPadDeck + 0.2f, z), 0.022f, 0.012f, Palette.DarkIron, -1, 6);
        }

        k.Rod(new Vector3(0.68f, LaunchPadDeck + 0.075f, 2.64f), new Vector3(0.88f, LaunchPadDeck + 0.075f, 2.74f), 0.075f, drum, 14);

        // Hose reel at the west edge.
        k.Slab(0.1f, 1.08f, 0.16f, 0.32f, 0.04f, Palette.DarkIron, LaunchPadDeck);
        k.Ring(new Vector3(0.18f, LaunchPadDeck + 0.16f, 1.24f), 0.06f, 0.12f, Palette.Rubber, Roll(Mathf.Pi / 2));
        k.Rod(new Vector3(0.12f, LaunchPadDeck + 0.16f, 1.24f), new Vector3(0.24f, LaunchPadDeck + 0.16f, 1.24f), 0.025f, Palette.Yellow, 8);
        foreach (float z in new[] { 1.12f, 1.36f })
        {
            k.Rod(new Vector3(0.18f, LaunchPadDeck + 0.04f, z), new Vector3(0.18f, LaunchPadDeck + 0.18f, 1.24f), 0.014f, Palette.DarkIron, 5);
        }

        // Oil stain and a dropped tool tray near the pump.
        k.Cyl(new Vector3(2.5f, LaunchPadDeck, 2.15f), 0.2f, 0.006f, LaunchPadScorch, -1, 9);
        k.Slab(2.32f, 2.32f, 0.22f, 0.12f, 0.06f, Palette.Oxide, LaunchPadDeck);
    }

    /// <summary>The ferry rocket standing on the pad's ring: engine skirt, four fins with landing feet, tank section, crew capsule and nose.</summary>
    private static void LaunchPadRocketBuild(Kit k, Color accent)
    {
        Vector3 c = LaunchPadAxis + new Vector3(0, LaunchPadRingTop, 0);
        const float r = 0.4f;
        Material body = Palette.Weathered(new Color(0.7f, 0.68f, 0.63f), 0.25f, 0.4f, rust: 0.12f, grime: 0.65f, streaks: 0.8f, wear: 0.55f, panel: 0.8f, wearColor: new Color(0.85f, 0.84f, 0.8f));
        Material dark = Palette.Weathered(new Color(0.2f, 0.19f, 0.18f), 0.4f, 0.45f, rust: 0.2f, grime: 0.5f, streaks: 0.5f, wear: 0.6f, panel: 0.5f);

        // Engine bell sunk into the ring, and the skirt round it.
        k.Cyl(c + new Vector3(0, -0.1f, 0), 0.26f, 0.22f, LaunchPadScorch, 0.15f, 20);
        k.Cyl(c, r + 0.04f, 0.3f, dark, r, 28);
        k.Ring(c + new Vector3(0, 0.3f, 0), r - 0.01f, r + 0.03f, Palette.DarkIron);

        // Four fins with landing legs folded along them; feet rest on the ring.
        foreach (float a in new[] { Mathf.Pi / 4, Mathf.Pi * 0.75f, Mathf.Pi * 1.25f, Mathf.Pi * 1.75f })
        {
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Basis turn = Yaw(-a);
            Vector3 root = c + (dir * (r + 0.1f));
            k.Box(root + new Vector3(0, 0.42f, 0), new Vector3(0.2f, 0.6f, 0.035f), Palette.Oxide, turn);
            k.Box(root + (dir * 0.09f) + new Vector3(0, 0.2f, 0), new Vector3(0.06f, 0.36f, 0.04f), Palette.Oxide, turn * Roll(0.25f));
            k.Rivets(root + (dir * -0.06f) + new Vector3(0, 0.18f, 0), root + (dir * -0.06f) + new Vector3(0, 0.66f, 0), 3, 0.022f, Palette.Steel);
            k.Rod(root + (dir * 0.12f) + new Vector3(0, 0.02f, 0), c + (dir * (r + 0.02f)) + new Vector3(0, 0.62f, 0), 0.025f, Palette.Steel, 8);
            k.Cyl(root + (dir * 0.12f) + new Vector3(0, -0.01f, 0), 0.06f, 0.035f, Palette.DarkIron, -1, 10);
        }

        // Kerogen tank section: riveted bands, a stringer on the camera side, hazard band at the interstage.
        float y0 = 0.3f;
        k.Cyl(c + new Vector3(0, y0, 0), r, 1.3f, body, -1, 28);
        foreach (float y in new[] { y0 + 0.02f, y0 + 0.64f, y0 + 1.26f })
        {
            k.Cyl(c + new Vector3(0, y, 0), r + 0.012f, 0.04f, Palette.DarkIron, -1, 28);
            for (int i = 0; i < 7; i++)
            {
                float a = Mathf.Pi * (0.1f + (i * 0.13f));
                k.Ball(c + new Vector3(Mathf.Cos(a) * (r + 0.015f), y + 0.02f, Mathf.Sin(a) * (r + 0.015f)), 0.022f, Palette.Steel);
            }
        }

        // Darker replaced panel and a fuel-fill port facing the tail mast in the north-east.
        Basis panelTurn = Yaw(0.24f);
        k.Box(c + new Vector3(r * 0.24f, y0 + 0.3f, r * 0.97f), new Vector3(0.26f, 0.3f, 0.02f), dark, panelTurn);
        k.Cyl(c + new Vector3(0.29f, y0 + 0.26f, -0.29f), 0.06f, 0.03f, Palette.Paint(Muted(accent), 0.4f, 0.4f), -1, 10);
        k.Box(c + new Vector3(-0.35f, y0 + 0.64f, 0.19f), new Vector3(0.03f, 1.2f, 0.04f), Palette.DarkIron, Yaw(0.5f));
        k.Cyl(c + new Vector3(0, y0 + 1.28f, 0), r + 0.015f, 0.1f, Palette.Hazard, -1, 28);

        // Crew capsule: a frustum with portholes, the hatch toward the gantry, and stencil band.
        float cy = y0 + 1.38f;
        k.Cyl(c + new Vector3(0, cy, 0), r, 0.58f, body, r * 0.86f, 28);
        k.Ring(c + new Vector3(0, cy + 0.58f, 0), (r * 0.86f) - 0.02f, (r * 0.86f) + 0.02f, Palette.DarkIron);
        foreach (float a in new[] { 1.1f, 1.9f })
        {
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 at = c + (dir * (r * 0.93f)) + new Vector3(0, cy + 0.32f, 0);
            k.Ball(at, 0.06f, Palette.Glass);
            k.Ring(at + (dir * 0.01f), 0.05f, 0.07f, Palette.Steel, Yaw(-a) * Roll(Mathf.Pi / 2));
        }

        Basis hatchTurn = Yaw(-2.36f);
        k.Box(c + new Vector3(-0.255f, cy + 0.26f, -0.255f), new Vector3(0.2f, 0.3f, 0.03f), dark, hatchTurn);
        k.Box(c + new Vector3(-0.35f, cy + 0.08f, 0.06f), new Vector3(0.12f, 0.04f, 0.03f), Palette.Glow(accent, 2.2f), Yaw(-1.4f));
        k.Rivets(c + new Vector3(-0.39f, cy + 0.05f, 0.1f), c + new Vector3(-0.36f, cy + 0.5f, 0.1f), 4, 0.022f, Palette.Steel);

        // Nose: service module with RCS blocks, then the cone and a steel tip with a pitot spike.
        float ny = cy + 0.58f;
        k.Cyl(c + new Vector3(0, ny, 0), r * 0.86f, 0.18f, dark, r * 0.8f, 28);
        foreach (float a in new[] { 0.6f, 2.2f, 3.8f, 5.4f })
        {
            k.Box(c + new Vector3(Mathf.Cos(a) * r * 0.85f, ny + 0.09f, Mathf.Sin(a) * r * 0.85f), new Vector3(0.06f, 0.08f, 0.06f), Palette.DarkIron, Yaw(-a));
        }

        k.Cyl(c + new Vector3(0, ny + 0.18f, 0), r * 0.8f, 0.7f, body, 0.05f, 28);
        k.Cyl(c + new Vector3(0, ny + 0.4f, 0), (r * 0.8f * 0.72f) + 0.012f, 0.06f, Palette.Oxide, (r * 0.8f * 0.64f) + 0.012f, 28);
        k.Cyl(c + new Vector3(0, ny + 0.86f, 0), 0.06f, 0.1f, Palette.Steel, 0.01f, 12);
        k.Rod(c + new Vector3(0, ny + 0.94f, 0), c + new Vector3(0, ny + 1.1f, 0), 0.008f, Palette.Steel, 4);

        // Vapour frost on the tank bottom and soot round the skirt from earlier flights.
        k.Cyl(c + new Vector3(0, 0.26f, 0), r + 0.042f, 0.045f, LaunchPadScorch, r + 0.005f, 28);
    }
}
