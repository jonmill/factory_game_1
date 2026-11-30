using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The kerogen generator: an inline four-cylinder engine on a steel skid driving an alternator, with a radiator tower and an exhaust stack.</summary>
    private static ModelDef KerogenGeneratorModel => new("kerogen-generator", 2, 2, 1.95f, KerogenGeneratorBuild, Frames: 16, Fps: 14, Glows: true, Smoke: new Vector3(1.5f, 1.9f, 0.3f), Reach: 1.1f, Puffs: [(new Vector3(0.22f, 1.2f, 0.88f), Emit.Steam)]);

    /// <summary>Galvanised sheet for the silencer, radiator deck and cabinet roof.</summary>
    private static Material KerogenGeneratorGalv => Palette.Weathered(new Color(0.7f, 0.69f, 0.66f), 0.7f, 0.3f, rust: 0.3f, grime: 0.5f, streaks: 0.6f, wear: 0.5f, panel: 0.3f);

    /// <summary>Bright alloy for the radiator fins, fan blades and rockers, kept clean by heat and oil.</summary>
    private static Material KerogenGeneratorAlloy => Palette.Weathered(new Color(0.84f, 0.83f, 0.79f), 0.5f, 0.3f, rust: 0f, grime: 0.3f, streaks: 0.2f, wear: 0.4f);

    private static void KerogenGeneratorBuild(Kit k, Color accent)
    {
        Material grey = Palette.Weathered(new Color(0.52f, 0.53f, 0.5f), 0.35f, 0.45f, rust: 0.25f, grime: 0.55f, streaks: 0.5f, wear: 0.6f, panel: 0.5f);
        Material soot = Palette.Paint(new Color(0.06f, 0.055f, 0.05f), 0f, 1f);
        Material amber = Palette.Paint(Muted(accent), 0.3f, 0.5f);

        KerogenGeneratorSkid(k, soot);
        KerogenGeneratorEngine(k, soot);
        KerogenGeneratorRadiator(k, grey, soot);
        KerogenGeneratorExhaust(k, soot);
        KerogenGeneratorAlternator(k, grey, amber);
        KerogenGeneratorFuel(k, amber, soot);
        KerogenGeneratorControls(k, accent);
    }

    /// <summary>Concrete footings, two steel skid rails, a step plate along the south side and an oil stain.</summary>
    private static void KerogenGeneratorSkid(Kit k, Material soot)
    {
        k.Slab(0.5f, 0.7f, 0.6f, 0.44f, 0.004f, Palette.Paint(new Color(0.07f, 0.06f, 0.05f), 0.4f, 0.25f));
        foreach (float z in new[] { 0.62f, 1.22f })
        {
            foreach (float x in new[] { 0.1f, 0.88f, 1.68f })
            {
                k.Bevel(x, z - 0.07f, 0.22f, 0.14f, 0.06f, 0.03f, Palette.Concrete);
                k.Cyl(new Vector3(x + 0.05f, 0.06f, z), 0.022f, 0.03f, Palette.Steel, -1, 6);
                k.Cyl(new Vector3(x + 0.17f, 0.06f, z), 0.022f, 0.03f, Palette.Steel, -1, 6);
            }

            // I-beam rail: web and two flanges.
            k.Box(new Vector3(1.0f, 0.075f, z), new Vector3(1.84f, 0.025f, 0.1f), Palette.DarkIron);
            k.Box(new Vector3(1.0f, 0.1f, z), new Vector3(1.84f, 0.05f, 0.03f), Palette.DarkIron);
            k.Box(new Vector3(1.0f, 0.13f, z), new Vector3(1.84f, 0.022f, 0.1f), Palette.Steel);
            k.Rivets(new Vector3(0.16f, 0.145f, z + 0.035f), new Vector3(1.84f, 0.145f, z + 0.035f), 10, 0.022f, Palette.Steel);
        }

        // Cross members between the rails.
        foreach (float x in new[] { 0.2f, 1.2f, 1.82f })
        {
            k.Box(new Vector3(x, 0.11f, 0.92f), new Vector3(0.06f, 0.05f, 0.56f), Palette.DarkIron);
        }

        // Chequer step plate on brackets along the south side, worn bright where boots go.
        k.Slab(0.44f, 1.3f, 0.74f, 0.16f, 0.025f, Palette.Iron, 0.14f);
        for (int i = 0; i < 6; i++)
        {
            k.Box(new Vector3(0.5f + (i * 0.125f), 0.168f, 1.38f), new Vector3(0.08f, 0.01f, 0.11f), Palette.Steel);
        }

        foreach (float x in new[] { 0.5f, 1.12f })
        {
            k.Box(new Vector3(x, 0.1f, 1.33f), new Vector3(0.03f, 0.08f, 0.1f), Palette.DarkIron);
        }

        // Oil drips under the sump.
        k.Cyl(new Vector3(0.74f, 0, 1.26f), 0.07f, 0.004f, soot, -1, 10);

        // A grab rail along the step, polished where hands hold it.
        foreach (float x in new[] { 0.48f, 0.8f, 1.12f })
        {
            k.Rod(new Vector3(x, 0.165f, 1.44f), new Vector3(x, 0.5f, 1.44f), 0.014f, Palette.DarkIron, 6);
        }

        k.Rod(new Vector3(0.48f, 0.5f, 1.44f), new Vector3(1.12f, 0.5f, 1.44f), 0.016f, KerogenGeneratorAlloy, 8);
        k.Ball(new Vector3(0.48f, 0.5f, 1.44f), 0.022f, Palette.Steel);
        k.Ball(new Vector3(1.12f, 0.5f, 1.44f), 0.022f, Palette.Steel);
    }

    /// <summary>The oxide-painted engine block, crankcase doors, cylinder head and exposed rocker gear that nods as it runs.</summary>
    private static void KerogenGeneratorEngine(Kit k, Material soot)
    {
        const float x0 = 0.42f, x1 = 1.1f, z0 = 0.68f, z1 = 1.18f;

        // Sump between the rails, block above.
        k.Slab(0.5f, 0.74f, 0.54f, 0.38f, 0.12f, Palette.DarkIron, 0.04f);
        k.Bevel(x0, z0, x1 - x0, z1 - z0, 0.44f, 0.05f, Palette.Oxide, 0.15f);
        k.Slab(x0 - 0.02f, z0 - 0.02f, x1 - x0 + 0.04f, z1 - z0 + 0.04f, 0.03f, Palette.DarkIron, 0.15f);
        k.Slab(x0 - 0.015f, z0 - 0.015f, x1 - x0 + 0.03f, z1 - z0 + 0.03f, 0.025f, Palette.DarkIron, 0.57f);

        // Stiffening ribs and round crankcase doors on the south face, one per cylinder.
        float[] cyls = [0.52f, 0.68f, 0.84f, 1.0f];
        foreach (float x in cyls)
        {
            k.Rod(new Vector3(x, 0.3f, z1), new Vector3(x, 0.3f, z1 + 0.025f), 0.055f, Palette.Oxide, 14);
            k.Ball(new Vector3(x, 0.3f, z1 + 0.03f), 0.022f, Palette.Steel);
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.Tau / 6;
                k.Ball(new Vector3(x + (Mathf.Cos(a) * 0.045f), 0.3f + (Mathf.Sin(a) * 0.045f), z1 + 0.026f), 0.022f * 0.75f, Palette.Steel);
            }

            k.Box(new Vector3(x + 0.08f, 0.38f, z1 + 0.01f), new Vector3(0.025f, 0.38f, 0.03f), Palette.Oxide);
        }

        // Injection pump on the south face with copper injector lines up to each head.
        k.Box(new Vector3(0.62f, 0.47f, z1 + 0.05f), new Vector3(0.36f, 0.09f, 0.08f), Palette.DarkIron);
        k.Rivets(new Vector3(0.47f, 0.52f, z1 + 0.09f), new Vector3(0.77f, 0.52f, z1 + 0.09f), 4, 0.022f, Palette.Steel);
        foreach (float x in cyls)
        {
            float px = 0.5f + ((x - 0.52f) * 0.3f);
            k.Rod(new Vector3(px, 0.52f, z1 + 0.06f), new Vector3(px, 0.66f, z1 + 0.03f), 0.012f, Palette.Copper, 5);
            k.Rod(new Vector3(px, 0.66f, z1 + 0.03f), new Vector3(x, 0.7f, z1 - 0.06f), 0.012f, Palette.Copper, 5);
        }

        // Cylinder head, with a head bolt pair per cylinder.
        k.Bevel(x0 + 0.02f, z0 + 0.04f, x1 - x0 - 0.04f, z1 - z0 - 0.08f, 0.12f, 0.03f, Palette.Iron, 0.595f);
        foreach (float x in cyls)
        {
            k.Cyl(new Vector3(x - 0.06f, 0.715f, 1.08f), 0.024f, 0.025f, Palette.Steel, -1, 6);
            k.Cyl(new Vector3(x - 0.06f, 0.715f, 0.78f), 0.024f, 0.025f, Palette.Steel, -1, 6);
        }

        // Exposed valve gear: a rocker shaft on posts, two rockers per cylinder nodding on the pushrods.
        const float shaftY = 0.85f, shaftZ = 0.92f;
        for (int i = 0; i < 5; i++)
        {
            float x = 0.44f + (i * 0.16f);
            k.Box(new Vector3(x, 0.785f, shaftZ), new Vector3(0.04f, 0.13f, 0.05f), Palette.Iron);
        }

        k.Rod(new Vector3(0.42f, shaftY, shaftZ), new Vector3(1.1f, shaftY, shaftZ), 0.016f, Palette.Steel, 8);
        int[] order = [0, 2, 3, 1];
        for (int c = 0; c < 4; c++)
        {
            for (int v = 0; v < 2; v++)
            {
                float x = cyls[c] + (v == 0 ? -0.035f : 0.035f);
                float lift = Mathf.Max(0f, Mathf.Sin((k.Spin * 2) + (order[c] * Mathf.Pi / 2) + (v * Mathf.Pi)));
                float tilt = lift * 0.45f;
                Kit rocker = k.Group(new Vector3(x, shaftY, shaftZ), Pitch(tilt));
                rocker.Box(new Vector3(0, 0.012f, 0), new Vector3(0.028f, 0.035f, 0.2f), KerogenGeneratorAlloy);
                rocker.Ball(new Vector3(0, 0.012f, 0.1f), 0.022f, Palette.Steel);

                // Pushrod from the camshaft side up to the rocker's south end; valve spring under the north end.
                Vector3 tip = new Vector3(x, shaftY + (Mathf.Sin(tilt) * 0.1f) - 0.01f, shaftZ + (Mathf.Cos(tilt) * 0.1f));
                k.Rod(new Vector3(x, 0.7f, shaftZ + 0.1f), tip, 0.01f, Palette.Steel, 5);
                Vector3 stem = new Vector3(x, shaftY - (Mathf.Sin(tilt) * 0.1f) - 0.02f, shaftZ - 0.1f);
                k.Cyl(new Vector3(x, 0.72f, shaftZ - 0.1f), 0.022f, stem.Y - 0.72f, Palette.Copper, -1, 8);
            }
        }

        // Instrument board on the block's south-west corner: oil pressure and water temperature.
        k.Box(new Vector3(0.46f, 0.5f, z1 + 0.04f), new Vector3(0.022f, 0.12f, 0.022f), Palette.DarkIron);
        k.Box(new Vector3(0.46f, 0.6f, z1 + 0.06f), new Vector3(0.16f, 0.1f, 0.025f), Palette.DarkIron, Pitch(-0.5f));
        foreach (float x in new[] { 0.42f, 0.5f })
        {
            k.Rod(new Vector3(x, 0.61f, z1 + 0.07f), new Vector3(x, 0.625f, z1 + 0.08f), 0.034f, Palette.Steel, 12);
            k.Rod(new Vector3(x, 0.625f, z1 + 0.08f), new Vector3(x, 0.628f, z1 + 0.082f), 0.028f, Palette.Paint(new Color(0.9f, 0.87f, 0.78f), 0, 0.4f), 12);
        }

        // Breather and oil filler on the block's west end.
        k.Cyl(new Vector3(0.48f, 0.6f, 1.12f), 0.03f, 0.12f, Palette.DarkIron, -1, 8);
        k.Cyl(new Vector3(0.48f, 0.72f, 1.12f), 0.04f, 0.025f, Palette.Yellow, -1, 8);

        // Oil streaks down the block below the head.
        k.Box(new Vector3(0.95f, 0.45f, z1 + 0.003f), new Vector3(0.05f, 0.2f, 0.01f), soot);
    }

    /// <summary>The radiator tower at the west end: louvred core, horizontal fan in a shroud, hoses to the engine.</summary>
    private static void KerogenGeneratorRadiator(Kit k, Material grey, Material soot)
    {
        const float rx = 0.04f, rz = 0.58f, rw = 0.36f, rd = 0.66f, top = 1.1f;
        k.Slab(rx, rz, rw, rd, top - 0.15f, grey, 0.15f);

        // Finned radiator cores on the south and west faces: a dark core behind bright vertical fins.
        k.Box(new Vector3(rx + (rw / 2), 0.62f, rz + rd + 0.005f), new Vector3(rw - 0.08f, 0.72f, 0.02f), soot);
        k.Box(new Vector3(rx - 0.005f, 0.62f, rz + (rd / 2)), new Vector3(0.02f, 0.72f, rd - 0.12f), soot);
        for (int i = 0; i < 6; i++)
        {
            k.Box(new Vector3(rx + 0.07f + (i * 0.044f), 0.62f, rz + rd + 0.015f), new Vector3(0.022f, 0.7f, 0.025f), KerogenGeneratorAlloy);
        }

        for (int i = 0; i < 11; i++)
        {
            k.Box(new Vector3(rx - 0.015f, 0.62f, rz + 0.08f + (i * 0.05f)), new Vector3(0.025f, 0.7f, 0.022f), KerogenGeneratorAlloy);
        }

        foreach (float y in new[] { 0.27f, 0.97f })
        {
            k.Box(new Vector3(rx + (rw / 2), y, rz + rd + 0.02f), new Vector3(rw - 0.04f, 0.03f, 0.03f), Palette.DarkIron);
            k.Box(new Vector3(rx - 0.02f, y, rz + (rd / 2)), new Vector3(0.03f, 0.03f, rd - 0.08f), Palette.DarkIron);
        }

        // Corner angles with rivets.
        foreach ((float x, float z) in new[] { (rx, rz + rd), (rx + rw, rz + rd), (rx, rz), (rx + rw, rz) })
        {
            k.Box(new Vector3(x, 0.6f, z), new Vector3(0.04f, 0.96f, 0.04f), Palette.DarkIron);
        }

        k.Rivets(new Vector3(rx + rw + 0.022f, 0.25f, rz + rd), new Vector3(rx + rw + 0.022f, 0.9f, rz + rd), 5, 0.022f, Palette.Steel);

        // Top deck and fan shroud.
        k.Slab(rx - 0.02f, rz - 0.02f, rw + 0.04f, rd + 0.04f, 0.035f, KerogenGeneratorGalv, top);
        Vector3 fan = new Vector3(rx + (rw / 2), top + 0.035f, 0.88f);
        k.Cyl(fan, 0.175f, 0.08f, KerogenGeneratorGalv, -1, 24);
        k.Cyl(fan + new Vector3(0, 0.005f, 0), 0.15f, 0.08f, soot, -1, 24);
        k.BoltCircle(fan + new Vector3(0, 0.08f, 0), 0.163f, 10, Palette.Steel);

        // Fan: four blades round a motor hub, turning twice per loop; a guard cross over it.
        Kit blades = k.Group(fan + new Vector3(0, 0.05f, 0), Yaw(k.Spin * 2));
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            blades.Box(new Vector3(Mathf.Cos(a) * 0.078f, 0, Mathf.Sin(a) * 0.078f), new Vector3(0.12f, 0.012f, 0.055f), KerogenGeneratorAlloy, Yaw(-a) * Roll(0.35f));
        }

        blades.Cyl(new Vector3(0, -0.02f, 0), 0.035f, 0.04f, Palette.DarkIron, -1, 10);
        k.Rod(fan + new Vector3(-0.17f, 0.09f, 0), fan + new Vector3(0.17f, 0.09f, 0), 0.011f, Palette.DarkIron, 4);
        k.Rod(fan + new Vector3(0, 0.09f, -0.17f), fan + new Vector3(0, 0.09f, 0.17f), 0.011f, Palette.DarkIron, 4);

        // Filler cap on the deck's north end, and a hot-water warning plate.
        k.Cyl(new Vector3(rx + 0.1f, top + 0.035f, rz + 0.08f), 0.035f, 0.05f, Palette.Steel, -1, 10);
        k.Box(new Vector3(rx + 0.26f, top + 0.045f, rz + 0.08f), new Vector3(0.1f, 0.02f, 0.06f), Palette.Hazard);

        // Top and bottom hoses to the engine.
        k.Pipe(0.03f, Palette.Rubber, new Vector3(rx + rw, 0.92f, 0.8f), new Vector3(0.46f, 0.92f, 0.8f), new Vector3(0.5f, 0.68f, 0.8f));
        k.Pipe(0.03f, Palette.Rubber, new Vector3(rx + rw, 0.26f, 1.08f), new Vector3(0.44f, 0.26f, 1.08f));
    }

    /// <summary>Exhaust manifold on the north side to a silencer drum, then a tall stack with a fluttering rain cap.</summary>
    private static void KerogenGeneratorExhaust(Kit k, Material soot)
    {
        // Each exhaust port glows dull red and flares as its cylinder fires (firing order 1-3-4-2, twice per loop).
        float[] cyls = [0.52f, 0.68f, 0.84f, 1.0f];
        int[] order = [0, 2, 3, 1];
        for (int c = 0; c < 4; c++)
        {
            float x = cyls[c];
            float fire = Mathf.Max(0f, Mathf.Sin((k.Spin * 2) + (order[c] * Mathf.Pi / 2) + 0.6f));
            Material hot = Palette.Glow(new Color(1f, 0.38f, 0.12f), Mathf.Round((0.7f + (2.6f * fire)) * 10) / 10);
            k.Pipe(0.03f, Palette.Rust, new Vector3(x, 0.66f, 0.7f), new Vector3(x, 0.66f, 0.56f));
            k.Rod(new Vector3(x, 0.66f, 0.66f), new Vector3(x, 0.66f, 0.6f), 0.034f, hot, 12);
        }

        k.Rod(new Vector3(0.48f, 0.66f, 0.56f), new Vector3(1.06f, 0.66f, 0.56f), 0.045f, Palette.Rust, 12);
        k.Ball(new Vector3(0.48f, 0.66f, 0.56f), 0.046f, Palette.Rust);
        k.Pipe(0.045f, Palette.Rust, new Vector3(1.06f, 0.66f, 0.56f), new Vector3(1.2f, 0.66f, 0.56f), new Vector3(1.2f, 0.52f, 0.36f));

        // Silencer drum on saddles along the north edge.
        Vector3 s0 = new Vector3(0.5f, 0.42f, 0.28f), s1 = new Vector3(1.28f, 0.42f, 0.28f);
        Material galv = KerogenGeneratorGalv;
        k.Rod(s0, s1, 0.15f, galv, 20);
        k.Ball(s0, 0.15f, galv, false);
        k.Ball(s1, 0.15f, galv, false);
        foreach (float x in new[] { 0.62f, 1.16f })
        {
            k.Rod(new Vector3(x - 0.02f, 0.42f, 0.28f), new Vector3(x + 0.02f, 0.42f, 0.28f), 0.162f, Palette.Steel, 20);
            k.Box(new Vector3(x, 0.14f, 0.28f), new Vector3(0.06f, 0.28f, 0.22f), Palette.DarkIron);
            k.Slab(x - 0.07f, 0.16f, 0.14f, 0.24f, 0.03f, Palette.Concrete);
        }

        k.Rivets(new Vector3(0.7f, 0.58f, 0.3f), new Vector3(1.1f, 0.58f, 0.3f), 5, 0.022f, Palette.Steel);

        // The stack: banded, sooty top, guyed to the skid, with a hinged rain cap bouncing on the exhaust.
        Vector3 b = new Vector3(1.5f, 0.3f, 0.3f);
        k.Pipe(0.06f, Palette.DarkIron, s1 + new Vector3(0.1f, 0, 0), new Vector3(1.5f, 0.42f, 0.28f));
        k.Cyl(new Vector3(1.5f, 0.2f, 0.3f), 0.08f, 0.22f, Palette.Iron, -1, 14);
        k.Slab(1.4f, 0.2f, 0.2f, 0.2f, 0.2f, Palette.Concrete);
        k.Cyl(b, 0.065f, 1.5f, Palette.DarkIron, 0.06f, 14);
        foreach (float y in new[] { 0.62f, 1.05f, 1.48f })
        {
            k.Cyl(new Vector3(b.X, y, b.Z), 0.078f, 0.04f, Palette.Iron, -1, 14);
        }

        k.Cyl(new Vector3(b.X, 1.62f, b.Z), 0.064f, 0.18f, soot, -1, 14);
        k.Cyl(new Vector3(b.X, 1.78f, b.Z), 0.075f, 0.03f, Palette.Iron, -1, 14);
        float flap = 0.12f + (0.38f * Mathf.Abs(Mathf.Sin(k.Spin * 4)));
        Kit cap = k.Group(new Vector3(b.X + 0.07f, 1.81f, b.Z), Roll(flap));
        cap.Cyl(new Vector3(-0.07f, 0, 0), 0.08f, 0.02f, Palette.Steel, -1, 14);
        cap.Ball(new Vector3(-0.07f, 0.022f, 0), 0.022f, Palette.DarkIron);
        k.Box(new Vector3(b.X + 0.075f, 1.79f, b.Z), new Vector3(0.03f, 0.05f, 0.04f), Palette.DarkIron);

        Vector3 collar = new Vector3(b.X, 1.46f, b.Z);
        k.Rod(collar, new Vector3(1.94f, 0.06f, 0.06f), 0.01f, Palette.DarkIron, 4);
        k.Rod(collar, new Vector3(1.94f, 0.06f, 0.7f), 0.01f, Palette.DarkIron, 4);
        k.Cyl(new Vector3(1.94f, 0, 0.06f), 0.03f, 0.06f, Palette.Concrete, -1, 6);
        k.Cyl(new Vector3(1.94f, 0, 0.7f), 0.03f, 0.06f, Palette.Concrete, -1, 6);
        k.Light(new Vector3(0.61f, 0.75f, 0.6f), new Color(1f, 0.45f, 0.2f), 0.6f, 0.5f);
    }

    /// <summary>Flywheel under a hazard guard, then the finned alternator with its amber terminal box.</summary>
    private static void KerogenGeneratorAlternator(Kit k, Material grey, Material amber)
    {
        const float cy = 0.44f, cz = 0.92f;

        // Flywheel with a painted rim so its turn reads; once per loop.
        Kit fly = k.Group(new Vector3(1.18f, cy, cz), Pitch(k.Spin));
        fly.Ring(Vector3.Zero, 0.2f, 0.27f, Palette.DarkIron, Roll(Mathf.Pi / 2));
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Tau / 8;
            fly.Box(new Vector3(0, Mathf.Cos(a) * 0.27f, Mathf.Sin(a) * 0.27f), new Vector3(0.05f, 0.03f, 0.06f), i % 2 == 0 ? Palette.Yellow : Palette.Steel, Pitch(-a));
        }

        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            fly.Rod(Vector3.Zero, new Vector3(0, Mathf.Cos(a) * 0.22f, Mathf.Sin(a) * 0.22f), 0.03f, Palette.Iron, 6);
        }

        fly.Rod(new Vector3(-0.04f, 0, 0), new Vector3(0.04f, 0, 0), 0.06f, Palette.Steel, 12);

        // Hazard guard: a striped hood over the top half of the wheel on two stays.
        for (int i = 0; i <= 6; i++)
        {
            float a = Mathf.Pi * (0.1f + (i * 0.8f / 6));
            Vector3 p = new Vector3(1.18f, cy + (Mathf.Sin(a) * 0.32f), cz + (Mathf.Cos(a) * 0.32f));
            k.Box(p, new Vector3(0.14f, 0.025f, 0.12f), i % 2 == 0 ? Palette.Hazard : Palette.Yellow, Pitch(-(a - (Mathf.Pi / 2))));
        }

        foreach (float z in new[] { cz - 0.3f, cz + 0.3f })
        {
            k.Box(new Vector3(1.18f, 0.28f, z), new Vector3(0.04f, 0.3f, 0.04f), Palette.DarkIron);
        }

        // Alternator body: a grey drum with cooling ribs and copper end bands, on a cradle over the rails.
        Vector3 a0 = new Vector3(1.3f, cy, cz), a1 = new Vector3(1.82f, cy, cz);
        k.Slab(1.32f, 0.66f, 0.46f, 0.52f, 0.06f, Palette.DarkIron, 0.14f);
        k.Rod(a0, a1, 0.24f, grey, 24);
        for (int i = 0; i < 12; i++)
        {
            float a = i * Mathf.Tau / 12;
            Vector3 off = new Vector3(0, Mathf.Sin(a) * 0.245f, Mathf.Cos(a) * 0.245f);
            k.Rod(a0 + off + new Vector3(0.08f, 0, 0), a1 + off - new Vector3(0.08f, 0, 0), 0.016f, grey, 4);
        }

        foreach (float x in new[] { 1.34f, 1.78f })
        {
            k.Rod(new Vector3(x - 0.025f, cy, cz), new Vector3(x + 0.025f, cy, cz), 0.255f, Palette.Copper, 24);
        }

        k.Rod(a1, a1 + new Vector3(0.06f, 0, 0), 0.18f, Palette.DarkIron, 20);
        k.Vent(new Vector3(1.89f, cy, cz), 0.18f, 0.14f, Vector3.Right, Palette.Iron);
        k.Rod(a0 - new Vector3(0.08f, 0, 0), a0, 0.09f, Palette.DarkIron, 14);
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.Tau / 6;
            k.Ball(new Vector3(1.24f, cy + (Mathf.Sin(a) * 0.07f), cz + (Mathf.Cos(a) * 0.07f)), 0.022f, Palette.Steel);
        }

        // Nameplate and the terminal box on top, in the building's colour, its cable down to the cabinet.
        k.Box(new Vector3(1.56f, cy + 0.05f, cz + 0.25f), new Vector3(0.16f, 0.07f, 0.015f), Palette.Steel, Pitch(-0.2f));
        k.Box(new Vector3(1.56f, cy + 0.27f, cz - 0.02f), new Vector3(0.18f, 0.1f, 0.14f), amber);
        k.Box(new Vector3(1.56f, cy + 0.325f, cz - 0.02f), new Vector3(0.2f, 0.02f, 0.16f), Palette.DarkIron);
        k.Rivets(new Vector3(1.49f, cy + 0.34f, cz - 0.02f), new Vector3(1.63f, cy + 0.34f, cz - 0.02f), 3, 0.022f, Palette.Steel);
        k.Cable(new Vector3(1.64f, cy + 0.26f, cz + 0.04f), new Vector3(1.7f, 0.62f, 1.5f), 0.1f, Palette.Rubber);
        k.Cable(new Vector3(1.64f, cy + 0.24f, cz - 0.06f), new Vector3(1.78f, 0.62f, 1.5f), 0.12f, Palette.Rubber);
    }

    /// <summary>The kerogen day tank on a stand south-west of the engine, its filler, sight glass and the fuel line to the pump.</summary>
    private static void KerogenGeneratorFuel(Kit k, Material amber, Material soot)
    {
        Material tankPaint = Palette.Weathered(new Color(0.44f, 0.46f, 0.38f), 0.3f, 0.45f, rust: 0.35f, grime: 0.6f, streaks: 0.6f, wear: 0.65f, panel: 0.4f);
        Vector3 t0 = new Vector3(0.16f, 0.46f, 1.66f), t1 = new Vector3(0.84f, 0.46f, 1.66f);
        foreach (float x in new[] { 0.26f, 0.74f })
        {
            k.Rod(new Vector3(x, 0, 1.56f), new Vector3(x, 0.34f, 1.6f), 0.022f, Palette.DarkIron, 6);
            k.Rod(new Vector3(x, 0, 1.78f), new Vector3(x, 0.34f, 1.72f), 0.022f, Palette.DarkIron, 6);
            k.Box(new Vector3(x, 0.33f, 1.66f), new Vector3(0.06f, 0.04f, 0.26f), Palette.DarkIron);
            k.Cyl(new Vector3(x, 0, 1.56f), 0.035f, 0.025f, Palette.Concrete, -1, 6);
            k.Cyl(new Vector3(x, 0, 1.78f), 0.035f, 0.025f, Palette.Concrete, -1, 6);
        }

        k.Rod(t0, t1, 0.15f, tankPaint, 20);
        k.Ball(t0, 0.15f, tankPaint);
        k.Ball(t1, 0.15f, tankPaint);
        foreach (float x in new[] { 0.26f, 0.74f })
        {
            k.Rod(new Vector3(x - 0.02f, 0.46f, 1.66f), new Vector3(x + 0.02f, 0.46f, 1.66f), 0.16f, Palette.Iron, 20);
        }

        // A painted fuel band and a hazard plate on the visible face.
        k.Rod(new Vector3(0.44f, 0.46f, 1.66f), new Vector3(0.56f, 0.46f, 1.66f), 0.153f, amber, 20);
        k.Box(new Vector3(0.38f, 0.46f, 1.815f), new Vector3(0.08f, 0.06f, 0.01f), Palette.Hazard);
        k.Rivets(new Vector3(0.3f, 0.6f, 1.72f), new Vector3(0.7f, 0.6f, 1.72f), 5, 0.022f, Palette.Steel);

        // Filler neck with a hinged cap, a breather, and a sight glass at the east end.
        k.Cyl(new Vector3(0.62f, 0.58f, 1.66f), 0.04f, 0.08f, Palette.DarkIron, -1, 10);
        k.Cyl(new Vector3(0.62f, 0.66f, 1.66f), 0.05f, 0.025f, Palette.Steel, -1, 10);
        k.Pipe(0.014f, Palette.DarkIron, new Vector3(0.3f, 0.6f, 1.66f), new Vector3(0.3f, 0.72f, 1.66f), new Vector3(0.36f, 0.72f, 1.66f));
        k.Rod(new Vector3(0.88f, 0.36f, 1.7f), new Vector3(0.88f, 0.56f, 1.7f), 0.022f, Palette.ClearGlass, 8);
        k.Box(new Vector3(0.88f, 0.36f, 1.7f), new Vector3(0.05f, 0.03f, 0.05f), Palette.Copper);
        k.Box(new Vector3(0.88f, 0.56f, 1.7f), new Vector3(0.05f, 0.03f, 0.05f), Palette.Copper);

        // Fuel line from the tank's foot to the injection pump, with a shut-off valve and a filter bowl.
        k.Pipe(0.018f, amber, new Vector3(0.5f, 0.31f, 1.66f), new Vector3(0.5f, 0.22f, 1.5f), new Vector3(0.5f, 0.22f, 1.32f), new Vector3(0.5f, 0.44f, 1.25f));
        k.Valve(new Vector3(0.5f, 0.22f, 1.44f), Palette.Oxide);
        k.Cyl(new Vector3(0.58f, 0.17f, 1.32f), 0.03f, 0.08f, Palette.Glass, -1, 10);

        // Drips and a jerrycan by the tank.
        k.Cyl(new Vector3(0.5f, 0, 1.68f), 0.06f, 0.004f, soot, -1, 10);
        k.Cyl(new Vector3(0.57f, 0, 1.62f), 0.035f, 0.004f, soot, -1, 8);
        k.Box(new Vector3(0.1f, 0.12f, 1.9f), new Vector3(0.12f, 0.24f, 0.07f), Palette.Oxide, Yaw(0.3f));
        k.Box(new Vector3(0.1f, 0.255f, 1.9f), new Vector3(0.07f, 0.03f, 0.022f), Palette.DarkIron, Yaw(0.3f));
    }

    /// <summary>The control cabinet south-east: gauges, a breaker handle, a conduit out, and an amber running lamp on a mast.</summary>
    private static void KerogenGeneratorControls(Kit k, Color accent)
    {
        const float cx = 1.42f, cz = 1.46f, cw = 0.42f, cd = 0.24f, ch = 0.58f;
        k.Slab(cx - 0.03f, cz - 0.03f, cw + 0.06f, cd + 0.06f, 0.05f, Palette.Concrete);
        Material cab = Palette.Weathered(new Color(0.56f, 0.57f, 0.53f), 0.3f, 0.45f, rust: 0.2f, grime: 0.5f, streaks: 0.5f, wear: 0.6f, panel: 0.5f);
        k.Bevel(cx, cz, cw, cd, ch, 0.03f, cab, 0.05f);
        k.Slab(cx - 0.02f, cz - 0.04f, cw + 0.04f, cd + 0.06f, 0.03f, KerogenGeneratorGalv, ch + 0.05f);

        // Door with hinges, a dark meter window, two gauges and a breaker handle.
        float fz = cz + cd;
        k.Box(new Vector3(cx + (cw / 2), 0.34f, fz + 0.008f), new Vector3(cw - 0.06f, 0.48f, 0.015f), cab);
        foreach (float y in new[] { 0.18f, 0.5f })
        {
            k.Box(new Vector3(cx + 0.03f, y, fz + 0.02f), new Vector3(0.022f, 0.06f, 0.022f), Palette.Steel);
        }

        k.Box(new Vector3(cx + 0.14f, 0.48f, fz + 0.02f), new Vector3(0.14f, 0.08f, 0.012f), Palette.Glass);
        k.Box(new Vector3(cx + 0.12f + (0.04f * (1 + Mathf.Sin(k.Spin * 2))), 0.48f, fz + 0.028f), new Vector3(0.022f, 0.05f, 0.006f), Palette.Glow(accent, 1.6f));
        foreach (float x in new[] { cx + 0.29f, cx + 0.36f })
        {
            Basis face = Pitch(0f);
            k.Rod(new Vector3(x, 0.48f, fz + 0.015f), new Vector3(x, 0.48f, fz + 0.03f), 0.03f, Palette.DarkIron, 12);
            k.Rod(new Vector3(x, 0.48f, fz + 0.03f), new Vector3(x, 0.48f, fz + 0.034f), 0.028f, Palette.Paint(new Color(0.9f, 0.87f, 0.78f), 0, 0.4f), 12);
            k.Box(new Vector3(x, 0.49f, fz + 0.038f), new Vector3(0.006f, 0.022f, 0.004f), Palette.Rubber, face);
        }

        k.Box(new Vector3(cx + 0.3f, 0.28f, fz + 0.03f), new Vector3(0.05f, 0.1f, 0.03f), Palette.DarkIron);
        k.Box(new Vector3(cx + 0.3f, 0.3f, fz + 0.06f), new Vector3(0.022f, 0.08f, 0.03f), Palette.Yellow, Pitch(0.4f));
        k.Box(new Vector3(cx + 0.14f, 0.24f, fz + 0.018f), new Vector3(0.12f, 0.05f, 0.01f), Palette.Hazard);
        k.Rivets(new Vector3(cx + 0.06f, 0.6f, fz + 0.005f), new Vector3(cx + cw - 0.06f, 0.6f, fz + 0.005f), 4, 0.022f, Palette.Steel);

        // Roof fittings: a louvred vent hood, a cable gland and a lifting eye.
        k.Slab(cx + 0.04f, cz + 0.04f, 0.16f, 0.12f, 0.05f, Palette.DarkIron, ch + 0.08f);
        k.Vent(new Vector3(cx + 0.12f, ch + 0.105f, cz + 0.165f), 0.13f, 0.04f, Vector3.Back, Palette.Iron);
        k.Cyl(new Vector3(cx + 0.26f, ch + 0.08f, cz + 0.06f), 0.03f, 0.04f, Palette.Rubber, -1, 8);
        k.Ring(new Vector3(cx + 0.24f, ch + 0.1f, cz + 0.18f), 0.015f, 0.024f, Palette.Steel, Pitch(Mathf.Pi / 2));

        // Power out: a conduit leaving the cabinet's east side down to the ground.
        k.Pipe(0.03f, Palette.DarkIron, new Vector3(cx + cw, 0.4f, cz + 0.1f), new Vector3(1.94f, 0.4f, cz + 0.1f), new Vector3(1.94f, 0.02f, cz + 0.1f));

        // Lamp mast on the cabinet roof: caged amber lamp, blinking on a 5-frame beat.
        Vector3 lampAt = new Vector3(cx + 0.34f, ch + 0.32f, cz + 0.08f);
        k.Rod(new Vector3(lampAt.X, ch + 0.08f, lampAt.Z), lampAt - new Vector3(0, 0.03f, 0), 0.016f, Palette.DarkIron, 6);
        bool on = ((int)(k.Phase * 16) % 8) < 5;
        k.Cyl(lampAt - new Vector3(0, 0.03f, 0), 0.04f, 0.02f, Palette.DarkIron, -1, 8);
        k.Ball(lampAt + new Vector3(0, 0.02f, 0), 0.035f, Palette.Glow(accent, on ? 3.2f : 0.8f));
        k.Cyl(lampAt + new Vector3(0, 0.06f, 0), 0.048f, 0.02f, Palette.DarkIron, 0.03f, 8);
        k.Light(lampAt + new Vector3(0, 0.02f, 0.12f), accent, 0.9f, on ? 0.9f : 0.3f);

        // An oil drum beside the cabinet.
        k.Cyl(new Vector3(1.9f, 0, 1.86f), 0.09f, 0.26f, Palette.Oxide, -1, 14);
        k.Cyl(new Vector3(1.9f, 0.08f, 1.86f), 0.095f, 0.02f, Palette.DarkIron, -1, 14);
        k.Cyl(new Vector3(1.9f, 0.18f, 1.86f), 0.095f, 0.02f, Palette.DarkIron, -1, 14);
        k.Cyl(new Vector3(1.87f, 0.26f, 1.84f), 0.022f, 0.012f, Palette.Steel, -1, 6);
    }
}
