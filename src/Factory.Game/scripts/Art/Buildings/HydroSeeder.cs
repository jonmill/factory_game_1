using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Hydrosphere Seeder: melts hydro cartridges in a banded vessel, spills the melt into a basin and sprays the vapour skyward from a tilted cloud cannon.</summary>
    private static ModelDef HydroSeederModel => new("hydro-seeder", 3, 3, 2.3f, HydroSeederBuild, Frames: 16, Fps: 8, Glows: true, Reach: 1.3f, Puffs: [(HydroSeederMuzzle, Emit.Vapor), (HydroSeederMuzzle + new Vector3(0.05f, 0.05f, 0.03f), Emit.Steam), (new Vector3(2.15f, 0.2f, 2.3f), Emit.Steam)]);

    /// <summary>Axis of the melt vessel.</summary>
    private static readonly Vector3 HydroSeederVessel = new Vector3(1.22f, 0, 1.02f);

    /// <summary>Radius of the melt vessel's shell.</summary>
    private const float HydroSeederR = 0.6f;

    /// <summary>Bottom of the vessel's shell (top of its skirt legs).</summary>
    private const float HydroSeederBase = 0.16f;

    /// <summary>Top of the vessel's cylindrical shell (the dome sits on it).</summary>
    private const float HydroSeederShell = 0.92f;

    /// <summary>Pivot of the cloud cannon's barrel (top of its turret).</summary>
    private static readonly Vector3 HydroSeederCannon = new Vector3(2.38f, 0.78f, 0.62f);

    /// <summary>The cannon's lean (radians from vertical, toward the east).</summary>
    private const float HydroSeederLean = 0.5f;

    /// <summary>Length of the cannon's barrel from its pivot to the muzzle.</summary>
    private const float HydroSeederBarrel = 1.05f;

    /// <summary>Muzzle of the cloud cannon, where the vapour leaves.</summary>
    private static Vector3 HydroSeederMuzzle => HydroSeederCannon + (Roll(-HydroSeederLean) * new Vector3(0, HydroSeederBarrel + 0.12f, 0));

    /// <summary>Axis of the cartridge carousel.</summary>
    private static readonly Vector3 HydroSeederCarousel = new Vector3(0.52f, 0, 2.38f);

    /// <summary>Foot of the loading derrick's mast.</summary>
    private static readonly Vector3 HydroSeederDerrick = new Vector3(0.24f, 0, 1.5f);

    /// <summary>The seeding basin's water level.</summary>
    private const float HydroSeederWater = 0.06f;

    private static Material HydroSeederBlack => Palette.Paint(new Color(0.06f, 0.04f, 0.025f), 0, 1);

    /// <summary>Open water: deep, glossy blue.</summary>
    private static Material HydroSeederWaterMat => Palette.Paint(new Color(0.2f, 0.34f, 0.46f), 0.45f, 0.05f);

    /// <summary>Frosted hydro cartridge cores and foam: pale, bright.</summary>
    private static Material HydroSeederFrost => Palette.Weathered(new Color(0.8f, 0.86f, 0.9f), 0.05f, 0.3f, rust: 0f, grime: 0.15f, streaks: 0.1f, wear: 0.2f);

    /// <summary>Polished steel where things rub bright.</summary>
    private static Material HydroSeederPolished => Palette.Weathered(new Color(0.82f, 0.8f, 0.76f), 0.4f, 0.3f, rust: 0f, grime: 0.15f, streaks: 0.1f, wear: 0.6f);

    private static void HydroSeederBuild(Kit k, Color accent)
    {
        HydroSeederGround(k);
        HydroSeederVesselBody(k, accent);
        HydroSeederDome(k, accent);
        HydroSeederBasin(k, accent);
        HydroSeederSpillway(k, accent);
        HydroSeederCannonTurret(k, accent);
        HydroSeederCarouselRack(k, accent);
        HydroSeederDerrickArm(k, accent);
        HydroSeederPower(k, accent);
        HydroSeederPallet(k, accent);
    }

    /// <summary>A pallet of spare hydro cartridges waiting to be loaded, strapped in a composite tray on timber bearers.</summary>
    private static void HydroSeederPallet(Kit k, Color accent)
    {
        const float x0 = 1.0f, z0 = 2.35f;
        k.Slab(x0, z0 + 0.04f, 0.46f, 0.07f, 0.05f, Palette.Timber);
        k.Slab(x0, z0 + 0.36f, 0.46f, 0.07f, 0.05f, Palette.Timber);
        k.Slab(x0 - 0.02f, z0, 0.5f, 0.47f, 0.04f, Palette.HullDark, 0.05f);
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (i == 2 && j == 0)
                {
                    continue;
                }

                Vector3 at = new Vector3(x0 + 0.1f + (i * 0.15f), 0.09f, z0 + 0.09f + (j * 0.145f));
                k.Cyl(at, 0.06f, 0.03f, Palette.HullDark, -1, 12);
                k.Cyl(at + new Vector3(0, 0.03f, 0), 0.05f, 0.2f, HydroSeederFrost, -1, 12);
                k.Cyl(at + new Vector3(0, 0.23f, 0), 0.056f, 0.04f, Palette.HullDark, 0.045f, 12);
            }
        }

        k.Box(new Vector3(x0 + 0.23f, 0.2f, z0 + 0.235f), new Vector3(0.5f, 0.03f, 0.03f), Palette.Yellow);
        k.Box(new Vector3(x0 + 0.23f, 0.33f, z0 + 0.48f), new Vector3(0.18f, 0.08f, 0.01f), Palette.Paint(new Color(0.75f, 0.72f, 0.62f), 0, 0.5f));
        k.Box(new Vector3(x0 + 0.16f, 0.33f, z0 + 0.486f), new Vector3(0.03f, 0.03f, 0.01f), Palette.Glow(accent, 1.5f));

        // One spare lying on the ground beside the tray.
        k.Rod(new Vector3(x0 + 0.52f, 0.05f, z0 + 0.1f), new Vector3(x0 + 0.6f, 0.05f, z0 + 0.32f), 0.05f, HydroSeederFrost, 12);
    }

    /// <summary>A lamp beat: true on the frames a lamp with this offset is lit.</summary>
    private static bool HydroSeederBlink(Kit k, int offset, int period = 8, int on = 2) => (((int)(k.Phase * 16) + offset) % period) < on;

    /// <summary>Damp ground: a dark wet stain round the basin and under the vessel.</summary>
    private static void HydroSeederGround(Kit k)
    {
        Material wet = Palette.Paint(new Color(0.17f, 0.1f, 0.05f), 0.2f, 0.35f);
        k.Cyl(new Vector3(2.5f, 0, 2.62f), 0.45f, 0.005f, wet, -1, 14);
        k.Cyl(new Vector3(2.92f, 0, 2.5f), 0.2f, 0.004f, wet, -1, 10);
        k.Cyl(new Vector3(1.95f, 0, 2.0f), 0.22f, 0.004f, wet, -1, 10);
    }

    /// <summary>The melt vessel: a composite drum on six skirt legs, banded by induction heaters, with a sight tube, manway and ladder.</summary>
    private static void HydroSeederVesselBody(Kit k, Color accent)
    {
        Vector3 c = HydroSeederVessel;
        const float r = HydroSeederR;

        // Skirt legs on footings, a bottom cone between them.
        for (int i = 0; i < 6; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 6;
            Vector3 p = c + new Vector3(Mathf.Cos(a) * (r - 0.06f), 0, Mathf.Sin(a) * (r - 0.06f));
            k.Slab(p.X - 0.09f, p.Z - 0.09f, 0.18f, 0.18f, 0.04f, Palette.Concrete);
            k.Box(p + new Vector3(0, 0.04f + ((HydroSeederBase - 0.04f) / 2) + 0.02f, 0), new Vector3(0.1f, HydroSeederBase, 0.1f), Palette.HullDark, Yaw(-a));
            k.Cyl(p + new Vector3(0.05f, 0.04f, 0.05f), 0.022f, 0.025f, Palette.Steel, -1, 6);
            k.Cyl(p + new Vector3(-0.05f, 0.04f, -0.05f), 0.022f, 0.025f, Palette.Steel, -1, 6);
        }

        k.Cyl(c + new Vector3(0, 0.06f, 0), 0.22f, HydroSeederBase - 0.04f, Palette.HullDark, r - 0.05f, 24);
        k.Cyl(c + new Vector3(0, 0.02f, 0), 0.07f, 0.06f, Palette.Steel, -1, 10);

        // The shell: dark composite lower course, bone upper course.
        float mid = 0.5f;
        k.Cyl(c + new Vector3(0, HydroSeederBase, 0), r, mid - HydroSeederBase, Palette.HullDark, -1, 32);
        k.Cyl(c + new Vector3(0, mid, 0), r, HydroSeederShell - mid, Palette.Hull, -1, 32);

        // Induction heater bands: steel hoops with coil windings and accent lamps that pulse while melting.
        float glow = 0.5f + (0.5f * Mathf.Cos(k.Spin * 2));
        int band = 0;
        foreach (float y in new[] { 0.3f, 0.62f, 0.82f })
        {
            k.Cyl(c + new Vector3(0, y - 0.035f, 0), r + 0.025f, 0.07f, Palette.Steel, -1, 32);
            for (int i = 0; i < 14; i++)
            {
                float a = i * Mathf.Tau / 14;
                k.Box(c + new Vector3(Mathf.Cos(a) * (r + 0.04f), y, Mathf.Sin(a) * (r + 0.04f)), new Vector3(0.03f, 0.05f, 0.03f), Palette.Copper, Yaw(-a));
            }

            if (band != 2)
            {
                bool hot = band == 0 ? glow > 0.5f : glow <= 0.5f;
                for (int i = 0; i < 5; i++)
                {
                    float a = 0.45f + (i * 0.28f);
                    Material m = hot ? Palette.Glow(accent, 2.6f) : Palette.Dim(Palette.Glow(accent, 2.6f));
                    k.Box(c + new Vector3(Mathf.Cos(a) * (r + 0.05f), y, Mathf.Sin(a) * (r + 0.05f)), new Vector3(0.025f, 0.03f, 0.05f), m, Yaw(-a));
                }
            }

            band++;
        }

        k.Light(c + new Vector3(0.15f, 0.45f, r + 0.15f), accent, 0.4f, 0.06f + (0.05f * glow));

        // Vertical seam strips with rivet rows round the visible south arc.
        foreach (float a in new[] { 0.9f, 1.85f, 2.6f })
        {
            Vector3 n = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            k.Box(c + (n * (r + 0.008f)) + new Vector3(0, (HydroSeederBase + HydroSeederShell) / 2, 0), new Vector3(0.04f, HydroSeederShell - HydroSeederBase - 0.02f, 0.02f), Palette.HullDark, Yaw((Mathf.Pi / 2) - a));
            k.Rivets(c + (n * (r + 0.02f)) + new Vector3(0, HydroSeederBase + 0.04f, 0), c + (n * (r + 0.02f)) + new Vector3(0, 0.26f, 0), 2, 0.022f, Palette.Steel);
            k.Rivets(c + (n * (r + 0.02f)) + new Vector3(0, 0.38f, 0), c + (n * (r + 0.02f)) + new Vector3(0, 0.56f, 0), 2, 0.022f, Palette.Steel);
        }

        // Sight tube on the south face: a glass tube in a steel cage, the melt level glowing inside.
        float sa = 1.3f;
        Vector3 sn = new Vector3(Mathf.Cos(sa), 0, Mathf.Sin(sa));
        Vector3 sb = c + (sn * (r + 0.07f));
        k.Box(sb + new Vector3(0, 0.2f, 0), new Vector3(0.09f, 0.04f, 0.09f), Palette.Steel);
        k.Box(sb + new Vector3(0, 0.88f, 0), new Vector3(0.09f, 0.04f, 0.09f), Palette.Steel);
        float level = 0.42f + (0.22f * (0.5f - (0.5f * Mathf.Cos(k.Spin))));
        k.Cyl(sb + new Vector3(0, 0.22f, 0), 0.026f, level - 0.22f, Palette.Glow(accent, 1.6f), -1, 8);
        k.Cyl(sb + new Vector3(0, 0.22f, 0), 0.034f, 0.64f, Palette.ClearGlass, -1, 10);
        k.Rod(sb + new Vector3(0.05f, 0.22f, 0.02f), sb + new Vector3(0.05f, 0.86f, 0.02f), 0.008f, Palette.Steel, 4);
        k.Rod(sb + new Vector3(-0.05f, 0.22f, 0.02f), sb + new Vector3(-0.05f, 0.86f, 0.02f), 0.008f, Palette.Steel, 4);

        // Manway on the south-west arc: a bolted round hatch with a wheel latch and hinge.
        float ma = 2.15f;
        Vector3 mn = new Vector3(Mathf.Cos(ma), 0, Mathf.Sin(ma));
        Basis face = Yaw((Mathf.Pi / 2) - ma) * Pitch(Mathf.Pi / 2);
        Vector3 mc = c + (mn * (r + 0.02f)) + new Vector3(0, 0.36f, 0);
        k.Cyl(mc - (mn * 0.02f), 0.15f, 0.05f, Palette.HullDark, -1, 18);
        k.Group(mc + (mn * 0.03f), face).Ring(Vector3.Zero, 0.13f, 0.155f, Palette.Steel);
        Kit hatch = k.Group(mc + (mn * 0.04f), face);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Tau / 8;
            hatch.Cyl(new Vector3(Mathf.Cos(a) * 0.115f, 0, Mathf.Sin(a) * 0.115f), 0.022f, 0.02f, Palette.Steel, -1, 6);
        }

        hatch.Ring(new Vector3(0, 0.03f, 0), 0.04f, 0.055f, HydroSeederPolished);
        k.Box(mc + (mn * 0.05f) + (new Vector3(-mn.Z, 0, mn.X) * 0.16f), new Vector3(0.04f, 0.1f, 0.04f), Palette.Steel);

        // Ladder up the west side of the shell to the dome.
        k.Ladder(c + new Vector3(-r - 0.06f, 0.04f, 0.05f), c + new Vector3(-r - 0.06f, HydroSeederShell + 0.18f, 0.05f), Vector3.Left, Palette.Steel);

        // A cleaner replaced panel on the upper course and a gauge.
        float pa = 0.55f;
        Vector3 pn = new Vector3(Mathf.Cos(pa), 0, Mathf.Sin(pa));
        k.Box(c + (pn * (r + 0.005f)) + new Vector3(0, 0.72f, 0), new Vector3(0.26f, 0.16f, 0.015f), Palette.Weathered(new Color(0.62f, 0.59f, 0.52f), 0.08f, 0.45f, rust: 0.02f, grime: 0.3f, streaks: 0.2f, wear: 0.5f, panel: 0.3f), Yaw((Mathf.Pi / 2) - pa));
        k.Gauge(c + (new Vector3(Mathf.Cos(1.7f), 0, Mathf.Sin(1.7f)) * (r + 0.06f)) + new Vector3(0, 0.5f, 0));
    }

    /// <summary>The vessel's domed head: bolted flange, the cartridge feed hatch, a relief valve and vapour off-take.</summary>
    private static void HydroSeederDome(Kit k, Color accent)
    {
        Vector3 c = HydroSeederVessel + new Vector3(0, HydroSeederShell, 0);
        k.Cyl(c, HydroSeederR + 0.035f, 0.05f, Palette.HullDark, -1, 32);
        k.BoltCircle(c + new Vector3(0, 0.05f, 0), HydroSeederR, 20, Palette.Steel);

        // A shallow dome, dark composite, with bone segment plates over it.
        k.Cyl(c + new Vector3(0, 0.05f, 0), HydroSeederR - 0.02f, 0.1f, Palette.HullDark, HydroSeederR - 0.2f, 32);
        k.Cyl(c + new Vector3(0, 0.15f, 0), HydroSeederR - 0.2f, 0.06f, Palette.HullDark, HydroSeederR - 0.34f, 32);
        for (int i = 0; i < 6; i++)
        {
            float a = (i * Mathf.Tau / 6) + 0.25f;
            k.Box(c + new Vector3(Mathf.Cos(a) * 0.4f, 0.11f, Mathf.Sin(a) * 0.4f), new Vector3(0.18f, 0.018f, 0.14f), i % 2 == 0 ? Palette.Hull : Palette.HullDark, Yaw(-a) * Roll(-0.38f));
        }

        // Feed hatch: a raised collar with a hinged lid, a ring of lamps that light when a cartridge drops.
        Vector3 h = c + new Vector3(-0.12f, 0.21f, 0.05f);
        k.Cyl(h, 0.17f, 0.1f, Palette.Steel, 0.15f, 20);
        k.Cyl(h + new Vector3(0, 0.1f, 0), 0.12f, 0.006f, HydroSeederBlack, -1, 18);
        k.BoltCircle(h + new Vector3(0, 0.1f, 0), 0.145f, 10, Palette.DarkIron);
        bool feed = HydroSeederBlink(k, 10, 16, 5);
        Material ring = feed ? Palette.Glow(accent, 2.2f) : Palette.Dim(Palette.Glow(accent, 2.2f));
        k.Cyl(h + new Vector3(0, 0.1f, 0), 0.11f, 0.008f, ring, 0.1f, 18);
        k.Box(h + new Vector3(0, 0.12f, -0.2f), new Vector3(0.22f, 0.025f, 0.12f), Palette.Hull, Pitch(-0.9f));
        if (feed)
        {
            k.Light(h + new Vector3(0, 0.25f, 0), accent, 0.6f, 0.15f);
        }

        // Relief valve and its blow-off stub, and a vapour off-take that turns east toward the cannon.
        k.Cyl(c + new Vector3(0.28f, 0.1f, 0.32f), 0.04f, 0.16f, Palette.Steel, -1, 10);
        k.Cyl(c + new Vector3(0.28f, 0.26f, 0.32f), 0.06f, 0.05f, Palette.Paint(new Color(0.3f, 0.42f, 0.55f), 0.3f, 0.5f), 0.04f, 10);
        Vector3 off = c + new Vector3(0.3f, 0.1f, -0.22f);
        k.Cyl(off, 0.07f, 0.12f, Palette.HullDark, -1, 12);
        k.Pipe(0.055f, Palette.Steel, off + new Vector3(0, 0.12f, 0), off + new Vector3(0, 0.22f, 0), new Vector3(HydroSeederCannon.X - 0.2f, off.Y + 0.22f, off.Z), new Vector3(HydroSeederCannon.X - 0.2f, HydroSeederCannon.Y - 0.25f, HydroSeederCannon.Z));
        k.Valve(new Vector3(1.95f, off.Y + 0.28f, off.Z), Palette.Paint(new Color(0.3f, 0.42f, 0.55f), 0.3f, 0.5f));

        // Instrument box and a junction on the dome's north side.
        k.Slab(c.X - 0.32f, c.Z - 0.42f, 0.2f, 0.12f, 0.12f, Palette.Hull, c.Y + 0.08f);
        k.Box(new Vector3(c.X - 0.22f, c.Y + 0.17f, c.Z - 0.29f), new Vector3(0.12f, 0.06f, 0.01f), HydroSeederBlack);
        k.Box(new Vector3(c.X - 0.19f, c.Y + 0.17f, c.Z - 0.285f), new Vector3(0.03f, 0.03f, 0.01f), HydroSeederBlink(k, 1, 4, 2) ? Palette.Glow(accent, 2.5f) : Palette.Dim(Palette.Glow(accent, 2.5f)));
        k.Rivets(new Vector3(c.X + 0.12f, c.Y + 0.2f, c.Z + 0.08f), new Vector3(c.X + 0.36f, c.Y + 0.12f, c.Z + 0.2f), 4, 0.022f, Palette.Steel);

        // Railing round the north-east of the dome rim.
        float ry = c.Y + 0.24f;
        Vector3 prev = Vector3.Zero;
        for (int i = 0; i <= 5; i++)
        {
            float a = -2.6f + (i * 0.45f);
            Vector3 p = HydroSeederVessel + new Vector3(Mathf.Cos(a) * (HydroSeederR - 0.06f), ry, Mathf.Sin(a) * (HydroSeederR - 0.06f));
            k.Rod(new Vector3(p.X, c.Y + 0.05f, p.Z), p, 0.011f, Palette.Steel, 5);
            if (i > 0)
            {
                k.Rod(prev, p, 0.011f, Palette.Steel, 5);
            }

            prev = p;
        }
    }

    /// <summary>The seeding basin: a low concrete-rimmed pool of meltwater with ripples spreading from where the spillway falls in.</summary>
    private static void HydroSeederBasin(Kit k, Color accent)
    {
        const float x0 = 1.62f, z0 = 1.86f, w = 1.26f, d = 1.04f;

        // Rim: four concrete kerbs with steel cap strips; water inside.
        k.Slab(x0, z0, w, 0.1f, 0.14f, Palette.Concrete);
        k.Slab(x0, z0 + d - 0.1f, w, 0.1f, 0.14f, Palette.Concrete);
        k.Slab(x0, z0 + 0.1f, 0.1f, d - 0.2f, 0.14f, Palette.Concrete);
        k.Slab(x0 + w - 0.1f, z0 + 0.1f, 0.1f, d - 0.2f, 0.14f, Palette.Concrete);
        k.Slab(x0 + 0.1f, z0 + 0.1f, w - 0.2f, d - 0.2f, HydroSeederWater, HydroSeederWaterMat);
        foreach (Vector3 l in new[] { new Vector3(x0 + 0.85f, 0.058f, z0 + 0.3f), new Vector3(x0 + 0.3f, 0.058f, z0 + 0.75f) })
        {
            k.Cyl(l, 0.06f, 0.006f, Palette.Glow(accent, 1.2f), -1, 10);
            k.Ring(l + new Vector3(0, 0.004f, 0), 0.06f, 0.075f, Palette.Steel);
        }

        k.Pipe(0.04f, Palette.Steel, new Vector3(x0 + 0.12f, 0.06f, z0 + 0.15f), new Vector3(x0 + 0.6f, 0.06f, z0 + 0.15f));
        k.Light(new Vector3(x0 + (w / 2), 0.25f, z0 + (d / 2)), accent, 0.5f, 0.06f);
        k.Slab(x0 + 0.02f, z0 + d - 0.07f, w - 0.04f, 0.04f, 0.015f, HydroSeederPolished, 0.14f);
        k.Slab(x0 + w - 0.07f, z0 + 0.02f, 0.04f, d - 0.04f, 0.015f, HydroSeederPolished, 0.14f);
        k.Rivets(new Vector3(x0 + 0.1f, 0.16f, z0 + d - 0.05f), new Vector3(x0 + w - 0.1f, 0.16f, z0 + d - 0.05f), 7, 0.022f, Palette.DarkIron);

        // Ripples from the fall point, two rings, each expanding over half a loop.
        Vector3 fall = new Vector3(x0 + 0.42f, HydroSeederWater + 0.005f, z0 + 0.38f);
        for (int i = 0; i < 2; i++)
        {
            float t = ((k.Phase * 2) + (i * 0.5f)) % 1f;
            float rr = 0.08f + (t * 0.36f);
            if (t < 0.85f)
            {
                k.Ring(fall, rr, rr + 0.025f, t < 0.45f ? HydroSeederFrost : Palette.Paint(new Color(0.3f, 0.45f, 0.58f), 0.3f, 0.15f));
            }
        }

        // Foam where the water lands, and an accent depth marker post with level lamps.
        k.Cyl(fall, 0.09f, 0.012f, HydroSeederFrost, -1, 12);
        Vector3 post = new Vector3(x0 + w - 0.22f, 0, z0 + d - 0.24f);
        k.Cyl(post + new Vector3(0, HydroSeederWater, 0), 0.03f, 0.38f, Palette.HullDark, -1, 8);
        for (int i = 0; i < 3; i++)
        {
            bool lit = i == 0 || (i == 1 && !HydroSeederBlink(k, 0, 8, 3)) || (i == 2 && HydroSeederBlink(k, 2, 8, 3));
            k.Box(post + new Vector3(0, HydroSeederWater + 0.12f + (i * 0.09f), 0.03f), new Vector3(0.05f, 0.04f, 0.025f), lit ? Palette.Glow(accent, 2.4f) : Palette.Dim(Palette.Glow(accent, 2.4f)));
        }

        k.Ball(post + new Vector3(0, HydroSeederWater + 0.4f, 0), 0.03f, Palette.Steel);

        // Overflow weir on the east kerb with a drain pipe to the ground.
        k.Box(new Vector3(x0 + w - 0.05f, 0.13f, z0 + 0.5f), new Vector3(0.1f, 0.03f, 0.18f), Palette.Steel);
        k.Pipe(0.04f, Palette.Steel, new Vector3(x0 + w + 0.02f, 0.1f, z0 + 0.72f), new Vector3(x0 + w + 0.07f, 0.1f, z0 + 0.72f), new Vector3(x0 + w + 0.07f, 0.02f, z0 + 0.72f));
    }

    /// <summary>The spillway: an outlet spout on the vessel's south-east side, a sloping open chute with meltwater running down it into the basin.</summary>
    private static void HydroSeederSpillway(Kit k, Color accent)
    {
        Vector3 c = HydroSeederVessel;
        float oa = 0.7f;
        Vector3 on = new Vector3(Mathf.Cos(oa), 0, Mathf.Sin(oa));
        Vector3 top = c + (on * (HydroSeederR + 0.06f)) + new Vector3(0, 0.44f, 0);
        Vector3 end = new Vector3(2.04f, 0.2f, 2.24f);

        // Outlet: a flanged spout with a gate valve.
        k.Pipe(0.07f, Palette.Steel, c + (on * (HydroSeederR - 0.05f)) + new Vector3(0, 0.44f, 0), top + (on * 0.04f));
        k.Valve(top + (on * 0.02f) + new Vector3(0, 0.06f, 0), Palette.Paint(new Color(0.3f, 0.42f, 0.55f), 0.3f, 0.5f));

        // Chute: a U channel on two trestles, sloping down to the basin.
        Vector3 a = top + (on * 0.06f) - new Vector3(0, 0.05f, 0);
        Vector3 dir = (end - a).Normalized();
        float len = a.DistanceTo(end);
        Vector3 side = Vector3.Up.Cross(dir).Normalized();
        Basis b = Basis.LookingAt(dir, Vector3.Up);
        Vector3 mid = (a + end) / 2;
        k.Box(mid, new Vector3(0.18f, 0.025f, len), Palette.HullDark, b);
        k.Box(mid + (side * 0.09f) + new Vector3(0, 0.04f, 0), new Vector3(0.025f, 0.08f, len), Palette.Hull, b);
        k.Box(mid - (side * 0.09f) + new Vector3(0, 0.04f, 0), new Vector3(0.025f, 0.08f, len), Palette.Hull, b);
        k.Box(mid + new Vector3(0, 0.02f, 0), new Vector3(0.14f, 0.012f, len - 0.02f), Palette.Paint(new Color(0.24f, 0.34f, 0.4f), 0.4f, 0.1f), b);
        k.Rivets(a + (side * 0.105f) + new Vector3(0, 0.06f, 0), end + (side * 0.105f) + new Vector3(0, 0.06f, 0), 5, 0.022f, Palette.Steel);

        // Running water: pale streaks sliding down the chute, a quarter of its length per beat so the loop closes.
        for (int i = 0; i < 4; i++)
        {
            float t = (i + (k.Phase * 4)) % 4 / 4f;
            Vector3 p = a.Lerp(end, 0.06f + (t * 0.88f)) + new Vector3(0, 0.03f, 0) + (side * (i % 2 == 0 ? 0.03f : -0.025f));
            k.Box(p, new Vector3(0.05f, 0.01f, 0.12f), HydroSeederFrost, b);
        }

        // Trestles under the chute.
        foreach (float f in new[] { 0.3f, 0.72f })
        {
            Vector3 p = a.Lerp(end, f);
            k.Slab(p.X - 0.07f, p.Z - 0.07f, 0.14f, 0.14f, 0.03f, Palette.Concrete);
            k.Rod(new Vector3(p.X, 0.03f, p.Z) + (side * 0.06f), p + (side * 0.06f) - new Vector3(0, 0.02f, 0), 0.016f, Palette.HullDark, 6);
            k.Rod(new Vector3(p.X, 0.03f, p.Z) - (side * 0.06f), p - (side * 0.06f) - new Vector3(0, 0.02f, 0), 0.016f, Palette.HullDark, 6);
        }

        // The fall: a sheet of water dropping off the lip into the pool.
        k.Box(end + (dir * 0.04f) + new Vector3(0, -0.05f, 0), new Vector3(0.12f, 0.1f, 0.02f), HydroSeederFrost, b);
        k.Light(end + new Vector3(0, 0.15f, 0.1f), accent, 0.4f, 0.06f);
    }

    /// <summary>The cloud cannon: a slewing turret on a ringed plinth, its barrel leaning east, banded with spray rings and a spinning atomiser head at the muzzle.</summary>
    private static void HydroSeederCannonTurret(Kit k, Color accent)
    {
        Vector3 p = HydroSeederCannon;
        Vector3 g = new Vector3(p.X, 0, p.Z);

        // Plinth on four feet, a slewing ring and a turret drum.
        foreach (float a in new[] { 0.785f, 2.356f, 3.927f, 5.498f })
        {
            Vector3 f = g + new Vector3(Mathf.Cos(a) * 0.34f, 0, Mathf.Sin(a) * 0.34f);
            k.Slab(f.X - 0.07f, f.Z - 0.07f, 0.14f, 0.14f, 0.04f, Palette.Concrete);
            k.Rod(f + new Vector3(0, 0.04f, 0), g + new Vector3(Mathf.Cos(a) * 0.2f, 0.3f, Mathf.Sin(a) * 0.2f), 0.028f, Palette.HullDark, 8);
            k.Cyl(f + new Vector3(0.04f, 0.04f, 0), 0.02f, 0.025f, Palette.Steel, -1, 6);
        }

        k.Cyl(g + new Vector3(0, 0.28f, 0), 0.27f, 0.12f, Palette.HullDark, 0.26f, 24);
        k.Cyl(g + new Vector3(0, 0.4f, 0), 0.3f, 0.05f, Palette.Steel, -1, 28);
        k.BoltCircle(g + new Vector3(0, 0.45f, 0), 0.26f, 14, Palette.DarkIron);
        k.Cyl(g + new Vector3(0, 0.45f, 0), 0.24f, 0.22f, Palette.Hull, 0.22f, 24);
        k.Cyl(g + new Vector3(0, 0.67f, 0), 0.23f, 0.04f, Palette.HullDark, -1, 24);
        k.Vent(g + new Vector3(0, 0.56f, 0.235f), 0.18f, 0.12f, Vector3.Back, Palette.Steel);

        // Trunnion yoke: two cheeks holding the barrel's pivot.
        foreach (float z in new[] { -0.16f, 0.16f })
        {
            k.Box(new Vector3(p.X, p.Y - 0.04f, p.Z + z), new Vector3(0.2f, 0.2f, 0.05f), Palette.HullDark);
            k.Cyl(new Vector3(p.X, p.Y, p.Z + z + (z > 0 ? 0.025f : -0.045f)), 0.05f, 0.02f, Palette.Steel, -1, 10);
        }

        // The barrel: lean east, a tapered composite tube banded with steel spray rings.
        Kit bar = k.Group(p, Roll(-HydroSeederLean));
        bar.Cyl(new Vector3(0, -0.12f, 0), 0.13f, 0.24f, Palette.HullDark, -1, 18);
        bar.Cyl(new Vector3(0, 0.12f, 0), 0.12f, HydroSeederBarrel - 0.12f, Palette.Hull, 0.09f, 18);
        bar.Rivets(new Vector3(0.0f, 0.2f, 0.12f), new Vector3(0, HydroSeederBarrel - 0.15f, 0.09f), 5, 0.022f, Palette.Steel);
        int ring = 0;
        foreach (float y in new[] { 0.3f, 0.58f, 0.86f })
        {
            float rr = 0.12f - (y * 0.03f);
            bar.Cyl(new Vector3(0, y, 0), rr + 0.02f, 0.05f, Palette.Steel, -1, 18);
            float t = ((k.Phase * 2) - (ring * 0.2f)) % 1f;
            if (t < 0)
            {
                t += 1;
            }

            Material m = t < 0.3f ? Palette.Glow(accent, 2.8f) : Palette.Dim(Palette.Glow(accent, 2.8f));
            for (int i = 0; i < 4; i++)
            {
                float a = (i * Mathf.Tau / 4) + 0.6f;
                bar.Box(new Vector3(Mathf.Cos(a) * (rr + 0.025f), y + 0.025f, Mathf.Sin(a) * (rr + 0.025f)), new Vector3(0.035f, 0.03f, 0.035f), m, Yaw(-a));
            }

            ring++;
        }

        // Muzzle: a flared bell, dark bore, glowing atomiser and a spinning four-vane spray head.
        float my = HydroSeederBarrel;
        bar.Cyl(new Vector3(0, my, 0), 0.1f, 0.08f, Palette.Steel, 0.15f, 18);
        bar.Cyl(new Vector3(0, my + 0.08f, 0), 0.13f, 0.005f, HydroSeederBlack, -1, 18);
        float throb = 0.5f + (0.5f * Mathf.Cos(k.Spin * 4));
        bar.Cyl(new Vector3(0, my + 0.04f, 0), 0.06f, 0.06f, Palette.Glow(accent, throb > 0.5f ? 1.6f : 1.0f), 0.02f, 12);
        Kit head = bar.Group(new Vector3(0, my + 0.1f, 0), Yaw(k.Spin * 2));
        head.Cyl(Vector3.Zero, 0.03f, 0.04f, HydroSeederPolished, -1, 8);
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            head.Box(new Vector3(Mathf.Cos(a) * 0.08f, 0.02f, Mathf.Sin(a) * 0.08f), new Vector3(0.13f, 0.012f, 0.04f), HydroSeederPolished, Yaw(-a) * Pitch(0.5f));
        }

        k.Light(HydroSeederMuzzle - new Vector3(0, 0.05f, 0), accent, 0.8f, 0.18f + (0.1f * throb));

        // Elevation ram from the turret to the barrel's underside.
        Vector3 ramFoot = g + new Vector3(-0.18f, 0.68f, 0.12f);
        Vector3 ramTop = p + (Roll(-HydroSeederLean) * new Vector3(-0.12f, 0.45f, 0.12f));
        k.Rod(ramFoot, ramFoot.Lerp(ramTop, 0.55f), 0.03f, Palette.HullDark, 8);
        k.Rod(ramFoot.Lerp(ramTop, 0.5f), ramTop, 0.018f, HydroSeederPolished, 8);
    }

    /// <summary>The cartridge magazine: a turntable carousel of frosted hydro cartridges in a cage, indexing slowly.</summary>
    private static void HydroSeederCarouselRack(Kit k, Color accent)
    {
        Vector3 c = HydroSeederCarousel;

        // Base: a composite drum on a concrete pad corner footings.
        foreach (float a in new[] { 0.3f, 2.4f, 4.4f })
        {
            Vector3 f = c + new Vector3(Mathf.Cos(a) * 0.3f, 0, Mathf.Sin(a) * 0.3f);
            k.Slab(f.X - 0.08f, f.Z - 0.08f, 0.16f, 0.16f, 0.04f, Palette.Concrete);
        }

        k.Cyl(c + new Vector3(0, 0.04f, 0), 0.36f, 0.1f, Palette.HullDark, 0.35f, 24);
        k.Cyl(c + new Vector3(0, 0.14f, 0), 0.38f, 0.03f, Palette.Steel, -1, 28);

        // Turntable: an eighth of a turn per loop (the 8 cartridges' symmetry).
        Kit t = k.Group(c + new Vector3(0, 0.17f, 0), Yaw(-k.Spin / 8));
        t.Cyl(Vector3.Zero, 0.35f, 0.03f, Palette.Hull, -1, 24);
        t.BoltCircle(new Vector3(0, 0.03f, 0), 0.1f, 6, Palette.Steel);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Tau / 8;
            Vector3 at = new Vector3(Mathf.Cos(a) * 0.25f, 0.03f, Mathf.Sin(a) * 0.25f);
            t.Cyl(at, 0.065f, 0.04f, Palette.HullDark, -1, 12);
            t.Cyl(at + new Vector3(0, 0.04f, 0), 0.05f, 0.3f, HydroSeederFrost, -1, 12);
            t.Cyl(at + new Vector3(0, 0.29f, 0), 0.054f, 0.022f, i % 3 == 0 ? Palette.Dim(Palette.Glow(accent, 1.2f)) : Palette.Glow(accent, 0.6f), -1, 12);
            t.Cyl(at + new Vector3(0, 0.34f, 0), 0.06f, 0.05f, Palette.HullDark, 0.04f, 12);
        }

        // Centre column and top spider holding the cage.
        t.Cyl(new Vector3(0, 0.03f, 0), 0.05f, 0.48f, Palette.Steel, -1, 10);
        for (int i = 0; i < 4; i++)
        {
            float a = (i * Mathf.Tau / 4) + (Mathf.Tau / 16);
            t.Rod(new Vector3(0, 0.48f, 0), new Vector3(Mathf.Cos(a) * 0.34f, 0.44f, Mathf.Sin(a) * 0.34f), 0.012f, Palette.HullDark, 5);
            t.Rod(new Vector3(Mathf.Cos(a) * 0.34f, 0.0f, Mathf.Sin(a) * 0.34f), new Vector3(Mathf.Cos(a) * 0.34f, 0.44f, Mathf.Sin(a) * 0.34f), 0.012f, Palette.Steel, 5);
        }

        t.Ring(new Vector3(0, 0.44f, 0), 0.32f, 0.35f, Palette.Steel);
        t.Cyl(new Vector3(0, 0.48f, 0), 0.07f, 0.04f, Palette.HullDark, -1, 10);

    }

    /// <summary>The loading derrick: a mast with a slewing jib that swings a cartridge from the carousel over to the feed hatch and back.</summary>
    private static void HydroSeederDerrickArm(Kit k, Color accent)
    {
        Vector3 b = HydroSeederDerrick;
        const float top = 1.55f;
        k.Slab(b.X - 0.12f, b.Z - 0.12f, 0.24f, 0.24f, 0.05f, Palette.Concrete);
        k.BoltCircle(b + new Vector3(0, 0.05f, 0), 0.09f, 6, Palette.Steel);
        k.Cyl(b + new Vector3(0, 0.05f, 0), 0.08f, 0.12f, Palette.HullDark, 0.06f, 12);
        k.Cyl(b + new Vector3(0, 0.17f, 0), 0.045f, top - 0.17f, Palette.Steel, 0.035f, 12);

        // Braces to the vessel's skirt.
        k.Rod(b + new Vector3(0, 0.9f, 0), HydroSeederVessel + new Vector3(-HydroSeederR, 0.75f, 0.2f), 0.014f, Palette.HullDark, 5);

        // Winch drum on the mast, its handle turning once per loop.
        Vector3 w = b + new Vector3(0, 0.45f, 0.07f);
        k.Box(w, new Vector3(0.14f, 0.1f, 0.06f), Palette.HullDark);
        Kit crank = k.Group(w + new Vector3(0, 0, 0.04f), Pitch(Mathf.Pi / 2) * Yaw(k.Spin));
        crank.Cyl(Vector3.Zero, 0.04f, 0.02f, Palette.Steel, -1, 10);
        crank.Box(new Vector3(0.04f, 0.02f, 0), new Vector3(0.08f, 0.015f, 0.02f), Palette.Yellow);

        // The jib: swings from over the carousel (south) to over the feed hatch (north-east), once per loop.
        float swing = 0.385f + (0.885f * Mathf.Cos(k.Spin));
        Kit jib = k.Group(b + new Vector3(0, top, 0), Yaw(-swing));
        jib.Cyl(new Vector3(0, -0.06f, 0), 0.07f, 0.08f, Palette.HullDark, -1, 12);
        const float reach = 0.9f;
        jib.Box(new Vector3(reach / 2, 0.03f, 0), new Vector3(reach + 0.1f, 0.08f, 0.09f), Palette.Hull);
        jib.Box(new Vector3(reach / 2, 0.075f, 0), new Vector3(reach - 0.1f, 0.015f, 0.05f), HydroSeederPolished);
        jib.Rivets(new Vector3(0.1f, 0.03f, 0.047f), new Vector3(reach - 0.05f, 0.03f, 0.047f), 6, 0.022f, Palette.Steel);
        jib.Box(new Vector3(-0.16f, 0.0f, 0), new Vector3(0.16f, 0.12f, 0.1f), Palette.HullDark);
        jib.Rod(new Vector3(0, 0.25f, 0), new Vector3(reach - 0.05f, 0.06f, 0), 0.01f, Palette.Steel, 5);
        jib.Rod(new Vector3(0, 0.25f, 0), new Vector3(-0.16f, 0.06f, 0), 0.01f, Palette.Steel, 5);
        jib.Rod(new Vector3(0, 0.0f, 0), new Vector3(0, 0.27f, 0), 0.016f, Palette.Steel, 6);
        bool lamp = HydroSeederBlink(k, 3, 8, 2);
        jib.Ball(new Vector3(0, 0.29f, 0), 0.03f, lamp ? Palette.Glow(accent, 3f) : Palette.Dim(Palette.Glow(accent, 3f)));

        // Hook block and a cartridge in its grab: lifted high while slewing, low at both ends.
        float lift = 0.25f + (0.2f * Mathf.Abs(Mathf.Sin(k.Spin)));
        Vector3 hook = new Vector3(reach - 0.06f, -lift, 0);
        jib.Rod(new Vector3(reach - 0.06f, 0, 0), hook, 0.006f, Palette.Rubber, 4);
        jib.Box(hook, new Vector3(0.07f, 0.05f, 0.07f), Palette.Yellow);
        jib.Cyl(hook - new Vector3(0, 0.3f, 0), 0.05f, 0.27f, HydroSeederFrost, -1, 12);
        jib.Cyl(hook - new Vector3(0, 0.17f, 0), 0.056f, 0.03f, Palette.Glow(accent, 1.2f), -1, 12);
        jib.Cyl(hook - new Vector3(0, 0.05f, 0), 0.06f, 0.03f, Palette.HullDark, -1, 12);
    }

    /// <summary>Power entry: a transformer cabinet in the north-west with an insulated stub and a cable loom to the vessel.</summary>
    private static void HydroSeederPower(Kit k, Color accent)
    {
        Vector3 b = new Vector3(0.3f, 0, 0.26f);
        k.Slab(b.X - 0.17f, b.Z - 0.12f, 0.34f, 0.24f, 0.04f, Palette.Concrete);
        k.Bevel(b.X - 0.14f, b.Z - 0.09f, 0.28f, 0.18f, 0.36f, 0.03f, Palette.HullDark, 0.04f);
        k.Slab(b.X - 0.15f, b.Z - 0.1f, 0.3f, 0.2f, 0.03f, Palette.Hull, 0.4f);
        k.Vent(new Vector3(b.X - 0.04f, 0.24f, b.Z + 0.095f), 0.14f, 0.16f, Vector3.Back, Palette.Steel);
        k.Box(new Vector3(b.X + 0.09f, 0.3f, b.Z + 0.095f), new Vector3(0.04f, 0.04f, 0.02f), HydroSeederBlink(k, 5, 8, 4) ? Palette.Glow(accent, 2.5f) : Palette.Dim(Palette.Glow(accent, 2.5f)));
        foreach (float x in new[] { -0.06f, 0.06f })
        {
            k.Cyl(new Vector3(b.X + x, 0.43f, b.Z), 0.025f, 0.1f, HydroSeederFrost, 0.02f, 8);
        }

        k.Cable(new Vector3(b.X + 0.14f, 0.3f, b.Z), HydroSeederVessel + new Vector3(-0.45f, 0.55f, -0.38f), 0.12f, Palette.Rubber);
        k.Cable(new Vector3(b.X + 0.14f, 0.22f, b.Z + 0.04f), HydroSeederVessel + new Vector3(-0.42f, 0.32f, -0.42f), 0.08f, Palette.Rubber);
    }
}
