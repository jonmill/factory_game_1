using System.Collections.Generic;
using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    // Track cross-section, in tiles: ballast bed, sleepers, tie plates and flat-bottom rails.
    private const float RailGauge = 0.36f, RailBedTop = 0.05f, RailTieTop = 0.075f, RailHeadTop = 0.138f;

    /// <summary>Rail track: steel rails spiked to creosoted sleepers on a gravel bed, one piece per neighbour mask (N 1, E 2, S 4, W 8).</summary>
    private static ModelDef[] RailModels
    {
        get
        {
            ModelDef[] all = new ModelDef[16];
            for (int m = 0; m < 16; m++)
            {
                int mask = m;
                bool buffers = RailSides(mask).Count <= 1;
                all[m] = new ModelDef($"rail.{mask}", 1, 1, buffers ? 0.24f : 0.15f, (k, accent) => RailBuild(k, mask), Glows: buffers, Reach: 0.5f);
            }

            return all;
        }
    }

    private static Material RailSleeper => Palette.Weathered(new Color(0.13f, 0.095f, 0.07f), 0f, 0.9f, rust: 0f, grime: 0.35f, streaks: 0.3f, wear: 0.25f, wearColor: new Color(0.34f, 0.27f, 0.2f));

    private static Material RailBallast => Palette.Weathered(new Color(0.26f, 0.255f, 0.25f), 0f, 0.95f, rust: 0.04f, grime: 0.35f, streaks: 0.1f, wear: 0f);

    private static Material RailHead => Palette.Weathered(new Color(0.78f, 0.77f, 0.74f), 0.6f, 0.28f, rust: 0f, grime: 0.05f, streaks: 0f, wear: 0.8f, wearColor: new Color(0.95f, 0.94f, 0.9f));

    private static Material RailConcrete => Palette.Weathered(new Color(0.33f, 0.32f, 0.3f), 0f, 0.95f, rust: 0.1f, grime: 0.6f, streaks: 0.3f, wear: 0.2f);

    private static Material RailStoneDark => Palette.Weathered(new Color(0.17f, 0.16f, 0.15f), 0f, 0.9f, rust: 0.1f, grime: 0.4f, streaks: 0.1f, wear: 0.2f);

    private static Material RailStoneLight => Palette.Weathered(new Color(0.4f, 0.39f, 0.37f), 0f, 0.9f, rust: 0.1f, grime: 0.4f, streaks: 0.1f, wear: 0.2f);

    /// <summary>Unit vectors (x, z) from the tile centre toward each side: north, east, south, west.</summary>
    private static readonly Vector2[] _railDir = [new Vector2(0, -1), new Vector2(1, 0), new Vector2(0, 1), new Vector2(-1, 0)];

    private static List<int> RailSides(int mask)
    {
        List<int> sides = [];
        for (int d = 0; d < 4; d++)
        {
            if ((mask & (1 << d)) != 0)
            {
                sides.Add(d);
            }
        }

        return sides;
    }

    /// <summary>A piece of track path: position and unit tangent at s in [0, 1], and its length.</summary>
    private readonly record struct RailPath(System.Func<float, Vector2> At, float Length, bool EdgeA, bool EdgeB)
    {
        public Vector2 Tangent(float s)
        {
            float a = Mathf.Max(0, s - 0.01f), b = Mathf.Min(1, s + 0.01f);

            return (At(b) - At(a)).Normalized();
        }
    }

    private static RailPath RailLine(Vector2 a, Vector2 b, bool edgeA, bool edgeB) => new RailPath(s => a.Lerp(b, s), a.DistanceTo(b), edgeA, edgeB);

    /// <summary>A quarter curve from the middle of side <paramref name="da"/> to the middle of side <paramref name="db"/>, about their shared corner.</summary>
    private static RailPath RailCurve(int da, int db)
    {
        Vector2 a = _railDir[da], b = _railDir[db];
        Vector2 corner = new Vector2(0.5f, 0.5f) + (0.5f * (a + b));

        return new RailPath(s => corner - (0.5f * ((b * Mathf.Cos(s * Mathf.Pi / 2)) + (a * Mathf.Sin(s * Mathf.Pi / 2)))), Mathf.Pi / 4, true, true);
    }

    private static Vector3 RailV(Vector2 p, float y) => new Vector3(p.X, y, p.Y);

    private static Basis RailYaw(Vector2 t) => Yaw(Mathf.Atan2(t.X, t.Y));

    private static float RailHash(float x, float z, int salt)
    {
        uint h = (uint)((int)(x * 997f) * 73856093) ^ (uint)((int)(z * 991f) * 19349663) ^ (uint)(salt * 83492791);
        h ^= h << 13;
        h ^= h >> 17;
        h ^= h << 5;

        return (h & 0xffff) / 65535f;
    }

    private static void RailBuild(Kit k, int mask)
    {
        List<int> sides = RailSides(mask);
        Vector2 c = new Vector2(0.5f, 0.5f);
        List<RailPath> paths = [];
        List<RailPath> branches = [];
        bool ns = (mask & 5) == 5, ew = (mask & 10) == 10;

        if (ns)
        {
            paths.Add(RailLine(new Vector2(0.5f, 0), new Vector2(0.5f, 1), true, true));
        }

        if (ew)
        {
            paths.Add(RailLine(new Vector2(0, 0.5f), new Vector2(1, 0.5f), true, true));
        }

        if (sides.Count == 2 && !ns && !ew)
        {
            paths.Add(RailCurve(sides[0], sides[1]));
        }
        else if (sides.Count == 3)
        {
            // A wye: the through line, and a turnout curving from the odd side onto each end of it.
            int odd = sides.Find(d => (mask & (1 << ((d + 2) % 4))) == 0);
            branches.Add(RailCurve(odd, (odd + 1) % 4));
            branches.Add(RailCurve(odd, (odd + 3) % 4));
        }
        else if (sides.Count == 1)
        {
            Vector2 d = _railDir[sides[0]];
            paths.Add(RailLine(c + (d * 0.5f), c - (d * 0.16f), true, false));
        }
        else if (sides.Count == 0)
        {
            paths.Add(RailLine(new Vector2(0.5f, 0.2f), new Vector2(0.5f, 0.8f), false, false));
        }

        List<RailPath> all = [.. paths, .. branches];

        // The gravel bed under everything, then a scatter of loose stones on its shoulders.
        foreach (RailPath p in all)
        {
            RailBed(k, p);
        }

        // Sleepers: the through lines own the middle; a branch's sleepers stop where they would run into another bed.
        foreach (RailPath p in paths)
        {
            RailSleepers(k, p, s => paths.Count < 2 || p.Equals(paths[0]) || RailClear(p.At(s), paths[0], 0.3f));
        }

        foreach (RailPath p in branches)
        {
            RailSleepers(k, p, s => RailClear(p.At(s), paths[0], 0.36f));
        }

        foreach (RailPath p in all)
        {
            RailRails(k, p);
        }

        // Dead ends and lone pieces finish at a buffer stop.
        if (sides.Count == 1)
        {
            Vector2 d = _railDir[sides[0]];
            RailBuffer(k, c - (d * 0.17f), d);
        }
        else if (sides.Count == 0)
        {
            RailBuffer(k, new Vector2(0.5f, 0.2f), new Vector2(0, 1));
            RailBuffer(k, new Vector2(0.5f, 0.8f), new Vector2(0, -1));
        }

        // A dark oil drip between the rails, where engines stand.
        if (sides.Count is 1 or 2)
        {
            RailPath p = all[0];
            Vector2 at = p.At(0.55f);
            k.Box(RailV(at, RailBedTop + 0.002f), new Vector3(0.14f, 0.004f, 0.2f), Palette.Rubber, RailYaw(p.Tangent(0.55f)));
        }
    }

    /// <summary>True if <paramref name="q"/> is at least <paramref name="gap"/> from the centre line of a straight path.</summary>
    private static bool RailClear(Vector2 q, RailPath line, float gap)
    {
        Vector2 a = line.At(0), b = line.At(1);
        Vector2 ab = b - a;
        float t = Mathf.Clamp((q - a).Dot(ab) / ab.LengthSquared(), 0, 1);

        return q.DistanceTo(a + (ab * t)) >= gap;
    }

    private static void RailBed(Kit k, RailPath p)
    {
        bool straight = (p.At(0.5f) - p.At(0).Lerp(p.At(1), 0.5f)).Length() < 0.001f;
        if (straight)
        {
            // Free ends run on a little past the last sleeper and slope off.
            float a = p.EdgeA ? 0 : 0.11f, b = p.EdgeB ? 0 : 0.11f;
            Vector2 t = p.Tangent(0.5f);
            Vector2 from = p.At(0) - (t * a), to = p.At(1) + (t * b);
            Basis yaw = RailYaw(t);
            k.Box(RailV((from + to) / 2, 0.0125f), new Vector3(0.7f, 0.025f, from.DistanceTo(to)), RailBallast, yaw);
            Vector2 from2 = from + (t * (p.EdgeA ? 0 : 0.05f)), to2 = to - (t * (p.EdgeB ? 0 : 0.05f));
            k.Box(RailV((from2 + to2) / 2, 0.0375f), new Vector3(0.58f, 0.025f, from2.DistanceTo(to2)), RailBallast, yaw);
        }
        else
        {
            // Curves are laid in bands across the bed, each band's pieces sized to close up on its outer edge.
            const int n = 20;
            foreach ((float lo, float hi, float y) in new[] { (-0.35f, 0.35f, 0.0125f), (-0.29f, 0.29f, 0.0375f) })
            {
                const int bands = 5;
                float bw = (hi - lo) / bands;
                for (int j = 0; j < bands; j++)
                {
                    float o0 = lo + (j * bw), o1 = o0 + bw, oc = (o0 + o1) / 2;
                    for (int i = 0; i < n; i++)
                    {
                        float s0 = i / (float)n, s1 = (i + 1) / (float)n;
                        Vector2 a = p.At(s0) + (RailNormal(p, s0) * oc), b = p.At(s1) + (RailNormal(p, s1) * oc);
                        float chord = Mathf.Max((p.At(s0) + (RailNormal(p, s0) * o0)).DistanceTo(p.At(s1) + (RailNormal(p, s1) * o0)), (p.At(s0) + (RailNormal(p, s0) * o1)).DistanceTo(p.At(s1) + (RailNormal(p, s1) * o1)));
                        k.Box(RailV((a + b) / 2, y), new Vector3(bw + 0.004f, 0.025f, chord + 0.004f), RailBallast, RailYaw(b - a));
                    }
                }
            }
        }

        // Loose stones on both shoulders, darker and lighter than the bed.
        int stones = Mathf.RoundToInt(p.Length * 22);
        for (int i = 0; i < stones; i++)
        {
            float s = (i + RailHash(i, p.Length, 1)) / stones;
            Vector2 at = p.At(s), t = p.Tangent(s);
            Vector2 nrm = new Vector2(-t.Y, t.X);
            float side = i % 3 == 2 ? (RailHash(i, p.Length, 6) - 0.5f) * 0.26f : (i % 2 == 0 ? 1 : -1) * (0.27f + (0.08f * RailHash(i, p.Length, 2)));
            Vector2 q = at + (nrm * side);
            if (q.X < 0.03f || q.X > 0.97f || q.Y < 0.03f || q.Y > 0.97f)
            {
                continue;
            }

            float r = 0.024f + (0.012f * RailHash(i, p.Length, 3));
            k.Box(RailV(q, i % 3 == 2 ? RailBedTop - 0.004f : 0.03f), new Vector3(r, 0.02f, r * 1.2f), RailHash(i, p.Length, 4) > 0.5f ? RailStoneDark : RailStoneLight, Yaw(RailHash(i, p.Length, 5) * 3f));
        }
    }

    private static void RailSleepers(Kit k, RailPath p, System.Func<float, bool> keep)
    {
        int n = Mathf.Max(2, Mathf.RoundToInt(p.Length / 0.125f));
        for (int i = 0; i < n; i++)
        {
            float s = (i + 0.5f) / n;
            if (!keep(s))
            {
                continue;
            }

            Vector2 at = p.At(s), t = p.Tangent(s);
            Vector2 nrm = new Vector2(-t.Y, t.X);
            Basis yaw = RailYaw(t);

            // Now and then a sleeper has been replaced with a cast concrete one.
            bool concrete = RailHash(at.X, at.Y, 7) > 0.93f;
            float skew = (RailHash(at.X, at.Y, 8) - 0.5f) * 0.08f;
            k.Box(RailV(at, RailTieTop - 0.015f), new Vector3(0.5f, 0.03f, 0.065f), concrete ? RailConcrete : RailSleeper, yaw * Yaw(skew));

            // Tie plates under each rail, spiked down on both sides.
            foreach (float off in new[] { -RailGauge / 2, RailGauge / 2 })
            {
                Vector2 q = at + (nrm * off);
                k.Box(RailV(q, RailTieTop + 0.004f), new Vector3(0.1f, 0.008f, 0.06f), Palette.DarkIron, yaw);
                foreach (float sp in new[] { -0.04f, 0.04f })
                {
                    k.Box(RailV(q + (nrm * sp) + (t * (sp > 0 ? 0.012f : -0.012f)), RailTieTop + 0.012f), new Vector3(0.024f, 0.012f, 0.024f), Palette.Iron, yaw);
                }
            }
        }
    }

    private static void RailRails(Kit k, RailPath p)
    {
        bool straight = (p.At(0.5f) - p.At(0).Lerp(p.At(1), 0.5f)).Length() < 0.001f;
        int n = straight ? 1 : 12;
        foreach (float off in new[] { -RailGauge / 2, RailGauge / 2 })
        {
            for (int i = 0; i < n; i++)
            {
                float s0 = i / (float)n, s1 = (i + 1) / (float)n;
                Vector2 a = p.At(s0) + (RailNormal(p, s0) * off), b = p.At(s1) + (RailNormal(p, s1) * off);
                Vector2 mid = (a + b) / 2;
                Basis yaw = RailYaw(b - a);
                float len = a.DistanceTo(b) + (straight ? 0f : 0.006f);
                const float foot = RailTieTop + 0.008f;
                k.Box(RailV(mid, foot + 0.005f), new Vector3(0.06f, 0.01f, len), Palette.DarkIron, yaw);
                k.Box(RailV(mid, foot + 0.025f), new Vector3(0.022f, 0.032f, len), Palette.Iron, yaw);
                k.Box(RailV(mid, RailHeadTop - 0.011f), new Vector3(0.044f, 0.022f, len), RailHead, yaw);
            }

            // Half a fishplate at each tile edge, bolted through the web; the neighbour supplies the other half.
            foreach ((float s, bool edge) in new[] { (0f, p.EdgeA), (1f, p.EdgeB) })
            {
                Vector2 t = p.Tangent(s), nrm = RailNormal(p, s);
                Vector2 at = p.At(s) + (nrm * off);
                if (!edge)
                {
                    // A free rail end: a bolted end cap.
                    k.Box(RailV(at, RailTieTop + 0.03f), new Vector3(0.05f, 0.05f, 0.025f), Palette.DarkIron, RailYaw(t));
                    continue;
                }

                Vector2 inward = s < 0.5f ? t : -t;
                foreach (float side in new[] { -1f, 1f })
                {
                    Vector2 q = at + (inward * 0.05f) + (nrm * side * 0.021f);
                    k.Box(RailV(q, RailTieTop + 0.033f), new Vector3(0.012f, 0.03f, 0.1f), Palette.DarkIron, RailYaw(t));
                    k.Box(RailV(q + (nrm * side * 0.008f) + (inward * 0.025f), RailTieTop + 0.033f), new Vector3(0.022f, 0.022f, 0.022f), Palette.Steel, RailYaw(t));
                }
            }
        }
    }

    private static Vector2 RailNormal(RailPath p, float s)
    {
        Vector2 t = p.Tangent(s);

        return new Vector2(-t.Y, t.X);
    }

    /// <summary>A buffer stop at <paramref name="at"/>, its buffers facing back along the track toward <paramref name="toward"/>.</summary>
    private static void RailBuffer(Kit k, Vector2 at, Vector2 toward)
    {
        Vector2 side = new Vector2(-toward.Y, toward.X);
        Basis yaw = RailYaw(toward);

        // Two raked struts from the rails behind, carrying a painted beam faced with hazard stripes.
        foreach (float off in new[] { -RailGauge / 2, RailGauge / 2 })
        {
            Vector2 q = at + (side * off);
            k.Rod(RailV(q - (toward * 0.085f), RailTieTop + 0.005f), RailV(q + (toward * 0.01f), 0.155f), 0.018f, Palette.DarkIron, 8);
            k.Box(RailV(q - (toward * 0.04f), 0.11f), new Vector3(0.03f, 0.1f, 0.03f), Palette.DarkIron, yaw);
        }

        k.Box(RailV(at + (toward * 0.01f), 0.15f), new Vector3(0.52f, 0.06f, 0.05f), Palette.Oxide, yaw);
        k.Box(RailV(at + (toward * 0.038f), 0.15f), new Vector3(0.44f, 0.045f, 0.008f), Palette.Hazard, yaw);
        k.Rivets(RailV(at + (toward * 0.04f) - (side * 0.24f), 0.17f), RailV(at + (toward * 0.04f) + (side * 0.24f), 0.17f), 2, 0.022f, Palette.Steel);

        // Sprung buffers in front of the rails, rubber faced.
        foreach (float off in new[] { -RailGauge / 2, RailGauge / 2 })
        {
            Vector2 q = at + (side * off) + (toward * 0.035f);
            k.Rod(RailV(q, 0.15f), RailV(q + (toward * 0.05f), 0.15f), 0.016f, Palette.Steel, 10);
            k.Rod(RailV(q + (toward * 0.05f), 0.15f), RailV(q + (toward * 0.07f), 0.15f), 0.032f, Palette.Rubber, 14);
        }

        // A red stop lamp on the beam, lighting the track in front of it.
        Vector2 lamp = at - (side * 0.05f);
        k.Cyl(RailV(lamp, 0.18f), 0.02f, 0.025f, Palette.DarkIron, -1, 10);
        k.Ball(RailV(lamp, 0.21f), 0.022f, Palette.Glow(new Color(1f, 0.15f, 0.08f), 2.5f));
        k.Light(RailV(lamp + (toward * 0.06f), 0.22f), new Color(1f, 0.25f, 0.12f), 0.3f, 0.25f);
    }
}
