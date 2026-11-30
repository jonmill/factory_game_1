using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Arc Smelter: a tilting electric arc furnace with three graphite electrodes on a mast, fed by a transformer.</summary>
    private static ModelDef ArcSmelterModel => new("arc-smelter", 2, 2, 2.1f, ArcSmelterBuild, Frames: 16, Fps: 14, Glows: true, Flicker: true, Reach: 1.5f, Puffs: [(new Vector3(0.86f, 1.12f, 1.12f), Emit.Sparks), (new Vector3(0.26f, 1.32f, 0.3f), Emit.Steam)]);

    /// <summary>Centre of the furnace shell on the ground.</summary>
    private static readonly Vector3 _arcSmelterC = new Vector3(0.82f, 0, 1.12f);

    private static void ArcSmelterBuild(Kit k, Color accent)
    {
        Material hole = Palette.Paint(new Color(0.04f, 0.03f, 0.025f), 0, 1);

        ArcSmelterCradle(k);
        ArcSmelterShell(k, hole);
        ArcSmelterElectrodes(k);
        ArcSmelterTransformer(k);
        ArcSmelterFume(k);
        ArcSmelterTap(k, hole);
        ArcSmelterControls(k, accent);
    }

    /// <summary>Heat-bleached refractory brick of the roof.</summary>
    private static Material ArcSmelterRefractory => Palette.Weathered(new Color(0.44f, 0.4f, 0.35f), 0f, 0.9f, rust: 0.05f, grime: 0.55f, streaks: 0.3f, wear: 0.3f, wearColor: new Color(0.7f, 0.66f, 0.6f));

    /// <summary>The grey-green paint of the electrical gear.</summary>
    private static Material ArcSmelterGear => Palette.Weathered(new Color(0.26f, 0.29f, 0.26f), 0.3f, 0.55f, rust: 0.25f, grime: 0.5f, streaks: 0.5f, wear: 0.6f, panel: 0.5f);

    /// <summary>A height of an electrode arm this frame: each rides its own regulator, two strokes a loop.</summary>
    private static float ArcSmelterArmY(Kit k, int i) => 1.62f + (0.035f * Mathf.Sin((k.Spin * 2) + (i * 2.1f)));

    /// <summary>The arc's brightness at an electrode this frame: quantised so the materials stay few.</summary>
    private static float ArcSmelterArc(Kit k, int i) => Mathf.Snapped(1.6f + (1.2f * Mathf.Abs(Mathf.Sin((k.Spin * 5) + (i * 1.7f)))), 0.4f);

    /// <summary>Where electrode <paramref name="i"/> stands.</summary>
    private static Vector3 ArcSmelterElectrode(int i)
    {
        float a = i * Mathf.Tau / 3;

        return _arcSmelterC + new Vector3(Mathf.Cos(a) * 0.16f, 0, Mathf.Sin(a) * 0.16f);
    }

    /// <summary>Two curved rockers the furnace tilts on, riding steel track plates on concrete footings.</summary>
    private static void ArcSmelterCradle(Kit k)
    {
        foreach (float z in new[] { 0.8f, 1.44f })
        {
            k.Slab(0.22f, z - 0.09f, 1.22f, 0.18f, 0.07f, Palette.Concrete);
            k.Slab(0.28f, z - 0.05f, 1.1f, 0.1f, 0.025f, Palette.Steel, 0.07f);
            foreach (float x in new[] { 0.3f, 0.6f, 1.05f, 1.36f })
            {
                k.Cyl(new Vector3(x, 0.07f, z + 0.065f), 0.024f, 0.025f, Palette.DarkIron, -1, 6);
            }

            // The rocker: a thick steel arc, flat side up, touching the track at its middle.
            const float rr = 1.1f;
            Vector3 centre = new Vector3(_arcSmelterC.X, 0.095f + rr, z);
            Vector3 prev = Vector3.Zero;
            for (int s = 0; s <= 8; s++)
            {
                float a = Mathf.Lerp(-0.48f, 0.48f, s / 8f);
                Vector3 p = centre + new Vector3(Mathf.Sin(a) * rr, -Mathf.Cos(a) * rr, 0);
                if (s > 0)
                {
                    k.Box((p + prev) / 2, new Vector3(prev.DistanceTo(p) + 0.01f, 0.05f, 0.07f), Palette.DarkIron, Roll(Mathf.Atan2(p.Y - prev.Y, p.X - prev.X)));
                }

                prev = p;
            }

            // Webs from the rocker up into the shell.
            for (int s = 0; s < 4; s++)
            {
                float x = 0.42f + (s * 0.27f);
                k.Box(new Vector3(x, 0.17f, z), new Vector3(0.035f, 0.14f, 0.06f), Palette.DarkIron);
            }

            k.Box(new Vector3(_arcSmelterC.X, 0.25f, z), new Vector3(1.0f, 0.04f, 0.08f), Palette.Iron);
        }
    }

    /// <summary>The furnace shell: painted hearth, water-cooled upper panels, a refractory roof with three electrode ports.</summary>
    private static void ArcSmelterShell(Kit k, Material hole)
    {
        Vector3 c = _arcSmelterC;
        const float r = 0.56f;

        // Hearth bowl and lower shell in oxide paint, banded and bolted.
        k.Cyl(c + new Vector3(0, 0.2f, 0), r - 0.08f, 0.1f, Palette.Oxide, r, 32);
        k.Cyl(c + new Vector3(0, 0.3f, 0), r, 0.28f, Palette.Oxide, r, 32);
        foreach (float y in new[] { 0.29f, 0.56f })
        {
            k.Cyl(c + new Vector3(0, y, 0), r + 0.02f, 0.04f, Palette.DarkIron, -1, 32);
            for (int i = 0; i < 14; i++)
            {
                float a = (i + 0.5f) * Mathf.Tau / 14;
                if (Mathf.Sin(a) > -0.2f)
                {
                    k.Ball(c + new Vector3(Mathf.Cos(a) * (r + 0.025f), y + 0.02f, Mathf.Sin(a) * (r + 0.025f)), 0.022f, Palette.Steel);
                }
            }
        }

        // Vertical stiffeners on the hearth.
        for (int i = 0; i < 10; i++)
        {
            float a = (i + 0.25f) * Mathf.Tau / 10;
            Vector3 at = c + new Vector3(Mathf.Cos(a) * (r + 0.012f), 0.44f, Mathf.Sin(a) * (r + 0.012f));
            k.Box(at, new Vector3(0.03f, 0.24f, 0.03f), Palette.Oxide, Yaw(-a));
        }

        // Water-cooled panels: steel, wound with cooling pipe.
        k.Cyl(c + new Vector3(0, 0.6f, 0), r - 0.01f, 0.24f, Palette.Weathered(new Color(0.5f, 0.49f, 0.46f), 0.7f, 0.35f, rust: 0.3f, grime: 0.5f, streaks: 0.6f, wear: 0.6f, panel: 0.25f), -1, 32);
        foreach (float y in new[] { 0.65f, 0.72f, 0.79f })
        {
            k.Ring(c + new Vector3(0, y, 0), r - 0.02f, r + 0.025f, Palette.Steel);
        }

        // The seam between shell and roof glows where the arc's heat leaks out.
        k.Cyl(c + new Vector3(0, 0.83f, 0), r + 0.005f, 0.014f, Palette.Glow(new Color(1f, 0.45f, 0.12f), ArcSmelterArc(k, 2) * 0.6f), -1, 32);

        // Roof ring and the shallow refractory dome, with its centre delta of cast panels.
        k.Cyl(c + new Vector3(0, 0.845f, 0), r + 0.04f, 0.055f, Palette.DarkIron, -1, 32);
        k.Cyl(c + new Vector3(0, 0.9f, 0), r, 0.13f, ArcSmelterRefractory, 0.31f, 28);
        k.Cyl(c + new Vector3(0, 1.03f, 0), 0.31f, 0.04f, Palette.DarkIron, 0.29f, 24);
        k.Cyl(c + new Vector3(0, 1.07f, 0), 0.28f, 0.035f, Palette.Weathered(new Color(0.6f, 0.56f, 0.5f), 0.1f, 0.85f, rust: 0.05f, grime: 0.4f, streaks: 0.2f, wear: 0.4f, wearColor: new Color(0.78f, 0.75f, 0.7f)), 0.25f, 24);
        for (int i = 0; i < 12; i++)
        {
            float a = i * Mathf.Tau / 12;
            k.Box(c + new Vector3(Mathf.Cos(a) * 0.43f, 0.965f, Mathf.Sin(a) * 0.43f), new Vector3(0.24f, 0.025f, 0.035f), Palette.Steel, Yaw(-a) * Roll(-0.47f));
        }

        k.BoltCircle(c + new Vector3(0, 0.9f, 0), r + 0.02f, 18, Palette.Steel);

        // Lifting lugs on the roof ring.
        foreach (float a in new[] { 0.5f, 2.7f, 4.4f })
        {
            Vector3 at = c + new Vector3(Mathf.Cos(a) * (r - 0.02f), 0.95f, Mathf.Sin(a) * (r - 0.02f));
            k.Ring(at, 0.025f, 0.045f, Palette.Steel, Yaw(-a) * Pitch(Mathf.Pi / 2));
        }

        // Electrode ports: copper water-cooled collars, the arc's light leaking round each electrode.
        for (int i = 0; i < 3; i++)
        {
            Vector3 p = ArcSmelterElectrode(i) + new Vector3(0, 1.105f, 0);
            k.Cyl(p, 0.12f, 0.05f, Palette.Copper, 0.11f, 16);
            k.Cyl(p + new Vector3(0, 0.05f, 0), 0.1f, 0.008f, Palette.Glow(new Color(1f, 0.55f, 0.2f), ArcSmelterArc(k, i)), -1, 16);
            k.Cyl(p + new Vector3(0, 0.055f, 0), 0.08f, 0.008f, Palette.Glow(new Color(1f, 0.88f, 0.65f), ArcSmelterArc(k, i) + 0.8f), -1, 16);
        }

        // A dark slag door on the south face, glowing at the sill.
        Vector3 door = c + new Vector3(-0.1f, 0.42f, r - 0.005f);
        k.Box(door, new Vector3(0.28f, 0.22f, 0.06f), Palette.DarkIron);
        k.Box(door + new Vector3(0, -0.01f, 0.02f), new Vector3(0.2f, 0.14f, 0.04f), hole);
        k.Box(door + new Vector3(0, -0.06f, 0.035f), new Vector3(0.18f, 0.035f, 0.02f), Palette.Glow(new Color(1f, 0.5f, 0.15f), 2.8f));
        k.Box(door + new Vector3(0, 0.03f, 0.04f), new Vector3(0.16f, 0.02f, 0.02f), Palette.Glow(new Color(1f, 0.8f, 0.5f), ArcSmelterArc(k, 1) - 0.6f));
        k.Box(door + new Vector3(0, 0.14f, 0.03f), new Vector3(0.34f, 0.04f, 0.06f), Palette.Iron);
        k.Rivets(door + new Vector3(-0.13f, 0.14f, 0.065f), door + new Vector3(0.13f, 0.14f, 0.065f), 4, 0.022f, Palette.Steel);
        k.Box(door + new Vector3(0.02f, 0.28f, 0.03f), new Vector3(0.24f, 0.08f, 0.02f), Palette.Paint(new Color(0.07f, 0.06f, 0.05f), 0, 1));
        k.Light(door + new Vector3(0, -0.1f, 0.3f), _fire, 1.2f, 1.2f);

        // Cooling water: feed and return pipes from the west into the panel ring, a handwheel on the feed.
        Material water = Palette.Paint(new Color(0.2f, 0.32f, 0.36f), 0.3f, 0.5f);
        k.Pipe(0.035f, water, new Vector3(0.04f, 0.06f, 1.0f), new Vector3(0.14f, 0.06f, 1.0f), new Vector3(0.14f, 0.7f, 1.0f), new Vector3(0.27f, 0.7f, 1.0f));
        k.Pipe(0.035f, water, new Vector3(0.04f, 0.06f, 1.22f), new Vector3(0.12f, 0.06f, 1.22f), new Vector3(0.12f, 0.78f, 1.22f), new Vector3(0.27f, 0.78f, 1.22f));
        k.Valve(new Vector3(0.14f, 0.36f, 1.04f), Palette.Oxide);
    }

    /// <summary>Three graphite electrodes on copper-clad arms, riding three columns in the mast on the east side.</summary>
    private static void ArcSmelterElectrodes(Kit k)
    {
        Material graphite = Palette.Weathered(new Color(0.13f, 0.13f, 0.14f), 0.4f, 0.45f, rust: 0f, grime: 0.3f, streaks: 0.2f, wear: 0.5f, wearColor: new Color(0.45f, 0.45f, 0.47f));
        const float mx = 1.66f;

        // The mast housing on a concrete pedestal, with a ladder up its south end.
        k.Slab(1.44f, 0.84f, 0.46f, 0.56f, 0.08f, Palette.Concrete);
        k.Bevel(1.5f, 0.88f, 0.32f, 0.48f, 1.12f, 0.04f, ArcSmelterGear, 0.08f);
        k.Slab(1.48f, 0.86f, 0.36f, 0.52f, 0.04f, Palette.DarkIron, 1.2f);
        foreach (float y in new[] { 0.4f, 0.8f })
        {
            k.Rivets(new Vector3(1.53f, y, 1.365f), new Vector3(1.79f, y, 1.365f), 4, 0.022f, Palette.Steel);
        }

        k.Vent(new Vector3(1.66f, 0.62f, 1.37f), 0.2f, 0.18f, Vector3.Back, Palette.DarkIron);
        k.Box(new Vector3(1.66f, 0.98f, 1.365f), new Vector3(0.22f, 0.12f, 0.02f), Palette.Hazard);
        k.Ladder(new Vector3(1.84f, 0.08f, 1.2f), new Vector3(1.84f, 1.2f, 1.2f), Vector3.Right, Palette.Steel);
        foreach ((float x, float z) in new[] { (1.47f, 0.87f), (1.87f, 0.87f), (1.47f, 1.37f), (1.87f, 1.37f) })
        {
            k.Cyl(new Vector3(x, 0.08f, z), 0.025f, 0.025f, Palette.Steel, -1, 6);
        }

        for (int i = 0; i < 3; i++)
        {
            Vector3 e = ArcSmelterElectrode(i);
            float y = ArcSmelterArmY(k, i);
            float z = e.Z;

            // Column out of the mast (bright where it slides), with a yellow hydraulic ram beside it.
            k.Cyl(new Vector3(mx, 1.24f, z), 0.045f, y - 1.24f, Palette.Steel, -1, 12);
            k.Cyl(new Vector3(mx, 1.24f, z), 0.06f, 0.04f, Palette.DarkIron, -1, 12);
            k.Cyl(new Vector3(mx + 0.12f, 1.24f, z), 0.03f, 0.1f, Palette.Yellow, -1, 10);
            k.Rod(new Vector3(mx + 0.12f, 1.34f, z), new Vector3(mx + 0.12f, y - 0.03f, z), 0.014f, Palette.Steel, 6);

            // The arm: a steel box girder carrying a copper bus tube, ending in a copper clamp round the electrode.
            float x0 = e.X, x1 = mx + 0.1f;
            k.Box(new Vector3((x0 + x1) / 2, y, z), new Vector3(x1 - x0, 0.07f, 0.075f), Palette.DarkIron);
            k.Rod(new Vector3(x0 + 0.08f, y + 0.055f, z), new Vector3(x1, y + 0.055f, z), 0.022f, Palette.Copper, 10);
            k.Rivets(new Vector3(x0 + 0.12f, y, z + 0.04f), new Vector3(x1 - 0.05f, y, z + 0.04f), 3 + (int)((x1 - x0) * 4), 0.022f, Palette.Steel);
            k.Cyl(new Vector3(x0, y - 0.06f, z), 0.085f, 0.12f, Palette.Copper, -1, 14);
            k.Box(new Vector3(x0 + 0.08f, y - 0.0f, z), new Vector3(0.06f, 0.1f, 0.1f), Palette.Steel);
            k.Box(new Vector3(x1 + 0.02f, y, z), new Vector3(0.05f, 0.11f, 0.1f), Palette.DarkIron);

            // The graphite electrode, threaded joints showing, running down through the port into the arc.
            k.Cyl(new Vector3(e.X, 1.0f, e.Z), 0.058f, y + 0.32f - 1.0f, graphite, -1, 14);
            k.Cyl(new Vector3(e.X, y + 0.2f, e.Z), 0.061f, 0.025f, Palette.DarkIron, -1, 14);
            k.Cyl(new Vector3(e.X, y + 0.32f, e.Z), 0.04f, 0.03f, graphite, 0.022f, 12);

            // A flexible water-cooled cable from the arm's back end, swinging down to the transformer bushing.
            Vector3 bushing = new Vector3(1.38f + (i * 0.16f), 0.92f, 0.44f);
            k.Cable(new Vector3(x1 + 0.03f, y - 0.03f, z), bushing + new Vector3(0, 0.02f, 0), 0.22f, Palette.Rubber);
            k.Cable(new Vector3(x1 + 0.03f, y - 0.06f, z + 0.03f), bushing + new Vector3(0.03f, 0.0f, 0), 0.26f, Palette.Rubber);
        }

        // A guard rail round the mast top, worn bright where hands hold it.
        foreach ((float ax, float az, float bx, float bz) in new[] { (1.49f, 1.39f, 1.85f, 1.39f), (1.85f, 0.85f, 1.85f, 1.39f), (1.49f, 0.85f, 1.85f, 0.85f) })
        {
            k.Rod(new Vector3(ax, 1.42f, az), new Vector3(bx, 1.42f, bz), 0.014f, Palette.Steel, 6);
            k.Rod(new Vector3(ax, 1.24f, az), new Vector3(ax, 1.42f, az), 0.014f, Palette.Steel, 6);
            k.Rod(new Vector3(bx, 1.24f, bz), new Vector3(bx, 1.42f, bz), 0.014f, Palette.Steel, 6);
        }

        // An amber warning beacon on the mast top, blinking while the arc is struck.
        bool on = ((int)(k.Phase * 16) % 4) < 2;
        k.Cyl(new Vector3(1.78f, 1.24f, 0.92f), 0.035f, 0.04f, Palette.DarkIron, -1, 8);
        k.Cyl(new Vector3(1.78f, 1.28f, 0.92f), 0.03f, 0.05f, Palette.Glow(new Color(1f, 0.6f, 0.15f), on ? 3.6f : 0.6f), -1, 10);
        k.Ball(new Vector3(1.78f, 1.33f, 0.92f), 0.03f, Palette.DarkIron, true);

        // The arc itself, under the roof: lights it from the ports.
        k.Light(_arcSmelterC + new Vector3(0, 1.45f, 0), new Color(1f, 0.7f, 0.4f), 0.9f, 0.12f + (0.04f * ArcSmelterArc(k, 0)));
    }

    /// <summary>The furnace transformer at the north-east: grey-green tank, radiator fins, a fan and three porcelain bushings.</summary>
    private static void ArcSmelterTransformer(Kit k)
    {
        const float x = 1.26f, z = 0.06f, w = 0.68f, d = 0.5f, h = 0.6f;
        k.Slab(x - 0.03f, z - 0.02f, w + 0.06f, d + 0.04f, 0.07f, Palette.Concrete);
        k.Bevel(x, z, w, d, h, 0.05f, ArcSmelterGear, 0.07f);
        k.Slab(x - 0.02f, z - 0.02f, w + 0.04f, d + 0.04f, 0.04f, Palette.DarkIron, h + 0.05f);

        // Radiator fins down the west side.
        for (int i = 0; i < 6; i++)
        {
            k.Box(new Vector3(x - 0.06f, 0.36f, z + 0.08f + (i * 0.07f)), new Vector3(0.1f, 0.42f, 0.022f), ArcSmelterGear);
        }

        k.Rod(new Vector3(x - 0.1f, 0.58f, z + 0.05f), new Vector3(x - 0.1f, 0.58f, z + 0.45f), 0.025f, Palette.DarkIron, 8);
        k.Rod(new Vector3(x - 0.1f, 0.16f, z + 0.05f), new Vector3(x - 0.1f, 0.16f, z + 0.45f), 0.025f, Palette.DarkIron, 8);
        k.Rivets(new Vector3(x + 0.08f, 0.62f, z + d + 0.005f), new Vector3(x + w - 0.08f, 0.62f, z + d + 0.005f), 6, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(x + 0.08f, 0.14f, z + d + 0.005f), new Vector3(x + w - 0.08f, 0.14f, z + d + 0.005f), 6, 0.022f, Palette.Steel);
        k.Box(new Vector3(x + 0.2f, 0.4f, z + d + 0.01f), new Vector3(0.18f, 0.12f, 0.02f), Palette.Hazard);

        // Three porcelain bushings in a row along the south edge of the lid, copper terminal caps on top.
        Material porcelain = Palette.Weathered(new Color(0.72f, 0.68f, 0.6f), 0.1f, 0.3f, rust: 0f, grime: 0.5f, streaks: 0.4f, wear: 0.3f);
        for (int i = 0; i < 3; i++)
        {
            Vector3 b = new Vector3(1.38f + (i * 0.16f), h + 0.09f, 0.44f);
            k.Cyl(b, 0.045f, 0.03f, Palette.DarkIron, -1, 10);
            for (int s = 0; s < 4; s++)
            {
                k.Cyl(b + new Vector3(0, 0.03f + (s * 0.045f), 0), 0.04f, 0.035f, porcelain, 0.03f, 12);
            }

            k.Cyl(b + new Vector3(0, 0.21f, 0), 0.028f, 0.04f, Palette.Copper, -1, 8);
        }

        // A cooling fan in a shroud on the lid, turning a quarter-symmetric rotor once a loop.
        Vector3 fan = new Vector3(1.68f, h + 0.09f, 0.22f);
        k.Cyl(fan, 0.15f, 0.06f, Palette.DarkIron, 0.15f, 20);
        k.Cyl(fan + new Vector3(0, 0.005f, 0), 0.13f, 0.06f, Palette.Paint(new Color(0.05f, 0.045f, 0.04f), 0, 1), -1, 20);
        Kit rotor = k.Group(fan + new Vector3(0, 0.05f, 0), Yaw(-k.Spin));
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            rotor.Box(new Vector3(Mathf.Cos(a) * 0.065f, 0, Mathf.Sin(a) * 0.065f), new Vector3(0.11f, 0.012f, 0.045f), Palette.Steel, Yaw(-a) * Pitch(0.4f));
        }

        rotor.Cyl(new Vector3(0, -0.01f, 0), 0.03f, 0.03f, Palette.Iron, -1, 10);
        k.Rod(fan + new Vector3(-0.15f, 0.07f, 0), fan + new Vector3(0.15f, 0.07f, 0), 0.01f, Palette.Steel, 4);
        k.Rod(fan + new Vector3(0, 0.07f, -0.15f), fan + new Vector3(0, 0.07f, 0.15f), 0.01f, Palette.Steel, 4);

        // The grid feed: a heavy cable rising out of the ground into a gland on the north-east corner.
        k.Cyl(new Vector3(1.9f, 0, 0.1f), 0.05f, 0.04f, Palette.Concrete, -1, 8);
        k.Pipe(0.03f, Palette.Rubber, new Vector3(1.9f, 0.04f, 0.1f), new Vector3(1.9f, 0.45f, 0.1f), new Vector3(1.94f, 0.45f, 0.1f));
    }

    /// <summary>The fume extraction: a duct off the roof's fourth hole, elbowing north-west into a cyclone on legs.</summary>
    private static void ArcSmelterFume(Kit k)
    {
        Vector3 cy = new Vector3(0.26f, 0, 0.32f);

        // Cyclone: a cone on three legs, a drum above, an exhaust pipe on top.
        for (int i = 0; i < 3; i++)
        {
            float a = (i * Mathf.Tau / 3) + 0.4f;
            Vector3 f = cy + new Vector3(Mathf.Cos(a) * 0.17f, 0, Mathf.Sin(a) * 0.17f);
            k.Rod(f, cy + new Vector3(Mathf.Cos(a) * 0.13f, 0.58f, Mathf.Sin(a) * 0.13f), 0.018f, Palette.DarkIron, 6);
            k.Cyl(f, 0.035f, 0.025f, Palette.Concrete, -1, 6);
        }

        k.Cyl(cy + new Vector3(0, 0.22f, 0), 0.04f, 0.08f, Palette.DarkIron, -1, 10);
        k.Cyl(cy + new Vector3(0, 0.3f, 0), 0.04f, 0.28f, Palette.Iron, 0.15f, 18);
        k.Cyl(cy + new Vector3(0, 0.58f, 0), 0.15f, 0.36f, Palette.Iron, -1, 18);
        foreach (float y in new[] { 0.58f, 0.92f })
        {
            k.Cyl(cy + new Vector3(0, y, 0), 0.165f, 0.035f, Palette.DarkIron, -1, 18);
        }

        k.Rivets(cy + new Vector3(0, 0.65f, 0.155f), cy + new Vector3(0, 0.88f, 0.155f), 3, 0.022f, Palette.Steel);
        k.Cyl(cy + new Vector3(0, 0.95f, 0), 0.06f, 0.33f, Palette.DarkIron, 0.055f, 12);
        k.Cyl(cy + new Vector3(0, 1.26f, 0), 0.07f, 0.04f, Palette.DarkIron, -1, 12);

        // Dust bin under the cone.
        k.Slab(cy.X - 0.07f, cy.Z - 0.07f, 0.14f, 0.14f, 0.14f, Palette.Rust);

        // The duct: up out of the roof, across, and into the cyclone's side tangentially.
        Vector3 port = _arcSmelterC + new Vector3(-0.3f, 0.97f, -0.24f);
        k.Cyl(port + new Vector3(0, -0.03f, 0), 0.1f, 0.05f, Palette.DarkIron, -1, 14);
        k.Pipe(0.075f, Palette.Iron, port, port + new Vector3(0, 0.22f, 0), new Vector3(cy.X + 0.13f, 1.19f, cy.Z + 0.12f), new Vector3(cy.X + 0.13f, 0.82f, cy.Z + 0.12f));
        k.Rod(port + new Vector3(0, 0.12f, 0), port + new Vector3(0, 0.16f, 0), 0.09f, Palette.DarkIron, 14);
    }

    /// <summary>The tapping spout on the south-east and the ladle on its rail car, catching the pour.</summary>
    private static void ArcSmelterTap(Kit k, Material hole)
    {
        // Spout: an iron trough out of the shell's south-east, metal running in it.
        Vector3 from = _arcSmelterC + new Vector3(0.38f, 0.38f, 0.38f), to = new Vector3(1.5f, 0.42f, 1.68f);
        Vector3 mid = (from + to) / 2;
        Basis along = Basis.LookingAt(to - from, Vector3.Up);
        k.Box(mid, new Vector3(0.11f, 0.06f, from.DistanceTo(to) + 0.04f), Palette.DarkIron, along);
        k.Box(mid + new Vector3(0, 0.035f, 0), new Vector3(0.055f, 0.02f, from.DistanceTo(to)), Palette.Glow(new Color(1f, 0.55f, 0.15f), 3f), along);
        k.Box(from + new Vector3(0, 0.02f, 0), new Vector3(0.16f, 0.12f, 0.08f), Palette.DarkIron, along);

        // Rails and the ladle car.
        foreach (float z in new[] { 1.6f, 1.86f })
        {
            k.Slab(1.36f, z - 0.015f, 0.6f, 0.03f, 0.03f, Palette.Steel);
        }

        foreach (float x in new[] { 1.42f, 1.62f, 1.82f })
        {
            k.Slab(x - 0.03f, 1.54f, 0.06f, 0.38f, 0.02f, Palette.Timber);
        }

        Vector3 lc = new Vector3(1.66f, 0.06f, 1.73f);
        k.Slab(lc.X - 0.2f, lc.Z - 0.15f, 0.4f, 0.3f, 0.05f, Palette.DarkIron, 0.05f);
        foreach ((float dx, float dz) in new[] { (-0.13f, -0.13f), (0.13f, -0.13f), (-0.13f, 0.13f), (0.13f, 0.13f) })
        {
            k.Rod(new Vector3(lc.X + dx, 0.06f, lc.Z + dz - 0.02f), new Vector3(lc.X + dx, 0.06f, lc.Z + dz + 0.02f), 0.045f, Palette.Iron, 10);
        }

        k.Cyl(lc + new Vector3(0, 0.04f, 0), 0.14f, 0.24f, Palette.Iron, 0.17f, 18);
        k.Ring(lc + new Vector3(0, 0.28f, 0), 0.15f, 0.19f, Palette.DarkIron);
        k.Cyl(lc + new Vector3(0, 0.27f, 0), 0.15f, 0.01f, hole, -1, 18);
        k.Cyl(lc + new Vector3(0, 0.275f, 0), 0.14f, 0.01f, Palette.Glow(new Color(1f, 0.5f, 0.12f), 2.6f), -1, 18);
        k.Cyl(lc + new Vector3(0.03f, 0.28f, -0.02f), 0.07f, 0.01f, Palette.Glow(new Color(1f, 0.85f, 0.55f), 3.6f), -1, 14);
        k.Rivets(lc + new Vector3(-0.15f, 0.12f, 0.08f), lc + new Vector3(0.15f, 0.12f, 0.08f), 4, 0.022f, Palette.Steel);
        foreach (float dx in new[] { -0.19f, 0.19f })
        {
            k.Cyl(lc + new Vector3(dx, 0.16f, 0) - new Vector3(0, 0, 0.02f), 0.03f, 0.05f, Palette.Steel, -1, 8);
        }

        k.Ring(lc + new Vector3(0, 0.2f, 0), 0.19f, 0.21f, Palette.DarkIron, Roll(Mathf.Pi / 2) * Yaw(Mathf.Pi / 2));

        // The pour, swelling four times a loop.
        float swell = 0.022f + (0.008f * (0.5f + (0.5f * Mathf.Sin(k.Spin * 4))));
        k.Cyl(new Vector3(to.X + 0.03f, lc.Y + 0.27f, to.Z + 0.03f), swell, to.Y - lc.Y - 0.27f, Palette.Glow(new Color(1f, 0.7f, 0.3f), 3.4f), swell * 0.8f, 8);
        k.Light(new Vector3(lc.X, 0.6f, lc.Z + 0.1f), _fire, 1.1f, 1.1f);
    }

    /// <summary>The operator's control desk at the south-west: meters, a lamp row in the building's colour, a switch handle.</summary>
    private static void ArcSmelterControls(Kit k, Color accent)
    {
        const float x = 0.04f, z = 1.62f, w = 0.4f, d = 0.26f;
        k.Slab(x + 0.02f, z + 0.02f, w - 0.04f, d - 0.04f, 0.04f, Palette.Concrete);
        k.Slab(x, z, w, d, 0.42f, ArcSmelterGear, 0.04f);
        k.Box(new Vector3(x + (w / 2), 0.5f, z + (d / 2) + 0.03f), new Vector3(w, 0.05f, d - 0.06f), ArcSmelterGear, Pitch(0.5f));
        k.Box(new Vector3(x + (w / 2), 0.3f, z + d + 0.005f), new Vector3(w - 0.08f, 0.2f, 0.01f), Palette.DarkIron);

        for (int i = 0; i < 3; i++)
        {
            float lx = x + 0.1f + (i * 0.1f);
            bool lit = i != (int)(k.Phase * 6) % 3;
            k.Cyl(new Vector3(lx, 0.36f, z + d), 0.024f, 0.02f, Palette.Glow(i == 2 ? new Color(0.4f, 1f, 0.45f) : accent, lit ? 3f : 0.6f), -1, 10);
        }

        k.Gauge(new Vector3(x + 0.1f, 0.52f, z + 0.12f));
        k.Gauge(new Vector3(x + 0.26f, 0.52f, z + 0.12f));
        k.Rivets(new Vector3(x + 0.04f, 0.1f, z + d + 0.005f), new Vector3(x + w - 0.04f, 0.1f, z + d + 0.005f), 5, 0.022f, Palette.Steel);

        // Main breaker handle and conduit into the ground.
        k.Box(new Vector3(x + w + 0.01f, 0.3f, z + 0.13f), new Vector3(0.03f, 0.1f, 0.06f), Palette.DarkIron);
        k.Rod(new Vector3(x + w + 0.03f, 0.3f, z + 0.13f), new Vector3(x + w + 0.08f, 0.4f, z + 0.13f), 0.014f, Palette.Yellow, 6);
        k.Pipe(0.025f, Palette.DarkIron, new Vector3(x + 0.06f, 0.04f, z), new Vector3(x + 0.06f, 0.04f, z - 0.2f), new Vector3(0.1f, 0.04f, 1.3f));
    }
}
