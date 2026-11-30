using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Planetary Logistics Station: a sealed cargo store on skids with a raised drone deck, cargo lift, charging cradles and sensor mast.</summary>
    private static ModelDef LogisticsStationModel => new("logistics-station", 3, 3, 2.5f, LogisticsStationBuild, Frames: 16, Fps: 8, Glows: true, Reach: 1.3f, Puffs: [(new Vector3(2.2f, 1.3f, 0.95f), Emit.Dust)]);

    /// <summary>Bottom of the store body, on its skids.</summary>
    private const float LogisticsStationBase = 0.14f;

    /// <summary>Top of the store's roof.</summary>
    private const float LogisticsStationRoof = 0.86f;

    /// <summary>Top of the landing deck.</summary>
    private const float LogisticsStationDeck = 1.25f;

    /// <summary>Radius of the landing deck.</summary>
    private const float LogisticsStationDeckR = 0.66f;

    /// <summary>The store body's footprint: west, north, width, depth.</summary>
    private static readonly Rect2 LogisticsStationStore = new Rect2(0.2f, 1.05f, 1.98f, 1.7f);

    /// <summary>Centre of the landing deck on the ground.</summary>
    private static readonly Vector3 LogisticsStationPad = new Vector3(2.2f, 0, 0.92f);

    /// <summary>Centre of the cargo lift shaft on the ground.</summary>
    private static readonly Vector3 LogisticsStationLift = new Vector3(1.22f, 0, 0.84f);

    private static Material LogisticsStationRecess => Palette.Paint(new Color(0.04f, 0.035f, 0.03f), 0, 1);

    private static Material LogisticsStationMark => Palette.Weathered(new Color(0.78f, 0.75f, 0.66f), 0f, 0.7f, rust: 0f, grime: 0.55f, streaks: 0.2f, wear: 0.4f);

    /// <summary>The frame of the animation loop, 0–15.</summary>
    private static int LogisticsStationFrame(Kit k) => Mathf.RoundToInt(k.Phase * 16) % 16;

    private static void LogisticsStationBuild(Kit k, Color accent)
    {
        LogisticsStationSkids(k);
        LogisticsStationBody(k, accent);
        LogisticsStationPorts(k, accent);
        LogisticsStationRoofParts(k, accent);
        LogisticsStationDeckParts(k, accent);
        LogisticsStationLiftParts(k, accent);
        LogisticsStationMast(k, accent);
        LogisticsStationPower(k, accent);
    }

    /// <summary>Concrete footings and two steel I-beam skids that carry the store off the ground.</summary>
    private static void LogisticsStationSkids(Kit k)
    {
        Rect2 s = LogisticsStationStore;
        foreach (float z in new[] { s.Position.Y + 0.14f, s.End.Y - 0.2f })
        {
            k.Slab(s.Position.X - 0.06f, z, s.Size.X + 0.12f, 0.06f, 0.02f, Palette.DarkIron);
            k.Slab(s.Position.X - 0.06f, z + 0.022f, s.Size.X + 0.12f, 0.016f, 0.1f, Palette.DarkIron);
            k.Slab(s.Position.X - 0.06f, z, s.Size.X + 0.12f, 0.06f, 0.02f, Palette.DarkIron, LogisticsStationBase - 0.02f);
            foreach (float x in new[] { s.Position.X + 0.1f, s.Position.X + (s.Size.X * 0.5f), s.End.X - 0.12f })
            {
                k.Bevel(x - 0.09f, z - 0.05f, 0.18f, 0.16f, 0.05f, 0.03f, Palette.Concrete);
                k.Rivets(new Vector3(x - 0.06f, 0.05f, z - 0.02f), new Vector3(x + 0.06f, 0.05f, z - 0.02f), 2, 0.022f, Palette.Steel);
                k.Rivets(new Vector3(x - 0.06f, 0.05f, z + 0.08f), new Vector3(x + 0.06f, 0.05f, z + 0.08f), 2, 0.022f, Palette.Steel);
            }
        }
    }

    /// <summary>The cargo store: a chamfered composite hull with bone panels, ribs, radiator fins and a patched panel.</summary>
    private static void LogisticsStationBody(Kit k, Color accent)
    {
        Rect2 s = LogisticsStationStore;
        float x0 = s.Position.X, z0 = s.Position.Y, w = s.Size.X, d = s.Size.Y;
        float h = LogisticsStationRoof - LogisticsStationBase;

        // Dark composite core, bone upper panels set in, dark roof cap.
        k.Bevel(x0, z0, w, d, h, 0.16f, Palette.HullDark, LogisticsStationBase);
        k.Bevel(x0 - 0.015f, z0 - 0.015f, w + 0.03f, d + 0.03f, 0.08f, 0.17f, Palette.DarkIron, LogisticsStationBase);
        k.Bevel(x0 - 0.01f, z0 - 0.01f, w + 0.02f, d + 0.02f, 0.26f, 0.165f, Palette.Hull, LogisticsStationBase + 0.32f);
        k.Bevel(x0 - 0.01f, z0 - 0.01f, w + 0.02f, d + 0.02f, 0.05f, 0.165f, Palette.HullDark, LogisticsStationRoof - 0.05f);

        // Vertical ribs on the south face between the panels, riveted.
        foreach (float x in new[] { x0 + 0.24f, x0 + 0.98f, x0 + 1.76f })
        {
            k.Box(new Vector3(x, (LogisticsStationBase + LogisticsStationRoof) * 0.5f, s.End.Y + 0.01f), new Vector3(0.05f, h, 0.03f), Palette.HullDark);
            k.Rivets(new Vector3(x, LogisticsStationBase + 0.12f, s.End.Y + 0.028f), new Vector3(x, LogisticsStationRoof - 0.08f, s.End.Y + 0.028f), 5, 0.022f, Palette.Steel);
        }

        // Rivet seams along the roof cap's south and east edges.
        k.Rivets(new Vector3(x0 + 0.2f, LogisticsStationRoof - 0.025f, s.End.Y + 0.012f), new Vector3(s.End.X - 0.2f, LogisticsStationRoof - 0.025f, s.End.Y + 0.012f), 12, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(s.End.X + 0.012f, LogisticsStationRoof - 0.025f, z0 + 0.2f), new Vector3(s.End.X + 0.012f, LogisticsStationRoof - 0.025f, s.End.Y - 0.2f), 9, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(x0 + 0.2f, LogisticsStationBase + 0.06f, s.End.Y + 0.02f), new Vector3(s.End.X - 0.2f, LogisticsStationBase + 0.06f, s.End.Y + 0.02f), 12, 0.022f, Palette.Steel);

        // East face: a replaced, cleaner panel and a louvred vent.
        k.Box(new Vector3(s.End.X + 0.01f, 0.6f, z0 + 0.55f), new Vector3(0.02f, 0.24f, 0.4f), Palette.Weathered(new Color(0.6f, 0.57f, 0.5f), 0.1f, 0.45f, 0.02f, 0.3f, 0.2f, 0.5f));
        k.Vent(new Vector3(s.End.X + 0.01f, 0.48f, z0 + 1.2f), 0.4f, 0.2f, Vector3.Right, Palette.Steel);

        // West face: a bank of radiator fins on stand-offs, for the drone chargers.
        for (int i = 0; i < 8; i++)
        {
            float z = z0 + 0.32f + (i * 0.15f);
            k.Box(new Vector3(x0 - 0.07f, 0.52f, z), new Vector3(0.12f, 0.5f, 0.025f), Palette.Steel);
        }

        k.Box(new Vector3(x0 - 0.02f, 0.3f, z0 + 0.85f), new Vector3(0.05f, 0.04f, 1.2f), Palette.DarkIron);
        k.Box(new Vector3(x0 - 0.02f, 0.75f, z0 + 0.85f), new Vector3(0.05f, 0.04f, 1.2f), Palette.DarkIron);
        k.Pipe(0.025f, Palette.Copper, new Vector3(x0 - 0.04f, 0.3f, z0 + 0.22f), new Vector3(x0 - 0.04f, 0.78f, z0 + 0.22f), new Vector3(x0 + 0.2f, LogisticsStationRoof + 0.04f, z0 + 0.22f));

        // Grime and oil at the skirt; a scuffed kick-plate patch by the west port.
        k.Box(new Vector3(x0 + 0.28f, LogisticsStationBase + 0.16f, s.End.Y + 0.012f), new Vector3(0.22f, 0.14f, 0.02f), Palette.Rust);
        k.Rivets(new Vector3(x0 + 0.19f, LogisticsStationBase + 0.22f, s.End.Y + 0.025f), new Vector3(x0 + 0.37f, LogisticsStationBase + 0.22f, s.End.Y + 0.025f), 2, 0.022f, Palette.Steel);

        // Slot-status strip on the south face: a row of small lamps, one per cargo lane.
        for (int i = 0; i < 6; i++)
        {
            float x = x0 + 1.06f + (i * 0.1f);
            bool lit = ((i * 7) + LogisticsStationFrame(k)) % 5 != 0;
            k.Box(new Vector3(x, LogisticsStationRoof - 0.12f, s.End.Y + 0.012f), new Vector3(0.05f, 0.035f, 0.02f), lit ? Palette.Glow(accent, 1.6f) : Palette.Dim(Palette.Glow(accent, 1.6f)));
        }

        k.Box(new Vector3(x0 + 1.31f, LogisticsStationRoof - 0.12f, s.End.Y + 0.006f), new Vector3(0.64f, 0.07f, 0.01f), LogisticsStationRecess);
    }

    /// <summary>Two loading ports on the south face: dark recesses, roller shutters, belt stubs and status lamps.</summary>
    private static void LogisticsStationPorts(Kit k, Color accent)
    {
        float face = LogisticsStationStore.End.Y;
        bool blink = LogisticsStationFrame(k) % 8 < 4;
        foreach ((float x, bool live) in new[] { (0.62f, true), (1.62f, false) })
        {
            // Door frame and dark mouth.
            k.Box(new Vector3(x, 0.36f, face + 0.02f), new Vector3(0.46f, 0.36f, 0.04f), Palette.DarkIron);
            k.Box(new Vector3(x, 0.34f, face + 0.035f), new Vector3(0.36f, 0.28f, 0.02f), LogisticsStationRecess);

            // Roller shutter half drawn, ribbed.
            k.Box(new Vector3(x, 0.43f, face + 0.045f), new Vector3(0.36f, 0.1f, 0.012f), Palette.Steel);
            for (int i = 0; i < 3; i++)
            {
                k.Box(new Vector3(x, 0.395f + (i * 0.033f), face + 0.053f), new Vector3(0.36f, 0.008f, 0.008f), Palette.DarkIron);
            }

            // Belt stub out to the edge, with side rails, rollers and a crate on the live one.
            k.Slab(x - 0.16f, face + 0.04f, 0.32f, 0.2f, 0.035f, Palette.Rubber, 0.16f);
            foreach (float sx in new[] { x - 0.18f, x + 0.16f })
            {
                k.Slab(sx, face + 0.02f, 0.025f, 0.22f, 0.07f, Palette.Steel, 0.14f);
                k.Rod(new Vector3(sx + 0.012f, 0.14f, face + 0.2f), new Vector3(sx + 0.012f, 0f, face + 0.2f), 0.014f, Palette.DarkIron, 6);
            }

            k.Rivets(new Vector3(x - 0.17f, 0.215f, face + 0.08f), new Vector3(x - 0.17f, 0.215f, face + 0.2f), 2, 0.022f, Palette.DarkIron);
            k.Rivets(new Vector3(x + 0.17f, 0.215f, face + 0.08f), new Vector3(x + 0.17f, 0.215f, face + 0.2f), 2, 0.022f, Palette.DarkIron);
            if (live)
            {
                k.Box(new Vector3(x, 0.25f, face + 0.14f), new Vector3(0.16f, 0.12f, 0.14f), Palette.Timber);
                k.Box(new Vector3(x, 0.315f, face + 0.14f), new Vector3(0.17f, 0.02f, 0.15f), Palette.DarkIron);
            }

            // Lamp over the door: green steady on the live port, blinking on the other.
            bool on = live || blink;
            k.Box(new Vector3(x, 0.58f, face + 0.035f), new Vector3(0.12f, 0.04f, 0.03f), Palette.HullDark);
            k.Box(new Vector3(x, 0.58f, face + 0.052f), new Vector3(0.08f, 0.026f, 0.012f), on ? Palette.Glow(accent, 2.2f) : Palette.Dim(Palette.Glow(accent, 2.2f)));
        }

        // Control panel between the ports: a screen and two buttons.
        k.Box(new Vector3(1.12f, 0.42f, face + 0.03f), new Vector3(0.24f, 0.2f, 0.04f), Palette.HullDark);
        k.Box(new Vector3(1.12f, 0.45f, face + 0.052f), new Vector3(0.18f, 0.1f, 0.01f), Palette.Glass);
        k.Box(new Vector3(1.09f, 0.46f, face + 0.058f), new Vector3(0.08f, 0.03f, 0.004f), Palette.Glow(accent, 1.2f));
        k.Ball(new Vector3(1.06f, 0.36f, face + 0.055f), 0.022f, Palette.Paint(new Color(0.6f, 0.15f, 0.08f)));
        k.Ball(new Vector3(1.18f, 0.36f, face + 0.055f), 0.022f, Palette.Steel);
    }

    /// <summary>The store roof: a cargo hatch by the lift, two charging cradles with parked drones, vents and fittings.</summary>
    private static void LogisticsStationRoofParts(Kit k, Color accent)
    {
        float y = LogisticsStationRoof;

        // Bone roof plates between the fittings, with dark seams and rivets: the store's lid in removable sections.
        foreach ((float px, float pz, float pw, float pd) in new[] { (1.0f, 1.58f, 0.44f, 0.5f), (1.52f, 1.58f, 0.46f, 0.2f), (0.3f, 1.86f, 0.62f, 0.08f), (1.06f, 2.14f, 0.22f, 0.5f), (1.84f, 1.14f, 0.26f, 0.32f) })
        {
            k.Slab(px, pz, pw, pd, 0.02f, Palette.Hull, y);
            k.Rivets(new Vector3(px + 0.04f, y + 0.02f, pz + 0.035f), new Vector3(px + pw - 0.04f, y + 0.02f, pz + 0.035f), Mathf.Max(2, (int)(pw * 8)), 0.022f, Palette.Steel);
        }

        k.Slab(1.48f, 1.58f, 0.025f, 0.5f, 0.024f, LogisticsStationRecess, y);

        // Cargo hatch by the lift, bolted round.
        k.Bevel(1.02f, 1.12f, 0.4f, 0.36f, 0.05f, 0.06f, Palette.Hull, y);
        k.Slab(1.08f, 1.18f, 0.28f, 0.24f, 0.012f, Palette.HullDark, y + 0.05f);
        k.Rivets(new Vector3(1.06f, y + 0.055f, 1.15f), new Vector3(1.38f, y + 0.055f, 1.15f), 5, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(1.06f, y + 0.055f, 1.45f), new Vector3(1.38f, y + 0.055f, 1.45f), 5, 0.022f, Palette.Steel);

        // Two charging cradles along the west of the roof, one with a drone, one empty and lit.
        bool charging = LogisticsStationFrame(k) % 4 < 2;
        foreach ((float cx, float cz, bool full) in new[] { (0.62f, 1.5f, true), (0.62f, 2.22f, true), (1.5f, 2.3f, false) })
        {
            Vector3 c = new Vector3(cx, y, cz);
            k.Cyl(c, 0.26f, 0.04f, Palette.DarkIron, -1, 8);
            k.Cyl(c + new Vector3(0, 0.04f, 0), 0.22f, 0.02f, Palette.HullDark, -1, 8);
            k.BoltCircle(c + new Vector3(0, 0.04f, 0), 0.235f, 8, Palette.Steel);

            // Charge contacts: four copper studs and a glowing plate.
            for (int i = 0; i < 4; i++)
            {
                float a = (i * Mathf.Pi / 2) + (Mathf.Pi / 4);
                k.Cyl(c + new Vector3(Mathf.Cos(a) * 0.15f, 0.06f, Mathf.Sin(a) * 0.15f), 0.024f, 0.03f, Palette.Copper, -1, 8);
            }

            if (full)
            {
                LogisticsStationDrone(k.Group(c + new Vector3(0, 0.1f, 0), Yaw(cz * 2f)), accent, 0f, true);
                k.Box(c + new Vector3(0.24f, 0.07f, 0), new Vector3(0.04f, 0.03f, 0.06f), charging ? Palette.Glow(accent, 2f) : Palette.Dim(Palette.Glow(accent, 2f)));
            }
            else
            {
                k.Cyl(c + new Vector3(0, 0.06f, 0), 0.08f, 0.01f, Palette.Glow(accent, 1.4f), -1, 12);
                k.Ring(c + new Vector3(0, 0.065f, 0), 0.12f, 0.14f, LogisticsStationMark);
            }
        }

        // Roof fittings in the open patch, and a vent on the roof cap.
        k.Clutter(1.18f, 1.6f, 0.9f, 0.4f, y, 11, 5, Palette.HullDark);
        k.Box(new Vector3(1.9f, y + 0.05f, 2.5f), new Vector3(0.28f, 0.1f, 0.22f), Palette.HullDark);
        for (int i = 0; i < 4; i++)
        {
            k.Box(new Vector3(1.9f, y + 0.105f, 2.43f + (i * 0.045f)), new Vector3(0.24f, 0.012f, 0.022f), Palette.Steel);
        }

        // Cable loom from the deck column across the roof to the cradles.
        k.Cable(new Vector3(2.04f, y + 0.18f, 1.3f), new Vector3(0.88f, y + 0.04f, 1.5f), 0.08f, Palette.Rubber);
        k.Cable(new Vector3(2.04f, y + 0.14f, 1.32f), new Vector3(0.88f, y + 0.04f, 2.22f), 0.06f, Palette.Rubber);
    }

    /// <summary>The landing deck raised on a column and struts, its pad ring, chase lights, railings and the drone lifting off.</summary>
    private static void LogisticsStationDeckParts(Kit k, Color accent)
    {
        Vector3 c = LogisticsStationPad;
        float top = LogisticsStationDeck, r = LogisticsStationDeckR;

        // Column on a footing.
        k.Bevel(c.X - 0.22f, c.Z - 0.22f, 0.44f, 0.44f, 0.06f, 0.08f, Palette.Concrete);
        k.BoltCircle(c + new Vector3(0, 0.06f, 0), 0.18f, 6, Palette.Steel);
        k.Cyl(c + new Vector3(0, 0.06f, 0), 0.17f, 0.12f, Palette.DarkIron, -1, 12);
        k.Cyl(c + new Vector3(0, 0.18f, 0), 0.13f, top - 0.32f, Palette.HullDark, 0.12f, 12);
        k.Rivets(c + new Vector3(0, 0.25f, 0.13f), c + new Vector3(0, top - 0.2f, 0.125f), 6, 0.022f, Palette.Steel);

        // Struts out to the rim: three to footings on the ground, one onto the store roof.
        foreach (float a in new[] { 0.785f, 3.927f, 5.498f, 2.356f })
        {
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 rim = c + (dir * (r * 0.78f)) + new Vector3(0, top - 0.14f, 0);
            bool onRoof = a > 2f && a < 3f;
            Vector3 foot = c + (dir * (r * 0.98f)) + new Vector3(0, onRoof ? LogisticsStationRoof : 0.05f, 0);
            k.Rod(foot, rim, 0.032f, Palette.Steel, 8);
            k.Cyl(foot - new Vector3(0, 0.03f, 0), 0.06f, 0.04f, Palette.DarkIron, -1, 8);
            k.Rod(c + (dir * 0.12f) + new Vector3(0, 0.5f, 0), rim + new Vector3(0, -0.02f, 0), 0.02f, Palette.DarkIron, 6);
            if (!onRoof)
            {
                k.Bevel(foot.X - 0.08f, foot.Z - 0.08f, 0.16f, 0.16f, 0.04f, 0.03f, Palette.Concrete);
            }
        }

        // Deck: a steel under-frame, composite deck plate, bone landing ring and hazard chevrons at the edge.
        k.Cyl(c + new Vector3(0, top - 0.16f, 0), r * 0.82f, 0.08f, Palette.DarkIron, r, 16);
        k.Cyl(c + new Vector3(0, top - 0.08f, 0), r, 0.08f, Palette.HullDark, -1, 16);
        k.Cyl(c + new Vector3(0, top - 0.08f, 0), r + 0.015f, 0.025f, Palette.DarkIron, -1, 16);
        k.Ring(c + new Vector3(0, top + 0.004f, 0), 0.3f, 0.35f, LogisticsStationMark);
        k.BoltCircle(c + new Vector3(0, top, 0), r - 0.05f, 16, Palette.Steel);
        k.BoltCircle(c + new Vector3(0, top, 0), 0.22f, 8, Palette.Steel);
        for (int i = 0; i < 4; i++)
        {
            float a = (i * Mathf.Pi / 2) + 0.3f;
            k.Box(c + new Vector3(Mathf.Cos(a) * (r - 0.13f), top + 0.006f, Mathf.Sin(a) * (r - 0.13f)), new Vector3(0.12f, 0.012f, 0.05f), Palette.Hazard, Yaw(-a + (Mathf.Pi / 2)));
        }

        // Chase lights round the pad: two laps per loop.
        int lit = LogisticsStationFrame(k) % 8;
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Tau / 8;
            Vector3 p = c + new Vector3(Mathf.Cos(a) * (r - 0.2f), top, Mathf.Sin(a) * (r - 0.2f));
            k.Cyl(p, 0.035f, 0.015f, Palette.DarkIron, -1, 8);
            bool on = (i == lit) || (i == ((lit + 7) % 8));
            k.Cyl(p + new Vector3(0, 0.015f, 0), 0.024f, 0.012f, on ? Palette.Glow(accent, 3f) : Palette.Dim(Palette.Glow(accent, 3f)), -1, 8);
        }

        k.Light(c + new Vector3(0, top + 0.25f, 0), accent, 1.1f, 0.5f);

        // Railing round the south-east half of the rim, where crew step off the lift bridge.
        for (int i = 0; i <= 5; i++)
        {
            float a = -0.2f + (i * 0.36f);
            Vector3 p = c + new Vector3(Mathf.Cos(a) * (r - 0.02f), top, Mathf.Sin(a) * (r - 0.02f));
            k.Rod(p, p + new Vector3(0, 0.16f, 0), 0.012f, Palette.Steel, 6);
            if (i < 5)
            {
                float b = a + 0.36f;
                Vector3 q = c + new Vector3(Mathf.Cos(b) * (r - 0.02f), top, Mathf.Sin(b) * (r - 0.02f));
                k.Rod(p + new Vector3(0, 0.16f, 0), q + new Vector3(0, 0.16f, 0), 0.012f, Palette.Yellow, 6);
            }
        }

        // Approach-light mast on the north-east rim: a slim pole with a lamp that pulses with the chase.
        Vector3 m = c + new Vector3(0.42f, top, -0.42f);
        k.Cyl(m, 0.04f, 0.03f, Palette.DarkIron, -1, 8);
        k.Rod(m, m + new Vector3(0, 0.42f, 0), 0.016f, Palette.Steel, 6);
        k.Box(m + new Vector3(0, 0.32f, 0), new Vector3(0.06f, 0.1f, 0.04f), Palette.Hull);
        k.Rivets(m + new Vector3(-0.02f, 0.3f, 0.022f), m + new Vector3(0.02f, 0.3f, 0.022f), 2, 0.022f, Palette.DarkIron);
        k.Ball(m + new Vector3(0, 0.44f, 0), 0.03f, lit < 4 ? Palette.Glow(accent, 2.6f) : Palette.Dim(Palette.Glow(accent, 2.6f)));

        // The drone: rests on the pad at frame 0, lifts off and settles once per loop.
        float s = Mathf.Sin(k.Phase * Mathf.Pi);
        float lift = 0.78f * s * s;
        LogisticsStationDrone(k.Group(c + new Vector3(0, top + 0.02f + lift, 0), Yaw(0.5f + (s * s * 0.6f))), accent, k.Spin * 6f, false);
    }

    /// <summary>The cargo lift: an open steel shaft north of the store, a platform carrying a crate up to a bridge onto the deck.</summary>
    private static void LogisticsStationLiftParts(Kit k, Color accent)
    {
        Vector3 c = LogisticsStationLift;
        const float half = 0.17f;
        float top = LogisticsStationDeck + 0.12f;

        foreach ((float dx, float dz) in new[] { (-half, -half), (half, -half), (-half, half), (half, half) })
        {
            k.Box(c + new Vector3(dx, top * 0.5f, dz), new Vector3(0.04f, top, 0.04f), Palette.Steel);
            k.Cyl(c + new Vector3(dx, 0, dz), 0.045f, 0.04f, Palette.DarkIron, -1, 8);
        }

        // Cross-ties and diagonal bracing on the west and north sides.
        foreach (float y in new[] { 0.3f, 0.75f, top - 0.02f })
        {
            k.Box(c + new Vector3(0, y, -half), new Vector3(half * 2, 0.03f, 0.03f), Palette.DarkIron);
            k.Box(c + new Vector3(-half, y, 0), new Vector3(0.03f, 0.03f, half * 2), Palette.DarkIron);
            k.Box(c + new Vector3(half, y, 0), new Vector3(0.03f, 0.03f, half * 2), Palette.DarkIron);
        }

        k.Rod(c + new Vector3(-half, 0.3f, -half), c + new Vector3(half, 0.75f, -half), 0.014f, Palette.DarkIron, 6);
        k.Rod(c + new Vector3(-half, 0.3f, -half), c + new Vector3(-half, 0.75f, half), 0.014f, Palette.DarkIron, 6);

        // Head frame with a motor drum.
        k.Box(c + new Vector3(0, top + 0.04f, 0), new Vector3(0.42f, 0.05f, 0.42f), Palette.HullDark);
        k.Rod(c + new Vector3(-0.12f, top + 0.12f, 0), c + new Vector3(0.12f, top + 0.12f, 0), 0.06f, Palette.Hull, 12);
        k.Cyl(c + new Vector3(0.14f, top + 0.06f, -0.06f), 0.05f, 0.1f, Palette.DarkIron, -1, 10);

        // Platform with a crate: bottom at the roof hatch, top at the deck bridge, once per loop.
        float t = 0.5f - (0.5f * Mathf.Cos(k.Phase * Mathf.Tau));
        float py = Mathf.Lerp(LogisticsStationRoof - 0.1f, LogisticsStationDeck - 0.02f, t);
        k.Box(c + new Vector3(0, py, 0), new Vector3(0.3f, 0.03f, 0.3f), Palette.Steel);
        k.Box(c + new Vector3(0, py + 0.09f, 0), new Vector3(0.18f, 0.15f, 0.18f), Palette.Hull);
        k.Box(c + new Vector3(0, py + 0.09f, 0), new Vector3(0.19f, 0.03f, 0.19f), Palette.Paint(new Color(0.18f, 0.42f, 0.34f), 0.1f, 0.6f));
        k.Rod(c + new Vector3(0, py, 0), c + new Vector3(0, top + 0.06f, 0), 0.008f, Palette.Rubber, 4);

        // Bridge from the shaft to the deck: grated walkway with a kick rail.
        float by = LogisticsStationDeck - 0.03f;
        k.Box(new Vector3(1.5f, by, 0.84f), new Vector3(0.28f, 0.03f, 0.24f), Palette.DarkIron);
        for (int i = 0; i < 4; i++)
        {
            k.Box(new Vector3(1.39f + (i * 0.075f), by + 0.02f, 0.84f), new Vector3(0.025f, 0.012f, 0.22f), Palette.Steel);
        }

        // Lamp on the head frame: lit while the platform is up.
        Material lamp = t > 0.5f ? Palette.Glow(accent, 2.2f) : Palette.Dim(Palette.Glow(accent, 2.2f));
        k.Box(c + new Vector3(-0.15f, top + 0.08f, half + 0.02f), new Vector3(0.06f, 0.04f, 0.03f), lamp);
    }

    /// <summary>The lattice sensor mast at the north-west corner, with a turning scanner array and a blinking beacon.</summary>
    private static void LogisticsStationMast(Kit k, Color accent)
    {
        Vector3 c = new Vector3(0.36f, 0, 0.5f);
        const float h = 1.9f, b = 0.15f, t = 0.06f;
        k.Bevel(c.X - 0.22f, c.Z - 0.22f, 0.44f, 0.44f, 0.06f, 0.08f, Palette.Concrete);
        Vector3[] legs = [new Vector3(-1, 0, -1), new Vector3(1, 0, -1), new Vector3(1, 0, 1), new Vector3(-1, 0, 1)];
        for (int i = 0; i < 4; i++)
        {
            Vector3 l0 = c + (legs[i] * b) + new Vector3(0, 0.06f, 0), l1 = c + (legs[i] * t) + new Vector3(0, h, 0);
            k.Rod(l0, l1, 0.022f, Palette.Steel, 6);
            k.Cyl(l0 - new Vector3(0, 0.01f, 0), 0.04f, 0.03f, Palette.DarkIron, -1, 6);
        }

        // Horizontal rings and diagonal lacing on the south and east faces (the faces the camera sees).
        for (int j = 0; j < 4; j++)
        {
            float y0 = 0.06f + (j * 0.46f), y1 = y0 + 0.46f;
            float w0 = Mathf.Lerp(b, t, (y0 - 0.06f) / (h - 0.06f)), w1 = Mathf.Lerp(b, t, (y1 - 0.06f) / (h - 0.06f));
            k.Rod(c + new Vector3(-w1, y1, w1), c + new Vector3(w1, y1, w1), 0.012f, Palette.DarkIron, 4);
            k.Rod(c + new Vector3(w1, y1, -w1), c + new Vector3(w1, y1, w1), 0.012f, Palette.DarkIron, 4);
            k.Rod(c + new Vector3(-w0, y0, w0), c + new Vector3(w1, y1, w1), 0.011f, Palette.DarkIron, 4);
            k.Rod(c + new Vector3(w0, y0, -w0), c + new Vector3(w1, y1, w1), 0.011f, Palette.DarkIron, 4);
        }

        // Equipment box at the foot, with a cable into the store.
        k.Box(c + new Vector3(0.2f, 0.28f, 0.2f), new Vector3(0.16f, 0.22f, 0.1f), Palette.HullDark);
        k.Box(c + new Vector3(0.2f, 0.3f, 0.252f), new Vector3(0.1f, 0.08f, 0.01f), Palette.Glass);
        k.Cable(c + new Vector3(0.24f, 0.22f, 0.25f), new Vector3(0.4f, 0.5f, LogisticsStationStore.Position.Y), 0.12f, Palette.Rubber);

        // Turntable and scanner array: one full turn per loop.
        Vector3 head = c + new Vector3(0, h, 0);
        k.Cyl(head, 0.1f, 0.05f, Palette.DarkIron, -1, 12);
        Kit s = k.Group(head + new Vector3(0, 0.05f, 0), Yaw(-k.Spin));
        s.Cyl(Vector3.Zero, 0.07f, 0.08f, Palette.HullDark, 0.05f, 10);
        s.Box(new Vector3(0, 0.15f, 0.04f), new Vector3(0.42f, 0.16f, 0.03f), Palette.Hull, Pitch(-0.25f));
        s.Box(new Vector3(0, 0.15f, 0.06f), new Vector3(0.36f, 0.11f, 0.01f), Palette.HullDark, Pitch(-0.25f));
        s.Rod(new Vector3(0, 0.06f, 0), new Vector3(0, 0.12f, 0.02f), 0.025f, Palette.Steel, 6);
        s.Box(new Vector3(0.17f, 0.15f, 0.07f), new Vector3(0.03f, 0.03f, 0.01f), Palette.Glow(accent, 2f));

        // Whip antenna and beacon at the top, blinking every fourth frame.
        k.Rod(head + new Vector3(-0.05f, 0, -0.05f), head + new Vector3(-0.05f, 0.42f, -0.05f), 0.012f, Palette.Steel, 6);
        bool beacon = LogisticsStationFrame(k) % 4 == 0;
        Color red = new Color(1f, 0.25f, 0.12f);
        k.Ball(head + new Vector3(-0.05f, 0.44f, -0.05f), 0.035f, beacon ? Palette.Glow(red, 3f) : Palette.Dim(Palette.Glow(red, 3f)));
        if (beacon)
        {
            k.Light(head + new Vector3(-0.05f, 0.44f, -0.05f), red, 0.6f, 0.6f);
        }
    }

    /// <summary>Power entry on the east: a junction box, conduit to the store and a ground cable.</summary>
    private static void LogisticsStationPower(Kit k, Color accent)
    {
        Vector3 j = new Vector3(2.5f, 0, 2.3f);
        k.Slab(j.X - 0.12f, j.Z - 0.1f, 0.24f, 0.2f, 0.04f, Palette.Concrete);
        k.Box(j + new Vector3(0, 0.26f, 0), new Vector3(0.2f, 0.36f, 0.14f), Palette.HullDark);
        k.Box(j + new Vector3(0, 0.3f, 0.075f), new Vector3(0.14f, 0.22f, 0.01f), Palette.Hull);
        k.Rivets(j + new Vector3(-0.06f, 0.43f, 0.085f), j + new Vector3(0.06f, 0.43f, 0.085f), 3, 0.022f, Palette.Steel);
        k.Box(j + new Vector3(0, 0.36f, 0.085f), new Vector3(0.06f, 0.03f, 0.01f), Palette.Glow(accent, 1.8f));
        k.Box(j + new Vector3(0, 0.2f, 0.082f), new Vector3(0.1f, 0.04f, 0.01f), Palette.Hazard);
        k.Pipe(0.022f, Palette.DarkIron, j + new Vector3(-0.1f, 0.34f, 0), new Vector3(LogisticsStationStore.End.X + 0.02f, 0.34f, j.Z));
        k.Cable(j + new Vector3(0.05f, 0.08f, 0.05f), j + new Vector3(0.3f, 0.0f, 0.3f), 0.02f, Palette.Rubber);
        k.Cyl(j + new Vector3(0.3f, 0, 0.3f), 0.04f, 0.05f, Palette.DarkIron, -1, 8);
    }

    /// <summary>A cargo drone: a composite body with four rotor rings on arms, a cargo pod below and a nose lamp.</summary>
    /// <param name="g">Kit placed at the drone's belly, on its pad.</param>
    /// <param name="accent">The station's colour, for the lamp.</param>
    /// <param name="rotor">Rotor angle.</param>
    /// <param name="parked">True for a parked drone (rotors at rest, lamp dim).</param>
    private static void LogisticsStationDrone(Kit g, Color accent, float rotor, bool parked)
    {
        // Landing skids.
        foreach (float x in new[] { -0.08f, 0.08f })
        {
            g.Box(new Vector3(x, 0.012f, 0), new Vector3(0.025f, 0.024f, 0.26f), Palette.DarkIron);
            g.Rod(new Vector3(x, 0.02f, -0.07f), new Vector3(x * 0.7f, 0.08f, -0.05f), 0.01f, Palette.DarkIron, 4);
            g.Rod(new Vector3(x, 0.02f, 0.07f), new Vector3(x * 0.7f, 0.08f, 0.05f), 0.01f, Palette.DarkIron, 4);
        }

        // Cargo pod slung under the body.
        g.Box(new Vector3(0, 0.07f, 0), new Vector3(0.13f, 0.06f, 0.16f), Palette.Hull);

        // Body: chamfered composite shell with a bone top panel and a nose lamp.
        g.Bevel(-0.12f, -0.12f, 0.24f, 0.24f, 0.07f, 0.05f, Palette.HullDark, 0.1f);
        g.Bevel(-0.08f, -0.08f, 0.16f, 0.16f, 0.025f, 0.035f, Palette.Hull, 0.17f);
        g.Box(new Vector3(0, 0.14f, 0.125f), new Vector3(0.07f, 0.025f, 0.012f), parked ? Palette.Dim(Palette.Glow(accent, 2.5f)) : Palette.Glow(accent, 2.5f));

        // Arms to four rotor rings.
        for (int i = 0; i < 4; i++)
        {
            float a = (i * Mathf.Pi / 2) + (Mathf.Pi / 4);
            Vector3 hub = new Vector3(Mathf.Cos(a) * 0.19f, 0.15f, Mathf.Sin(a) * 0.19f);
            g.Rod(new Vector3(Mathf.Cos(a) * 0.1f, 0.13f, Mathf.Sin(a) * 0.1f), hub, 0.014f, Palette.Steel, 6);
            g.Ring(hub, 0.075f, 0.092f, Palette.HullDark);
            g.Cyl(hub - new Vector3(0, 0.015f, 0), 0.022f, 0.035f, Palette.DarkIron, -1, 8);
            float spin = rotor + (i * 0.7f);
            g.Box(hub + new Vector3(0, 0.022f, 0), new Vector3(0.15f, 0.006f, 0.024f), Palette.Rubber, Yaw(spin));
        }
    }
}
