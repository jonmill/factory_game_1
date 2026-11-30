using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The steam engine: a brick-fired upright boiler driving a walking-beam engine, flywheel and dynamo.</summary>
    private static ModelDef SteamEngineModel => new("steam-engine", 2, 2, 2.3f, SteamEngineBuild, Frames: 16, Fps: 12, Glows: true, Smoke: new Vector3(0.4f, 2.28f, 0.66f), Flicker: true, Reach: 1.3f, Puffs: [(new Vector3(0.98f, 1.02f, 1.16f), Emit.Steam), (new Vector3(0.74f, 1.62f, 0.86f), Emit.Steam)]);

    private static void SteamEngineBuild(Kit k, Color accent)
    {
        Material soot = Palette.Paint(new Color(0.07f, 0.06f, 0.05f), 0f, 1f);
        Material lamp = Palette.Glow(accent, ((int)(k.Phase * 16) % 8) < 5 ? 3.2f : 1.2f);

        SteamEngineFirebox(k, soot);
        SteamEngineBoiler(k, soot);
        SteamEngineWater(k);
        SteamEngineEngine(k);
        SteamEngineDynamo(k, lamp, accent);
        SteamEngineFuel(k, soot);
    }

    /// <summary>The brick firebox on the ground, with iron hoops, a half-open fire door and a glowing ash pit.</summary>
    private static void SteamEngineFirebox(Kit k, Material soot)
    {
        // Iron sill under the brick so it sits on a footing, not on a slab.
        k.Slab(0.08f, 0.36f, 0.9f, 0.94f, 0.05f, Palette.DarkIron);
        k.Bevel(0.1f, 0.4f, 0.86f, 0.86f, 0.5f, 0.14f, Palette.Brick, 0.05f);
        foreach (float y in new[] { 0.14f, 0.46f })
        {
            k.Bevel(0.08f, 0.38f, 0.9f, 0.9f, 0.045f, 0.15f, Palette.Iron, y);
        }

        k.Rivets(new Vector3(0.24f, 0.165f, 1.285f), new Vector3(0.84f, 0.165f, 1.285f), 6, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(0.24f, 0.485f, 1.285f), new Vector3(0.84f, 0.485f, 1.285f), 6, 0.022f, Palette.Steel);

        // Corner anchor bolts.
        foreach ((float x, float z) in new[] { (0.12f, 0.4f), (0.94f, 0.4f), (0.12f, 1.26f), (0.94f, 1.26f) })
        {
            k.Cyl(new Vector3(x, 0.05f, z), 0.03f, 0.03f, Palette.Steel, -1, 6);
        }

        // Fire door on the south face: iron frame, dark mouth, fire, and the door swung half open.
        float fz = 1.26f;
        k.Box(new Vector3(0.5f, 0.31f, fz + 0.02f), new Vector3(0.4f, 0.26f, 0.05f), Palette.DarkIron);
        k.Box(new Vector3(0.5f, 0.31f, fz + 0.045f), new Vector3(0.3f, 0.17f, 0.02f), soot);
        k.Box(new Vector3(0.5f, 0.28f, fz + 0.05f), new Vector3(0.26f, 0.1f, 0.02f), Palette.Fire(3f));
        k.Box(new Vector3(0.5f, 0.32f, fz + 0.052f), new Vector3(0.14f, 0.04f, 0.02f), Palette.Glow(new Color(1f, 0.85f, 0.5f), 3.6f));
        Kit door = k.Group(new Vector3(0.67f, 0.31f, fz + 0.06f), Yaw(-1.05f));
        door.Box(new Vector3(-0.08f, 0, 0.012f), new Vector3(0.17f, 0.2f, 0.025f), Palette.Iron);
        door.Box(new Vector3(-0.13f, 0, 0.032f), new Vector3(0.03f, 0.03f, 0.03f), Palette.Steel);
        door.Rivets(new Vector3(-0.02f, 0.07f, 0.028f), new Vector3(-0.02f, -0.07f, 0.028f), 2, 0.022f, Palette.Steel);

        // Ash pit grate below the door, and soot rising up the brick above it.
        k.Box(new Vector3(0.5f, 0.1f, fz + 0.03f), new Vector3(0.26f, 0.05f, 0.03f), soot);
        k.Box(new Vector3(0.5f, 0.1f, fz + 0.045f), new Vector3(0.2f, 0.025f, 0.02f), Palette.Fire(2f));
        k.Box(new Vector3(0.5f, 0.42f, fz + 0.005f), new Vector3(0.36f, 0.06f, 0.02f), soot);
        k.Light(new Vector3(0.5f, 0.62f, fz + 0.26f), new Color(1f, 0.5f, 0.15f), 1.5f, 1.7f);

        // The chimney flue climbs out of the firebox's back corner beside the boiler.
        k.Bevel(0.1f, 0.4f, 0.32f, 0.3f, 0.2f, 0.06f, Palette.Brick, 0.55f);
        k.Slab(0.08f, 0.38f, 0.3f, 0.26f, 0.03f, Palette.Hull, 0.75f);
        k.Rivets(new Vector3(0.12f, 0.785f, 0.42f), new Vector3(0.12f, 0.785f, 0.6f), 2, 0.022f, Palette.Steel);
    }

    /// <summary>The upright riveted boiler on the firebox, its stack, steam dome, gauges and a bolted hull patch.</summary>
    private static void SteamEngineBoiler(Kit k, Material soot)
    {
        Vector3 b = new Vector3(0.53f, 0.55f, 0.83f);
        const float r = 0.33f;
        k.Cyl(b, r, 0.74f, Palette.Iron, -1, 28);
        foreach (float y in new[] { 0.04f, 0.38f, 0.7f })
        {
            k.Cyl(b + new Vector3(0, y, 0), r + 0.02f, 0.045f, y > 0.5f ? Palette.Steel : Palette.DarkIron, -1, 28);
        }

        // Rivet seams round the bands on the visible half.
        for (int i = 0; i < 9; i++)
        {
            float a = Mathf.Pi * (0.05f + (i * 0.11f));
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            k.Ball(b + (dir * (r + 0.022f)) + new Vector3(0, 0.6f, 0), 0.022f, Palette.Steel);
            k.Ball(b + (dir * (r + 0.022f)) + new Vector3(0, 0.27f, 0), 0.022f, Palette.Steel);
        }

        // A vertical seam strap on the east side.
        k.Box(b + new Vector3(r * 0.72f, 0.37f, r * 0.68f), new Vector3(0.04f, 0.66f, 0.04f), Palette.DarkIron, Yaw(-Mathf.Pi / 4));

        // A salvaged lander hull panel bolted over a patched spot on the south-west.
        Basis patchTurn = Yaw(0.55f);
        Vector3 patch = b + new Vector3(-0.17f, 0.2f, 0.29f);
        k.Box(patch, new Vector3(0.3f, 0.3f, 0.03f), Palette.Hull, patchTurn);
        foreach ((float px, float py) in new[] { (-0.125f, -0.125f), (0.125f, -0.125f), (-0.125f, 0.125f), (0.125f, 0.125f) })
        {
            k.Ball(patch + (patchTurn * new Vector3(px, py, 0.02f)), 0.022f, Palette.Steel);
        }

        // Domed crown and the stack, offset to the north-west, with a spark-arrester cap and guy wires.
        float top = b.Y + 0.74f;
        k.Cyl(new Vector3(b.X, top, b.Z), r, 0.1f, Palette.DarkIron, r * 0.78f, 28);
        k.Ball(new Vector3(b.X, top + 0.1f, b.Z), r * 0.78f, Palette.Iron, true);
        Vector3 stack = new Vector3(0.4f, top, 0.66f);
        k.Cyl(stack, 0.1f, 2.18f - top, Palette.DarkIron, 0.085f, 16);
        k.Cyl(stack + new Vector3(0, 0.28f, 0), 0.115f, 0.04f, Palette.Iron, -1, 16);
        k.Cyl(stack + new Vector3(0, 0.78f, 0), 0.105f, 0.04f, Palette.Iron, -1, 16);
        k.Cyl(new Vector3(stack.X, 2.12f, stack.Z), 0.1f, 0.06f, Palette.Iron, 0.13f, 16);
        k.Cyl(new Vector3(stack.X, 2.18f, stack.Z), 0.13f, 0.06f, Palette.Copper, 0.06f, 12);
        k.Cyl(new Vector3(stack.X, 2.12f, stack.Z), 0.08f, 0.065f, soot, -1, 12);
        Vector3 collar = new Vector3(stack.X, 1.95f, stack.Z);
        k.Rod(collar, new Vector3(0.04f, 0.02f, 0.18f), 0.011f, Palette.DarkIron, 4);
        k.Rod(collar, new Vector3(0.05f, 0.02f, 1.72f), 0.011f, Palette.DarkIron, 4);
        k.Cyl(new Vector3(0.04f, 0, 0.18f), 0.03f, 0.04f, Palette.Steel, -1, 6);
        k.Cyl(new Vector3(0.05f, 0, 1.72f), 0.03f, 0.04f, Palette.Steel, -1, 6);

        // Steam dome on the crown with a safety valve and whistle.
        Vector3 dome = new Vector3(0.72f, top + 0.08f, 0.88f);
        k.Cyl(dome, 0.1f, 0.18f, Palette.Copper, -1, 16);
        k.Ball(dome + new Vector3(0, 0.18f, 0), 0.1f, Palette.Copper, true);
        k.Cyl(dome + new Vector3(0, 0.26f, 0), 0.025f, 0.1f, Palette.Steel, -1, 8);
        k.Rod(dome + new Vector3(0, 0.31f, 0), dome + new Vector3(0.12f, 0.31f, 0.02f), 0.012f, Palette.Steel, 5);
        k.Ball(dome + new Vector3(0.12f, 0.31f, 0.02f), 0.026f, Palette.DarkIron);
        k.BoltCircle(dome + new Vector3(0, 0.005f, 0), 0.115f, 8, Palette.Steel);

        // Pressure gauge and a water sight glass on the south face.
        k.Box(b + new Vector3(0.05f, 0.55f, r + 0.02f), new Vector3(0.12f, 0.03f, 0.05f), Palette.DarkIron);
        k.Gauge(b + new Vector3(0.05f, 0.565f, r + 0.04f));
        Vector3 glass = b + new Vector3(0.24f, 0.18f, r - 0.08f);
        k.Rod(glass, glass + new Vector3(0, 0.3f, 0), 0.022f, Palette.ClearGlass, 8);
        k.Box(glass, new Vector3(0.06f, 0.04f, 0.06f), Palette.Copper);
        k.Box(glass + new Vector3(0, 0.3f, 0), new Vector3(0.06f, 0.04f, 0.06f), Palette.Copper);

        // Soot down the north side of the stack where smoke settles, and a blowdown valve at the foot.
        k.Valve(new Vector3(0.88f, 0.55f, 1.05f), Palette.Oxide);
    }

    /// <summary>Feed water: a suction pipe over the north edge to the water, a hand feed pump and a check valve.</summary>
    private static void SteamEngineWater(Kit k)
    {
        k.Pipe(0.035f, Palette.Iron, new Vector3(0.82f, 0.72f, 0.65f), new Vector3(0.95f, 0.72f, 0.4f), new Vector3(0.95f, 0.36f, 0.18f), new Vector3(0.95f, 0.36f, 0.02f));
        k.Pipe(0.04f, Palette.Rubber, new Vector3(0.95f, 0.36f, 0.02f), new Vector3(0.95f, 0.16f, -0.08f), new Vector3(0.95f, 0.02f, -0.16f));
        k.Cyl(new Vector3(0.95f, 0, -0.16f), 0.06f, 0.06f, Palette.DarkIron, 0.045f, 10);

        // A feed-water tank cut from a lander fuel tank, on a timber cradle, with a hand pump on top.
        Vector3 t0 = new Vector3(1.19f, 0.26f, 0.05f), t1 = new Vector3(1.19f, 0.26f, 0.5f);
        foreach (float z in new[] { 0.12f, 0.43f })
        {
            k.Slab(1.03f, z - 0.04f, 0.32f, 0.08f, 0.1f, Palette.Timber);
        }

        k.Rod(t0, t1, 0.15f, Palette.Hull, 20);
        k.Ball(t0, 0.15f, Palette.Hull);
        k.Ball(t1, 0.15f, Palette.Hull);
        foreach (float z in new[] { 0.14f, 0.41f })
        {
            k.Rod(new Vector3(1.19f, 0.26f, z - 0.02f), new Vector3(1.19f, 0.26f, z + 0.02f), 0.162f, Palette.DarkIron, 20);
        }

        k.Rivets(new Vector3(1.19f, 0.42f, 0.18f), new Vector3(1.19f, 0.42f, 0.37f), 4, 0.022f, Palette.Steel);
        k.Cyl(new Vector3(1.26f, 0.38f, 0.28f), 0.04f, 0.14f, Palette.Iron, -1, 10);
        k.Rod(new Vector3(1.26f, 0.52f, 0.28f), new Vector3(1.36f, 0.6f, 0.2f), 0.013f, Palette.Steel, 5);
        k.Pipe(0.022f, Palette.Iron, new Vector3(1.04f, 0.26f, 0.2f), new Vector3(0.97f, 0.26f, 0.2f));
        k.Valve(new Vector3(0.95f, 0.75f, 0.4f), Palette.Oxide);
    }

    /// <summary>The walking-beam engine on a timber bed: cylinder, beam on a trestle, crank, shaft and flywheel.</summary>
    private static void SteamEngineEngine(Kit k)
    {
        // Timber sleepers and an iron bedplate, with anchor bolts.
        foreach (float z in new[] { 0.5f, 1.3f })
        {
            k.Slab(0.98f, z, 0.96f, 0.16f, 0.07f, Palette.Timber);
            foreach (float x in new[] { 1.04f, 1.88f })
            {
                k.Cyl(new Vector3(x, 0.07f, z + 0.08f), 0.026f, 0.03f, Palette.Steel, -1, 6);
            }
        }

        k.Slab(1.0f, 0.62f, 0.3f, 0.7f, 0.06f, Palette.DarkIron, 0.07f);
        k.Slab(1.42f, 0.42f, 0.34f, 1.0f, 0.06f, Palette.DarkIron, 0.07f);
        const float bed = 0.13f;

        // The cylinder with its valve chest, standing under the beam's west end.
        Vector3 cyl = new Vector3(1.05f, bed, 0.95f);
        k.Cyl(cyl, 0.14f, 0.46f, Palette.DarkIron, -1, 20);
        k.Cyl(cyl, 0.16f, 0.05f, Palette.Iron, -1, 20);
        k.Cyl(cyl + new Vector3(0, 0.44f, 0), 0.16f, 0.05f, Palette.Copper, -1, 20);
        k.BoltCircle(cyl + new Vector3(0, 0.49f, 0), 0.12f, 8, Palette.Steel);
        k.Cyl(cyl + new Vector3(0, 0.49f, 0), 0.04f, 0.06f, Palette.Steel, -1, 10);
        k.Slab(1.13f, 0.82f, 0.12f, 0.26f, 0.34f, Palette.Iron, bed + 0.06f);
        k.Rivets(new Vector3(1.255f, bed + 0.36f, 0.86f), new Vector3(1.255f, bed + 0.36f, 1.04f), 3, 0.022f, Palette.Steel);

        // Live steam from the dome down to the valve chest; the exhaust stub up the south side.
        k.Pipe(0.03f, Palette.Copper, new Vector3(0.78f, 1.4f, 0.88f), new Vector3(0.96f, 1.4f, 0.82f), new Vector3(1.19f, 0.9f, 0.82f), new Vector3(1.19f, bed + 0.42f, 0.88f));
        k.Pipe(0.03f, Palette.DarkIron, new Vector3(0.98f, bed + 0.25f, 1.08f), new Vector3(0.98f, bed + 0.25f, 1.16f), new Vector3(0.98f, 0.98f, 1.16f));

        // Animation: the crank turns once per loop, the beam rocks with it.
        float theta = k.Spin;
        const float crankR = 0.14f, arm = 0.3f;
        Vector3 shaft = new Vector3(1.6f, 0.48f, 0);
        Vector3 pivot = new Vector3(1.32f, 1.24f, 0.95f);
        float phi = Mathf.Asin(crankR * Mathf.Sin(theta) / arm);
        Vector3 east = pivot + new Vector3(Mathf.Cos(phi) * arm, Mathf.Sin(phi) * arm, 0);
        Vector3 west = pivot - new Vector3(Mathf.Cos(phi) * arm, Mathf.Sin(phi) * arm, 0);
        Vector3 pin = new Vector3(shaft.X + (Mathf.Cos(theta) * crankR), shaft.Y + (Mathf.Sin(theta) * crankR), 0.95f);

        // Timber trestle (an A-frame each side of the beam) with iron bearing at the top.
        foreach (float z in new[] { 0.78f, 1.12f })
        {
            Vector3 apex = new Vector3(pivot.X, pivot.Y - 0.04f, z);
            k.Rod(new Vector3(1.12f, bed, z), apex, 0.032f, Palette.Timber, 6);
            k.Rod(new Vector3(1.52f, bed, z), apex, 0.032f, Palette.Timber, 6);
            k.Rod(new Vector3(1.2f, 0.62f, z), new Vector3(1.44f, 0.62f, z), 0.022f, Palette.DarkIron, 5);
            k.Box(apex, new Vector3(0.1f, 0.07f, 0.07f), Palette.DarkIron);
        }

        k.Rod(new Vector3(pivot.X, pivot.Y, 0.74f), new Vector3(pivot.X, pivot.Y, 1.16f), 0.025f, Palette.Steel, 8);

        // The beam: a deep iron girder rocking about the pivot, with end pins.
        Kit beam = k.Group(pivot, Roll(phi));
        beam.Box(Vector3.Zero, new Vector3(0.72f, 0.09f, 0.07f), Palette.Iron);
        beam.Box(new Vector3(0, 0.05f, 0), new Vector3(0.74f, 0.022f, 0.1f), Palette.Steel);
        beam.Box(new Vector3(0, -0.05f, 0), new Vector3(0.74f, 0.022f, 0.1f), Palette.DarkIron);
        beam.Rivets(new Vector3(-0.28f, 0, 0.04f), new Vector3(0.28f, 0, 0.04f), 6, 0.022f, Palette.Steel);
        beam.Ball(new Vector3(0, 0, 0.06f), 0.04f, Palette.Steel);

        // Piston rod (west) and connecting rod (east).
        k.Rod(west, new Vector3(cyl.X, cyl.Y + 0.5f, cyl.Z), 0.02f, Palette.Steel, 8);
        k.Box(west + new Vector3(0, -0.06f, 0), new Vector3(0.06f, 0.06f, 0.09f), Palette.DarkIron);
        k.Rod(east, pin, 0.026f, Palette.Iron, 8);
        k.Box(east, new Vector3(0.06f, 0.07f, 0.09f), Palette.DarkIron);

        // Bearing pedestals and the crankshaft, running south to the flywheel and north to the dynamo.
        foreach (float z in new[] { 0.72f, 1.22f })
        {
            k.Slab(1.52f, z - 0.06f, 0.16f, 0.12f, 0.3f, Palette.Iron, bed);
            k.Box(new Vector3(1.6f, 0.5f, z), new Vector3(0.2f, 0.06f, 0.14f), Palette.DarkIron);
            k.Rivets(new Vector3(1.53f, 0.535f, z), new Vector3(1.67f, 0.535f, z), 2, 0.022f, Palette.Steel);
        }

        k.Rod(new Vector3(1.6f, 0.48f, 0.3f), new Vector3(1.6f, 0.48f, 1.62f), 0.032f, Palette.Steel, 10);

        // Crank web and pin, turning with the shaft.
        Kit crank = k.Group(new Vector3(shaft.X, shaft.Y, 0.95f), Roll(theta));
        crank.Box(new Vector3(crankR / 2, 0, -0.04f), new Vector3(crankR + 0.1f, 0.08f, 0.03f), Palette.DarkIron);
        crank.Box(new Vector3(crankR / 2, 0, 0.04f), new Vector3(crankR + 0.1f, 0.08f, 0.03f), Palette.DarkIron);
        crank.Rod(new Vector3(crankR, 0, -0.05f), new Vector3(crankR, 0, 0.05f), 0.022f, Palette.Steel, 8);

        // Flywheel facing the camera: rim, six spokes, hub, and a balance weight; turns once per loop.
        Kit wheel = k.Group(new Vector3(shaft.X, shaft.Y, 1.48f), Roll(theta));
        wheel.Ring(Vector3.Zero, 0.33f, 0.4f, Palette.DarkIron, Pitch(Mathf.Pi / 2));
        wheel.Ring(new Vector3(0, 0, 0.02f), 0.37f, 0.41f, Palette.Steel, Pitch(Mathf.Pi / 2));
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.Tau / 6;
            wheel.Rod(Vector3.Zero, new Vector3(Mathf.Cos(a) * 0.34f, Mathf.Sin(a) * 0.34f, 0), 0.024f, Palette.Iron, 6);
        }

        wheel.Cyl(new Vector3(0, 0, -0.05f), 0.08f, 0.1f, Palette.DarkIron, -1, 12);
        wheel.Ball(new Vector3(0, 0, 0.05f), 0.05f, Palette.Steel);
        wheel.Box(new Vector3(0, -0.31f, 0.02f), new Vector3(0.14f, 0.06f, 0.05f), Palette.Rust);

        // A flyball governor on the valve chest, spinning three times per loop.
        Vector3 govBase = new Vector3(1.19f, bed + 0.4f, 1.0f);
        k.Cyl(govBase, 0.03f, 0.06f, Palette.DarkIron, -1, 8);
        Kit gov = k.Group(govBase + new Vector3(0, 0.06f, 0), Yaw(k.Spin * 3));
        gov.Rod(Vector3.Zero, new Vector3(0, 0.2f, 0), 0.012f, Palette.Steel, 5);
        foreach (float side in new[] { -1f, 1f })
        {
            gov.Rod(new Vector3(0, 0.18f, 0), new Vector3(side * 0.09f, 0.08f, 0), 0.01f, Palette.Steel, 4);
            gov.Ball(new Vector3(side * 0.09f, 0.08f, 0), 0.03f, Palette.Copper);
        }
    }

    /// <summary>The dynamo on the shaft's north end, its cable to a timber insulator post with a running lamp.</summary>
    private static void SteamEngineDynamo(Kit k, Material lamp, Color accent)
    {
        // Field frame on the bedplate and the turning armature drum.
        k.Slab(1.4f, 0.2f, 0.4f, 0.32f, 0.07f, Palette.DarkIron, 0.07f);
        k.Box(new Vector3(1.6f, 0.36f, 0.36f), new Vector3(0.44f, 0.26f, 0.22f), Palette.HullDark);
        k.Box(new Vector3(1.6f, 0.5f, 0.36f), new Vector3(0.3f, 0.05f, 0.24f), Palette.DarkIron);
        Kit arm = k.Group(new Vector3(1.6f, 0.48f, 0.36f), Roll(k.Spin));
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            arm.Box(new Vector3(Mathf.Cos(a) * 0.12f, Mathf.Sin(a) * 0.12f, 0), new Vector3(0.06f, 0.06f, 0.26f), Palette.Copper, Roll(a));
        }

        arm.Rod(new Vector3(0, 0, -0.14f), new Vector3(0, 0, 0.14f), 0.08f, Palette.Copper, 12);
        k.Ring(new Vector3(1.6f, 0.48f, 0.2f), 0.13f, 0.17f, Palette.Iron, Pitch(Mathf.Pi / 2));
        k.Ring(new Vector3(1.6f, 0.48f, 0.52f), 0.13f, 0.17f, Palette.Iron, Pitch(Mathf.Pi / 2));
        k.Rivets(new Vector3(1.42f, 0.49f, 0.25f), new Vector3(1.42f, 0.49f, 0.47f), 3, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(1.78f, 0.49f, 0.25f), new Vector3(1.78f, 0.49f, 0.47f), 3, 0.022f, Palette.Steel);

        // A rain hood over the electrics: a salvaged lander hull panel on two iron stays, sloping north.
        Basis hood = Pitch(-0.32f);
        k.Box(new Vector3(1.6f, 0.78f, 0.36f), new Vector3(0.48f, 0.035f, 0.4f), Palette.Hull, hood);
        k.Box(new Vector3(1.6f, 0.8f, 0.36f), new Vector3(0.04f, 0.03f, 0.42f), Palette.HullDark, hood);
        foreach (float x in new[] { 1.38f, 1.82f })
        {
            k.Rod(new Vector3(x, 0.45f, 0.36f), new Vector3(x, 0.76f, 0.4f), 0.016f, Palette.DarkIron, 5);
            k.Ball(new Vector3(x - (Mathf.Sign(x - 1.6f) * 0.03f), 0.75f, 0.24f), 0.022f, Palette.Steel);
            k.Ball(new Vector3(x - (Mathf.Sign(x - 1.6f) * 0.03f), 0.83f, 0.48f), 0.022f, Palette.Steel);
        }

        // Terminal box in the building's colour (the electrical end), cables up to the post.
        k.Box(new Vector3(1.86f, 0.4f, 0.36f), new Vector3(0.08f, 0.14f, 0.16f), Palette.Paint(Muted(accent), 0.3f, 0.5f));
        k.Cable(new Vector3(1.9f, 0.44f, 0.32f), new Vector3(1.84f, 1.02f, 0.1f), 0.06f, Palette.Rubber);
        k.Cable(new Vector3(1.9f, 0.44f, 0.4f), new Vector3(1.84f, 1.02f, 0.22f), 0.08f, Palette.Rubber);

        // Timber post with a cross-arm, two insulators and a caged running lamp.
        k.Slab(1.76f, 0.08f, 0.16f, 0.16f, 0.05f, Palette.DarkIron);
        k.Cyl(new Vector3(1.84f, 0, 0.16f), 0.045f, 1.12f, Palette.Timber, 0.038f, 8);
        k.Box(new Vector3(1.84f, 1.02f, 0.16f), new Vector3(0.06f, 0.05f, 0.34f), Palette.Timber);
        foreach (float z in new[] { 0.04f, 0.28f })
        {
            k.Cyl(new Vector3(1.84f, 1.045f, z), 0.03f, 0.07f, Palette.Paint(new Color(0.72f, 0.68f, 0.58f), 0f, 0.3f), 0.022f, 8);
        }

        Vector3 lampAt = new Vector3(1.84f, 1.14f, 0.16f);
        k.Cyl(lampAt + new Vector3(0, -0.02f, 0), 0.04f, 0.02f, Palette.DarkIron, -1, 8);
        k.Ball(lampAt + new Vector3(0, 0.03f, 0), 0.035f, lamp);
        k.Cyl(lampAt + new Vector3(0, 0.07f, 0), 0.05f, 0.02f, Palette.DarkIron, 0.03f, 8);
        k.Light(lampAt + new Vector3(0, 0.03f, 0.1f), accent, 1f, 0.8f);
    }

    /// <summary>A heap of fuel by the fire door, a shovel stuck in it, and oil under the engine.</summary>
    private static void SteamEngineFuel(Kit k, Material soot)
    {
        Material fuel = Palette.Paint(new Color(0.13f, 0.11f, 0.09f), 0.1f, 0.7f);
        (float X, float Z, float R)[] lumps = [(0.16f, 1.46f, 0.09f), (0.27f, 1.5f, 0.07f), (0.12f, 1.6f, 0.08f), (0.24f, 1.62f, 0.06f), (0.1f, 1.74f, 0.06f), (0.2f, 1.72f, 0.05f), (0.32f, 1.42f, 0.05f), (0.08f, 1.38f, 0.05f)];
        foreach ((float x, float z, float r) in lumps)
        {
            k.Ball(new Vector3(x, r * 0.35f, z), r, fuel);
        }

        k.Ball(new Vector3(0.17f, 0.1f, 1.54f), 0.06f, fuel);

        // Shovel leaning against the firebox beside the door.
        k.Rod(new Vector3(0.84f, 0.04f, 1.36f), new Vector3(0.84f, 0.5f, 1.29f), 0.016f, Palette.Timber, 5);
        k.Box(new Vector3(0.84f, 0.06f, 1.38f), new Vector3(0.11f, 0.12f, 0.022f), Palette.Steel, Pitch(-0.15f));

        // A spare cog and a bucket of grease by the engine bed.
        k.Cyl(new Vector3(1.1f, 0, 1.5f), 0.06f, 0.1f, Palette.Rust, 0.065f, 10);
        k.Cyl(new Vector3(1.1f, 0.1f, 1.5f), 0.045f, 0.01f, soot, -1, 10);
    }
}
