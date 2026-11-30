using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Fusion Reactor: a sealed tokamak torus lying flat, half-sunk in a concrete shield pit with the plasma seen only through slots, a remote-handling gantry over it, a leaning bank of radiator panels, coolant pumps, a generator hall, a beam injector and a cell magazine.</summary>
    private static ModelDef FusionReactorModel => new("fusion-reactor", 4, 4, 2.0f, FusionReactorBuild, Frames: 16, Fps: 10, Glows: true, Reach: 1.4f, Puffs: [(new Vector3(1.0f, 1.55f, 0.32f), Emit.Vapor), (new Vector3(2.0f, 1.55f, 0.32f), Emit.Vapor)]);

    /// <summary>Axis of the torus and its pit.</summary>
    private static readonly Vector3 FusionReactorCore = new Vector3(1.48f, 0, 2.3f);

    /// <summary>Major radius of the torus (axis to tube centre).</summary>
    private const float FusionReactorMajor = 0.64f;

    /// <summary>Minor radius of the torus tube.</summary>
    private const float FusionReactorMinor = 0.27f;

    /// <summary>Height of the torus tube centre: the bottom half is sunk below the pit rim.</summary>
    private const float FusionReactorTubeY = 0.36f;

    /// <summary>Height of the pit rim (top of the concrete berm).</summary>
    private const float FusionReactorRim = 0.34f;

    /// <summary>Stellar-age hull: darker composite plate, worn bright at its edges.</summary>
    private static Material FusionReactorHull => Palette.Weathered(new Color(0.22f, 0.19f, 0.16f), 0.5f, 0.4f, rust: 0.05f, grime: 0.45f, streaks: 0.4f, wear: 0.8f, panel: 0.45f, wearColor: new Color(0.72f, 0.71f, 0.68f));

    /// <summary>Polished steel for machined edges, flanges and caps: brighter and cleaner than the shared steel.</summary>
    private static Material FusionReactorPolish => Palette.Weathered(new Color(0.86f, 0.85f, 0.82f), 0.75f, 0.18f, rust: 0f, grime: 0.15f, streaks: 0.1f, wear: 0.3f);

    /// <summary>Porcelain for the insulator stacks.</summary>
    private static Material FusionReactorPorcelain => Palette.Paint(new Color(0.9f, 0.87f, 0.8f), 0f, 0.3f);

    private static Material FusionReactorBlack => Palette.Paint(new Color(0.06f, 0.045f, 0.03f), 0, 1);

    /// <summary>Muted violet paint for the hot coolant loop.</summary>
    private static Material FusionReactorHotLine => Palette.Paint(new Color(0.42f, 0.2f, 0.4f), 0.3f, 0.5f);

    /// <summary>The colour of the plasma.</summary>
    private static readonly Color FusionReactorPlasma = new Color(0.72f, 0.45f, 1.0f);

    private static void FusionReactorBuild(Kit k, Color accent)
    {
        FusionReactorPit(k);
        FusionReactorTorus(k, accent);
        FusionReactorGantry(k, accent);
        FusionReactorRadiators(k, accent);
        FusionReactorPumps(k, accent);
        FusionReactorGenerator(k, accent);
        FusionReactorInjector(k, accent);
        FusionReactorMagazine(k, accent);
    }

    /// <summary>A lamp beat: true on the frames a lamp with this offset is lit.</summary>
    private static bool FusionReactorBlink(Kit k, int offset, int period = 8, int on = 2) => (((int)(k.Phase * 16) + offset) % period) < on;

    /// <summary>A lamp that is lit or dimmed on its beat.</summary>
    private static StandardMaterial3D FusionReactorLamp(Kit k, Color accent, int offset, int period = 8, int on = 2, float energy = 3f) =>
        FusionReactorBlink(k, offset, period, on) ? Palette.Glow(accent, energy) : Palette.Dim(Palette.Glow(accent, energy));

    /// <summary>A point on a circle round the torus axis.</summary>
    private static Vector3 FusionReactorAt(float a, float r, float y) => FusionReactorCore + new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);

    /// <summary>The shield pit: a sloped twelve-sided concrete berm with buttress blocks, a polished steel lip and a dark well.</summary>
    private static void FusionReactorPit(Kit k)
    {
        Vector3 c = FusionReactorCore;
        k.Cyl(c, 1.2f, FusionReactorRim, Palette.Concrete, 1.08f, 12);
        k.Cyl(c + new Vector3(0, FusionReactorRim - 0.01f, 0), 1.0f, 0.02f, FusionReactorBlack, -1, 24);
        k.Ring(c + new Vector3(0, FusionReactorRim, 0), 0.98f, 1.06f, FusionReactorPolish);
        k.BoltCircle(c + new Vector3(0, FusionReactorRim + 0.01f, 0), 1.075f, 28, Palette.DarkIron);

        // Buttress blocks round the berm, each with anchor bolts and a seam.
        for (int i = 0; i < 12; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 12;
            if (i is 0 or 3 or 6 or 9)
            {
                continue;
            }

            Vector3 at = FusionReactorAt(a, 1.18f, 0.12f);
            k.Box(at, new Vector3(0.2f, 0.24f, 0.26f), Palette.Concrete, Yaw(-a));
            k.Box(FusionReactorAt(a, 1.18f, 0.25f), new Vector3(0.22f, 0.03f, 0.28f), FusionReactorPolish, Yaw(-a));
            k.Ball(FusionReactorAt(a + 0.07f, 1.26f, 0.27f), 0.024f, FusionReactorPolish);
            k.Ball(FusionReactorAt(a - 0.07f, 1.26f, 0.27f), 0.024f, FusionReactorPolish);
        }

        // Hazard band on the south face of the berm, where people walk.
        for (int i = 0; i < 3; i++)
        {
            float a = (Mathf.Pi / 2) + ((i - 1) * 0.36f);
            k.Box(FusionReactorAt(a, 1.15f, 0.22f), new Vector3(0.025f, 0.05f, 0.3f), Palette.Hazard, Yaw(-a) * Roll(-0.55f));
        }
    }

    /// <summary>The sealed torus: a dark tube clamped by polished flanges, with plasma visible only through slots on top, four ports and a porcelain-capped central solenoid.</summary>
    private static void FusionReactorTorus(Kit k, Color accent)
    {
        Vector3 c = FusionReactorCore + new Vector3(0, FusionReactorTubeY, 0);
        float rIn = FusionReactorMajor - FusionReactorMinor, rOut = FusionReactorMajor + FusionReactorMinor;
        k.Ring(c, rIn, rOut, FusionReactorHull);

        // Sixteen segment flanges round the tube with bolt heads on top; one in four polished.
        const int segs = 16;
        for (int i = 0; i < segs; i++)
        {
            float a = i * Mathf.Tau / segs;
            Basis b = Yaw(-a) * Pitch(Mathf.Pi / 2);
            k.Ring(FusionReactorAt(a, FusionReactorMajor, FusionReactorTubeY), FusionReactorMinor - 0.02f, FusionReactorMinor + 0.035f, i % 2 == 0 ? FusionReactorPolish : Palette.DarkIron, b);
            k.Ball(FusionReactorAt(a, FusionReactorMajor, FusionReactorTubeY + FusionReactorMinor + 0.035f), 0.026f, Palette.Steel);
        }

        // Plasma slots on the crown of each segment: a black frame with a lit window, brightness chasing round twice a loop.
        for (int i = 0; i < segs; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / segs;
            float y = FusionReactorTubeY + FusionReactorMinor - 0.005f;
            k.Box(FusionReactorAt(a, FusionReactorMajor, y), new Vector3(0.13f, 0.03f, 0.17f), FusionReactorBlack, Yaw(-a));
            float t = ((k.Phase * 2) - (i / (float)segs)) % 1f;
            t = t < 0 ? t + 1 : t;
            float hot = Mathf.Max(0, 1 - (t * 4));
            k.Box(FusionReactorAt(a, FusionReactorMajor, y + 0.008f), new Vector3(0.09f, 0.02f, 0.14f), Palette.Glow(FusionReactorPlasma, 2.4f), Yaw(-a));
            k.Box(FusionReactorAt(a, FusionReactorMajor, y + 0.014f), new Vector3(0.035f, 0.02f, 0.1f), Palette.Glow(FusionReactorPlasma.Lerp(Colors.White, 0.5f + (0.3f * hot)), Mathf.Snapped(3.5f + (2.5f * hot), 0.5f)), Yaw(-a));
            k.Box(FusionReactorAt(a, FusionReactorMajor, y + 0.015f), new Vector3(0.14f, 0.018f, 0.02f), FusionReactorPolish, Yaw(-a));
        }

        // Inner wall slots facing the hole, so the well glows faintly.
        k.Cyl(FusionReactorCore + new Vector3(0, FusionReactorRim - 0.02f, 0), rIn - 0.02f, 0.03f, Palette.Glow(FusionReactorPlasma, 0.8f), -1, 20);

        // Central solenoid: a polished column wound in copper, porcelain terminal stacks on its cap.
        Vector3 s = FusionReactorCore + new Vector3(0, FusionReactorRim, 0);
        k.Cyl(s, 0.19f, 0.5f, FusionReactorHull, -1, 16);
        for (int i = 0; i < 4; i++)
        {
            k.Cyl(s + new Vector3(0, 0.08f + (i * 0.1f), 0), 0.215f, 0.06f, Palette.Copper, -1, 16);
        }

        k.Cyl(s + new Vector3(0, 0.5f, 0), 0.23f, 0.05f, FusionReactorPolish, 0.21f, 16);
        k.BoltCircle(s + new Vector3(0, 0.55f, 0), 0.18f, 12, Palette.DarkIron);
        for (int i = 0; i < 3; i++)
        {
            float a = (i * Mathf.Tau / 3) + 0.3f;
            Vector3 at = s + new Vector3(Mathf.Cos(a) * 0.1f, 0.55f, Mathf.Sin(a) * 0.1f);
            for (int j = 0; j < 3; j++)
            {
                k.Cyl(at + new Vector3(0, j * 0.045f, 0), 0.05f, 0.02f, FusionReactorPorcelain, 0.04f, 12);
                k.Cyl(at + new Vector3(0, 0.02f + (j * 0.045f), 0), 0.028f, 0.025f, FusionReactorPorcelain, -1, 10);
            }

            k.Cyl(at + new Vector3(0, 0.135f, 0), 0.022f, 0.035f, FusionReactorPolish, 0.016f, 8);
        }

        // Four ports out through the berm: north (coolant), east (heat to the generator), south-east (beam), south-west (fuel).
        foreach (float a in new[] { -Mathf.Pi / 2, 0.1f, Mathf.Pi * 0.27f, Mathf.Pi * 0.72f })
        {
            k.Box(FusionReactorAt(a, rOut + 0.08f, FusionReactorTubeY), new Vector3(0.26f, 0.24f, 0.26f), FusionReactorHull, Yaw(-a));
            k.Box(FusionReactorAt(a, rOut + 0.22f, FusionReactorTubeY), new Vector3(0.04f, 0.32f, 0.34f), FusionReactorPolish, Yaw(-a));
            k.Box(FusionReactorAt(a, rOut + 0.12f, FusionReactorTubeY + 0.125f), new Vector3(0.2f, 0.02f, 0.2f), Palette.DarkIron, Yaw(-a));
            foreach (float o in new[] { -0.13f, 0.13f })
            {
                Vector3 side = new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)) * o;
                k.Ball(FusionReactorAt(a, rOut + 0.25f, FusionReactorTubeY + 0.12f) + side, 0.024f, Palette.DarkIron);
                k.Ball(FusionReactorAt(a, rOut + 0.25f, FusionReactorTubeY - 0.08f) + side, 0.024f, Palette.DarkIron);
            }
        }

        // Field-coil current leads: porcelain lead-throughs on the berm at north-west and north-east, with copper bus bars down into the torus.
        foreach (float a in new[] { -2.25f, -0.95f })
        {
            Vector3 at = FusionReactorAt(a, 1.13f, FusionReactorRim);
            k.Box(at + new Vector3(0, 0.03f, 0), new Vector3(0.18f, 0.06f, 0.18f), FusionReactorHull, Yaw(-a));
            for (int j = 0; j < 4; j++)
            {
                k.Cyl(at + new Vector3(0, 0.06f + (j * 0.05f), 0), 0.06f, 0.022f, FusionReactorPorcelain, 0.045f, 12);
                k.Cyl(at + new Vector3(0, 0.082f + (j * 0.05f), 0), 0.032f, 0.028f, FusionReactorPorcelain, -1, 10);
            }

            k.Cyl(at + new Vector3(0, 0.26f, 0), 0.03f, 0.04f, FusionReactorPolish, 0.02f, 8);
            k.Rod(at + new Vector3(0, 0.29f, 0), FusionReactorAt(a, rOut - 0.05f, FusionReactorTubeY + FusionReactorMinor + 0.02f), 0.018f, Palette.Copper, 6);
            k.BoltCircle(at + new Vector3(0, 0.06f, 0), 0.08f, 6, Palette.Steel);
        }

        // South inspection window: a thick lit glass block in the outer wall of the tube, with a lamp above.
        float wa = Mathf.Pi / 2;
        k.Box(FusionReactorAt(wa, rOut - 0.02f, FusionReactorTubeY + 0.12f), new Vector3(0.08f, 0.14f, 0.24f), FusionReactorPolish, Yaw(-wa) * Roll(-0.5f));
        k.Box(FusionReactorAt(wa, rOut + 0.005f, FusionReactorTubeY + 0.125f), new Vector3(0.05f, 0.09f, 0.17f), Palette.Glow(FusionReactorPlasma, 2.6f), Yaw(-wa) * Roll(-0.5f));
        k.Box(FusionReactorAt(wa + 0.3f, rOut + 0.02f, FusionReactorTubeY + 0.05f), new Vector3(0.04f, 0.04f, 0.08f), FusionReactorLamp(k, accent, 0, 8, 3, 2.6f), Yaw(-wa - 0.3f));

        float pulse = 0.5f + (0.5f * Mathf.Cos(k.Spin * 2));
        k.Light(c + new Vector3(0, 0.45f, 0.3f), FusionReactorPlasma, 1.5f, 0.45f + (0.25f * pulse));
        k.Light(FusionReactorAt(wa, rOut + 0.35f, 0.4f), FusionReactorPlasma, 0.9f, 0.3f);
    }

    /// <summary>The remote-handling gantry: two steel portal legs either side of the pit carrying a girder, with a trolley and hoist that crosses once a loop.</summary>
    private static void FusionReactorGantry(Kit k, Color accent)
    {
        const float z = 2.3f, top = 1.32f, xw = 0.12f, xe = 2.84f;
        foreach (float x in new[] { xw, xe })
        {
            k.Slab(x - 0.12f, z - 0.2f, 0.24f, 0.4f, 0.06f, Palette.Concrete);
            foreach (float dz in new[] { -0.12f, 0.12f })
            {
                k.Box(new Vector3(x, top / 2, z + dz), new Vector3(0.07f, top, 0.07f), Palette.DarkIron);
                k.Ball(new Vector3(x + 0.07f, 0.07f, z + dz), 0.024f, FusionReactorPolish);
                k.Ball(new Vector3(x - 0.07f, 0.07f, z + dz), 0.024f, FusionReactorPolish);
            }

            k.Rod(new Vector3(x, 0.15f, z - 0.12f), new Vector3(x, top - 0.1f, z + 0.12f), 0.015f, Palette.DarkIron, 5);
            k.Box(new Vector3(x, top - 0.02f, z), new Vector3(0.14f, 0.06f, 0.34f), FusionReactorHull);
        }

        // Girder with a polished rail on top and a hazard stripe on its south face.
        k.Box(new Vector3((xw + xe) / 2, top + 0.06f, z), new Vector3(xe - xw + 0.16f, 0.12f, 0.12f), FusionReactorHull);
        k.Box(new Vector3((xw + xe) / 2, top + 0.13f, z), new Vector3(xe - xw + 0.1f, 0.025f, 0.05f), FusionReactorPolish);
        k.Box(new Vector3((xw + xe) / 2, top + 0.03f, z + 0.062f), new Vector3(xe - xw - 0.3f, 0.035f, 0.01f), Palette.Hazard);
        k.Rivets(new Vector3(xw + 0.1f, top + 0.09f, z + 0.065f), new Vector3(xe - 0.1f, top + 0.09f, z + 0.065f), 14, 0.022f, Palette.Steel);

        // Trolley: crosses from west to east and back once a loop; its hoist hangs a handling head over the torus.
        float tx = Mathf.Lerp(0.55f, 2.35f, 0.5f - (0.5f * Mathf.Cos(k.Spin)));
        k.Box(new Vector3(tx, top + 0.2f, z), new Vector3(0.24f, 0.12f, 0.22f), FusionReactorHull);
        k.Box(new Vector3(tx, top + 0.27f, z), new Vector3(0.2f, 0.025f, 0.18f), FusionReactorPolish);
        k.Box(new Vector3(tx + 0.06f, top + 0.3f, z + 0.03f), new Vector3(0.06f, 0.04f, 0.06f), Palette.DarkIron);
        k.Box(new Vector3(tx - 0.06f, top + 0.3f, z - 0.04f), new Vector3(0.05f, 0.03f, 0.03f), FusionReactorLamp(k, accent, 4, 8, 2));
        k.Box(new Vector3(tx, top - 0.01f, z), new Vector3(0.2f, 0.06f, 0.18f), Palette.DarkIron);
        k.Rod(new Vector3(tx - 0.04f, top - 0.04f, z), new Vector3(tx - 0.04f, 0.92f, z), 0.01f, Palette.Steel, 5);
        k.Rod(new Vector3(tx + 0.04f, top - 0.04f, z), new Vector3(tx + 0.04f, 0.92f, z), 0.01f, Palette.Steel, 5);
        k.Box(new Vector3(tx, 0.9f, z), new Vector3(0.16f, 0.05f, 0.1f), Palette.Yellow);
        k.Box(new Vector3(tx, 0.86f, z), new Vector3(0.12f, 0.04f, 0.06f), FusionReactorPolish);

        // Power cable along the girder to the trolley.
        k.Cable(new Vector3(xe, top + 0.05f, z - 0.08f), new Vector3(tx + 0.12f, top + 0.18f, z - 0.08f), 0.06f, Palette.Rubber);
    }

    /// <summary>The radiator bank along the north: five tall panels leaning back on A-frames, each a dark plate crossed by horizontal fin slats and copper heat pipes, fed by a hot header at the foot.</summary>
    private static void FusionReactorRadiators(Kit k, Color accent)
    {
        const int n = 5;
        const float zf = 0.86f, yf = 0.22f, zt = 0.3f, yt = 1.5f, w = 0.46f, x0 = 0.42f, pitch = 0.5f;
        float len = new Vector2(zf - zt, yt - yf).Length();
        float th = Mathf.Atan2(zf - zt, yt - yf);
        Basis tilt = Pitch(-th);
        Vector3 up = new Vector3(0, Mathf.Cos(th), -Mathf.Sin(th));
        Vector3 nrm = new Vector3(0, Mathf.Sin(th), Mathf.Cos(th));
        for (int i = 0; i < n; i++)
        {
            float x = x0 + (i * pitch);
            Vector3 foot = new Vector3(x, yf, zf);
            Vector3 mid = foot + (up * (len / 2));

            // Plate, polished frame edges, a cleaner replaced panel on the fourth.
            k.Box(mid, new Vector3(w, len, 0.035f), i == 3 ? Palette.HullDark : FusionReactorHull, tilt);
            k.Box(foot + (up * len) + (nrm * 0.01f), new Vector3(w + 0.03f, 0.03f, 0.05f), FusionReactorPolish, tilt);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(mid + new Vector3(s * w / 2, 0, 0) + (nrm * 0.012f), new Vector3(0.025f, len, 0.045f), Palette.DarkIron, tilt);
            }

            // Dense horizontal fin slats: a heat sink, not a window grid.
            for (int j = 1; j < 18; j++)
            {
                Vector3 at = foot + (up * (j * len / 18)) + (nrm * 0.03f);
                k.Box(at, new Vector3(w - 0.05f, 0.022f, 0.05f), j % 3 == 0 ? Palette.Steel : FusionReactorPolish, tilt * Pitch(-0.7f));
            }

            // Copper heat pipes up both edges.
            foreach (float s in new[] { -1f, 1f })
            {
                Vector3 e = new Vector3(s * ((w / 2) - 0.01f), 0, 0) + (nrm * 0.04f);
                k.Rod(foot + e, foot + e + (up * (len - 0.04f)), 0.02f, Palette.Copper, 6);
            }

            // A-frame behind and footings.
            Vector3 topBack = foot + (up * (len * 0.85f)) - (nrm * 0.03f);
            k.Rod(topBack, new Vector3(x, 0.05f, 0.12f), 0.022f, Palette.DarkIron, 6);
            k.Slab(x - 0.08f, 0.04f, 0.16f, 0.16f, 0.05f, Palette.Concrete);
            k.Slab(x - 0.1f, zf - 0.1f, 0.2f, 0.2f, 0.06f, Palette.Concrete);
            k.Box(new Vector3(x, 0.14f, zf), new Vector3(0.08f, 0.16f, 0.08f), Palette.DarkIron);
        }

        // Headers: hot violet one at the foot (from the north port), polished return along the top.
        float xa = x0 - (w / 2) - 0.06f, xb = x0 + ((n - 1) * pitch) + (w / 2) + 0.06f;
        k.Rod(new Vector3(xa, yf + 0.02f, zf + 0.06f), new Vector3(xb, yf + 0.02f, zf + 0.06f), 0.05f, FusionReactorHotLine, 12);
        for (int i = 0; i <= n; i++)
        {
            float x = x0 - (pitch / 2) + (i * pitch);
            k.Rod(new Vector3(x - 0.025f, yf + 0.02f, zf + 0.06f), new Vector3(x + 0.025f, yf + 0.02f, zf + 0.06f), 0.065f, FusionReactorPolish, 12);
        }

        Vector3 np = FusionReactorAt(-Mathf.Pi / 2, FusionReactorMajor + FusionReactorMinor + 0.24f, FusionReactorTubeY);
        k.Pipe(0.055f, FusionReactorHotLine, np, new Vector3(np.X, FusionReactorTubeY, zf + 0.06f), new Vector3(np.X, yf + 0.02f, zf + 0.06f));
        k.Valve(new Vector3(np.X, FusionReactorTubeY + 0.05f, zf + 0.28f), Palette.Steel);
        k.Gauge(new Vector3(xb - 0.05f, yf + 0.12f, zf + 0.12f));

        // Return line east to the pumps.
        k.Pipe(0.045f, Palette.Steel, new Vector3(xb, yf + 0.02f, zf + 0.06f), new Vector3(3.08f, yf + 0.02f, zf + 0.06f), new Vector3(3.08f, 0.4f, 0.7f));

        // Warning beacon on the end panel.
        k.Rod(new Vector3(xb - 0.02f, yt - 0.02f, zt), new Vector3(xb - 0.02f, yt + 0.18f, zt), 0.012f, Palette.Steel, 5);
        k.Ball(new Vector3(xb - 0.02f, yt + 0.2f, zt), 0.035f, FusionReactorLamp(k, accent, 5, 8, 2));
    }

    /// <summary>The coolant pumps in the north-east: two upright exchanger vessels with polished domes and a circulator whose fan turns twice a loop.</summary>
    private static void FusionReactorPumps(Kit k, Color accent)
    {
        k.Slab(2.92f, 0.12f, 0.98f, 1.06f, 0.05f, Palette.Concrete);
        foreach (Vector3 v in new[] { new Vector3(3.6f, 0.05f, 0.42f), new Vector3(3.62f, 0.05f, 0.92f) })
        {
            k.Cyl(v, 0.2f, 0.72f, FusionReactorHull, -1, 16);
            k.Cyl(v + new Vector3(0, 0.15f, 0), 0.215f, 0.04f, Palette.DarkIron, -1, 16);
            k.Cyl(v + new Vector3(0, 0.5f, 0), 0.215f, 0.04f, Palette.DarkIron, -1, 16);
            k.BoltCircle(v + new Vector3(0, 0.54f, 0), 0.2f, 10, Palette.Steel);
            k.Ball(v + new Vector3(0, 0.72f, 0), 0.2f, FusionReactorPolish, true);
            k.Cyl(v + new Vector3(0, 0.88f, 0), 0.04f, 0.06f, Palette.DarkIron, -1, 8);
        }

        // Circulator: a motor housing with a guarded fan on top.
        Vector3 m = new Vector3(3.18f, 0.05f, 0.62f);
        k.Bevel(m.X - 0.2f, m.Z - 0.2f, 0.4f, 0.4f, 0.38f, 0.06f, FusionReactorHull, m.Y);
        k.Vent(new Vector3(m.X, 0.25f, m.Z + 0.205f), 0.26f, 0.16f, Vector3.Back, Palette.Steel);
        k.Cyl(new Vector3(m.X, 0.43f, m.Z), 0.17f, 0.05f, FusionReactorPolish, -1, 20);
        k.Cyl(new Vector3(m.X, 0.48f, m.Z), 0.15f, 0.005f, FusionReactorBlack, -1, 20);
        Kit fan = k.Group(new Vector3(m.X, 0.47f, m.Z), Yaw(k.Spin * 2));
        fan.Cyl(Vector3.Zero, 0.035f, 0.03f, FusionReactorPolish, -1, 10);
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            fan.Box(new Vector3(Mathf.Cos(a) * 0.08f, 0.015f, Mathf.Sin(a) * 0.08f), new Vector3(0.12f, 0.015f, 0.05f), Palette.Steel, Yaw(-a) * Pitch(0.4f));
        }

        k.Rod(new Vector3(m.X - 0.16f, 0.49f, m.Z), new Vector3(m.X + 0.16f, 0.49f, m.Z), 0.01f, Palette.Steel, 5);
        k.Rod(new Vector3(m.X, 0.49f, m.Z - 0.16f), new Vector3(m.X, 0.49f, m.Z + 0.16f), 0.01f, Palette.Steel, 5);

        // Pipes between the vessels and the circulator, and a status lamp.
        k.Pipe(0.04f, Palette.Steel, new Vector3(m.X + 0.2f, 0.3f, m.Z - 0.1f), new Vector3(3.42f, 0.3f, 0.48f));
        k.Pipe(0.04f, FusionReactorHotLine, new Vector3(m.X + 0.2f, 0.3f, m.Z + 0.12f), new Vector3(3.44f, 0.3f, 0.86f));
        k.Box(new Vector3(m.X - 0.1f, 0.32f, m.Z + 0.208f), new Vector3(0.06f, 0.04f, 0.015f), FusionReactorLamp(k, accent, 2, 8, 4, 2.5f));
    }

    /// <summary>The generator hall on the east: a dark hull housing that turns heat into power, with porcelain bushings carrying the output away.</summary>
    private static void FusionReactorGenerator(Kit k, Color accent)
    {
        const float x0 = 2.98f, z0 = 1.42f, w = 0.94f, d = 1.12f, h = 0.6f;
        foreach (float z in new[] { z0 + 0.12f, z0 + d - 0.12f })
        {
            k.Slab(x0 + 0.04f, z - 0.07f, w - 0.08f, 0.14f, 0.05f, Palette.Concrete);
        }

        k.Bevel(x0, z0, w, d, h, 0.1f, FusionReactorHull, 0.05f);
        k.Bevel(x0 + 0.03f, z0 + 0.03f, w - 0.06f, d - 0.06f, 0.04f, 0.08f, Palette.DarkIron, h + 0.05f);
        float top = h + 0.09f;

        // South face: vent, seam strips, status lamps.
        float sz = z0 + d;
        k.Vent(new Vector3(x0 + 0.28f, 0.35f, sz + 0.005f), 0.32f, 0.3f, Vector3.Back, Palette.Steel);
        foreach (float x in new[] { x0 + 0.52f, x0 + 0.84f })
        {
            k.Box(new Vector3(x, 0.35f, sz + 0.005f), new Vector3(0.04f, h - 0.1f, 0.02f), Palette.DarkIron);
            k.Rivets(new Vector3(x, 0.15f, sz + 0.02f), new Vector3(x, h - 0.02f, sz + 0.02f), 4, 0.022f, Palette.Steel);
        }

        k.Box(new Vector3(x0 + 0.68f, 0.45f, sz + 0.006f), new Vector3(0.24f, 0.09f, 0.015f), FusionReactorBlack);
        for (int i = 0; i < 3; i++)
        {
            k.Box(new Vector3(x0 + 0.6f + (i * 0.08f), 0.45f, sz + 0.016f), new Vector3(0.045f, 0.045f, 0.02f), FusionReactorLamp(k, accent, 8 - (i * 2), 8, 3, 2.5f));
        }

        k.Box(new Vector3(x0 + (w / 2), h + 0.03f, sz + 0.005f), new Vector3(w - 0.12f, 0.025f, 0.02f), FusionReactorPolish);

        // Roof: three porcelain bushing stacks on steel caps.
        for (int i = 0; i < 3; i++)
        {
            Vector3 at = new Vector3(x0 + 0.2f + (i * 0.27f), top, z0 + 0.3f);
            k.Cyl(at, 0.08f, 0.05f, FusionReactorPolish, 0.07f, 12);
            for (int s = 0; s < 5; s++)
            {
                k.Cyl(at + new Vector3(0, 0.05f + (s * 0.055f), 0), 0.065f, 0.025f, FusionReactorPorcelain, 0.05f, 14);
                k.Cyl(at + new Vector3(0, 0.075f + (s * 0.055f), 0), 0.035f, 0.03f, FusionReactorPorcelain, -1, 10);
            }

            k.Cyl(at + new Vector3(0, 0.33f, 0), 0.03f, 0.05f, FusionReactorPolish, 0.02f, 8);
        }

        // Bus bar across the bushing tops, and the output cable leaving east.
        k.Rod(new Vector3(x0 + 0.2f, top + 0.37f, z0 + 0.3f), new Vector3(x0 + 0.74f, top + 0.37f, z0 + 0.3f), 0.016f, Palette.Copper, 6);
        k.Cable(new Vector3(x0 + 0.74f, top + 0.37f, z0 + 0.3f), new Vector3(x0 + w + 0.06f, 0.2f, z0 + 0.22f), 0.06f, Palette.Rubber);

        // Turbo-generator drum lying east-west on saddles over the south half of the roof, ribbed and end-capped in polished steel.
        float dz = z0 + 0.8f, dyc = top + 0.16f;
        foreach (float x in new[] { x0 + 0.22f, x0 + 0.72f })
        {
            k.Box(new Vector3(x, top + 0.05f, dz), new Vector3(0.08f, 0.1f, 0.3f), Palette.DarkIron);
        }

        k.Rod(new Vector3(x0 + 0.1f, dyc, dz), new Vector3(x0 + w - 0.1f, dyc, dz), 0.14f, FusionReactorHull, 18);
        for (int i = 0; i < 6; i++)
        {
            float x = x0 + 0.17f + (i * 0.12f);
            k.Rod(new Vector3(x, dyc, dz), new Vector3(x + 0.03f, dyc, dz), 0.155f, i % 2 == 0 ? FusionReactorPolish : Palette.DarkIron, 18);
        }

        k.Rod(new Vector3(x0 + 0.06f, dyc, dz), new Vector3(x0 + 0.1f, dyc, dz), 0.11f, FusionReactorPolish, 18);
        k.Rod(new Vector3(x0 + w - 0.1f, dyc, dz), new Vector3(x0 + w - 0.06f, dyc, dz), 0.11f, FusionReactorPolish, 18);

        // Heat feed from the torus's east port.
        Vector3 v = FusionReactorAt(0.1f, FusionReactorMajor + FusionReactorMinor + 0.24f, FusionReactorTubeY);
        k.Pipe(0.07f, FusionReactorHotLine, v, new Vector3(x0 - 0.08f, FusionReactorTubeY, v.Z), new Vector3(x0 - 0.08f, 0.45f, v.Z), new Vector3(x0 + 0.02f, 0.45f, v.Z));
        k.Ring(new Vector3(x0 - 0.02f, 0.45f, v.Z), 0.07f, 0.1f, Palette.DarkIron, Roll(Mathf.Pi / 2));
    }

    /// <summary>The beam injector in the south-east: a short ion-beam barrel with focusing coils, aimed into the torus's port from a source cabinet.</summary>
    private static void FusionReactorInjector(Kit k, Color accent)
    {
        Vector3 src = new Vector3(3.42f, 0.42f, 3.42f);
        Vector3 port = FusionReactorAt(Mathf.Pi * 0.27f, FusionReactorMajor + FusionReactorMinor + 0.24f, FusionReactorTubeY);
        Vector3 dir = (port - src).Normalized();

        // Source cabinet on footings.
        k.Slab(src.X - 0.32f, src.Z - 0.3f, 0.64f, 0.6f, 0.05f, Palette.Concrete);
        k.Bevel(src.X - 0.28f, src.Z - 0.26f, 0.56f, 0.52f, 0.5f, 0.08f, FusionReactorHull, 0.05f);
        k.Slab(src.X - 0.29f, src.Z - 0.27f, 0.58f, 0.54f, 0.035f, Palette.DarkIron, 0.55f);
        k.Box(new Vector3(src.X, 0.57f, src.Z + 0.27f), new Vector3(0.58f, 0.02f, 0.02f), FusionReactorPolish);
        for (int i = 0; i < 2; i++)
        {
            Vector3 at = new Vector3(src.X - 0.12f + (i * 0.24f), 0.585f, src.Z + 0.02f);
            k.Cyl(at, 0.06f, 0.04f, Palette.Steel, 0.05f, 10);
            for (int s = 0; s < 3; s++)
            {
                k.Cyl(at + new Vector3(0, 0.04f + (s * 0.05f), 0), 0.055f, 0.022f, FusionReactorPorcelain, 0.042f, 12);
                k.Cyl(at + new Vector3(0, 0.062f + (s * 0.05f), 0), 0.03f, 0.028f, FusionReactorPorcelain, -1, 10);
            }

            k.Cyl(at + new Vector3(0, 0.19f, 0), 0.025f, 0.04f, FusionReactorPolish, 0.018f, 8);
        }

        k.Vent(new Vector3(src.X, 0.3f, src.Z + 0.265f), 0.34f, 0.2f, Vector3.Back, Palette.Steel);
        k.Rivets(new Vector3(src.X - 0.2f, 0.5f, src.Z + 0.27f), new Vector3(src.X + 0.2f, 0.5f, src.Z + 0.27f), 5, 0.022f, Palette.Steel);

        // The barrel.
        Vector3 a = src + (dir * 0.2f);
        Vector3 e = port;
        k.Rod(a, e, 0.09f, FusionReactorHull, 14);
        float len = a.DistanceTo(e);

        // Focusing coils and beam windows that pulse toward the torus twice a loop.
        const int coils = 3;
        for (int i = 0; i < coils; i++)
        {
            float f = (i + 0.6f) / (coils + 0.3f);
            Vector3 at = a + (dir * f * len);
            k.Rod(at - (dir * 0.04f), at + (dir * 0.04f), 0.13f, Palette.Copper, 14);
            k.Rod(at + (dir * 0.045f), at + (dir * 0.06f), 0.11f, FusionReactorPolish, 14);
            float t = ((k.Phase * 2) - (i / (float)coils)) % 1f;
            t = t < 0 ? t + 1 : t;
            k.Box(at + (dir * 0.11f) + new Vector3(0, 0.08f, 0), new Vector3(0.05f, 0.025f, 0.05f), t < 0.34f ? Palette.Glow(accent, 3f) : Palette.Dim(Palette.Glow(accent, 3f)));
        }

        // Power cable from the generator to the source cabinet.
        k.Cable(new Vector3(3.5f, 0.3f, 2.55f), new Vector3(src.X + 0.1f, 0.4f, src.Z - 0.26f), 0.1f, Palette.Rubber);
    }

    /// <summary>The cell magazine in the south-west: a rotary drum of fusion cells under a hood, feeding the torus's fuel port through a loading tube.</summary>
    private static void FusionReactorMagazine(Kit k, Color accent)
    {
        Vector3 m = new Vector3(0.44f, 0, 3.54f);
        foreach (float x in new[] { m.X - 0.28f, m.X + 0.18f })
        {
            k.Slab(x, m.Z - 0.32f, 0.1f, 0.64f, 0.05f, Palette.Concrete);
        }

        k.Bevel(m.X - 0.36f, m.Z - 0.36f, 0.72f, 0.72f, 0.16f, 0.12f, FusionReactorHull, 0.05f);
        k.Box(new Vector3(m.X, 0.12f, m.Z + 0.365f), new Vector3(0.5f, 0.06f, 0.01f), Palette.Hazard);
        k.Rivets(new Vector3(m.X - 0.22f, 0.19f, m.Z + 0.37f), new Vector3(m.X + 0.22f, 0.19f, m.Z + 0.37f), 5, 0.022f, Palette.Steel);

        // Rotary drum of six cells: one full turn a loop.
        float dy = 0.21f;
        k.Cyl(new Vector3(m.X, dy, m.Z), 0.31f, 0.04f, FusionReactorPolish, -1, 24);
        Kit drum = k.Group(new Vector3(m.X, dy + 0.04f, m.Z), Yaw(-k.Spin));
        drum.Cyl(Vector3.Zero, 0.07f, 0.28f, Palette.DarkIron, -1, 12);
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.Tau / 6;
            Vector3 cell = new Vector3(Mathf.Cos(a) * 0.2f, 0, Mathf.Sin(a) * 0.2f);
            drum.Cyl(cell, 0.06f, 0.04f, Palette.Steel, -1, 10);
            drum.Cyl(cell + new Vector3(0, 0.1f, 0), 0.04f, 0.05f, Palette.Glow(accent, 1.2f), -1, 10);
            drum.Cyl(cell + new Vector3(0, 0.04f, 0), 0.052f, 0.16f, Palette.ClearGlass, -1, 10);
            drum.Cyl(cell + new Vector3(0, 0.2f, 0), 0.056f, 0.035f, FusionReactorPolish, 0.04f, 10);
        }

        // Hood ring on four posts.
        float hy = dy + 0.34f;
        for (int i = 0; i < 4; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 4;
            Vector3 post = new Vector3(m.X + (Mathf.Cos(a) * 0.3f), dy, m.Z + (Mathf.Sin(a) * 0.3f));
            k.Rod(post, post + new Vector3(0, 0.34f, 0), 0.022f, FusionReactorHull, 6);
        }

        k.Ring(new Vector3(m.X, hy, m.Z), 0.27f, 0.33f, FusionReactorHull);
        k.Cyl(new Vector3(m.X, hy - 0.02f, m.Z), 0.11f, 0.1f, FusionReactorHull, 0.07f, 12);
        k.Light(new Vector3(m.X, 0.4f, m.Z + 0.3f), accent, 0.5f, 0.08f);

        // Loading tube up and over into the torus's south-west fuel port.
        Vector3 vp = FusionReactorAt(Mathf.Pi * 0.72f, FusionReactorMajor + FusionReactorMinor + 0.24f, FusionReactorTubeY);
        k.Pipe(0.055f, FusionReactorPolish, new Vector3(m.X + 0.05f, hy + 0.06f, m.Z - 0.1f), new Vector3(m.X + 0.05f, 0.62f, m.Z - 0.1f), new Vector3(vp.X, 0.62f, vp.Z), vp);
        k.Gauge(new Vector3(m.X + 0.28f, 0.21f, m.Z + 0.28f));

        // Small control desk east of the magazine, with a lit screen facing south.
        const float bx = 1.0f, bz = 3.62f;
        k.Bevel(bx, bz, 0.4f, 0.28f, 0.34f, 0.05f, FusionReactorHull, 0.0f);
        k.Box(new Vector3(bx + 0.2f, 0.36f, bz + 0.12f), new Vector3(0.42f, 0.04f, 0.3f), Palette.HullDark, Pitch(0.3f));
        k.Box(new Vector3(bx + 0.2f, 0.36f, bz + 0.27f), new Vector3(0.42f, 0.02f, 0.02f), FusionReactorPolish);
        foreach (float x in new[] { 0.08f, 0.16f, 0.24f, 0.32f })
        {
            k.Box(new Vector3(bx + x, 0.39f, bz + 0.12f), new Vector3(0.035f, 0.025f, 0.035f), FusionReactorPorcelain, Pitch(0.3f));
        }

        k.Box(new Vector3(bx + 0.2f, 0.26f, bz + 0.285f), new Vector3(0.3f, 0.1f, 0.012f), FusionReactorLamp(k, accent, 1, 8, 6, 1.6f));
        k.Cable(new Vector3(bx + 0.2f, 0.3f, bz), FusionReactorAt(Mathf.Pi * 0.6f, 1.15f, 0.2f), 0.06f, Palette.Rubber);
    }
}
