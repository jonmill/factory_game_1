using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Orbital Collector: a skyhook ground anchor, a winch drum reeling a tether over a tower into the sky, with a cryo dewar and an ore bin.</summary>
    private static ModelDef OrbitalCollectorModel => new("orbital-collector", 3, 3, 3.5f, OrbitalCollectorBuild, Frames: 16, Fps: 8, Glows: true, Reach: 1.4f, Puffs: [(new Vector3(2.42f, 1.12f, 2.02f), Emit.Vapor)]);

    /// <summary>Centre of the tether tower on the ground.</summary>
    private static readonly Vector3 _orbitalCollectorTower = new Vector3(2.12f, 0, 0.82f);

    /// <summary>The winch drum's axle centre (axis runs north-south).</summary>
    private static readonly Vector3 _orbitalCollectorDrum = new Vector3(0.78f, 1.02f, 1.1f);

    /// <summary>Centre of the tower-top sheave (axis north-south).</summary>
    private static readonly Vector3 _orbitalCollectorSheave = new Vector3(2.12f, 2.36f, 0.82f);

    private static void OrbitalCollectorBuild(Kit k, Color accent)
    {
        Material hole = Palette.Paint(new Color(0.04f, 0.035f, 0.03f), 0, 1);

        OrbitalCollectorWinch(k, accent, hole);
        OrbitalCollectorTower(k, accent, hole);
        OrbitalCollectorTether(k, accent);
        OrbitalCollectorDewar(k, accent);
        OrbitalCollectorOreBin(k, accent, hole);
        OrbitalCollectorControls(k, accent);
        OrbitalCollectorMast(k, accent);
    }

    /// <summary>Weathered tether ribbon: dark braided composite.</summary>
    private static Material OrbitalCollectorRibbon => Palette.Weathered(new Color(0.16f, 0.15f, 0.13f), 0.3f, 0.5f, rust: 0f, grime: 0.3f, streaks: 0.1f, wear: 0.6f, wearColor: new Color(0.5f, 0.47f, 0.42f));

    /// <summary>A whole-loop frame index, 0–15.</summary>
    private static int OrbitalCollectorFrame(Kit k) => Mathf.RoundToInt(k.Phase * 16) % 16;

    /// <summary>A spoked wheel standing upright with its axis north-south, turned by <paramref name="angle"/>.</summary>
    private static void OrbitalCollectorSpokes(Kit k, Vector3 c, float r, int count, float angle, Material mat, float thick)
    {
        for (int i = 0; i < count; i++)
        {
            float a = angle + (i * Mathf.Tau / count);
            Vector3 mid = c + new Vector3(Mathf.Cos(a) * r * 0.5f, Mathf.Sin(a) * r * 0.5f, 0);
            k.Box(mid, new Vector3(r, thick, thick), mat, Roll(a));
        }
    }

    /// <summary>The winch house in the west: a chamfered composite housing on skids carrying the exposed tether drum.</summary>
    private static void OrbitalCollectorWinch(Kit k, Color accent, Material hole)
    {
        // Skids on concrete footings.
        foreach (float x in new[] { 0.3f, 1.2f })
        {
            k.Slab(x - 0.06f, 0.36f, 0.12f, 1.52f, 0.1f, Palette.DarkIron);
            foreach (float z in new[] { 0.44f, 1.12f, 1.8f })
            {
                k.Slab(x - 0.1f, z - 0.08f, 0.2f, 0.16f, 0.05f, Palette.Concrete);
                k.Cyl(new Vector3(x - 0.06f, 0.1f, z), 0.024f, 0.02f, Palette.Steel, -1, 6);
                k.Cyl(new Vector3(x + 0.06f, 0.1f, z), 0.024f, 0.02f, Palette.Steel, -1, 6);
            }
        }

        // Housing: dark composite with bone panels on the south and top edges.
        k.Bevel(0.2f, 0.42f, 1.16f, 1.36f, 0.62f, 0.08f, Palette.HullDark, 0.1f);
        k.Bevel(0.24f, 0.46f, 1.08f, 1.28f, 0.05f, 0.07f, Palette.HullDark, 0.72f);
        k.Slab(0.2f, 1.72f, 1.16f, 0.06f, 0.05f, Palette.Hull, 0.7f);
        k.Slab(0.2f, 0.42f, 0.06f, 1.3f, 0.05f, Palette.Hull, 0.7f);
        k.Clutter(1.08f, 0.5f, 0.22f, 1.2f, 0.77f, 7, 6, Palette.HullDark);
        k.Clutter(0.26f, 0.5f, 0.18f, 1.2f, 0.77f, 11, 5, Palette.HullDark);
        k.Slab(0.3f, 1.76f, 0.4f, 0.03f, 0.4f, Palette.Hull, 0.2f);
        k.Slab(0.82f, 1.76f, 0.44f, 0.03f, 0.22f, Palette.Hull, 0.38f);
        k.Vent(new Vector3(1.04f, 0.26f, 1.785f), 0.34f, 0.14f, Vector3.Back, Palette.Steel);
        k.Rivets(new Vector3(0.32f, 0.63f, 1.79f), new Vector3(0.68f, 0.63f, 1.79f), 5, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(0.32f, 0.24f, 1.79f), new Vector3(0.68f, 0.24f, 1.79f), 5, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(0.84f, 0.63f, 1.79f), new Vector3(1.24f, 0.63f, 1.79f), 5, 0.022f, Palette.Steel);

        // Sealed service hatch on the south face.
        k.Box(new Vector3(0.5f, 0.42f, 1.79f), new Vector3(0.26f, 0.3f, 0.02f), Palette.HullDark);
        k.Box(new Vector3(0.5f, 0.42f, 1.8f), new Vector3(0.2f, 0.24f, 0.01f), hole);
        k.Box(new Vector3(0.5f, 0.42f, 1.805f), new Vector3(0.18f, 0.22f, 0.012f), Palette.HullDark);
        k.Rod(new Vector3(0.58f, 0.36f, 1.82f), new Vector3(0.58f, 0.48f, 1.82f), 0.01f, Palette.Steel, 6);
        foreach (float y in new[] { 0.34f, 0.5f })
        {
            k.Box(new Vector3(0.38f, y, 1.815f), new Vector3(0.03f, 0.05f, 0.02f), Palette.Steel);
        }

        // East side: the motor and gearbox driving the drum.
        k.Cyl(new Vector3(1.36f, 0.72f, 1.36f), 0.15f, 0.32f, Palette.Hull, -1, 20);
        k.Cyl(new Vector3(1.36f, 1.04f, 1.36f), 0.16f, 0.04f, Palette.HullDark, -1, 20);
        for (int i = 0; i < 6; i++)
        {
            float y = 0.76f + (i * 0.045f);
            k.Ring(new Vector3(1.36f, y, 1.36f), 0.14f, 0.165f, Palette.DarkIron);
        }

        k.BoltCircle(new Vector3(1.36f, 1.08f, 1.36f), 0.12f, 8, Palette.Steel);
        k.Box(new Vector3(1.36f, 1.12f, 1.36f), new Vector3(0.1f, 0.04f, 0.1f), Palette.HullDark);
        k.Cyl(new Vector3(1.36f, 1.14f, 1.36f), 0.025f, 0.03f, Palette.Glow(accent, 1.8f), -1, 10);

        // End bearings: composite A-frames rising from the housing to the axle.
        foreach (float z in new[] { 0.5f, 1.7f })
        {
            k.Box(new Vector3(0.58f, 0.9f, z), new Vector3(0.06f, 0.36f, 0.08f), Palette.HullDark, Roll(-0.35f));
            k.Box(new Vector3(0.98f, 0.9f, z), new Vector3(0.06f, 0.36f, 0.08f), Palette.HullDark, Roll(0.35f));
            k.Rod(new Vector3(_orbitalCollectorDrum.X, _orbitalCollectorDrum.Y, z - 0.06f), new Vector3(_orbitalCollectorDrum.X, _orbitalCollectorDrum.Y, z + 0.06f), 0.09f, Palette.Hull, 16);
            k.Rod(new Vector3(_orbitalCollectorDrum.X, _orbitalCollectorDrum.Y, z - 0.07f), new Vector3(_orbitalCollectorDrum.X, _orbitalCollectorDrum.Y, z + 0.07f), 0.04f, Palette.Steel, 10);
            k.Slab(0.48f, z - 0.06f, 0.6f, 0.12f, 0.04f, Palette.DarkIron, 0.72f);
        }

        // The drum: dark core wound with ribbon, flanges at both ends with turning spokes.
        Vector3 d = _orbitalCollectorDrum;
        k.Rod(new Vector3(d.X, d.Y, 0.62f), new Vector3(d.X, d.Y, 1.58f), 0.26f, OrbitalCollectorRibbon, 24);
        for (int i = 0; i < 7; i++)
        {
            float z = 0.68f + (i * 0.14f);
            k.Ring(new Vector3(d.X, d.Y, z), 0.25f, 0.28f, i % 3 == 1 ? Palette.HullDark : OrbitalCollectorRibbon, Pitch(Mathf.Pi / 2));
        }

        float turn = k.Spin;
        foreach (float z in new[] { 0.6f, 1.6f })
        {
            k.Rod(new Vector3(d.X, d.Y, z - 0.025f), new Vector3(d.X, d.Y, z + 0.025f), 0.34f, Palette.Hull, 28);
            k.Rod(new Vector3(d.X, d.Y, z - 0.03f), new Vector3(d.X, d.Y, z + 0.03f), 0.08f, Palette.DarkIron, 12);
        }

        // Spokes and bolt heads on the visible south flange, turning with the drum.
        Vector3 face = new Vector3(d.X, d.Y, 1.635f);
        k.Ring(face, 0.27f, 0.33f, Palette.HullDark, Pitch(Mathf.Pi / 2));
        OrbitalCollectorSpokes(k, face, 0.28f, 6, turn, Palette.HullDark, 0.045f);
        for (int i = 0; i < 12; i++)
        {
            float a = turn + (i * Mathf.Tau / 12);
            k.Ball(face + new Vector3(Mathf.Cos(a) * 0.3f, Mathf.Sin(a) * 0.3f, 0.01f), 0.022f, Palette.Steel);
        }

        // A bright index mark on the flange, so the turning reads.
        k.Box(face + new Vector3(Mathf.Cos(turn) * 0.2f, Mathf.Sin(turn) * 0.2f, 0.03f), new Vector3(0.09f, 0.03f, 0.02f), Palette.Hazard, Roll(turn));

        // Level-wind guide riding a screw over the drum, leading the ribbon off toward the tower.
        float lw = 0.9f + (0.25f * Mathf.Sin(k.Spin));
        k.Rod(new Vector3(d.X + 0.3f, d.Y + 0.3f, 0.55f), new Vector3(d.X + 0.3f, d.Y + 0.3f, 1.65f), 0.022f, Palette.Steel, 8);
        k.Box(new Vector3(d.X + 0.3f, d.Y + 0.3f, lw), new Vector3(0.1f, 0.1f, 0.1f), Palette.Hull);
        k.Box(new Vector3(d.X + 0.3f, d.Y + 0.36f, lw), new Vector3(0.06f, 0.03f, 0.06f), Palette.Glow(accent, 1.6f));

        // A covered cable duct along the ground from the winch house to the tower base.
        k.Slab(1.36f, 0.62f, 0.44f, 0.14f, 0.06f, Palette.HullDark);
        k.Slab(1.38f, 0.64f, 0.4f, 0.1f, 0.015f, Palette.Hull, 0.06f);
        k.Rivets(new Vector3(1.42f, 0.08f, 0.69f), new Vector3(1.74f, 0.08f, 0.69f), 4, 0.022f, Palette.Steel);

        // Cable loom from the motor down to the control cabinet.
        k.Cable(new Vector3(1.4f, 0.75f, 1.52f), new Vector3(1.0f, 0.5f, 2.08f), 0.1f, Palette.Rubber);
        k.Cable(new Vector3(1.32f, 0.72f, 1.52f), new Vector3(0.95f, 0.48f, 2.08f), 0.12f, Palette.Rubber);
    }

    /// <summary>The tether tower in the north-east: a tapered composite column on splayed legs, a radiator wing, and the sheave head.</summary>
    private static void OrbitalCollectorTower(Kit k, Color accent, Material hole)
    {
        Vector3 t = _orbitalCollectorTower;

        // Four splayed legs on concrete footings.
        foreach ((float dx, float dz) in new[] { (-0.42f, -0.42f), (0.42f, -0.42f), (-0.42f, 0.42f), (0.42f, 0.42f) })
        {
            Vector3 foot = t + new Vector3(dx, 0, dz);
            k.Cyl(foot, 0.1f, 0.06f, Palette.Concrete, 0.09f, 8);
            k.BoltCircle(foot + new Vector3(0, 0.06f, 0), 0.06f, 4, Palette.Steel);
            k.Rod(foot + new Vector3(0, 0.06f, 0), t + new Vector3(dx * 0.4f, 0.62f, dz * 0.4f), 0.04f, Palette.HullDark, 8);
            k.Rod(foot + new Vector3(0, 0.06f, 0), t + new Vector3(dx * 0.3f, 0.3f, dz * 0.3f), 0.022f, Palette.Steel, 6);
        }

        // Receiving base: a squat drum where payload comes down, with a hatch to the south.
        k.Cyl(t + new Vector3(0, 0.22f, 0), 0.3f, 0.46f, Palette.HullDark, 0.27f, 8);
        k.Cyl(t + new Vector3(0, 0.66f, 0), 0.29f, 0.05f, Palette.Hull, 0.27f, 8);
        k.Box(t + new Vector3(0, 0.42f, 0.27f), new Vector3(0.2f, 0.24f, 0.03f), Palette.Hull);
        k.Box(t + new Vector3(0, 0.42f, 0.285f), new Vector3(0.14f, 0.18f, 0.02f), hole);
        k.Box(t + new Vector3(0, 0.56f, 0.29f), new Vector3(0.12f, 0.025f, 0.02f), Palette.Glow(accent, 1.6f));

        // Tapered column with bone bands and seams.
        k.Cyl(t + new Vector3(0, 0.71f, 0), 0.2f, 1.45f, Palette.HullDark, 0.12f, 8);
        foreach (float y in new[] { 0.9f, 1.35f, 1.8f })
        {
            float r = Mathf.Lerp(0.2f, 0.12f, (y - 0.71f) / 1.45f);
            k.Cyl(t + new Vector3(0, y, 0), r + 0.02f, 0.07f, Palette.Hull, r + 0.015f, 8);
            k.BoltCircle(t + new Vector3(0, y + 0.07f, 0), r + 0.005f, 8, Palette.Steel);
        }

        // The upper section is a newer bone sleeve where the line loads are carried.
        k.Cyl(t + new Vector3(0, 1.87f, 0), 0.15f, 0.29f, Palette.Hull, 0.13f, 8);
        k.Vent(t + new Vector3(0, 2.0f, 0.14f), 0.12f, 0.12f, Vector3.Back, Palette.HullDark);

        // Climb rungs up the south-west face.
        for (float y = 0.8f; y < 2.1f; y += 0.12f)
        {
            float r = Mathf.Lerp(0.2f, 0.12f, (y - 0.71f) / 1.45f) + 0.03f;
            k.Rod(t + new Vector3(-r * 0.7f, y, r * 0.35f), t + new Vector3(-r * 0.35f, y, r * 0.7f), 0.01f, Palette.Steel, 5);
        }

        // Radiator wing to the east: a south-facing panel of horizontal fins on a spar, coolant lines to the column.
        Vector3 spar = t + new Vector3(0.14f, 1.3f, 0);
        k.Rod(spar, spar + new Vector3(0.64f, 0, 0), 0.03f, Palette.HullDark, 8);
        k.Rod(spar + new Vector3(0, 0.36f, 0), spar + new Vector3(0.5f, 0.2f, 0), 0.016f, Palette.Steel, 6);
        k.Box(spar + new Vector3(0.44f, 0.02f, 0), new Vector3(0.44f, 0.42f, 0.04f), Palette.HullDark);
        for (int i = 0; i < 7; i++)
        {
            float y = -0.16f + (i * 0.055f);
            k.Box(spar + new Vector3(0.44f, y, 0.03f), new Vector3(0.42f, 0.024f, 0.05f), i % 3 == 0 ? Palette.Steel : Palette.Hull);
        }

        foreach (float x in new[] { 0.22f, 0.66f })
        {
            k.Box(spar + new Vector3(x, 0.02f, 0.03f), new Vector3(0.03f, 0.46f, 0.06f), Palette.HullDark);
            k.Rivets(spar + new Vector3(x, -0.16f, 0.065f), spar + new Vector3(x, 0.2f, 0.065f), 3, 0.022f, Palette.Steel);
        }

        k.Pipe(0.02f, Palette.Copper, spar + new Vector3(0.06f, -0.2f, 0.1f), spar + new Vector3(0.18f, -0.2f, 0.1f), spar + new Vector3(0.18f, -0.14f, 0.06f));

        // Sheave head: a fork on a collar, the sheave turning, a guide ring above with the accent glow.
        Vector3 s = _orbitalCollectorSheave;
        k.Cyl(t + new Vector3(0, 2.16f, 0), 0.15f, 0.06f, Palette.Hull, 0.14f, 8);
        foreach (float z in new[] { -0.07f, 0.07f })
        {
            k.Box(new Vector3(s.X, 2.27f, s.Z + z), new Vector3(0.12f, 0.2f, 0.025f), Palette.HullDark);
        }

        k.Ring(new Vector3(s.X, s.Y, s.Z), 0.13f, 0.17f, Palette.Steel, Pitch(Mathf.Pi / 2));
        OrbitalCollectorSpokes(k, new Vector3(s.X, s.Y, s.Z + 0.09f), 0.14f, 4, -k.Spin / 2, Palette.HullDark, 0.03f);
        k.Rod(new Vector3(s.X, s.Y, s.Z - 0.1f), new Vector3(s.X, s.Y, s.Z + 0.1f), 0.03f, Palette.Steel, 8);

        Vector3 guide = new Vector3(s.X + 0.15f, 2.62f, s.Z);
        k.Rod(new Vector3(s.X + 0.06f, 2.3f, s.Z - 0.09f), guide + new Vector3(-0.04f, 0, -0.04f), 0.022f, Palette.HullDark, 6);
        k.Rod(new Vector3(s.X + 0.06f, 2.3f, s.Z + 0.09f), guide + new Vector3(-0.04f, 0, 0.04f), 0.022f, Palette.HullDark, 6);
        k.Ring(guide, 0.05f, 0.1f, Palette.Hull);
        k.Ring(guide + new Vector3(0, 0.025f, 0), 0.05f, 0.075f, Palette.Glow(accent, 2.2f));
        k.Light(guide + new Vector3(0, 0.1f, 0.1f), accent, 1.4f, 1.0f);

        // Beacon on a stalk: two short blinks a loop.
        Vector3 b = t + new Vector3(-0.1f, 2.22f, -0.1f);
        k.Rod(b, b + new Vector3(0, 0.22f, 0), 0.012f, Palette.Steel, 6);
        bool on = OrbitalCollectorFrame(k) % 8 < 2;
        k.Ball(b + new Vector3(0, 0.25f, 0), 0.035f, on ? Palette.Glow(new Color(1f, 0.3f, 0.2f), 3f) : Palette.Paint(new Color(0.35f, 0.1f, 0.08f), 0.1f, 0.4f));
        if (on)
        {
            k.Light(b + new Vector3(0, 0.3f, 0), new Color(1f, 0.3f, 0.2f), 0.8f, 0.8f);
        }
    }

    /// <summary>The ribbon from the drum over the sheave and up into the sky, with marker collars travelling along it.</summary>
    private static void OrbitalCollectorTether(Kit k, Color accent)
    {
        Vector3 d = _orbitalCollectorDrum;
        Vector3 from = new Vector3(d.X + 0.3f, d.Y + 0.3f, 0.9f);
        Vector3 over = new Vector3(_orbitalCollectorSheave.X - 0.1f, _orbitalCollectorSheave.Y + 0.13f, _orbitalCollectorSheave.Z);
        k.Rod(new Vector3(d.X + 0.05f, d.Y + 0.27f, 0.9f), from, 0.024f, OrbitalCollectorRibbon, 8);
        k.Rod(from, over, 0.024f, OrbitalCollectorRibbon, 8);

        Vector3 top = new Vector3(_orbitalCollectorSheave.X + 0.15f, 2.4f, _orbitalCollectorSheave.Z);
        Vector3 sky = new Vector3(top.X, 3.5f, top.Z);
        k.Rod(over, top + new Vector3(0, 0.04f, 0), 0.024f, OrbitalCollectorRibbon, 8);
        k.Rod(top, sky, 0.026f, OrbitalCollectorRibbon, 8);

        // Marker collars: one spacing of travel per loop, so the loop closes. Inbound on the sky line, outbound to the drum.
        const float gap = 0.2f;
        for (int i = 0; i < 4; i++)
        {
            float y = 2.7f + ((i + (1 - k.Phase)) * gap);
            if (y < 3.45f)
            {
                k.Cyl(new Vector3(sky.X, y, sky.Z), 0.04f, 0.035f, i % 2 == 0 ? Palette.Steel : Palette.Glow(accent, 1.5f), -1, 10);
            }
        }

        float len = from.DistanceTo(over);
        Vector3 dir = (from - over) / len;
        for (int i = 0; i < 6; i++)
        {
            float f = (i + k.Phase) * 0.28f;
            if (f > 0.08f && f < len - 0.08f)
            {
                k.Ball(over + (dir * f), 0.035f, Palette.Steel);
            }
        }
    }

    /// <summary>The helium-3 cryo dewar in the south-east: a frosted bone vessel on legs, fed from the tower base.</summary>
    private static void OrbitalCollectorDewar(Kit k, Color accent)
    {
        Vector3 c = new Vector3(2.42f, 0, 2.02f);
        Material frost = Palette.Weathered(new Color(0.6f, 0.6f, 0.58f), 0.1f, 0.6f, rust: 0f, grime: 0.35f, streaks: 0.6f, wear: 0.4f, panel: 0.3f, wearColor: new Color(0.8f, 0.8f, 0.78f));

        foreach (float a in new[] { 0.6f, 2.7f, 4.8f })
        {
            Vector3 foot = c + new Vector3(Mathf.Cos(a) * 0.3f, 0, Mathf.Sin(a) * 0.3f);
            k.Cyl(foot, 0.07f, 0.04f, Palette.Concrete, -1, 8);
            k.Rod(foot + new Vector3(0, 0.04f, 0), c + new Vector3(Mathf.Cos(a) * 0.2f, 0.3f, Mathf.Sin(a) * 0.2f), 0.03f, Palette.HullDark, 6);
        }

        k.Cyl(c + new Vector3(0, 0.22f, 0), 0.2f, 0.1f, Palette.HullDark, 0.27f, 20);
        k.Cyl(c + new Vector3(0, 0.32f, 0), 0.27f, 0.5f, Palette.HullDark, -1, 24);
        k.Cyl(c + new Vector3(0, 0.42f, 0), 0.28f, 0.22f, frost, -1, 24);
        k.Ball(c + new Vector3(0, 0.82f, 0), 0.27f, Palette.Hull, true);
        k.Ring(c + new Vector3(0, 0.86f, 0), 0.24f, 0.28f, Palette.HullDark);
        foreach (float y in new[] { 0.4f, 0.66f, 0.8f })
        {
            k.Ring(c + new Vector3(0, y, 0), 0.26f, 0.295f, Palette.Steel);
        }

        // Accent band: the fill level indicator on the south face, stepping up through the loop.
        int lvl = (OrbitalCollectorFrame(k) / 4) + 1;
        for (int i = 0; i < 4; i++)
        {
            Material m = i < lvl ? Palette.Glow(accent, 1.8f) : Palette.Paint(new Color(0.12f, 0.1f, 0.08f), 0.1f, 0.5f);
            k.Box(c + new Vector3(0, 0.46f + (i * 0.065f), 0.285f), new Vector3(0.1f, 0.045f, 0.02f), m);
        }

        k.Box(c + new Vector3(0, 0.57f, 0.28f), new Vector3(0.14f, 0.3f, 0.015f), Palette.DarkIron);
        k.Light(c + new Vector3(0, 0.55f, 0.45f), accent, 1f, 0.7f);

        // Top fittings: relief stack (vapour), valve and the transfer line from the tower base.
        k.Cyl(c + new Vector3(0, 1.05f, 0), 0.07f, 0.05f, Palette.Hull, -1, 12);
        k.BoltCircle(c + new Vector3(0, 1.1f, 0), 0.05f, 6, Palette.Steel);
        k.Rod(c + new Vector3(0, 1.1f, 0), c + new Vector3(0, 1.2f, 0), 0.02f, Palette.Steel, 8);
        k.Valve(c + new Vector3(-0.15f, 0.98f, 0.05f), Palette.Copper);
        k.Gauge(c + new Vector3(0.16f, 0.95f, 0.08f));

        Material line = Palette.Weathered(new Color(0.55f, 0.5f, 0.4f), 0.4f, 0.4f, rust: 0f, grime: 0.4f, streaks: 0.3f, wear: 0.6f);
        k.Pipe(0.035f, line, _orbitalCollectorTower + new Vector3(0.26f, 0.32f, 0.12f), new Vector3(2.6f, 0.32f, 0.94f), new Vector3(2.6f, 0.32f, 1.6f), new Vector3(2.6f, 0.86f, 1.6f), new Vector3(2.52f, 0.94f, 1.82f));
        for (int i = 0; i < 4; i++)
        {
            float z = 1.02f + (i * 0.16f);
            k.Ring(new Vector3(2.6f, 0.32f, z), 0.033f, 0.05f, Palette.Glow(accent, 1.2f), Pitch(Mathf.Pi / 2));
        }

        k.Slab(2.54f, 1.2f, 0.12f, 0.1f, 0.28f, Palette.HullDark);
    }

    /// <summary>The osmiridium ore bin in the south: a chamfered hopper on legs, fed by a chute from the tower base.</summary>
    private static void OrbitalCollectorOreBin(Kit k, Color accent, Material hole)
    {
        const float x = 1.32f, z = 1.96f;
        foreach ((float dx, float dz) in new[] { (0.06f, 0.06f), (0.54f, 0.06f), (0.06f, 0.6f), (0.54f, 0.6f) })
        {
            k.Slab(x + dx - 0.06f, z + dz - 0.06f, 0.12f, 0.12f, 0.04f, Palette.Concrete);
            k.Slab(x + dx - 0.03f, z + dz - 0.03f, 0.06f, 0.06f, 0.36f, Palette.HullDark, 0.04f);
        }

        k.Bevel(x, z, 0.6f, 0.66f, 0.36f, 0.06f, Palette.Hull, 0.32f);
        k.Bevel(x + 0.04f, z + 0.04f, 0.52f, 0.58f, 0.04f, 0.05f, Palette.HullDark, 0.68f);
        k.Slab(x + 0.08f, z + 0.08f, 0.44f, 0.5f, 0.02f, hole, 0.71f);

        // Ore heaped in the mouth: dark metallic lumps with a blue sheen.
        Material ore = Palette.Weathered(new Color(0.26f, 0.27f, 0.3f), 0.8f, 0.3f, rust: 0f, grime: 0.3f, streaks: 0f, wear: 0.8f, wearColor: new Color(0.7f, 0.72f, 0.78f));
        foreach ((float ox, float oz, float r) in new[] { (0.18f, 0.2f, 0.07f), (0.32f, 0.3f, 0.08f), (0.42f, 0.18f, 0.06f), (0.22f, 0.42f, 0.065f), (0.4f, 0.44f, 0.07f), (0.3f, 0.12f, 0.05f) })
        {
            k.Ball(new Vector3(x + ox, 0.7f, z + oz), r, ore);
        }

        // Bone panel seams and rivets on the south face, a stencil plate and an accent status lamp.
        k.Rivets(new Vector3(x + 0.08f, 0.38f, z + 0.665f), new Vector3(x + 0.52f, 0.38f, z + 0.665f), 5, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(x + 0.08f, 0.62f, z + 0.665f), new Vector3(x + 0.52f, 0.62f, z + 0.665f), 5, 0.022f, Palette.Steel);
        k.Box(new Vector3(x + 0.3f, 0.5f, z + 0.665f), new Vector3(0.26f, 0.1f, 0.01f), Palette.HullDark);
        k.Box(new Vector3(x + 0.5f, 0.5f, z + 0.67f), new Vector3(0.04f, 0.04f, 0.02f), Palette.Glow(accent, 1.6f));
        k.Slab(x + 0.24f, z + 0.66f, 0.12f, 0.06f, 0.1f, Palette.HullDark, 0.2f);

        // Chute from the tower base down into the bin.
        Vector3 a = _orbitalCollectorTower + new Vector3(-0.22f, 0.5f, 0.2f);
        Vector3 b = new Vector3(x + 0.42f, 0.8f, z + 0.12f);
        k.Box((a + b) / 2, new Vector3(0.16f, 0.06f, a.DistanceTo(b)), Palette.HullDark, Basis.LookingAt(b - a, Vector3.Up));
        k.Box(((a + b) / 2) + new Vector3(0, 0.05f, 0), new Vector3(0.18f, 0.03f, a.DistanceTo(b) * 0.9f), Palette.Hull, Basis.LookingAt(b - a, Vector3.Up));
        k.Box(b + new Vector3(0, -0.1f, 0), new Vector3(0.05f, 0.2f, 0.05f), Palette.HullDark);
    }

    /// <summary>The control cabinet south of the winch: a tilted screen in the accent colour and a power entry.</summary>
    private static void OrbitalCollectorControls(Kit k, Color accent)
    {
        k.Slab(0.72f, 2.02f, 0.46f, 0.3f, 0.04f, Palette.Concrete);
        k.Bevel(0.76f, 2.06f, 0.38f, 0.22f, 0.5f, 0.04f, Palette.HullDark, 0.04f);
        k.Slab(0.74f, 2.04f, 0.42f, 0.26f, 0.04f, Palette.HullDark, 0.54f);
        k.Clutter(0.78f, 2.08f, 0.34f, 0.18f, 0.58f, 3, 3, Palette.Hull);
        Basis tilt = Pitch(-0.5f);
        k.Box(new Vector3(0.95f, 0.46f, 2.3f), new Vector3(0.3f, 0.16f, 0.03f), Palette.Hull, tilt);
        float glow = 0.9f + (0.3f * (OrbitalCollectorFrame(k) % 4 < 2 ? 1 : 0));
        k.Box(new Vector3(0.95f, 0.465f, 2.315f), new Vector3(0.24f, 0.11f, 0.01f), Palette.Glow(accent, glow), tilt);
        k.Vent(new Vector3(0.95f, 0.22f, 2.285f), 0.24f, 0.12f, Vector3.Back, Palette.Steel);
        k.Rivets(new Vector3(0.8f, 0.06f, 2.29f), new Vector3(1.1f, 0.06f, 2.29f), 4, 0.022f, Palette.Steel);
        k.Light(new Vector3(0.95f, 0.5f, 2.5f), accent, 0.7f, 0.35f);

        // Power entry: a short post with an insulator and rubber feed into the cabinet.
        Vector3 p = new Vector3(0.36f, 0, 2.2f);
        k.Cyl(p, 0.06f, 0.05f, Palette.Concrete, -1, 8);
        k.Cyl(p + new Vector3(0, 0.05f, 0), 0.03f, 0.55f, Palette.HullDark, 0.025f, 8);
        k.Cyl(p + new Vector3(0, 0.6f, 0), 0.04f, 0.08f, Palette.Glass, 0.03f, 10);
        k.Cable(p + new Vector3(0, 0.62f, 0), new Vector3(0.76f, 0.4f, 2.16f), 0.12f, Palette.Rubber);
    }

    /// <summary>A tracking mast in the south-west with a small dish following the orbital end.</summary>
    private static void OrbitalCollectorMast(Kit k, Color accent)
    {
        Vector3 m = new Vector3(0.3f, 0, 2.62f);
        k.Slab(m.X - 0.12f, m.Z - 0.12f, 0.24f, 0.24f, 0.05f, Palette.Concrete);
        foreach ((float dx, float dz) in new[] { (-0.08f, -0.08f), (0.08f, -0.08f), (-0.08f, 0.08f), (0.08f, 0.08f) })
        {
            k.Cyl(m + new Vector3(dx, 0.05f, dz), 0.022f, 0.02f, Palette.Steel, -1, 6);
        }

        k.Cyl(m + new Vector3(0, 0.05f, 0), 0.06f, 0.9f, Palette.HullDark, 0.04f, 8);
        k.Cyl(m + new Vector3(0, 0.5f, 0), 0.07f, 0.05f, Palette.Hull, -1, 8);

        float yaw = 0.6f * Mathf.Sin(k.Spin);
        Kit g = k.Group(m + new Vector3(0, 0.98f, 0), Yaw(yaw) * Pitch(0.6f));
        Vector3 h = Vector3.Zero;
        g.Cyl(h + new Vector3(0, -0.04f, 0), 0.05f, 0.08f, Palette.HullDark, -1, 10);
        g.Cyl(h + new Vector3(0, 0.04f, 0), 0.05f, 0.08f, Palette.HullDark, 0.24f, 20);
        g.Cyl(h + new Vector3(0, 0.12f, 0), 0.24f, 0.02f, Palette.Hull, 0.25f, 24);
        g.Ring(h + new Vector3(0, 0.14f, 0), 0.22f, 0.25f, Palette.Steel);
        g.Cyl(h + new Vector3(0, 0.125f, 0), 0.19f, 0.02f, Palette.HullDark, -1, 20);
        foreach (float a in new[] { 0f, 2.1f, 4.2f })
        {
            g.Rod(h + new Vector3(Mathf.Cos(a) * 0.22f, 0.14f, Mathf.Sin(a) * 0.22f), h + new Vector3(0, 0.34f, 0), 0.01f, Palette.Steel, 5);
        }

        g.Ball(h + new Vector3(0, 0.35f, 0), 0.03f, Palette.Glow(accent, 1.8f));
    }
}
