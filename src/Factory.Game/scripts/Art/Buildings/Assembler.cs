using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Fabricator: the lander's salvaged fabricator core driving a hand-built gantry over a work bed.</summary>
    private static ModelDef AssemblerModel => new("assembler", 3, 3, 2.2f, AssemblerBuild, Frames: 16, Fps: 10, Glows: true, Reach: 1.3f, Puffs: [(new Vector3(1.5f, 0.7f, 1.5f), Emit.Sparks)]);

    private static void AssemblerBuild(Kit k, Color accent)
    {
        int frame = Mathf.RoundToInt(k.Phase * 16) % 16;
        Material bedMat = Palette.DarkIron;
        Material dark = Palette.Paint(new Color(0.05f, 0.045f, 0.04f), 0, 1);

        AssemblerGround(k);
        AssemblerBed(k, bedMat);
        AssemblerGantry(k, frame);
        AssemblerCore(k, accent, frame, dark);
        AssemblerHopper(k);
        AssemblerChute(k);
        AssemblerMotor(k);
        AssemblerMast(k);
        AssemblerHead(k, accent);
    }

    /// <summary>Sleepers, feet, an oil stain and scrap offcuts: what the workshop stands on.</summary>
    private static void AssemblerGround(Kit k)
    {
        // Oil stain under the bed and the motor.
        k.Cyl(new Vector3(1.3f, 0, 2.2f), 0.55f, 0.006f, Palette.Paint(new Color(0.07f, 0.06f, 0.05f), 0.3f, 0.3f), -1, 18);

        // Two timber sleepers east-west, with iron anchor bolts.
        foreach (float z in new[] { 0.36f, 2.42f })
        {
            k.Slab(0.12f, z, 2.76f, 0.22f, 0.09f, Palette.Timber);
            foreach (float x in new[] { 0.24f, 0.9f, 1.5f, 2.1f, 2.76f })
            {
                k.Cyl(new Vector3(x, 0.09f, z + 0.11f), 0.03f, 0.03f, Palette.Steel, -1, 6);
            }
        }

        // Scrap offcuts on the ground at the west.
        k.Box(new Vector3(0.22f, 0.025f, 2.82f), new Vector3(0.26f, 0.05f, 0.14f), Palette.Rust, Yaw(0.4f));
        k.Box(new Vector3(0.36f, 0.06f, 2.78f), new Vector3(0.2f, 0.03f, 0.12f), Palette.Iron, Yaw(-0.3f) * Roll(0.2f));
        k.Rod(new Vector3(0.08f, 0.03f, 2.55f), new Vector3(0.45f, 0.03f, 2.95f), 0.022f, Palette.DarkIron, 6);
    }

    /// <summary>The riveted work bed on its legs, with a jig, a vice and parts lying on it.</summary>
    private static void AssemblerBed(Kit k, Material mat)
    {
        const float top = 0.58f;

        // Legs and cross-bracing, so ground shows under the bed.
        foreach ((float x, float z) in new[] { (0.62f, 0.72f), (2.38f, 0.72f), (0.62f, 2.3f), (2.38f, 2.3f) })
        {
            k.Slab(x - 0.06f, z - 0.06f, 0.12f, 0.12f, top - 0.09f, Palette.Iron, 0.09f);
            k.Slab(x - 0.09f, z - 0.09f, 0.18f, 0.18f, 0.03f, Palette.DarkIron, 0.09f);
        }

        k.Rod(new Vector3(0.62f, 0.15f, 2.3f), new Vector3(2.38f, 0.45f, 2.3f), 0.025f, Palette.DarkIron, 6);
        k.Rod(new Vector3(0.62f, 0.45f, 2.3f), new Vector3(2.38f, 0.15f, 2.3f), 0.025f, Palette.DarkIron, 6);

        // The bed: a thick top with a raised rim, one end patched with a salvaged hull panel.
        k.Slab(0.5f, 0.6f, 2.0f, 1.82f, 0.1f, mat, top - 0.1f);
        k.Slab(0.46f, 0.56f, 2.08f, 0.06f, 0.06f, AssemblerPolished, top);
        k.Slab(0.46f, 2.38f, 2.08f, 0.06f, 0.06f, AssemblerPolished, top);
        k.Slab(1.85f, 0.75f, 0.6f, 0.7f, 0.025f, Palette.Hull, top);

        // Timber deck boards over the west end, where parts are laid out by hand.
        for (int i = 0; i < 5; i++)
        {
            k.Slab(0.55f + (i * 0.115f), 0.66f, 0.1f, 1.7f, 0.025f, Palette.Timber, top);
        }

        k.Rivets(new Vector3(0.6f, top + 0.025f, 0.72f), new Vector3(1.06f, top + 0.025f, 0.72f), 5, 0.012f, Palette.Steel);
        k.Rivets(new Vector3(0.6f, top + 0.025f, 2.3f), new Vector3(1.06f, top + 0.025f, 2.3f), 5, 0.012f, Palette.Steel);
        k.Rivets(new Vector3(1.88f, top + 0.025f, 0.78f), new Vector3(2.42f, top + 0.025f, 0.78f), 6, 0.014f, Palette.Steel);
        k.Rivets(new Vector3(1.88f, top + 0.025f, 1.42f), new Vector3(2.42f, top + 0.025f, 1.42f), 6, 0.014f, Palette.Steel);

        // Rivets along the south face of the bed, which the camera sees.
        k.Rivets(new Vector3(0.56f, top - 0.05f, 2.43f), new Vector3(2.44f, top - 0.05f, 2.43f), 14, 0.015f, Palette.Steel);
        k.Rivets(new Vector3(0.56f, top + 0.03f, 2.45f), new Vector3(2.44f, top + 0.03f, 2.45f), 10, 0.014f, Palette.Steel);

        // A jig plate in the middle with clamps, and a vice at the west end.
        k.Slab(1.15f, 1.2f, 0.7f, 0.6f, 0.04f, Palette.Steel, top);
        foreach ((float x, float z) in new[] { (1.18f, 1.23f), (1.82f, 1.23f), (1.18f, 1.77f), (1.82f, 1.77f) })
        {
            k.Slab(x - 0.035f, z - 0.035f, 0.07f, 0.07f, 0.05f, Palette.DarkIron, top + 0.04f);
        }

        k.Slab(0.62f, 1.75f, 0.28f, 0.16f, 0.1f, Palette.Oxide, top + 0.025f);
        k.Slab(0.62f, 1.95f, 0.28f, 0.1f, 0.1f, Palette.Oxide, top + 0.025f);
        k.Rod(new Vector3(0.76f, top + 0.09f, 1.7f), new Vector3(0.76f, top + 0.09f, 2.16f), 0.014f, Palette.Steel, 6);

        // Parts waiting: a stack of plates and a couple of cogs.
        k.Slab(0.62f, 0.75f, 0.3f, 0.24f, 0.03f, Palette.Iron, top + 0.025f);
        k.Slab(0.64f, 0.77f, 0.28f, 0.22f, 0.03f, Palette.Rust, top + 0.055f);
        AssemblerCog(k, new Vector3(0.82f, top + 0.025f, 1.25f), 0.1f);
        AssemblerCog(k, new Vector3(2.15f, top + 0.025f, 1.95f), 0.08f);
        k.Ball(new Vector3(2.25f, top + 0.06f, 2.17f), 0.04f, Palette.Copper);
        k.Ball(new Vector3(2.3f, top + 0.05f, 2.12f), 0.035f, Palette.Copper);
    }

    /// <summary>A drive cog lying flat: a disc with teeth.</summary>
    private static void AssemblerCog(Kit k, Vector3 at, float r)
    {
        k.Cyl(at, r, 0.035f, Palette.Steel, -1, 16);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Tau / 8;
            k.Box(at + new Vector3(Mathf.Cos(a) * r, 0.0175f, Mathf.Sin(a) * r), new Vector3(0.04f, 0.035f, 0.03f), Palette.Steel, Yaw(-a));
        }

        k.Cyl(at + new Vector3(0, 0.035f, 0), r * 0.35f, 0.01f, Palette.DarkIron, -1, 10);
    }

    /// <summary>The gantry frame: mismatched posts, girder rails and bracing, and the travelling bridge.</summary>
    private static void AssemblerGantry(Kit k, int frame)
    {
        const float railY = 1.42f;
        float[] railZ = [0.47f, 2.53f];

        // Four posts: timber at the west, scavenged iron at the east.
        foreach (float z in railZ)
        {
            k.Slab(0.22f, z - 0.07f, 0.14f, 0.14f, railY, Palette.Timber, 0.09f);
            k.Slab(0.2f, z - 0.09f, 0.18f, 0.18f, 0.04f, Palette.DarkIron, 0.09f);
            k.Slab(2.64f, z - 0.06f, 0.12f, 0.12f, railY, Palette.Iron, 0.09f);
            k.Slab(2.6f, z - 0.09f, 0.2f, 0.18f, 0.04f, Palette.DarkIron, 0.09f);
            k.Rivets(new Vector3(2.7f, 0.25f, z + 0.065f), new Vector3(2.7f, railY - 0.05f, z + 0.065f), 7, 0.013f, Palette.Steel);

            // Iron straps round the timber posts.
            foreach (float y in new[] { 0.4f, 0.95f })
            {
                k.Slab(0.21f, z - 0.08f, 0.16f, 0.16f, 0.035f, Palette.DarkIron, y);
            }

            // The rail: a girder east-west with a lip and rivets on top.
            k.Slab(0.18f, z - 0.06f, 2.64f, 0.12f, 0.1f, Palette.Iron, railY);
            k.Slab(0.18f, z - 0.075f, 2.64f, 0.03f, 0.025f, AssemblerPolished, railY + 0.1f);
            k.Slab(0.18f, z + 0.045f, 2.64f, 0.03f, 0.025f, AssemblerPolished, railY + 0.1f);
            k.Rivets(new Vector3(0.3f, railY + 0.105f, z), new Vector3(2.7f, railY + 0.105f, z), 13, 0.013f, Palette.Steel);
        }

        // The south rail was patched with a strip of lander hull, bolted along its top.
        k.Slab(1.2f, 2.47f, 1.5f, 0.12f, 0.02f, Palette.Hull, railY + 0.1f);
        k.Rivets(new Vector3(1.26f, railY + 0.12f, 2.5f), new Vector3(2.64f, railY + 0.12f, 2.5f), 9, 0.013f, Palette.Steel);

        // A salvaged hull panel leaning on the west posts, waiting to be cut up.
        k.Box(new Vector3(0.12f, 0.3f, 2.0f), new Vector3(0.03f, 0.5f, 0.4f), Palette.Hull, Roll(-0.35f) * Yaw(0.2f));

        // A polished lead screw along the south rail, driven by the motor's belt.
        k.Rod(new Vector3(0.36f, railY + 0.05f, 2.62f), new Vector3(2.64f, railY + 0.05f, 2.62f), 0.028f, AssemblerPolished, 10);
        for (int i = 0; i < 22; i++)
        {
            float sx = 0.45f + (i * 0.1f) + (0.05f * k.Phase * 2 % 0.1f);
            k.Ring(new Vector3(sx, railY + 0.05f, 2.62f), 0.024f, 0.036f, Palette.Steel, Roll(Mathf.Pi / 2));
        }

        // Knee braces from posts to rails.
        foreach (float z in railZ)
        {
            k.Rod(new Vector3(0.36f, railY - 0.35f, z), new Vector3(0.7f, railY, z), 0.025f, Palette.Timber, 6);
            k.Rod(new Vector3(2.64f, railY - 0.35f, z), new Vector3(2.3f, railY, z), 0.022f, Palette.DarkIron, 6);
        }

        // A tie across the west end, low, so the frame reads as braced.
        k.Rod(new Vector3(0.29f, 0.3f, 0.47f), new Vector3(0.29f, 1.2f, 2.53f), 0.022f, Palette.DarkIron, 6);

        // The bridge spans north-south and travels east-west once a loop.
        float bx = AssemblerBridgeX(k);
        k.Slab(bx - 0.1f, 0.36f, 0.2f, 2.28f, 0.12f, Palette.Rust, railY + 0.12f);
        k.Slab(bx - 0.12f, 0.36f, 0.24f, 0.02f, 0.14f, Palette.DarkIron, railY + 0.11f);
        k.Slab(bx - 0.11f, 0.38f, 0.035f, 2.24f, 0.025f, AssemblerPolished, railY + 0.24f);
        k.Slab(bx + 0.075f, 0.38f, 0.035f, 2.24f, 0.025f, AssemblerPolished, railY + 0.24f);
        foreach (float z in railZ)
        {
            k.Slab(bx - 0.16f, z - 0.1f, 0.32f, 0.2f, 0.1f, Palette.DarkIron, railY + 0.1f);
            k.Cyl(new Vector3(bx - 0.1f, railY + 0.1f, z + 0.1f), 0.035f, 0.02f, Palette.Steel, -1, 8);
            k.Cyl(new Vector3(bx + 0.1f, railY + 0.1f, z + 0.1f), 0.035f, 0.02f, Palette.Steel, -1, 8);
        }

        k.Rivets(new Vector3(bx, railY + 0.24f, 0.45f), new Vector3(bx, railY + 0.24f, 2.55f), 11, 0.013f, Palette.Steel);

        // Caged work lamp on the south-west post, blinking while it works.
        Vector3 lamp = new Vector3(0.29f, railY + 0.22f, 2.6f);
        k.Rod(new Vector3(0.29f, railY + 0.1f, 2.55f), lamp, 0.012f, Palette.DarkIron, 5);
        bool on = (frame % 8) < 5;
        k.Ball(lamp, 0.045f, on ? Palette.Glow(new Color(1f, 0.78f, 0.45f), 3f) : Palette.Paint(new Color(0.85f, 0.78f, 0.6f), 0.1f, 0.25f));
        k.Ring(lamp, 0.045f, 0.06f, Palette.DarkIron, Pitch(Mathf.Pi / 2));
        k.Ring(lamp, 0.045f, 0.06f, Palette.DarkIron, Roll(Mathf.Pi / 2));
        if (on)
        {
            k.Light(lamp + new Vector3(0, 0, 0.1f), new Color(1f, 0.78f, 0.45f), 1.1f, 0.6f);
        }
    }

    /// <summary>Polished steel where tools and carriages rub it bright.</summary>
    private static Material AssemblerPolished => Palette.Weathered(new Color(0.8f, 0.78f, 0.74f), 0.35f, 0.32f, rust: 0f, grime: 0.15f, streaks: 0.1f, wear: 0.6f);

    private static float AssemblerBridgeX(Kit k) => 1.5f + (0.6f * Mathf.Sin(k.Spin));

    private static float AssemblerCarriageZ(Kit k) => 1.5f + (0.45f * Mathf.Sin(2 * k.Spin));

    /// <summary>The carriage on the bridge and the tool head that plunges and welds.</summary>
    private static void AssemblerHead(Kit k, Color accent)
    {
        const float railY = 1.42f;
        float bx = AssemblerBridgeX(k), cz = AssemblerCarriageZ(k);
        float plunge = (1 - Mathf.Cos(4 * k.Spin)) / 2;

        // Carriage box straddling the bridge, with a cable to the core.
        k.Slab(bx - 0.17f, cz - 0.15f, 0.34f, 0.3f, 0.16f, Palette.Iron, railY + 0.18f);
        k.Slab(bx - 0.13f, cz - 0.11f, 0.26f, 0.22f, 0.04f, Palette.Hull, railY + 0.34f);
        k.Vent(new Vector3(bx, railY + 0.26f, cz + 0.155f), 0.2f, 0.08f, Vector3.Back, Palette.Steel);
        k.BoltCircle(new Vector3(bx, railY + 0.38f, cz), 0.08f, 6, Palette.Steel);
        k.Cable(new Vector3(bx - 0.17f, railY + 0.3f, cz - 0.1f), new Vector3(1.55f, 1.0f, 0.3f), 0.2f, Palette.Rubber);

        // The spindle: a sleeve under the carriage and a ram that plunges four times a loop.
        k.Cyl(new Vector3(bx, railY - 0.12f, cz), 0.07f, 0.3f, Palette.DarkIron, -1, 12);
        float tipY = 0.95f - (0.22f * plunge);
        k.Rod(new Vector3(bx, railY - 0.12f, cz), new Vector3(bx, tipY, cz), 0.035f, AssemblerPolished, 10);
        k.Cyl(new Vector3(bx, tipY - 0.08f, cz), 0.03f, 0.1f, Palette.Copper, 0.05f, 10);
        k.Cyl(new Vector3(bx, tipY - 0.11f, cz), 0.01f, 0.03f, Palette.DarkIron, 0.03f, 8);

        // A side arm holding the feed reel.
        k.Rod(new Vector3(bx, railY - 0.05f, cz), new Vector3(bx + 0.18f, railY - 0.05f, cz), 0.02f, Palette.DarkIron, 6);
        k.Cyl(new Vector3(bx + 0.18f, railY - 0.15f, cz), 0.07f, 0.1f, Palette.Copper, -1, 14);

        // The weld arc when the tool is down.
        if (plunge > 0.6f)
        {
            Vector3 arc = new Vector3(bx, tipY - 0.12f, cz);
            k.Ball(arc, 0.045f, Palette.Glow(new Color(0.75f, 0.92f, 1f), 4f));
            k.Ball(arc, 0.075f, Palette.Glow(accent, 1.6f));
            k.Light(arc + new Vector3(0, 0.08f, 0), accent.Lightened(0.4f), 1.4f, 1.4f);
        }
    }

    /// <summary>The ship's fabricator core: a hull-panel cabinet at the back with a lit screen.</summary>
    private static void AssemblerCore(Kit k, Color accent, int frame, Material dark)
    {
        const float x = 0.95f, z = 0.06f, w = 1.25f, d = 0.42f, h = 0.98f;

        // Iron skid feet, then the cabinet in salvaged hull panels.
        k.Slab(x + 0.05f, z + 0.04f, 0.12f, d - 0.08f, 0.1f, Palette.DarkIron);
        k.Slab(x + w - 0.17f, z + 0.04f, 0.12f, d - 0.08f, 0.1f, Palette.DarkIron);
        k.Bevel(x, z, w, d, h - 0.1f, 0.06f, Palette.Hull, 0.1f);
        k.Slab(x - 0.02f, z - 0.02f, w + 0.04f, d + 0.04f, 0.05f, Palette.HullDark, h);

        // One panel replaced with rusty plate, bolted on crooked.
        k.Box(new Vector3(x + 0.25f, 0.42f, z + d + 0.012f), new Vector3(0.36f, 0.4f, 0.025f), Palette.Rust, Roll(0.05f));
        foreach ((float px, float py) in new[] { (0.1f, 0.26f), (0.4f, 0.26f), (0.1f, 0.58f), (0.4f, 0.58f) })
        {
            k.Ball(new Vector3(x + px, py, z + d + 0.028f), 0.022f, Palette.Steel);
        }

        // Screen on the south face, its line of light running across.
        Vector3 scr = new Vector3(x + 0.82f, 0.68f, z + d + 0.012f);
        k.Box(scr, new Vector3(0.42f, 0.24f, 0.025f), Palette.HullDark);
        k.Box(scr + new Vector3(0, 0, 0.012f), new Vector3(0.34f, 0.17f, 0.02f), dark);
        k.Box(scr + new Vector3(0, 0, 0.022f), new Vector3(0.3f, 0.13f, 0.02f), Palette.Glow(accent.Darkened(0.45f), 1.2f));
        float sy = 0.06f - (0.12f * (frame % 4) / 3f);
        k.Box(scr + new Vector3(0, sy, 0.03f), new Vector3(0.3f, 0.025f, 0.02f), Palette.Glow(accent, 3f));
        k.Light(scr + new Vector3(0, 0, 0.15f), accent, 1.0f, 0.8f);

        // Status lamps and a vent under the screen.
        k.Vent(new Vector3(x + 0.82f, 0.32f, z + d + 0.012f), 0.38f, 0.16f, Vector3.Back, Palette.Steel);
        k.Ball(new Vector3(x + 1.1f, 0.88f, z + d + 0.02f), 0.025f, Palette.Glow(accent, 3f));
        k.Ball(new Vector3(x + 1.03f, 0.88f, z + d + 0.02f), 0.025f, (frame % 5) < 2 ? Palette.Glow(new Color(1f, 0.55f, 0.15f), 3f) : Palette.Paint(new Color(0.3f, 0.15f, 0.06f), 0.1f, 0.4f));

        // Roof: a hatch, pipe stubs, a gauge and seams.
        // A duct up through the gantry to a cooling fan above it.
        k.Slab(x + 0.12f, z + 0.08f, 0.3f, 0.26f, 0.62f, Palette.Hull, h + 0.05f);
        k.Rivets(new Vector3(x + 0.13f, h + 0.2f, z + 0.35f), new Vector3(x + 0.13f, h + 0.6f, z + 0.35f), 4, 0.013f, Palette.Steel);
        k.Rivets(new Vector3(x + 0.41f, h + 0.2f, z + 0.35f), new Vector3(x + 0.41f, h + 0.6f, z + 0.35f), 4, 0.013f, Palette.Steel);
        AssemblerFan(k, new Vector3(x + 0.27f, h + 0.67f, z + 0.21f));
        k.Gauge(new Vector3(x + 0.62f, h + 0.05f, z + 0.3f));
        k.Pipe(0.03f, Palette.Copper, new Vector3(x + 0.9f, h + 0.05f, z + 0.2f), new Vector3(x + 0.9f, h + 0.2f, z + 0.2f), new Vector3(x + 1.15f, h + 0.2f, z + 0.2f));
        k.Rivets(new Vector3(x + 0.05f, h + 0.06f, z + d - 0.02f), new Vector3(x + w - 0.05f, h + 0.06f, z + d - 0.02f), 10, 0.013f, Palette.Steel);
    }

    /// <summary>A cooling fan in a round shroud on the core's roof, turning once a loop.</summary>
    private static void AssemblerFan(Kit k, Vector3 at)
    {
        k.Cyl(at, 0.17f, 0.1f, Palette.HullDark, 0.16f, 20);
        k.Ring(at + new Vector3(0, 0.1f, 0), 0.14f, 0.18f, Palette.Steel);
        k.Cyl(at + new Vector3(0, 0.06f, 0), 0.13f, 0.02f, Palette.Paint(new Color(0.05f, 0.045f, 0.04f), 0, 1), -1, 18);
        Kit fan = k.Group(at + new Vector3(0, 0.08f, 0), Yaw(-k.Spin));
        for (int i = 0; i < 3; i++)
        {
            fan.Box(new Vector3(0, 0, 0), new Vector3(0.24f, 0.012f, 0.06f), Palette.Steel, Yaw(i * Mathf.Tau / 3) * Pitch(0.4f));
        }

        fan.Cyl(Vector3.Zero, 0.035f, 0.03f, Palette.DarkIron, -1, 10);
        k.Rod(at + new Vector3(-0.16f, 0.11f, 0), at + new Vector3(0.16f, 0.11f, 0), 0.01f, Palette.DarkIron, 4);
        k.Rod(at + new Vector3(0, 0.11f, -0.16f), at + new Vector3(0, 0.11f, 0.16f), 0.01f, Palette.DarkIron, 4);
    }

    /// <summary>The input hopper on the west: a rusted funnel on legs, dropping parts onto the bed.</summary>
    private static void AssemblerHopper(Kit k)
    {
        Vector3 c = new Vector3(0.38f, 0.95f, 1.45f);
        k.Cyl(c, 0.07f, 0.4f, Palette.Rust, 0.3f, 8);
        k.Cyl(c + new Vector3(0, 0.4f, 0), 0.3f, 0.08f, Palette.Iron, 0.31f, 8);
        k.Ring(c + new Vector3(0, 0.48f, 0), 0.27f, 0.32f, Palette.Steel);
        k.Cyl(c + new Vector3(0, 0.46f, 0), 0.24f, 0.02f, Palette.Paint(new Color(0.12f, 0.1f, 0.08f), 0.2f, 0.9f), -1, 8);

        // Scrap inside the mouth.
        k.Box(c + new Vector3(-0.05f, 0.47f, 0.03f), new Vector3(0.14f, 0.04f, 0.08f), Palette.Iron, Yaw(0.6f));
        k.Box(c + new Vector3(0.08f, 0.47f, -0.06f), new Vector3(0.1f, 0.04f, 0.1f), Palette.Rust, Yaw(-0.3f));
        k.Rivets(c + new Vector3(-0.29f, 0.44f, 0.0f), c + new Vector3(0.0f, 0.44f, 0.29f), 4, 0.014f, Palette.Steel);

        // Legs to the ground, splayed, and a spout onto the bed.
        foreach ((float dx, float dz) in new[] { (-0.24f, -0.22f), (-0.24f, 0.22f) })
        {
            k.Rod(new Vector3(c.X + dx - 0.08f, 0.09f, c.Z + dz), c + new Vector3(dx * 0.8f, 0.42f, dz * 0.8f), 0.025f, Palette.DarkIron, 6);
        }

        k.Rod(c, new Vector3(0.62f, 0.66f, 1.45f), 0.045f, Palette.Rust, 8);
    }

    /// <summary>The output chute on the south-east, sliding parts into a catch crate.</summary>
    private static void AssemblerChute(Kit k)
    {
        Vector3 a = new Vector3(2.45f, 0.6f, 2.05f), b = new Vector3(2.78f, 0.3f, 2.78f);
        Vector3 mid = (a + b) / 2;
        Vector3 dir = (b - a).Normalized();
        Basis turn = Basis.LookingAt(dir, Vector3.Up);
        float len = a.DistanceTo(b);
        k.Box(mid, new Vector3(0.26f, 0.03f, len), Palette.Steel, turn);
        k.Box(mid + (turn * new Vector3(0.13f, 0.05f, 0)), new Vector3(0.025f, 0.1f, len), Palette.Iron, turn);
        k.Box(mid + (turn * new Vector3(-0.13f, 0.05f, 0)), new Vector3(0.025f, 0.1f, len), Palette.Iron, turn);
        k.Rod(new Vector3(2.7f, 0.09f, 2.53f), mid + new Vector3(0, -0.02f, 0), 0.02f, Palette.DarkIron, 6);

        // The timber catch crate, with finished parts in it.
        k.Slab(2.56f, 2.68f, 0.4f, 0.3f, 0.22f, Palette.Timber);
        k.Slab(2.54f, 2.66f, 0.44f, 0.03f, 0.04f, Palette.DarkIron, 0.2f);
        k.Slab(2.54f, 2.95f, 0.44f, 0.03f, 0.04f, Palette.DarkIron, 0.2f);
        k.Slab(2.6f, 2.72f, 0.32f, 0.22f, 0.01f, Palette.Paint(new Color(0.08f, 0.07f, 0.06f), 0, 1), 0.2f);
        AssemblerCog(k, new Vector3(2.7f, 0.2f, 2.8f), 0.07f);
        k.Slab(2.8f, 2.76f, 0.1f, 0.12f, 0.05f, Palette.Copper, 0.2f);
    }

    /// <summary>The drive motor on the south side: copper-wound, with a spinning pulley and a belt up to the gantry.</summary>
    private static void AssemblerMotor(Kit k)
    {
        Vector3 axis = new Vector3(1.0f, 0.3f, 2.75f);
        k.Slab(0.72f, 2.6f, 0.56f, 0.3f, 0.06f, Palette.DarkIron, 0.09f);
        k.Rod(axis + new Vector3(-0.24f, 0, 0), axis + new Vector3(0.18f, 0, 0), 0.15f, Palette.Iron, 14);
        for (int i = 0; i < 5; i++)
        {
            float x = axis.X - 0.18f + (i * 0.08f);
            k.Rod(new Vector3(x, axis.Y, axis.Z), new Vector3(x + 0.03f, axis.Y, axis.Z), 0.165f, Palette.Copper, 14);
        }

        k.Rivets(new Vector3(axis.X - 0.22f, axis.Y + 0.16f, axis.Z), new Vector3(axis.X + 0.16f, axis.Y + 0.16f, axis.Z), 4, 0.014f, Palette.Steel);

        // Pulley on the east end, turning in the camera's view.
        Vector3 hub = axis + new Vector3(0.28f, 0, 0);
        k.Rod(axis + new Vector3(0.18f, 0, 0), hub + new Vector3(0.04f, 0, 0), 0.03f, Palette.Steel, 8);
        Kit pulley = k.Group(hub, new Basis(Vector3.Right, -k.Spin * 2));
        pulley.Ring(Vector3.Zero, 0.13f, 0.17f, Palette.DarkIron, Roll(Mathf.Pi / 2));
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            pulley.Rod(Vector3.Zero, new Vector3(0, Mathf.Cos(a) * 0.14f, Mathf.Sin(a) * 0.14f), 0.022f, Palette.Iron, 6);
        }

        pulley.Ball(new Vector3(0, 0.15f, 0), 0.025f, Palette.Yellow);

        // A belt guard of salvaged hull plate over the top of the pulley.
        k.Box(hub + new Vector3(0.06f, 0.2f, 0), new Vector3(0.1f, 0.03f, 0.4f), Palette.Hull);
        k.Box(hub + new Vector3(0.1f, 0.1f, 0), new Vector3(0.025f, 0.2f, 0.4f), Palette.Hull);
        k.Rivets(hub + new Vector3(0.06f, 0.22f, -0.16f), hub + new Vector3(0.06f, 0.22f, 0.16f), 4, 0.013f, Palette.Steel);

        // Belt up to the gantry's south rail.
        k.Rod(hub + new Vector3(0, 0.16f, -0.02f), new Vector3(hub.X, 1.42f, 2.53f), 0.018f, Palette.Rubber, 6);
        k.Rod(hub + new Vector3(0, 0.12f, 0.1f), new Vector3(hub.X, 1.42f, 2.6f), 0.018f, Palette.Rubber, 6);
        k.Cyl(new Vector3(hub.X - 0.04f, 1.36f, 2.58f), 0.07f, 0.08f, Palette.DarkIron, -1, 12);

        // Power cable along the ground from the mast to the motor.
        k.Cable(new Vector3(0.72f, 0.18f, 2.75f), new Vector3(0.4f, 0.1f, 2.5f), 0.04f, Palette.Rubber);
    }

    /// <summary>The power mast at the north-east: a timber pole with insulators feeding the core.</summary>
    private static void AssemblerMast(Kit k)
    {
        Vector3 foot = new Vector3(2.82f, 0, 0.18f);
        k.Cyl(foot, 0.11f, 0.1f, Palette.Concrete, 0.09f, 8);
        k.Cyl(foot + new Vector3(0, 0.1f, 0), 0.055f, 2.15f, Palette.Timber, 0.045f, 10);
        k.Box(foot + new Vector3(0, 2.05f, 0), new Vector3(0.42f, 0.06f, 0.07f), Palette.Timber);
        foreach (float dx in new[] { -0.16f, 0.16f })
        {
            k.Cyl(foot + new Vector3(dx, 2.08f, 0), 0.03f, 0.08f, Palette.Paint(new Color(0.8f, 0.78f, 0.7f), 0f, 0.3f), 0.022f, 10);
        }

        foreach (float y in new[] { 0.5f, 1.2f })
        {
            k.Slab(foot.X - 0.065f, foot.Z - 0.065f, 0.13f, 0.13f, 0.03f, Palette.DarkIron, y);
        }

        // Fuse box on the pole and the feed down to the core's roof.
        k.Slab(foot.X - 0.1f, foot.Z + 0.05f, 0.2f, 0.1f, 0.24f, Palette.Oxide, 0.9f);
        k.Ball(new Vector3(foot.X, 1.06f, foot.Z + 0.16f), 0.022f, Palette.Steel);
        k.Cable(foot + new Vector3(-0.16f, 2.15f, 0), new Vector3(2.15f, 1.05f, 0.2f), 0.25f, Palette.Rubber);
        k.Rod(foot + new Vector3(0, 0.9f, 0.1f), new Vector3(2.2f, 0.5f, 0.3f), 0.016f, Palette.Rubber, 6);
    }
}
