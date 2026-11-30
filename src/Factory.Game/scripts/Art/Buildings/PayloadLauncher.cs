using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Payload Launcher: an elevated electromagnetic coilgun on a slewing turntable, fed from a payload magazine and fired by a capacitor bank.</summary>
    private static ModelDef PayloadLauncherModel => new("payload-launcher", 3, 3, 3.0f, PayloadLauncherBuild, Frames: 16, Fps: 10, Glows: true, Reach: 1.5f, Puffs: [(new Vector3(2.18f, 2.8f, 0.35f), Emit.Vapor)]);

    /// <summary>The trunnion axis (east-west) the barrel elevates about.</summary>
    private static readonly Vector3 _payloadLauncherPivot = new Vector3(1.45f, 1.08f, 1.5f);

    /// <summary>Centre of the turntable on the ground.</summary>
    private static readonly Vector3 _payloadLauncherTable = new Vector3(1.45f, 0, 1.45f);

    /// <summary>Centre of the payload magazine on the ground.</summary>
    private static readonly Vector3 _payloadLauncherMag = new Vector3(0.52f, 0, 2.44f);

    /// <summary>Barrel elevation tilt (about X); the barrel is built along local +Y and points north and up.</summary>
    private const float PayloadLauncherTilt = -0.7f;

    /// <summary>Turntable slew: the barrel is trained to the north-east.</summary>
    private const float PayloadLauncherAzimuth = -0.55f;

    /// <summary>A kit for the slewing upper works: still in model coordinates, but turned about the turntable's axis.</summary>
    private static Kit PayloadLauncherTop(Kit k)
    {
        Basis r = Yaw(PayloadLauncherAzimuth);

        return k.Group(_payloadLauncherTable - (r * _payloadLauncherTable), r);
    }

    /// <summary>The breech end of the barrel in model coordinates, where payloads are loaded.</summary>
    private static Vector3 PayloadLauncherBreech()
    {
        Vector3 local = _payloadLauncherPivot + (Pitch(PayloadLauncherTilt) * new Vector3(0, -0.62f, 0));

        return (Yaw(PayloadLauncherAzimuth) * (local - _payloadLauncherTable)) + _payloadLauncherTable;
    }

    /// <summary>Stellar dark hull: deep grey composite with pale worn edges.</summary>
    private static Material PayloadLauncherHull => Palette.Weathered(new Color(0.2f, 0.185f, 0.165f), 0.5f, 0.4f, rust: 0.05f, grime: 0.45f, streaks: 0.35f, wear: 0.75f, panel: 0.5f, wearColor: new Color(0.66f, 0.66f, 0.64f));

    /// <summary>Porcelain for insulators: the pale glints of the electrical gear.</summary>
    private static Material PayloadLauncherPorcelain => Palette.Weathered(new Color(0.8f, 0.78f, 0.73f), 0.05f, 0.3f, rust: 0f, grime: 0.3f, streaks: 0.3f, wear: 0.2f);

    /// <summary>Polished steel for the worked edges: collars, rails, lips and lids that catch the sun.</summary>
    private static Material PayloadLauncherPolished => Palette.Weathered(new Color(0.84f, 0.83f, 0.8f), 0.8f, 0.18f, rust: 0f, grime: 0.2f, streaks: 0.15f, wear: 0.4f, wearColor: new Color(0.95f, 0.94f, 0.92f));

    /// <summary>The violet plasma light of the coils.</summary>
    private static readonly Color _payloadLauncherViolet = new Color(0.7f, 0.42f, 1f);

    /// <summary>A whole-loop frame index, 0–15.</summary>
    private static int PayloadLauncherFrame(Kit k) => Mathf.RoundToInt(k.Phase * 16) % 16;

    private static void PayloadLauncherBuild(Kit k, Color accent)
    {
        Material hole = Palette.Paint(new Color(0.04f, 0.035f, 0.03f), 0, 1);

        PayloadLauncherTurntable(k, accent);
        PayloadLauncherBarrel(k, accent, hole);
        PayloadLauncherCapacitors(k, accent);
        PayloadLauncherRadiator(k, accent);
        PayloadLauncherMagazine(k, accent, hole);
        PayloadLauncherControls(k, accent);
        PayloadLauncherMast(k, accent);
    }

    /// <summary>The slewing turntable on footings, the trunnion yoke and the elevation rams.</summary>
    private static void PayloadLauncherTurntable(Kit k, Color accent)
    {
        Material hull = PayloadLauncherHull;
        Vector3 t = _payloadLauncherTable;

        // Eight concrete footings with steel pedestals and anchor bolts under the ring.
        for (int i = 0; i < 8; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 8;
            Vector3 f = t + new Vector3(Mathf.Cos(a) * 0.72f, 0, Mathf.Sin(a) * 0.72f);
            k.Cyl(f, 0.11f, 0.05f, Palette.Concrete, 0.1f, 8);
            k.Cyl(f + new Vector3(0, 0.05f, 0), 0.06f, 0.08f, Palette.DarkIron, 0.05f, 8);
            k.BoltCircle(f + new Vector3(0, 0.05f, 0), 0.085f, 4, Palette.Steel);
        }

        // Base race, slewing gear teeth, deck.
        k.Cyl(t + new Vector3(0, 0.1f, 0), 0.8f, 0.07f, Palette.DarkIron, -1, 36);
        for (int i = 0; i < 40; i++)
        {
            float a = i * Mathf.Tau / 40;
            k.Box(t + new Vector3(Mathf.Cos(a) * 0.8f, 0.2f, Mathf.Sin(a) * 0.8f), new Vector3(0.04f, 0.06f, 0.03f), Palette.Steel, Yaw(-a));
        }

        k.Cyl(t + new Vector3(0, 0.17f, 0), 0.78f, 0.06f, hull, -1, 36);
        k.Cyl(t + new Vector3(0, 0.23f, 0), 0.72f, 0.07f, hull, 0.7f, 36);
        k.BoltCircle(t + new Vector3(0, 0.3f, 0), 0.64f, 18, Palette.Steel);
        k.Ring(t + new Vector3(0, 0.23f, 0), 0.73f, 0.77f, PayloadLauncherPolished);

        // Slew drive motors on the deck edge (west and east), pinions into the gear.
        foreach (float sx in new[] { -1f, 1f })
        {
            Vector3 m = t + new Vector3(sx * 0.6f, 0.3f, 0.38f);
            k.Cyl(m, 0.08f, 0.2f, Palette.Steel, -1, 14);
            k.Cyl(m + new Vector3(0, 0.2f, 0), 0.09f, 0.04f, hull, -1, 14);
            for (int i = 0; i < 3; i++)
            {
                k.Ring(m + new Vector3(0, 0.05f + (i * 0.05f), 0), 0.075f, 0.095f, Palette.DarkIron);
            }

            k.Box(m + new Vector3(0, 0.25f, 0), new Vector3(0.05f, 0.03f, 0.05f), Palette.Glow(accent, 1.6f));
        }

        // Deck plates and a hatch.
        k.Slab(1.0f, 1.86f, 0.3f, 0.22f, 0.02f, hull, 0.3f);
        k.Rivets(new Vector3(1.03f, 0.33f, 2.06f), new Vector3(1.27f, 0.33f, 2.06f), 4, 0.022f, Palette.Steel);
        k.Slab(1.65f, 0.72f, 0.32f, 0.24f, 0.02f, hull, 0.3f);

        // Trunnion yoke: two heavy cheek plates rising to the axle bearings.
        Vector3 p = _payloadLauncherPivot;
        Kit top = PayloadLauncherTop(k);
        foreach (float sx in new[] { -1f, 1f })
        {
            float x = p.X + (sx * 0.34f);
            top.Box(new Vector3(x, 0.55f, p.Z + 0.05f), new Vector3(0.1f, 0.5f, 0.72f), hull);
            top.Box(new Vector3(x, 0.92f, p.Z), new Vector3(0.1f, 0.3f, 0.4f), hull);
            top.Box(new Vector3(x, 0.66f, p.Z + 0.42f), new Vector3(0.08f, 0.5f, 0.07f), hull, Pitch(0.45f));
            top.Box(new Vector3(x, 0.66f, p.Z - 0.36f), new Vector3(0.08f, 0.5f, 0.07f), hull, Pitch(-0.45f));

            // Bearing housing, bolt ring and a polished cap.
            float ox = x + (sx * 0.06f);
            top.Rod(new Vector3(x, p.Y, p.Z), new Vector3(ox + (sx * 0.04f), p.Y, p.Z), 0.16f, hull, 20);
            top.Rod(new Vector3(ox, p.Y, p.Z), new Vector3(ox + (sx * 0.06f), p.Y, p.Z), 0.08f, PayloadLauncherPolished, 14);
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.Tau / 8;
                top.Ball(new Vector3(ox + (sx * 0.045f), p.Y + (Mathf.Sin(a) * 0.125f), p.Z + (Mathf.Cos(a) * 0.125f)), 0.022f, Palette.Steel);
            }

            top.Rivets(new Vector3(x + (sx * 0.055f), 0.38f, p.Z + 0.36f), new Vector3(x + (sx * 0.055f), 0.38f, p.Z - 0.26f), 5, 0.022f, Palette.Steel);
            top.Rivets(new Vector3(x + (sx * 0.055f), 0.72f, p.Z + 0.36f), new Vector3(x + (sx * 0.055f), 0.72f, p.Z - 0.26f), 5, 0.022f, Palette.Steel);

            // Elevation ram from the deck to the barrel's belly: yellow cylinder, polished rod.
            Vector3 foot = new Vector3(p.X + (sx * 0.18f), 0.32f, 0.86f);
            Vector3 head = new Vector3(p.X + (sx * 0.18f), 1.56f, 0.86f);
            top.Box(foot, new Vector3(0.1f, 0.06f, 0.12f), hull);
            top.Rod(foot, foot.Lerp(head, 0.55f), 0.05f, Palette.Yellow, 12);
            top.Rod(foot.Lerp(head, 0.5f), head, 0.026f, Palette.Steel, 10);
            top.Ring(foot.Lerp(head, 0.55f), 0.04f, 0.065f, hull);
        }

        // Copper bus from the yoke foot into the breech, under the barrel.
        k.Pipe(0.03f, Palette.Copper, new Vector3(0.72f, 0.42f, 1.18f), new Vector3(1.06f, 0.42f, 1.18f), new Vector3(1.06f, 0.42f, 1.5f));
    }

    /// <summary>The coilgun barrel: copper coil packs between steel containment collars, violet plasma between them, a flared muzzle.</summary>
    private static void PayloadLauncherBarrel(Kit k, Color accent, Material hole)
    {
        Material hull = PayloadLauncherHull;
        int frame = PayloadLauncherFrame(k);
        float phase = k.Phase;

        // Fire at frame 12; the shot climbs the coils over frames 9–12; recoil after.
        float recoil = frame == 12 ? 0.07f : frame == 13 ? 0.05f : frame == 14 ? 0.025f : 0f;
        Vector3 axis = Pitch(PayloadLauncherTilt) * Vector3.Up;
        Kit g = PayloadLauncherTop(k).Group(_payloadLauncherPivot - (axis * recoil), Pitch(PayloadLauncherTilt));

        // Core tube and the breech block.
        g.Cyl(new Vector3(0, -0.7f, 0), 0.15f, 2.6f, hull, 0.13f, 20);
        g.Box(new Vector3(0, -0.56f, 0), new Vector3(0.44f, 0.32f, 0.44f), hull);
        g.Box(new Vector3(0, -0.56f, 0.225f), new Vector3(0.28f, 0.2f, 0.02f), Palette.Steel);
        g.Box(new Vector3(0, -0.56f, 0.24f), new Vector3(0.22f, 0.14f, 0.01f), hole);
        g.Box(new Vector3(0, -0.56f, 0.245f), new Vector3(0.2f, 0.12f, 0.012f), hull);
        g.Rivets(new Vector3(-0.18f, -0.42f, 0.225f), new Vector3(0.18f, -0.42f, 0.225f), 5, 0.022f, Palette.Steel);
        g.Rivets(new Vector3(-0.18f, -0.7f, 0.225f), new Vector3(0.18f, -0.7f, 0.225f), 5, 0.022f, Palette.Steel);
        g.Box(new Vector3(0.16f, -0.56f, 0.25f), new Vector3(0.04f, 0.04f, 0.02f), Palette.Glow(accent, 1.8f));
        g.Cyl(new Vector3(0, -0.76f, 0), 0.12f, 0.06f, Palette.Steel, -1, 16);

        // Coil packs with plasma gaps; the pulse lights them in turn from breech to muzzle.
        const int coils = 9;
        float pulse = phase >= 0.55f && phase < 0.8f ? (phase - 0.55f) / 0.2f * coils : -9f;
        float charge = phase < 0.55f ? phase / 0.55f : 0f;
        StandardMaterial3D bright = Palette.Glow(_payloadLauncherViolet, 3f);
        StandardMaterial3D mid = Palette.Glow(_payloadLauncherViolet, 1.2f);
        StandardMaterial3D low = Palette.Dim(Palette.Glow(_payloadLauncherViolet, 2f));
        for (int i = 0; i < coils; i++)
        {
            float y = -0.24f + (i * 0.2f);
            g.Ring(new Vector3(0, y, 0), 0.15f, 0.26f, Palette.Copper);
            g.Ring(new Vector3(0, y + 0.05f, 0), 0.15f, 0.24f, Palette.Copper);
            Material gap = Mathf.Abs(i - pulse) < 1.6f ? bright : charge > 0.6f || (charge > 0.2f && i % 2 == 0) ? mid : low;
            g.Cyl(new Vector3(0, y + 0.1f, 0), 0.19f, 0.03f, gap, -1, 20);
        }

        // Steel containment collars, each with its bolt ring.
        foreach (float y in new[] { -0.36f, 0.56f, 1.58f })
        {
            g.Cyl(new Vector3(0, y, 0), 0.3f, 0.08f, PayloadLauncherPolished, -1, 24);
            g.Cyl(new Vector3(0, y + 0.08f, 0), 0.27f, 0.02f, hull, -1, 24);
            for (int i = 0; i < 10; i++)
            {
                float a = i * Mathf.Tau / 10;
                g.Ball(new Vector3(Mathf.Cos(a) * 0.28f, y + 0.09f, Mathf.Sin(a) * 0.28f), 0.022f, Palette.Steel);
            }
        }

        // Four guide rails at the diagonals, the visible top spine with copper bus bars and accent lamps.
        foreach ((float rx, float rz) in new[] { (0.2f, 0.2f), (-0.2f, 0.2f), (0.2f, -0.2f), (-0.2f, -0.2f) })
        {
            g.Rod(new Vector3(rx, -0.36f, rz), new Vector3(rx * 0.9f, 1.66f, rz * 0.9f), 0.024f, PayloadLauncherPolished, 8);
        }

        g.Box(new Vector3(0, 0.62f, 0.3f), new Vector3(0.1f, 1.9f, 0.04f), hull);
        foreach (float x in new[] { -0.08f, 0.08f })
        {
            g.Rod(new Vector3(x, -0.3f, 0.3f), new Vector3(x, 1.56f, 0.3f), 0.022f, Palette.Copper, 8);
        }

        foreach (float y in new[] { 0.1f, 1.1f })
        {
            g.Box(new Vector3(0, y, 0.33f), new Vector3(0.06f, 0.06f, 0.03f), Palette.Glow(accent, 1.8f));
        }

        // Muzzle: a flared crown with slotted brake and a lip of polished steel; it glows after the shot.
        g.Cyl(new Vector3(0, 1.66f, 0), 0.2f, 0.3f, hull, 0.27f, 20);
        for (int i = 0; i < 6; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 6;
            g.Box(new Vector3(Mathf.Cos(a) * 0.235f, 1.8f, Mathf.Sin(a) * 0.235f), new Vector3(0.05f, 0.14f, 0.03f), hole, Yaw(-a + (Mathf.Pi / 2)));
        }

        g.Ring(new Vector3(0, 1.96f, 0), 0.22f, 0.29f, PayloadLauncherPolished);
        Material mouth = frame == 12 ? Palette.Glow(new Color(0.92f, 0.85f, 1f), 4f) : frame == 13 ? bright : low;
        g.Cyl(new Vector3(0, 1.9f, 0), 0.2f, 0.05f, mouth, -1, 20);
        if (frame is 12 or 13)
        {
            g.Ball(new Vector3(0, 2.06f, 0), frame == 12 ? 0.14f : 0.09f, Palette.Glow(new Color(0.85f, 0.7f, 1f), frame == 12 ? 3f : 1.6f));
            g.Light(new Vector3(0, 2.15f, 0.2f), _payloadLauncherViolet, 2.2f, frame == 12 ? 2.6f : 1.2f);
        }

        if (pulse > 0 && pulse < coils)
        {
            g.Light(new Vector3(0, -0.24f + (pulse * 0.2f), 0.4f), _payloadLauncherViolet, 1.4f, 1.4f);
        }

        // Cable loom along the belly from the breech.
        g.Rod(new Vector3(0, -0.4f, -0.24f), new Vector3(0, 1.5f, -0.24f), 0.035f, Palette.Rubber, 8);
    }

    /// <summary>The capacitor bank in the west: three tall wound cans on a skid, porcelain bushings, a charge column.</summary>
    private static void PayloadLauncherCapacitors(Kit k, Color accent)
    {
        Material hull = PayloadLauncherHull;
        int frame = PayloadLauncherFrame(k);

        // Skid on footings.
        foreach (float x in new[] { 0.14f, 0.5f })
        {
            k.Slab(x - 0.05f, 0.14f, 0.1f, 1.44f, 0.08f, Palette.DarkIron);
            foreach (float z in new[] { 0.22f, 0.86f, 1.5f })
            {
                k.Slab(x - 0.08f, z - 0.07f, 0.16f, 0.14f, 0.03f, Palette.Concrete);
                k.Cyl(new Vector3(x, 0.08f, z), 0.024f, 0.02f, Palette.Steel, -1, 6);
            }
        }

        k.Slab(0.08f, 0.16f, 0.5f, 1.4f, 0.04f, hull, 0.08f);

        float[] heights = [1.0f, 1.18f, 0.9f];
        for (int c = 0; c < 3; c++)
        {
            Vector3 b = new Vector3(0.32f, 0.12f, 0.4f + (c * 0.47f));
            float h = heights[c];
            k.Cyl(b, 0.2f, h, hull, -1, 20);
            k.Cyl(b + new Vector3(0, 0.18f, 0), 0.21f, h - 0.36f, Palette.Copper, -1, 20);
            for (int i = 0; i < 5; i++)
            {
                k.Ring(b + new Vector3(0, 0.24f + (i * (h - 0.48f) / 4), 0), 0.2f, 0.235f, hull);
            }

            k.Cyl(b + new Vector3(0, h, 0), 0.21f, 0.05f, PayloadLauncherPolished, 0.19f, 20);
            k.BoltCircle(b + new Vector3(0, h + 0.05f, 0), 0.16f, 8, Palette.Steel);

            // Porcelain bushing stack and a copper terminal.
            Vector3 top = b + new Vector3(0.04f, h + 0.05f, 0);
            for (int i = 0; i < 4; i++)
            {
                k.Cyl(top + new Vector3(0, i * 0.055f, 0), 0.06f, 0.035f, PayloadLauncherPorcelain, 0.045f, 12);
                k.Cyl(top + new Vector3(0, (i * 0.055f) + 0.035f, 0), 0.035f, 0.02f, PayloadLauncherPorcelain, -1, 10);
            }

            k.Ball(top + new Vector3(0, 0.25f, 0), 0.04f, Palette.Copper);
        }

        // Bus bars from the terminals over to the yoke.
        k.Cable(new Vector3(0.36f, 1.42f, 0.4f), new Vector3(0.36f, 1.6f, 0.87f), 0.05f, Palette.Copper);
        k.Cable(new Vector3(0.36f, 1.6f, 0.87f), new Vector3(0.36f, 1.32f, 1.34f), 0.05f, Palette.Copper);
        k.Cable(new Vector3(0.36f, 1.32f, 1.34f), new Vector3(1.0f, 0.95f, 1.5f), 0.2f, Palette.Rubber);
        k.Cable(new Vector3(0.36f, 1.6f, 0.87f), new Vector3(1.0f, 1.0f, 1.34f), 0.28f, Palette.Rubber);

        // Charge column on the south can: lamps fill as the bank charges, then empty when it fires.
        int lit = frame < 9 ? (frame + 1) / 2 : frame == 9 || frame == 10 ? 5 : 0;
        Vector3 col = new Vector3(0.32f, 0.3f, 1.55f);
        k.Box(col + new Vector3(0, 0.18f, 0), new Vector3(0.12f, 0.42f, 0.03f), Palette.DarkIron);
        for (int i = 0; i < 5; i++)
        {
            Material m = i < lit ? Palette.Glow(accent, 2f) : Palette.Paint(new Color(0.1f, 0.12f, 0.12f), 0.1f, 0.5f);
            k.Box(col + new Vector3(0, 0.02f + (i * 0.08f), 0.02f), new Vector3(0.08f, 0.05f, 0.02f), m);
        }

        if (lit > 0)
        {
            k.Light(col + new Vector3(0, 0.25f, 0.2f), accent, 0.8f, 0.3f + (lit * 0.08f));
        }

        // Hazard plate on the skid end and a ground strap.
        k.Box(new Vector3(0.32f, 0.2f, 1.59f), new Vector3(0.3f, 0.08f, 0.02f), Palette.Hazard);
        k.Cable(new Vector3(0.12f, 0.15f, 1.5f), new Vector3(0.05f, 0.01f, 1.7f), 0.02f, Palette.Copper);
    }

    /// <summary>The coolant radiator in the east: a finned stack with a fan, copper lines to the barrel's yoke.</summary>
    private static void PayloadLauncherRadiator(Kit k, Color accent)
    {
        Material hull = PayloadLauncherHull;
        const float x0 = 2.55f, x1 = 2.93f, z0 = 0.2f, z1 = 1.5f;

        foreach (float z in new[] { z0 + 0.06f, z1 - 0.06f })
        {
            foreach (float x in new[] { x0 + 0.04f, x1 - 0.04f })
            {
                k.Slab(x - 0.06f, z - 0.06f, 0.12f, 0.12f, 0.04f, Palette.Concrete);
                k.Slab(x - 0.025f, z - 0.025f, 0.05f, 0.05f, 0.82f, hull, 0.04f);
            }
        }

        k.Slab(x0, z0, x1 - x0, z1 - z0, 0.06f, hull, 0.14f);
        k.Slab(x0, z0, x1 - x0, z1 - z0, 0.05f, hull, 0.78f);
        for (int i = 0; i < 15; i++)
        {
            float z = z0 + 0.08f + (i * 0.08f);
            k.Box(new Vector3((x0 + x1) / 2, 0.48f, z), new Vector3(x1 - x0 - 0.04f, 0.58f, 0.022f), i % 4 == 0 ? Palette.Steel : Palette.DarkIron);
        }

        k.Rivets(new Vector3(x0 + 0.04f, 0.84f, z1 + 0.005f), new Vector3(x1 - 0.04f, 0.84f, z1 + 0.005f), 4, 0.022f, Palette.Steel);

        // Fan housing on top, blades turning twice a loop.
        Vector3 f = new Vector3((x0 + x1) / 2, 0.83f, 0.6f);
        k.Cyl(f, 0.17f, 0.08f, hull, -1, 20);
        k.Ring(f + new Vector3(0, 0.08f, 0), 0.15f, 0.18f, PayloadLauncherPolished);
        Kit fan = k.Group(f + new Vector3(0, 0.07f, 0), Yaw(k.Spin * 2));
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            fan.Box(new Vector3(Mathf.Cos(a) * 0.075f, 0, Mathf.Sin(a) * 0.075f), new Vector3(0.13f, 0.012f, 0.045f), Palette.Steel, Yaw(-a) * Roll(0.3f));
        }

        fan.Cyl(new Vector3(0, -0.01f, 0), 0.035f, 0.03f, hull, -1, 10);
        k.Rod(f + new Vector3(-0.17f, 0.09f, 0), f + new Vector3(0.17f, 0.09f, 0), 0.01f, Palette.Steel, 5);
        k.Rod(f + new Vector3(0, 0.09f, -0.17f), f + new Vector3(0, 0.09f, 0.17f), 0.01f, Palette.Steel, 5);

        // Header tanks and coolant lines (copper) to the yoke, flow rings in the accent.
        k.Rod(new Vector3(x0 + 0.02f, 0.92f, 1.0f), new Vector3(x0 + 0.02f, 0.92f, 1.44f), 0.06f, Palette.Steel, 14);
        k.Valve(new Vector3(x1 - 0.1f, 0.83f, 1.25f), Palette.Copper);
        k.Gauge(new Vector3(x1 - 0.12f, 0.83f, 1.05f));
        k.Pipe(0.035f, Palette.Copper, new Vector3(x0, 0.3f, 1.2f), new Vector3(2.3f, 0.3f, 1.2f), new Vector3(2.0f, 0.42f, 1.36f), new Vector3(1.86f, 0.62f, 1.46f));
        k.Pipe(0.035f, Palette.Copper, new Vector3(x0, 0.4f, 0.8f), new Vector3(2.28f, 0.4f, 0.8f), new Vector3(2.0f, 0.55f, 1.2f), new Vector3(1.86f, 0.78f, 1.3f));
        k.Ring(new Vector3(2.42f, 0.3f, 1.2f), 0.033f, 0.05f, Palette.Glow(accent, 1.3f), Roll(Mathf.Pi / 2));
        k.Ring(new Vector3(2.42f, 0.4f, 0.8f), 0.033f, 0.05f, Palette.Glow(accent, 1.3f), Roll(Mathf.Pi / 2));
    }

    /// <summary>The payload magazine in the south-east: a revolving drum of canisters and a loading tray up to the breech.</summary>
    private static void PayloadLauncherMagazine(Kit k, Color accent, Material hole)
    {
        Material hull = PayloadLauncherHull;
        Vector3 m = _payloadLauncherMag;
        float phase = k.Phase;

        k.Cyl(m, 0.4f, 0.05f, Palette.Concrete, 0.38f, 12);
        k.BoltCircle(m + new Vector3(0, 0.05f, 0), 0.33f, 8, Palette.Steel);
        k.Cyl(m + new Vector3(0, 0.05f, 0), 0.3f, 0.12f, hull, -1, 20);
        k.Cyl(m + new Vector3(0, 0.17f, 0), 0.34f, 0.04f, PayloadLauncherPolished, -1, 24);

        // Drum: indexes a third of a turn late in each loop (three payload kinds, two of each).
        float s = Mathf.Clamp((phase - 0.8f) / 0.18f, 0, 1);
        float turn = s * s * (3 - (2 * s)) * Mathf.Tau / 3;
        Kit d = k.Group(m + new Vector3(0, 0.21f, 0), Yaw(turn));
        d.Cyl(Vector3.Zero, 0.06f, 0.5f, Palette.Steel, -1, 12);
        d.Cyl(new Vector3(0, 0.0f, 0), 0.31f, 0.03f, hull, -1, 24);
        d.Cyl(new Vector3(0, 0.44f, 0), 0.31f, 0.03f, hull, -1, 24);
        Color[] kinds = [accent.Darkened(0.35f), new Color(0.2f, 0.42f, 0.62f), new Color(0.36f, 0.5f, 0.22f)];
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.Tau / 6;
            Vector3 c = new Vector3(Mathf.Cos(a) * 0.21f, 0.03f, Mathf.Sin(a) * 0.21f);
            d.Cyl(c, 0.075f, 0.41f, Palette.Steel, -1, 14);
            d.Cyl(c + new Vector3(0, 0.14f, 0), 0.08f, 0.1f, Palette.Paint(kinds[i % 3], 0.3f, 0.45f), -1, 14);
            d.Ball(c + new Vector3(0, 0.41f, 0), 0.06f, Palette.Paint(kinds[i % 3], 0.3f, 0.45f), true);
        }

        for (int i = 0; i < 6; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 6;
            d.Rod(new Vector3(Mathf.Cos(a) * 0.29f, 0, Mathf.Sin(a) * 0.29f), new Vector3(Mathf.Cos(a) * 0.29f, 0.46f, Mathf.Sin(a) * 0.29f), 0.02f, hull, 6);
        }

        // Cap frame over the drum, a status lamp.
        k.Cyl(m + new Vector3(0, 0.7f, 0), 0.1f, 0.06f, hull, -1, 14);
        foreach (float a in new[] { 0.5f, 2.6f, 4.7f })
        {
            k.Rod(m + new Vector3(Mathf.Cos(a) * 0.37f, 0.17f, Mathf.Sin(a) * 0.37f), m + new Vector3(Mathf.Cos(a) * 0.1f, 0.74f, Mathf.Sin(a) * 0.1f), 0.022f, hull, 6);
        }

        k.Box(m + new Vector3(0, 0.78f, 0), new Vector3(0.05f, 0.04f, 0.05f), Palette.Glow(accent, 2f));

        // Loading tray from the magazine to the breech, a canister riding up it early in the loop.
        Vector3 a0 = m + new Vector3(0.24f, 0.5f, -0.2f);
        Vector3 a1 = PayloadLauncherBreech() + new Vector3(-0.12f, -0.04f, 0.1f);
        Basis along = Basis.LookingAt(a1 - a0, Vector3.Up);
        float len = a0.DistanceTo(a1);
        k.Box((a0 + a1) / 2, new Vector3(0.16f, 0.04f, len), hull, along);
        k.Box(((a0 + a1) / 2) + (along * new Vector3(0.08f, 0.04f, 0)), new Vector3(0.02f, 0.06f, len), PayloadLauncherPolished, along);
        k.Box(((a0 + a1) / 2) + (along * new Vector3(-0.08f, 0.04f, 0)), new Vector3(0.02f, 0.06f, len), PayloadLauncherPolished, along);
        foreach (float f in new[] { 0.2f, 0.75f })
        {
            Vector3 at = a0.Lerp(a1, f);
            k.Rod(new Vector3(at.X, 0, at.Z), at - new Vector3(0, 0.02f, 0), 0.025f, hull, 6);
            k.Cyl(new Vector3(at.X, 0, at.Z), 0.05f, 0.03f, Palette.Concrete, -1, 8);
        }

        if (phase < 0.42f)
        {
            float t = phase / 0.42f;
            Vector3 c = a0.Lerp(a1, 0.1f + (0.85f * t)) + new Vector3(0, 0.09f, 0);
            Basis lie = along * Pitch(Mathf.Pi / 2);
            k.Box(c, new Vector3(0.11f, 0.24f, 0.11f), Palette.Steel, lie);
            k.Box(c, new Vector3(0.12f, 0.08f, 0.12f), Palette.Paint(kinds[0], 0.3f, 0.45f), lie);
        }

        // Intake hatch on the south face of the pedestal, where payloads are loaded.
        k.Box(m + new Vector3(0, 0.11f, 0.3f), new Vector3(0.2f, 0.1f, 0.02f), hole);
        k.Box(m + new Vector3(0, 0.17f, 0.31f), new Vector3(0.24f, 0.02f, 0.03f), Palette.Hazard);
    }

    /// <summary>The fire-control desk in the south-west: a tilted target screen and the grid feed.</summary>
    private static void PayloadLauncherControls(Kit k, Color accent)
    {
        Material hull = PayloadLauncherHull;
        int frame = PayloadLauncherFrame(k);

        k.Slab(2.18f, 2.22f, 0.6f, 0.44f, 0.04f, Palette.Concrete);
        k.Bevel(2.24f, 2.28f, 0.48f, 0.3f, 0.48f, 0.05f, hull, 0.04f);
        k.Slab(2.22f, 2.26f, 0.52f, 0.34f, 0.04f, Palette.DarkIron, 0.52f);
        k.Clutter(2.26f, 2.3f, 0.44f, 0.2f, 0.56f, 5, 3, hull);
        Basis tilt = Pitch(-0.55f);
        k.Box(new Vector3(2.48f, 0.42f, 2.6f), new Vector3(0.36f, 0.2f, 0.03f), Palette.Steel, tilt);
        k.Box(new Vector3(2.48f, 0.425f, 2.615f), new Vector3(0.3f, 0.15f, 0.01f), Palette.Glow(accent, 0.9f), tilt);

        // The target planet on the screen, and a reticle that steps round it.
        k.Ball(new Vector3(2.44f, 0.43f, 2.63f), 0.04f, Palette.Glow(new Color(0.95f, 0.98f, 0.95f), 1.5f));
        float a = frame / 4 * Mathf.Pi / 2;
        k.Box(new Vector3(2.44f + (Mathf.Cos(a) * 0.08f), 0.43f + (Mathf.Sin(a) * 0.04f), 2.632f), new Vector3(0.03f, 0.022f, 0.01f), Palette.Glow(new Color(1f, 0.85f, 0.4f), 2f), tilt);
        k.Light(new Vector3(2.48f, 0.5f, 2.68f), accent, 0.45f, 0.18f);
        k.Vent(new Vector3(2.48f, 0.2f, 2.585f), 0.3f, 0.12f, Vector3.Back, Palette.Steel);
        k.Rivets(new Vector3(2.28f, 0.08f, 2.59f), new Vector3(2.68f, 0.08f, 2.59f), 5, 0.022f, Palette.Steel);

        // Grid feed: an insulator post and rubber cable into the capacitor skid.
        Vector3 p = new Vector3(0.08f, 0, 1.86f);
        k.Cyl(p, 0.06f, 0.05f, Palette.Concrete, -1, 8);
        k.Cyl(p + new Vector3(0, 0.05f, 0), 0.03f, 0.6f, hull, 0.025f, 8);
        k.Cyl(p + new Vector3(0, 0.65f, 0), 0.05f, 0.04f, PayloadLauncherPorcelain, 0.035f, 10);
        k.Cyl(p + new Vector3(0, 0.69f, 0), 0.04f, 0.04f, PayloadLauncherPorcelain, 0.03f, 10);
        k.Cable(p + new Vector3(0, 0.72f, 0), new Vector3(0.3f, 0.3f, 1.56f), 0.12f, Palette.Rubber);
        k.Cable(new Vector3(2.3f, 0.4f, 2.3f), new Vector3(1.95f, 0.3f, 2.0f), 0.06f, Palette.Rubber);

        // Steps up onto the turntable deck from the south.
        for (int i = 0; i < 3; i++)
        {
            k.Slab(1.56f, 2.36f - (i * 0.08f), 0.3f, 0.08f, 0.1f + (i * 0.08f), hull);
            k.Box(new Vector3(1.71f, 0.1f + (i * 0.08f) + 0.005f, 2.40f - (i * 0.08f)), new Vector3(0.28f, 0.012f, 0.025f), Palette.Steel);
        }

        k.Rod(new Vector3(1.86f, 0.06f, 2.44f), new Vector3(1.86f, 0.6f, 2.2f), 0.012f, Palette.Yellow, 6);
        k.Rod(new Vector3(1.86f, 0.6f, 2.2f), new Vector3(1.86f, 0.62f, 2.08f), 0.012f, Palette.Yellow, 6);
    }

    /// <summary>A tracking mast in the north-west corner: tall, thin, a sensor head and a beacon.</summary>
    private static void PayloadLauncherMast(Kit k, Color accent)
    {
        Material hull = PayloadLauncherHull;
        Vector3 m = new Vector3(0.7f, 0, 0.14f);
        k.Slab(m.X - 0.1f, m.Z - 0.08f, 0.2f, 0.16f, 0.04f, Palette.Concrete);
        k.Cyl(m + new Vector3(0, 0.04f, 0), 0.045f, 1.75f, hull, 0.03f, 8);
        k.Rod(m + new Vector3(-0.08f, 0.04f, 0.05f), m + new Vector3(0, 0.7f, 0), 0.015f, Palette.Steel, 6);
        k.Rod(m + new Vector3(0.08f, 0.04f, 0.05f), m + new Vector3(0, 0.7f, 0), 0.015f, Palette.Steel, 6);
        foreach (float y in new[] { 0.6f, 1.2f })
        {
            k.Cyl(m + new Vector3(0, y, 0), 0.055f, 0.04f, Palette.Steel, -1, 8);
        }

        // Sensor head: a short boom with an optic aimed along the barrel, nodding with the tracking.
        float nod = 0.12f * Mathf.Sin(k.Spin);
        Kit h = k.Group(m + new Vector3(0, 1.82f, 0), Yaw(0.3f) * Pitch(-0.7f + nod));
        h.Box(new Vector3(0, 0, 0), new Vector3(0.1f, 0.1f, 0.18f), hull);
        h.Cyl(new Vector3(0, 0, -0.09f), 0.04f, 0.02f, Palette.Steel, -1, 10);
        h.Box(new Vector3(0, 0, -0.1f), new Vector3(0.05f, 0.05f, 0.01f), Palette.ClearGlass);
        h.Box(new Vector3(0.06f, 0.03f, 0.02f), new Vector3(0.022f, 0.022f, 0.022f), Palette.Glow(accent, 2f));

        bool on = PayloadLauncherFrame(k) % 8 < 2;
        Vector3 b = m + new Vector3(0, 1.92f, 0.04f);
        k.Rod(m + new Vector3(0, 1.79f, 0), b, 0.01f, Palette.Steel, 5);
        k.Ball(b, 0.035f, on ? Palette.Glow(new Color(1f, 0.3f, 0.2f), 3f) : Palette.Paint(new Color(0.35f, 0.1f, 0.08f), 0.1f, 0.4f));
        if (on)
        {
            k.Light(b + new Vector3(0, 0.05f, 0), new Color(1f, 0.3f, 0.2f), 0.8f, 0.7f);
        }

        k.Cable(m + new Vector3(0.04f, 1.0f, 0.02f), new Vector3(0.46f, 1.1f, 0.4f), 0.1f, Palette.Rubber);
    }
}
