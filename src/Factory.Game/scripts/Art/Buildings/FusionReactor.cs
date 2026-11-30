using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Fusion Reactor: a squat containment vessel girdled by upright copper field coils, a glass crown over the violet plasma ring, a beam injector, a cell magazine, a radiator spire and a generator hall.</summary>
    private static ModelDef FusionReactorModel => new("fusion-reactor", 4, 4, 3.0f, FusionReactorBuild, Frames: 16, Fps: 10, Glows: true, Reach: 1.4f, Puffs: [(new Vector3(3.3f, 2.85f, 0.62f), Emit.Vapor), (new Vector3(3.42f, 2.8f, 0.7f), Emit.Steam)]);

    /// <summary>Axis of the containment vessel.</summary>
    private static readonly Vector3 FusionReactorCore = new Vector3(1.55f, 0, 1.6f);

    /// <summary>Radius of the vessel's main wall.</summary>
    private const float FusionReactorVesselR = 0.8f;

    /// <summary>Bottom of the vessel (top of its legs).</summary>
    private const float FusionReactorBelly = 0.32f;

    /// <summary>Top of the vessel's main wall.</summary>
    private const float FusionReactorShoulder = 1.12f;

    /// <summary>Top of the vessel's lid, where the crown sits.</summary>
    private const float FusionReactorLid = 1.34f;

    /// <summary>Stellar-age hull: darker composite plate, worn bright at its edges.</summary>
    private static Material FusionReactorHull => Palette.Weathered(new Color(0.19f, 0.18f, 0.17f), 0.5f, 0.4f, rust: 0.05f, grime: 0.45f, streaks: 0.4f, wear: 0.8f, panel: 0.45f, wearColor: new Color(0.72f, 0.71f, 0.68f));

    /// <summary>Porcelain for the insulator stacks.</summary>
    private static Material FusionReactorPorcelain => Palette.Paint(new Color(0.86f, 0.83f, 0.76f), 0f, 0.3f);

    private static Material FusionReactorBlack => Palette.Paint(new Color(0.03f, 0.028f, 0.025f), 0, 1);

    /// <summary>The colour of the plasma.</summary>
    private static readonly Color FusionReactorPlasma = new Color(0.72f, 0.45f, 1.0f);

    private static void FusionReactorBuild(Kit k, Color accent)
    {
        FusionReactorLegs(k);
        FusionReactorVessel(k, accent);
        FusionReactorCoils(k);
        FusionReactorCrown(k, accent);
        FusionReactorRadiator(k, accent);
        FusionReactorGenerator(k, accent);
        FusionReactorInjector(k, accent);
        FusionReactorMagazine(k, accent);
        FusionReactorBooth(k, accent);
    }

    /// <summary>A lamp beat: true on the frames a lamp with this offset is lit.</summary>
    private static bool FusionReactorBlink(Kit k, int offset, int period = 8, int on = 2) => (((int)(k.Phase * 16) + offset) % period) < on;

    /// <summary>A point on a circle round the vessel axis.</summary>
    private static Vector3 FusionReactorAt(float a, float r, float y) => FusionReactorCore + new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);

    /// <summary>Eight braced box legs on concrete footings, with a ring girder under the vessel.</summary>
    private static void FusionReactorLegs(Kit k)
    {
        for (int i = 0; i < 8; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 8;
            Vector3 foot = FusionReactorAt(a, 0.78f, 0);
            k.Box(new Vector3(foot.X, 0.03f, foot.Z), new Vector3(0.24f, 0.06f, 0.24f), Palette.Concrete, Yaw(-a));
            k.Box(new Vector3(foot.X, 0.2f, foot.Z), new Vector3(0.12f, 0.28f, 0.1f), FusionReactorHull, Yaw(-a));

            // Gusset fin and anchor bolts.
            Vector3 g = FusionReactorAt(a, 0.86f, 0.12f);
            k.Box(g, new Vector3(0.1f, 0.12f, 0.03f), Palette.DarkIron, Yaw(-a));
            foreach (float s in new[] { -0.08f, 0.08f })
            {
                Vector3 b = FusionReactorAt(a + s, 0.9f, 0.06f);
                k.Cyl(b, 0.024f, 0.025f, Palette.Steel, -1, 6);
            }
        }

        k.Ring(FusionReactorCore + new Vector3(0, FusionReactorBelly + 0.02f, 0), 0.62f, 0.74f, Palette.DarkIron);
    }

    /// <summary>The vessel: a sixteen-sided dark hull drum with viewports onto the plasma, bolted seams, a sloped lid and a south access hatch.</summary>
    private static void FusionReactorVessel(Kit k, Color accent)
    {
        Vector3 c = FusionReactorCore;
        float r = FusionReactorVesselR;

        // Lower bowl and main wall.
        k.Cyl(c + new Vector3(0, FusionReactorBelly - 0.04f, 0), r - 0.22f, 0.2f, FusionReactorHull, r - 0.02f, 16);
        k.Cyl(c + new Vector3(0, FusionReactorBelly + 0.16f, 0), r, FusionReactorShoulder - FusionReactorBelly - 0.16f, FusionReactorHull, -1, 16);

        // Inner plasma glow, seen only through the viewports.
        k.Cyl(c + new Vector3(0, 0.66f, 0), r - 0.02f, 0.2f, Palette.Glow(FusionReactorPlasma, 1.6f), -1, 16);

        // Viewports: eight glass slots round the waist, each framed in steel.
        for (int i = 0; i < 8; i++)
        {
            float a = (i + 0.25f) * Mathf.Tau / 8;
            Vector3 at = FusionReactorAt(a, r + 0.005f, 0.76f);
            k.Box(at, new Vector3(0.05f, 0.24f, 0.26f), Palette.Steel, Yaw(-a));
            k.Box(FusionReactorAt(a, r + 0.02f, 0.76f), new Vector3(0.03f, 0.16f, 0.18f), FusionReactorBlack, Yaw(-a));
            k.Box(FusionReactorAt(a, r + 0.025f, 0.76f), new Vector3(0.02f, 0.1f, 0.14f), Palette.Glow(FusionReactorPlasma, 2.2f), Yaw(-a));
        }

        // Seam bands with bolt rows.
        foreach (float y in new[] { 0.56f, 0.97f })
        {
            k.Cyl(c + new Vector3(0, y, 0), r + 0.025f, 0.04f, Palette.DarkIron, -1, 16);
            for (int i = 0; i < 24; i++)
            {
                float a = i * Mathf.Tau / 24;
                k.Ball(FusionReactorAt(a, r + 0.04f, y + 0.02f), 0.022f, Palette.Steel);
            }
        }

        // Sloped lid with a polished rim, then a bolted crown collar.
        k.Cyl(c + new Vector3(0, FusionReactorShoulder, 0), r + 0.04f, 0.04f, Palette.Steel, -1, 16);
        k.Cyl(c + new Vector3(0, FusionReactorShoulder + 0.04f, 0), r, FusionReactorLid - FusionReactorShoulder - 0.04f, FusionReactorHull, 0.52f, 16);
        for (int i = 0; i < 16; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 16;
            k.Rod(FusionReactorAt(a, r - 0.02f, FusionReactorShoulder + 0.05f), FusionReactorAt(a, 0.54f, FusionReactorLid), 0.014f, i % 2 == 0 ? Palette.Steel : Palette.DarkIron, 5);
        }

        k.BoltCircle(c + new Vector3(0, FusionReactorShoulder + 0.04f, 0), r - 0.06f, 20, Palette.Steel);

        // Access hatch on the south face with hinge blocks, a locking wheel and a lamp over it.
        float ha = Mathf.Pi / 2;
        k.Box(FusionReactorAt(ha, r + 0.02f, 0.42f), new Vector3(0.03f, 0.34f, 0.34f), Palette.DarkIron, Yaw(-ha));
        k.Box(FusionReactorAt(ha, r + 0.04f, 0.42f), new Vector3(0.02f, 0.28f, 0.27f), FusionReactorHull, Yaw(-ha));
        k.Ring(FusionReactorAt(ha, r + 0.07f, 0.42f) + new Vector3(0.05f, 0, 0), 0.04f, 0.055f, Palette.Steel, Pitch(Mathf.Pi / 2));
        foreach (float y in new[] { 0.32f, 0.52f })
        {
            k.Box(FusionReactorAt(ha, r + 0.05f, y) + new Vector3(-0.15f, 0, 0), new Vector3(0.04f, 0.06f, 0.04f), Palette.Steel);
        }

        bool lit = FusionReactorBlink(k, 0, 8, 3);
        k.Box(FusionReactorAt(ha, r + 0.04f, 0.65f), new Vector3(0.1f, 0.04f, 0.03f), lit ? Palette.Glow(accent, 2.6f) : Palette.Dim(Palette.Glow(accent, 2.6f)));

        // Ladder up the south-west to the lid.
        float la = Mathf.Pi * 0.72f;
        k.Ladder(FusionReactorAt(la, r + 0.12f, 0.05f), FusionReactorAt(la, r + 0.12f, FusionReactorShoulder + 0.2f), new Vector3(Mathf.Cos(la), 0, Mathf.Sin(la)), Palette.Steel);

        k.Light(FusionReactorAt(Mathf.Pi / 2, r + 0.3f, 0.75f), FusionReactorPlasma, 1.2f, 0.4f);
    }

    /// <summary>Twelve upright copper field coils girdling the vessel, clamped in dark iron, between two horizontal ring coils.</summary>
    private static void FusionReactorCoils(Kit k)
    {
        Vector3 c = FusionReactorCore;
        for (int i = 0; i < 12; i++)
        {
            float a = i * Mathf.Tau / 12;
            Basis b = Yaw(-a) * Pitch(Mathf.Pi / 2) * Basis.FromScale(new Vector3(1, 1, 1.3f));
            k.Ring(FusionReactorAt(a, 0.86f, 0.76f), 0.3f, 0.37f, Palette.Copper, b);

            // Clamp blocks where the coil leaves the hull top and bottom, and an outer strap.
            k.Box(FusionReactorAt(a, 0.82f, 1.18f), new Vector3(0.12f, 0.06f, 0.09f), Palette.DarkIron, Yaw(-a));
            k.Box(FusionReactorAt(a, 0.82f, 0.34f), new Vector3(0.12f, 0.06f, 0.09f), Palette.DarkIron, Yaw(-a));
            k.Box(FusionReactorAt(a, 1.2f, 0.76f), new Vector3(0.05f, 0.14f, 0.1f), Palette.Hull, Yaw(-a));
            k.Ball(FusionReactorAt(a, 1.23f, 0.76f), 0.024f, Palette.Steel);
        }

        // Ring coils above and below the girdle.
        k.Ring(c + new Vector3(0, 1.0f, 0), 1.0f, 1.07f, Palette.Copper);
        k.Ring(c + new Vector3(0, 0.5f, 0), 1.06f, 1.13f, Palette.Copper);
        for (int i = 0; i < 12; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 12;
            k.Box(FusionReactorAt(a, 1.035f, 1.0f), new Vector3(0.08f, 0.08f, 0.05f), Palette.DarkIron, Yaw(-a));
            k.Box(FusionReactorAt(a, 1.095f, 0.5f), new Vector3(0.08f, 0.08f, 0.05f), Palette.DarkIron, Yaw(-a));
        }
    }

    /// <summary>The crown: a steel collar, a glass containment dome over the swirling plasma ring, and a ribbed cage holding a sensor spike.</summary>
    private static void FusionReactorCrown(Kit k, Color accent)
    {
        Vector3 c = FusionReactorCore + new Vector3(0, FusionReactorLid, 0);
        k.Cyl(c, 0.56f, 0.06f, Palette.Steel, 0.54f, 24);
        k.BoltCircle(c + new Vector3(0, 0.06f, 0), 0.5f, 16, Palette.DarkIron);
        k.Cyl(c + new Vector3(0, 0.06f, 0), 0.46f, 0.04f, FusionReactorBlack, -1, 24);

        // Plasma ring: a steady torus with bright knots chasing round it once a loop and a counter-swirl twice.
        Vector3 p = c + new Vector3(0, 0.16f, 0);
        k.Ring(p, 0.18f, 0.33f, Palette.Glow(FusionReactorPlasma, 2.4f));
        Kit knots = k.Group(p, Yaw(-k.Spin));
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                float a = (i * Mathf.Tau / 3) - (j * 0.16f);
                knots.Ball(new Vector3(Mathf.Cos(a) * 0.25f, 0.01f, Mathf.Sin(a) * 0.25f), 0.06f - (j * 0.008f), Palette.Glow(new Color(0.95f, 0.85f, 1f), 3.5f - (j * 0.5f)));
            }
        }

        // Central solenoid: a polished spindle wound in copper, rising through the ring to the cage.
        k.Cyl(c + new Vector3(0, 0.06f, 0), 0.06f, 0.44f, Palette.Steel, 0.05f, 12);
        for (int i = 0; i < 4; i++)
        {
            k.Cyl(c + new Vector3(0, 0.12f + (i * 0.08f), 0), 0.075f, 0.045f, Palette.Copper, -1, 12);
        }

        // Glass dome and a ribbed steel cage over it.
        k.Ball(c + new Vector3(0, 0.08f, 0), 0.44f, Palette.ClearGlass, true);
        for (int i = 0; i < 6; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 6;
            Vector3 prev = c + new Vector3(Mathf.Cos(a) * 0.46f, 0.08f, Mathf.Sin(a) * 0.46f);
            for (int s = 1; s <= 4; s++)
            {
                float t = s * Mathf.Pi / 2 / 4;
                float rr = Mathf.Cos(t) * 0.46f;
                Vector3 q = c + new Vector3(Mathf.Cos(a) * rr, 0.08f + (Mathf.Sin(t) * 0.46f), Mathf.Sin(a) * rr);
                k.Rod(prev, q, 0.016f, Palette.Steel, 6);
                prev = q;
            }
        }

        k.Ring(c + new Vector3(0, 0.34f, 0), 0.34f, 0.37f, Palette.Steel);
        k.Cyl(c + new Vector3(0, 0.5f, 0), 0.07f, 0.06f, Palette.DarkIron, 0.05f, 10);
        k.Rod(c + new Vector3(0, 0.56f, 0), c + new Vector3(0, 0.78f, 0), 0.014f, Palette.Steel, 6);
        k.Ball(c + new Vector3(0, 0.79f, 0), 0.03f, FusionReactorBlink(k, 3, 8, 2) ? Palette.Glow(accent, 3f) : Palette.Dim(Palette.Glow(accent, 3f)));

        float pulse = 0.5f + (0.5f * Mathf.Cos(k.Spin * 2));
        k.Light(p + new Vector3(0, 0.15f, 0.2f), FusionReactorPlasma, 1.6f, 0.5f + (0.3f * pulse));
    }

    /// <summary>The radiator spire in the north-east: a tapering finned heat-rejection tower on a base housing, coolant lines from the vessel and an exhaust fan on top.</summary>
    private static void FusionReactorRadiator(Kit k, Color accent)
    {
        Vector3 b = new Vector3(3.3f, 0, 0.66f);

        // Footings and base housing.
        foreach (Vector2 o in new[] { new Vector2(-0.38f, -0.38f), new Vector2(0.38f, -0.38f), new Vector2(-0.38f, 0.38f), new Vector2(0.38f, 0.38f) })
        {
            k.Slab(b.X + o.X - 0.1f, b.Z + o.Y - 0.1f, 0.2f, 0.2f, 0.05f, Palette.Concrete);
        }

        k.Bevel(b.X - 0.44f, b.Z - 0.44f, 0.88f, 0.88f, 0.42f, 0.1f, FusionReactorHull, 0.05f);
        k.Vent(new Vector3(b.X, 0.26f, b.Z + 0.445f), 0.5f, 0.22f, Vector3.Back, Palette.Steel);
        k.Rivets(new Vector3(b.X - 0.3f, 0.42f, b.Z + 0.45f), new Vector3(b.X + 0.3f, 0.42f, b.Z + 0.45f), 6, 0.022f, Palette.Steel);
        k.Slab(b.X - 0.46f, b.Z - 0.46f, 0.92f, 0.92f, 0.04f, Palette.Steel, 0.47f);

        // The spire: a dark core with twelve tall radiator fins standing out from it, tapering upward, banded by steel collars.
        const float y0 = 0.51f, y1 = 2.4f;
        k.Cyl(new Vector3(b.X, y0, b.Z), 0.17f, y1 - y0, FusionReactorHull, 0.13f, 12);
        for (int i = 0; i < 12; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 12;
            Vector3 lo = new Vector3(b.X + (Mathf.Cos(a) * 0.29f), y0, b.Z + (Mathf.Sin(a) * 0.29f));
            Vector3 hi = new Vector3(b.X + (Mathf.Cos(a) * 0.2f), y1, b.Z + (Mathf.Sin(a) * 0.2f));
            float lean = Mathf.Atan2(0.09f, y1 - y0);
            Basis fb = Yaw(-a) * Roll(lean);
            k.Box((lo + hi) / 2, new Vector3(0.2f, y1 - y0 + 0.02f, 0.025f), i % 3 == 0 ? Palette.Steel : Palette.DarkIron, fb);
            k.Box(((lo + hi) / 2) + new Vector3(Mathf.Cos(a) * 0.1f, 0, Mathf.Sin(a) * 0.1f), new Vector3(0.026f, y1 - y0 + 0.02f, 0.035f), Palette.Steel, fb);
        }

        foreach (float t in new[] { 0.0f, 0.33f, 0.66f })
        {
            float y = y0 + 0.08f + (t * (y1 - y0));
            float rr = Mathf.Lerp(0.4f, 0.31f, t);
            k.Ring(new Vector3(b.X, y, b.Z), rr - 0.03f, rr, FusionReactorHull);
            k.BoltCircle(new Vector3(b.X, y + 0.015f, b.Z), rr - 0.015f, 12, Palette.Steel);
        }

        // Exhaust head with a fan turning twice a loop under a guard ring.
        k.Cyl(new Vector3(b.X, y1, b.Z), 0.3f, 0.1f, FusionReactorHull, 0.28f, 20);
        k.Cyl(new Vector3(b.X, y1 + 0.1f, b.Z), 0.24f, 0.005f, FusionReactorBlack, -1, 20);
        Kit fan = k.Group(new Vector3(b.X, y1 + 0.06f, b.Z), Yaw(k.Spin * 2));
        fan.Cyl(Vector3.Zero, 0.05f, 0.06f, Palette.Steel, -1, 10);
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            fan.Box(new Vector3(Mathf.Cos(a) * 0.13f, 0.04f, Mathf.Sin(a) * 0.13f), new Vector3(0.2f, 0.02f, 0.07f), Palette.Steel, Yaw(-a) * Pitch(0.4f));
        }

        k.Ring(new Vector3(b.X, y1 + 0.11f, b.Z), 0.26f, 0.3f, Palette.Steel);
        k.Rod(new Vector3(b.X - 0.27f, y1 + 0.12f, b.Z), new Vector3(b.X + 0.27f, y1 + 0.12f, b.Z), 0.01f, Palette.Steel, 5);
        k.Rod(new Vector3(b.X, y1 + 0.12f, b.Z - 0.27f), new Vector3(b.X, y1 + 0.12f, b.Z + 0.27f), 0.01f, Palette.Steel, 5);

        // Aircraft beacon on a short arm.
        k.Rod(new Vector3(b.X + 0.28f, y1 + 0.05f, b.Z), new Vector3(b.X + 0.38f, y1 + 0.2f, b.Z), 0.012f, Palette.Steel, 5);
        k.Ball(new Vector3(b.X + 0.38f, y1 + 0.22f, b.Z), 0.035f, FusionReactorBlink(k, 5, 8, 2) ? Palette.Glow(accent, 3f) : Palette.Dim(Palette.Glow(accent, 3f)));

        // Hot and cold coolant lines from the vessel's north-east shoulder into the base housing.
        Vector3 v1 = FusionReactorAt(-0.6f, FusionReactorVesselR + 0.02f, 0.88f);
        k.Pipe(0.05f, Palette.Steel, v1, v1 + new Vector3(0.3f, 0, -0.12f), new Vector3(b.X - 0.44f, 0.88f, b.Z + 0.1f), new Vector3(b.X - 0.44f, 0.35f, b.Z + 0.1f));
        Vector3 v2 = FusionReactorAt(-0.35f, FusionReactorVesselR + 0.02f, 0.45f);
        k.Pipe(0.045f, Palette.Paint(new Color(0.42f, 0.2f, 0.4f), 0.3f, 0.5f), v2, new Vector3(b.X - 0.6f, 0.45f, v2.Z), new Vector3(b.X - 0.6f, 0.45f, b.Z + 0.3f), new Vector3(b.X - 0.44f, 0.45f, b.Z + 0.3f));
        k.Valve(new Vector3(b.X - 0.6f, 0.5f, b.Z + 0.6f), Palette.Steel);
        k.Gauge(new Vector3(b.X - 0.2f, 0.51f, b.Z + 0.36f));
    }

    /// <summary>The generator hall on the east: a dark hull housing that turns heat into power, with porcelain bushings carrying the output away.</summary>
    private static void FusionReactorGenerator(Kit k, Color accent)
    {
        const float x0 = 2.78f, z0 = 1.42f, w = 1.04f, d = 1.12f, h = 0.6f;
        foreach (float z in new[] { z0 + 0.12f, z0 + d - 0.12f })
        {
            k.Slab(x0 + 0.04f, z - 0.07f, w - 0.08f, 0.14f, 0.05f, Palette.Concrete);
        }

        k.Bevel(x0, z0, w, d, h, 0.1f, FusionReactorHull, 0.05f);
        k.Bevel(x0 + 0.03f, z0 + 0.03f, w - 0.06f, d - 0.06f, 0.04f, 0.08f, Palette.DarkIron, h + 0.05f);
        float top = h + 0.09f;

        // South face: vent, seam strips, status lamps.
        float sz = z0 + d;
        k.Vent(new Vector3(x0 + 0.32f, 0.35f, sz + 0.005f), 0.36f, 0.3f, Vector3.Back, Palette.Steel);
        foreach (float x in new[] { x0 + 0.58f, x0 + 0.9f })
        {
            k.Box(new Vector3(x, 0.35f, sz + 0.005f), new Vector3(0.04f, h - 0.1f, 0.02f), Palette.DarkIron);
            k.Rivets(new Vector3(x, 0.15f, sz + 0.02f), new Vector3(x, h - 0.02f, sz + 0.02f), 4, 0.022f, Palette.Steel);
        }

        k.Box(new Vector3(x0 + 0.74f, 0.45f, sz + 0.006f), new Vector3(0.24f, 0.09f, 0.015f), FusionReactorBlack);
        for (int i = 0; i < 3; i++)
        {
            bool lit = FusionReactorBlink(k, 8 - (i * 2), 8, 3);
            k.Box(new Vector3(x0 + 0.66f + (i * 0.08f), 0.45f, sz + 0.016f), new Vector3(0.045f, 0.045f, 0.02f), lit ? Palette.Glow(accent, 2.5f) : Palette.Dim(Palette.Glow(accent, 2.5f)));
        }

        k.Rivets(new Vector3(x0 + 0.15f, h + 0.02f, sz + 0.01f), new Vector3(x0 + w - 0.15f, h + 0.02f, sz + 0.01f), 7, 0.022f, Palette.Steel);

        // Roof: three porcelain bushing stacks on steel caps.
        for (int i = 0; i < 3; i++)
        {
            Vector3 at = new Vector3(x0 + 0.24f + (i * 0.28f), top, z0 + 0.36f);
            k.Cyl(at, 0.08f, 0.05f, Palette.Steel, 0.07f, 12);
            for (int s = 0; s < 5; s++)
            {
                k.Cyl(at + new Vector3(0, 0.05f + (s * 0.055f), 0), 0.065f, 0.025f, FusionReactorPorcelain, 0.05f, 14);
                k.Cyl(at + new Vector3(0, 0.075f + (s * 0.055f), 0), 0.035f, 0.03f, FusionReactorPorcelain, -1, 10);
            }

            k.Cyl(at + new Vector3(0, 0.33f, 0), 0.03f, 0.05f, Palette.Steel, 0.02f, 8);
        }

        // Bus bar across the bushing tops, and the output cable leaving east.
        k.Rod(new Vector3(x0 + 0.24f, top + 0.37f, z0 + 0.36f), new Vector3(x0 + 0.8f, top + 0.37f, z0 + 0.36f), 0.016f, Palette.Copper, 6);
        k.Cable(new Vector3(x0 + 0.8f, top + 0.37f, z0 + 0.36f), new Vector3(x0 + w + 0.08f, 0.2f, z0 + 0.3f), 0.06f, Palette.Rubber);

        // Converter drum lying east-west on saddles over the south half of the roof, ribbed and end-capped in polished steel.
        float dz = z0 + 0.84f, dyc = top + 0.17f;
        foreach (float x in new[] { x0 + 0.25f, x0 + 0.8f })
        {
            k.Box(new Vector3(x, top + 0.05f, dz), new Vector3(0.08f, 0.1f, 0.3f), Palette.DarkIron);
        }

        k.Rod(new Vector3(x0 + 0.12f, dyc, dz), new Vector3(x0 + w - 0.12f, dyc, dz), 0.15f, FusionReactorHull, 18);
        for (int i = 0; i < 6; i++)
        {
            float x = x0 + 0.2f + (i * 0.13f);
            k.Rod(new Vector3(x, dyc, dz), new Vector3(x + 0.03f, dyc, dz), 0.165f, i % 2 == 0 ? Palette.Steel : Palette.DarkIron, 18);
        }

        k.Rod(new Vector3(x0 + 0.08f, dyc, dz), new Vector3(x0 + 0.12f, dyc, dz), 0.12f, Palette.Steel, 18);
        k.Rod(new Vector3(x0 + w - 0.12f, dyc, dz), new Vector3(x0 + w - 0.08f, dyc, dz), 0.12f, Palette.Steel, 18);

        // Roof hatch and fittings, and the heat feed from the vessel's east side.
        k.Clutter(x0 + 0.1f, z0 + 0.12f, 0.2f, 0.15f, top, 11, 2, Palette.DarkIron);
        Vector3 v = FusionReactorAt(0.15f, FusionReactorVesselR + 0.02f, 0.62f);
        k.Pipe(0.07f, Palette.Steel, v, new Vector3(x0 + 0.02f, 0.62f, v.Z));
        k.Ring(new Vector3(x0 - 0.06f, 0.62f, v.Z), 0.07f, 0.1f, Palette.DarkIron, Roll(Mathf.Pi / 2));
    }

    /// <summary>The beam injector in the south-east: a long ion-beam barrel with focusing coils, aimed at the vessel from a source cabinet on a trestle.</summary>
    private static void FusionReactorInjector(Kit k, Color accent)
    {
        Vector3 src = new Vector3(3.45f, 0.6f, 3.45f);
        Vector3 port = FusionReactorAt(Mathf.Pi * 0.27f, FusionReactorVesselR, 0.66f);
        Vector3 dir = (port - src).Normalized();

        // Source cabinet on footings.
        k.Slab(src.X - 0.3f, src.Z - 0.28f, 0.6f, 0.56f, 0.05f, Palette.Concrete);
        k.Bevel(src.X - 0.26f, src.Z - 0.24f, 0.52f, 0.48f, 0.48f, 0.08f, FusionReactorHull, 0.05f);
        k.Slab(src.X - 0.27f, src.Z - 0.25f, 0.54f, 0.5f, 0.04f, Palette.Steel, 0.53f);
        for (int i = 0; i < 2; i++)
        {
            Vector3 at = new Vector3(src.X - 0.12f + (i * 0.22f), 0.57f, src.Z - 0.05f);
            k.Cyl(at, 0.06f, 0.04f, Palette.Steel, 0.05f, 10);
            for (int s = 0; s < 3; s++)
            {
                k.Cyl(at + new Vector3(0, 0.04f + (s * 0.05f), 0), 0.055f, 0.022f, FusionReactorPorcelain, 0.042f, 12);
                k.Cyl(at + new Vector3(0, 0.062f + (s * 0.05f), 0), 0.03f, 0.028f, FusionReactorPorcelain, -1, 10);
            }

            k.Cyl(at + new Vector3(0, 0.19f, 0), 0.025f, 0.04f, Palette.Steel, 0.018f, 8);
        }

        k.Clutter(src.X - 0.2f, src.Z + 0.1f, 0.36f, 0.1f, 0.57f, 5, 1, FusionReactorHull);
        k.Vent(new Vector3(src.X, 0.3f, src.Z + 0.245f), 0.32f, 0.2f, Vector3.Back, Palette.Steel);
        k.Rivets(new Vector3(src.X - 0.18f, 0.47f, src.Z + 0.25f), new Vector3(src.X + 0.18f, 0.47f, src.Z + 0.25f), 4, 0.022f, Palette.Steel);

        // The barrel.
        Vector3 a = src + (dir * 0.2f);
        Vector3 e = port + (dir * -0.02f);
        k.Rod(a, e, 0.1f, FusionReactorHull, 14);
        float len = a.DistanceTo(e);

        // Focusing coils and glowing beam windows that pulse toward the vessel twice a loop.
        int coils = 5;
        for (int i = 0; i < coils; i++)
        {
            float f = (i + 0.7f) / (coils + 0.5f);
            Vector3 at = a + (dir * f * len);
            k.Rod(at - (dir * 0.04f), at + (dir * 0.04f), 0.14f, Palette.Copper, 14);
            k.Rod(at + (dir * 0.05f), at + (dir * 0.07f), 0.115f, Palette.DarkIron, 14);
            float t = ((k.Phase * 2) - (i / (float)coils)) % 1f;
            if (t < 0)
            {
                t += 1;
            }

            Material win = t < 0.25f ? Palette.Glow(accent, 3f) : Palette.Dim(Palette.Glow(accent, 3f));
            k.Box(at + (dir * 0.13f) + new Vector3(0, 0.09f, 0), new Vector3(0.05f, 0.025f, 0.05f), win);
        }

        k.Rod(e - (dir * 0.06f), e, 0.15f, Palette.Steel, 16);
        k.BoltCircle(e + new Vector3(0, 0.0f, 0) - (dir * 0.08f) + new Vector3(0, 0.15f, 0), 0.06f, 4, Palette.DarkIron);

        // Trestle under the barrel.
        Vector3 mid = a + (dir * len * 0.45f);
        foreach (float s in new[] { -0.14f, 0.14f })
        {
            Vector3 side = new Vector3(-dir.Z, 0, dir.X) * s;
            k.Rod(new Vector3(mid.X + side.X, 0.04f, mid.Z + side.Z), mid + new Vector3(0, -0.08f, 0), 0.022f, Palette.DarkIron, 6);
            k.Slab(mid.X + side.X - 0.06f, mid.Z + side.Z - 0.06f, 0.12f, 0.12f, 0.04f, Palette.Concrete);
        }

        k.Box(mid + new Vector3(0, -0.1f, 0), new Vector3(0.12f, 0.04f, 0.12f), FusionReactorHull);

        // Power cable from the generator to the source cabinet.
        k.Cable(new Vector3(3.4f, 0.3f, 2.55f), new Vector3(src.X, 0.4f, src.Z - 0.24f), 0.1f, Palette.Rubber);
    }

    /// <summary>The cell magazine in the south-west: a rotary drum of fusion cells under a glass hood, feeding the vessel through a loading tube.</summary>
    private static void FusionReactorMagazine(Kit k, Color accent)
    {
        Vector3 m = new Vector3(0.62f, 0, 3.35f);

        // Skid base on footings.
        foreach (float x in new[] { m.X - 0.32f, m.X + 0.22f })
        {
            k.Slab(x, m.Z - 0.36f, 0.12f, 0.72f, 0.05f, Palette.Concrete);
        }

        k.Bevel(m.X - 0.4f, m.Z - 0.4f, 0.8f, 0.8f, 0.16f, 0.12f, FusionReactorHull, 0.05f);
        k.Rivets(new Vector3(m.X - 0.25f, 0.18f, m.Z + 0.41f), new Vector3(m.X + 0.25f, 0.18f, m.Z + 0.41f), 5, 0.022f, Palette.Steel);
        k.Box(new Vector3(m.X, 0.12f, m.Z + 0.405f), new Vector3(0.6f, 0.06f, 0.01f), Palette.Hazard);

        // Rotary drum of six cells: one full turn a loop.
        float dy = 0.21f;
        k.Cyl(new Vector3(m.X, dy, m.Z), 0.34f, 0.04f, Palette.Steel, -1, 24);
        Kit drum = k.Group(new Vector3(m.X, dy + 0.04f, m.Z), Yaw(-k.Spin));
        drum.Cyl(Vector3.Zero, 0.08f, 0.3f, Palette.DarkIron, -1, 12);
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.Tau / 6;
            Vector3 cell = new Vector3(Mathf.Cos(a) * 0.22f, 0, Mathf.Sin(a) * 0.22f);
            drum.Cyl(cell, 0.065f, 0.04f, Palette.Steel, -1, 10);
            drum.Cyl(cell + new Vector3(0, 0.1f, 0), 0.042f, 0.05f, Palette.Glow(accent, 0.8f), -1, 10);
            drum.Cyl(cell + new Vector3(0, 0.04f, 0), 0.04f, 0.18f, Palette.DarkIron, -1, 10);
            drum.Cyl(cell + new Vector3(0, 0.04f, 0), 0.055f, 0.18f, Palette.ClearGlass, -1, 10);
            drum.Cyl(cell + new Vector3(0, 0.22f, 0), 0.06f, 0.04f, Palette.Steel, 0.04f, 10);
        }

        // Hood: a dark top ring on four posts with a glass skirt.
        float hy = dy + 0.36f;
        for (int i = 0; i < 4; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 4;
            Vector3 post = new Vector3(m.X + (Mathf.Cos(a) * 0.33f), dy, m.Z + (Mathf.Sin(a) * 0.33f));
            k.Rod(post, post + new Vector3(0, 0.36f, 0), 0.022f, FusionReactorHull, 6);
        }

        k.Ring(new Vector3(m.X, hy, m.Z), 0.3f, 0.37f, FusionReactorHull);
        k.Cyl(new Vector3(m.X, hy - 0.02f, m.Z), 0.12f, 0.1f, FusionReactorHull, 0.08f, 12);
        k.Cyl(new Vector3(m.X, hy + 0.08f, m.Z), 0.05f, 0.04f, Palette.Steel, -1, 8);
        k.Light(new Vector3(m.X, 0.4f, m.Z + 0.3f), accent, 0.5f, 0.08f);

        // Loading tube up into the vessel's south-west port.
        Vector3 vp = FusionReactorAt(Mathf.Pi * 0.62f, FusionReactorVesselR + 0.02f, 0.5f);
        k.Pipe(0.06f, Palette.Steel, new Vector3(m.X + 0.1f, hy, m.Z - 0.25f), new Vector3(m.X + 0.1f, 0.62f, m.Z - 0.5f), vp);
        k.Gauge(new Vector3(m.X + 0.3f, 0.21f, m.Z + 0.3f));
    }

    /// <summary>The control booth on the south side: a small dark cabin with a lit screen window, a pale replaced panel, a railed roof and an aerial.</summary>
    private static void FusionReactorBooth(Kit k, Color accent)
    {
        const float x0 = 1.68f, z0 = 3.08f, w = 0.62f, d = 0.48f, h = 0.48f;
        foreach (float x in new[] { x0 + 0.08f, x0 + w - 0.08f })
        {
            k.Slab(x - 0.06f, z0 + 0.02f, 0.12f, d - 0.04f, 0.05f, Palette.Concrete);
        }

        k.Bevel(x0, z0, w, d, h, 0.07f, FusionReactorHull, 0.05f);
        k.Bevel(x0 - 0.02f, z0 - 0.02f, w + 0.04f, d + 0.04f, 0.03f, 0.08f, Palette.Steel, h + 0.05f);
        k.Bevel(x0 + 0.03f, z0 + 0.03f, w - 0.06f, d - 0.06f, 0.02f, 0.05f, Palette.DarkIron, h + 0.07f);
        float sz = z0 + d;

        // Window band with two screens that flicker on alternate beats.
        k.Box(new Vector3(x0 + (w / 2), 0.38f, sz + 0.005f), new Vector3(w - 0.14f, 0.16f, 0.02f), Palette.Glass);
        float[] sw = [0.2f, 0.07f, 0.1f];
        float sx = x0 + 0.1f;
        for (int i = 0; i < 3; i++)
        {
            bool on = FusionReactorBlink(k, i * 3, 8, 5);
            k.Box(new Vector3(sx + (sw[i] / 2), 0.39f - (i * 0.02f), sz + 0.012f), new Vector3(sw[i], 0.1f - (i * 0.025f), 0.01f), on ? Palette.Glow(accent, 1.4f) : Palette.Dim(Palette.Glow(accent, 1.4f)));
            sx += sw[i] + 0.04f;
        }

        k.Box(new Vector3(x0 + (w / 2), 0.29f, sz + 0.01f), new Vector3(w - 0.1f, 0.025f, 0.03f), Palette.Steel);
        k.Rivets(new Vector3(x0 + 0.08f, 0.15f, sz + 0.01f), new Vector3(x0 + w - 0.08f, 0.15f, sz + 0.01f), 5, 0.022f, Palette.Steel);

        // A cleaner replaced panel on the west face, and a door on the east.
        k.Box(new Vector3(x0 - 0.005f, 0.3f, z0 + 0.25f), new Vector3(0.015f, 0.26f, 0.28f), Palette.Weathered(new Color(0.5f, 0.48f, 0.44f), 0.3f, 0.4f, rust: 0.02f, grime: 0.3f, streaks: 0.2f, wear: 0.5f, panel: 0.3f));
        k.Box(new Vector3(x0 + w + 0.005f, 0.28f, z0 + 0.25f), new Vector3(0.02f, 0.4f, 0.22f), Palette.DarkIron);
        k.Box(new Vector3(x0 + w + 0.02f, 0.3f, z0 + 0.33f), new Vector3(0.02f, 0.03f, 0.03f), Palette.Steel);

        // Roof: aerial and a small dish toward the vessel.
        float top = h + 0.09f;
        k.Clutter(x0 + 0.05f, z0 + 0.05f, 0.3f, 0.2f, top, 23, 2, Palette.DarkIron);
        k.Rod(new Vector3(x0 + w - 0.1f, top, z0 + 0.12f), new Vector3(x0 + w - 0.1f, top + 0.45f, z0 + 0.12f), 0.012f, Palette.Steel, 5);
        k.Ball(new Vector3(x0 + w - 0.1f, top + 0.46f, z0 + 0.12f), 0.025f, FusionReactorBlink(k, 2, 8, 2) ? Palette.Glow(accent, 3f) : Palette.Dim(Palette.Glow(accent, 3f)));
        k.Cyl(new Vector3(x0 + 0.45f, top, z0 + 0.32f), 0.03f, 0.08f, Palette.DarkIron, -1, 8);
        k.Cyl(new Vector3(x0 + 0.45f, top + 0.08f, z0 + 0.32f), 0.03f, 0.04f, Palette.Steel, 0.11f, 14);
        k.Light(new Vector3(x0 + 0.25f, 0.38f, sz + 0.06f), accent, 0.35f, 0.06f);

        // Signal cable from the booth to the vessel's base.
        k.Cable(new Vector3(x0 + 0.1f, 0.4f, z0), FusionReactorAt(Mathf.Pi * 0.4f, FusionReactorVesselR, 0.36f), 0.1f, Palette.Rubber);
    }
}
