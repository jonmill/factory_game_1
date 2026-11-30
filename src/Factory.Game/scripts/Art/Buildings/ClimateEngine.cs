using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Climate Engine: a planetary gyre, a violet plasma core in a glass sphere wound by a turning steel gimbal ring and a precessing field ring, held in a braced containment ring, with a sky lance of stacked field lenses, consumable loaders and amplifier bays.</summary>
    private static ModelDef ClimateEngineModel => new("climate-engine", 4, 4, 3.3f, ClimateEngineBuild, Frames: 16, Fps: 10, Glows: true, Reach: 1.4f, Puffs: [(new Vector3(3.4f, 3.25f, 0.6f), Emit.Vapor), (new Vector3(3.02f, 0.44f, 0.82f), Emit.Vapor), (new Vector3(3.78f, 0.44f, 0.82f), Emit.Vapor)]);

    /// <summary>Centre of the plasma core.</summary>
    private static readonly Vector3 ClimateEngineCore = new Vector3(1.75f, 1.45f, 1.95f);

    /// <summary>Radius of the turning gimbal ring (tube centre).</summary>
    private const float ClimateEngineGimbalR = 1.0f;

    /// <summary>Radius of the fixed containment ring (tube centre).</summary>
    private const float ClimateEngineHoopR = 1.24f;

    /// <summary>Foot of the sky lance.</summary>
    private static readonly Vector3 ClimateEngineLance = new Vector3(3.4f, 0, 0.6f);

    /// <summary>The stellar hull: a darker, harder composite than the clean age's.</summary>
    private static Material ClimateEngineHull => Palette.Weathered(new Color(0.16f, 0.152f, 0.142f), 0.55f, 0.4f, rust: 0.05f, grime: 0.45f, streaks: 0.4f, wear: 0.8f, panel: 0.45f, wearColor: new Color(0.7f, 0.69f, 0.66f));

    /// <summary>Polished steel for the rings, paler and less mirror-like than the kit steel so it reads against the ground.</summary>
    private static Material ClimateEnginePolished => Palette.Weathered(new Color(0.78f, 0.77f, 0.74f), 0.55f, 0.28f, rust: 0f, grime: 0.25f, streaks: 0.2f, wear: 0.3f);

    private static Material ClimateEngineBlack => Palette.Paint(new Color(0.03f, 0.028f, 0.025f), 0, 1);

    private static Material ClimateEnginePorcelain => Palette.Weathered(new Color(0.88f, 0.86f, 0.8f), 0.05f, 0.3f, rust: 0f, grime: 0.35f, streaks: 0.3f, wear: 0.2f);

    private static StandardMaterial3D ClimateEnginePlasma(float energy) => Palette.Glow(new Color(0.74f, 0.5f, 1f), energy);

    private static void ClimateEngineBuild(Kit k, Color accent)
    {
        ClimateEnginePedestal(k, accent);
        ClimateEngineHoop(k, accent);
        ClimateEngineCoreSphere(k, accent);
        ClimateEngineGimbal(k);
        ClimateEngineFieldRing(k, accent);
        ClimateEngineSkyLance(k, accent);
        ClimateEngineLoaders(k, accent);
        ClimateEngineAmplifiers(k, accent);
        ClimateEnginePower(k);
    }

    /// <summary>A lamp beat: true on the frames a lamp with this offset is lit.</summary>
    private static bool ClimateEngineBlink(Kit k, int offset, int period = 8, int on = 2) => (((int)(k.Phase * 16) + offset) % period) < on;

    /// <summary>The pedestal: a heavy chamfered drum on footings, with a copper-wound column rising to the core.</summary>
    private static void ClimateEnginePedestal(Kit k, Color accent)
    {
        Vector3 c = new Vector3(ClimateEngineCore.X, 0, ClimateEngineCore.Z);

        // Four footings under the drum, anchor bolts on each.
        for (int i = 0; i < 4; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 4;
            Vector3 f = c + new Vector3(Mathf.Cos(a) * 0.4f, 0, Mathf.Sin(a) * 0.4f);
            k.Slab(f.X - 0.12f, f.Z - 0.12f, 0.24f, 0.24f, 0.05f, Palette.Concrete);
            k.BoltCircle(f + new Vector3(0, 0.05f, 0), 0.08f, 4, Palette.Steel);
        }

        k.Cyl(c + new Vector3(0, 0.05f, 0), 0.52f, 0.1f, ClimateEngineHull, 0.5f, 32);
        k.Cyl(c + new Vector3(0, 0.15f, 0), 0.48f, 0.22f, Palette.HullDark, 0.44f, 32);
        k.Cyl(c + new Vector3(0, 0.37f, 0), 0.45f, 0.04f, Palette.Steel, 0.4f, 32);
        k.BoltCircle(c + new Vector3(0, 0.41f, 0), 0.36f, 16, Palette.DarkIron);

        // Hatches and ribs round the drum.
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Tau / 8;
            Vector3 at = c + new Vector3(Mathf.Cos(a) * 0.475f, 0.26f, Mathf.Sin(a) * 0.475f);
            k.Box(at, new Vector3(0.04f, 0.24f, 0.05f), ClimateEngineHull, Yaw(-a));
        }

        Vector3 hatch = c + new Vector3(-0.15f, 0.25f, 0.45f);
        k.Box(hatch, new Vector3(0.2f, 0.16f, 0.03f), ClimateEngineHull, Yaw(0.32f));
        k.Rivets(hatch + new Vector3(-0.08f, 0.06f, 0.03f), hatch + new Vector3(0.06f, 0.06f, 0.0f), 3, 0.022f, Palette.Steel);

        // The column: a steel shaft wound with copper coils.
        float y0 = 0.41f, y1 = ClimateEngineCore.Y - 0.3f;
        k.Cyl(c + new Vector3(0, y0, 0), 0.2f, 0.1f, ClimateEngineHull, 0.16f, 20);
        k.Cyl(c + new Vector3(0, y0, 0), 0.1f, y1 - y0, Palette.Steel, 0.09f, 16);
        for (float y = y0 + 0.16f; y < y1 - 0.05f; y += 0.075f)
        {
            k.Ring(c + new Vector3(0, y, 0), 0.08f, 0.15f, Palette.Copper);
        }

        k.Cyl(c + new Vector3(0, y1 - 0.04f, 0), 0.19f, 0.06f, ClimateEngineHull, 0.22f, 20);

        // Status lamp on the drum's south face.
        bool lit = ClimateEngineBlink(k, 0, 16, 8);
        k.Box(c + new Vector3(0.18f, 0.25f, 0.45f), new Vector3(0.05f, 0.05f, 0.03f), lit ? Palette.Glow(accent, 2.5f) : Palette.Dim(Palette.Glow(accent, 2.5f)), Yaw(-0.38f));
    }

    /// <summary>The containment hoop: a fixed ring round the core's equator on four raked legs, wound with copper field coils.</summary>
    private static void ClimateEngineHoop(Kit k, Color accent)
    {
        Vector3 c = ClimateEngineCore;
        float r = ClimateEngineHoopR;
        k.Ring(c, r - 0.06f, r + 0.06f, ClimateEngineHull);
        k.Ring(c + new Vector3(0, 0.05f, 0), r - 0.035f, r + 0.035f, ClimateEnginePolished);

        // Copper coil packs between the legs, dark clamps and indicators at the legs.
        for (int i = 0; i < 16; i++)
        {
            float a = i * Mathf.Tau / 16;
            Vector3 at = c + new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r);
            if (i % 4 == 2)
            {
                k.Box(at, new Vector3(0.22f, 0.22f, 0.24f), ClimateEngineHull, Yaw(-a));
                k.Box(at + new Vector3(0, 0.115f, 0), new Vector3(0.12f, 0.02f, 0.14f), Palette.Steel, Yaw(-a));
                for (int j = 0; j < 3; j++)
                {
                    k.Cyl(at + new Vector3(0, 0.125f + (j * 0.045f), 0), 0.045f, 0.04f, ClimateEnginePorcelain, 0.03f, 10);
                }

                k.Cyl(at + new Vector3(0, 0.26f, 0), 0.02f, 0.04f, Palette.Copper, -1, 6);
                bool lit = ClimateEngineBlink(k, i, 8, 3);
                Vector3 lamp = c + new Vector3(Mathf.Cos(a) * (r + 0.12f), 0.02f, Mathf.Sin(a) * (r + 0.12f));
                k.Box(lamp, new Vector3(0.025f, 0.06f, 0.06f), lit ? Palette.Glow(accent, 3f) : Palette.Dim(Palette.Glow(accent, 3f)), Yaw(-a));
            }
            else
            {
                k.Box(at, new Vector3(0.1f, 0.19f, 0.19f), Palette.Copper, Yaw(-a));
                k.Box(at, new Vector3(0.025f, 0.21f, 0.21f), ClimateEngineHull, Yaw(-a));
            }
        }

        // Maintenance ladder up the west side to a clamp platform on the hoop.
        k.Slab(0.28f, 1.8f, 0.16f, 0.3f, 0.04f, Palette.Concrete);
        k.Ladder(new Vector3(0.36f, 0.04f, 1.95f), new Vector3(0.36f, c.Y + 0.2f, 1.95f), Vector3.Left, Palette.Steel);
        k.Slab(0.32f, 1.8f, 0.3f, 0.3f, 0.03f, ClimateEngineHull, c.Y - 0.09f);
        k.Rivets(new Vector3(0.36f, c.Y - 0.06f, 2.08f), new Vector3(0.58f, c.Y - 0.06f, 2.08f), 3, 0.022f, Palette.Steel);
        k.Rod(new Vector3(0.34f, c.Y - 0.06f, 1.82f), new Vector3(0.34f, c.Y + 0.22f, 1.82f), 0.012f, Palette.Steel, 5);
        k.Rod(new Vector3(0.34f, c.Y - 0.06f, 2.08f), new Vector3(0.34f, c.Y + 0.22f, 2.08f), 0.012f, Palette.Steel, 5);
        k.Rod(new Vector3(0.34f, c.Y + 0.22f, 1.82f), new Vector3(0.34f, c.Y + 0.22f, 2.08f), 0.012f, Palette.Steel, 5);

        // Four raked legs from the clamps to footings, braced to the pedestal.
        for (int i = 0; i < 4; i++)
        {
            float a = ((i * 4) + 2) * Mathf.Tau / 16;
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 top = c + (dir * r) + new Vector3(0, -0.1f, 0);
            Vector3 foot = new Vector3(c.X, 0.05f, c.Z) + (dir * 1.5f);
            k.Slab(foot.X - 0.13f, foot.Z - 0.13f, 0.26f, 0.26f, 0.05f, Palette.Concrete);
            k.Cyl(foot, 0.09f, 0.08f, ClimateEngineHull, 0.07f, 12);
            k.BoltCircle(foot + new Vector3(0, 0.0f, 0), 0.11f, 6, Palette.Steel);
            k.Rod(foot + new Vector3(0, 0.06f, 0), top, 0.05f, ClimateEngineHull, 10);
            k.Rod(foot + new Vector3(0, 0.06f, 0) + new Vector3(dir.Z * 0.07f, 0, -dir.X * 0.07f), top, 0.018f, Palette.Steel, 6);

            // Brace back to the drum.
            Vector3 mid = foot.Lerp(top, 0.45f);
            k.Rod(mid, new Vector3(c.X, 0.3f, c.Z) + (dir * 0.46f), 0.025f, Palette.Steel, 6);
            k.Box(mid, new Vector3(0.09f, 0.06f, 0.09f), ClimateEngineHull, Yaw(-a));
        }
    }

    /// <summary>The core: violet plasma in a glass containment sphere, banded in steel, with an emitter spike on top.</summary>
    private static void ClimateEngineCoreSphere(Kit k, Color accent)
    {
        Vector3 c = ClimateEngineCore;
        float throb = 0.5f + (0.5f * Mathf.Cos(k.Spin * 4));
        k.Ball(c, 0.15f, Palette.Glow(new Color(0.96f, 0.92f, 1f), 4f + throb));
        k.Ball(c, 0.23f, ClimateEnginePlasma(2f + throb));
        k.Ball(c, 0.32f, Palette.ClearGlass);
        k.Ring(c + new Vector3(0, -0.24f, 0), 0.2f, 0.27f, Palette.Steel);
        k.Ring(c + new Vector3(0, 0.24f, 0), 0.2f, 0.27f, Palette.Steel);
        k.Ring(c, 0.3f, 0.35f, ClimateEngineHull);

        // Top cap and emitter spike with a mint field ring.
        k.Cyl(c + new Vector3(0, 0.28f, 0), 0.13f, 0.06f, ClimateEngineHull, 0.09f, 16);
        k.BoltCircle(c + new Vector3(0, 0.34f, 0), 0.1f, 8, Palette.Steel);
        k.Cyl(c + new Vector3(0, 0.34f, 0), 0.045f, 0.24f, Palette.Steel, 0.012f, 10);
        k.Ring(c + new Vector3(0, 0.43f, 0), 0.05f, 0.075f, Palette.Glow(accent, 1.5f + throb));

        k.Light(c + new Vector3(0, 0, 0.35f), new Color(0.74f, 0.5f, 1f), 1.6f, 0.8f + (0.5f * throb));
    }

    /// <summary>The gimbal: a vertical polished-steel ring yawing a half turn per loop about the column, carried on a bearing collar, with copper coil packs.</summary>
    private static void ClimateEngineGimbal(Kit k)
    {
        Vector3 c = ClimateEngineCore;
        float r = ClimateEngineGimbalR;
        Kit g = k.Group(c, Yaw(k.Spin * 0.5f));

        // The ring, as an arc in the XY plane open at the bottom where it meets the collar.
        const int segs = 30;
        float gap = 0.24f;
        Vector3 Arc(float t) => new Vector3(Mathf.Sin(t) * r, -Mathf.Cos(t) * r, 0);
        for (int i = 0; i < segs; i++)
        {
            float t0 = gap + (i * (Mathf.Tau - (2 * gap)) / segs);
            float t1 = gap + ((i + 1) * (Mathf.Tau - (2 * gap)) / segs);
            g.Rod(Arc(t0), Arc(t1), 0.07f, ClimateEnginePolished, 12);
        }

        // Bearing collar round the column and the two arms down to it.
        float cy = -r + 0.02f;
        g.Cyl(new Vector3(0, cy - 0.06f, 0), 0.2f, 0.12f, ClimateEngineHull, 0.18f, 20);
        g.BoltCircle(new Vector3(0, cy + 0.06f, 0), 0.15f, 8, Palette.Steel);
        foreach (int s in new[] { -1, 1 })
        {
            g.Rod(Arc(s * gap), new Vector3(s * 0.17f, cy, 0), 0.05f, ClimateEngineHull, 10);
        }

        // Top hub where the arc passes over the axis.
        g.Box(new Vector3(0, r, 0), new Vector3(0.16f, 0.12f, 0.14f), ClimateEngineHull);
        g.Cyl(new Vector3(0, r + 0.06f, 0), 0.05f, 0.08f, ClimateEnginePorcelain, 0.035f, 10);
        g.Ball(new Vector3(0, r + 0.15f, 0), 0.035f, Palette.Copper);
        g.Rivets(new Vector3(-0.05f, r + 0.065f, 0.0f), new Vector3(0.05f, r + 0.065f, 0.0f), 2, 0.022f, Palette.Steel);

        // Copper coil packs at ±45° and ±135° (symmetric under a half turn about the axis), dark clamps either side.
        foreach (float t in new[] { Mathf.Pi / 4, -Mathf.Pi / 4, 3 * Mathf.Pi / 4, -3 * Mathf.Pi / 4, Mathf.Pi / 2, -Mathf.Pi / 2 })
        {
            Vector3 p = Arc(Mathf.Pi + t);
            Basis b = new Basis(Vector3.Back, Mathf.Pi + t);
            bool side = Mathf.Abs(Mathf.Abs(t) - (Mathf.Pi / 2)) < 0.01f;
            if (side)
            {
                g.Box(p, new Vector3(0.2f, 0.18f, 0.16f), ClimateEngineHull, b);
                g.Box(p + (b * new Vector3(0, 0, 0.085f)), new Vector3(0.1f, 0.1f, 0.02f), Palette.Steel, b);
                continue;
            }

            g.Box(p, new Vector3(0.16f, 0.2f, 0.16f), Palette.Copper, b);
            g.Box(p + (b * new Vector3(0, 0.11f, 0)), new Vector3(0.2f, 0.03f, 0.2f), ClimateEngineHull, b);
            g.Box(p + (b * new Vector3(0, -0.11f, 0)), new Vector3(0.2f, 0.03f, 0.2f), ClimateEngineHull, b);
        }
    }

    /// <summary>The field ring: a tilted copper ring precessing a full turn the other way round the core, held by two spokes.</summary>
    private static void ClimateEngineFieldRing(Kit k, Color accent)
    {
        Vector3 c = ClimateEngineCore;
        const float r = 0.66f;
        Kit f = k.Group(c, Yaw(-k.Spin) * Roll(0.5f));
        f.Ring(Vector3.Zero, r - 0.04f, r + 0.04f, Palette.Copper);
        f.Ring(Vector3.Zero, r - 0.05f, r - 0.03f, ClimateEngineHull);

        foreach (int s in new[] { -1, 1 })
        {
            f.Rod(new Vector3(0, 0, s * 0.34f), new Vector3(0, 0, s * (r - 0.04f)), 0.025f, Palette.Steel, 8);
            f.Box(new Vector3(0, 0, s * r), new Vector3(0.12f, 0.1f, 0.1f), ClimateEngineHull);
        }

        // Field nodes: three mint emitter beads round the ring.
        for (int i = 0; i < 3; i++)
        {
            float a = (i + 0.25f) * Mathf.Tau / 3;
            f.Ball(new Vector3(Mathf.Cos(a) * r, 0.04f, Mathf.Sin(a) * r), 0.05f, Palette.Glow(accent, 3f));
        }
    }

    /// <summary>The sky lance in the north-east: a slender needle mast on a finned heat-sink skirt, carrying a stack of field lenses that throw the engine's work into the sky.</summary>
    private static void ClimateEngineSkyLance(Kit k, Color accent)
    {
        Vector3 b = ClimateEngineLance;

        // Pad and the wide heat-sink skirt: a low fluted cone with radial fins.
        k.Cyl(b, 0.52f, 0.05f, Palette.Concrete, 0.5f, 32);
        k.Cyl(b + new Vector3(0, 0.05f, 0), 0.44f, 0.06f, ClimateEngineHull, 0.42f, 32);
        k.BoltCircle(b + new Vector3(0, 0.11f, 0), 0.39f, 14, Palette.Steel);
        k.Cyl(b + new Vector3(0, 0.11f, 0), 0.35f, 0.26f, Palette.HullDark, 0.15f, 32);
        for (int i = 0; i < 20; i++)
        {
            float a = i * Mathf.Tau / 20;
            Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 lo = b + (d * 0.37f) + new Vector3(0, 0.11f, 0);
            Vector3 hi = b + (d * 0.16f) + new Vector3(0, 0.4f, 0);
            Vector3 mid = (lo + hi) / 2;
            float len = (hi - lo).Length();
            Basis fin = Yaw(-a) * new Basis(Vector3.Back, -Mathf.Atan2(0.29f, 0.21f));
            k.Box(mid + new Vector3(0, 0.03f, 0), new Vector3(len, 0.09f, 0.022f), Palette.Steel, fin);
        }

        // Atmospheric vent nozzles round the skirt, angled out and up, the mint ring under each mouth.
        for (int i = 0; i < 6; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 6;
            Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 root = b + (d * 0.26f) + new Vector3(0, 0.22f, 0);
            Vector3 mouth = b + (d * 0.44f) + new Vector3(0, 0.44f, 0);
            k.Rod(root, mouth, 0.04f, ClimateEngineHull, 10);
            k.Ring(mouth, 0.035f, 0.065f, Palette.Steel, new Basis(new Vector3(-d.Z, 0, d.X), -0.83f));
            k.Ball(mouth, 0.03f, Palette.Glow(accent, ClimateEngineBlink(k, i * 3, 8, 3) ? 3f : 1.2f));
        }

        // The needle: a segmented steel mast tapering to the tip, collars at each joint.
        float[] ys = [0.38f, 1.2f, 1.9f, 2.5f, 3.0f];
        float[] rs = [0.1f, 0.08f, 0.065f, 0.05f, 0.035f];
        for (int i = 0; i < ys.Length - 1; i++)
        {
            k.Cyl(b + new Vector3(0, ys[i], 0), rs[i], ys[i + 1] - ys[i], i % 2 == 0 ? Palette.Steel : ClimateEngineHull, rs[i + 1], 14);
            k.Cyl(b + new Vector3(0, ys[i + 1] - 0.03f, 0), rs[i + 1] + 0.03f, 0.06f, ClimateEngineHull, -1, 14);
        }

        k.Cyl(b + new Vector3(0, 0.36f, 0), 0.17f, 0.1f, ClimateEngineHull, 0.13f, 16);
        k.BoltCircle(b + new Vector3(0, 0.46f, 0), 0.11f, 8, Palette.Steel);

        // Three guy stays from the first collar down to anchors on the skirt rim.
        for (int i = 0; i < 3; i++)
        {
            float a = (i * Mathf.Tau / 3) + 0.3f;
            Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            k.Rod(b + new Vector3(0, 1.17f, 0) + (d * 0.1f), b + (d * 0.41f) + new Vector3(0, 0.12f, 0), 0.012f, Palette.Steel, 5);
            k.Box(b + (d * 0.41f) + new Vector3(0, 0.13f, 0), new Vector3(0.06f, 0.04f, 0.06f), ClimateEngineHull, Yaw(-a));
        }

        // The lens stack: glass discs in porcelain rims on spokes, a pulse climbing them once a loop.
        float[] ly = [1.35f, 1.85f, 2.3f, 2.68f];
        float[] lr = [0.34f, 0.28f, 0.22f, 0.16f];
        int climb = (int)(k.Phase * 16) / 4;
        for (int i = 0; i < ly.Length; i++)
        {
            Vector3 at = b + new Vector3(0, ly[i], 0);
            bool hot = i == climb;
            k.Cyl(at, lr[i], 0.025f, Palette.Glass, -1, 28);
            k.Cyl(at + new Vector3(0, 0.02f, 0), lr[i] * 0.45f, 0.014f, Palette.Glow(accent, hot ? 2.2f : 0.5f), -1, 24);
            k.Ring(at + new Vector3(0, 0.012f, 0), lr[i] - 0.012f, lr[i] + 0.028f, ClimateEnginePorcelain);
            k.Cyl(at - new Vector3(0, 0.04f, 0), rs[0] * 0.9f, 0.1f, ClimateEngineHull, -1, 12);
            for (int j = 0; j < 4; j++)
            {
                float a = ((j + 0.5f) * Mathf.Tau / 4) + (i * 0.4f);
                Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                k.Rod(at + (d * 0.05f) - new Vector3(0, 0.1f, 0), at + (d * (lr[i] - 0.01f)), 0.012f, Palette.Steel, 5);
            }

            if (hot)
            {
                k.Light(at + new Vector3(0, 0.05f, 0.2f), accent, 1.0f, 0.4f);
            }
        }

        // Tip: porcelain insulator, steel crown and a mint emitter bead.
        Vector3 tip = b + new Vector3(0, 3.0f, 0);
        for (int j = 0; j < 3; j++)
        {
            k.Cyl(tip + new Vector3(0, j * 0.045f, 0), 0.05f, 0.04f, ClimateEnginePorcelain, 0.035f, 10);
        }

        k.Ring(tip + new Vector3(0, 0.15f, 0), 0.05f, 0.08f, Palette.Steel);
        float throb = 0.5f + (0.5f * Mathf.Cos(k.Spin * 2));
        k.Ball(tip + new Vector3(0, 0.2f, 0), 0.055f, Palette.Glow(accent, 2.5f + (1.5f * throb)));
        k.Light(tip + new Vector3(0, 0.2f, 0.1f), accent, 1.2f, 0.3f + (0.25f * throb));

        // Ladder up the south side of the needle to the first lens.
        k.Ladder(b + new Vector3(0, 0.4f, 0.12f), b + new Vector3(0, 1.3f, 0.12f), Vector3.Back, Palette.Steel);

        // Field feeds from the pedestal to the skirt.
        foreach (float y in new[] { 0.18f, 0.3f })
        {
            k.Pipe(0.045f, Palette.Steel, new Vector3(2.2f, y, 1.75f + (y * 0.3f)), new Vector3(2.85f, y, 1.75f + (y * 0.3f)), new Vector3(2.85f, y, 1.2f), new Vector3(3.1f, y, 0.95f));
        }

        k.Valve(new Vector3(2.85f, 0.36f, 1.5f), Palette.Paint(new Color(0.35f, 0.5f, 0.6f), 0.3f, 0.5f));
    }

    /// <summary>The surge loaders on the south side: three sealed hoppers for the consumables, chuted into the pedestal.</summary>
    private static void ClimateEngineLoaders(Kit k, Color accent)
    {
        const float z = 3.45f;
        k.Slab(0.2f, z - 0.32f, 1.9f, 0.64f, 0.05f, Palette.Concrete);
        for (int i = 0; i < 3; i++)
        {
            float x = 0.55f + (i * 0.6f);
            Vector3 b = new Vector3(x, 0.05f, z);

            // Four legs, hopper body, pale lid, chute.
            foreach (Vector3 o in new[] { new Vector3(-0.17f, 0, -0.17f), new Vector3(0.17f, 0, -0.17f), new Vector3(-0.17f, 0, 0.17f), new Vector3(0.17f, 0, 0.17f) })
            {
                k.Rod(b + o, b + o + new Vector3(0, 0.3f, 0), 0.022f, Palette.Steel, 6);
            }

            k.Cyl(b + new Vector3(0, 0.12f, 0), 0.08f, 0.2f, ClimateEngineHull, 0.25f, 8);
            k.Bevel(x - 0.24f, z - 0.24f, 0.48f, 0.48f, 0.34f, 0.08f, ClimateEngineHull, 0.32f);
            k.Bevel(x - 0.2f, z - 0.2f, 0.4f, 0.4f, 0.03f, 0.06f, Palette.HullDark, 0.66f);
            k.Cyl(new Vector3(x, 0.69f, z), 0.13f, 0.025f, ClimateEnginePorcelain, 0.12f, 16);
            k.BoltCircle(new Vector3(x, 0.69f, z), 0.165f, 8, Palette.Steel);
            k.Cyl(new Vector3(x, 0.715f, z), 0.04f, 0.04f, Palette.Steel, -1, 10);
            k.Rivets(new Vector3(x - 0.18f, 0.62f, z + 0.245f), new Vector3(x + 0.18f, 0.62f, z + 0.245f), 4, 0.022f, Palette.Steel);

            // Level window with mint fill and a lamp.
            float level = 0.08f + (0.04f * i);
            k.Box(new Vector3(x - 0.08f, 0.47f, z + 0.245f), new Vector3(0.06f, 0.24f, 0.01f), ClimateEngineBlack);
            k.Box(new Vector3(x - 0.08f, 0.36f + (level / 2), z + 0.25f), new Vector3(0.04f, level, 0.01f), Palette.Glow(accent, 1.2f));
            bool lit = ClimateEngineBlink(k, 8 - (i * 3), 8, 3);
            k.Box(new Vector3(x + 0.1f, 0.5f, z + 0.25f), new Vector3(0.05f, 0.05f, 0.02f), lit ? Palette.Glow(accent, 2.5f) : Palette.Dim(Palette.Glow(accent, 2.5f)));

            // Chute north into the pedestal.
            k.Pipe(0.045f, Palette.Steel, new Vector3(x, 0.22f, z - 0.1f), new Vector3(x, 0.22f, 2.75f), new Vector3(1.75f + ((x - 1.15f) * 0.4f), 0.22f, 2.42f));
        }

        k.Light(new Vector3(1.15f, 0.5f, z + 0.4f), accent, 0.6f, 0.12f);
    }

    /// <summary>The amplifier bays on the east side: two Climate Amplifiers, glowing capsules in braced cradles, cabled to the pedestal.</summary>
    private static void ClimateEngineAmplifiers(Kit k, Color accent)
    {
        for (int i = 0; i < 2; i++)
        {
            Vector3 b = new Vector3(3.45f, 0.05f, 2.15f + (i * 0.62f));
            k.Slab(b.X - 0.25f, b.Z - 0.22f, 0.5f, 0.44f, 0.05f, Palette.Concrete, 0);
            k.Bevel(b.X - 0.2f, b.Z - 0.18f, 0.4f, 0.36f, 0.12f, 0.06f, ClimateEngineHull, 0.05f);
            k.Cyl(b + new Vector3(0, 0.12f, 0), 0.13f, 0.05f, Palette.Steel, -1, 16);
            k.Cyl(b + new Vector3(0, 0.17f, 0), 0.08f, 0.32f, Palette.Glow(accent, 1.1f + (ClimateEngineBlink(k, i * 4, 8, 4) ? 0.6f : 0)), -1, 12);
            k.Cyl(b + new Vector3(0, 0.17f, 0), 0.105f, 0.32f, Palette.ClearGlass, -1, 16);
            k.Ring(b + new Vector3(0, 0.27f, 0), 0.1f, 0.125f, ClimateEngineHull);
            k.Ring(b + new Vector3(0, 0.4f, 0), 0.1f, 0.125f, ClimateEngineHull);
            k.Cyl(b + new Vector3(0, 0.49f, 0), 0.12f, 0.06f, Palette.Steel, 0.09f, 16);
            k.Cyl(b + new Vector3(0, 0.55f, 0), 0.03f, 0.05f, Palette.Copper, -1, 8);

            // Cradle posts and top yoke.
            foreach (int s in new[] { -1, 1 })
            {
                k.Rod(b + new Vector3(s * 0.17f, 0.12f, 0), b + new Vector3(s * 0.17f, 0.56f, 0), 0.022f, ClimateEngineHull, 6);
            }

            k.Rod(b + new Vector3(-0.17f, 0.56f, 0), b + new Vector3(0.17f, 0.56f, 0), 0.02f, Palette.Steel, 6);
            k.Rivets(b + new Vector3(-0.15f, 0.12f, 0.185f), b + new Vector3(0.15f, 0.12f, 0.185f), 4, 0.022f, Palette.Steel);
            k.Cable(b + new Vector3(-0.2f, 0.1f, 0), new Vector3(2.2f, 0.3f, 2.05f + (i * 0.1f)), 0.08f, Palette.Rubber);
            k.Light(b + new Vector3(0, 0.35f, 0.2f), accent, 0.6f, 0.15f);
        }
    }

    /// <summary>The power entry in the south-east: a transformer with porcelain bushings and a cable loom to the pedestal.</summary>
    private static void ClimateEnginePower(Kit k)
    {
        Vector3 b = new Vector3(3.35f, 0, 3.55f);
        k.Slab(b.X - 0.35f, b.Z - 0.28f, 0.7f, 0.56f, 0.05f, Palette.Concrete);
        k.Bevel(b.X - 0.28f, b.Z - 0.2f, 0.56f, 0.4f, 0.4f, 0.05f, ClimateEngineHull, 0.05f);

        // Cooling fins on the south face.
        for (int i = 0; i < 6; i++)
        {
            k.Box(new Vector3(b.X - 0.22f + (i * 0.088f), 0.24f, b.Z + 0.22f), new Vector3(0.025f, 0.3f, 0.06f), Palette.HullDark);
        }

        k.Slab(b.X - 0.3f, b.Z - 0.22f, 0.6f, 0.44f, 0.03f, Palette.HullDark, 0.45f);
        k.Rivets(new Vector3(b.X - 0.24f, 0.48f, b.Z + 0.2f), new Vector3(b.X + 0.24f, 0.48f, b.Z + 0.2f), 5, 0.022f, Palette.Steel);

        // Three porcelain bushings with copper caps.
        for (int i = 0; i < 3; i++)
        {
            Vector3 p = new Vector3(b.X - 0.16f + (i * 0.16f), 0.48f, b.Z - 0.05f);
            for (int j = 0; j < 3; j++)
            {
                k.Cyl(p + new Vector3(0, j * 0.06f, 0), 0.05f, 0.05f, ClimateEnginePorcelain, 0.035f, 10);
            }

            k.Cyl(p + new Vector3(0, 0.18f, 0), 0.025f, 0.04f, Palette.Copper, -1, 8);
        }

        k.Cable(new Vector3(b.X - 0.28f, 0.3f, b.Z), new Vector3(2.2f, 0.25f, 2.25f), 0.1f, Palette.Rubber);
        k.Cable(new Vector3(b.X - 0.28f, 0.22f, b.Z - 0.08f), new Vector3(2.18f, 0.2f, 2.2f), 0.1f, Palette.Rubber);
        k.Gauge(new Vector3(b.X + 0.12f, 0.2f, b.Z + 0.22f));
    }
}
