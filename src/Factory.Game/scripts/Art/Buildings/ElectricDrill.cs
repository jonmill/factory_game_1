using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The electric drill: a girder mast over a turning auger, a top-drive motor riding the mast, fed by a transformer and switch cabinet.</summary>
    private static ModelDef ElectricDrillModel => new("electric-drill", 2, 2, 2.2f, ElectricDrillBuild, Frames: 16, Fps: 14, Turns: true, Glows: true, Reach: 1.3f, Puffs: [(new Vector3(0.6f, 0.1f, 0.86f), Emit.Dust), (new Vector3(0.5f, 0.1f, 0.02f), Emit.Dust)]);

    private static readonly Vector3 _electricDrillBore = new Vector3(0.62f, 0, 0.86f);

    /// <summary>Grey painted structural steel, the colony's new standard girder.</summary>
    private static Material ElectricDrillGirder() => Palette.Weathered(new Color(0.42f, 0.41f, 0.38f), 0.4f, 0.5f, rust: 0.35f, grime: 0.45f, streaks: 0.5f, wear: 0.8f, panel: 0.2f, wearColor: new Color(0.78f, 0.76f, 0.72f));

    /// <summary>Galvanised lid plate, pale and dusty.</summary>
    private static Material ElectricDrillLid() => Palette.Weathered(new Color(0.7f, 0.69f, 0.65f), 0.45f, 0.4f, rust: 0.2f, grime: 0.25f, streaks: 0.4f, wear: 0.9f, panel: 0.6f, wearColor: new Color(0.88f, 0.86f, 0.82f));

    /// <summary>Plate polished bright where ore keeps rubbing it.</summary>
    private static Material ElectricDrillWornPlate() => Palette.Weathered(new Color(0.48f, 0.46f, 0.42f), 0.8f, 0.3f, rust: 0.3f, grime: 0.25f, streaks: 0.2f, wear: 0.9f);

    private static void ElectricDrillBuild(Kit k, Color accent)
    {
        ElectricDrillFrame(k);
        ElectricDrillAuger(k);
        ElectricDrillMast(k, accent);
        ElectricDrillChute(k);
        ElectricDrillTransformer(k);
        ElectricDrillCabinet(k, accent);
        ElectricDrillRack(k);
    }

    /// <summary>Concrete footings with anchor bolts, two I-beam sills and cross-beams, and four outrigger jacks splayed to the corners.</summary>
    private static void ElectricDrillFrame(Kit k)
    {
        Material g = ElectricDrillGirder();
        foreach ((float x, float z) in new[] { (0.1f, 0.22f), (1.68f, 0.22f), (0.1f, 1.56f), (1.68f, 1.56f) })
        {
            k.Slab(x, z, 0.22f, 0.22f, 0.07f, Palette.Concrete);
            k.Cyl(new Vector3(x + 0.04f, 0.07f, z + 0.04f), 0.022f, 0.03f, Palette.Steel, -1, 6);
            k.Cyl(new Vector3(x + 0.18f, 0.07f, z + 0.18f), 0.022f, 0.03f, Palette.Steel, -1, 6);
        }

        // Two I-beam sills running east-west.
        foreach (float z in new[] { 0.3f, 1.64f })
        {
            k.Slab(0.08f, z - 0.05f, 1.84f, 0.1f, 0.02f, g, 0.07f);
            k.Slab(0.08f, z - 0.015f, 1.84f, 0.03f, 0.08f, g, 0.09f);
            k.Slab(0.08f, z - 0.05f, 1.84f, 0.1f, 0.02f, z > 1f ? ElectricDrillLid() : g, 0.17f);
            k.Rivets(new Vector3(0.2f, 0.19f, z + 0.035f), new Vector3(1.8f, 0.19f, z + 0.035f), 10, 0.02f, Palette.Steel);
        }

        // Cross-beams under the mast and the cabinet.
        foreach (float x in new[] { 0.3f, 0.94f, 1.32f })
        {
            k.Slab(x - 0.04f, 0.35f, 0.08f, 1.24f, 0.1f, g, 0.09f);
        }

        // Outrigger jacks: a screw leg to a round pad beyond each corner.
        foreach ((float x, float z, float dx, float dz) in new[] { (0.12f, 0.3f, -1f, -1f), (1.88f, 0.3f, 1f, -1f), (0.12f, 1.64f, -1f, 1f), (1.88f, 1.64f, 1f, 1f) })
        {
            Vector3 pad = new Vector3(x + (dx * 0.06f), 0, z + (dz * 0.12f));
            k.Rod(new Vector3(x, 0.15f, z), pad + new Vector3(0, 0.1f, 0), 0.026f, Palette.Yellow, 8);
            k.Rod(pad + new Vector3(0, 0.02f, 0), pad + new Vector3(0, 0.14f, 0), 0.02f, Palette.Steel, 8);
            k.Cyl(pad, 0.07f, 0.025f, Palette.DarkIron, -1, 12);
        }
    }

    /// <summary>The spoil ring and casing collar round the hole, and the auger turning down into it.</summary>
    private static void ElectricDrillAuger(Kit k)
    {
        Vector3 b = _electricDrillBore;
        Material spoil = Palette.Weathered(new Color(0.33f, 0.27f, 0.21f), 0f, 0.95f, rust: 0.2f, grime: 0.8f, streaks: 0f, wear: 0.1f);
        k.Cyl(b, 0.3f, 0.05f, spoil, 0.22f, 14);
        for (int i = 0; i < 10; i++)
        {
            float a = (i * 2.3f) + 0.5f;
            float r = 0.22f + (i % 3 * 0.04f);
            k.Ball(b + new Vector3(Mathf.Cos(a) * r, 0.03f, Mathf.Sin(a) * r), 0.03f + (i % 2 * 0.01f), spoil);
        }

        // Casing collar, bolted.
        k.Cyl(b + new Vector3(0, 0.04f, 0), 0.17f, 0.08f, Palette.DarkIron, -1, 18);
        k.BoltCircle(b + new Vector3(0, 0.12f, 0), 0.14f, 8, Palette.Steel);

        // Auger: two turns of flight on a shaft; it turns twice per loop.
        Kit auger = k.Group(b, Yaw(-k.Spin * 2));
        auger.Cyl(new Vector3(0, 0.05f, 0), 0.045f, 0.5f, Palette.Steel, -1, 10);
        for (int i = 0; i < 14; i++)
        {
            float a = i * Mathf.Tau / 7;
            float y = 0.13f + (i * 0.026f);
            auger.Box(new Vector3(Mathf.Cos(a) * 0.08f, y, Mathf.Sin(a) * 0.08f), new Vector3(0.1f, 0.022f, 0.06f), ElectricDrillWornPlate(), Yaw(-a) * Roll(0.25f));
        }
    }

    /// <summary>The four-post girder mast with X-bracing, crown sheave, and the top-drive motor that rides it.</summary>
    private static void ElectricDrillMast(Kit k, Color accent)
    {
        Material g = ElectricDrillGirder();
        Vector3 b = _electricDrillBore;
        const float H = 1.95f;
        const float S = 0.26f;
        Vector3[] posts = [new Vector3(b.X - S, 0, b.Z - S), new Vector3(b.X + S, 0, b.Z - S), new Vector3(b.X + S, 0, b.Z + S), new Vector3(b.X - S, 0, b.Z + S)];
        foreach (Vector3 p in posts)
        {
            k.Box(new Vector3(p.X, (H / 2) + 0.09f, p.Z), new Vector3(0.06f, H - 0.18f, 0.06f), g);
            k.Slab(p.X - 0.07f, p.Z - 0.07f, 0.14f, 0.14f, 0.025f, Palette.DarkIron, 0.18f);
            k.Rivets(new Vector3(p.X, 0.3f, p.Z + 0.035f), new Vector3(p.X, 1.8f, p.Z + 0.035f), 8, 0.014f, Palette.Steel);

            // Polished guide rail on the inner face, worn bright by the carriage shoes.
            float inX = p.X < b.X ? 0.035f : -0.035f;
            k.Box(new Vector3(p.X + inX, 1.05f, p.Z), new Vector3(0.022f, 1.6f, 0.03f), Palette.Steel);
        }

        // Horizontal rings and X-bracing on all four faces.
        float[] levels = [0.24f, 0.95f, 1.62f];
        foreach (float y in levels)
        {
            for (int i = 0; i < 4; i++)
            {
                Vector3 a = posts[i] + new Vector3(0, y, 0);
                Vector3 c = posts[(i + 1) % 4] + new Vector3(0, y, 0);
                k.Rod(a, c, 0.022f, g, 6);
            }
        }

        for (int i = 0; i < 4; i++)
        {
            Vector3 a = posts[i];
            Vector3 c = posts[(i + 1) % 4];
            for (int l = 0; l < 2; l++)
            {
                float y0 = levels[l], y1 = levels[l + 1];
                k.Rod(a + new Vector3(0, y0, 0), c + new Vector3(0, y1, 0), 0.012f, g, 5);
                k.Rod(c + new Vector3(0, y0, 0), a + new Vector3(0, y1, 0), 0.012f, g, 5);
            }
        }

        // Crown: two girders across the post tops and a sheave block between them.
        foreach (float dz in new[] { -S, S })
        {
            k.Box(new Vector3(b.X, H + 0.03f, b.Z + dz), new Vector3((S * 2) + 0.12f, 0.07f, 0.07f), g);
            k.Rivets(new Vector3(b.X - S, H + 0.075f, b.Z + dz), new Vector3(b.X + S, H + 0.075f, b.Z + dz), 5, 0.015f, Palette.Steel);
        }

        k.Box(new Vector3(b.X, H + 0.04f, b.Z), new Vector3(0.07f, 0.06f, (S * 2) + 0.04f), Palette.DarkIron);
        float bob = Mathf.Sin(k.Spin) * 0.05f;
        Vector3 sh = new Vector3(b.X, H + 0.14f, b.Z);
        k.Box(sh + new Vector3(-0.1f, -0.04f, 0), new Vector3(0.03f, 0.14f, 0.12f), Palette.DarkIron);
        k.Box(sh + new Vector3(0.1f, -0.04f, 0), new Vector3(0.03f, 0.14f, 0.12f), Palette.DarkIron);
        Kit sheave = k.Group(sh, Pitch(bob / 0.09f));
        sheave.Ring(Vector3.Zero, 0.06f, 0.1f, Palette.Steel, Roll(Mathf.Pi / 2));
        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.Tau / 3;
            sheave.Rod(Vector3.Zero, new Vector3(0, Mathf.Cos(a) * 0.08f, Mathf.Sin(a) * 0.08f), 0.012f, Palette.DarkIron, 4);
        }

        // The top drive: a carriage on the posts with a finned motor standing on it.
        float cy = 1.08f + bob;
        Vector3 car = new Vector3(b.X, cy, b.Z);
        k.Bevel(b.X - S + 0.04f, b.Z - S + 0.04f, (S * 2) - 0.08f, (S * 2) - 0.08f, 0.14f, 0.06f, Palette.Oxide, cy);
        k.Box(car + new Vector3(0, 0.03f, S - 0.035f), new Vector3((S * 2) - 0.12f, 0.06f, 0.015f), Palette.Hazard);
        k.Rivets(new Vector3(b.X - S + 0.08f, cy + 0.11f, b.Z + S - 0.035f), new Vector3(b.X + S - 0.08f, cy + 0.11f, b.Z + S - 0.035f), 6, 0.016f, Palette.Steel);
        k.Rod(new Vector3(sh.X, sh.Y - 0.08f, sh.Z + 0.08f), new Vector3(b.X, cy + 0.14f, b.Z + 0.08f), 0.012f, Palette.Steel, 4);

        Vector3 m = car + new Vector3(0, 0.14f, 0);
        k.Cyl(m, 0.15f, 0.36f, Palette.Oxide, -1, 20);
        for (int i = 0; i < 12; i++)
        {
            float a = i * Mathf.Tau / 12;
            k.Box(m + new Vector3(Mathf.Cos(a) * 0.16f, 0.17f, Mathf.Sin(a) * 0.16f), new Vector3(0.04f, 0.28f, 0.022f), Palette.Oxide, Yaw(-a));
        }

        foreach (float y in new[] { 0.02f, 0.32f })
        {
            k.Cyl(m + new Vector3(0, y, 0), 0.185f, 0.035f, Palette.Steel, -1, 20);
        }

        k.Cyl(m + new Vector3(0, 0.36f, 0), 0.17f, 0.04f, ElectricDrillLid(), -1, 20);
        k.BoltCircle(m + new Vector3(0, 0.4f, 0), 0.13f, 8, Palette.Steel);

        // Fan grille on top, the fan turning three times per loop.
        Kit fan = k.Group(m + new Vector3(0, 0.41f, 0), Yaw(k.Spin * 3));
        fan.Cyl(Vector3.Zero, 0.1f, 0.02f, Palette.Paint(new Color(0.05f, 0.045f, 0.04f), 0, 1), -1, 16);
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.Tau / 5;
            fan.Box(new Vector3(Mathf.Cos(a) * 0.055f, 0.025f, Mathf.Sin(a) * 0.055f), new Vector3(0.08f, 0.01f, 0.035f), Palette.Steel, Yaw(-a) * Pitch(0.4f));
        }

        fan.Cyl(new Vector3(0, 0.02f, 0), 0.03f, 0.02f, Palette.Steel, -1, 8);

        // Terminal box on the motor's east side, the cable loop hanging to the transformer.
        Vector3 tb = m + new Vector3(0.18f, 0.2f, 0.02f);
        k.Box(tb, new Vector3(0.1f, 0.12f, 0.1f), Palette.DarkIron);
        k.Box(tb + new Vector3(0.03f, 0, 0.051f), new Vector3(0.04f, 0.04f, 0.005f), Palette.Yellow);
        k.Ball(tb + new Vector3(-0.02f, 0.065f, 0.02f), 0.024f, Palette.Glow(accent, 2.5f));

        // Kelly bar from the carriage down to the auger, its drive flats turning.
        Kit kelly = k.Group(b, Yaw(-k.Spin * 2));
        kelly.Box(new Vector3(0, (cy + 0.55f) / 2, 0), new Vector3(0.07f, cy - 0.55f, 0.07f), Palette.Steel);
        kelly.Box(new Vector3(0, cy - 0.06f, 0), new Vector3(0.12f, 0.08f, 0.12f), Palette.Yellow);

        // Work lamp under the crown, lighting the hole.
        Vector3 lamp = new Vector3(b.X - S + 0.02f, 1.6f, b.Z + S + 0.05f);
        k.Box(lamp, new Vector3(0.12f, 0.09f, 0.07f), Palette.DarkIron, Pitch(-0.5f));
        k.Box(lamp + new Vector3(0, -0.02f, 0.035f), new Vector3(0.09f, 0.06f, 0.01f), Palette.Glow(new Color(1f, 0.85f, 0.6f), 2.5f), Pitch(-0.5f));
        k.Light(new Vector3(b.X - 0.1f, 0.5f, b.Z + 0.2f), new Color(1f, 0.85f, 0.6f), 0.55f, 0.5f);

        // A ladder up the south-west post.
        k.Ladder(new Vector3(b.X - S, 0.18f, b.Z + S + 0.07f), new Vector3(b.X - S, 1.6f, b.Z + S + 0.07f), Vector3.Back, Palette.Yellow);
    }

    /// <summary>The cuttings hood over the collar and the chute that carries ore out of the front.</summary>
    private static void ElectricDrillChute(Kit k)
    {
        // Collector hood on the north side of the collar.
        k.Box(new Vector3(0.52f, 0.2f, 0.52f), new Vector3(0.36f, 0.18f, 0.2f), ElectricDrillGirder());
        k.Rivets(new Vector3(0.38f, 0.3f, 0.42f), new Vector3(0.66f, 0.3f, 0.42f), 5, 0.016f, Palette.Steel);

        Basis tilt = Pitch(-0.3f);
        Vector3 c = new Vector3(0.5f, 0.21f, 0.2f);
        k.Box(c, new Vector3(0.3f, 0.025f, 0.48f), ElectricDrillWornPlate(), tilt);
        k.Box(c + new Vector3(-0.155f, 0.05f, 0), new Vector3(0.025f, 0.1f, 0.48f), Palette.Oxide, tilt);
        k.Box(c + new Vector3(0.155f, 0.05f, 0), new Vector3(0.025f, 0.1f, 0.48f), Palette.Oxide, tilt);
        k.Rod(new Vector3(0.37f, 0, 0.06f), new Vector3(0.37f, 0.15f, 0.06f), 0.018f, Palette.DarkIron, 6);
        k.Rod(new Vector3(0.63f, 0, 0.06f), new Vector3(0.63f, 0.15f, 0.06f), 0.018f, Palette.DarkIron, 6);

        Material ore = Palette.Weathered(new Color(0.42f, 0.36f, 0.3f), 0.5f, 0.45f, rust: 0.5f, grime: 0.2f, streaks: 0f, wear: 0.8f);
        for (int i = 0; i < 3; i++)
        {
            float t = ((i / 3f) + k.Phase) % 1f;
            float zz = 0.42f - (t * 0.4f);
            k.Ball(new Vector3(0.45f + (i % 2 * 0.1f), 0.3f - (t * 0.13f), zz), 0.035f, ore);
        }
    }

    /// <summary>A finned oil transformer on the east sill with three insulator bushings and the feed cable up to the top drive.</summary>
    private static void ElectricDrillTransformer(Kit k)
    {
        Material g = Palette.Weathered(new Color(0.44f, 0.44f, 0.41f), 0.35f, 0.5f, rust: 0.3f, grime: 0.45f, streaks: 0.6f, wear: 0.8f, panel: 0.5f);
        Vector3 t = new Vector3(1.4f, 0.17f, 0.62f);
        k.Bevel(t.X - 0.24f, t.Z - 0.2f, 0.48f, 0.4f, 0.46f, 0.05f, g, t.Y);
        k.Slab(t.X - 0.27f, t.Z - 0.23f, 0.54f, 0.46f, 0.04f, ElectricDrillLid(), t.Y + 0.46f);
        k.Rivets(new Vector3(t.X - 0.24f, t.Y + 0.52f, t.Z + 0.21f), new Vector3(t.X + 0.24f, t.Y + 0.52f, t.Z + 0.21f), 6, 0.016f, Palette.Steel);

        // Radiator fins on the east and south faces.
        for (int i = 0; i < 6; i++)
        {
            float z = t.Z - 0.15f + (i * 0.06f);
            k.Box(new Vector3(t.X + 0.3f, t.Y + 0.22f, z), new Vector3(0.1f, 0.34f, 0.022f), Palette.DarkIron);
        }

        for (int i = 0; i < 5; i++)
        {
            float x = t.X - 0.16f + (i * 0.08f);
            k.Box(new Vector3(x, t.Y + 0.22f, t.Z + 0.25f), new Vector3(0.022f, 0.34f, 0.1f), Palette.DarkIron);
        }

        // Insulator bushings: glazed porcelain stacks with copper caps.
        Material glaze = Palette.Weathered(new Color(0.88f, 0.86f, 0.8f), 0.1f, 0.25f, rust: 0f, grime: 0.35f, streaks: 0.3f, wear: 0.5f);
        for (int i = 0; i < 3; i++)
        {
            Vector3 p = new Vector3(t.X - 0.14f + (i * 0.14f), t.Y + 0.5f, t.Z - 0.04f);
            for (int s = 0; s < 3; s++)
            {
                k.Cyl(p + new Vector3(0, s * 0.06f, 0), 0.05f, 0.04f, glaze, 0.032f, 12);
            }

            k.Cyl(p + new Vector3(0, 0.18f, 0), 0.025f, 0.05f, Palette.Copper, -1, 8);
            k.Rod(p + new Vector3(0, 0.2f, 0), p + new Vector3(0.04f, 0.2f, 0.18f), 0.014f, Palette.Copper, 6);
        }

        k.Rod(new Vector3(t.X - 0.1f, t.Y + 0.7f, t.Z + 0.14f), new Vector3(t.X + 0.18f, t.Y + 0.7f, t.Z + 0.14f), 0.018f, Palette.Copper, 6);
        k.Box(new Vector3(t.X - 0.18f, t.Y + 0.52f, t.Z - 0.12f), new Vector3(0.1f, 0.03f, 0.06f), Palette.Hazard);

        // Feed cable from the bushings to the motor's terminal box, sagging across.
        Vector3 mt = _electricDrillBore + new Vector3(0.18f, 1.08f + 0.14f + 0.2f + (Mathf.Sin(k.Spin) * 0.05f), 0.02f);
        k.Cable(new Vector3(t.X - 0.14f, t.Y + 0.73f, t.Z - 0.04f), mt + new Vector3(0.05f, 0, 0), 0.18f, Palette.Rubber);

        // Oil gauge and drain valve.
        k.Gauge(new Vector3(t.X - 0.12f, t.Y + 0.5f, t.Z + 0.14f));
        k.Valve(new Vector3(t.X + 0.18f, t.Y + 0.5f, t.Z + 0.12f), Palette.Oxide);
    }

    /// <summary>The switch cabinet on the south-east, with its door, vent, indicator lamps and a cable conduit to the transformer.</summary>
    private static void ElectricDrillCabinet(Kit k, Color accent)
    {
        Material g = ElectricDrillGirder();
        Vector3 c = new Vector3(1.48f, 0.17f, 1.38f);
        k.Bevel(c.X - 0.24f, c.Z - 0.18f, 0.48f, 0.36f, 0.62f, 0.04f, g, c.Y);
        k.Slab(c.X - 0.27f, c.Z - 0.21f, 0.54f, 0.42f, 0.04f, ElectricDrillLid(), c.Y + 0.62f);

        // Door on the south face with hinges and handle.
        Vector3 door = new Vector3(c.X - 0.05f, c.Y + 0.3f, c.Z + 0.185f);
        k.Box(door, new Vector3(0.3f, 0.48f, 0.015f), Palette.Oxide);
        k.Box(door + new Vector3(0.11f, 0, 0.012f), new Vector3(0.025f, 0.08f, 0.02f), Palette.Steel);
        k.Rivets(new Vector3(door.X - 0.16f, door.Y + 0.18f, door.Z + 0.01f), new Vector3(door.X - 0.16f, door.Y - 0.18f, door.Z + 0.01f), 2, 0.02f, Palette.Steel);
        k.Box(door + new Vector3(0, 0.15f, 0.01f), new Vector3(0.14f, 0.05f, 0.008f), Palette.Hazard);
        k.Vent(new Vector3(c.X + 0.25f, c.Y + 0.3f, c.Z), 0.22f, 0.2f, Vector3.Right, Palette.DarkIron);

        // Indicator lamps above the door: the accent one blinks on a 4-frame beat, an amber one steady.
        bool on = ((int)(k.Phase * 16) % 4) < 2;
        Vector3 l1 = new Vector3(c.X + 0.15f, c.Y + 0.5f, c.Z + 0.19f);
        k.Cyl(l1, 0.03f, 0.03f, Palette.DarkIron, -1, 10);
        k.Ball(l1 + new Vector3(0, 0, 0.02f), 0.028f, on ? Palette.Glow(accent, 3f) : Palette.Paint(Muted(accent), 0.1f, 0.3f));
        Vector3 l2 = new Vector3(c.X + 0.15f, c.Y + 0.38f, c.Z + 0.19f);
        k.Ball(l2 + new Vector3(0, 0, 0.02f), 0.026f, Palette.Glow(new Color(1f, 0.6f, 0.2f), 2f));
        // A strip of small status lamps beside the door.
        Color[] status = [new Color(0.4f, 1f, 0.45f), new Color(1f, 0.75f, 0.3f), accent];
        for (int i = 0; i < 3; i++)
        {
            k.Ball(new Vector3(c.X + 0.15f, c.Y + 0.26f - (i * 0.06f), c.Z + 0.205f), 0.022f, Palette.Glow(status[i], 2.2f));
        }

        if (on)
        {
            k.Light(l1 + new Vector3(0, 0, 0.08f), accent, 0.5f, 0.5f);
        }

        // Beacon mast on the roof.
        Vector3 bm = new Vector3(c.X + 0.16f, c.Y + 0.66f, c.Z - 0.08f);
        k.Rod(bm, bm + new Vector3(0, 0.3f, 0), 0.015f, Palette.DarkIron, 6);
        k.Cyl(bm + new Vector3(0, 0.3f, 0), 0.04f, 0.06f, on ? Palette.Glow(accent, 2.5f) : Palette.Paint(Muted(accent), 0.1f, 0.3f), -1, 10);
        k.Cyl(bm + new Vector3(0, 0.36f, 0), 0.045f, 0.015f, Palette.DarkIron, -1, 10);
        k.Clutter(c.X - 0.22f, c.Z - 0.02f, 0.3f, 0.16f, c.Y + 0.66f, 7, 2, Palette.DarkIron);

        // Two porcelain lead-in insulators where the feed from the transformer enters the roof.
        Material porcelain = Palette.Weathered(new Color(0.88f, 0.86f, 0.8f), 0.1f, 0.25f, rust: 0f, grime: 0.35f, streaks: 0.3f, wear: 0.5f);
        for (int i = 0; i < 2; i++)
        {
            Vector3 p = new Vector3(c.X - 0.14f + (i * 0.12f), c.Y + 0.66f, c.Z - 0.12f);
            k.Cyl(p, 0.04f, 0.04f, porcelain, 0.028f, 10);
            k.Cyl(p + new Vector3(0, 0.045f, 0), 0.036f, 0.035f, porcelain, 0.024f, 10);
            k.Cyl(p + new Vector3(0, 0.08f, 0), 0.018f, 0.03f, Palette.Copper, -1, 6);
            k.Cable(p + new Vector3(0, 0.1f, 0), new Vector3(1.4f - 0.04f + (i * 0.08f), 0.83f, 0.82f), 0.04f, Palette.Rubber);
        }

        // Conduit from the transformer down and across to the cabinet.
        k.Pipe(0.022f, Palette.DarkIron, new Vector3(1.3f, 0.3f, 0.86f), new Vector3(1.3f, 0.3f, 1.2f));
        k.Pipe(0.018f, Palette.Copper, new Vector3(1.6f, 0.3f, 0.86f), new Vector3(1.6f, 0.3f, 1.2f));
    }

    /// <summary>Spare auger sections racked on timber sleepers south of the mast, and a coiled lifting chain.</summary>
    private static void ElectricDrillRack(Kit k)
    {
        foreach (float x in new[] { 0.2f, 0.7f })
        {
            k.Slab(x, 1.3f, 0.08f, 0.26f, 0.06f, Palette.Timber);
        }

        for (int i = 0; i < 3; i++)
        {
            float z = 1.36f + (i * 0.065f);
            const float y = 0.09f;
            k.Rod(new Vector3(0.12f, y, z), new Vector3(0.86f, y, z), 0.03f, ElectricDrillLid(), 8);
            for (int f = 0; f < 4; f++)
            {
                k.Ring(new Vector3(0.34f + (f * 0.13f), y, z), 0.02f, 0.045f, ElectricDrillWornPlate(), Roll(Mathf.Pi / 2));
            }
        }

        k.Rod(new Vector3(0.38f, 0.16f, 1.43f), new Vector3(0.76f, 0.16f, 1.43f), 0.03f, ElectricDrillLid(), 8);
        k.Ring(new Vector3(0.95f, 0.02f, 1.5f), 0.04f, 0.07f, Palette.DarkIron);
    }
}
