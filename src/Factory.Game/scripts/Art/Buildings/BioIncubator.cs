using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Bio Incubator: a culture drum and a glass growing vault wake seed pods, and a slewing pod mortar lobs them over the land.</summary>
    private static ModelDef BioIncubatorModel => new("bio-incubator", 3, 3, 2.1f, BioIncubatorBuild, Frames: 16, Fps: 8, Glows: true, Reach: 1.2f, Overhang: 0.3f, Puffs: [(new Vector3(2.66f, 1.45f, 0.68f), Emit.Vapor), (new Vector3(0.7f, 1.78f, 0.75f), Emit.Steam)]);

    /// <summary>Axis of the culture drum.</summary>
    private static readonly Vector3 BioIncubatorDrum = new Vector3(0.68f, 0, 0.74f);

    /// <summary>Axis of the pod mortar turret.</summary>
    private static readonly Vector3 BioIncubatorTurret = new Vector3(2.28f, 0, 0.95f);

    /// <summary>Axis of the seed pod hopper.</summary>
    private static readonly Vector3 BioIncubatorHopper = new Vector3(2.38f, 0, 2.25f);

    /// <summary>Growing vault: west end, east end, axis z, kerb top and vault radius.</summary>
    private const float BioIncubatorVaultX0 = 0.16f, BioIncubatorVaultX1 = 1.88f, BioIncubatorVaultZ = 2.08f, BioIncubatorVaultY = 0.26f, BioIncubatorVaultR = 0.46f;

    private static Material BioIncubatorBlack => Palette.Paint(new Color(0.04f, 0.03f, 0.022f), 0, 1);

    /// <summary>Dark loam in the growing beds.</summary>
    private static Material BioIncubatorSoil => Palette.Weathered(new Color(0.2f, 0.13f, 0.08f), 0f, 0.95f, rust: 0f, grime: 0.6f, streaks: 0f, wear: 0.1f);

    /// <summary>Seedling leaves: a muted living green.</summary>
    private static Material BioIncubatorLeaf => Palette.Weathered(new Color(0.2f, 0.34f, 0.14f), 0f, 0.7f, rust: 0f, grime: 0.2f, streaks: 0f, wear: 0.3f, wearColor: new Color(0.45f, 0.62f, 0.3f));

    /// <summary>Seed pod shells: a pale husk.</summary>
    private static Material BioIncubatorPod => Palette.Weathered(new Color(0.55f, 0.6f, 0.38f), 0f, 0.5f, rust: 0f, grime: 0.3f, streaks: 0f, wear: 0.6f, wearColor: new Color(0.82f, 0.86f, 0.62f));

    private static readonly System.Lazy<StandardMaterial3D> BioIncubatorGlassCache = new System.Lazy<StandardMaterial3D>(BioIncubatorWarmGlass);

    /// <summary>Old greenhouse glass, yellowed and dusty: the clear glass with a warm tint, so the vault's darks stay warm.</summary>
    private static Material BioIncubatorGlass => BioIncubatorGlassCache.Value;

    private static StandardMaterial3D BioIncubatorWarmGlass()
    {
        StandardMaterial3D m = (StandardMaterial3D)((StandardMaterial3D)Palette.ClearGlass).Duplicate();
        m.AlbedoColor = new Color(0.46f, 0.38f, 0.22f, 0.45f);

        return m;
    }

    private static void BioIncubatorBuild(Kit k, Color accent)
    {
        BioIncubatorVault(k, accent);
        BioIncubatorCulture(k, accent);
        BioIncubatorMortar(k, accent);
        BioIncubatorFeed(k);
        BioIncubatorLines(k);
        BioIncubatorPower(k, accent);
    }

    /// <summary>A lamp beat: true on the frames a lamp with this offset is lit.</summary>
    private static bool BioIncubatorBlink(Kit k, int offset, int period = 8, int on = 2) => (((int)(k.Phase * 16) + offset) % period) < on;

    /// <summary>Four legs on concrete footings with anchor bolts, round a centre.</summary>
    private static void BioIncubatorLegs(Kit k, Vector3 c, float spread, float top, float radius, float start = 0.785f)
    {
        for (int i = 0; i < 4; i++)
        {
            float a = start + (i * Mathf.Pi / 2);
            Vector3 foot = c + new Vector3(Mathf.Cos(a) * spread, 0, Mathf.Sin(a) * spread);
            k.Slab(foot.X - 0.07f, foot.Z - 0.07f, 0.14f, 0.14f, 0.045f, Palette.Concrete);
            k.Cyl(foot + new Vector3(0.045f, 0.045f, 0.045f), 0.022f, 0.025f, Palette.Steel, -1, 6);
            k.Cyl(foot + new Vector3(-0.045f, 0.045f, 0.045f), 0.022f, 0.025f, Palette.Steel, -1, 6);
            k.Rod(foot + new Vector3(0, 0.045f, 0), foot + new Vector3(0, top, 0), radius, Palette.HullDark, 8);
            k.Box(foot + new Vector3(0, 0.07f, 0), new Vector3(radius * 3, 0.04f, radius * 3), Palette.HullDark);
        }
    }

    /// <summary>The growing vault: a ribbed glass barrel vault on a composite kerb, seedling trays and grow lamps inside, composite gables.</summary>
    private static void BioIncubatorVault(Kit k, Color accent)
    {
        const float x0 = BioIncubatorVaultX0, x1 = BioIncubatorVaultX1, zc = BioIncubatorVaultZ, y0 = BioIncubatorVaultY, r = BioIncubatorVaultR;
        float len = x1 - x0;

        // Footings under the kerb, kerb with a bone cap rail and rivets.
        foreach (float x in new[] { x0 + 0.12f, (x0 + x1) / 2, x1 - 0.12f })
        {
            foreach (float z in new[] { zc - r + 0.05f, zc + r - 0.05f })
            {
                k.Slab(x - 0.09f, z - 0.09f, 0.18f, 0.18f, 0.04f, Palette.Concrete);
            }
        }

        k.Bevel(x0, zc - r - 0.04f, len, (2 * r) + 0.08f, y0 - 0.06f, 0.06f, Palette.HullDark, 0.04f);
        foreach (float z in new[] { zc - r - 0.02f, zc + r + 0.02f })
        {
            k.Box(new Vector3((x0 + x1) / 2, y0 - 0.01f, z), new Vector3(len + 0.02f, 0.03f, 0.07f), Palette.Hull);
        }

        float sz = zc + r + 0.04f;
        k.Rivets(new Vector3(x0 + 0.1f, 0.12f, sz + 0.005f), new Vector3(x1 - 0.1f, 0.12f, sz + 0.005f), 12, 0.022f, Palette.Steel);

        // Status lamps along the kerb's south face: a chase showing the growth cycle.
        for (int i = 0; i < 4; i++)
        {
            bool lit = BioIncubatorBlink(k, 8 - (i * 2), 8, 3);
            k.Box(new Vector3(x0 + 0.35f + (i * 0.1f), 0.17f, sz + 0.01f), new Vector3(0.055f, 0.045f, 0.025f), lit ? Palette.Glow(accent, 2.5f) : Palette.Dim(Palette.Glow(accent, 2.5f)));
        }

        k.Box(new Vector3(x0 + 0.5f, 0.17f, sz + 0.002f), new Vector3(0.45f, 0.08f, 0.012f), BioIncubatorBlack);
        k.Vent(new Vector3(x1 - 0.4f, 0.15f, sz + 0.01f), 0.36f, 0.12f, Vector3.Back, Palette.Steel);

        // Inside: dark soil bed, two seedling trays with a glowing culture mat and rows of seedlings.
        k.Slab(x0 + 0.1f, zc - r + 0.04f, len - 0.2f, (2 * r) - 0.08f, 0.01f, BioIncubatorSoil, y0);
        float pulse = 0.5f + (0.5f * Mathf.Cos(k.Spin * 2));
        for (int t = -1; t <= 1; t += 2)
        {
            float tz = zc + (t * 0.19f);
            k.Slab(x0 + 0.14f, tz - 0.1f, len - 0.28f, 0.2f, 0.05f, Palette.Steel, y0);
            k.Slab(x0 + 0.16f, tz - 0.08f, len - 0.32f, 0.16f, 0.006f, Palette.Glow(accent, 0.2f), y0 + 0.05f);
            int n = 12;
            for (int i = 0; i < n; i++)
            {
                float x = x0 + 0.22f + (i * (len - 0.44f) / (n - 1));
                float h = 0.05f + (0.03f * (((i * 7) + t + 3) % 4));
                Vector3 b = new Vector3(x, y0 + 0.056f, tz + (i % 2 * 0.05f) - 0.025f);
                k.Rod(b, b + new Vector3(0, h, 0), 0.008f, BioIncubatorLeaf, 4);
                k.Ball(b + new Vector3(0, h, 0), 0.03f + (0.006f * (i % 3)), BioIncubatorLeaf);
            }
        }

        // Grow lamp bar under the ridge, pulsing.
        float ly = y0 + r - 0.08f;
        k.Box(new Vector3((x0 + x1) / 2, ly + 0.02f, zc), new Vector3(len - 0.2f, 0.025f, 0.06f), Palette.HullDark);
        // Short lamp modules rather than one long tube, so the light stays inside the vault instead of spilling
        // a wide halo over the ground.
        const int lamps = 11;
        float pitch = (len - 0.24f) / lamps;
        for (int i = 0; i < lamps; i++)
        {
            k.Box(new Vector3(x0 + 0.12f + ((i + 0.5f) * pitch), ly, zc), new Vector3(pitch - 0.018f, 0.015f, 0.035f), Palette.Glow(new Color(0.9f, 1f, 0.8f), 0.9f + (0.5f * pulse)));
        }

        k.Light(new Vector3(x0 + (len * 0.3f), ly - 0.12f, zc), new Color(0.85f, 1f, 0.75f), 0.42f, 0.06f + (0.04f * pulse));
        k.Light(new Vector3(x0 + (len * 0.7f), ly - 0.12f, zc), new Color(0.85f, 1f, 0.75f), 0.42f, 0.06f + (0.04f * pulse));

        // The glass vault: tangent panels round the half circle, the lowest course solid composite knee walls.
        const int segs = 8;
        for (int i = 0; i < segs; i++)
        {
            float th = (i + 0.5f) * Mathf.Pi / segs;
            Vector3 at = new Vector3((x0 + x1) / 2, y0 + (Mathf.Sin(th) * r), zc + (Mathf.Cos(th) * r));
            k.Box(at, new Vector3(len - 0.1f, 0.012f, 2 * r * Mathf.Sin(Mathf.Pi / (2 * segs)) * 1.02f), i == 0 || i == segs - 1 ? Palette.HullDark : BioIncubatorGlass, Pitch((Mathf.Pi / 2) - th));
        }

        // A canvas shade cloth drawn over the north slope of the east half, its roller at the ridge.
        Material canvas = Palette.Weathered(new Color(0.46f, 0.38f, 0.28f), 0f, 0.9f, rust: 0f, grime: 0.6f, streaks: 0.5f, wear: 0.3f, panel: 0.2f);
        for (int i = segs / 2; i < segs - 1; i++)
        {
            float th = (i + 0.5f) * Mathf.Pi / segs;
            Vector3 at = new Vector3(x0 + (len * 0.68f), y0 + (Mathf.Sin(th) * (r + 0.02f)), zc + (Mathf.Cos(th) * (r + 0.02f)));
            k.Box(at, new Vector3(len * 0.5f, 0.01f, 2 * r * Mathf.Sin(Mathf.Pi / (2 * segs)) * 1.05f), canvas, Pitch((Mathf.Pi / 2) - th));
        }

        k.Rod(new Vector3(x0 + (len * 0.42f), y0 + r + 0.05f, zc - 0.05f), new Vector3(x1 - 0.06f, y0 + r + 0.05f, zc - 0.05f), 0.03f, canvas, 10);

        // Steel ribs every so often, and a ridge purlin.
        int ribs = 7;
        for (int j = 0; j < ribs; j++)
        {
            float x = x0 + 0.06f + (j * (len - 0.12f) / (ribs - 1));
            for (int i = 0; i < segs; i++)
            {
                float a0 = i * Mathf.Pi / segs, a1 = (i + 1) * Mathf.Pi / segs;
                float rr = r + 0.012f;
                k.Rod(new Vector3(x, y0 + (Mathf.Sin(a0) * rr), zc + (Mathf.Cos(a0) * rr)), new Vector3(x, y0 + (Mathf.Sin(a1) * rr), zc + (Mathf.Cos(a1) * rr)), 0.016f, Palette.Steel, 6);
            }

            k.Ball(new Vector3(x, y0 + 0.01f, zc + r + 0.02f), 0.026f, Palette.DarkIron);
        }

        foreach (float th in new[] { 0.2f, Mathf.Pi - 0.2f })
        {
            k.Rivets(new Vector3(x0 + 0.2f, y0 + (Mathf.Sin(th) * (r + 0.01f)), zc + (Mathf.Cos(th) * (r + 0.01f))), new Vector3(x1 - 0.2f, y0 + (Mathf.Sin(th) * (r + 0.01f)), zc + (Mathf.Cos(th) * (r + 0.01f))), 12, 0.022f, Palette.Steel);
        }

        k.Rod(new Vector3(x0 + 0.04f, y0 + r + 0.025f, zc), new Vector3(x1 - 0.04f, y0 + r + 0.025f, zc), 0.022f, Palette.HullDark, 8);
        k.Rivets(new Vector3(x0 + 0.15f, y0 + r + 0.05f, zc), new Vector3(x1 - 0.15f, y0 + r + 0.05f, zc), 10, 0.022f, Palette.Steel);

        // A roof vent flap halfway along, propped open.
        Vector3 fp = new Vector3(x0 + (len * 0.8f), y0 + (Mathf.Sin(2.0f) * r) + 0.02f, zc + (Mathf.Cos(2.0f) * r));
        k.Box(fp + new Vector3(0, 0.06f, -0.02f), new Vector3(0.22f, 0.018f, 0.14f), Palette.HullDark, Pitch(-0.9f));
        k.Rod(fp, fp + new Vector3(0.09f, 0.08f, -0.02f), 0.01f, Palette.Steel, 4);

        // Shoulder purlins: they catch the light along the curve.
        foreach (float th in new[] { Mathf.Pi / 4, 3 * Mathf.Pi / 4 })
        {
            k.Rod(new Vector3(x0 + 0.04f, y0 + (Mathf.Sin(th) * (r + 0.015f)), zc + (Mathf.Cos(th) * (r + 0.015f))), new Vector3(x1 - 0.04f, y0 + (Mathf.Sin(th) * (r + 0.015f)), zc + (Mathf.Cos(th) * (r + 0.015f))), 0.013f, Palette.Steel, 6);
        }

        // Composite gables at each end, stepped to the arc, with a door in the west one.
        foreach (float gx in new[] { x0 + 0.02f, x1 - 0.02f })
        {
            const int steps = 6;
            for (int s = 0; s < steps; s++)
            {
                float yb = s * r / steps;
                float ym = (s + 0.5f) * r / steps;
                float half = Mathf.Sqrt((r * r) - (ym * ym));
                k.Box(new Vector3(gx, y0 + yb + (r / steps / 2), zc), new Vector3(0.05f, (r / steps) + 0.004f, 2 * half), Palette.HullDark);
            }

            k.Rivets(new Vector3(gx + (gx < 1 ? -0.03f : 0.03f), y0 + 0.05f, zc - r + 0.08f), new Vector3(gx + (gx < 1 ? -0.03f : 0.03f), y0 + 0.05f, zc + r - 0.08f), 6, 0.022f, Palette.Steel);
        }

        k.Box(new Vector3(x0 - 0.01f, y0 + 0.16f, zc + 0.05f), new Vector3(0.02f, 0.3f, 0.2f), Palette.Hull);
        k.Box(new Vector3(x0 - 0.025f, y0 + 0.16f, zc + 0.13f), new Vector3(0.02f, 0.04f, 0.025f), Palette.Steel);
        k.Slab(x0 - 0.16f, zc - 0.07f, 0.14f, 0.24f, 0.04f, Palette.Concrete);

        // Loam spilled at the door and along the south kerb.
        foreach (Vector3 h in new[] { new Vector3(x0 - 0.2f, 0.07f, zc - 0.1f), new Vector3(x0 - 0.22f, 0.05f, zc + 0.12f), new Vector3(x0 + 0.45f, 0.05f, zc + r + 0.1f), new Vector3(x1 - 0.55f, 0.06f, zc + r + 0.1f) })
        {
            k.Ball(new Vector3(h.X, 0, h.Z), h.Y, BioIncubatorSoil, true);
        }
    }

    /// <summary>The culture drum: a bone tank on legs with a glass sight band of glowing broth, a stirrer turning inside, a domed lid with motor and breather stack, ladder.</summary>
    private static void BioIncubatorCulture(Kit k, Color accent)
    {
        Vector3 c = BioIncubatorDrum;
        const float r = 0.4f, yb = 0.24f, yg0 = 0.5f, yg1 = 0.86f, yt = 1.16f;
        BioIncubatorLegs(k, c, 0.3f, yb + 0.02f, 0.035f);

        // Lower shell, sight band, upper shell, lid.
        k.Cyl(c + new Vector3(0, yb, 0), r - 0.06f, 0.06f, Palette.HullDark, r, 28);
        k.Cyl(c + new Vector3(0, yb + 0.06f, 0), r, yg0 - yb - 0.06f, Palette.Hull, -1, 28);
        k.Cyl(c + new Vector3(0, yg0 - 0.03f, 0), r + 0.02f, 0.05f, Palette.Steel, -1, 28);
        k.Cyl(c + new Vector3(0, yg0, 0), r - 0.05f, yg1 - yg0 - 0.08f, Palette.Glow(accent, 0.2f), -1, 24);
        k.Cyl(c + new Vector3(0, yg0, 0), r - 0.01f, yg1 - yg0, BioIncubatorGlass, -1, 28);
        k.Cyl(c + new Vector3(0, yg1 - 0.02f, 0), r + 0.02f, 0.05f, Palette.Steel, -1, 28);
        k.Cyl(c + new Vector3(0, yg1 + 0.03f, 0), r, yt - yg1 - 0.03f, Palette.HullDark, -1, 28);
        k.Cyl(c + new Vector3(0, yt, 0), r + 0.015f, 0.04f, Palette.Hull, -1, 28);
        k.BoltCircle(c + new Vector3(0, yt + 0.04f, 0), r - 0.03f, 16, Palette.Steel);
        k.Ball(c + new Vector3(0, yt + 0.04f, 0), r - 0.06f, Palette.Hull, true);

        // Sight band mullions.
        for (int i = 0; i < 8; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 8;
            k.Box(c + new Vector3(Mathf.Cos(a) * r, (yg0 + yg1) / 2, Mathf.Sin(a) * r), new Vector3(0.03f, yg1 - yg0, 0.035f), Palette.HullDark, Yaw(-a));
        }

        // Stirrer paddles turning once per loop, and bubbles rising through the broth.
        Kit st = k.Group(c + new Vector3(0, yg0 + 0.04f, 0), Yaw(-k.Spin));
        st.Rod(Vector3.Zero, new Vector3(0, yg1 - yg0, 0), 0.02f, Palette.Steel, 6);
        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.Tau / 3;
            st.Box(new Vector3(Mathf.Cos(a) * 0.17f, 0.12f, Mathf.Sin(a) * 0.17f), new Vector3(0.28f, 0.12f, 0.025f), Palette.HullDark, Yaw(-a));
        }

        for (int i = 0; i < 5; i++)
        {
            float t = (k.Phase + (i * 0.2f)) % 1f;
            float a = i * 2.4f;
            float rr = 0.18f + (0.06f * (i % 2));
            k.Ball(c + new Vector3(Mathf.Cos(a) * rr, yg0 + 0.04f + (t * (yg1 - yg0 - 0.14f)), Mathf.Sin(a) * rr), 0.028f, Palette.Glow(new Color(0.85f, 1f, 0.8f), 1.5f));
        }

        k.Light(c + new Vector3(0, (yg0 + yg1) / 2, r + 0.1f), accent, 0.5f, 0.12f);

        // Seams and rivets on the shells.
        foreach (float a in new[] { 1.2f, 1.95f })
        {
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            k.Rivets(c + (dir * (r + 0.005f)) + new Vector3(0, yb + 0.08f, 0), c + (dir * (r + 0.005f)) + new Vector3(0, yg0 - 0.06f, 0), 3, 0.022f, Palette.Steel);
            k.Rivets(c + (dir * (r + 0.005f)) + new Vector3(0, yg1 + 0.06f, 0), c + (dir * (r + 0.005f)) + new Vector3(0, yt - 0.04f, 0), 3, 0.022f, Palette.Steel);
        }

        // Drain valve and sample tap low on the south.
        k.Pipe(0.025f, Palette.Steel, c + new Vector3(-0.12f, yb + 0.1f, r - 0.02f), c + new Vector3(-0.12f, yb + 0.1f, r + 0.1f), c + new Vector3(-0.12f, 0.1f, r + 0.1f));
        k.Valve(c + new Vector3(-0.12f, yb + 0.12f, r + 0.06f), Palette.Paint(new Color(0.35f, 0.5f, 0.3f), 0.3f, 0.5f));
        k.Gauge(c + new Vector3(0.16f, yb + 0.12f, r + 0.02f));

        // Stirrer motor on the lid, breather stack with a cap, inspection hatch.
        Vector3 top = c + new Vector3(0, yt + 0.04f + r - 0.08f, 0);
        k.Cyl(top - new Vector3(0, 0.05f, 0), 0.1f, 0.06f, Palette.HullDark, -1, 14);
        k.Box(top + new Vector3(0, 0.08f, 0), new Vector3(0.18f, 0.12f, 0.2f), Palette.HullDark);
        k.Box(top + new Vector3(0, 0.08f, 0.105f), new Vector3(0.12f, 0.07f, 0.01f), Palette.Hull);
        for (int i = 0; i < 3; i++)
        {
            k.Box(top + new Vector3(-0.095f, 0.04f + (i * 0.04f), 0), new Vector3(0.012f, 0.022f, 0.16f), Palette.Steel);
        }

        Vector3 bs = c + new Vector3(0.2f, yt + 0.2f, -0.16f);
        k.Cyl(bs - new Vector3(0, 0.1f, 0), 0.05f, 0.62f, Palette.Steel, 0.045f, 10);
        k.Cyl(bs + new Vector3(0, 0.5f, 0), 0.08f, 0.05f, Palette.HullDark, 0.04f, 10);
        k.Cyl(bs + new Vector3(0, 0.12f, 0), 0.07f, 0.04f, Palette.HullDark, -1, 10);
        k.Slab(c.X - 0.27f, c.Z - 0.12f, 0.14f, 0.18f, 0.03f, Palette.Hull, yt + 0.13f);

        // Ladder up the west side to the lid.
        k.Ladder(new Vector3(c.X - r - 0.05f, 0.04f, c.Z + 0.05f), new Vector3(c.X - r - 0.05f, yt + 0.25f, c.Z + 0.05f), Vector3.Left, Palette.Steel);
    }

    /// <summary>The pod mortar: a round turret on legs, a carriage slewing back and forth, and a slanted barrel that recoils and lobs a pod once per loop.</summary>
    private static void BioIncubatorMortar(Kit k, Color accent)
    {
        Vector3 c = BioIncubatorTurret;
        const float ped = 0.5f;
        BioIncubatorLegs(k, c, 0.36f, 0.16f, 0.035f, 0.3f);

        k.Cyl(c + new Vector3(0, 0.14f, 0), 0.38f, 0.08f, Palette.HullDark, 0.4f, 28);
        k.Cyl(c + new Vector3(0, 0.22f, 0), 0.36f, ped - 0.26f, Palette.Hull, 0.33f, 28);
        k.Cyl(c + new Vector3(0, ped - 0.04f, 0), 0.37f, 0.05f, Palette.Steel, -1, 28);
        k.BoltCircle(c + new Vector3(0, ped + 0.01f, 0), 0.34f, 16, Palette.DarkIron);
        foreach (float a in new[] { 1.2f, 1.9f, 0.5f })
        {
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            k.Box(c + (dir * 0.35f) + new Vector3(0, 0.34f, 0), new Vector3(0.03f, 0.24f, 0.05f), Palette.HullDark, Yaw(-a));
        }

        k.Vent(c + new Vector3(-0.12f, 0.33f, 0.345f), 0.16f, 0.12f, Vector3.Back, Palette.Steel);

        // Carriage: slews +-0.35 rad round a north-east bearing once per loop.
        float slew = -0.95f + (0.35f * Mathf.Sin(k.Spin));
        Kit g = k.Group(c + new Vector3(0, ped + 0.01f, 0), Yaw(slew));
        g.Cyl(Vector3.Zero, 0.3f, 0.06f, Palette.HullDark, 0.28f, 24);
        g.Bevel(-0.2f, -0.12f, 0.4f, 0.36f, 0.2f, 0.06f, Palette.Hull, 0.06f);
        g.Slab(-0.17f, -0.09f, 0.34f, 0.3f, 0.025f, Palette.HullDark, 0.26f);
        g.Vent(new Vector3(0, 0.16f, 0.245f), 0.24f, 0.1f, Vector3.Back, Palette.Steel);
        foreach (float x in new[] { -0.17f, 0.17f })
        {
            g.Box(new Vector3(x, 0.3f, -0.05f), new Vector3(0.05f, 0.22f, 0.2f), Palette.HullDark);
            g.Cyl(new Vector3(x + (x < 0 ? -0.03f : 0.03f), 0.34f, -0.05f), 0.05f, 0.01f, Palette.Steel, -1, 10);
            g.Rivets(new Vector3(x, 0.22f, 0.06f), new Vector3(x, 0.38f, 0.06f), 2, 0.022f, Palette.Steel);
        }

        // Barrel: elevated 55 degrees, pointing along local north; recoils at mid-loop.
        float e = 0.96f;
        Vector3 d = new Vector3(0, Mathf.Sin(e), -Mathf.Cos(e));
        float fire = k.Phase - 0.5f;
        float recoil = fire >= 0 && fire < 0.25f ? 0.07f * (1 - (fire / 0.25f)) : 0f;
        Vector3 br = new Vector3(0, 0.34f, -0.05f) - (d * (0.22f + recoil));
        Vector3 mz = br + (d * 0.95f);
        g.Rod(br, mz, 0.085f, Palette.HullDark, 16);
        g.Rod(br - (d * 0.04f), br + (d * 0.12f), 0.11f, Palette.Hull, 16);
        // Copper launch coils wound round the barrel: it throws the pods electrically.
        for (int i = 0; i < 4; i++)
        {
            float t = 0.3f + (i * 0.11f);
            g.Rod(br + (d * t), br + (d * (t + 0.07f)), 0.105f, Palette.Copper, 16);
            g.Rod(br + (d * (t + 0.07f)), br + (d * (t + 0.09f)), 0.1f, Palette.HullDark, 16);
        }

        g.Rod(mz - (d * 0.09f), mz + (d * 0.02f), 0.11f, Palette.Steel, 16);
        g.Rod(mz + (d * 0.015f), mz + (d * 0.025f), 0.07f, BioIncubatorBlack, 14);
        bool flash = fire >= 0 && fire < 0.13f;
        g.Rod(mz - (d * 0.05f), mz + (d * 0.022f), 0.075f, flash ? Palette.Glow(accent, 3f) : Palette.Dim(Palette.Glow(accent, 3f)), 14);
        if (flash)
        {
            g.Light(mz + (d * 0.1f), accent, 0.8f, 0.3f);
        }

        // Elevation ram under the barrel.
        g.Rod(new Vector3(0, 0.1f, 0.12f), br + (d * 0.48f) - new Vector3(0, 0.08f, 0), 0.03f, Palette.Steel, 8);
        g.Rod(new Vector3(0, 0.1f, 0.12f), new Vector3(0, 0.1f, 0.12f) + ((br + (d * 0.48f) - new Vector3(0, 0.1f, 0.12f)).Normalized() * 0.2f), 0.045f, Palette.HullDark, 8);

        // A pod in flight after the shot.
        if (fire >= 0.03f && fire < 0.3f)
        {
            float s = (fire - 0.03f) / 0.27f;
            Vector3 p = mz + (d * (0.1f + (0.5f * s))) + new Vector3(0, -0.4f * s * s, 0);
            g.Ball(p, 0.055f, BioIncubatorPod);
        }

        // Sensor stalk with a beacon on the carriage's rear.
        g.Rod(new Vector3(0.14f, 0.26f, 0.12f), new Vector3(0.14f, 0.55f, 0.12f), 0.012f, Palette.Steel, 6);
        g.Box(new Vector3(0.14f, 0.57f, 0.12f), new Vector3(0.07f, 0.05f, 0.07f), Palette.Hull);
        g.Ball(new Vector3(0.14f, 0.62f, 0.12f), 0.025f, BioIncubatorBlink(k, 3) ? Palette.Glow(accent, 3f) : Palette.Dim(Palette.Glow(accent, 3f)));
    }

    /// <summary>The input hopper of seed pods on a frame in the south-east and the glass feed tube carrying pods up into the turret.</summary>
    private static void BioIncubatorFeed(Kit k)
    {
        Vector3 c = BioIncubatorHopper;
        const float top = 0.82f;
        BioIncubatorLegs(k, c, 0.34f, top - 0.12f, 0.03f, 0.785f);

        // Square frame ring, the hopper body tapering down to a throat, rim and pods heaped inside.
        k.Bevel(c.X - 0.3f, c.Z - 0.3f, 0.6f, 0.6f, 0.06f, 0.05f, Palette.HullDark, top - 0.16f);
        k.Cyl(c + new Vector3(0, 0.36f, 0), 0.09f, top - 0.36f, Palette.Hull, 0.34f, 8);
        k.Cyl(c + new Vector3(0, top - 0.02f, 0), 0.355f, 0.05f, Palette.Steel, -1, 8);
        k.Cyl(c + new Vector3(0, top - 0.03f, 0), 0.3f, 0.02f, BioIncubatorBlack, -1, 8);
        for (int i = 0; i < 11; i++)
        {
            float a = i * 2.39f;
            float rr = 0.05f + (0.2f * Mathf.Sqrt(i / 11f));
            k.Ball(c + new Vector3(Mathf.Cos(a) * rr, top - 0.01f + (0.03f * ((i + 1) % 2)), Mathf.Sin(a) * rr), 0.055f, BioIncubatorPod);
        }

        k.Rivets(c + new Vector3(-0.2f, top - 0.13f, 0.3f), c + new Vector3(0.2f, top - 0.13f, 0.3f), 5, 0.022f, Palette.Steel);

        // Hazard-striped feed gate at the throat.
        k.Box(c + new Vector3(0, 0.34f, 0), new Vector3(0.24f, 0.08f, 0.24f), Palette.Hazard);

        // Glass feed tube from the throat to the turret's south side, with pods sliding one spacing per loop.
        Vector3 a0 = c + new Vector3(0, 0.3f, -0.12f);
        Vector3 a1 = BioIncubatorTurret + new Vector3(0.08f, 0.36f, 0.4f);
        k.Rod(a0, a1, 0.065f, Palette.ClearGlass, 12);
        k.Rod(a0 - new Vector3(0, 0.02f, -0.04f), a0 + ((a1 - a0) * 0.06f), 0.08f, Palette.HullDark, 12);
        k.Rod(a1 - ((a1 - a0) * 0.06f), a1, 0.08f, Palette.HullDark, 12);
        k.Rod(a0 + ((a1 - a0) * 0.48f), a0 + ((a1 - a0) * 0.53f), 0.078f, Palette.Steel, 12);
        const int pods = 5;
        for (int i = 0; i < pods; i++)
        {
            float t = 0.1f + ((i + k.Phase) * 0.8f / pods);
            k.Ball(a0 + ((a1 - a0) * t), 0.048f, BioIncubatorPod);
        }

        k.Rod(c + new Vector3(0, 0.05f, -0.45f), a0 + ((a1 - a0) * 0.5f) - new Vector3(0, 0.07f, 0), 0.02f, Palette.HullDark, 6);
        k.Slab(c.X - 0.06f, c.Z - 0.51f, 0.12f, 0.12f, 0.05f, Palette.Concrete);
    }

    /// <summary>Process lines: nutrient broth from the drum into the vault, pods from the vault to the turret.</summary>
    private static void BioIncubatorLines(Kit k)
    {
        Vector3 d = BioIncubatorDrum;
        k.Pipe(0.035f, Palette.Steel, d + new Vector3(0.22f, 0.32f, 0.33f), d + new Vector3(0.22f, 0.32f, 0.85f), d + new Vector3(0.22f, 0.2f, 0.85f));
        k.Ring(d + new Vector3(0.22f, 0.32f, 0.6f), 0.035f, 0.05f, Palette.HullDark, Pitch(Mathf.Pi / 2));
        k.Pipe(0.035f, Palette.Paint(new Color(0.3f, 0.42f, 0.28f), 0.3f, 0.5f), d + new Vector3(0.38f, 0.3f, 0.12f), new Vector3(1.4f, 0.3f, d.Z + 0.12f), new Vector3(1.4f, 0.3f, 1.55f));

        // Pod line from the vault's east gable round into the turret.
        Vector3 t = BioIncubatorTurret;
        k.Pipe(0.045f, Palette.HullDark, new Vector3(BioIncubatorVaultX1, 0.4f, BioIncubatorVaultZ - 0.2f), new Vector3(1.98f, 0.4f, BioIncubatorVaultZ - 0.2f), new Vector3(1.98f, 0.4f, t.Z + 0.25f), new Vector3(t.X - 0.3f, 0.4f, t.Z + 0.25f));
        k.Rod(new Vector3(1.98f, 0.04f, 1.5f), new Vector3(1.98f, 0.36f, 1.5f), 0.02f, Palette.HullDark, 6);
        k.Slab(1.92f, 1.44f, 0.12f, 0.12f, 0.04f, Palette.Concrete);
    }

    /// <summary>The power entry: a junction cabinet on the north edge with cable looms to the drum and the turret.</summary>
    private static void BioIncubatorPower(Kit k, Color accent)
    {
        Vector3 b = new Vector3(1.45f, 0, 0.22f);
        k.Slab(b.X - 0.17f, b.Z - 0.1f, 0.34f, 0.2f, 0.04f, Palette.Concrete);
        k.Slab(b.X - 0.15f, b.Z - 0.08f, 0.3f, 0.16f, 0.42f, Palette.HullDark, 0.04f);
        k.Slab(b.X - 0.16f, b.Z - 0.09f, 0.32f, 0.18f, 0.03f, Palette.Hull, 0.46f);
        k.Box(new Vector3(b.X - 0.06f, 0.26f, b.Z + 0.085f), new Vector3(0.12f, 0.28f, 0.01f), Palette.Hull);
        k.Box(new Vector3(b.X + 0.08f, 0.26f, b.Z + 0.085f), new Vector3(0.1f, 0.28f, 0.01f), Palette.Hull);
        k.Rivets(new Vector3(b.X - 0.12f, 0.43f, b.Z + 0.09f), new Vector3(b.X + 0.12f, 0.43f, b.Z + 0.09f), 4, 0.022f, Palette.Steel);
        k.Box(new Vector3(b.X + 0.08f, 0.36f, b.Z + 0.095f), new Vector3(0.04f, 0.04f, 0.02f), BioIncubatorBlink(k, 0, 16, 12) ? Palette.Glow(accent, 2.5f) : Palette.Dim(Palette.Glow(accent, 2.5f)));
        k.Cable(new Vector3(b.X - 0.15f, 0.36f, b.Z), BioIncubatorDrum + new Vector3(0.36f, 0.9f, -0.1f), 0.12f, Palette.Rubber);
        k.Cable(new Vector3(b.X - 0.15f, 0.3f, b.Z + 0.04f), BioIncubatorDrum + new Vector3(0.38f, 0.7f, 0f), 0.1f, Palette.Rubber);
        k.Cable(new Vector3(b.X + 0.15f, 0.3f, b.Z), BioIncubatorTurret + new Vector3(-0.3f, 0.3f, -0.15f), 0.08f, Palette.Rubber);
    }
}
