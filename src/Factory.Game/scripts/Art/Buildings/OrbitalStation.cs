using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The orbital logistics station: a vessel standing in a coil launch collar, a cargo hall with a drone roost on its roof, a tracking mast and a radiator bank.</summary>
    private static ModelDef OrbitalStationModel => new("orbital-station", 4, 4, 3.4f, OrbitalStationBuild, Frames: 16, Fps: 8, Glows: true, Reach: 1.4f, Puffs: [(new Vector3(2.15f, 0.62f, 1.55f), Emit.Vapor)]);

    /// <summary>Centre of the launch collar on the ground (vessels and drones leave from here).</summary>
    private static readonly Vector3 OrbitalStationAxis = new Vector3(2.15f, 0, 1.5f);

    /// <summary>Top of the cradle deck.</summary>
    private const float OrbitalStationDeck = 0.5f;

    /// <summary>Roof of the cargo hall, where the drone cradles sit.</summary>
    private const float OrbitalStationRoof = 0.74f;

    private static Material OrbitalStationBlack => Palette.Paint(new Color(0.035f, 0.032f, 0.03f), 0, 1);

    /// <summary>Polished alloy: clamp pads, rails and fin edges kept bright by handling.</summary>
    private static Material OrbitalStationAlloy => Palette.Weathered(new Color(0.8f, 0.79f, 0.75f), 0.6f, 0.28f, rust: 0f, grime: 0.3f, streaks: 0.2f, wear: 0.4f);

    private static void OrbitalStationBuild(Kit k, Color accent)
    {
        OrbitalStationCradle(k, accent);
        OrbitalStationVessel(k, accent);
        OrbitalStationHall(k, accent);
        OrbitalStationRoost(k, accent);
        OrbitalStationMast(k, accent);
        OrbitalStationPower(k, accent);
        OrbitalStationSpare(k, accent);
        OrbitalStationRack(k, accent);
        OrbitalStationCharge(k, accent);
    }

    /// <summary>The cradle: a round composite deck on six legs, its coil collar round the launch well, and a stair up from the south.</summary>
    private static void OrbitalStationCradle(Kit k, Color accent)
    {
        Vector3 c = OrbitalStationAxis;

        // Six raked legs on concrete footings, each bolted down.
        for (int i = 0; i < 6; i++)
        {
            float a = (i * Mathf.Tau / 6) + 0.26f;
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 foot = c + (dir * 0.98f);
            k.Bevel(foot.X - 0.11f, foot.Z - 0.11f, 0.22f, 0.22f, 0.07f, 0.05f, Palette.Concrete);
            k.BoltCircle(foot + new Vector3(0, 0.07f, 0), 0.075f, 4, Palette.Steel);
            k.Rod(foot + new Vector3(0, 0.07f, 0), c + (dir * 0.74f) + new Vector3(0, OrbitalStationDeck - 0.1f, 0), 0.045f, Palette.HullDark, 8);
            k.Cyl(foot + new Vector3(0, 0.07f, 0), 0.06f, 0.06f, Palette.Steel, -1, 8);
        }

        // Deck: dark composite disc with a bone ceramic rim and a polished walking ring.
        k.Cyl(c + new Vector3(0, OrbitalStationDeck - 0.12f, 0), 0.8f, 0.12f, Palette.HullDark, 0.86f, 24);
        k.Ring(c + new Vector3(0, OrbitalStationDeck, 0), 0.8f, 0.88f, Palette.Hull);
        k.Ring(c + new Vector3(0, OrbitalStationDeck + 0.005f, 0), 0.62f, 0.66f, OrbitalStationAlloy);
        k.BoltCircle(c + new Vector3(0, OrbitalStationDeck, 0), 0.74f, 24, Palette.Steel);

        // Railing stanchions round the south half of the rim.
        Vector3 prev = Vector3.Zero;
        for (int i = 0; i <= 6; i++)
        {
            float a = 0.35f + (i * 0.42f);
            Vector3 p = c + new Vector3(Mathf.Cos(a) * 0.84f, OrbitalStationDeck, Mathf.Sin(a) * 0.84f);
            k.Rod(p, p + new Vector3(0, 0.2f, 0), 0.012f, Palette.Steel, 5);
            if (i > 0)
            {
                k.Rod(prev + new Vector3(0, 0.2f, 0), p + new Vector3(0, 0.2f, 0), 0.013f, OrbitalStationAlloy, 5);
            }

            prev = p;
        }

        // The coil collar: a squat bone ring of twelve copper coil blocks with chase lamps between them.
        Vector3 deck = c + new Vector3(0, OrbitalStationDeck, 0);
        k.Cyl(deck, 0.56f, 0.08f, Palette.Hull, 0.54f, 24);
        k.Cyl(deck + new Vector3(0, 0.08f, 0), 0.42f, 0.012f, OrbitalStationBlack, -1, 24);
        for (int i = 0; i < 12; i++)
        {
            float a = i * Mathf.Tau / 12;
            Vector3 at = deck + new Vector3(Mathf.Cos(a) * 0.49f, 0.13f, Mathf.Sin(a) * 0.49f);
            k.Box(at, new Vector3(0.1f, 0.1f, 0.13f), Palette.Copper, Yaw(-a));
            k.Box(at + new Vector3(0, 0.06f, 0), new Vector3(0.11f, 0.025f, 0.14f), Palette.HullDark, Yaw(-a));

            // Lamps chase round the collar twice a loop.
            float lead = k.Phase * 24 % 12;
            float behind = (lead - i + 12) % 12;
            bool lit = behind < 3;
            float b = (i + 0.5f) * Mathf.Tau / 12;
            Vector3 lamp = deck + new Vector3(Mathf.Cos(b) * 0.52f, 0.1f, Mathf.Sin(b) * 0.52f);
            k.Ball(lamp, 0.026f, lit ? Palette.Glow(accent, 3f) : Palette.Glow(accent, 0.6f));
        }

        k.Light(deck + new Vector3(0, 0.25f, 0.35f), accent, 1.6f, 1.2f);

        // Stair down the south side to the ground, polished treads.
        Vector3 top = c + new Vector3(-0.35f, OrbitalStationDeck, 0.82f);
        for (int i = 0; i < 5; i++)
        {
            float f = i / 5f;
            k.Box(top + new Vector3(0, -f * OrbitalStationDeck, f * 0.55f), new Vector3(0.26f, 0.025f, 0.1f), i == 0 ? Palette.HullDark : OrbitalStationAlloy);
        }

        foreach (float dx in new[] { -0.14f, 0.14f })
        {
            k.Rod(top + new Vector3(dx, 0, -0.03f), top + new Vector3(dx, -OrbitalStationDeck, 0.6f), 0.02f, Palette.HullDark, 6);
            k.Rod(top + new Vector3(dx, 0.22f, -0.03f), top + new Vector3(dx, 0.22f - OrbitalStationDeck, 0.6f), 0.012f, Palette.Steel, 5);
        }
    }

    /// <summary>The vessel in the collar: a stubby bone freighter with a dark heat-shield skirt, three fins, a cargo door and clamp arms.</summary>
    private static void OrbitalStationVessel(Kit k, Color accent)
    {
        Vector3 b = OrbitalStationAxis + new Vector3(0, OrbitalStationDeck + 0.1f, 0);
        k.Cyl(b, 0.34f, 0.16f, Palette.HullDark, 0.31f, 20);
        k.Cyl(b + new Vector3(0, 0.16f, 0), 0.3f, 0.8f, Palette.Hull, 0.29f, 20);
        k.Cyl(b + new Vector3(0, 0.96f, 0), 0.29f, 0.5f, Palette.Hull, 0.12f, 20);
        k.Cyl(b + new Vector3(0, 1.46f, 0), 0.12f, 0.1f, Palette.HullDark, 0.05f, 12);
        k.Ball(b + new Vector3(0, 1.58f, 0), 0.03f, Palette.Glow(new Color(1f, 0.32f, 0.25f), (k.Phase % 0.25f) < 0.07f ? 3.5f : 0.8f));

        // Seam bands with rivets.
        foreach (float y in new[] { 0.16f, 0.46f, 0.96f })
        {
            k.Cyl(b + new Vector3(0, y - 0.012f, 0), 0.305f, 0.024f, Palette.HullDark, -1, 20);
        }

        for (int i = 0; i < 10; i++)
        {
            float a = i * Mathf.Tau / 10;
            k.Ball(b + new Vector3(Mathf.Cos(a) * 0.3f, 0.62f, Mathf.Sin(a) * 0.3f), 0.022f, Palette.Steel);
        }

        // Cargo door on the south face, with hinges and a status strip.
        Vector3 door = b + new Vector3(0, 0.5f, 0.29f);
        k.Box(door, new Vector3(0.28f, 0.42f, 0.03f), Palette.HullDark);
        k.Box(door + new Vector3(0, 0, 0.018f), new Vector3(0.22f, 0.36f, 0.012f), Palette.Hull);
        k.Box(door + new Vector3(0, 0.15f, 0.03f), new Vector3(0.16f, 0.03f, 0.01f), Palette.Glow(accent, 2f));
        k.Rivets(door + new Vector3(-0.13f, -0.16f, 0.025f), door + new Vector3(-0.13f, 0.16f, 0.025f), 3, 0.022f, Palette.Steel);

        // Cockpit-less freighter: a dark sensor band near the top.
        k.Cyl(b + new Vector3(0, 1.16f, 0), 0.235f, 0.06f, Palette.Glass, 0.2f, 20);

        // Three fins.
        for (int i = 0; i < 3; i++)
        {
            float a = (i * Mathf.Tau / 3) + 0.5f;
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            k.Box(b + (dir * 0.38f) + new Vector3(0, 0.22f, 0), new Vector3(0.2f, 0.34f, 0.035f), Palette.HullDark, Yaw(-a));
            k.Box(b + (dir * 0.47f) + new Vector3(0, 0.12f, 0), new Vector3(0.03f, 0.1f, 0.05f), OrbitalStationAlloy, Yaw(-a));
        }

        // Three clamp arms from the collar to the hull's waist, swinging back a little and in again once a loop.
        float open = (1 - Mathf.Cos(k.Spin)) * 0.06f;
        for (int i = 0; i < 3; i++)
        {
            float a = (i * Mathf.Tau / 3) + 1.55f;
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 root = OrbitalStationAxis + (dir * 0.58f) + new Vector3(0, OrbitalStationDeck + 0.18f, 0);
            Vector3 pad = OrbitalStationAxis + (dir * (0.33f + open)) + new Vector3(0, OrbitalStationDeck + 0.55f, 0);
            k.Box(root, new Vector3(0.12f, 0.12f, 0.12f), Palette.HullDark, Yaw(-a));
            k.Rod(root, pad, 0.032f, Palette.Steel, 8);
            k.Rod(root + new Vector3(0, -0.05f, 0), pad + (dir * 0.05f) + new Vector3(0, -0.18f, 0), 0.02f, OrbitalStationAlloy, 6);
            k.Box(pad, new Vector3(0.05f, 0.14f, 0.1f), Palette.Rubber, Yaw(-a));
        }
    }

    /// <summary>The cargo hall: a long dark-composite store on skids along the south-west, bone roof panels, a roller door and vents on the south face.</summary>
    private static void OrbitalStationHall(Kit k, Color accent)
    {
        const float x0 = 0.12f, x1 = 1.95f, z0 = 2.5f, z1 = 3.8f;

        // Skid rails on footings.
        foreach (float z in new[] { z0 + 0.12f, z1 - 0.12f })
        {
            foreach (float x in new[] { x0 + 0.1f, 1.05f, x1 - 0.1f })
            {
                k.Bevel(x - 0.1f, z - 0.08f, 0.2f, 0.16f, 0.04f, 0.03f, Palette.Concrete);
            }

            k.Box(new Vector3((x0 + x1) / 2, 0.07f, z), new Vector3(x1 - x0 + 0.04f, 0.06f, 0.09f), Palette.DarkIron);
        }

        // Body: dark lower walls, bone upper panels in bays, a chamfered roof deck.
        k.Bevel(x0 + 0.04f, z0, x1 - x0 - 0.08f, z1 - z0, 0.34f, 0.08f, Palette.HullDark, 0.1f);
        k.Bevel(x0 + 0.06f, z0 + 0.02f, x1 - x0 - 0.12f, z1 - z0 - 0.04f, 0.26f, 0.08f, Palette.Hull, 0.44f);
        k.Bevel(x0 + 0.02f, z0 - 0.02f, x1 - x0 - 0.04f, z1 - z0 + 0.04f, 0.04f, 0.1f, Palette.HullDark, OrbitalStationRoof - 0.04f);

        // Frame posts dividing the bays on the south face, with bolts.
        for (int i = 0; i < 5; i++)
        {
            float x = x0 + 0.1f + (i * 0.41f);
            k.Box(new Vector3(x, 0.42f, z1 + 0.01f), new Vector3(0.05f, 0.62f, 0.04f), Palette.HullDark);
            k.Rivets(new Vector3(x, 0.2f, z1 + 0.035f), new Vector3(x, 0.66f, z1 + 0.035f), 3, 0.022f, Palette.Steel);
        }

        // Roller door in the second bay: alloy slats in a dark frame, rubber seal at the foot.
        float dx = 0.72f;
        k.Box(new Vector3(dx, 0.36f, z1 + 0.015f), new Vector3(0.38f, 0.5f, 0.03f), OrbitalStationBlack);
        for (int i = 0; i < 6; i++)
        {
            k.Box(new Vector3(dx, 0.15f + (i * 0.075f), z1 + 0.03f), new Vector3(0.34f, 0.05f, 0.02f), Palette.Steel);
        }

        k.Box(new Vector3(dx, 0.11f, z1 + 0.035f), new Vector3(0.34f, 0.025f, 0.03f), Palette.Rubber);
        k.Box(new Vector3(dx, 0.63f, z1 + 0.03f), new Vector3(0.42f, 0.06f, 0.05f), Palette.HullDark);
        k.Box(new Vector3(dx + 0.24f, 0.52f, z1 + 0.03f), new Vector3(0.04f, 0.04f, 0.02f), Palette.Glow(accent, 2f));

        // Louvred vents and a personnel hatch in the other bays.
        k.Vent(new Vector3(1.33f, 0.56f, z1 + 0.012f), 0.26f, 0.14f, Vector3.Back, Palette.Steel);
        k.Vent(new Vector3(0.31f, 0.56f, z1 + 0.012f), 0.26f, 0.14f, Vector3.Back, Palette.Steel);
        k.Box(new Vector3(1.72f, 0.32f, z1 + 0.015f), new Vector3(0.24f, 0.42f, 0.03f), Palette.HullDark);
        k.Box(new Vector3(1.8f, 0.32f, z1 + 0.035f), new Vector3(0.025f, 0.08f, 0.02f), OrbitalStationAlloy);
        k.Box(new Vector3(1.72f, 0.12f, z1 + 0.1f), new Vector3(0.3f, 0.03f, 0.14f), OrbitalStationAlloy);

        // Cargo canisters waiting by the door, strapped.
        foreach ((float x, float z, float y) in new[] { (0.3f, 3.93f, 0f), (0.48f, 3.92f, 0f), (0.39f, 3.92f, 0.2f) })
        {
            k.Cyl(new Vector3(x, y, z), 0.085f, 0.19f, Palette.Hull, -1, 12);
            k.Cyl(new Vector3(x, y + 0.08f, z), 0.088f, 0.03f, Palette.Paint(Muted(accent), 0.2f, 0.5f), -1, 12);
        }

        // Transfer gallery: a covered tube from the hall's north-east corner up to the cradle deck.
        Vector3 from = new Vector3(1.6f, OrbitalStationRoof - 0.15f, z0 - 0.02f);
        Vector3 to = OrbitalStationAxis + new Vector3(-0.45f, OrbitalStationDeck - 0.02f, 0.62f);
        k.Rod(from, to, 0.11f, Palette.Hull, 12);
        k.Rod(from, from + ((to - from) * 0.12f), 0.13f, Palette.HullDark, 12);
        k.Rod(to + ((from - to) * 0.18f), to, 0.13f, Palette.HullDark, 12);
        k.Rod(from + ((to - from) * 0.5f), from + ((to - from) * 0.5f) + new Vector3(0, -0.6f, 0), 0.03f, Palette.HullDark, 6);
    }

    /// <summary>The drone roost on the hall roof: ten charging cradles in two rows, three drones home, one hovering in to land.</summary>
    private static void OrbitalStationRoost(Kit k, Color accent)
    {
        float y = OrbitalStationRoof;
        Material mark = Palette.Weathered(new Color(0.56f, 0.53f, 0.46f), 0f, 0.7f, rust: 0f, grime: 0.7f, streaks: 0.2f, wear: 0.5f);
        k.Slab(0.22f, 2.62f, 1.62f, 1.06f, 0.012f, Palette.DarkIron, y);
        foreach (float lz in new[] { 2.64f, 3.15f, 3.66f })
        {
            k.Slab(0.24f, lz, 1.58f, 0.024f, 0.006f, mark, y + 0.012f);
        }

        for (int i = 0; i < 6; i++)
        {
            k.Slab(0.2f + (i * 0.32f), 2.64f, 0.025f, 1.04f, 0.006f, mark, y + 0.012f);
        }

        for (int row = 0; row < 2; row++)
        {
            for (int i = 0; i < 5; i++)
            {
                float x = 0.38f + (i * 0.32f), z = 2.88f + (row * 0.56f);
                k.Cyl(new Vector3(x, y, z), 0.13f, 0.035f, Palette.HullDark, 0.12f, 8);
                k.Ring(new Vector3(x, y + 0.036f, z), 0.075f, 0.095f, OrbitalStationAlloy);

                // Charge lamp: blinks on a 5-frame-ish beat, staggered per cradle.
                int n = (row * 5) + i;
                bool on = ((int)((k.Phase * 16) + (n * 3)) % 5) < 3;
                k.Ball(new Vector3(x + 0.1f, y + 0.04f, z + 0.1f), 0.024f, Palette.Glow(accent, on ? 2.6f : 0.5f));
                if ((n == 1) || (n == 4) || (n == 7))
                {
                    OrbitalStationDrone(k, new Vector3(x, y + 0.04f, z), n * 0.7f, 0);
                }
            }
        }

        // One drone settling onto cradle 8: dips down and climbs back once a loop.
        float bob = 0.25f + (0.12f * Mathf.Cos(k.Spin));
        Vector3 hover = new Vector3(0.38f + (3 * 0.32f), y + 0.04f + bob, 3.44f);
        OrbitalStationDrone(k, hover, 0.3f, k.Spin * 4);
        k.Ball(hover + new Vector3(0, -0.05f, 0), 0.022f, Palette.Glow(accent, 3f));

        // A guard rail on the roof's south edge.
        for (int i = 0; i < 4; i++)
        {
            k.Rod(new Vector3(0.24f + (i * 0.52f), y, 3.76f), new Vector3(0.24f + (i * 0.52f), y + 0.14f, 3.76f), 0.012f, Palette.Steel, 5);
        }

        k.Rod(new Vector3(0.24f, y + 0.14f, 3.76f), new Vector3(1.8f, y + 0.14f, 3.76f), 0.012f, OrbitalStationAlloy, 5);
    }

    /// <summary>A small logistics drone: a bone pod on four rotor rings.</summary>
    private static void OrbitalStationDrone(Kit k, Vector3 at, float yaw, float rotor)
    {
        Kit d = k.Group(at, Yaw(yaw));
        d.Box(new Vector3(0, 0.04f, 0), new Vector3(0.1f, 0.05f, 0.08f), Palette.Hull);
        d.Box(new Vector3(0, 0.015f, 0), new Vector3(0.07f, 0.03f, 0.06f), Palette.HullDark);
        foreach ((float x, float z) in new[] { (-0.07f, -0.06f), (0.07f, -0.06f), (-0.07f, 0.06f), (0.07f, 0.06f) })
        {
            d.Ring(new Vector3(x, 0.05f, z), 0.03f, 0.042f, Palette.HullDark);
            d.Box(new Vector3(x, 0.055f, z), new Vector3(0.07f, 0.006f, 0.012f), Palette.Steel, Yaw(rotor));
        }
    }

    /// <summary>The tracking mast at the north-west: a lattice tower with a turning dish, an aerial and a beacon.</summary>
    private static void OrbitalStationMast(Kit k, Color accent)
    {
        Vector3 c = new Vector3(0.62f, 0, 0.6f);
        const float h = 2.3f;
        float[] sx = [-1, 1, 1, -1], sz = [-1, -1, 1, 1];
        k.Bevel(c.X - 0.36f, c.Z - 0.36f, 0.72f, 0.72f, 0.08f, 0.12f, Palette.Concrete);
        for (int i = 0; i < 4; i++)
        {
            Vector3 foot = c + new Vector3(sx[i] * 0.28f, 0.08f, sz[i] * 0.28f);
            Vector3 head = c + new Vector3(sx[i] * 0.1f, h, sz[i] * 0.1f);
            k.Rod(foot, head, 0.028f, Palette.HullDark, 6);
            k.BoltCircle(foot, 0.05f, 4, Palette.Steel);

            // Cross braces on each face, in three stages.
            int j = (i + 1) % 4;
            for (int s = 0; s < 3; s++)
            {
                float f0 = s / 3f, f1 = (s + 1) / 3f;
                Vector3 a0 = foot.Lerp(head, f0), a1 = foot.Lerp(head, f1);
                Vector3 b1 = (c + new Vector3(sx[j] * 0.28f, 0.08f, sz[j] * 0.28f)).Lerp(c + new Vector3(sx[j] * 0.1f, h, sz[j] * 0.1f), f1);
                k.Rod(a0, b1, 0.012f, Palette.Steel, 4);
                k.Rod(a1, b1, 0.014f, Palette.HullDark, 4);
            }
        }

        // Equipment cabinet at the foot, with a lamp.
        k.Bevel(c.X + 0.12f, c.Z + 0.22f, 0.3f, 0.2f, 0.42f, 0.04f, Palette.Hull, 0.08f);
        k.Slab(c.X + 0.1f, c.Z + 0.2f, 0.34f, 0.24f, 0.04f, Palette.HullDark, 0.5f);
        k.Vent(new Vector3(c.X + 0.27f, 0.3f, c.Z + 0.425f), 0.2f, 0.12f, Vector3.Back, Palette.Steel);
        k.Ball(new Vector3(c.X + 0.36f, 0.44f, c.Z + 0.43f), 0.024f, Palette.Glow(accent, 2.2f));
        k.Ladder(c + new Vector3(-0.2f, 0.08f, 0.3f), c + new Vector3(-0.07f, h - 0.1f, 0.12f), Vector3.Back, Palette.Steel);

        // Head platform and the dish, which sweeps a full turn each loop.
        Vector3 head0 = c + new Vector3(0, h, 0);
        k.Cyl(head0, 0.2f, 0.06f, Palette.HullDark, -1, 12);
        k.Cyl(head0 + new Vector3(0, 0.06f, 0), 0.08f, 0.12f, Palette.Hull, 0.07f, 12);
        Kit mount = k.Group(head0 + new Vector3(0, 0.18f, 0), Yaw(k.Spin));
        mount.Box(new Vector3(0, 0.04f, 0), new Vector3(0.14f, 0.08f, 0.1f), Palette.HullDark);
        Kit dish = mount.Group(new Vector3(0.05f, 0.12f, 0), Roll(-0.75f));
        dish.Cyl(new Vector3(0.0f, 0, 0), 0.04f, 0.04f, Palette.Steel, -1, 8);
        dish.Cyl(new Vector3(0, 0.04f, 0), 0.06f, 0.08f, Palette.Hull, 0.36f, 20);
        dish.Cyl(new Vector3(0, 0.115f, 0), 0.33f, 0.012f, Palette.HullDark, -1, 20);
        dish.Rod(new Vector3(0, 0.12f, 0), new Vector3(0, 0.36f, 0), 0.012f, Palette.Steel, 5);
        dish.Ball(new Vector3(0, 0.37f, 0), 0.03f, OrbitalStationAlloy);

        // Whip aerial and beacon above the dish.
        k.Rod(head0 + new Vector3(-0.15f, 0.06f, -0.12f), head0 + new Vector3(-0.15f, 0.85f, -0.12f), 0.012f, Palette.Steel, 5);
        bool blink = (k.Phase % 0.5f) < 0.12f;
        k.Ball(head0 + new Vector3(-0.15f, 0.87f, -0.12f), 0.035f, Palette.Glow(new Color(1f, 0.3f, 0.22f), blink ? 4f : 0.7f));

        // Signal cable down to the cabinet.
        k.Cable(head0 + new Vector3(0.1f, 0, 0.1f), new Vector3(c.X + 0.3f, 0.5f, c.Z + 0.25f), 0.08f, Palette.Rubber);
    }

    /// <summary>The power yard at the south-east: a transformer cabinet with insulators and a bank of radiator fins, cabled to the cradle.</summary>
    private static void OrbitalStationPower(Kit k, Color accent)
    {
        // Skid on footings.
        foreach (float x in new[] { 2.45f, 3.6f })
        {
            k.Bevel(x - 0.1f, 2.62f, 0.2f, 1.16f, 0.05f, 0.04f, Palette.Concrete);
        }

        k.Slab(2.32f, 2.68f, 1.42f, 1.04f, 0.05f, Palette.DarkIron, 0.05f);

        // Transformer cabinet: dark body, bone lid, cooling ribs on the south face.
        k.Bevel(2.42f, 3.05f, 0.62f, 0.6f, 0.5f, 0.06f, Palette.HullDark, 0.1f);
        k.Bevel(2.4f, 3.03f, 0.66f, 0.64f, 0.05f, 0.08f, Palette.Hull, 0.6f);
        for (int i = 0; i < 6; i++)
        {
            k.Box(new Vector3(2.5f + (i * 0.09f), 0.33f, 3.67f), new Vector3(0.03f, 0.38f, 0.04f), Palette.Steel);
        }

        foreach (float x in new[] { 2.55f, 2.73f, 2.91f })
        {
            k.Cyl(new Vector3(x, 0.65f, 3.2f), 0.04f, 0.14f, Palette.Paint(new Color(0.42f, 0.33f, 0.24f), 0.1f, 0.3f), 0.03f, 10);
            for (int r = 0; r < 3; r++)
            {
                k.Cyl(new Vector3(x, 0.67f + (r * 0.04f), 3.2f), 0.055f, 0.012f, Palette.Paint(new Color(0.5f, 0.4f, 0.3f), 0.1f, 0.3f), -1, 10);
            }

            k.Ball(new Vector3(x, 0.8f, 3.2f), 0.025f, Palette.Copper);
        }

        k.Ball(new Vector3(2.95f, 0.48f, 3.68f), 0.026f, Palette.Glow(accent, 2.2f));
        k.Rivets(new Vector3(2.46f, 0.62f, 3.68f), new Vector3(3.02f, 0.62f, 3.68f), 6, 0.022f, Palette.Steel);

        // Radiator wing: a ribbed panel leaning south to the sky, on a strut frame, the station's heat going out.
        Basis lean = Pitch(0.75f);
        Vector3 rc = new Vector3(3.47f, 0.72f, 3.22f);
        k.Box(rc, new Vector3(0.56f, 0.04f, 0.95f), Palette.HullDark, lean);
        for (int i = 0; i < 6; i++)
        {
            float x = 3.24f + (i * 0.092f);
            k.Box(new Vector3(x, rc.Y, rc.Z) + (lean * new Vector3(0, 0.035f, 0)), new Vector3(0.05f, 0.03f, 0.9f), i % 2 == 0 ? Palette.Steel : OrbitalStationAlloy, lean);
        }

        k.Box(rc + (lean * new Vector3(0, 0.03f, -0.48f)), new Vector3(0.6f, 0.06f, 0.06f), Palette.Copper, lean);
        k.Box(rc + (lean * new Vector3(0, 0.03f, 0.48f)), new Vector3(0.6f, 0.06f, 0.06f), Palette.Copper, lean);
        foreach (float x in new[] { 3.24f, 3.7f })
        {
            k.Rod(new Vector3(x, 0.1f, 2.9f), new Vector3(x, 1.0f, 2.9f), 0.03f, Palette.HullDark, 8);
            k.Rod(new Vector3(x, 0.1f, 3.55f), new Vector3(x, 0.42f, 3.55f), 0.03f, Palette.HullDark, 8);
            k.Rod(new Vector3(x, 0.1f, 3.25f), new Vector3(x, 0.72f, 3.25f), 0.02f, Palette.Steel, 6);
            k.Rivets(new Vector3(x, 0.15f, 2.9f), new Vector3(x, 0.15f, 3.55f), 4, 0.022f, Palette.Steel);
        }

        k.Pipe(0.035f, Palette.Copper, new Vector3(3.02f, 0.4f, 3.3f), new Vector3(3.2f, 0.4f, 3.3f));
        k.Pipe(0.035f, Palette.Copper, new Vector3(3.02f, 0.25f, 3.5f), new Vector3(3.2f, 0.25f, 3.5f));

        // Cable loom on stand-offs from the cabinet up to the cradle deck.
        Vector3 deckEdge = OrbitalStationAxis + new Vector3(0.35f, OrbitalStationDeck - 0.06f, 0.75f);
        for (int i = 0; i < 3; i++)
        {
            Vector3 off = new Vector3((i - 1) * 0.05f, 0, 0);
            k.Cable(new Vector3(2.62f, 0.62f, 3.05f) + off, deckEdge + off, 0.12f, Palette.Rubber);
        }

        k.Box(deckEdge + new Vector3(0, -0.03f, 0), new Vector3(0.2f, 0.1f, 0.1f), Palette.HullDark);
    }

    /// <summary>A spare vessel lying on saddles at the east edge, its service panel open, under a small jib crane.</summary>
    private static void OrbitalStationSpare(Kit k, Color accent)
    {
        const float x = 3.55f, z1 = 1.55f;
        foreach (float z in new[] { 0.5f, 1.3f })
        {
            k.Bevel(x - 0.24f, z - 0.08f, 0.48f, 0.16f, 0.05f, 0.04f, Palette.Concrete);
            k.Box(new Vector3(x, 0.14f, z), new Vector3(0.4f, 0.16f, 0.1f), Palette.HullDark);
            k.Rivets(new Vector3(x - 0.15f, 0.16f, z + 0.055f), new Vector3(x + 0.15f, 0.16f, z + 0.055f), 3, 0.022f, Palette.Steel);
        }

        // Hull lying north-south, nose to the north.
        Basis lie = new Basis(Vector3.Right, -Mathf.Pi / 2);
        Kit v = k.Group(new Vector3(x, 0.42f, z1), lie);
        v.Cyl(Vector3.Zero, 0.23f, 0.12f, Palette.HullDark, 0.22f, 18);
        v.Cyl(new Vector3(0, 0.12f, 0), 0.22f, 0.62f, Palette.Hull, -1, 18);
        v.Cyl(new Vector3(0, 0.74f, 0), 0.22f, 0.36f, Palette.Hull, 0.08f, 18);
        v.Cyl(new Vector3(0, 0.3f, 0), 0.225f, 0.02f, Palette.HullDark, -1, 18);
        v.Cyl(new Vector3(0, 0.56f, 0), 0.225f, 0.02f, Palette.HullDark, -1, 18);

        // Open service panel on top, showing dark innards and an accent test lamp.
        k.Box(new Vector3(x, 0.65f, 1.0f), new Vector3(0.18f, 0.02f, 0.26f), OrbitalStationBlack);
        k.Box(new Vector3(x + 0.17f, 0.72f, 1.0f), new Vector3(0.02f, 0.18f, 0.26f), Palette.Hull, Roll(0.4f));
        k.Ball(new Vector3(x - 0.04f, 0.67f, 0.95f), 0.024f, Palette.Glow(accent, 2.4f));

        // Jib crane: post on the west side, boom out over the hull, hook hanging.
        Vector3 post = new Vector3(3.12f, 0, 0.95f);
        k.Bevel(post.X - 0.1f, post.Z - 0.1f, 0.2f, 0.2f, 0.06f, 0.04f, Palette.Concrete);
        k.Cyl(post + new Vector3(0, 0.06f, 0), 0.045f, 1.2f, Palette.HullDark, 0.04f, 10);
        k.Rod(post + new Vector3(0, 1.22f, 0), post + new Vector3(0.62f, 1.22f, 0), 0.03f, Palette.HullDark, 6);
        k.Rod(post + new Vector3(0, 0.95f, 0), post + new Vector3(0.45f, 1.2f, 0), 0.018f, Palette.Steel, 5);
        k.Rod(post + new Vector3(0.45f, 1.2f, 0), post + new Vector3(0.45f, 0.85f, 0), 0.008f, Palette.Steel, 4);
        k.Box(post + new Vector3(0.45f, 0.82f, 0), new Vector3(0.05f, 0.06f, 0.05f), Palette.Hazard);
    }

    /// <summary>The loading rack west of the cradle: canisters waiting in a frame, with a hoist trolley running along its top beam.</summary>
    private static void OrbitalStationRack(Kit k, Color accent)
    {
        const float x0 = 0.15f, x1 = 1.2f, z0 = 1.45f, z1 = 2.3f;
        Material band = Palette.Paint(Muted(accent), 0.2f, 0.5f);
        k.Slab(x0, z0, x1 - x0, z1 - z0, 0.05f, Palette.DarkIron, 0.03f);
        foreach (float x in new[] { x0 + 0.06f, x1 - 0.06f })
        {
            k.Bevel(x - 0.07f, z0 - 0.02f, 0.14f, z1 - z0 + 0.04f, 0.03f, 0.03f, Palette.Concrete);
        }

        k.Rivets(new Vector3(x0 + 0.06f, 0.09f, z1 - 0.03f), new Vector3(x1 - 0.06f, 0.09f, z1 - 0.03f), 6, 0.022f, Palette.Steel);

        // Canisters: two rows of four, two places empty (already loaded).
        for (int row = 0; row < 2; row++)
        {
            for (int i = 0; i < 4; i++)
            {
                if (((row == 0) && (i == 2)) || ((row == 1) && (i == 0)))
                {
                    k.Ring(new Vector3(x0 + 0.16f + (i * 0.25f), 0.09f, z0 + 0.22f + (row * 0.4f)), 0.06f, 0.09f, Palette.Rubber);
                    continue;
                }

                Vector3 at = new Vector3(x0 + 0.16f + (i * 0.25f), 0.08f, z0 + 0.22f + (row * 0.4f));
                k.Cyl(at, 0.1f, 0.26f, Palette.Hull, -1, 14);
                k.Cyl(at + new Vector3(0, 0.1f, 0), 0.103f, 0.04f, band, -1, 14);
                k.Cyl(at + new Vector3(0, 0.26f, 0), 0.07f, 0.03f, Palette.HullDark, -1, 10);
                k.Ball(at + new Vector3(0, 0.3f, 0), 0.025f, Palette.Steel);
            }
        }

        // Frame: four posts and a top beam along x with the trolley.
        foreach (float x in new[] { x0 + 0.05f, x1 - 0.05f })
        {
            foreach (float z in new[] { z0 + 0.03f, z1 - 0.03f })
            {
                k.Box(new Vector3(x, 0.32f, z), new Vector3(0.05f, 0.58f, 0.05f), Palette.HullDark);
            }

            k.Box(new Vector3(x, 0.62f, (z0 + z1) / 2), new Vector3(0.06f, 0.05f, z1 - z0), Palette.HullDark);
        }

        float beamZ = (z0 + z1) / 2;
        k.Box(new Vector3((x0 + x1) / 2, 0.66f, beamZ), new Vector3(x1 - x0, 0.06f, 0.08f), Palette.Steel);
        float tx = x0 + 0.3f + (0.45f * (0.5f - (0.5f * Mathf.Cos(k.Spin))));
        k.Box(new Vector3(tx, 0.62f, beamZ), new Vector3(0.14f, 0.07f, 0.14f), Palette.Yellow);
        k.Rod(new Vector3(tx, 0.58f, beamZ), new Vector3(tx, 0.46f, beamZ), 0.008f, Palette.Steel, 4);
        k.Box(new Vector3(tx, 0.44f, beamZ), new Vector3(0.1f, 0.03f, 0.06f), Palette.HullDark);
    }

    /// <summary>The vessel charge bank east of the cradle: two cell cabinets whose level bars fill as the next vessel charges, cabled to the collar.</summary>
    private static void OrbitalStationCharge(Kit k, Color accent)
    {
        const float x0 = 3.08f;
        foreach (float z in new[] { 1.86f, 2.44f })
        {
            k.Bevel(x0 - 0.04f, z - 0.06f, 0.82f, 0.12f, 0.04f, 0.03f, Palette.Concrete);
        }

        k.Box(new Vector3(x0 + 0.37f, 0.07f, 2.15f), new Vector3(0.78f, 0.05f, 0.62f), Palette.DarkIron);
        for (int i = 0; i < 2; i++)
        {
            float x = x0 + 0.02f + (i * 0.38f);
            k.Bevel(x, 1.9f, 0.34f, 0.5f, 0.42f, 0.04f, Palette.HullDark, 0.1f);
            k.Bevel(x - 0.01f, 1.89f, 0.36f, 0.52f, 0.04f, 0.05f, Palette.Hull, 0.52f);
            k.Cyl(new Vector3(x + 0.1f, 0.56f, 2.05f), 0.035f, 0.05f, Palette.Copper, -1, 10);
            k.Cyl(new Vector3(x + 0.24f, 0.56f, 2.05f), 0.035f, 0.05f, Palette.Copper, -1, 10);
            k.Rivets(new Vector3(x + 0.05f, 0.565f, 2.32f), new Vector3(x + 0.29f, 0.565f, 2.32f), 3, 0.022f, Palette.Steel);

            // Level bar on the south face: five cells, filling once a loop (offset per cabinet).
            k.Box(new Vector3(x + 0.17f, 0.3f, 2.405f), new Vector3(0.1f, 0.34f, 0.012f), Palette.Paint(new Color(0.04f, 0.035f, 0.03f), 0, 1));
            float level = (k.Phase + (i * 0.5f)) % 1f * 6;
            for (int c = 0; c < 5; c++)
            {
                bool lit = c < level - 1;
                k.Box(new Vector3(x + 0.17f, 0.17f + (c * 0.065f), 2.413f), new Vector3(0.07f, 0.045f, 0.01f), Palette.Glow(accent, lit ? 2.4f : 0.4f));
            }

            k.Vent(new Vector3(x + 0.17f, 0.3f, 1.895f), 0.2f, 0.12f, Vector3.Forward, Palette.Steel);
        }

        // Bus bars from the terminals to the collar's east side.
        Vector3 deckEast = OrbitalStationAxis + new Vector3(0.82f, OrbitalStationDeck - 0.08f, 0.25f);
        k.Cable(new Vector3(x0 + 0.12f, 0.6f, 2.05f), deckEast, 0.1f, Palette.Rubber);
        k.Cable(new Vector3(x0 + 0.26f, 0.6f, 2.05f), deckEast + new Vector3(0, 0, 0.06f), 0.14f, Palette.Rubber);
    }
}
