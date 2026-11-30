using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Climate Engine: a planetary gyre, a violet plasma core in a glass sphere wound by a turning steel gimbal ring and a precessing field ring, held in a braced containment ring, with a cooling tower, consumable loaders and amplifier bays.</summary>
    private static ModelDef ClimateEngineModel => new("climate-engine", 4, 4, 2.75f, ClimateEngineBuild, Frames: 16, Fps: 10, Glows: true, Reach: 1.4f, Puffs: [(new Vector3(3.3f, 1.62f, 0.7f), Emit.Vapor), (new Vector3(3.36f, 1.6f, 0.62f), Emit.Steam)]);

    /// <summary>Centre of the plasma core.</summary>
    private static readonly Vector3 ClimateEngineCore = new Vector3(1.75f, 1.45f, 1.95f);

    /// <summary>Radius of the turning gimbal ring (tube centre).</summary>
    private const float ClimateEngineGimbalR = 1.0f;

    /// <summary>Radius of the fixed containment ring (tube centre).</summary>
    private const float ClimateEngineHoopR = 1.24f;

    /// <summary>Axis of the cooling tower.</summary>
    private static readonly Vector3 ClimateEngineTower = new Vector3(3.3f, 0, 0.7f);

    /// <summary>The stellar hull: a darker, harder composite than the clean age's.</summary>
    private static Material ClimateEngineHull => Palette.Weathered(new Color(0.16f, 0.152f, 0.142f), 0.55f, 0.4f, rust: 0.05f, grime: 0.45f, streaks: 0.4f, wear: 0.8f, panel: 0.45f, wearColor: new Color(0.7f, 0.69f, 0.66f));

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
        ClimateEngineCoolingTower(k, accent);
        ClimateEngineLoaders(k, accent);
        ClimateEngineAmplifiers(k, accent);
        ClimateEnginePower(k);
        ClimateEngineRadiator(k);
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
            g.Rod(Arc(t0), Arc(t1), 0.07f, Palette.Steel, 12);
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

    /// <summary>The cooling tower in the north-east: a waisted shell on stilts that sheds the core's heat as vapour.</summary>
    private static void ClimateEngineCoolingTower(Kit k, Color accent)
    {
        Vector3 b = ClimateEngineTower;

        // Stilts round the open base on footings.
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Tau / 8;
            Vector3 foot = b + new Vector3(Mathf.Cos(a) * 0.47f, 0, Mathf.Sin(a) * 0.47f);
            k.Slab(foot.X - 0.05f, foot.Z - 0.05f, 0.1f, 0.1f, 0.03f, Palette.Concrete);
            k.Rod(foot + new Vector3(0, 0.03f, 0), b + new Vector3(Mathf.Cos(a + 0.4f) * 0.43f, 0.28f, Mathf.Sin(a + 0.4f) * 0.43f), 0.025f, ClimateEngineHull, 6);
        }

        k.Cyl(b + new Vector3(0, 0.02f, 0), 0.38f, 0.04f, ClimateEngineBlack, -1, 24);

        // The shell, waisted, alternating hull and dark bands.
        float[] ys = [0.28f, 0.55f, 0.85f, 1.1f, 1.3f, 1.42f];
        float[] rs = [0.46f, 0.38f, 0.32f, 0.3f, 0.32f, 0.345f];
        for (int i = 0; i < ys.Length - 1; i++)
        {
            k.Cyl(b + new Vector3(0, ys[i], 0), rs[i], ys[i + 1] - ys[i], i % 2 == 0 ? Palette.HullDark : ClimateEngineHull, rs[i + 1], 28);
            k.Ring(b + new Vector3(0, ys[i + 1], 0), rs[i + 1] - 0.015f, rs[i + 1] + 0.025f, Palette.Steel);
        }

        // Open throat: a dark well under the fan, walled by tangent panels up to the steel lip.
        k.Cyl(b + new Vector3(0, 1.42f, 0), 0.34f, 0.006f, Palette.Glass, -1, 24);
        for (int i = 0; i < 24; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 24;
            k.Box(b + new Vector3(Mathf.Cos(a) * 0.35f, 1.48f, Mathf.Sin(a) * 0.35f), new Vector3(0.025f, 0.13f, 0.1f), i % 6 == 0 ? ClimateEngineHull : Palette.HullDark, Yaw(-a));
        }

        k.Ring(b + new Vector3(0, 1.545f, 0), 0.31f, 0.37f, Palette.Hull);

        // Draught fan in the throat, a full turn per loop, on a cross-spider.
        Kit fan = k.Group(b + new Vector3(0, 1.47f, 0), Yaw(k.Spin));
        fan.Cyl(new Vector3(0, -0.03f, 0), 0.06f, 0.06f, Palette.HullDark, 0.04f, 12);
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            fan.Box(new Vector3(Mathf.Cos(a) * 0.16f, 0, Mathf.Sin(a) * 0.16f), new Vector3(0.24f, 0.015f, 0.09f), Palette.Steel, Yaw(-a) * Pitch(0.35f));
        }

        foreach (float a in new[] { 0f, Mathf.Pi / 2 })
        {
            Vector3 d = new Vector3(Mathf.Cos(a) * 0.33f, 0, Mathf.Sin(a) * 0.33f);
            k.Rod(b + new Vector3(0, 1.53f, 0) - d, b + new Vector3(0, 1.53f, 0) + d, 0.014f, Palette.Steel, 6);
        }

        // Meridian ribs on the shell.
        for (int i = 0; i < 10; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 10;
            for (int j = 0; j < ys.Length - 1; j++)
            {
                Vector3 p0 = b + new Vector3(Mathf.Cos(a) * (rs[j] + 0.012f), ys[j], Mathf.Sin(a) * (rs[j] + 0.012f));
                Vector3 p1 = b + new Vector3(Mathf.Cos(a) * (rs[j + 1] + 0.012f), ys[j + 1], Mathf.Sin(a) * (rs[j + 1] + 0.012f));
                k.Rod(p0, p1, 0.016f, ClimateEngineHull, 5);
            }
        }

        k.BoltCircle(b + new Vector3(0, 1.54f, 0), 0.355f, 16, Palette.DarkIron);

        // Vertical seam rivets on the south face.
        k.Rivets(b + new Vector3(-0.12f, 0.36f, 0.43f), b + new Vector3(-0.1f, 0.8f, 0.33f), 4, 0.022f, Palette.Steel);
        k.Rivets(b + new Vector3(0.12f, 0.9f, 0.3f), b + new Vector3(0.12f, 1.25f, 0.31f), 3, 0.022f, Palette.Steel);

        // Ladder up the west side, a beacon on the lip.
        k.Ladder(b + new Vector3(-0.48f, 0.05f, 0.05f), b + new Vector3(-0.38f, 1.54f, 0.05f), Vector3.Left, Palette.Steel);
        bool lit = ClimateEngineBlink(k, 3, 8, 2);
        k.Ball(b + new Vector3(0.26f, 1.58f, 0.26f), 0.035f, lit ? Palette.Glow(accent, 3f) : Palette.Dim(Palette.Glow(accent, 3f)));

        // Coolant lines from the pedestal to the tower base.
        foreach (float y in new[] { 0.18f, 0.3f })
        {
            k.Pipe(0.045f, Palette.Steel, new Vector3(2.2f, y, 1.75f + (y * 0.3f)), new Vector3(2.85f, y, 1.75f + (y * 0.3f)), new Vector3(2.85f, y, 1.1f), new Vector3(3.05f, y, 1.0f));
        }

        k.Valve(new Vector3(2.85f, 0.36f, 1.45f), Palette.Paint(new Color(0.35f, 0.5f, 0.6f), 0.3f, 0.5f));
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

    /// <summary>A low radiator bank in the north-west: fin stacks on skids with coolant headers.</summary>
    private static void ClimateEngineRadiator(Kit k)
    {
        const float x0 = 0.15f, z0 = 0.15f, w = 1.15f, d = 0.5f;
        foreach (float x in new[] { x0 + 0.1f, x0 + w - 0.1f })
        {
            k.Slab(x - 0.06f, z0, 0.12f, d, 0.04f, Palette.Concrete);
        }

        k.Slab(x0, z0 + 0.05f, w, d - 0.1f, 0.06f, ClimateEngineHull, 0.04f);
        for (int i = 0; i < 12; i++)
        {
            float x = x0 + 0.08f + (i * (w - 0.16f) / 11);
            k.Box(new Vector3(x, 0.24f, z0 + (d / 2)), new Vector3(0.025f, 0.3f, d - 0.12f), Palette.Steel);
        }

        k.Box(new Vector3(x0 + (w / 2), 0.4f, z0 + 0.08f), new Vector3(w, 0.04f, 0.05f), ClimateEngineHull);
        k.Box(new Vector3(x0 + (w / 2), 0.4f, z0 + d - 0.08f), new Vector3(w, 0.04f, 0.05f), ClimateEngineHull);
        k.Rivets(new Vector3(x0 + 0.06f, 0.43f, z0 + d - 0.08f), new Vector3(x0 + w - 0.06f, 0.43f, z0 + d - 0.08f), 8, 0.022f, Palette.Steel);
        k.Pipe(0.04f, Palette.Steel, new Vector3(x0 + w, 0.3f, z0 + 0.3f), new Vector3(x0 + w + 0.12f, 0.3f, z0 + 0.3f), new Vector3(x0 + w + 0.12f, 0.3f, 1.6f), new Vector3(1.3f, 0.3f, 1.75f));
    }
}
