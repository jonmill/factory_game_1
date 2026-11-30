using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The settler uplink: a great segmented dish with a plasma emitter at its focus on a heavy yoke, fed by capacitor columns and a transmitter cabinet.</summary>
    private static ModelDef SettlerUplinkModel => new("settler-uplink", 3, 3, 3.0f, SettlerUplinkBuild, Frames: 16, Fps: 8, Glows: true, Reach: 1.4f, Puffs: [(new Vector3(2.72f, 0.95f, 2.45f), Emit.Vapor)]);

    /// <summary>Centre of the dish mount on the ground.</summary>
    private static readonly Vector3 SettlerUplinkAxis = new Vector3(1.72f, 0, 1.25f);

    /// <summary>Top of the drum, where the turntable sits.</summary>
    private const float SettlerUplinkDrumTop = 0.78f;

    /// <summary>Height of the elevation axis above the turntable.</summary>
    private const float SettlerUplinkYoke = 0.52f;

    /// <summary>Dish radius and focal length.</summary>
    private const float SettlerUplinkDishR = 0.95f, SettlerUplinkFocus = 0.56f;

    /// <summary>Stellar dark hull: deeper than the clean age's composite, worn bright on its edges.</summary>
    private static Material SettlerUplinkHull => Palette.Weathered(new Color(0.19f, 0.18f, 0.17f), 0.5f, 0.42f, rust: 0.05f, grime: 0.45f, streaks: 0.4f, wear: 0.75f, panel: 0.45f, wearColor: new Color(0.68f, 0.67f, 0.64f));

    /// <summary>Polished alloy: rims, rails and clamp faces.</summary>
    private static Material SettlerUplinkAlloy => Palette.Weathered(new Color(0.82f, 0.81f, 0.78f), 0.6f, 0.26f, rust: 0f, grime: 0.3f, streaks: 0.2f, wear: 0.4f);

    /// <summary>The reflector panels: a mid grey, satin metal surface.</summary>
    private static Material SettlerUplinkPanel => Palette.Weathered(new Color(0.4f, 0.395f, 0.37f), 0.4f, 0.4f, rust: 0.02f, grime: 0.4f, streaks: 0.35f, wear: 0.5f, panel: 0.6f);

    /// <summary>A replaced reflector panel, cleaner and paler than its neighbours.</summary>
    private static Material SettlerUplinkPanelNew => Palette.Weathered(new Color(0.55f, 0.54f, 0.51f), 0.4f, 0.35f, rust: 0f, grime: 0.15f, streaks: 0.1f, wear: 0.3f, panel: 0.6f);

    /// <summary>Glazed porcelain insulators.</summary>
    private static Material SettlerUplinkPorcelain => Palette.Paint(new Color(0.86f, 0.84f, 0.78f), 0.05f, 0.3f);

    private static Material SettlerUplinkBlack => Palette.Paint(new Color(0.035f, 0.032f, 0.03f), 0, 1);

    private static readonly Color SettlerUplinkPlasma = new Color(0.72f, 0.45f, 1f);

    private static void SettlerUplinkBuild(Kit k, Color accent)
    {
        SettlerUplinkDrum(k, accent);
        SettlerUplinkMount(k, accent);
        SettlerUplinkCapacitors(k, accent);
        SettlerUplinkCabinet(k, accent);
        SettlerUplinkRadiator(k);
        SettlerUplinkMast(k);
        SettlerUplinkGround(k);
    }

    /// <summary>The drum: a dark octagonal pedestal on four raked legs, a service ring with railings and a stair down to the south.</summary>
    private static void SettlerUplinkDrum(Kit k, Color accent)
    {
        Vector3 c = SettlerUplinkAxis;

        // Four raked legs on concrete footings, bolted down.
        for (int i = 0; i < 4; i++)
        {
            float a = (i * Mathf.Tau / 4) + (Mathf.Pi / 4);
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 foot = c + (dir * 0.78f);
            k.Bevel(foot.X - 0.12f, foot.Z - 0.12f, 0.24f, 0.24f, 0.07f, 0.05f, Palette.Concrete);
            k.BoltCircle(foot + new Vector3(0, 0.07f, 0), 0.085f, 4, Palette.Steel);
            k.Box(foot + new Vector3(0, 0.1f, 0), new Vector3(0.14f, 0.06f, 0.14f), SettlerUplinkHull, Yaw(-a));
            k.Rod(foot + new Vector3(0, 0.1f, 0), c + (dir * 0.42f) + new Vector3(0, 0.5f, 0), 0.05f, SettlerUplinkHull, 8);
            k.Rod(foot + new Vector3(0, 0.12f, 0), c + (dir * 0.44f) + new Vector3(0, 0.2f, 0), 0.03f, Palette.Steel, 6);
        }

        // Octagonal drum with a darker plinth band, seam bands and riveted seams at each corner.
        k.Cyl(c + new Vector3(0, 0.14f, 0), 0.4f, 0.1f, SettlerUplinkBlack, 0.42f, 8);
        k.Cyl(c + new Vector3(0, 0.24f, 0), 0.46f, SettlerUplinkDrumTop - 0.3f, SettlerUplinkHull, 0.44f, 8);
        k.Cyl(c + new Vector3(0, SettlerUplinkDrumTop - 0.06f, 0), 0.5f, 0.06f, Palette.Steel, 0.5f, 8);
        k.Cyl(c + new Vector3(0, 0.44f, 0), 0.465f, 0.03f, Palette.DarkIron, -1, 8);
        for (int i = 0; i < 8; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 8;
            Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 0.45f;
            k.Rivets(c + d + new Vector3(0, 0.28f, 0), c + d + new Vector3(0, 0.66f, 0), 4, 0.022f, Palette.Steel);
        }

        // Access hatch on the south face with a lamp above it.
        Vector3 hatch = c + new Vector3(0, 0.46f, 0.41f);
        k.Box(hatch, new Vector3(0.24f, 0.32f, 0.04f), SettlerUplinkBlack);
        k.Box(hatch + new Vector3(0, 0, 0.02f), new Vector3(0.2f, 0.28f, 0.02f), SettlerUplinkHull);
        k.Box(hatch + new Vector3(0.07f, 0, 0.035f), new Vector3(0.03f, 0.08f, 0.02f), SettlerUplinkAlloy);
        k.Rivets(hatch + new Vector3(-0.09f, -0.12f, 0.035f), hatch + new Vector3(-0.09f, 0.12f, 0.035f), 3, 0.022f, Palette.Steel);
        k.Ball(hatch + new Vector3(0, 0.21f, 0.03f), 0.026f, Palette.Glow(accent, ((int)(k.Phase * 16) % 8) < 4 ? 2.6f : 0.7f));

        // Service ring round the drum top with stanchions and a polished rail on the south half.
        Vector3 deck = c + new Vector3(0, SettlerUplinkDrumTop, 0);
        k.Cyl(deck - new Vector3(0, 0.04f, 0), 0.66f, 0.04f, SettlerUplinkHull, 0.66f, 24);
        k.Ring(deck, 0.64f, 0.68f, Palette.Steel);
        Vector3 prev = Vector3.Zero;
        for (int i = 0; i <= 6; i++)
        {
            float a = 0.25f + (i * 0.44f);
            Vector3 p = deck + new Vector3(Mathf.Cos(a) * 0.64f, 0, Mathf.Sin(a) * 0.64f);
            k.Rod(p, p + new Vector3(0, 0.18f, 0), 0.012f, Palette.Steel, 5);
            if (i > 0)
            {
                k.Rod(prev + new Vector3(0, 0.18f, 0), p + new Vector3(0, 0.18f, 0), 0.014f, SettlerUplinkAlloy, 5);
            }

            prev = p;
        }

        // Stair down the south-east to the ground.
        Vector3 top = c + new Vector3(0.52f, SettlerUplinkDrumTop, 0.5f);
        for (int i = 0; i < 6; i++)
        {
            float f = i / 6f;
            k.Box(top + new Vector3(f * 0.18f, -f * SettlerUplinkDrumTop, f * 0.66f), new Vector3(0.22f, 0.025f, 0.09f), i == 0 ? SettlerUplinkHull : SettlerUplinkAlloy);
        }

        foreach (float dx in new[] { -0.12f, 0.12f })
        {
            k.Rod(top + new Vector3(dx, 0, -0.02f), top + new Vector3(dx + 0.21f, -SettlerUplinkDrumTop, 0.78f), 0.018f, SettlerUplinkHull, 6);
            k.Rod(top + new Vector3(dx, 0.2f, -0.02f), top + new Vector3(dx + 0.21f, 0.2f - SettlerUplinkDrumTop, 0.78f), 0.012f, Palette.Steel, 5);
        }
    }

    /// <summary>The turntable, yoke and dish, slewing a little east and west once a loop and nodding twice.</summary>
    private static void SettlerUplinkMount(Kit k, Color accent)
    {
        float az = 0.45f + (0.2f * Mathf.Sin(k.Spin));
        float tilt = -0.32f + (0.04f * Mathf.Sin(2 * k.Spin));
        Kit t = k.Group(SettlerUplinkAxis + new Vector3(0, SettlerUplinkDrumTop, 0), Yaw(az));

        // Turntable: slewing ring with a copper drive ring and bolt circle.
        t.Cyl(Vector3.Zero, 0.46f, 0.08f, SettlerUplinkHull, 0.44f, 24);
        t.Ring(new Vector3(0, 0.04f, 0), 0.44f, 0.49f, Palette.Copper);
        t.BoltCircle(new Vector3(0, 0.08f, 0), 0.38f, 16, Palette.Steel);
        t.Cyl(new Vector3(0, 0.08f, 0), 0.3f, 0.1f, SettlerUplinkHull, 0.26f, 12);

        // Yoke: two heavy arms with bearing housings, braced to the turntable.
        foreach (float s in new[] { -1f, 1f })
        {
            float x = s * 0.5f;
            t.Bevel(x - 0.07f, -0.12f, 0.14f, 0.24f, SettlerUplinkYoke - 0.05f, 0.04f, SettlerUplinkHull, 0.06f);
            t.Rod(new Vector3(x * 0.5f, 0.12f, 0.18f), new Vector3(x, SettlerUplinkYoke - 0.12f, 0.08f), 0.025f, Palette.Steel, 6);
            t.Rod(new Vector3(x * 0.5f, 0.12f, -0.18f), new Vector3(x, SettlerUplinkYoke - 0.12f, -0.08f), 0.025f, Palette.Steel, 6);
            t.Rod(new Vector3(x - (s * 0.02f), SettlerUplinkYoke, 0), new Vector3(x + (s * 0.1f), SettlerUplinkYoke, 0), 0.11f, SettlerUplinkHull, 16);
            t.Rod(new Vector3(x + (s * 0.1f), SettlerUplinkYoke, 0), new Vector3(x + (s * 0.13f), SettlerUplinkYoke, 0), 0.075f, SettlerUplinkAlloy, 16);
            t.Rivets(new Vector3(x + (s * 0.075f), 0.1f, 0.13f), new Vector3(x + (s * 0.075f), SettlerUplinkYoke - 0.12f, 0.13f), 4, 0.022f, Palette.Steel);
        }

        // Elevation drive motor on the east arm.
        t.Cyl(new Vector3(0.66f, 0.12f, -0.05f), 0.07f, 0.22f, Palette.DarkIron, -1, 12);
        t.Ring(new Vector3(0.66f, 0.22f, -0.05f), 0.06f, 0.085f, Palette.Copper);
        t.Cable(new Vector3(0.66f, 0.34f, -0.05f), new Vector3(0.6f, SettlerUplinkYoke - 0.05f, 0.05f), 0.03f, Palette.Rubber);

        Kit d = t.Group(new Vector3(0, SettlerUplinkYoke, 0), Pitch(tilt));
        SettlerUplinkDish(d, accent);
    }

    /// <summary>The dish, built round its axis (local y): back truss and counterweight, segmented reflector, rim, and the plasma emitter on its feed struts.</summary>
    private static void SettlerUplinkDish(Kit d, Color accent)
    {
        float v = 0.08f;
        float rr = SettlerUplinkDishR, f = SettlerUplinkFocus;
        float Y(float r) => v + (r * r / (4 * f));

        // Hub and back truss.
        d.Rod(new Vector3(-0.5f, 0, 0), new Vector3(0.5f, 0, 0), 0.07f, Palette.Steel, 12);
        d.Cyl(new Vector3(0, -0.12f, 0), 0.2f, v + 0.14f, SettlerUplinkHull, 0.24f, 12);
        d.Box(new Vector3(0, -0.18f, -0.32f), new Vector3(0.42f, 0.18f, 0.22f), Palette.DarkIron);
        d.Rivets(new Vector3(-0.16f, -0.1f, -0.43f), new Vector3(0.16f, -0.1f, -0.43f), 4, 0.022f, Palette.Steel);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Tau / 8;
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            d.Rod(new Vector3(0, -0.1f, 0), (dir * rr * 0.98f) + new Vector3(0, Y(rr) - 0.04f, 0), 0.018f, SettlerUplinkHull, 6);
            d.Rod((dir * 0.5f) + new Vector3(0, Y(0.5f) - 0.06f, 0), (dir * rr * 0.98f) + new Vector3(0, Y(rr) - 0.04f, 0), 0.016f, Palette.Steel, 6);
        }

        // Reflector: four rings of tilted panels, with a few replaced (paler) ones.
        float[] edges = [0.16f, 0.38f, 0.58f, 0.78f, rr];
        int[] counts = [8, 12, 16, 20];
        for (int ring = 0; ring < 4; ring++)
        {
            float r0 = edges[ring], r1 = edges[ring + 1], rm = (r0 + r1) / 2;
            float slope = rm / (2 * f);
            int n = counts[ring];
            for (int i = 0; i < n; i++)
            {
                float a = (i + (ring * 0.5f)) * Mathf.Tau / n;
                Vector3 rad = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                Vector3 tan = new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a));
                Vector3 e = (rad + new Vector3(0, slope, 0)).Normalized();
                Basis b = new Basis(e, tan.Cross(e), tan);
                float len = (r1 - r0) * Mathf.Sqrt(1 + (slope * slope));
                float wide = Mathf.Tau * rm / n * 0.95f;
                bool spare = ((i * 7) + (ring * 3)) % 11 == 0;
                d.Box((rad * rm) + new Vector3(0, Y(rm), 0), new Vector3(len * 0.96f, 0.025f, wide), spare ? SettlerUplinkPanelNew : SettlerUplinkPanel, b);
            }
        }

        // Radial ribs over the panel joints and a polished rim.
        for (int i = 0; i < 8; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 8;
            Vector3 rad = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 prev = (rad * 0.16f) + new Vector3(0, Y(0.16f) + 0.02f, 0);
            foreach (float r in new[] { 0.48f, 0.78f, rr })
            {
                Vector3 p = (rad * r) + new Vector3(0, Y(r) + 0.02f, 0);
                d.Rod(prev, p, 0.014f, Palette.DarkIron, 5);
                prev = p;
            }
        }

        d.Ring(new Vector3(0, Y(rr) + 0.01f, 0), rr - 0.02f, rr + 0.025f, SettlerUplinkAlloy);
        d.Ring(new Vector3(0, Y(0.16f) + 0.01f, 0), 0.13f, 0.17f, Palette.Steel);
        for (int i = 0; i < 16; i++)
        {
            float a = i * Mathf.Tau / 16;
            d.Ball(new Vector3(Mathf.Cos(a) * rr, Y(rr) + 0.03f, Mathf.Sin(a) * rr), 0.024f, Palette.Steel);
        }

        // Feed struts from the rim to the emitter.
        float ey = v + f + 0.12f;
        for (int i = 0; i < 3; i++)
        {
            float a = (i * Mathf.Tau / 3) + (Mathf.Pi / 2);
            Vector3 rim = new Vector3(Mathf.Cos(a) * rr * 0.9f, Y(rr * 0.9f), Mathf.Sin(a) * rr * 0.9f);
            d.Rod(rim, new Vector3(Mathf.Cos(a) * 0.1f, ey - 0.05f, Mathf.Sin(a) * 0.1f), 0.02f, Palette.Steel, 6);
            d.Box(rim, new Vector3(0.06f, 0.05f, 0.06f), SettlerUplinkHull);
        }

        // The emitter: copper coils round a containment glass cell with the violet plasma core, a dark subreflector cap.
        float pulse = 0.5f + (0.5f * Mathf.Cos(d.Phase * Mathf.Tau * 4));
        d.Cyl(new Vector3(0, ey - 0.12f, 0), 0.11f, 0.08f, SettlerUplinkHull, 0.09f, 12);
        d.Cyl(new Vector3(0, ey - 0.04f, 0), 0.075f, 0.2f, Palette.ClearGlass, -1, 16);
        d.Cyl(new Vector3(0, ey - 0.03f, 0), 0.045f, 0.18f, Palette.Glow(SettlerUplinkPlasma, 2.5f + (2.5f * pulse)), -1, 12);
        foreach (float y in new[] { 0.0f, 0.07f, 0.14f })
        {
            d.Ring(new Vector3(0, ey - 0.02f + y, 0), 0.082f, 0.105f, Palette.Copper);
        }

        d.Cyl(new Vector3(0, ey + 0.2f, 0), 0.075f, 0.025f, SettlerUplinkAlloy, 0.06f, 12);
        d.Ball(new Vector3(0, ey + 0.11f, 0), 0.065f, Palette.Glow(SettlerUplinkPlasma, 3f + (3f * pulse)));
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            d.Rod(new Vector3(Mathf.Cos(a) * 0.07f, ey + 0.12f, Mathf.Sin(a) * 0.07f), new Vector3(Mathf.Cos(a) * 0.05f, ey + 0.2f, Mathf.Sin(a) * 0.05f), 0.012f, Palette.Steel, 4);
        }

        d.Light(new Vector3(0, ey + 0.05f, 0), SettlerUplinkPlasma, 1.8f, 1.2f + pulse);

        // A small amber status lamp on the rim.
        d.Ball(new Vector3(0, Y(rr) + 0.04f, rr), 0.028f, Palette.Glow(accent, ((int)(d.Phase * 16) % 4) < 2 ? 2.8f : 0.6f));
    }

    /// <summary>Three capacitor columns on a skid along the west side, wound with copper and topped with porcelain insulators; charge lamps climb them twice a loop.</summary>
    private static void SettlerUplinkCapacitors(Kit k, Color accent)
    {
        // Skid.
        foreach (float x in new[] { 0.18f, 0.6f })
        {
            k.Box(new Vector3(x, 0.05f, 1.05f), new Vector3(0.07f, 0.06f, 1.7f), Palette.DarkIron);
            foreach (float z in new[] { 0.3f, 1.05f, 1.8f })
            {
                k.Bevel(x - 0.07f, z - 0.07f, 0.14f, 0.14f, 0.03f, 0.03f, Palette.Concrete);
            }
        }

        k.Slab(0.12f, 0.24f, 0.54f, 1.62f, 0.05f, SettlerUplinkHull, 0.08f);
        float lead = k.Phase * 2 % 1;
        for (int i = 0; i < 3; i++)
        {
            Vector3 b = new Vector3(0.39f, 0.13f, 0.5f + (i * 0.55f));
            k.Cyl(b, 0.19f, 0.08f, SettlerUplinkHull, 0.17f, 16);
            k.Cyl(b + new Vector3(0, 0.08f, 0), 0.15f, 0.55f, Palette.DarkIron, -1, 16);
            for (int j = 0; j < 4; j++)
            {
                k.Ring(b + new Vector3(0, 0.18f + (j * 0.11f), 0), 0.145f, 0.17f, Palette.Copper);
            }

            k.Cyl(b + new Vector3(0, 0.63f, 0), 0.16f, 0.05f, SettlerUplinkHull, 0.13f, 16);
            k.BoltCircle(b + new Vector3(0, 0.68f, 0), 0.11f, 6, Palette.Steel);

            // Porcelain insulator stack with a terminal cap.
            for (int j = 0; j < 3; j++)
            {
                k.Cyl(b + new Vector3(0, 0.68f + (j * 0.06f), 0), 0.065f, 0.045f, SettlerUplinkPorcelain, 0.04f, 12);
            }

            k.Cyl(b + new Vector3(0, 0.86f, 0), 0.03f, 0.05f, Palette.Copper, -1, 8);

            // Charge lamp ladder on the south side of each column.
            for (int j = 0; j < 4; j++)
            {
                float f = j / 4f;
                bool lit = ((lead + 1 - f) % 1) < 0.5f;
                k.Box(b + new Vector3(0, 0.2f + (j * 0.1f), 0.16f), new Vector3(0.05f, 0.035f, 0.025f), lit ? Palette.Glow(accent, 2.4f) : Palette.Glow(accent, 0.5f));
            }

            // Bus bar between the terminals.
            if (i > 0)
            {
                k.Rod(b + new Vector3(0, 0.89f, -0.55f), b + new Vector3(0, 0.89f, 0), 0.016f, Palette.Copper, 6);
            }
        }

        // Feed from the bank to the drum: a copper bus on porcelain posts.
        Vector3 from = new Vector3(0.39f, 0.89f, 1.6f);
        k.Cable(from, SettlerUplinkAxis + new Vector3(-0.47f, 0.6f, 0.05f), 0.12f, Palette.Rubber);
        k.Cable(new Vector3(0.39f, 0.89f, 0.5f), SettlerUplinkAxis + new Vector3(-0.47f, 0.5f, -0.15f), 0.14f, Palette.Rubber);
        k.Box(SettlerUplinkAxis + new Vector3(-0.47f, 0.55f, -0.05f), new Vector3(0.06f, 0.22f, 0.3f), Palette.DarkIron);
    }

    /// <summary>The transmitter cabinet in the south-west: dark racks with amber screens, louvres, a whip aerial and a waveguide to the drum.</summary>
    private static void SettlerUplinkCabinet(Kit k, Color accent)
    {
        const float x0 = 0.12f, x1 = 1.12f, z0 = 2.2f, z1 = 2.84f;

        foreach (float x in new[] { x0 + 0.08f, x1 - 0.08f })
        {
            k.Box(new Vector3(x, 0.04f, (z0 + z1) / 2), new Vector3(0.08f, 0.06f, z1 - z0 + 0.1f), Palette.DarkIron);
        }

        k.Bevel(x0, z0, x1 - x0, z1 - z0, 0.5f, 0.05f, SettlerUplinkHull, 0.07f);
        k.Bevel(x0 - 0.02f, z0 - 0.02f, x1 - x0 + 0.04f, z1 - z0 + 0.04f, 0.04f, 0.06f, Palette.DarkIron, 0.57f);
        k.Clutter(x0 + 0.1f, z0 + 0.08f, x1 - x0 - 0.35f, z1 - z0 - 0.16f, 0.61f, 37, 9, SettlerUplinkHull);

        // Three rack doors on the south face, each with a lit screen and a handle.
        for (int i = 0; i < 3; i++)
        {
            float x = x0 + 0.17f + (i * 0.33f);
            Vector3 door = new Vector3(x, 0.32f, z1 + 0.01f);
            k.Box(door, new Vector3(0.29f, 0.44f, 0.02f), SettlerUplinkBlack);
            k.Box(door + new Vector3(0, 0, 0.01f), new Vector3(0.26f, 0.41f, 0.015f), SettlerUplinkHull);
            float flick = ((int)(k.Phase * 16) + (i * 3)) % 6 == 0 ? 1.2f : 2.2f;
            k.Box(door + new Vector3(0, 0.09f, 0.02f), new Vector3(0.18f, 0.1f, 0.01f), Palette.Glow(accent, flick));
            k.Vent(door + new Vector3(0, -0.1f, 0.02f), 0.18f, 0.12f, Vector3.Back, Palette.Steel);
            k.Box(door + new Vector3(0.1f, 0.02f, 0.03f), new Vector3(0.025f, 0.08f, 0.02f), SettlerUplinkAlloy);
            k.Rivets(door + new Vector3(-0.115f, -0.18f, 0.02f), door + new Vector3(-0.115f, 0.18f, 0.02f), 3, 0.022f, Palette.Steel);
        }

        k.Light(new Vector3(0.62f, 0.4f, z1 + 0.2f), accent, 0.8f, 0.35f);

        // West louvres.
        k.Vent(new Vector3(x0 - 0.005f, 0.32f, (z0 + z1) / 2), 0.36f, 0.24f, Vector3.Left, Palette.Steel);

        // Whip aerial and junction box on the roof.
        k.Box(new Vector3(x1 - 0.16f, 0.66f, z0 + 0.2f), new Vector3(0.16f, 0.1f, 0.14f), Palette.DarkIron);
        k.Rod(new Vector3(x1 - 0.16f, 0.71f, z0 + 0.2f), new Vector3(x1 - 0.16f, 1.35f, z0 + 0.2f), 0.012f, Palette.Steel, 5);
        k.Ball(new Vector3(x1 - 0.16f, 1.36f, z0 + 0.2f), 0.024f, SettlerUplinkPorcelain);

        // Waveguide: a copper rectangular run from the cabinet roof up to the drum.
        Vector3 a = new Vector3(x1 - 0.3f, 0.6f, z0 + 0.12f);
        Vector3 b = new Vector3(x1 - 0.3f, 0.6f, z0 - 0.3f);
        Vector3 c = SettlerUplinkAxis + new Vector3(-0.3f, 0.6f, 0.32f);
        k.Pipe(0.04f, Palette.Copper, new Vector3(x1 - 0.3f, 0.6f, z0 + 0.3f), a, b, c);
        k.Box(b, new Vector3(0.1f, 0.1f, 0.1f), SettlerUplinkHull);
        k.Rod(b, new Vector3(b.X, 0, b.Z), 0.025f, Palette.Steel, 6);
        k.Bevel(b.X - 0.07f, b.Z - 0.07f, 0.14f, 0.14f, 0.04f, 0.03f, Palette.Concrete);
    }

    /// <summary>The radiator stack in the south-east: steel fins on a dark frame, giving off a haze while it works.</summary>
    private static void SettlerUplinkRadiator(Kit k)
    {
        const float x0 = 2.5f, x1 = 2.92f, z0 = 1.95f, z1 = 2.9f;

        foreach (float z in new[] { z0 + 0.05f, z1 - 0.05f })
        {
            foreach (float x in new[] { x0 + 0.04f, x1 - 0.04f })
            {
                k.Bevel(x - 0.05f, z - 0.05f, 0.1f, 0.1f, 0.03f, 0.02f, Palette.Concrete);
                k.Box(new Vector3(x, 0.45f, z), new Vector3(0.05f, 0.84f, 0.05f), SettlerUplinkHull);
            }
        }

        k.Slab(x0, z0, x1 - x0, z1 - z0, 0.06f, SettlerUplinkHull, 0.12f);
        foreach (float x in new[] { x0 + 0.02f, x1 - 0.02f })
        {
            k.Box(new Vector3(x, 0.86f, (z0 + z1) / 2), new Vector3(0.04f, 0.04f, z1 - z0), SettlerUplinkHull);
        }

        for (int i = 0; i < 9; i++)
        {
            float z = z0 + 0.1f + (i * 0.095f);
            k.Box(new Vector3((x0 + x1) / 2, 0.5f, z), new Vector3(x1 - x0 - 0.06f, 0.66f, 0.022f), i % 4 == 2 ? Palette.Copper : Palette.Steel);
        }

        k.Rivets(new Vector3(x0, 0.9f, z1 - 0.02f), new Vector3(x1, 0.9f, z1 - 0.02f), 4, 0.022f, Palette.Steel);

        // Coolant loop to the drum.
        k.Pipe(0.035f, Palette.Steel, new Vector3(x0, 0.3f, z0 + 0.15f), new Vector3(x0 - 0.2f, 0.3f, z0 + 0.15f), SettlerUplinkAxis + new Vector3(0.4f, 0.3f, 0.32f));
        k.Pipe(0.035f, Palette.Steel, new Vector3(x0, 0.2f, z0 + 0.3f), new Vector3(x0 - 0.3f, 0.2f, z0 + 0.3f), SettlerUplinkAxis + new Vector3(0.28f, 0.2f, 0.4f));
        k.Valve(new Vector3(x0 - 0.2f, 0.33f, z0 + 0.15f), Palette.Yellow);
        k.Gauge(new Vector3(x0 - 0.1f, 0.0f, z1 - 0.1f));
    }

    /// <summary>The aerial mast in the north-east: a slim braced tower with cross-arms and a red beacon.</summary>
    private static void SettlerUplinkMast(Kit k)
    {
        Vector3 b = new Vector3(2.75f, 0, 0.3f);
        const float h = 2.75f;
        k.Bevel(b.X - 0.13f, b.Z - 0.13f, 0.26f, 0.26f, 0.06f, 0.04f, Palette.Concrete);
        Vector3[] feet = [new Vector3(-0.09f, 0.06f, -0.09f), new Vector3(0.09f, 0.06f, -0.09f), new Vector3(0.09f, 0.06f, 0.09f), new Vector3(-0.09f, 0.06f, 0.09f)];
        for (int i = 0; i < 4; i++)
        {
            Vector3 top = feet[i] * 0.3f;
            k.Rod(b + feet[i], b + top + new Vector3(0, h - 0.3f, 0), 0.016f, SettlerUplinkHull, 6);
            k.Ball(b + feet[i], 0.024f, Palette.Steel);
            Vector3 nxt = feet[(i + 1) % 4];
            for (int j = 0; j < 4; j++)
            {
                float f0 = j / 4f, f1 = (j + 1) / 4f;
                Vector3 p0 = feet[i].Lerp(feet[i] * 0.3f, f0) + new Vector3(0, f0 * (h - 0.36f), 0);
                Vector3 p1 = nxt.Lerp(nxt * 0.3f, f1) + new Vector3(0, f1 * (h - 0.36f), 0);
                k.Rod(b + p0, b + p1, 0.009f, Palette.Steel, 4);
            }
        }

        k.Rod(b + new Vector3(0, h - 0.32f, 0), b + new Vector3(0, h, 0), 0.014f, Palette.Steel, 6);
        foreach (float y in new[] { 1.7f, 2.2f })
        {
            k.Rod(b + new Vector3(-0.2f, y, 0), b + new Vector3(0.2f, y, 0), 0.012f, SettlerUplinkAlloy, 5);
            k.Ball(b + new Vector3(-0.2f, y, 0), 0.026f, SettlerUplinkPorcelain);
            k.Ball(b + new Vector3(0.2f, y, 0), 0.026f, SettlerUplinkPorcelain);
        }

        bool on = ((int)(k.Phase * 16) % 8) < 2;
        k.Ball(b + new Vector3(0, h + 0.03f, 0), 0.035f, Palette.Glow(new Color(1f, 0.3f, 0.22f), on ? 4f : 0.7f));

        // Guy wires and a cable down to the cabinet side.
        k.Cable(b + new Vector3(0, 1.4f, 0), b + new Vector3(-0.5f, 0.02f, 0.3f), 0.03f, Palette.DarkIron);
        k.Cable(b + new Vector3(0, 1.4f, 0), b + new Vector3(0.18f, 0.02f, 0.55f), 0.02f, Palette.DarkIron);
        k.Cable(b + new Vector3(0, 0.5f, 0), SettlerUplinkAxis + new Vector3(0.45f, 0.45f, -0.2f), 0.12f, Palette.Rubber);
    }

    /// <summary>Ground fittings: a spare reflector panel on blocks, cable trays and a charge-cell crate.</summary>
    private static void SettlerUplinkGround(Kit k)
    {
        // Spare panel resting on two blocks near the stair.
        k.Box(new Vector3(1.9f, 0.04f, 2.72f), new Vector3(0.08f, 0.06f, 0.2f), Palette.Timber);
        k.Box(new Vector3(2.25f, 0.04f, 2.72f), new Vector3(0.08f, 0.06f, 0.2f), Palette.Timber);
        k.Box(new Vector3(2.08f, 0.085f, 2.72f), new Vector3(0.46f, 0.025f, 0.26f), SettlerUplinkPanelNew, Yaw(0.08f));

        // Charge-cell crate by the capacitor bank.
        k.Slab(0.72f, 1.85f, 0.26f, 0.22f, 0.16f, SettlerUplinkHull, 0.0f);
        for (int i = 0; i < 3; i++)
        {
            k.Cyl(new Vector3(0.78f + (i * 0.07f), 0.16f, 1.96f), 0.025f, 0.05f, Palette.Copper, -1, 8);
        }

        // Cable tray along the north edge.
        k.Box(new Vector3(1.6f, 0.03f, 0.12f), new Vector3(1.6f, 0.04f, 0.08f), Palette.DarkIron);
        k.Rivets(new Vector3(0.9f, 0.055f, 0.12f), new Vector3(2.3f, 0.055f, 0.12f), 6, 0.022f, Palette.Steel);
    }
}
