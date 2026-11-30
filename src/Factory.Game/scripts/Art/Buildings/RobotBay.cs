using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Robot Assembly Bay: a salvaged lander manipulator arm welding a helper bot together on an indexing cradle.</summary>
    private static ModelDef RobotBayModel => new("robot-bay", 3, 3, 2.3f, RobotBayBuild, Frames: 16, Fps: 8, Glows: true, Reach: 1.4f, Puffs: [(new Vector3(1.45f, 0.85f, 1.5f), Emit.Sparks)]);

    private static readonly Vector3 RobotBayCradle = new Vector3(1.32f, 0, 1.55f);

    private static readonly Vector3 RobotBayArmBase = new Vector3(2.52f, 0, 1.4f);

    /// <summary>Polished steel where joints and slides rub it bright.</summary>
    private static Material RobotBayPolished => Palette.Weathered(new Color(0.8f, 0.78f, 0.74f), 0.35f, 0.32f, rust: 0f, grime: 0.15f, streaks: 0.1f, wear: 0.6f);

    private static Material RobotBayBlack => Palette.Paint(new Color(0.05f, 0.045f, 0.04f), 0, 1);

    private static void RobotBayBuild(Kit k, Color accent)
    {
        int frame = Mathf.RoundToInt(k.Phase * 16) % 16;

        RobotBayGround(k);
        RobotBayCradleBase(k);
        RobotBayTurntable(k, accent);
        RobotBayBulkhead(k, accent, frame);
        RobotBayRack(k);
        RobotBayDavit(k);
        RobotBayRamp(k);
        RobotBayPower(k);
        RobotBayArm(k, accent);
    }

    /// <summary>Sleepers, an oil stain, scrap and anchor bolts: what the bay stands on.</summary>
    private static void RobotBayGround(Kit k)
    {
        k.Cyl(RobotBayCradle + new Vector3(0.2f, 0, 0.1f), 0.95f, 0.006f, Palette.Paint(new Color(0.08f, 0.07f, 0.055f), 0.3f, 0.35f), -1, 20);
        k.Cyl(new Vector3(2.5f, 0, 1.55f), 0.38f, 0.007f, Palette.Paint(new Color(0.06f, 0.05f, 0.04f), 0.3f, 0.3f), -1, 14);

        // Timber sleepers north-south under the cradle, with bolts.
        foreach (float x in new[] { 0.62f, 2.0f })
        {
            k.Slab(x, 0.85f, 0.2f, 1.45f, 0.07f, Palette.Timber);
            foreach (float z in new[] { 0.95f, 1.6f, 2.2f })
            {
                k.Cyl(new Vector3(x + 0.1f, 0.07f, z), 0.028f, 0.025f, Palette.Steel, -1, 6);
            }
        }

        // Scrap offcuts and a dropped track link on the ground.
        k.Box(new Vector3(2.75f, 0.02f, 2.75f), new Vector3(0.24f, 0.04f, 0.12f), Palette.Rust, Yaw(0.5f));
        k.Box(new Vector3(2.55f, 0.03f, 2.88f), new Vector3(0.14f, 0.05f, 0.08f), Palette.Rubber, Yaw(-0.3f));
        k.Rod(new Vector3(0.1f, 0.025f, 2.9f), new Vector3(0.45f, 0.025f, 2.7f), 0.02f, Palette.DarkIron, 6);
    }

    /// <summary>The cradle's iron ring on stub legs, with rollers under the table.</summary>
    private static void RobotBayCradleBase(Kit k)
    {
        Vector3 c = RobotBayCradle;
        for (int i = 0; i < 6; i++)
        {
            float a = (i * Mathf.Tau / 6) + 0.3f;
            Vector3 p = c + new Vector3(Mathf.Cos(a) * 0.66f, 0, Mathf.Sin(a) * 0.66f);
            k.Slab(p.X - 0.08f, p.Z - 0.08f, 0.16f, 0.16f, 0.03f, Palette.DarkIron, 0.0f);
            k.Slab(p.X - 0.05f, p.Z - 0.05f, 0.1f, 0.1f, 0.2f, Palette.Iron, 0.03f);
            k.Cyl(p + new Vector3(0, 0.23f, 0), 0.045f, 0.05f, Palette.Steel, -1, 10);
        }

        k.Ring(c + new Vector3(0, 0.2f, 0), 0.6f, 0.7f, Palette.Iron);
        k.Cyl(c + new Vector3(0, 0.03f, 0), 0.22f, 0.2f, Palette.DarkIron, 0.18f, 14);
        k.BoltCircle(c + new Vector3(0, 0.23f, 0), 0.66f, 18, Palette.Steel);
    }

    /// <summary>The indexing turntable and the half-built helper bot clamped on it, turning to face the arm.</summary>
    private static void RobotBayTurntable(Kit k, Color accent)
    {
        float turn = 0.45f * Mathf.Sin(k.Spin);
        Kit t = k.Group(RobotBayCradle + new Vector3(0, 0.26f, 0), Yaw(turn));

        // The table: a deck with a hazard-striped rim and four clamps.
        t.Cyl(Vector3.Zero, 0.68f, 0.06f, Palette.DarkIron, -1, 32);
        t.Ring(new Vector3(0, 0.06f, 0), 0.63f, 0.69f, Palette.Hazard);
        t.Ring(new Vector3(0, 0.06f, 0), 0.57f, 0.61f, RobotBayPolished);
        t.Cyl(new Vector3(0, 0.06f, 0), 0.58f, 0.012f, Palette.Iron, -1, 28);
        t.BoltCircle(new Vector3(0, 0.07f, 0), 0.5f, 12, Palette.Steel);
        for (int i = 0; i < 4; i++)
        {
            float a = (i * Mathf.Tau / 4) + (Mathf.Pi / 4);
            Vector3 p = new Vector3(Mathf.Cos(a) * 0.36f, 0.07f, Mathf.Sin(a) * 0.36f);
            t.Box(p + new Vector3(0, 0.04f, 0), new Vector3(0.1f, 0.08f, 0.07f), Palette.Yellow, Yaw(-a));
            t.Box(p + new Vector3(0, 0.09f, 0), new Vector3(0.06f, 0.025f, 0.05f), RobotBayPolished, Yaw(-a));
        }

        // The bot: two track pods, a chassis and a domed sensor head.
        Kit bot = t.Group(new Vector3(0, 0.07f, 0), Basis.FromScale(new Vector3(1.35f, 1.35f, 1.35f)));
        const float y0 = 0f;
        foreach (float sz in new[] { -0.2f, 0.2f })
        {
            bot.Box(new Vector3(0, y0 + 0.08f, sz), new Vector3(0.5f, 0.16f, 0.1f), Palette.Rubber);
            bot.Rod(new Vector3(-0.25f, y0 + 0.08f, sz), new Vector3(-0.25f, y0 + 0.08f, sz * 1.3f), 0.08f, Palette.Rubber, 12);
            bot.Rod(new Vector3(0.25f, y0 + 0.08f, sz), new Vector3(0.25f, y0 + 0.08f, sz * 1.3f), 0.08f, Palette.Rubber, 12);
            for (int j = 0; j < 3; j++)
            {
                bot.Cyl(new Vector3(-0.15f + (j * 0.15f), y0 + 0.08f, sz * 1.27f), 0.045f, 0.02f, Palette.Steel, -1, 8);
            }
        }

        float cy = y0 + 0.16f;
        bot.Bevel(-0.22f, -0.15f, 0.44f, 0.3f, 0.22f, 0.05f, Palette.Hull, cy);
        bot.Slab(-0.2f, -0.13f, 0.18f, 0.26f, 0.02f, RobotBayPolished, cy + 0.22f);
        bot.Rivets(new Vector3(-0.2f, cy + 0.24f, -0.12f), new Vector3(-0.2f, cy + 0.24f, 0.12f), 4, 0.013f, Palette.Steel);
        bot.Vent(new Vector3(0, cy + 0.11f, 0.152f), 0.26f, 0.09f, Vector3.Back, Palette.Steel);
        bot.Vent(new Vector3(0, cy + 0.11f, -0.152f), 0.26f, 0.09f, Vector3.Forward, Palette.Steel);

        // Open bay on the east of the chassis: logic boards showing where the panel is still off.
        bot.Slab(0.04f, -0.12f, 0.17f, 0.24f, 0.02f, RobotBayBlack, cy + 0.22f);
        bot.Slab(0.06f, -0.1f, 0.06f, 0.2f, 0.035f, Palette.Paint(new Color(0.12f, 0.3f, 0.16f), 0.2f, 0.5f), cy + 0.22f);
        bot.Slab(0.14f, -0.1f, 0.05f, 0.2f, 0.035f, Palette.Paint(new Color(0.12f, 0.3f, 0.16f), 0.2f, 0.5f), cy + 0.22f);
        bot.Cable(new Vector3(0.08f, cy + 0.26f, 0.08f), new Vector3(0.18f, cy + 0.26f, -0.06f), 0.03f, Palette.Copper);

        // Sensor head on a neck, with its eye libot.
        Vector3 head = new Vector3(-0.08f, cy + 0.3f, 0);
        bot.Cyl(new Vector3(-0.08f, cy + 0.22f, 0), 0.05f, 0.08f, Palette.DarkIron, -1, 10);
        bot.Ball(head, 0.13f, Palette.Hull, true);
        bot.Box(head + new Vector3(0.08f, 0.05f, 0), new Vector3(0.07f, 0.06f, 0.16f), RobotBayBlack);
        bot.Box(head + new Vector3(0.11f, 0.05f, 0), new Vector3(0.03f, 0.03f, 0.1f), Palette.Glow(accent, 2.5f));
        bot.Rod(head + new Vector3(-0.06f, 0.1f, 0.05f), head + new Vector3(-0.1f, 0.28f, 0.07f), 0.012f, Palette.Steel, 5);
        bot.Ball(head + new Vector3(-0.1f, 0.29f, 0.07f), 0.022f, Palette.Glow(accent, 2f));

        // One arm already fitted on the south shoulder; an empty socket and loose cable on the north.
        Vector3 sh = new Vector3(-0.05f, cy + 0.16f, 0.17f);
        bot.Ball(sh, 0.055f, Palette.DarkIron);
        bot.Rod(sh, sh + new Vector3(0.18f, -0.05f, 0.08f), 0.03f, Palette.Iron, 8);
        bot.Rod(sh + new Vector3(0.18f, -0.05f, 0.08f), sh + new Vector3(0.32f, 0.02f, 0.06f), 0.025f, Palette.Iron, 8);
        bot.Box(sh + new Vector3(0.35f, 0.02f, 0.06f), new Vector3(0.06f, 0.03f, 0.07f), Palette.Steel);
        Vector3 socket = new Vector3(-0.05f, cy + 0.16f, -0.16f);
        bot.Rod(socket, socket + new Vector3(0, 0, -0.03f), 0.05f, Palette.Steel, 10);
        bot.Cable(socket + new Vector3(0, 0, -0.03f), new Vector3(0.2f, 0.02f, -0.45f), 0.08f, Palette.Rubber);
    }

    /// <summary>The bulkhead at the back: a cut section of lander hull with the programming console and a charge rack.</summary>
    private static void RobotBayBulkhead(Kit k, Color accent, int frame)
    {
        const float x = 0.62f, z = 0.06f, w = 1.62f, d = 0.34f, h = 1.25f;

        // Iron feet, then the hull section, curved top edge suggested by a bevel cap.
        k.Slab(x + 0.06f, z + 0.03f, 0.14f, d - 0.06f, 0.08f, Palette.DarkIron);
        k.Slab(x + w - 0.2f, z + 0.03f, 0.14f, d - 0.06f, 0.08f, Palette.DarkIron);
        k.Bevel(x, z, w, d, h - 0.08f, 0.07f, Palette.Hull, 0.08f);
        k.Bevel(x + 0.04f, z + 0.03f, w - 0.08f, d - 0.06f, 0.08f, 0.06f, Palette.Hull, h);
        k.Rivets(new Vector3(x + 0.05f, h + 0.085f, z + d - 0.05f), new Vector3(x + w - 0.05f, h + 0.085f, z + d - 0.05f), 12, 0.013f, Palette.Steel);

        // Ribs on the south face, rivet lines along them.
        foreach (float rx in new[] { 0.06f, 0.56f, 1.06f, 1.56f })
        {
            k.Slab(x + rx - 0.025f, z + d, 0.05f, 0.03f, h - 0.12f, Palette.HullDark, 0.1f);
            k.Rivets(new Vector3(x + rx, 0.2f, z + d + 0.03f), new Vector3(x + rx, h - 0.06f, z + d + 0.03f), 6, 0.013f, Palette.Steel);
        }

        // Console screen: the bot's program scrolling.
        Vector3 scr = new Vector3(x + 0.31f, 0.86f, z + d + 0.01f);
        k.Box(scr, new Vector3(0.42f, 0.3f, 0.03f), Palette.DarkIron);
        k.Box(scr + new Vector3(0, 0, 0.012f), new Vector3(0.36f, 0.24f, 0.02f), RobotBayBlack);
        k.Box(scr + new Vector3(0, 0, 0.02f), new Vector3(0.32f, 0.2f, 0.02f), Palette.Glow(accent.Darkened(0.72f), 1f));
        for (int i = 0; i < 3; i++)
        {
            float ly = 0.06f - (i * 0.06f);
            float len = (((frame + (i * 3)) % 5) + 2) * 0.04f;
            k.Box(scr + new Vector3(-0.13f + (len / 2), ly, 0.03f), new Vector3(len, 0.022f, 0.02f), Palette.Glow(accent, 2.6f));
        }

        k.Light(scr + new Vector3(0, 0, 0.12f), accent, 0.6f, 0.3f);

        // Keypad shelf under the screen.
        k.Box(new Vector3(scr.X, 0.62f, z + d + 0.08f), new Vector3(0.38f, 0.03f, 0.14f), Palette.Iron, Pitch(0.25f));
        for (int i = 0; i < 4; i++)
        {
            k.Box(new Vector3(scr.X - 0.12f + (i * 0.08f), 0.64f, z + d + 0.09f), new Vector3(0.05f, 0.02f, 0.05f), Palette.Steel, Pitch(0.25f));
        }

        // Patch: a rusted plate bolted over a breach, low on the east side.
        k.Box(new Vector3(x + 1.3f, 0.38f, z + d + 0.035f), new Vector3(0.34f, 0.3f, 0.025f), Palette.Rust, Roll(-0.06f));
        foreach ((float px, float py) in new[] { (1.16f, 0.26f), (1.44f, 0.25f), (1.16f, 0.5f), (1.44f, 0.5f) })
        {
            k.Ball(new Vector3(x + px, py, z + d + 0.05f), 0.02f, Palette.Steel);
        }

        // Charge rack: cells waiting for the bot, with a lit charge bar.
        Vector3 rack = new Vector3(x + 1.05f, 0.75f, z + d + 0.02f);
        k.Box(rack, new Vector3(0.5f, 0.38f, 0.05f), Palette.DarkIron);
        for (int i = 0; i < 3; i++)
        {
            Vector3 cell = rack + new Vector3(-0.16f + (i * 0.16f), -0.15f, 0.07f);
            k.Cyl(cell, 0.05f, 0.26f, Palette.Cells, -1, 12);
            k.Cyl(cell + new Vector3(0, 0.26f, 0), 0.025f, 0.03f, Palette.Copper, -1, 8);
            bool lit = ((frame / 2) + i) % 4 != 0;
            k.Box(cell + new Vector3(0, 0.33f, -0.03f), new Vector3(0.06f, 0.03f, 0.02f), lit ? Palette.Glow(new Color(0.55f, 1f, 0.5f), 2.5f) : Palette.Paint(new Color(0.12f, 0.2f, 0.1f), 0.1f, 0.4f));
        }

        // Roof of the bulkhead: a rotating amber work beacon, a vent and a cable loom.
        Vector3 bc = new Vector3(x + 1.38f, h + 0.08f, z + 0.17f);
        k.Cyl(bc, 0.08f, 0.06f, Palette.DarkIron, -1, 12);
        k.Cyl(bc + new Vector3(0, 0.06f, 0), 0.065f, 0.12f, Palette.Paint(new Color(0.55f, 0.32f, 0.08f), 0.1f, 0.2f), 0.055f, 12);
        Kit beam = k.Group(bc + new Vector3(0, 0.12f, 0), Yaw(-k.Spin * 2));
        beam.Box(new Vector3(0.04f, 0, 0), new Vector3(0.05f, 0.07f, 0.09f), Palette.Glow(new Color(1f, 0.62f, 0.15f), 3.2f));
        Vector3 beamDir = new Vector3(Mathf.Cos(k.Spin * 2), 0, -Mathf.Sin(k.Spin * 2));
        k.Light(bc + new Vector3(0, 0.12f, 0) + (beamDir * 0.25f), new Color(1f, 0.62f, 0.15f), 0.9f, 0.4f);
        k.Cyl(bc + new Vector3(0, 0.18f, 0), 0.04f, 0.03f, Palette.DarkIron, -1, 10);
        k.Slab(x + 0.34f, z + 0.07f, 0.32f, 0.2f, 0.04f, Palette.DarkIron, h + 0.08f);
        for (int i = 0; i < 5; i++)
        {
            k.Slab(x + 0.37f + (i * 0.055f), z + 0.09f, 0.03f, 0.16f, 0.03f, Palette.Steel, h + 0.12f);
        }

        k.Clutter(x + 0.8f, z + 0.06f, 0.35f, 0.22f, h + 0.08f, 7, 3, Palette.Iron);
    }

    /// <summary>The parts rack on the west: timber shelves of plate, cogs and boards, ready for the next bot.</summary>
    private static void RobotBayRack(Kit k)
    {
        const float x = 0.06f, z = 0.62f, w = 0.42f, d = 1.4f;
        foreach ((float px, float pz) in new[] { (x, z), (x + w - 0.07f, z), (x, z + d - 0.07f), (x + w - 0.07f, z + d - 0.07f) })
        {
            k.Slab(px, pz, 0.07f, 0.07f, 1.05f, Palette.Timber);
        }

        float[] shelves = [0.18f, 0.55f, 0.92f];
        foreach (float y in shelves)
        {
            k.Slab(x - 0.01f, z, w + 0.02f, d, 0.04f, Palette.Timber, y);
            k.Rivets(new Vector3(x + 0.03f, y + 0.04f, z + 0.035f), new Vector3(x + 0.03f, y + 0.04f, z + d - 0.035f), 6, 0.012f, Palette.Steel);
        }

        k.Rod(new Vector3(x + w, 0.2f, z), new Vector3(x + w, 0.95f, z + d), 0.02f, Palette.DarkIron, 6);

        // Bottom shelf: stacked siderite plate.
        for (int i = 0; i < 4; i++)
        {
            k.Slab(x + 0.05f, z + 0.1f + (i * 0.02f), 0.3f, 0.5f, 0.025f, i % 2 == 0 ? Palette.Iron : Palette.Rust, 0.22f + (i * 0.025f));
        }

        k.Slab(x + 0.06f, z + 0.8f, 0.28f, 0.45f, 0.12f, Palette.Timber, 0.22f);

        // Middle shelf: drive cogs.
        for (int i = 0; i < 4; i++)
        {
            RobotBayCog(k, new Vector3(x + 0.2f, 0.59f + (i % 2 * 0.035f), z + 0.2f + (i * 0.3f)), 0.09f);
        }

        // Top shelf: logic boards in a crate and a coil of wire.
        k.Slab(x + 0.05f, z + 0.1f, 0.32f, 0.6f, 0.1f, Palette.DarkIron, 0.96f);
        for (int i = 0; i < 5; i++)
        {
            k.Box(new Vector3(x + 0.21f, 1.08f, z + 0.17f + (i * 0.11f)), new Vector3(0.26f, 0.12f, 0.025f), Palette.Paint(new Color(0.12f, 0.3f, 0.16f), 0.2f, 0.5f), Pitch(0.15f));
        }

        k.Ring(new Vector3(x + 0.2f, 1.0f, z + 1.05f), 0.06f, 0.13f, Palette.Copper);
    }

    /// <summary>A drive cog lying flat.</summary>
    private static void RobotBayCog(Kit k, Vector3 at, float r)
    {
        k.Cyl(at, r, 0.035f, Palette.Steel, -1, 16);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Tau / 8;
            k.Box(at + new Vector3(Mathf.Cos(a) * r, 0.0175f, Mathf.Sin(a) * r), new Vector3(0.035f, 0.035f, 0.028f), Palette.Steel, Yaw(-a));
        }

        k.Cyl(at + new Vector3(0, 0.035f, 0), r * 0.35f, 0.01f, Palette.DarkIron, -1, 10);
    }

    /// <summary>A hand-cranked jib davit at the south-west, lifting the next part over the cradle.</summary>
    private static void RobotBayDavit(Kit k)
    {
        Vector3 foot = new Vector3(0.28f, 0, 2.38f);
        k.Slab(foot.X - 0.14f, foot.Z - 0.14f, 0.28f, 0.28f, 0.06f, Palette.Concrete);
        k.Cyl(foot + new Vector3(0, 0.06f, 0), 0.06f, 1.95f, Palette.Iron, 0.05f, 10);
        k.BoltCircle(foot + new Vector3(0, 0.06f, 0), 0.1f, 6, Palette.Steel);
        foreach (float y in new[] { 0.5f, 1.2f })
        {
            k.Ring(foot + new Vector3(0, y, 0), 0.055f, 0.075f, Palette.DarkIron);
        }

        // Crank winch on the post.
        Vector3 drum = foot + new Vector3(0.1f, 0.75f, 0);
        k.Rod(drum + new Vector3(0, 0, -0.08f), drum + new Vector3(0, 0, 0.08f), 0.055f, Palette.DarkIron, 12);
        k.Rod(drum + new Vector3(0, 0, -0.06f), drum + new Vector3(0, 0, 0.06f), 0.062f, Palette.Rubber, 12);
        Kit crank = k.Group(drum + new Vector3(0, 0, 0.1f), new Basis(Vector3.Back, -k.Spin));
        crank.Box(new Vector3(0, 0.06f, 0), new Vector3(0.025f, 0.13f, 0.02f), Palette.Yellow);
        crank.Rod(new Vector3(0, 0.12f, 0), new Vector3(0, 0.12f, 0.06f), 0.012f, Palette.Timber, 5);

        // The boom reaching north-east over the cradle, with a knee brace.
        Vector3 top = foot + new Vector3(0, 2.0f, 0);
        Vector3 tip = new Vector3(0.82f, 1.95f, 1.12f);
        k.Rod(top, tip, 0.045f, Palette.Rust, 8);
        k.Rod(foot + new Vector3(0, 1.45f, 0), top.Lerp(tip, 0.55f), 0.025f, Palette.DarkIron, 6);
        k.Cyl(top, 0.07f, 0.06f, Palette.DarkIron, -1, 10);
        k.Rivets(top.Lerp(tip, 0.1f) + new Vector3(0, 0.045f, 0), top.Lerp(tip, 0.9f) + new Vector3(0, 0.045f, 0), 6, 0.013f, Palette.Steel);
        k.Cyl(tip + new Vector3(0, -0.04f, 0), 0.05f, 0.08f, Palette.Steel, -1, 10);
        k.Rod(drum + new Vector3(0, 0.06f, 0), top, 0.01f, Palette.Steel, 4);
        k.Rod(top, tip, 0.01f, Palette.Steel, 4);

        // Hook and the part it carries: a chassis side panel, bobbing.
        float hy = 1.42f + (0.08f * Mathf.Sin(k.Spin));
        Vector3 hook = new Vector3(tip.X, hy, tip.Z);
        k.Rod(tip + new Vector3(0, -0.04f, 0), hook, 0.01f, Palette.Steel, 4);
        k.Ring(hook + new Vector3(0, -0.04f, 0), 0.02f, 0.04f, Palette.Yellow, Roll(Mathf.Pi / 2));
        k.Rod(hook + new Vector3(0, -0.07f, 0), hook + new Vector3(-0.12f, -0.2f, 0), 0.008f, Palette.Steel, 4);
        k.Rod(hook + new Vector3(0, -0.07f, 0), hook + new Vector3(0.12f, -0.2f, 0), 0.008f, Palette.Steel, 4);
        k.Box(hook + new Vector3(0, -0.24f, 0), new Vector3(0.3f, 0.07f, 0.2f), Palette.HullDark, Yaw(0.2f));
        k.Rivets(hook + new Vector3(-0.12f, -0.2f, 0.06f), hook + new Vector3(0.12f, -0.2f, 0.06f), 4, 0.012f, Palette.Steel);
    }

    /// <summary>The roll-out ramp on the south, where finished bots drive off the cradle.</summary>
    private static void RobotBayRamp(Kit k)
    {
        Vector3 a = new Vector3(1.32f, 0.3f, 2.2f), b = new Vector3(1.32f, 0.03f, 2.92f);
        Vector3 mid = (a + b) / 2;
        Basis turn = Basis.LookingAt((b - a).Normalized(), Vector3.Up);
        float len = a.DistanceTo(b);
        for (int i = 0; i < 5; i++)
        {
            k.Box(mid + (turn * new Vector3(-0.24f + (i * 0.12f), 0, 0)), new Vector3(0.11f, 0.03f, len), Palette.Timber, turn);
        }

        foreach (float sx in new[] { -0.31f, 0.31f })
        {
            k.Box(mid + (turn * new Vector3(sx, 0.02f, 0)), new Vector3(0.04f, 0.06f, len), Palette.Hazard, turn);
            k.Rivets(a + new Vector3(sx, 0.035f, 0.05f), b + new Vector3(sx, 0.04f, -0.05f), 5, 0.013f, Palette.Steel);
        }

        k.Slab(1.0f, 2.86f, 0.64f, 0.08f, 0.03f, RobotBayPolished);
        k.Slab(1.1f, 2.12f, 0.44f, 0.12f, 0.08f, Palette.DarkIron, 0.18f);
    }

    /// <summary>The power feed at the north-east: an insulated junction box with the grid cable coming in.</summary>
    private static void RobotBayPower(Kit k)
    {
        Vector3 b = new Vector3(2.62f, 0, 0.32f);
        k.Slab(b.X - 0.2f, b.Z - 0.18f, 0.4f, 0.36f, 0.06f, Palette.Concrete);
        k.Bevel(b.X - 0.16f, b.Z - 0.14f, 0.32f, 0.28f, 0.62f, 0.03f, Palette.Oxide, 0.06f);
        k.Slab(b.X - 0.18f, b.Z - 0.16f, 0.36f, 0.32f, 0.04f, Palette.DarkIron, 0.68f);
        k.Vent(new Vector3(b.X, 0.4f, b.Z + 0.142f), 0.22f, 0.12f, Vector3.Back, Palette.Steel);
        k.Box(new Vector3(b.X, 0.56f, b.Z + 0.15f), new Vector3(0.12f, 0.05f, 0.02f), Palette.Hazard);
        k.Rivets(new Vector3(b.X - 0.13f, 0.2f, b.Z + 0.145f), new Vector3(b.X + 0.13f, 0.2f, b.Z + 0.145f), 4, 0.012f, Palette.Steel);
        k.Gauge(new Vector3(b.X + 0.05f, 0.72f, b.Z));
        foreach (float dx in new[] { -0.1f, 0.1f })
        {
            k.Cyl(new Vector3(b.X + dx, 0.72f, b.Z - 0.08f), 0.035f, 0.14f, Palette.Paint(new Color(0.78f, 0.75f, 0.68f), 0f, 0.3f), 0.022f, 10);
            for (int i = 0; i < 3; i++)
            {
                k.Ring(new Vector3(b.X + dx, 0.75f + (i * 0.04f), b.Z - 0.08f), 0.025f, 0.045f, Palette.Paint(new Color(0.78f, 0.75f, 0.68f), 0f, 0.3f));
            }
        }

        // Grid cable in from the north edge, and a loom to the bulkhead and the arm.
        k.Cable(new Vector3(b.X - 0.1f, 0.86f, b.Z - 0.08f), new Vector3(b.X - 0.1f, 0.05f, 0.0f), 0.1f, Palette.Rubber);
        k.Cable(new Vector3(b.X + 0.1f, 0.86f, b.Z - 0.08f), new Vector3(b.X + 0.2f, 0.05f, 0.0f), 0.1f, Palette.Rubber);
        k.Cable(new Vector3(b.X - 0.16f, 0.5f, b.Z), new Vector3(2.24f, 0.7f, 0.25f), 0.15f, Palette.Rubber);
        k.Cable(new Vector3(b.X, 0.1f, b.Z + 0.14f), new Vector3(RobotBayArmBase.X, 0.12f, RobotBayArmBase.Z - 0.25f), 0.03f, Palette.Rubber);
    }

    /// <summary>The salvaged lander manipulator on its pedestal: it swings, reaches over the cradle and welds twice a loop.</summary>
    private static void RobotBayArm(Kit k, Color accent)
    {
        Vector3 b = RobotBayArmBase;
        float plunge = (1 - Mathf.Cos(2 * k.Spin)) / 2;
        float yaw = 0.22f * Mathf.Sin(k.Spin);

        // Pedestal: a riveted drum on a cross of skid feet, safety yellow on the turning collar.
        k.Slab(b.X - 0.34f, b.Z - 0.07f, 0.68f, 0.14f, 0.06f, Palette.DarkIron);
        k.Slab(b.X - 0.07f, b.Z - 0.34f, 0.14f, 0.68f, 0.06f, Palette.DarkIron);
        foreach ((float dx, float dz) in new[] { (-0.3f, 0f), (0.3f, 0f), (0f, -0.3f), (0f, 0.3f) })
        {
            k.Cyl(new Vector3(b.X + dx, 0.06f, b.Z + dz), 0.03f, 0.03f, Palette.Steel, -1, 6);
        }

        k.Cyl(b + new Vector3(0, 0.06f, 0), 0.22f, 0.34f, Palette.Iron, 0.2f, 18);
        k.Rivets(b + new Vector3(-0.21f, 0.12f, 0.06f), b + new Vector3(-0.21f, 0.36f, 0.06f), 3, 0.013f, Palette.Steel);
        k.Rivets(b + new Vector3(0.06f, 0.12f, 0.21f), b + new Vector3(0.06f, 0.36f, 0.21f), 3, 0.013f, Palette.Steel);
        k.BoltCircle(b + new Vector3(0, 0.4f, 0), 0.19f, 10, Palette.Steel);

        Kit r = k.Group(b + new Vector3(0, 0.4f, 0), Yaw(yaw));
        r.Cyl(Vector3.Zero, 0.2f, 0.07f, Palette.Yellow, -1, 18);
        r.Bevel(-0.16f, -0.12f, 0.3f, 0.24f, 0.18f, 0.04f, Palette.Hull, 0.07f);
        r.Vent(new Vector3(0.0f, 0.16f, 0.122f), 0.2f, 0.08f, Vector3.Back, Palette.Steel);

        // Shoulder, upper arm, elbow, forearm, wrist: forward kinematics in the turret's frame (west is -x).
        Vector3 sh = new Vector3(-0.05f, 0.25f, 0);
        float a1 = 1.12f - (0.1f * plunge);
        float a2 = -0.62f - (0.3f * plunge);
        const float l1 = 0.95f, l2 = 0.82f;
        Vector3 el = sh + new Vector3(-Mathf.Cos(a1) * l1, Mathf.Sin(a1) * l1, 0);
        Vector3 wr = el + new Vector3(-Mathf.Cos(a2) * l2, Mathf.Sin(a2) * l2, 0);

        // Shoulder motor: a drum across the joint, two cheek plates.
        r.Rod(sh + new Vector3(0, 0, -0.14f), sh + new Vector3(0, 0, 0.14f), 0.1f, Palette.DarkIron, 16);
        r.BoltCircle(sh + new Vector3(0, 0, 0.145f), 0.07f, 6, Palette.Steel);
        r.Rod(sh + new Vector3(0, 0, 0.14f), sh + new Vector3(0, 0, 0.18f), 0.035f, RobotBayPolished, 10);

        // Upper arm: a box beam of hull plate with a polished hydraulic ram under it.
        Vector3 um = (sh + el) / 2;
        r.Box(um, new Vector3(0.13f, l1, 0.15f), Palette.Hull, Roll((Mathf.Pi / 2) - a1));
        r.Rivets(sh + new Vector3(0, 0, 0.078f) + ((el - sh) * 0.15f), sh + new Vector3(0, 0, 0.078f) + ((el - sh) * 0.85f), 6, 0.013f, Palette.Steel);
        Vector3 ramA = sh + new Vector3(0.12f, -0.12f, 0.1f);
        Vector3 ramB = sh + ((el - sh) * 0.55f) + new Vector3(0, 0, 0.1f);
        r.Rod(ramA, ramA.Lerp(ramB, 0.55f), 0.035f, Palette.DarkIron, 10);
        r.Rod(ramA.Lerp(ramB, 0.5f), ramB, 0.02f, RobotBayPolished, 8);

        // Elbow joint and forearm.
        r.Rod(el + new Vector3(0, 0, -0.1f), el + new Vector3(0, 0, 0.1f), 0.075f, Palette.DarkIron, 14);
        r.Rod(el + new Vector3(0, 0, 0.1f), el + new Vector3(0, 0, 0.13f), 0.05f, Palette.Yellow, 10);
        r.Box((el + wr) / 2, new Vector3(0.1f, l2, 0.11f), Palette.HullDark, Roll((Mathf.Pi / 2) - a2));
        r.Rivets(el + new Vector3(0, 0, 0.058f) + ((wr - el) * 0.2f), el + new Vector3(0, 0, 0.058f) + ((wr - el) * 0.8f), 5, 0.012f, Palette.Steel);
        r.Cable(sh + new Vector3(0.05f, 0.1f, -0.1f), el + new Vector3(0, 0.06f, -0.08f), 0.06f, Palette.Rubber);
        r.Cable(el + new Vector3(0, 0.06f, -0.08f), wr + new Vector3(0, 0.05f, -0.06f), 0.05f, Palette.Rubber);

        // Wrist and weld torch pointing down at the bot.
        r.Ball(wr, 0.06f, Palette.DarkIron);
        Vector3 tip = wr + new Vector3(-0.03f, -0.17f, 0);
        r.Rod(wr, tip, 0.03f, Palette.Copper, 10);
        r.Cyl(tip + new Vector3(0, -0.04f, 0), 0.012f, 0.04f, Palette.DarkIron, 0.028f, 8);
        r.Box(wr + new Vector3(0.02f, 0.02f, 0.09f), new Vector3(0.06f, 0.06f, 0.05f), Palette.Yellow);

        if (plunge > 0.55f)
        {
            Vector3 arc = tip + new Vector3(0, -0.06f, 0);
            r.Ball(arc, 0.04f, Palette.Glow(new Color(0.8f, 0.92f, 1f), 4f));
            r.Ball(arc, 0.07f, Palette.Glow(accent, 1.5f));
            r.Light(arc + new Vector3(0, 0.1f, 0), accent.Lightened(0.4f), 1.2f, 0.85f);
        }
    }
}
