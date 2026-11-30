using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The plasma drill: a low tracked trencher whose slewing plasma lance cuts an arc trench at its tail, a belt carrying the ore forward over the chassis to the front chute.</summary>
    private static ModelDef PlasmaDrillModel => new("plasma-drill", 3, 3, 1.2f, PlasmaDrillBuild, Frames: 16, Fps: 12, Turns: true, Glows: true, Reach: 0.8f, Puffs: [(new Vector3(2.1f, 0.92f, 1.27f), Emit.Vapor), (new Vector3(1.5f, 0.04f, 2.7f), Emit.Sparks)]);

    /// <summary>Pivot of the slewing lance turret, on the gantry over the belt at the tail.</summary>
    private static readonly Vector3 _plasmaDrillPivot = new Vector3(1.5f, 0.62f, 2.12f);

    /// <summary>Horizontal reach from the pivot to the lance tip.</summary>
    private const float PlasmaDrillReach = 0.64f;

    /// <summary>Half-angle of the lance's sweep across the trench.</summary>
    private const float PlasmaDrillSweep = 0.6f;

    private static readonly Color _plasmaDrillViolet = new Color(0.78f, 0.5f, 1f);

    private static readonly Color _plasmaDrillWhite = new Color(0.95f, 0.88f, 1f);

    /// <summary>The stellar hull: a deep warm grey composite, worn to polished metal on its edges.</summary>
    private static Material PlasmaDrillHull() => Palette.Weathered(new Color(0.23f, 0.2f, 0.17f), 0.55f, 0.4f, rust: 0.05f, grime: 0.45f, streaks: 0.4f, wear: 0.85f, panel: 0.5f, wearColor: new Color(0.76f, 0.74f, 0.71f));

    /// <summary>A lighter heavy-frame steel for the track frames, gantry and braces.</summary>
    private static Material PlasmaDrillFrame() => Palette.Weathered(new Color(0.36f, 0.33f, 0.29f), 0.6f, 0.4f, rust: 0.15f, grime: 0.5f, streaks: 0.45f, wear: 0.85f, panel: 0.2f, wearColor: new Color(0.8f, 0.79f, 0.76f));

    /// <summary>Polished steel rims, flanges and fins, bright where they catch the sun.</summary>
    private static Material PlasmaDrillPolished() => Palette.Weathered(new Color(0.78f, 0.77f, 0.75f), 0.45f, 0.28f, rust: 0f, grime: 0.25f, streaks: 0.2f, wear: 0.6f, wearColor: new Color(0.92f, 0.91f, 0.9f));

    /// <summary>Glazed porcelain for insulators.</summary>
    private static Material PlasmaDrillPorcelain() => Palette.Weathered(new Color(0.88f, 0.86f, 0.82f), 0.1f, 0.25f, rust: 0f, grime: 0.3f, streaks: 0.3f, wear: 0.5f);

    /// <summary>Scorched slag and churned spoil around the trench.</summary>
    private static Material PlasmaDrillSlag() => Palette.Weathered(new Color(0.2f, 0.16f, 0.13f), 0.3f, 0.7f, rust: 0.2f, grime: 0.8f, streaks: 0f, wear: 0.4f, wearColor: new Color(0.5f, 0.42f, 0.36f));

    /// <summary>Plasma energy for this frame: a modest uneven flutter that closes over the loop.</summary>
    private static float PlasmaDrillPulse(Kit k) => 1.5f + ((int)(k.Phase * 16) * 5 % 7 * 0.1f);

    /// <summary>The lance's slew angle this frame: one full sweep across and back per loop.</summary>
    private static float PlasmaDrillSlew(Kit k) => Mathf.Sin(k.Spin) * PlasmaDrillSweep;

    private static void PlasmaDrillBuild(Kit k, Color accent)
    {
        PlasmaDrillTrench(k);
        PlasmaDrillTracks(k);
        PlasmaDrillDeck(k);
        PlasmaDrillBelt(k);
        PlasmaDrillLance(k);
        PlasmaDrillRadiator(k);
        PlasmaDrillReel(k);
        PlasmaDrillCabinet(k, accent);
    }

    /// <summary>The trench behind the rig: a scorched arc cut into the ground, spoil heaped either side, the kerf glowing where the lance has just passed and cooling behind it.</summary>
    private static void PlasmaDrillTrench(Kit k)
    {
        Vector3 p = new Vector3(_plasmaDrillPivot.X, 0, _plasmaDrillPivot.Z);
        Material slag = PlasmaDrillSlag();
        Material dark = Palette.Paint(new Color(0.06f, 0.05f, 0.055f), 0, 1);
        float now = PlasmaDrillSlew(k);
        const int N = 15;
        for (int i = 0; i < N; i++)
        {
            float a = -PlasmaDrillSweep - 0.08f + (i * ((2 * PlasmaDrillSweep) + 0.16f) / (N - 1));
            Basis yaw = Yaw(a);
            Vector3 at = p + (yaw * new Vector3(0, 0, PlasmaDrillReach));

            // Trench floor, its scorched lips and the spoil thrown out past them.
            k.Box(at + new Vector3(0, 0.012f, 0), new Vector3(0.12f, 0.024f, 0.26f), slag, yaw);
            k.Box(at + new Vector3(0, 0.02f, 0), new Vector3(0.11f, 0.01f, 0.12f), dark, yaw);

            // Spoil: irregular lumps thrown out past the outer lip, fewer inside.
            float jit = i * 7 % 5 * 0.025f;
            k.Ball(p + (yaw * new Vector3(0.02f, 0.0f, PlasmaDrillReach + 0.12f + jit)), 0.03f + (i * 3 % 4 * 0.008f), slag);
            if (i % 3 == 1)
            {
                k.Ball(p + (yaw * new Vector3(-0.03f, 0.0f, PlasmaDrillReach - 0.15f - (jit * 0.5f))), 0.026f, slag);
            }

            if (i % 4 == 2)
            {
                k.Ball(p + (yaw * new Vector3(0.03f, 0.0f, PlasmaDrillReach + 0.19f + jit)), 0.022f, slag);
            }

            // The kerf: hot right under the lance, dull red-violet just behind, cold slag further back.
            float d = Mathf.Abs(a - now);
            if (d < 0.25f)
            {
                float e = (d < 0.09f ? 1.6f : 0.7f) * PlasmaDrillPulse(k) / 1.8f;
                k.Box(at + new Vector3(0, 0.026f, 0), new Vector3(0.06f, 0.008f, 0.05f), Palette.Glow(_plasmaDrillViolet, e), yaw);
            }
        }
    }

    /// <summary>Two crawler tracks on bogie frames, steel shoes over sprockets and road wheels.</summary>
    private static void PlasmaDrillTracks(Kit k)
    {
        Material f = PlasmaDrillFrame();
        Material shoe = Palette.Weathered(new Color(0.27f, 0.22f, 0.18f), 0.6f, 0.5f, rust: 0.4f, grime: 0.7f, streaks: 0.2f, wear: 0.9f, wearColor: new Color(0.7f, 0.68f, 0.64f));
        const float Z0 = 0.42f, Z1 = 2.38f, R = 0.15f;
        foreach (float x in new[] { 0.33f, 2.67f })
        {
            float outer = x < 1.5f ? -1f : 1f;

            // Track body with rounded ends (idler and sprocket).
            k.Box(new Vector3(x, R, (Z0 + Z1) / 2), new Vector3(0.32f, 2 * R, Z1 - Z0 - (2 * R)), shoe);
            k.Rod(new Vector3(x - 0.16f, R, Z0 + R), new Vector3(x + 0.16f, R, Z0 + R), R, shoe, 16);
            k.Rod(new Vector3(x - 0.16f, R, Z1 - R), new Vector3(x + 0.16f, R, Z1 - R), R, shoe, 16);

            // Grouser shoes across the top run and down the tail.
            for (int i = 0; i < 15; i++)
            {
                float z = Z0 + R + (i * (Z1 - Z0 - (2 * R)) / 14);
                k.Box(new Vector3(x, (2 * R) + 0.012f, z), new Vector3(0.34f, 0.026f, 0.04f), i % 2 == 0 ? PlasmaDrillPolished() : Palette.Steel);
            }

            for (int i = 0; i < 4; i++)
            {
                float a = (i + 0.5f) * Mathf.Pi / 8;
                k.Box(new Vector3(x, R + (Mathf.Cos(a) * (R + 0.012f)), Z1 - R + (Mathf.Sin(a) * (R + 0.012f))), new Vector3(0.34f, 0.026f, 0.04f), Palette.Steel, Pitch(a));
            }

            // Bogie side frame with road wheels and bolts on the outer face.
            float sx = x + (outer * 0.17f);
            k.Box(new Vector3(sx, 0.16f, (Z0 + Z1) / 2), new Vector3(0.03f, 0.13f, Z1 - Z0 - 0.36f), f);
            for (int i = 0; i < 5; i++)
            {
                float z = Z0 + 0.34f + (i * (Z1 - Z0 - 0.68f) / 4);
                k.Rod(new Vector3(sx, 0.1f, z), new Vector3(sx + (outer * 0.03f), 0.1f, z), 0.06f, Palette.DarkIron, 14);
                k.Rod(new Vector3(sx + (outer * 0.03f), 0.1f, z), new Vector3(sx + (outer * 0.045f), 0.1f, z), 0.028f, PlasmaDrillPolished(), 8);
            }

            k.Rivets(new Vector3(sx + (outer * 0.018f), 0.205f, Z0 + 0.3f), new Vector3(sx + (outer * 0.018f), 0.205f, Z1 - 0.3f), 8, 0.02f, Palette.Steel);

            // Sprocket hubs at both ends.
            foreach (float z in new[] { Z0 + R, Z1 - R })
            {
                k.Rod(new Vector3(x + (outer * 0.16f), R, z), new Vector3(x + (outer * 0.2f), R, z), 0.07f, PlasmaDrillPolished(), 12);
                k.Rod(new Vector3(x + (outer * 0.2f), R, z), new Vector3(x + (outer * 0.215f), R, z), 0.03f, Palette.DarkIron, 8);
            }
        }
    }

    /// <summary>The chassis: two deck halves bridging the tracks either side of the belt channel, plated and riveted, with a slew gantry at the tail.</summary>
    private static void PlasmaDrillDeck(Kit k)
    {
        Material hull = PlasmaDrillHull();
        Material f = PlasmaDrillFrame();
        foreach ((float x, float w) in new[] { (0.46f, 0.84f), (1.7f, 0.84f) })
        {
            k.Bevel(x, 0.5f, w, 1.78f, 0.16f, 0.07f, hull, 0.2f);
            k.Slab(x - 0.02f, 0.48f, w + 0.04f, 1.82f, 0.03f, f, 0.36f);
            k.Rivets(new Vector3(x + 0.05f, 0.4f, 2.29f), new Vector3(x + w - 0.05f, 0.4f, 2.29f), 7, 0.02f, Palette.Steel);
            k.Rivets(new Vector3(x + 0.05f, 0.4f, 0.47f), new Vector3(x + w - 0.05f, 0.4f, 0.47f), 7, 0.02f, Palette.Steel);
        }

        // Polished handrails along the deck's outer and tail edges.
        foreach ((Vector3 a, Vector3 b) in new[] { (new Vector3(0.5f, 0.52f, 0.6f), new Vector3(0.5f, 0.52f, 1.4f)), (new Vector3(2.5f, 0.52f, 1.95f), new Vector3(2.5f, 0.52f, 2.24f)), (new Vector3(1.76f, 0.52f, 2.25f), new Vector3(2.5f, 0.52f, 2.25f)) })
        {
            k.Rod(a, b, 0.016f, PlasmaDrillPolished(), 6);
            int n = Mathf.Max(2, (int)(a.DistanceTo(b) / 0.25f) + 1);
            for (int i = 0; i < n; i++)
            {
                Vector3 at = a.Lerp(b, i / (float)(n - 1));
                k.Rod(new Vector3(at.X, 0.39f, at.Z), at, 0.013f, PlasmaDrillFrame(), 6);
            }
        }

        // Channel walls either side of the belt.
        foreach (float x in new[] { 1.31f, 1.69f })
        {
            k.Box(new Vector3(x, 0.26f, 1.4f), new Vector3(0.025f, 0.2f, 1.7f), f);
        }

        // Tow hooks / lifting eyes on the front corners.
        foreach (float x in new[] { 0.62f, 2.38f })
        {
            k.Ring(new Vector3(x, 0.45f, 0.5f), 0.025f, 0.05f, Palette.Steel, Pitch(Mathf.Pi / 2) * Roll(Mathf.Pi / 2) * Yaw(Mathf.Pi / 2));
            k.Box(new Vector3(x, 0.4f, 0.5f), new Vector3(0.08f, 0.04f, 0.06f), f);
        }

        // Slew gantry: two posts and a box beam over the belt.
        Vector3 pv = _plasmaDrillPivot;
        foreach (float x in new[] { 1.2f, 1.8f })
        {
            k.Box(new Vector3(x, 0.47f, pv.Z), new Vector3(0.1f, 0.18f, 0.16f), f);
            k.Box(new Vector3(x, 0.395f, pv.Z), new Vector3(0.16f, 0.03f, 0.22f), Palette.DarkIron);
        }

        k.Box(new Vector3(pv.X, pv.Y - 0.06f, pv.Z), new Vector3(0.72f, 0.1f, 0.18f), hull);
        k.Rivets(new Vector3(1.2f, pv.Y - 0.06f, pv.Z + 0.095f), new Vector3(1.8f, pv.Y - 0.06f, pv.Z + 0.095f), 7, 0.02f, Palette.Steel);
        k.Box(new Vector3(1.28f, pv.Y - 0.005f, pv.Z), new Vector3(0.12f, 0.012f, 0.16f), Palette.Hazard);
        k.Box(new Vector3(1.72f, pv.Y - 0.005f, pv.Z), new Vector3(0.12f, 0.012f, 0.16f), Palette.Hazard);
    }

    /// <summary>The ore belt: from a scoop in the trench, up the channel between the deck halves to the hopper and the front chute.</summary>
    private static void PlasmaDrillBelt(Kit k)
    {
        Material hull = PlasmaDrillHull();
        Vector3 lo = new Vector3(1.5f, 0.08f, 2.56f);
        Vector3 hi = new Vector3(1.5f, 0.56f, 0.56f);
        Vector3 mid = (lo + hi) / 2;
        float len = lo.DistanceTo(hi);
        Basis tilt = Pitch(Mathf.Atan2(hi.Y - lo.Y, lo.Z - hi.Z));
        k.Box(mid, new Vector3(0.26f, 0.04f, len), hull, tilt);
        k.Box(mid + new Vector3(0, 0.024f, 0), new Vector3(0.2f, 0.012f, len - 0.04f), Palette.Weathered(new Color(0.14f, 0.11f, 0.085f), 0f, 0.85f, rust: 0f, grime: 0.7f, streaks: 0f, wear: 0.3f), tilt);
        k.Box(mid + new Vector3(-0.125f, 0.05f, 0), new Vector3(0.022f, 0.1f, len), Palette.Steel, tilt);
        k.Box(mid + new Vector3(0.125f, 0.05f, 0), new Vector3(0.022f, 0.1f, len), Palette.Steel, tilt);
        k.Rod(lo + new Vector3(-0.14f, 0, 0), lo + new Vector3(0.14f, 0, 0), 0.05f, PlasmaDrillPolished(), 12);

        // Scoop lip down in the trench.
        k.Box(lo + new Vector3(0, -0.04f, 0.09f), new Vector3(0.3f, 0.02f, 0.14f), Palette.Steel, Pitch(-0.3f));
        k.Box(lo + new Vector3(-0.15f, 0, 0.06f), new Vector3(0.02f, 0.1f, 0.18f), hull);
        k.Box(lo + new Vector3(0.15f, 0, 0.06f), new Vector3(0.02f, 0.1f, 0.18f), hull);

        // Ore lumps riding up the belt, one spacing per loop.
        Material ore = Palette.Weathered(new Color(0.48f, 0.4f, 0.33f), 0.5f, 0.45f, rust: 0.5f, grime: 0.2f, streaks: 0f, wear: 0.8f);
        for (int i = 0; i < 6; i++)
        {
            float t = (i + k.Phase) / 6f;
            k.Ball(lo.Lerp(hi, t) + new Vector3((i % 2 * 0.07f) - 0.035f, 0.06f, 0), 0.034f + (i % 3 * 0.005f), ore);
        }

        // Hopper on the nose and the front chute at column 1.
        k.Bevel(1.28f, 0.18f, 0.44f, 0.36f, 0.3f, 0.06f, hull, 0.22f);
        k.Slab(1.26f, 0.16f, 0.48f, 0.4f, 0.04f, PlasmaDrillFrame(), 0.52f);
        k.Slab(1.33f, 0.23f, 0.34f, 0.26f, 0.01f, Palette.Paint(new Color(0.05f, 0.045f, 0.05f), 0, 1), 0.56f);
        for (int i = 0; i < 5; i++)
        {
            k.Box(new Vector3(1.38f + (i * 0.06f), 0.575f, 0.36f), new Vector3(0.022f, 0.025f, 0.28f), PlasmaDrillPolished());
        }

        k.Rivets(new Vector3(1.32f, 0.45f, 0.545f), new Vector3(1.68f, 0.45f, 0.545f), 5, 0.02f, Palette.Steel);
        k.Rod(new Vector3(1.32f, 0, 0.24f), new Vector3(1.32f, 0.22f, 0.24f), 0.025f, PlasmaDrillFrame(), 6);
        k.Rod(new Vector3(1.68f, 0, 0.24f), new Vector3(1.68f, 0.22f, 0.24f), 0.025f, PlasmaDrillFrame(), 6);
        k.Box(new Vector3(1.5f, 0.17f, 0.09f), new Vector3(0.26f, 0.025f, 0.24f), Palette.Steel, Pitch(-0.35f));
        k.Box(new Vector3(1.37f, 0.21f, 0.09f), new Vector3(0.02f, 0.08f, 0.24f), hull, Pitch(-0.35f));
        k.Box(new Vector3(1.63f, 0.21f, 0.09f), new Vector3(0.02f, 0.08f, 0.24f), hull, Pitch(-0.35f));
    }

    /// <summary>The plasma lance: a turret on the gantry slewing a slanted, coil-wrapped lance across the trench, its jet cutting into the ground.</summary>
    private static void PlasmaDrillLance(Kit k)
    {
        Material hull = PlasmaDrillHull();
        Vector3 pv = _plasmaDrillPivot;
        float e = PlasmaDrillPulse(k);

        // Fixed slew bearing.
        k.Cyl(pv + new Vector3(0, -0.01f, 0), 0.17f, 0.03f, PlasmaDrillPolished(), -1, 20);
        k.BoltCircle(pv + new Vector3(0, 0.02f, 0), 0.145f, 10, Palette.Steel);

        Kit g = k.Group(pv, Yaw(PlasmaDrillSlew(k)));

        // Turret head: a chamfered housing with a copper coil collar and a porcelain feed.
        g.Cyl(new Vector3(0, 0.02f, 0), 0.13f, 0.12f, hull, 0.11f, 16);
        g.Cyl(new Vector3(0, 0.14f, 0), 0.115f, 0.02f, PlasmaDrillPolished(), -1, 16);
        g.Cyl(new Vector3(0.0f, 0.16f, -0.04f), 0.035f, 0.05f, PlasmaDrillPorcelain(), 0.025f, 10);
        g.Cyl(new Vector3(0.0f, 0.21f, -0.04f), 0.03f, 0.04f, PlasmaDrillPorcelain(), 0.02f, 10);

        // The lance: slanting down to the trench, wound with copper focusing coils.
        Vector3 root = new Vector3(0, 0.06f, 0.08f);
        Vector3 tip = new Vector3(0, 0.12f - pv.Y, PlasmaDrillReach - 0.02f);
        g.Rod(root, tip, 0.045f, hull, 12);
        for (int i = 0; i < 4; i++)
        {
            Vector3 c0 = root.Lerp(tip, 0.18f + (i * 0.16f));
            Vector3 c1 = root.Lerp(tip, 0.26f + (i * 0.16f));
            g.Rod(c0, c1, 0.068f, Palette.Copper, 14);
            g.Rod(c1, root.Lerp(tip, 0.28f + (i * 0.16f)), 0.072f, PlasmaDrillPolished(), 14);
        }

        // Hydraulic ram holding the lance's slant.
        g.Rod(new Vector3(0.07f, 0.1f, -0.06f), root.Lerp(tip, 0.55f) + new Vector3(0.06f, 0.02f, 0), 0.022f, Palette.Yellow, 8);
        g.Rod(new Vector3(0.07f, 0.1f, -0.06f), root.Lerp(tip, 0.3f) + new Vector3(0.065f, 0.03f, 0), 0.03f, Palette.DarkIron, 8);

        // Nozzle in a glass sleeve, and the jet into the ground.
        g.Rod(tip, tip + new Vector3(0, -0.05f, 0.02f), 0.05f, Palette.Steel, 12);
        g.Cyl(tip + new Vector3(0, -0.07f, 0.02f), 0.035f, 0.03f, Palette.Copper, 0.025f, 10);
        Vector3 ground = new Vector3(0, 0.03f - pv.Y, PlasmaDrillReach);
        g.Rod(tip + new Vector3(0, -0.07f, 0.02f), ground, 0.014f, Palette.Glow(_plasmaDrillWhite, e), 6);
        g.Rod(tip + new Vector3(0, -0.06f, 0.02f), ground, 0.026f, Palette.ClearGlass, 8);
        g.Light(ground + new Vector3(0, 0.08f, 0), _plasmaDrillViolet, 0.5f, 0.5f);

        // Feed hose from the turret back to the cabinet side.
        k.Cable(pv + new Vector3(-0.1f, 0.06f, -0.1f), new Vector3(1.05f, 0.42f, 1.75f), 0.08f, Palette.Rubber);
    }

    /// <summary>Cooling: a low A-frame radiator on the east deck, finned banks over a coolant header, with a pump pulsing beside it.</summary>
    private static void PlasmaDrillRadiator(Kit k)
    {
        Material hull = PlasmaDrillHull();
        Material f = PlasmaDrillFrame();
        const float Cx = 2.1f, Z0 = 0.72f, Z1 = 1.82f, Y0 = 0.4f;
        float zm = (Z0 + Z1) / 2;
        float zl = Z1 - Z0;

        // Coolant header tanks along both feet of the A.
        foreach (float s in new[] { -1f, 1f })
        {
            k.Rod(new Vector3(Cx + (s * 0.3f), Y0 + 0.05f, Z0), new Vector3(Cx + (s * 0.3f), Y0 + 0.05f, Z1), 0.05f, hull, 12);

            // Fin bank: a tilted frame and its polished fins.
            Basis lean = Roll(s * 0.75f);
            Vector3 c = new Vector3(Cx + (s * 0.16f), Y0 + 0.29f, zm);
            k.Box(c, new Vector3(0.025f, 0.46f, zl), f, lean);
            for (int i = 0; i < 7; i++)
            {
                float t = -0.18f + (i * 0.06f);
                Vector3 at = c + (lean * new Vector3(s * 0.02f, t, 0));
                k.Box(at, new Vector3(0.012f, 0.045f, zl - 0.08f), PlasmaDrillPolished(), lean * Roll(s * -1.0f));
            }

            for (int i = 0; i < 4; i++)
            {
                float z = Z0 + 0.04f + (i * (zl - 0.08f) / 3);
                k.Box(new Vector3(c.X + (s * 0.01f), c.Y, z), new Vector3(0.035f, 0.46f, 0.03f), f, lean);
            }
        }

        // Ridge beam, end frames and bolts.
        k.Box(new Vector3(Cx, Y0 + 0.46f, zm), new Vector3(0.06f, 0.04f, zl + 0.04f), hull);
        k.Rivets(new Vector3(Cx, Y0 + 0.485f, Z0 + 0.05f), new Vector3(Cx, Y0 + 0.485f, Z1 - 0.05f), 7, 0.02f, Palette.Steel);
        foreach (float z in new[] { Z0 - 0.01f, Z1 + 0.01f })
        {
            k.Rod(new Vector3(Cx - 0.32f, Y0, z), new Vector3(Cx, Y0 + 0.47f, z), 0.025f, f, 6);
            k.Rod(new Vector3(Cx + 0.32f, Y0, z), new Vector3(Cx, Y0 + 0.47f, z), 0.025f, f, 6);
        }

        // Coolant pump at the radiator's tail, its piston pumping twice per loop.
        Vector3 pump = new Vector3(2.2f, Y0, 2.0f);
        k.Bevel(pump.X - 0.14f, pump.Z - 0.1f, 0.28f, 0.2f, 0.14f, 0.04f, hull, Y0);
        float stroke = 0.04f * (0.5f + (0.5f * Mathf.Sin(k.Spin * 2)));
        k.Cyl(pump + new Vector3(-0.05f, 0.14f, 0), 0.05f, 0.08f, f, -1, 12);
        k.Rod(pump + new Vector3(-0.05f, 0.22f, 0), pump + new Vector3(-0.05f, 0.25f + stroke, 0), 0.02f, PlasmaDrillPolished(), 8);
        k.Cyl(pump + new Vector3(-0.05f, 0.25f + stroke, 0), 0.04f, 0.025f, Palette.Yellow, -1, 10);
        k.Gauge(pump + new Vector3(0.08f, 0.17f, 0.04f));

        // Copper coolant lines to the lance turret and back to the header.
        Vector3 pv = _plasmaDrillPivot;
        k.Pipe(0.026f, Palette.Copper, new Vector3(Cx + 0.3f, Y0 + 0.05f, Z1 + 0.04f), new Vector3(Cx + 0.3f, Y0 + 0.05f, 1.95f), new Vector3(2.08f, Y0 + 0.07f, 2.0f));
        k.Pipe(0.024f, Palette.Copper, new Vector3(2.1f, Y0 + 0.1f, 2.06f), new Vector3(1.9f, Y0 + 0.1f, 2.06f), new Vector3(1.9f, pv.Y + 0.05f, 2.06f), new Vector3(pv.X + 0.12f, pv.Y + 0.05f, pv.Z - 0.06f));
        k.Pipe(0.022f, Palette.Steel, new Vector3(Cx - 0.3f, Y0 + 0.05f, Z1 + 0.04f), new Vector3(Cx - 0.3f, Y0 + 0.05f, 2.02f), new Vector3(1.86f, pv.Y - 0.02f, 2.02f));
        k.Valve(new Vector3(1.9f, Y0 + 0.16f, 2.06f), Palette.Oxide);
    }

    /// <summary>The trailing-cable reel on the north-west deck: the drill's power comes in on a drum of copper-cored cable.</summary>
    private static void PlasmaDrillReel(Kit k)
    {
        Material hull = PlasmaDrillHull();
        Material f = PlasmaDrillFrame();
        Vector3 c = new Vector3(0.86f, 0.68f, 0.92f);
        const float Half = 0.17f;

        // A-frame stands either end of the axle.
        foreach (float s in new[] { -1f, 1f })
        {
            float z = c.Z + (s * (Half + 0.05f));
            k.Rod(new Vector3(c.X - 0.2f, 0.39f, z), new Vector3(c.X, c.Y, z), 0.028f, f, 6);
            k.Rod(new Vector3(c.X + 0.2f, 0.39f, z), new Vector3(c.X, c.Y, z), 0.028f, f, 6);
            k.Box(new Vector3(c.X, 0.4f, z), new Vector3(0.44f, 0.03f, 0.06f), Palette.DarkIron);
            k.Rod(new Vector3(c.X, c.Y, z - (s * 0.01f)), new Vector3(c.X, c.Y, z + (s * 0.03f)), 0.045f, PlasmaDrillPolished(), 12);
        }

        // Drum: flanges with polished rims and the wound cable.
        k.Rod(new Vector3(c.X, c.Y, c.Z - Half), new Vector3(c.X, c.Y, c.Z + Half), 0.17f, Palette.Rubber, 20);
        for (int i = 0; i < 6; i++)
        {
            float z = c.Z - Half + 0.03f + (i * ((2 * Half) - 0.06f) / 5);
            k.Ring(new Vector3(c.X, c.Y, z), 0.165f, 0.19f, Palette.Rubber, Pitch(Mathf.Pi / 2));
        }

        foreach (float s in new[] { -1f, 1f })
        {
            Vector3 fc = new Vector3(c.X, c.Y, c.Z + (s * Half));
            k.Rod(fc - new Vector3(0, 0, 0.012f), fc + new Vector3(0, 0, 0.012f), 0.25f, hull, 20);
            k.Ring(fc + new Vector3(0, 0, s * 0.01f), 0.23f, 0.26f, PlasmaDrillPolished(), Pitch(Mathf.Pi / 2));
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.Tau / 6;
                k.Ball(fc + new Vector3(Mathf.Cos(a) * 0.12f, Mathf.Sin(a) * 0.12f, s * 0.015f), 0.022f, Palette.Steel);
            }
        }

        // The cable paying out over the west track to the ground, through a roller guide.
        k.Box(new Vector3(0.54f, 0.5f, 0.92f), new Vector3(0.08f, 0.06f, 0.12f), f);
        k.Rod(new Vector3(0.54f, 0.54f, 0.86f), new Vector3(0.54f, 0.54f, 0.98f), 0.022f, PlasmaDrillPolished(), 8);
        k.Pipe(0.028f, Palette.Rubber, new Vector3(c.X - 0.15f, c.Y - 0.1f, c.Z), new Vector3(0.54f, 0.56f, 0.92f), new Vector3(0.12f, 0.34f, 0.95f), new Vector3(0.04f, 0.03f, 1.1f));
        k.Rod(new Vector3(0.04f, 0.03f, 1.1f), new Vector3(0.02f, 0.03f, 1.6f), 0.028f, Palette.Rubber, 8);

        // Feed from the reel's slip ring down to the cabinet.
        k.Cyl(new Vector3(c.X, c.Y - 0.035f, c.Z + Half + 0.08f), 0.035f, 0.07f, PlasmaDrillPorcelain(), 0.025f, 10);
        k.Cable(new Vector3(c.X, c.Y + 0.03f, c.Z + Half + 0.09f), new Vector3(0.9f, 0.86f, 1.48f), 0.06f, Palette.Copper);
    }

    /// <summary>The power converter and control cab on the south-west deck: a chamfered cabinet with heat-sink fins, a door, lamps, a beacon mast and the porcelain feed.</summary>
    private static void PlasmaDrillCabinet(Kit k, Color accent)
    {
        Material hull = PlasmaDrillHull();
        Material f = PlasmaDrillFrame();
        Vector3 c = new Vector3(0.88f, 0.39f, 1.78f);
        k.Bevel(c.X - 0.36f, c.Z - 0.36f, 0.72f, 0.66f, 0.34f, 0.07f, hull, c.Y);
        k.Bevel(c.X - 0.38f, c.Z - 0.38f, 0.76f, 0.7f, 0.035f, 0.08f, f, c.Y + 0.34f);

        // Heat-sink fins on the roof, a hatch beside them.
        for (int i = 0; i < 6; i++)
        {
            k.Box(new Vector3(c.X - 0.24f + (i * 0.06f), c.Y + 0.42f, c.Z - 0.08f), new Vector3(0.022f, 0.08f, 0.3f), Palette.Steel);
        }

        k.Slab(c.X + 0.14f, c.Z - 0.04f, 0.18f, 0.22f, 0.02f, Palette.DarkIron, c.Y + 0.375f);
        k.Rivets(new Vector3(c.X + 0.16f, c.Y + 0.4f, c.Z + 0.2f), new Vector3(c.X + 0.3f, c.Y + 0.4f, c.Z + 0.2f), 3, 0.02f, Palette.Steel);

        // Door on the south face with hinges, handle and a warning plate.
        Vector3 door = new Vector3(c.X - 0.12f, c.Y + 0.17f, c.Z + 0.305f);
        k.Box(door, new Vector3(0.3f, 0.26f, 0.015f), f);
        k.Box(door + new Vector3(0.11f, 0, 0.012f), new Vector3(0.025f, 0.07f, 0.02f), Palette.Steel);
        k.Rivets(new Vector3(door.X - 0.16f, door.Y + 0.1f, door.Z + 0.01f), new Vector3(door.X - 0.16f, door.Y - 0.1f, door.Z + 0.01f), 2, 0.022f, Palette.Steel);
        k.Box(door + new Vector3(0, 0.08f, 0.01f), new Vector3(0.14f, 0.04f, 0.008f), Palette.Hazard);
        k.Vent(new Vector3(c.X + 0.2f, c.Y + 0.15f, c.Z + 0.305f), 0.2f, 0.14f, Vector3.Back, Palette.DarkIron);

        // Lamps: accent blinks on a 4-frame beat, a green one steady.
        bool on = ((int)(k.Phase * 16) % 4) < 2;
        k.Ball(new Vector3(c.X + 0.2f, c.Y + 0.27f, c.Z + 0.31f), 0.026f, on ? Palette.Glow(accent, 2.2f) : Palette.Paint(Muted(accent), 0.1f, 0.3f));
        k.Ball(new Vector3(c.X + 0.28f, c.Y + 0.27f, c.Z + 0.31f), 0.024f, Palette.Glow(new Color(0.5f, 1f, 0.6f), 1.8f));

        // Beacon mast: blinks out of phase with the door lamp, warning that the lance is live.
        Vector3 m = new Vector3(c.X - 0.26f, c.Y + 0.375f, c.Z - 0.26f);
        k.Rod(m, m + new Vector3(0, 0.32f, 0), 0.018f, f, 6);
        k.Cyl(m + new Vector3(0, 0.32f, 0), 0.035f, 0.015f, PlasmaDrillPolished(), -1, 10);
        bool beacon = (((int)(k.Phase * 16) + 2) % 4) < 2;
        k.Ball(m + new Vector3(0, 0.36f, 0), 0.03f, beacon ? Palette.Glow(accent, 2.4f) : Palette.Paint(Muted(accent), 0.1f, 0.3f));
        k.Ball(m + new Vector3(0, 0.36f, 0), 0.036f, Palette.ClearGlass);

        // Porcelain bushing for the reel feed.
        Vector3 ins = new Vector3(c.X + 0.02f, c.Y + 0.375f, c.Z - 0.3f);
        k.Cyl(ins, 0.045f, 0.05f, PlasmaDrillPorcelain(), 0.03f, 10);
        k.Cyl(ins + new Vector3(0, 0.05f, 0), 0.04f, 0.04f, PlasmaDrillPorcelain(), 0.026f, 10);
        k.Cyl(ins + new Vector3(0, 0.09f, 0), 0.018f, 0.04f, Palette.Copper, -1, 6);
    }
}
