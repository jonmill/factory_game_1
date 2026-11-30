using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Burner Smelter: a hand-built brick shaft furnace with a bellows, an iron flue and a casting tray.</summary>
    private static ModelDef BurnerSmelterModel => new("burner-smelter", 2, 2, 2.35f, BurnerSmelterBuild, Frames: 16, Fps: 12, Glows: true, Smoke: new Vector3(0.3f, 2.22f, 0.3f), Flicker: true, Reach: 1.6f, Puffs: [(new Vector3(0.78f, 1.62f, 0.84f), Emit.Sparks)]);

    private static void BurnerSmelterBuild(Kit k, Color accent)
    {
        Material soot = Palette.Weathered(new Color(0.09f, 0.075f, 0.065f), 0.1f, 0.95f, rust: 0.1f, grime: 0.6f, streaks: 0.5f, wear: 0.1f);
        Material hole = Palette.Paint(new Color(0.04f, 0.03f, 0.025f), 0, 1);

        BurnerSmelterFirebox(k, soot, hole);
        BurnerSmelterShaft(k, hole);
        BurnerSmelterFlue(k);
        BurnerSmelterBlower(k);
        BurnerSmelterCasting(k);
        BurnerSmelterYard(k);
        _ = accent;
    }

    /// <summary>The square brick firebox on timber sleepers, with its fire door and a lander-hull patch on the camera face.</summary>
    private static void BurnerSmelterFirebox(Kit k, Material soot, Material hole)
    {
        // Timber sleepers under the furnace, iron straps and spikes.
        foreach (float z in new[] { 0.24f, 1.28f })
        {
            k.Slab(0.1f, z, 1.4f, 0.2f, 0.07f, Palette.Timber);
            foreach (float x in new[] { 0.16f, 1.44f })
            {
                k.Cyl(new Vector3(x, 0.07f, z + 0.1f), 0.028f, 0.02f, Palette.Steel, -1, 6);
            }
        }

        // The brick box, capped with an iron band and held at the corners by riveted angle iron.
        k.Bevel(0.18f, 0.2f, 1.2f, 1.3f, 0.55f, 0.1f, Palette.Brick, 0.07f);
        k.Bevel(0.15f, 0.17f, 1.26f, 1.36f, 0.06f, 0.11f, Palette.Iron, 0.5f);
        k.Bevel(0.15f, 0.17f, 1.26f, 1.36f, 0.05f, 0.11f, Palette.Iron, 0.2f);
        foreach ((float x, float z) in new[] { (0.19f, 0.21f), (1.37f, 0.21f), (0.19f, 1.49f), (1.37f, 1.49f) })
        {
            k.Box(new Vector3(x, 0.38f, z), new Vector3(0.07f, 0.58f, 0.07f), Palette.DarkIron);
        }

        k.Rivets(new Vector3(0.3f, 0.63f, 1.535f), new Vector3(1.28f, 0.63f, 1.535f), 8, 0.022f, Palette.Steel);

        // The fire door: an iron frame and lintel, a dark mouth, a glowing grate, and the door swung open on its hinges.
        float dx = 0.62f, fz = 1.5f;
        k.Box(new Vector3(dx, 0.34f, fz + 0.02f), new Vector3(0.46f, 0.34f, 0.05f), Palette.DarkIron);
        k.Box(new Vector3(dx, 0.33f, fz + 0.04f), new Vector3(0.34f, 0.24f, 0.03f), hole);
        k.Box(new Vector3(dx, 0.27f, fz + 0.045f), new Vector3(0.3f, 0.1f, 0.03f), Palette.Fire(3f));
        k.Box(new Vector3(dx, 0.35f, fz + 0.04f), new Vector3(0.22f, 0.06f, 0.03f), Palette.Glow(new Color(1f, 0.5f, 0.12f), 2.2f));
        for (int i = 0; i < 5; i++)
        {
            float x = dx - 0.14f + (i * 0.07f);
            k.Rod(new Vector3(x, 0.22f, fz + 0.065f), new Vector3(x, 0.44f, fz + 0.065f), 0.012f, Palette.DarkIron, 5);
        }

        k.Box(new Vector3(dx, 0.53f, fz + 0.03f), new Vector3(0.56f, 0.05f, 0.07f), Palette.Iron);
        k.Box(new Vector3(dx + 0.02f, 0.6f, fz + 0.012f), new Vector3(0.4f, 0.06f, 0.02f), soot);
        Vector3 hinge = new Vector3(dx - 0.23f, 0.34f, fz + 0.06f);
        Kit door = k.Group(hinge, Yaw(1.15f));
        door.Box(new Vector3(-0.15f, 0, 0.015f), new Vector3(0.3f, 0.24f, 0.03f), Palette.Iron);
        door.Rivets(new Vector3(-0.26f, 0.09f, 0.035f), new Vector3(-0.04f, 0.09f, 0.035f), 3, 0.022f, Palette.Steel);
        door.Box(new Vector3(-0.25f, -0.02f, 0.05f), new Vector3(0.03f, 0.08f, 0.04f), Palette.Steel);
        k.Cyl(hinge + new Vector3(0, -0.12f, 0), 0.022f, 0.24f, Palette.Steel, -1, 6);

        // A scavenged lander hull plate bolted over cracked brick, beside the door.
        k.Box(new Vector3(1.13f, 0.38f, fz + 0.025f), new Vector3(0.32f, 0.3f, 0.03f), Palette.Hull, Roll(0.06f));
        k.Rivets(new Vector3(1.0f, 0.5f, fz + 0.045f), new Vector3(1.26f, 0.52f, fz + 0.045f), 4, 0.022f, Palette.DarkIron);
        k.Rivets(new Vector3(1.0f, 0.25f, fz + 0.045f), new Vector3(1.26f, 0.27f, fz + 0.045f), 4, 0.022f, Palette.DarkIron);
        k.Light(new Vector3(dx, 0.32f, 1.85f), _fire, 1.3f, 1.3f);
    }

    /// <summary>The tapering octagonal brick shaft, hooped with iron, with ore charged into its glowing mouth.</summary>
    private static void BurnerSmelterShaft(Kit k, Material hole)
    {
        Vector3 c = new Vector3(0.78f, 0.66f, 0.84f);
        const float tall = 0.86f, r0 = 0.5f, r1 = 0.37f;
        k.Cyl(c, r0, tall, Palette.Brick, r1, 8);
        foreach (float f in new[] { 0.12f, 0.48f, 0.82f })
        {
            float r = Mathf.Lerp(r0, r1, f) + 0.025f;
            k.Cyl(c + new Vector3(0, (tall * f) - 0.03f, 0), r, 0.06f, Palette.DarkIron, r - 0.005f, 8);
            for (int i = 0; i < 8; i++)
            {
                float a = (i + 0.5f) * Mathf.Tau / 8;
                if (Mathf.Sin(a) > -0.3f)
                {
                    k.Ball(c + new Vector3(Mathf.Cos(a) * r * 0.93f, tall * f, Mathf.Sin(a) * r * 0.93f), 0.022f, Palette.Steel);
                }
            }
        }

        // The mouth: an iron collar, a dark throat and the burning charge, flames licking up.
        Vector3 top = c + new Vector3(0, tall, 0);
        k.Cyl(top, r1 + 0.03f, 0.07f, Palette.DarkIron, r1 + 0.01f, 8);
        k.Cyl(top + new Vector3(0, 0.07f, 0), r1 - 0.03f, 0.005f, hole, -1, 8);
        k.Cyl(top + new Vector3(0, 0.07f, 0), r1 + 0.01f, 0.03f, BurnerSmelterClay, r1 - 0.02f, 8);
        Embers(k, top + new Vector3(0, 0.085f, 0), 0.25f);
        for (int i = 0; i < 5; i++)
        {
            float a = (i * 1.25f) + 0.3f;
            float lick = 0.13f + (0.08f * Mathf.Sin((k.Spin * (i % 2 == 0 ? 2 : 3)) + (i * 1.9f)));
            Flame(k, top + new Vector3(Mathf.Cos(a) * 0.13f, 0.1f, Mathf.Sin(a) * 0.12f), 0.055f, lick);
        }

        // Unmelted ore lumps on the rim.
        k.Box(top + new Vector3(-0.27f, 0.12f, 0.1f), new Vector3(0.07f, 0.05f, 0.06f), Palette.Rust, Yaw(0.6f));
        k.Box(top + new Vector3(0.24f, 0.12f, -0.18f), new Vector3(0.06f, 0.05f, 0.07f), Palette.Rust, Yaw(-0.3f));
        k.Light(top + new Vector3(0, 0.45f, 0), _fire, 1.5f, 0.85f);
    }

    /// <summary>The riveted iron flue: an elbow out of the shaft's back into a stack at the north-west corner.</summary>
    private static void BurnerSmelterFlue(Kit k)
    {
        Vector3 foot = new Vector3(0.3f, 0, 0.3f);
        k.Cyl(foot, 0.16f, 0.12f, Palette.Brick, 0.14f, 8);
        k.Cyl(foot + new Vector3(0, 0.12f, 0), 0.115f, 2.0f, Palette.Iron, 0.1f, 14);
        foreach (float y in new[] { 0.5f, 1.0f, 1.5f, 1.95f })
        {
            k.Cyl(foot + new Vector3(0, y, 0), 0.13f - (y * 0.012f), 0.045f, Palette.DarkIron, -1, 14);
        }

        k.Pipe(0.075f, Palette.DarkIron, new Vector3(0.66f, 1.25f, 0.56f), new Vector3(0.3f, 1.3f, 0.3f));
        k.Cyl(foot + new Vector3(0, 2.12f, 0), 0.125f, 0.03f, Palette.DarkIron, -1, 14);

        // A rain hat on three legs, and a guy wire to a stake.
        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.Tau / 3;
            k.Rod(foot + new Vector3(Mathf.Cos(a) * 0.09f, 2.13f, Mathf.Sin(a) * 0.09f), foot + new Vector3(Mathf.Cos(a) * 0.09f, 2.23f, Mathf.Sin(a) * 0.09f), 0.012f, Palette.DarkIron, 4);
        }

        k.Cyl(foot + new Vector3(0, 2.22f, 0), 0.17f, 0.06f, Palette.DarkIron, 0.03f, 12);
        k.Rod(foot + new Vector3(0, 1.6f, 0), new Vector3(0.06f, 0.02f, 0.06f), 0.01f, Palette.Steel, 4);
        k.Cyl(new Vector3(0.06f, 0, 0.06f), 0.025f, 0.06f, Palette.Timber, -1, 6);
    }

    /// <summary>Heat-bleached fire clay round the furnace mouth.</summary>
    private static Material BurnerSmelterClay => Palette.Weathered(new Color(0.66f, 0.6f, 0.52f), 0f, 0.9f, rust: 0.05f, grime: 0.35f, streaks: 0.3f, wear: 0.3f, wearColor: new Color(0.8f, 0.76f, 0.7f));

    /// <summary>
    /// The blower on the east side: a lander's ventilation fan in its bone hull drum, scavenged and set on a
    /// timber cradle, turned through a crank wheel facing the camera, blowing air into the firebox by a duct.
    /// </summary>
    private static void BurnerSmelterBlower(Kit k)
    {
        const float bx = 1.7f, by = 0.36f, z0 = 0.5f, z1 = 0.98f, br = 0.2f;

        // Timber cradle: two saddles on a sill.
        k.Slab(1.48f, 0.46f, 0.44f, 0.08f, 0.05f, Palette.Timber);
        k.Slab(1.48f, 0.98f, 0.44f, 0.08f, 0.05f, Palette.Timber);
        foreach (float z in new[] { 0.55f, 0.95f })
        {
            k.Slab(bx - 0.17f, z - 0.04f, 0.34f, 0.08f, 0.16f, Palette.Timber, 0.05f);
        }

        // The drum, with bolted end rings and a riveted seam.
        k.Rod(new Vector3(bx, by, z0), new Vector3(bx, by, z1), br, Palette.Hull, 20);
        foreach (float z in new[] { z0, z1 - 0.03f })
        {
            k.Rod(new Vector3(bx, by, z), new Vector3(bx, by, z + 0.03f), br + 0.02f, Palette.DarkIron, 20);
            for (int i = 0; i < 8; i++)
            {
                float a = (i + 0.5f) * Mathf.Tau / 8;
                if (Mathf.Sin(a) > -0.2f)
                {
                    k.Ball(new Vector3(bx + (Mathf.Cos(a) * (br + 0.02f)), by + (Mathf.Sin(a) * (br + 0.02f)), z + (z == z0 ? 0 : 0.03f)), 0.022f, Palette.Steel);
                }
            }
        }

        k.Rivets(new Vector3(bx, by + br + 0.005f, z0 + 0.08f), new Vector3(bx, by + br + 0.005f, z1 - 0.08f), 5, 0.022f, Palette.DarkIron);
        k.Box(new Vector3(bx + 0.06f, by + br - 0.02f, (z0 + z1) / 2), new Vector3(0.12f, 0.02f, 0.18f), Palette.Paint(new Color(0.6f, 0.22f, 0.1f), 0.1f, 0.6f), Roll(-0.3f));

        // An intake grille on top and the duct into the firebox's east wall.
        k.Cyl(new Vector3(bx - 0.02f, by + br - 0.03f, 0.64f), 0.08f, 0.08f, Palette.DarkIron, 0.07f, 12);
        for (int i = -1; i <= 1; i++)
        {
            k.Rod(new Vector3(bx - 0.09f, by + br + 0.055f, 0.64f + (i * 0.04f)), new Vector3(bx + 0.05f, by + br + 0.055f, 0.64f + (i * 0.04f)), 0.011f, Palette.Steel, 4);
        }

        k.Pipe(0.06f, Palette.Iron, new Vector3(bx - br + 0.02f, by - 0.04f, 0.78f), new Vector3(1.38f, by - 0.04f, 0.78f));

        // The crank wheel on the camera end turns once a loop: six spokes, a rim and a handle.
        Vector3 hub = new Vector3(bx, by, z1 + 0.06f);
        k.Rod(new Vector3(bx, by, z1), hub + new Vector3(0, 0, 0.02f), 0.03f, Palette.Steel, 8);
        Kit wheel = k.Group(hub, Roll(-k.Spin));
        wheel.Ring(Vector3.Zero, 0.2f, 0.25f, Palette.DarkIron, Pitch(Mathf.Pi / 2));
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.Tau / 6;
            wheel.Rod(Vector3.Zero, new Vector3(Mathf.Cos(a) * 0.21f, Mathf.Sin(a) * 0.21f, 0), 0.018f, Palette.Iron, 6);
        }

        wheel.Ball(Vector3.Zero, 0.045f, Palette.Steel);
        wheel.Rod(new Vector3(0.2f, 0, 0), new Vector3(0.2f, 0, 0.12f), 0.022f, Palette.Timber, 6);
    }

    /// <summary>The tapping spout on the south-east and the casting tray of ingot moulds it pours into.</summary>
    private static void BurnerSmelterCasting(Kit k)
    {
        // Spout: an iron trough sloping out of the firebox's south-east corner, a thread of metal running in it.
        Vector3 from = new Vector3(1.32f, 0.3f, 1.42f), to = new Vector3(1.6f, 0.22f, 1.62f);
        Vector3 mid = (from + to) / 2;
        Basis along = Basis.LookingAt(to - from, Vector3.Up);
        k.Box(mid, new Vector3(0.1f, 0.05f, from.DistanceTo(to) + 0.04f), Palette.DarkIron, along);
        k.Box(mid + new Vector3(0, 0.03f, 0), new Vector3(0.05f, 0.02f, from.DistanceTo(to)), Palette.Glow(new Color(1f, 0.55f, 0.15f), 3f), along);

        // The tray: a cast-iron bed on stubby feet with 2 x 3 moulds.
        const float tx = 1.44f, tz = 1.6f, tw = 0.5f, td = 0.34f, ty = 0.05f;
        foreach ((float x, float z) in new[] { (tx + 0.05f, tz + 0.04f), (tx + tw - 0.05f, tz + 0.04f), (tx + 0.05f, tz + td - 0.04f), (tx + tw - 0.05f, tz + td - 0.04f) })
        {
            k.Cyl(new Vector3(x, 0, z), 0.03f, ty, Palette.DarkIron, -1, 6);
        }

        k.Slab(tx, tz, tw, td, 0.07f, Palette.DarkIron, ty);
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                float x = tx + 0.1f + (i * 0.15f), z = tz + 0.1f + (j * 0.14f);
                bool hot = (i + j) % 2 == 0 || i == 0;
                k.Box(new Vector3(x, ty + 0.072f, z), new Vector3(0.12f, 0.012f, 0.1f), Palette.Paint(new Color(0.03f, 0.025f, 0.02f), 0, 1));
                k.Box(new Vector3(x, ty + 0.078f, z), new Vector3(0.1f, 0.012f, 0.08f), hot ? Palette.Glow(new Color(1f, 0.42f, 0.1f), 2.4f) : Palette.Iron);
            }
        }

        // The pour: a stream from the spout lip into the first mould, swelling four times a loop.
        float swell = 0.024f + (0.008f * (0.5f + (0.5f * Mathf.Sin(k.Spin * 4))));
        k.Cyl(new Vector3(to.X + 0.01f, ty + 0.07f, to.Z + 0.03f), swell, to.Y - ty - 0.06f, Palette.Glow(new Color(1f, 0.7f, 0.3f), 3.4f), swell * 0.8f, 8);
        k.Light(new Vector3(tx + (tw / 2), 0.4f, tz + 0.2f), _fire, 1.0f, 1.0f);
    }

    /// <summary>The working yard round the furnace: a charging ladder, an ore heap, a fuel crib, and a rake.</summary>
    private static void BurnerSmelterYard(Kit k)
    {
        // On the firebox's top: an ore bucket waiting to be tipped, spare fire bricks, and tongs.
        Vector3 bucket = new Vector3(1.2f, 0.62f, 1.3f);
        k.Cyl(bucket, 0.08f, 0.13f, Palette.Iron, 0.1f, 10);
        k.Ring(bucket + new Vector3(0, 0.13f, 0), 0.085f, 0.105f, Palette.DarkIron);
        k.Box(bucket + new Vector3(-0.02f, 0.14f, 0.01f), new Vector3(0.07f, 0.05f, 0.06f), Palette.Rust, Yaw(0.5f));
        k.Box(bucket + new Vector3(0.03f, 0.145f, -0.03f), new Vector3(0.06f, 0.04f, 0.05f), Palette.Rust, Yaw(-0.4f));
        k.Rod(bucket + new Vector3(-0.1f, 0.13f, 0), bucket + new Vector3(0, 0.22f, 0), 0.01f, Palette.Steel, 4);
        k.Rod(bucket + new Vector3(0.1f, 0.13f, 0), bucket + new Vector3(0, 0.22f, 0), 0.01f, Palette.Steel, 4);
        for (int i = 0; i < 3; i++)
        {
            k.Box(new Vector3(1.22f, 0.65f + (i * 0.05f), 0.4f + (i * 0.01f)), new Vector3(0.2f, 0.05f, 0.1f), Palette.Brick, Yaw(0.15f * i));
        }

        k.Rod(new Vector3(0.3f, 0.64f, 1.4f), new Vector3(0.62f, 0.64f, 1.3f), 0.014f, Palette.DarkIron, 5);
        k.Rod(new Vector3(0.3f, 0.64f, 1.43f), new Vector3(0.62f, 0.64f, 1.36f), 0.014f, Palette.DarkIron, 5);

        // Ladder against the shaft's west side, for tipping ore into the mouth.
        k.Ladder(new Vector3(0.1f, 0.02f, 1.05f), new Vector3(0.38f, 1.5f, 1.0f), Vector3.Left, Palette.Timber);

        // Ore heap at the south-west corner.
        uint h = 7u;
        float Next()
        {
            h ^= h << 13;
            h ^= h >> 17;
            h ^= h << 5;

            return (h & 0xffff) / 65535f;
        }

        for (int i = 0; i < 12; i++)
        {
            float a = Next() * Mathf.Tau, d = Next() * 0.15f;
            float s = 0.06f + (Next() * 0.05f);
            Vector3 at = new Vector3(0.25f + (Mathf.Cos(a) * d), (s * 0.4f) + ((0.15f - d) * 0.5f), 1.78f + (Mathf.Sin(a) * d * 0.8f));
            k.Box(at, new Vector3(s, s * 0.8f, s * 0.9f), i % 3 == 0 ? Palette.Iron : Palette.Rust, new Basis(new Vector3(Next(), 1, Next()).Normalized(), Next() * 3));
        }

        // Fuel crib at the north-east: timber slats round a heap of carbon and biomass.
        const float fx = 1.5f, fz = 0.08f, fw = 0.42f, fd = 0.3f;
        k.Slab(fx, fz, fw, fd, 0.03f, Palette.Timber);
        foreach ((float x, float z) in new[] { (fx, fz), (fx + fw - 0.05f, fz), (fx, fz + fd - 0.05f), (fx + fw - 0.05f, fz + fd - 0.05f) })
        {
            k.Slab(x, z, 0.05f, 0.05f, 0.26f, Palette.Timber);
        }

        foreach (float y in new[] { 0.08f, 0.18f })
        {
            k.Slab(fx, fz + fd - 0.03f, fw, 0.03f, 0.06f, Palette.Timber, y);
            k.Slab(fx + fw - 0.03f, fz, 0.03f, fd, 0.06f, Palette.Timber, y);
        }

        Material carbon = Palette.Weathered(new Color(0.1f, 0.09f, 0.085f), 0.2f, 0.6f, rust: 0f, grime: 0.3f, streaks: 0.1f, wear: 0.6f, wearColor: new Color(0.35f, 0.33f, 0.32f));
        for (int i = 0; i < 9; i++)
        {
            float x = fx + 0.08f + (Next() * (fw - 0.16f)), z = fz + 0.08f + (Next() * (fd - 0.16f));
            k.Box(new Vector3(x, 0.1f + (Next() * 0.06f), z), new Vector3(0.07f, 0.05f, 0.06f), i % 3 == 0 ? Palette.Timber : carbon, Yaw(Next() * 3));
        }

        // Raked-out ash below the fire door.
        Material ash = Palette.Weathered(new Color(0.46f, 0.43f, 0.4f), 0f, 1f, rust: 0f, grime: 0.2f, streaks: 0f, wear: 0.4f);
        k.Cyl(new Vector3(0.66f, 0, 1.64f), 0.13f, 0.03f, ash, 0.07f, 9);
        k.Cyl(new Vector3(0.84f, 0, 1.7f), 0.07f, 0.03f, ash, 0.025f, 7);

        // A long iron rake leaning on the firebox.
        k.Rod(new Vector3(0.12f, 0.02f, 1.68f), new Vector3(0.3f, 0.62f, 1.52f), 0.014f, Palette.DarkIron, 5);
        k.Box(new Vector3(0.12f, 0.04f, 1.69f), new Vector3(0.12f, 0.05f, 0.03f), Palette.DarkIron);
    }
}
