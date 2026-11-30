using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Kerogen Refinery: an electrically heated rotary shale retort feeding a fractionating column, condenser and flare.</summary>
    private static ModelDef KerogenRefineryModel => new("kerogen-refinery", 3, 3, 3.0f, KerogenRefineryBuild, Frames: 16, Fps: 12, Glows: true, Smoke: new Vector3(0.35f, 2.92f, 0.4f), Flicker: true, Reach: 1.4f, Puffs: [(new Vector3(1.0f, 1.05f, 0.5f), Emit.Steam), (new Vector3(2.66f, 0.45f, 2.7f), Emit.Dust)]);

    private static readonly Vector3 KerogenRefineryDrumAt = new Vector3(1.3f, 0.62f, 1.95f);

    private const float KerogenRefineryTilt = -0.035f;

    private static Material KerogenRefineryGrey => Palette.Weathered(new Color(0.43f, 0.43f, 0.4f), 0.4f, 0.45f, rust: 0.3f, grime: 0.55f, streaks: 0.55f, wear: 0.6f, panel: 0.5f);

    private static Material KerogenRefineryClad => Palette.Weathered(new Color(0.74f, 0.73f, 0.68f), 0.55f, 0.35f, rust: 0.1f, grime: 0.5f, streaks: 0.6f, wear: 0.4f, panel: 0.9f);

    private static Material KerogenRefineryPlate => Palette.Weathered(new Color(0.58f, 0.56f, 0.52f), 0.7f, 0.35f, rust: 0.25f, grime: 0.5f, streaks: 0.3f, wear: 0.9f, panel: 0.8f);

    private static Material KerogenRefinerySoot => Palette.Paint(new Color(0.06f, 0.05f, 0.045f), 0f, 1f);

    private static void KerogenRefineryBuild(Kit k, Color accent)
    {
        KerogenRefineryGround(k);
        KerogenRefineryDrum(k);
        KerogenRefineryMuffle(k);
        KerogenRefineryFeed(k);
        KerogenRefineryDischarge(k);
        KerogenRefineryDrive(k);
        KerogenRefineryColumn(k);
        KerogenRefineryCondenser(k, accent);
        KerogenRefineryFlare(k);
        KerogenRefineryReceivers(k, accent);
        KerogenRefineryControl(k, accent);
    }

    /// <summary>Concrete piers and footings, the pipe trench sleepers and an oil stain: what the plant stands on.</summary>
    private static void KerogenRefineryGround(Kit k)
    {
        k.Cyl(new Vector3(1.4f, 0, 2.1f), 0.6f, 0.006f, Palette.Paint(new Color(0.07f, 0.06f, 0.05f), 0.3f, 0.3f), -1, 18);

        // Roller piers under the two riding tyres.
        foreach (float x in new[] { 0.6f, 2.0f })
        {
            k.Slab(x - 0.15f, 1.58f, 0.3f, 0.74f, 0.12f, Palette.Concrete);
            foreach (float z in new[] { 1.64f, 2.26f })
            {
                k.Cyl(new Vector3(x - 0.1f, 0.12f, z), 0.024f, 0.03f, Palette.Steel, -1, 6);
                k.Cyl(new Vector3(x + 0.1f, 0.12f, z), 0.024f, 0.03f, Palette.Steel, -1, 6);
            }
        }

        // Pipe-trench sleepers carrying the product rundown line under the drum.
        foreach (float z in new[] { 0.8f, 1.35f, 2.05f, 2.45f })
        {
            k.Slab(1.0f, z - 0.05f, 0.22f, 0.1f, 0.05f, Palette.Concrete);
        }
    }

    /// <summary>The rotary retort: a riveted drum on riding tyres with a girth gear, turning once per loop.</summary>
    private static void KerogenRefineryDrum(Kit k)
    {
        Vector3 c = KerogenRefineryDrumAt;
        const float r = 0.34f, half = 0.98f;
        Material heat = Palette.Weathered(new Color(0.2f, 0.17f, 0.15f), 0.6f, 0.5f, rust: 0.55f, grime: 0.5f, streaks: 0.4f, wear: 0.6f, panel: 0.4f);
        Basis axisX = Roll(Mathf.Pi / 2);

        // Trunnion rollers under each tyre, on bearing blocks.
        foreach (float x in new[] { 0.6f, 2.0f })
        {
            float y = c.Y + (Mathf.Sin(KerogenRefineryTilt) * (x - c.X));
            foreach (float s in new[] { -1f, 1f })
            {
                float rz = c.Z + (s * 0.27f), ry = y - 0.39f;
                k.Rod(new Vector3(x - 0.08f, ry, rz), new Vector3(x + 0.08f, ry, rz), 0.085f, Palette.Iron, 16);
                foreach (float bx in new[] { x - 0.12f, x + 0.12f })
                {
                    k.Box(new Vector3(bx, (ry + 0.12f) / 2, rz), new Vector3(0.06f, ry - 0.08f, 0.12f), Palette.DarkIron);
                    k.Ball(new Vector3(bx, ry, rz), 0.03f, Palette.Steel);
                }
            }
        }

        Kit d = k.Group(c, Roll(KerogenRefineryTilt) * Pitch(k.Spin));
        d.Rod(new Vector3(-half, 0, 0), new Vector3(half, 0, 0), r, heat, 28);

        // Circumferential seams and lengthwise lifter-bolt rows.
        foreach (float x in new[] { -0.85f, -0.35f, 0.1f, 0.85f })
        {
            d.Ring(new Vector3(x, 0, 0), r - 0.01f, r + 0.018f, Palette.DarkIron, axisX);
        }

        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Tau / 8;
            Vector3 radial = new Vector3(0, Mathf.Cos(a), Mathf.Sin(a)) * (r + 0.008f);
            d.Rivets(new Vector3(-0.9f, 0, 0) + radial, new Vector3(-0.4f, 0, 0) + radial, 4, 0.022f, Palette.Steel);
            d.Rivets(new Vector3(0.5f, 0, 0) + radial, new Vector3(0.92f, 0, 0) + radial, 3, 0.022f, Palette.Steel);
        }

        // A bolted inspection hatch: the one mark that shows the drum turning.
        d.Box(new Vector3(-0.62f, 0, r + 0.01f), new Vector3(0.18f, 0.16f, 0.04f), Palette.Oxide);
        d.Box(new Vector3(0.68f, 0, r + 0.01f), new Vector3(0.14f, 0.12f, 0.04f), Palette.Oxide, Pitch(Mathf.Pi));
        d.Box(new Vector3(0.68f, 0, -r - 0.01f), new Vector3(0.14f, 0.12f, 0.04f), Palette.Oxide);
        foreach ((float hx, float hy) in new[] { (-0.69f, -0.06f), (-0.55f, -0.06f), (-0.69f, 0.06f), (-0.55f, 0.06f) })
        {
            d.Ball(new Vector3(hx, hy, r + 0.035f), 0.022f, Palette.Steel);
        }

        // Riding tyres (steel bands) and the girth gear with its teeth.
        foreach (float x in new[] { -0.7f, 0.7f })
        {
            d.Ring(new Vector3(x, 0, 0), r - 0.02f, r + 0.07f, Palette.Steel, axisX);
            d.Ring(new Vector3(x - 0.05f, 0, 0), r - 0.01f, r + 0.03f, Palette.DarkIron, axisX);
            d.Ring(new Vector3(x + 0.05f, 0, 0), r - 0.01f, r + 0.03f, Palette.DarkIron, axisX);
        }

        d.Ring(new Vector3(0.42f, 0, 0), r - 0.01f, r + 0.1f, Palette.Yellow, axisX);
        for (int i = 0; i < 24; i++)
        {
            float a = i * Mathf.Tau / 24;
            d.Box(new Vector3(0.42f, Mathf.Cos(a) * (r + 0.12f), Mathf.Sin(a) * (r + 0.12f)), new Vector3(0.07f, 0.045f, 0.04f), Palette.DarkIron, Pitch(-a));
        }

        d.Ring(new Vector3(0.34f, 0, 0), r - 0.01f, r + 0.04f, Palette.Steel, axisX);
    }

    /// <summary>The electric muffle: a painted housing round the drum's middle with glowing heater windows and cable glands.</summary>
    private static void KerogenRefineryMuffle(Kit k)
    {
        const float x0 = 0.8f, x1 = 1.52f, z0 = 1.5f, z1 = 2.4f, y0 = 0.24f, y1 = 1.1f;
        float pulse = 3.2f + (0.8f * Mathf.Sin(k.Spin * 2));
        Material hot = Palette.Glow(new Color(1f, 0.45f, 0.12f), Mathf.Snapped(pulse, 0.1f));

        // Girder legs on footings.
        foreach ((float x, float z) in new[] { (x0 + 0.05f, z0 + 0.05f), (x1 - 0.05f, z0 + 0.05f), (x0 + 0.05f, z1 - 0.05f), (x1 - 0.05f, z1 - 0.05f) })
        {
            k.Slab(x - 0.07f, z - 0.07f, 0.14f, 0.14f, 0.05f, Palette.Concrete);
            k.Slab(x - 0.04f, z - 0.04f, 0.08f, 0.08f, y0 - 0.05f, Palette.DarkIron, 0.05f);
        }

        k.Bevel(x0, z0, x1 - x0, z1 - z0, y1 - y0, 0.06f, Palette.Oxide, y0);
        k.Slab(x0 - 0.03f, z0 - 0.03f, x1 - x0 + 0.06f, z1 - z0 + 0.06f, 0.05f, Palette.DarkIron, y0);
        k.Slab(x0 - 0.03f, z0 - 0.03f, x1 - x0 + 0.06f, z1 - z0 + 0.06f, 0.04f, Palette.DarkIron, y1);

        // End plates where the drum passes through, with packing glands.
        foreach (float x in new[] { x0 - 0.02f, x1 + 0.02f })
        {
            k.Ring(new Vector3(x, KerogenRefineryDrumAt.Y, KerogenRefineryDrumAt.Z), 0.34f, 0.4f, Palette.Iron, Roll(Mathf.Pi / 2));
        }

        // South face: three heater windows with glowing elements behind grille bars.
        for (int i = 0; i < 3; i++)
        {
            float wx = x0 + 0.14f + (i * 0.22f);
            k.Box(new Vector3(wx, 0.62f, z1 + 0.01f), new Vector3(0.16f, 0.5f, 0.03f), KerogenRefinerySoot);
            for (int j = 0; j < 4; j++)
            {
                k.Box(new Vector3(wx, 0.43f + (j * 0.125f), z1 + 0.015f), new Vector3(0.13f, 0.06f, 0.03f), hot);
            }

            foreach (float gx in new[] { -0.05f, 0f, 0.05f })
            {
                k.Box(new Vector3(wx + gx, 0.62f, z1 + 0.035f), new Vector3(0.022f, 0.52f, 0.022f), Palette.DarkIron);
            }

            k.Box(new Vector3(wx, 0.89f, z1 + 0.03f), new Vector3(0.2f, 0.03f, 0.04f), Palette.DarkIron);
            k.Box(new Vector3(wx, 0.35f, z1 + 0.03f), new Vector3(0.2f, 0.03f, 0.04f), Palette.DarkIron);
        }

        // Heat soot above the windows, seam rivets, and a hazard plate.
        k.Box(new Vector3(1.16f, 0.98f, z1 + 0.006f), new Vector3(0.62f, 0.1f, 0.02f), KerogenRefinerySoot);
        k.Rivets(new Vector3(x0 + 0.06f, 1.04f, z1 + 0.02f), new Vector3(x1 - 0.06f, 1.04f, z1 + 0.02f), 7, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(x0 + 0.06f, 0.31f, z1 + 0.02f), new Vector3(x1 - 0.06f, 0.31f, z1 + 0.02f), 7, 0.022f, Palette.Steel);
        k.Box(new Vector3(x1 - 0.04f, 0.98f, z1 + 0.025f), new Vector3(0.06f, 0.06f, 0.02f), Palette.Hazard);
        k.Light(new Vector3(1.16f, 0.95f, z1 + 0.28f), new Color(1f, 0.5f, 0.18f), 1.6f, 2.0f);

        // Roof: chequer plate, a louvred heat exhaust, a terminal box and cable glands.
        k.Slab(x0 + 0.03f, z0 + 0.03f, x1 - x0 - 0.06f, z1 - z0 - 0.06f, 0.015f, KerogenRefineryPlate, y1 + 0.04f);
        k.Slab(0.9f, 1.62f, 0.3f, 0.36f, 0.1f, Palette.DarkIron, y1 + 0.04f);
        k.Vent(new Vector3(1.05f, y1 + 0.1f, 1.99f), 0.26f, 0.08f, Vector3.Back, Palette.Steel);
        k.Slab(1.24f, 1.96f, 0.2f, 0.3f, 0.14f, KerogenRefineryGrey, y1 + 0.04f);
        k.Rivets(new Vector3(1.27f, y1 + 0.18f, 2.0f), new Vector3(1.41f, y1 + 0.18f, 2.0f), 3, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(1.27f, y1 + 0.18f, 2.22f), new Vector3(1.41f, y1 + 0.18f, 2.22f), 3, 0.022f, Palette.Steel);
        k.Clutter(0.88f, 1.6f, 0.3f, 0.12f, y1 + 0.04f, 31, 2, KerogenRefineryGrey);
    }

    /// <summary>The feed head at the west end: hopper full of crude kerogen, an inlet chute from the west, a ladder.</summary>
    private static void KerogenRefineryFeed(Kit k)
    {
        const float x0 = 0.04f, x1 = 0.36f, z0 = 1.58f, z1 = 2.32f;
        k.Slab(x0 - 0.02f, z0 - 0.02f, x1 - x0 + 0.04f, z1 - z0 + 0.04f, 0.06f, Palette.Concrete);
        k.Bevel(x0, z0, x1 - x0, z1 - z0, 0.96f, 0.05f, KerogenRefineryGrey, 0.06f);
        k.Slab(x0 - 0.015f, z0 - 0.015f, x1 - x0 + 0.03f, z1 - z0 + 0.03f, 0.04f, Palette.DarkIron, 1.0f);
        k.Rivets(new Vector3(x0 + 0.04f, 0.5f, z1 + 0.012f), new Vector3(x1 - 0.04f, 0.5f, z1 + 0.012f), 4, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(x0 + 0.04f, 0.94f, z1 + 0.012f), new Vector3(x1 - 0.04f, 0.94f, z1 + 0.012f), 4, 0.022f, Palette.Steel);
        k.Ring(new Vector3(x1 + 0.02f, KerogenRefineryDrumAt.Y + 0.03f, KerogenRefineryDrumAt.Z), 0.34f, 0.4f, Palette.Iron, Roll(Mathf.Pi / 2));

        // Access door and a gauge on the south face.
        k.Box(new Vector3(0.2f, 0.32f, z1 + 0.01f), new Vector3(0.18f, 0.36f, 0.02f), Palette.DarkIron);
        k.Box(new Vector3(0.27f, 0.32f, z1 + 0.025f), new Vector3(0.022f, 0.08f, 0.022f), Palette.Steel);
        k.Gauge(new Vector3(0.2f, 0.62f, z1 + 0.03f));

        // The hopper: an open riveted bin on the feed head, heaped with crude kerogen.
        const float hy = 1.04f, hh = 0.3f;
        k.Slab(0.03f, 1.68f, 0.4f, 0.035f, hh, Palette.Oxide, hy);
        k.Slab(0.03f, 2.125f, 0.4f, 0.035f, hh, Palette.Oxide, hy);
        k.Slab(0.03f, 1.68f, 0.035f, 0.48f, hh, Palette.Oxide, hy);
        k.Slab(0.395f, 1.68f, 0.035f, 0.48f, hh, Palette.Oxide, hy);
        k.Slab(0.02f, 2.115f, 0.42f, 0.055f, 0.03f, Palette.Steel, hy + hh);
        k.Slab(0.02f, 1.67f, 0.42f, 0.055f, 0.03f, Palette.Steel, hy + hh);
        k.Rivets(new Vector3(0.07f, hy + 0.15f, 2.165f), new Vector3(0.39f, hy + 0.15f, 2.165f), 4, 0.022f, Palette.Steel);
        Material crude = Palette.Paint(new Color(0.17f, 0.14f, 0.1f), 0.35f, 0.35f);
        foreach ((float x, float z, float r) in new[] { (0.14f, 1.82f, 0.08f), (0.28f, 1.86f, 0.07f), (0.12f, 1.98f, 0.07f), (0.24f, 2.0f, 0.08f), (0.33f, 2.05f, 0.05f), (0.2f, 1.76f, 0.06f), (0.34f, 1.76f, 0.05f), (0.1f, 2.07f, 0.05f) })
        {
            k.Ball(new Vector3(x, hy + 0.2f, z), r, crude);
        }

        // Inlet chute sloping in from the west edge.
        k.Box(new Vector3(0.05f, hy + hh + 0.02f, 1.92f), new Vector3(0.14f, 0.035f, 0.2f), Palette.Iron, Roll(-0.35f));
        k.Box(new Vector3(0.05f, hy + hh + 0.06f, 1.82f), new Vector3(0.14f, 0.07f, 0.022f), Palette.DarkIron, Roll(-0.35f));
        k.Box(new Vector3(0.05f, hy + hh + 0.06f, 2.02f), new Vector3(0.14f, 0.07f, 0.022f), Palette.DarkIron, Roll(-0.35f));

        // Ladder up the south side to the hopper.
        k.Ladder(new Vector3(0.32f, 0.06f, z1 + 0.05f), new Vector3(0.32f, 1.38f, z1 + 0.05f), Vector3.Back, Palette.Yellow);
    }

    /// <summary>The discharge hood at the east end: vapour off-take up to the column, spent shale chute down to a skip.</summary>
    private static void KerogenRefineryDischarge(Kit k)
    {
        const float x0 = 2.27f, x1 = 2.62f, z0 = 1.58f, z1 = 2.3f;
        k.Slab(x0 - 0.02f, z0 - 0.02f, x1 - x0 + 0.04f, z1 - z0 + 0.04f, 0.06f, Palette.Concrete);
        k.Bevel(x0, z0, x1 - x0, z1 - z0, 0.86f, 0.06f, Palette.Oxide, 0.06f);
        k.Cyl(new Vector3(2.44f, 0.92f, 1.94f), 0.3f, 0.16f, Palette.Oxide, 0.12f, 4);
        k.Ring(new Vector3(x0 - 0.02f, KerogenRefineryDrumAt.Y - 0.04f, KerogenRefineryDrumAt.Z), 0.34f, 0.4f, Palette.Iron, Roll(Mathf.Pi / 2));
        k.Rivets(new Vector3(x0 + 0.05f, 0.86f, z1 + 0.012f), new Vector3(x1 - 0.05f, 0.86f, z1 + 0.012f), 4, 0.022f, Palette.Steel);
        k.Box(new Vector3(2.44f, 0.55f, z1 + 0.01f), new Vector3(0.22f, 0.26f, 0.02f), Palette.DarkIron);
        k.Box(new Vector3(2.44f, 0.6f, z1 + 0.025f), new Vector3(0.12f, 0.07f, 0.02f), Palette.Fire(2.6f));
        k.Box(new Vector3(2.44f, 0.6f, z1 + 0.035f), new Vector3(0.022f, 0.09f, 0.022f), Palette.DarkIron);
        k.Light(new Vector3(2.44f, 0.6f, z1 + 0.2f), new Color(1f, 0.5f, 0.18f), 0.9f, 0.9f);
        k.BoltCircle(new Vector3(2.44f, 1.08f, 1.94f), 0.1f, 6, Palette.Steel);

        // Vapour off-take: from the hood top up and north into the column's side.
        k.Pipe(0.06f, KerogenRefineryGrey, new Vector3(2.44f, 1.08f, 1.94f), new Vector3(2.44f, 1.3f, 1.94f), new Vector3(2.44f, 1.3f, 1.2f), new Vector3(2.4f, 1.3f, 1.02f));
        k.Valve(new Vector3(2.44f, 1.36f, 1.6f), Palette.Oxide);

        // Spent-shale chute sloping south into a steel skip.
        k.Box(new Vector3(2.62f, 0.4f, 2.42f), new Vector3(0.16f, 0.05f, 0.34f), Palette.Iron, Pitch(0.5f));
        k.Box(new Vector3(2.55f, 0.43f, 2.42f), new Vector3(0.02f, 0.1f, 0.32f), Palette.DarkIron, Pitch(0.5f));
        k.Box(new Vector3(2.69f, 0.43f, 2.42f), new Vector3(0.02f, 0.1f, 0.32f), Palette.DarkIron, Pitch(0.5f));
        k.Slab(2.4f, 2.52f, 0.52f, 0.42f, 0.3f, Palette.Rust);
        k.Slab(2.38f, 2.5f, 0.56f, 0.46f, 0.035f, Palette.DarkIron, 0.3f);
        Material spent = Palette.Paint(new Color(0.36f, 0.33f, 0.29f), 0f, 0.95f);
        foreach ((float x, float z, float r) in new[] { (2.55f, 2.68f, 0.08f), (2.68f, 2.75f, 0.09f), (2.8f, 2.66f, 0.06f), (2.6f, 2.82f, 0.06f), (2.76f, 2.84f, 0.05f) })
        {
            k.Ball(new Vector3(x, 0.28f, z), r, spent);
        }

        k.Rivets(new Vector3(2.44f, 0.26f, 2.945f), new Vector3(2.88f, 0.26f, 2.945f), 5, 0.022f, Palette.Steel);
    }

    /// <summary>The drive: pinion on the girth gear, gearbox, electric motor with a turning fan, under a hazard guard.</summary>
    private static void KerogenRefineryDrive(Kit k)
    {
        Vector3 pin = new Vector3(1.72f, 0.36f, 2.42f);
        k.Slab(1.6f, 2.28f, 0.66f, 0.3f, 0.08f, Palette.Concrete);
        k.Slab(1.84f, 2.32f, 0.38f, 0.22f, 0.12f, Palette.DarkIron, 0.08f);

        // Pinion, six turns per loop against the girth gear.
        Kit p = k.Group(pin, Pitch(-k.Spin * 6));
        p.Rod(new Vector3(-0.04f, 0, 0), new Vector3(0.04f, 0, 0), 0.07f, Palette.Steel, 12);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Tau / 8;
            p.Box(new Vector3(0, Mathf.Cos(a) * 0.085f, Mathf.Sin(a) * 0.085f), new Vector3(0.08f, 0.03f, 0.03f), Palette.DarkIron, Pitch(-a));
        }

        k.Rod(pin, pin + new Vector3(0.18f, 0, 0), 0.025f, Palette.Steel, 10);

        // Gearbox, coupling, motor and its fan cowl.
        k.Box(new Vector3(1.93f, 0.33f, pin.Z), new Vector3(0.16f, 0.22f, 0.2f), KerogenRefineryGrey);
        k.Rivets(new Vector3(1.87f, 0.45f, pin.Z + 0.1f), new Vector3(1.99f, 0.45f, pin.Z + 0.1f), 3, 0.022f, Palette.Steel);
        k.Rod(new Vector3(2.01f, 0.3f, pin.Z), new Vector3(2.06f, 0.3f, pin.Z), 0.06f, Palette.Yellow, 12);
        k.Rod(new Vector3(2.06f, 0.3f, pin.Z), new Vector3(2.26f, 0.3f, pin.Z), 0.1f, KerogenRefineryGrey, 18);
        for (int i = 0; i < 4; i++)
        {
            k.Ring(new Vector3(2.1f + (i * 0.045f), 0.3f, pin.Z), 0.095f, 0.115f, Palette.DarkIron, Roll(Mathf.Pi / 2));
        }

        k.Rod(new Vector3(2.26f, 0.3f, pin.Z), new Vector3(2.32f, 0.3f, pin.Z), 0.085f, Palette.DarkIron, 14);
        Kit fan = k.Group(new Vector3(2.33f, 0.3f, pin.Z), Pitch(k.Spin * 6));
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            fan.Box(new Vector3(0, Mathf.Cos(a) * 0.04f, Mathf.Sin(a) * 0.04f), new Vector3(0.02f, 0.07f, 0.03f), Palette.Steel, Pitch(-a));
        }

        k.Box(new Vector3(2.16f, 0.32f, pin.Z + 0.12f), new Vector3(0.08f, 0.1f, 0.04f), Palette.DarkIron);

        // Hazard guard arching over the pinion and the gear mesh.
        k.Box(new Vector3(1.72f, 0.56f, 2.47f), new Vector3(0.2f, 0.03f, 0.18f), Palette.Hazard, Pitch(0.5f));
        k.Box(new Vector3(1.72f, 0.38f, 2.57f), new Vector3(0.2f, 0.26f, 0.025f), Palette.Hazard);
        k.Rod(new Vector3(1.64f, 0.08f, 2.56f), new Vector3(1.64f, 0.5f, 2.56f), 0.015f, Palette.DarkIron, 5);
        k.Rod(new Vector3(1.8f, 0.08f, 2.56f), new Vector3(1.8f, 0.5f, 2.56f), 0.015f, Palette.DarkIron, 5);
    }

    /// <summary>The fractionating column: a tall grey tower with tray bands, manways, a railed platform and ladders.</summary>
    private static void KerogenRefineryColumn(Kit k)
    {
        Vector3 b = new Vector3(2.38f, 0, 0.72f);
        const float r = 0.27f, top = 2.55f;
        k.Cyl(b, r + 0.14f, 0.1f, Palette.Concrete, r + 0.1f, 8);
        k.BoltCircle(b + new Vector3(0, 0.1f, 0), r + 0.06f, 10, Palette.Steel);
        k.Cyl(b + new Vector3(0, 0.1f, 0), r + 0.02f, 0.18f, Palette.DarkIron, r, 24);
        k.Cyl(b + new Vector3(0, 0.28f, 0), r, top - 0.28f, KerogenRefineryClad, -1, 24);
        for (float y = 0.5f; y < top - 0.1f; y += 0.36f)
        {
            k.Cyl(b + new Vector3(0, y, 0), r + 0.018f, 0.035f, Palette.Steel, -1, 24);
        }

        k.Ball(b + new Vector3(0, top, 0), r, KerogenRefineryClad, true);
        k.Cyl(b + new Vector3(0, top + 0.2f, 0), 0.05f, 0.1f, Palette.DarkIron, -1, 10);
        k.Valve(b + new Vector3(0.1f, top + 0.15f, 0.08f), Palette.Oxide);

        // Manways with bolt rings on the south-west face.
        foreach (float y in new[] { 0.62f, 1.9f })
        {
            Vector3 m = b + new Vector3(-0.12f, y, r - 0.02f);
            k.Rod(m, m + new Vector3(-0.04f, 0, 0.08f), 0.09f, Palette.DarkIron, 16);
            k.Rod(m + new Vector3(-0.04f, 0, 0.08f), m + new Vector3(-0.05f, 0, 0.11f), 0.11f, KerogenRefineryGrey, 16);
        }

        // Thermometer wells and a gauge up the south face.
        foreach (float y in new[] { 0.95f, 1.3f, 2.2f })
        {
            k.Rod(b + new Vector3(0.12f, y, r - 0.03f), b + new Vector3(0.14f, y, r + 0.08f), 0.022f, Palette.Copper, 8);
        }

        k.Gauge(b + new Vector3(0.18f, 1.05f, r + 0.02f));

        // Platform with grating, railing and a ladder from the ground.
        const float py = 1.5f, pr = 0.5f;
        k.Cyl(b + new Vector3(0, py, 0), pr, 0.035f, Palette.DarkIron, -1, 20);
        k.Ring(b + new Vector3(0, py + 0.28f, 0), pr - 0.02f, pr + 0.005f, Palette.Yellow);
        for (int i = 0; i < 10; i++)
        {
            float a = i * Mathf.Tau / 10;
            Vector3 at = b + new Vector3(Mathf.Cos(a) * (pr - 0.01f), py, Mathf.Sin(a) * (pr - 0.01f));
            k.Rod(at, at + new Vector3(0, 0.28f, 0), 0.012f, Palette.Yellow, 5);
            k.Rod(at + new Vector3(0, -0.01f, 0), b + new Vector3(Mathf.Cos(a) * r, py - 0.22f, Mathf.Sin(a) * r), 0.012f, Palette.DarkIron, 4);
        }

        k.Ladder(b + new Vector3(0.26f, 0.1f, 0.46f), b + new Vector3(0.26f, py, 0.46f), Vector3.Back, Palette.Yellow);
        k.Ladder(b + new Vector3(-0.15f, py, r + 0.07f), b + new Vector3(-0.15f, top + 0.05f, r + 0.07f), Vector3.Back, Palette.DarkIron);

        // Bottoms draw-off with a valve down to the ground.
        k.Pipe(0.03f, Palette.DarkIron, b + new Vector3(-r, 0.4f, 0), b + new Vector3(-r - 0.16f, 0.4f, 0), b + new Vector3(-r - 0.16f, 0.12f, 0));
        k.Valve(b + new Vector3(-r - 0.1f, 0.44f, 0), Palette.Oxide);
    }

    /// <summary>The condenser: a horizontal shell-and-tube cooler on saddles, fed by the column overhead, with copper water lines.</summary>
    private static void KerogenRefineryCondenser(Kit k, Color accent)
    {
        Vector3 a = new Vector3(0.82f, 0.62f, 0.55f), b = new Vector3(1.9f, 0.62f, 0.55f);
        const float r = 0.19f;
        foreach (float x in new[] { 1.0f, 1.7f })
        {
            k.Slab(x - 0.12f, 0.35f, 0.24f, 0.4f, 0.08f, Palette.Concrete);
            k.Box(new Vector3(x, 0.3f, 0.55f), new Vector3(0.08f, 0.44f, 0.34f), Palette.DarkIron);
            k.Box(new Vector3(x, 0.45f, 0.55f), new Vector3(0.1f, 0.06f, 0.4f), Palette.Iron);
        }

        k.Rod(a, b, r, KerogenRefineryClad, 24);
        foreach (Vector3 end in new[] { a, b })
        {
            k.Rod(end - new Vector3(0.03f, 0, 0), end + new Vector3(0.03f, 0, 0), r + 0.03f, Palette.DarkIron, 24);
        }

        k.Ball(a - new Vector3(0.03f, 0, 0), r * 0.9f, KerogenRefineryGrey);
        k.Ball(b + new Vector3(0.03f, 0, 0), r * 0.9f, KerogenRefineryGrey);
        k.Rivets(new Vector3(0.95f, 0.62f + r, 0.55f), new Vector3(1.8f, 0.62f + r, 0.55f), 8, 0.022f, Palette.Steel);

        // Column overhead: from high on the column, over and down into the condenser's east end.
        k.Pipe(0.05f, KerogenRefineryGrey, new Vector3(2.13f, 2.3f, 0.66f), new Vector3(1.85f, 2.3f, 0.6f), new Vector3(1.85f, 0.82f, 0.6f));

        // Cooling water in and out on copper lines over the north edge.
        k.Pipe(0.03f, Palette.Copper, new Vector3(1.25f, 0.5f, 0.4f), new Vector3(1.25f, 0.1f, 0.3f), new Vector3(1.25f, 0.1f, 0.04f));
        k.Pipe(0.03f, Palette.Copper, new Vector3(1.48f, 0.56f, 0.38f), new Vector3(1.48f, 0.56f, 0.2f), new Vector3(1.48f, 0.1f, 0.2f), new Vector3(1.48f, 0.1f, 0.04f));
        k.Cyl(new Vector3(1.32f, 0.62f + r, 0.55f), 0.03f, 0.1f, Palette.Steel, -1, 8);
        k.Valve(new Vector3(1.32f, 0.62f + r + 0.1f, 0.55f), Palette.Oxide);

        // Product rundown in the accent colour: down from the condenser, along the trench under the drum.
        Material product = Palette.Paint(accent, 0.3f, 0.5f);
        k.Pipe(0.035f, product, new Vector3(1.1f, 0.62f - r, 0.62f), new Vector3(1.1f, 0.09f, 0.66f), new Vector3(1.1f, 0.09f, 2.62f), new Vector3(0.98f, 0.09f, 2.62f));
        k.Valve(new Vector3(1.1f, 0.3f, 0.7f), Palette.Oxide);
    }

    /// <summary>The off-gas flare: a thin guyed stack at the north-west with a knock-out pot and a pilot flame.</summary>
    private static void KerogenRefineryFlare(Kit k)
    {
        Vector3 b = new Vector3(0.35f, 0, 0.4f);
        const float top = 2.78f;
        k.Slab(b.X - 0.17f, b.Z - 0.17f, 0.34f, 0.34f, 0.08f, Palette.Concrete);
        k.Cyl(b + new Vector3(0, 0.08f, 0), 0.15f, 0.34f, KerogenRefineryGrey, -1, 18);
        k.Ball(b + new Vector3(0, 0.42f, 0), 0.15f, KerogenRefineryGrey, true);
        k.Rivets(b + new Vector3(-0.1f, 0.3f, 0.12f), b + new Vector3(0.1f, 0.3f, 0.12f), 3, 0.022f, Palette.Steel);
        k.Cyl(b + new Vector3(0, 0.5f, 0), 0.065f, top - 0.5f, Palette.DarkIron, 0.055f, 14);
        foreach (float y in new[] { 1.1f, 1.8f, 2.5f })
        {
            k.Cyl(b + new Vector3(0, y, 0), 0.075f, 0.035f, Palette.Iron, -1, 14);
        }

        k.Cyl(b + new Vector3(0, top, 0), 0.075f, 0.08f, Palette.Steel, 0.09f, 14);
        k.Cyl(b + new Vector3(0, top + 0.002f, 0), 0.05f, 0.08f, KerogenRefinerySoot, -1, 12);

        // Pilot flame, flickering four times per loop.
        float f = 0.8f + (0.25f * Mathf.Sin(k.Spin * 4));
        k.Cyl(b + new Vector3(0, top + 0.08f, 0), 0.05f, 0.1f * f, Palette.Fire(3f), 0.012f, 10);
        k.Cyl(b + new Vector3(0.01f, top + 0.08f, 0), 0.025f, 0.06f * f, Palette.Glow(new Color(1f, 0.85f, 0.5f), 3.5f), 0.005f, 8);
        k.Light(b + new Vector3(0, top + 0.15f, 0.1f), new Color(1f, 0.55f, 0.2f), 1.2f, 1.2f);

        // Guy wires to anchors.
        Vector3 collar = b + new Vector3(0, 2.2f, 0);
        foreach (Vector3 anchor in new[] { new Vector3(0.05f, 0, 0.05f), new Vector3(0.75f, 0, 0.08f), new Vector3(0.06f, 0, 1.2f) })
        {
            k.Rod(collar, anchor + new Vector3(0, 0.03f, 0), 0.01f, Palette.DarkIron, 4);
            k.Cyl(anchor, 0.03f, 0.04f, Palette.Steel, -1, 6);
        }

        // Off-gas line from the condenser's west end into the knock-out pot.
        k.Pipe(0.035f, KerogenRefineryGrey, new Vector3(0.79f, 0.62f, 0.55f), new Vector3(0.62f, 0.62f, 0.55f), new Vector3(0.62f, 0.32f, 0.45f), new Vector3(0.49f, 0.32f, 0.42f));
    }

    /// <summary>Two product receiver tanks at the south-west, banded in the accent colour, with sight glasses and a fill valve.</summary>
    private static void KerogenRefineryReceivers(Kit k, Color accent)
    {
        Material band = Palette.Paint(accent, 0.3f, 0.5f);
        foreach ((Vector3 at, float r, float h) in new[] { (new Vector3(0.42f, 0, 2.64f), 0.21f, 0.64f), (new Vector3(0.84f, 0, 2.72f), 0.15f, 0.48f) })
        {
            k.Cyl(at, r + 0.05f, 0.06f, Palette.Concrete, r + 0.03f, 10);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(at + new Vector3(s * r * 0.7f, 0.12f, 0), new Vector3(0.04f, 0.14f, 0.04f), Palette.DarkIron);
            }

            k.Cyl(at + new Vector3(0, 0.12f, 0), r, h - 0.12f, KerogenRefineryClad, -1, 22);
            k.Cyl(at + new Vector3(0, h * 0.55f, 0), r + 0.012f, 0.07f, band, -1, 22);
            k.Cyl(at + new Vector3(0, h, 0), r, 0.06f, Palette.DarkIron, r * 0.6f, 22);
            k.BoltCircle(at + new Vector3(0, h + 0.06f, 0), r * 0.45f, 6, Palette.Steel);
            k.Rod(at + new Vector3(r * 0.5f, 0.2f, r * 0.86f), at + new Vector3(r * 0.5f, h - 0.08f, r * 0.86f), 0.022f, Palette.ClearGlass, 8);
        }

        k.Pipe(0.03f, band, new Vector3(0.98f, 0.09f, 2.62f), new Vector3(0.98f, 0.4f, 2.62f), new Vector3(0.42f, 0.72f, 2.62f), new Vector3(0.42f, 0.66f, 2.62f));
        k.Valve(new Vector3(0.7f, 0.58f, 2.62f), Palette.Oxide);
    }

    /// <summary>The control cabinet: switchgear on a plinth, a running lamp, conduits to the muffle and the motor.</summary>
    private static void KerogenRefineryControl(Kit k, Color accent)
    {
        Material lamp = Palette.Glow(accent.Lightened(0.3f), ((int)(k.Phase * 16) % 8) < 5 ? 3.2f : 1.0f);
        k.Slab(1.34f, 2.6f, 0.26f, 0.26f, 0.05f, Palette.Concrete);
        k.Slab(1.37f, 2.62f, 0.2f, 0.2f, 0.52f, KerogenRefineryGrey, 0.05f);
        k.Slab(1.355f, 2.605f, 0.23f, 0.23f, 0.03f, Palette.DarkIron, 0.57f);
        k.Box(new Vector3(1.47f, 0.32f, 2.825f), new Vector3(0.16f, 0.38f, 0.015f), Palette.DarkIron);
        k.Box(new Vector3(1.52f, 0.32f, 2.835f), new Vector3(0.022f, 0.08f, 0.02f), Palette.Steel);
        k.Gauge(new Vector3(1.43f, 0.36f, 2.83f));
        k.Ball(new Vector3(1.47f, 0.64f, 2.72f), 0.035f, lamp);
        k.Cyl(new Vector3(1.47f, 0.6f, 2.72f), 0.04f, 0.025f, Palette.DarkIron, -1, 8);
        k.Light(new Vector3(1.47f, 0.7f, 2.84f), accent, 0.8f, 0.6f);

        // Conduits: up the muffle's east corner and across to the motor.
        k.Cable(new Vector3(1.42f, 0.57f, 2.64f), new Vector3(1.52f, 1.0f, 2.42f), 0.04f, Palette.Rubber);
        k.Cable(new Vector3(1.5f, 0.57f, 2.64f), new Vector3(1.55f, 0.9f, 2.42f), 0.03f, Palette.Rubber);
        k.Cable(new Vector3(1.57f, 0.2f, 2.72f), new Vector3(2.16f, 0.3f, 2.56f), 0.06f, Palette.Rubber);
    }
}
