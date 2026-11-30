using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The burner drill: a skid-mounted bore rig, a tripod over the hole and a little upright boiler engine turning it.</summary>
    private static ModelDef BurnerDrillModel => new("burner-drill", 2, 2, 2.05f, BurnerDrillBuild, Frames: 16, Fps: 12, Turns: true, Glows: true, Smoke: new Vector3(1.55f, 1.72f, 1.22f), Flicker: true, Reach: 1.4f, Puffs: [(new Vector3(0.5f, 0.12f, -0.04f), Emit.Dust), (new Vector3(0.99f, 0.62f, 1.8f), Emit.Steam)]);

    /// <summary>Plate polished bright where ore and hands keep rubbing it.</summary>
    private static Material BurnerDrillWornPlate() => Palette.Weathered(new Color(0.5f, 0.46f, 0.4f), 0.8f, 0.3f, rust: 0.35f, grime: 0.25f, streaks: 0.2f, wear: 0.9f);

    private static void BurnerDrillBuild(Kit k, Color accent)
    {
        BurnerDrillSkids(k);
        BurnerDrillBore(k);
        BurnerDrillTripod(k, accent);
        BurnerDrillBoiler(k);
        BurnerDrillEngine(k);
        BurnerDrillFuel(k);
    }

    /// <summary>Two timber skids along the rig with iron cross-beams bolted over them; the ground shows between.</summary>
    private static void BurnerDrillSkids(Kit k)
    {
        foreach (float x in new[] { 0.12f, 1.7f })
        {
            k.Slab(x, 0.16f, 0.18f, 1.7f, 0.1f, Palette.Timber);
            k.Slab(x + 0.02f, 0.12f, 0.14f, 0.06f, 0.07f, Palette.Timber);
        }

        foreach (float z in new[] { 0.34f, 1.12f })
        {
            k.Slab(0.08f, z, 1.84f, 0.12f, 0.07f, Palette.DarkIron, 0.1f);
            foreach (float x in new[] { 0.21f, 1.79f })
            {
                k.Cyl(new Vector3(x - 0.04f, 0.17f, z + 0.06f), 0.024f, 0.022f, Palette.Steel, -1, 6);
                k.Cyl(new Vector3(x + 0.04f, 0.17f, z + 0.06f), 0.024f, 0.022f, Palette.Steel, -1, 6);
            }
        }
    }

    /// <summary>The gearbox over the hole, its turning ring gear and kelly bar, and the chute that tips ore out of the front.</summary>
    private static void BurnerDrillBore(Kit k)
    {
        Vector3 bore = new Vector3(0.62f, 0, 0.78f);

        // Spoil heaped round the hole, and the bit going into it.
        Material spoil = Palette.Weathered(new Color(0.36f, 0.29f, 0.22f), 0f, 0.95f, rust: 0.2f, grime: 0.8f, streaks: 0f, wear: 0.1f);
        k.Cyl(bore, 0.34f, 0.07f, spoil, 0.22f, 12);
        for (int i = 0; i < 9; i++)
        {
            float a = (i * 2.4f) + 0.3f;
            float r = 0.26f + (i % 3 * 0.05f);
            k.Ball(bore + new Vector3(Mathf.Cos(a) * r, 0.03f, Mathf.Sin(a) * r), 0.035f + (i % 2 * 0.012f), spoil);
        }

        float bob = Mathf.Sin(k.Spin * 2) * 0.03f;
        Kit drill = k.Group(bore + new Vector3(0, bob, 0), Yaw(k.Spin * 0.25f));
        drill.Cyl(new Vector3(0, -0.02f, 0), 0.06f, 0.3f, Palette.Steel, -1, 8);
        drill.Box(new Vector3(0, 0.95f, 0), new Vector3(0.07f, 0.9f, 0.07f), Palette.Steel);
        drill.Cyl(new Vector3(0, 1.38f, 0), 0.07f, 0.1f, Palette.DarkIron, -1, 10);

        // The gearbox on four legs, a scavenged hull panel bolted over one side.
        foreach ((float dx, float dz) in new[] { (-0.26f, -0.24f), (0.26f, -0.24f), (-0.26f, 0.24f), (0.26f, 0.24f) })
        {
            k.Slab(bore.X + dx - 0.035f, bore.Z + dz - 0.035f, 0.07f, 0.07f, 0.34f, Palette.DarkIron, 0.0f);
        }

        k.Bevel(bore.X - 0.32f, bore.Z - 0.3f, 0.64f, 0.6f, 0.26f, 0.08f, Palette.Iron, 0.32f);
        k.Slab(bore.X - 0.34f, bore.Z - 0.32f, 0.68f, 0.64f, 0.04f, Palette.Hull, 0.56f);
        k.Rivets(new Vector3(bore.X - 0.3f, 0.6f, bore.Z + 0.28f), new Vector3(bore.X + 0.3f, 0.6f, bore.Z + 0.28f), 6, 0.016f, Palette.Steel);
        k.Rivets(new Vector3(bore.X + 0.3f, 0.6f, bore.Z - 0.28f), new Vector3(bore.X + 0.3f, 0.6f, bore.Z + 0.2f), 5, 0.016f, Palette.Steel);
        k.Box(new Vector3(bore.X - 0.05f, 0.45f, bore.Z + 0.305f), new Vector3(0.4f, 0.2f, 0.02f), Palette.Hull);
        k.Rivets(new Vector3(bore.X - 0.22f, 0.53f, bore.Z + 0.32f), new Vector3(bore.X + 0.12f, 0.53f, bore.Z + 0.32f), 5, 0.016f, Palette.Steel);
        k.Rivets(new Vector3(bore.X - 0.22f, 0.37f, bore.Z + 0.32f), new Vector3(bore.X + 0.12f, 0.37f, bore.Z + 0.32f), 5, 0.016f, Palette.Steel);

        // The ring gear turns a quarter (four teeth) per loop.
        Kit gear = k.Group(bore + new Vector3(0, 0.6f, 0), Yaw(k.Spin * 0.25f));
        gear.Cyl(Vector3.Zero, 0.24f, 0.06f, Palette.Iron, -1, 24);
        for (int i = 0; i < 16; i++)
        {
            float a = i * Mathf.Tau / 16;
            gear.Box(new Vector3(Mathf.Cos(a) * 0.255f, 0.03f, Mathf.Sin(a) * 0.255f), new Vector3(0.05f, 0.06f, 0.035f), Palette.Steel, Yaw(-a));
        }

        gear.Cyl(new Vector3(0, 0.06f, 0), 0.11f, 0.04f, Palette.Steel, -1, 12);
        gear.BoltCircle(new Vector3(0, 0.1f, 0), 0.08f, 6, Palette.DarkIron);
        gear.Box(new Vector3(0.16f, 0.07f, 0), new Vector3(0.1f, 0.03f, 0.04f), Palette.Oxide);

        // Output chute out of the front, with ore riding it.
        Basis tilt = Pitch(-0.42f);
        Vector3 c = new Vector3(0.5f, 0.29f, 0.17f);
        k.Box(c, new Vector3(0.36f, 0.03f, 0.64f), BurnerDrillWornPlate(), tilt);
        k.Box(c + new Vector3(-0.18f, 0.05f, 0), new Vector3(0.03f, 0.1f, 0.6f), Palette.Rust, tilt);
        k.Box(c + new Vector3(0.18f, 0.05f, 0), new Vector3(0.03f, 0.1f, 0.6f), Palette.Rust, tilt);
        k.Rod(new Vector3(0.36f, 0, 0.04f), new Vector3(0.36f, 0.2f, 0.04f), 0.02f, Palette.DarkIron, 6);
        k.Rod(new Vector3(0.64f, 0, 0.04f), new Vector3(0.64f, 0.2f, 0.04f), 0.02f, Palette.DarkIron, 6);
        Material ore = Palette.Weathered(new Color(0.42f, 0.36f, 0.3f), 0.5f, 0.45f, rust: 0.5f, grime: 0.2f, streaks: 0f, wear: 0.8f);
        for (int i = 0; i < 3; i++)
        {
            float t = ((i / 3f) + (k.Phase * 2 / 3f)) % 1f;
            float zz = 0.44f - (t * 0.44f);
            k.Ball(new Vector3(0.44f + (i % 2 * 0.1f), 0.37f - (t * 0.19f) + 0.04f, zz), 0.04f, ore);
        }
    }

    /// <summary>A timber tripod over the hole with a sheave at its head, the rope down to the swivel and a lantern.</summary>
    private static void BurnerDrillTripod(Kit k, Color accent)
    {
        Vector3 head = new Vector3(0.62f, 1.86f, 0.78f);
        k.Rod(new Vector3(0.21f, 0.1f, 0.22f), head, 0.035f, Palette.Timber, 8);
        k.Rod(new Vector3(0.21f, 0.1f, 1.45f), head, 0.035f, Palette.Timber, 8);
        k.Rod(new Vector3(1.22f, 0.17f, 0.22f), head, 0.035f, Palette.Timber, 8);
        k.Rod(new Vector3(0.3f, 0.9f, 0.4f), new Vector3(0.3f, 0.9f, 1.2f), 0.018f, Palette.DarkIron, 6);
        k.Box(head + new Vector3(0, 0.02f, 0), new Vector3(0.16f, 0.1f, 0.16f), Palette.DarkIron);

        // The sheave turns two times per loop.
        Kit sheave = k.Group(head + new Vector3(0, 0.1f, 0.02f), Roll(-k.Spin * 2));
        sheave.Ring(Vector3.Zero, 0.07f, 0.12f, Palette.Steel, Pitch(Mathf.Pi / 2));
        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.Tau / 3;
            sheave.Rod(Vector3.Zero, new Vector3(Mathf.Cos(a) * 0.09f, Mathf.Sin(a) * 0.09f, 0), 0.012f, Palette.DarkIron, 4);
        }

        Material rope = Palette.Weathered(new Color(0.45f, 0.38f, 0.27f), 0f, 0.9f, rust: 0f, grime: 0.4f, streaks: 0f, wear: 0.1f);
        k.Rod(head + new Vector3(0.1f, 0.1f, 0.02f), new Vector3(0.72f, 1.42f, 0.8f), 0.014f, rope, 4);
        k.Rod(head + new Vector3(-0.1f, 0.12f, 0.02f), new Vector3(0.9f, 0.5f, 1.4f), 0.014f, rope, 4);

        // A lantern hung off the south leg.
        Vector3 lamp = new Vector3(0.36f, 0.82f, 1.17f);
        k.Rod(lamp + new Vector3(0, 0.1f, 0), lamp + new Vector3(0, 0.16f, 0), 0.008f, Palette.DarkIron, 4);
        k.Cyl(lamp, 0.04f, 0.09f, Palette.Glow(accent, 2.5f), -1, 8);
        k.Cyl(lamp + new Vector3(0, 0.09f, 0), 0.05f, 0.03f, Palette.DarkIron, 0.02f, 8);
        k.Light(lamp + new Vector3(0, 0.03f, 0.06f), accent, 0.9f, 0.8f);
    }

    /// <summary>The upright boiler on its brick firebox, with the fire door on the camera side and a chimney.</summary>
    private static void BurnerDrillBoiler(Kit k)
    {
        k.Bevel(1.06f, 0.96f, 0.76f, 0.74f, 0.42f, 0.12f, Palette.Brick, 0.0f);
        k.Bevel(1.04f, 0.94f, 0.8f, 0.78f, 0.05f, 0.13f, Palette.DarkIron, 0.42f);
        Vector3 b = new Vector3(1.44f, 0.47f, 1.33f);
        k.Cyl(b, 0.28f, 0.6f, Palette.Iron, -1, 20);
        foreach (float y in new[] { 0.06f, 0.3f, 0.54f })
        {
            k.Cyl(b + new Vector3(0, y, 0), 0.295f, 0.04f, Palette.Steel, -1, 20);
        }

        k.Cyl(b + new Vector3(0, 0.6f, 0), 0.28f, 0.1f, BurnerDrillWornPlate(), 0.15f, 20);
        k.Cyl(b + new Vector3(-0.06f, 0.7f, 0.08f), 0.07f, 0.06f, Palette.Steel, 0.05f, 10);
        k.Rivets(new Vector3(1.2f, 0.64f, 1.53f), new Vector3(1.66f, 0.64f, 1.53f), 5, 0.018f, Palette.Steel);
        k.Gauge(b + new Vector3(-0.2f, 0.52f, 0.12f));
        k.Valve(b + new Vector3(0.12f, 0.7f, -0.06f), Palette.Oxide);

        // Chimney, slightly off-centre, with a rain cap.
        Vector3 ch = new Vector3(1.55f, 1.25f, 1.22f);
        k.Cyl(new Vector3(ch.X, 1.1f, ch.Z), 0.075f, 0.56f, Palette.Rust, 0.065f, 12);
        k.Cyl(new Vector3(ch.X, 1.22f, ch.Z), 0.085f, 0.04f, Palette.DarkIron, -1, 12);
        k.Cyl(new Vector3(ch.X, 1.64f, ch.Z), 0.08f, 0.04f, Palette.DarkIron, -1, 12);

        // The fire door: iron frame, hinged leaf swung open, the grate glowing inside, soot above.
        Vector3 door = new Vector3(1.44f, 0.22f, 1.71f);
        k.Box(door, new Vector3(0.36f, 0.3f, 0.04f), Palette.DarkIron);
        k.Box(door + new Vector3(0, 0, 0.01f), new Vector3(0.28f, 0.22f, 0.04f), Palette.Paint(new Color(0.04f, 0.03f, 0.02f), 0, 1));
        k.Box(door + new Vector3(0, -0.04f, 0.02f), new Vector3(0.24f, 0.11f, 0.03f), Palette.Fire(3.2f));
        k.Box(door + new Vector3(-0.2f, 0, 0.1f), new Vector3(0.02f, 0.22f, 0.18f), Palette.Iron, Yaw(0.5f));
        k.Box(door + new Vector3(0, 0.2f, 0.005f), new Vector3(0.3f, 0.08f, 0.03f), Palette.Paint(new Color(0.07f, 0.06f, 0.05f), 0, 1));
        for (int i = 0; i < 3; i++)
        {
            Flame(k, door + new Vector3(-0.07f + (i * 0.07f), -0.03f, 0.0f), 0.03f, 0.06f + (0.04f * Mathf.Sin((k.Spin * (i + 2)) + i)));
        }

        k.Light(door + new Vector3(0, 0.05f, 0.25f), _fire, 1.5f, 1.8f);
    }

    /// <summary>The single-cylinder engine on the south side: piston, crank and flywheel, driving a shaft to the gearbox.</summary>
    private static void BurnerDrillEngine(Kit k)
    {
        Vector3 fly = new Vector3(0.42f, 0.42f, 1.66f);
        float a = k.Spin;

        // Bearing pedestal and shaft back to the gearbox.
        k.Slab(fly.X - 0.06f, fly.Z - 0.16f, 0.12f, 0.12f, 0.36f, Palette.DarkIron, 0.0f);
        k.Rod(new Vector3(fly.X, fly.Y, fly.Z + 0.05f), new Vector3(fly.X, fly.Y, 1.08f), 0.03f, Palette.Steel, 10);
        Kit coupling = k.Group(new Vector3(fly.X, fly.Y, 1.2f), Roll(a));
        coupling.Rod(Vector3.Zero, new Vector3(0, 0, 0.04f), 0.06f, Palette.DarkIron, 10);
        for (int i = 0; i < 4; i++)
        {
            float b = i * Mathf.Tau / 4;
            coupling.Ball(new Vector3(Mathf.Cos(b) * 0.045f, Mathf.Sin(b) * 0.045f, 0.045f), 0.014f, Palette.Steel);
        }

        // Flywheel: one turn per loop.
        Kit wheel = k.Group(fly, Roll(a));
        wheel.Ring(Vector3.Zero, 0.22f, 0.29f, BurnerDrillWornPlate(), Pitch(Mathf.Pi / 2));
        for (int i = 0; i < 6; i++)
        {
            float b = i * Mathf.Tau / 6;
            wheel.Rod(Vector3.Zero, new Vector3(Mathf.Cos(b) * 0.23f, Mathf.Sin(b) * 0.23f, 0), 0.018f, Palette.Iron, 6);
        }

        wheel.Rod(new Vector3(0, 0, -0.04f), new Vector3(0, 0, 0.06f), 0.05f, Palette.Steel, 10);
        Vector3 pin = new Vector3(0.15f, 0, 0.07f);
        wheel.Rod(new Vector3(0, 0, 0.06f), pin, 0.03f, Palette.Iron, 6);

        // Connecting rod and crosshead follow the crank pin.
        Vector3 p = fly + new Vector3(Mathf.Cos(a) * 0.15f, Mathf.Sin(a) * 0.15f, 0.07f);
        float len = 0.36f;
        float dy = p.Y - fly.Y;
        Vector3 cross = new Vector3(p.X + Mathf.Sqrt((len * len) - (dy * dy)), fly.Y, fly.Z + 0.07f);
        k.Rod(p, cross, 0.022f, Palette.Steel, 6);
        k.Box(cross, new Vector3(0.06f, 0.06f, 0.06f), Palette.DarkIron);
        k.Rod(cross, new Vector3(1.0f, fly.Y, fly.Z + 0.07f), 0.014f, Palette.Steel, 6);
        k.Slab(0.62f, fly.Z - 0.02f, 0.4f, 0.18f, 0.32f, Palette.DarkIron, 0.0f);
        k.Rivets(new Vector3(0.66f, 0.27f, fly.Z + 0.165f), new Vector3(0.98f, 0.27f, fly.Z + 0.165f), 4, 0.018f, Palette.Steel);
        k.Rod(new Vector3(0.62f, 0.33f, fly.Z + 0.12f), new Vector3(0.94f, 0.33f, fly.Z + 0.12f), 0.012f, Palette.Steel, 6);

        // The cylinder against the firebox, fed by a steam pipe off the boiler.
        k.Rod(new Vector3(0.96f, fly.Y, fly.Z + 0.07f), new Vector3(1.12f, fly.Y, fly.Z + 0.07f), 0.09f, Palette.Iron, 14);
        k.Ring(new Vector3(0.96f, fly.Y, fly.Z + 0.07f), 0.07f, 0.1f, Palette.DarkIron, Roll(Mathf.Pi / 2));
        k.Pipe(0.025f, Palette.Copper, new Vector3(1.22f, 0.85f, 1.5f), new Vector3(1.05f, 0.85f, 1.75f), new Vector3(1.05f, 0.52f, 1.75f));
        k.Valve(new Vector3(1.05f, 0.7f, 1.79f), Palette.Oxide);
        k.Pipe(0.02f, Palette.DarkIron, new Vector3(0.99f, 0.5f, 1.8f), new Vector3(0.99f, 0.6f, 1.8f));
    }

    /// <summary>A timber fuel bin by the boiler, heaped with carbon and biomass, a shovel leaning on it.</summary>
    private static void BurnerDrillFuel(Kit k)
    {
        k.Slab(1.36f, 0.22f, 0.5f, 0.56f, 0.28f, Palette.Timber, 0.17f);
        foreach ((float x, float z) in new[] { (1.36f, 0.22f), (1.82f, 0.22f), (1.36f, 0.74f), (1.82f, 0.74f) })
        {
            k.Slab(x - 0.01f, z - 0.01f, 0.06f, 0.06f, 0.32f, Palette.DarkIron, 0.17f);
        }

        k.Box(new Vector3(1.6f, 0.47f, 0.36f), new Vector3(0.5f, 0.025f, 0.3f), Palette.Hull, Roll(0.12f));
        k.Rivets(new Vector3(1.4f, 0.47f, 0.48f), new Vector3(1.8f, 0.52f, 0.48f), 4, 0.016f, Palette.Steel);
        Material coal = Palette.Weathered(new Color(0.1f, 0.09f, 0.085f), 0.2f, 0.5f, rust: 0f, grime: 0.2f, streaks: 0f, wear: 0.6f);
        Material bio = Palette.Weathered(new Color(0.32f, 0.3f, 0.16f), 0f, 0.9f, rust: 0f, grime: 0.3f, streaks: 0f, wear: 0.1f);
        for (int i = 0; i < 10; i++)
        {
            float x = 1.44f + (i * 0.37f % 0.36f);
            float z = 0.54f + (i * 0.23f % 0.22f);
            k.Ball(new Vector3(x, 0.46f + (i % 3 * 0.02f), z), 0.05f, i % 3 == 0 ? bio : coal);
        }

        k.Rod(new Vector3(1.94f, 0.0f, 0.95f), new Vector3(1.88f, 0.6f, 0.62f), 0.014f, Palette.Timber, 5);
        k.Box(new Vector3(1.945f, 0.06f, 0.99f), new Vector3(0.1f, 0.12f, 0.02f), Palette.Iron, Pitch(0.2f));
    }
}
