using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Plasma Fabricator: a horizontal glass containment capsule wound with coils, an emitter that drops into it, airlocks either end.</summary>
    private static ModelDef AssemblerMk3Model => new("assembler-mk3", 3, 3, 2.3f, AssemblerMk3Build, Frames: 16, Fps: 12, Glows: true, Reach: 1.4f, Puffs: [(new Vector3(2.42f, 1.6f, 0.56f), Emit.Vapor), (new Vector3(1.5f, 1.2f, 1.55f), Emit.Sparks)]);

    private const float AssemblerMk3Deck = 0.18f;

    /// <summary>The capsule's axis: x from <see cref="AssemblerMk3X0"/> to <see cref="AssemblerMk3X1"/> at this height and depth.</summary>
    private const float AssemblerMk3AxisY = 0.74f;

    private const float AssemblerMk3AxisZ = 1.55f;

    private const float AssemblerMk3X0 = 0.66f;

    private const float AssemblerMk3X1 = 2.34f;

    private const float AssemblerMk3R = 0.34f;

    /// <summary>Stellar hull: darker than the clean composite, still a little warm.</summary>
    private static Material AssemblerMk3Hull => Palette.Weathered(new Color(0.2f, 0.19f, 0.18f), 0.5f, 0.4f, rust: 0.03f, grime: 0.4f, streaks: 0.35f, wear: 0.75f, panel: 0.45f, wearColor: new Color(0.7f, 0.69f, 0.66f));

    /// <summary>Cooling-tower shell: a mid steel grey, streaked.</summary>
    private static Material AssemblerMk3Shell => Palette.Weathered(new Color(0.4f, 0.38f, 0.35f), 0.6f, 0.35f, rust: 0.08f, grime: 0.45f, streaks: 0.6f, wear: 0.6f, panel: 0.6f);

    private static Material AssemblerMk3Polished => Palette.Weathered(new Color(0.84f, 0.83f, 0.8f), 0.6f, 0.25f, rust: 0f, grime: 0.15f, streaks: 0.1f, wear: 0.6f);

    private static Material AssemblerMk3Porcelain => Palette.Weathered(new Color(0.86f, 0.84f, 0.8f), 0f, 0.3f, rust: 0f, grime: 0.35f, streaks: 0.3f, wear: 0.2f);

    private static Material AssemblerMk3Black => Palette.Paint(new Color(0.055f, 0.045f, 0.035f), 0, 1);

    private static Color AssemblerMk3White => new Color(0.96f, 0.9f, 1f);

    private static void AssemblerMk3Build(Kit k, Color accent)
    {
        int frame = Mathf.RoundToInt(k.Phase * 16) % 16;

        AssemblerMk3Ground(k);
        AssemblerMk3Capsule(k, accent);
        AssemblerMk3Emitter(k, accent);
        AssemblerMk3Input(k, accent, frame);
        AssemblerMk3Output(k, accent, frame);
        AssemblerMk3Tower(k);
        AssemblerMk3Capacitors(k, accent, frame);
        AssemblerMk3Console(k, accent, frame);
    }

    /// <summary>Shot cycle: two shots per loop; returns how far down the emitter is (0 up, 1 in the port).</summary>
    private static float AssemblerMk3Drop(Kit k)
    {
        float s = k.Phase * 2;
        float t = s - Mathf.Floor(s);
        float m = t < 0.25f ? t / 0.25f : (t < 0.7f ? 1 : 1 - ((t - 0.7f) / 0.3f));
        return m * m * (3 - (2 * m));
    }

    /// <summary>True while the emitter fires (bottom of each drop).</summary>
    private static bool AssemblerMk3Firing(Kit k)
    {
        float s = k.Phase * 2;
        float t = s - Mathf.Floor(s);
        return t > 0.28f && t < 0.66f;
    }

    /// <summary>A ring of bolt heads standing upright round the x axis (an end flange).</summary>
    private static void AssemblerMk3BoltsX(Kit k, float x, float r, int count, Material mat)
    {
        for (int i = 0; i < count; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / count;
            k.Ball(new Vector3(x, AssemblerMk3AxisY + (Mathf.Sin(a) * r), AssemblerMk3AxisZ + (Mathf.Cos(a) * r)), 0.022f, mat);
        }
    }

    /// <summary>Footings, two long I-beam skids, and the two saddles the capsule lies in.</summary>
    private static void AssemblerMk3Ground(Kit k)
    {
        // Scorched, oily stain under the capsule.
        k.Cyl(new Vector3(1.5f, 0, AssemblerMk3AxisZ), 0.7f, 0.005f, Palette.Paint(new Color(0.11f, 0.085f, 0.06f), 0.2f, 0.6f), -1, 24);

        foreach (float z in new[] { 1.0f, 2.12f })
        {
            foreach (float x in new[] { 0.3f, 1.5f, 2.7f })
            {
                k.Slab(x - 0.15f, z - 0.13f, 0.3f, 0.26f, 0.06f, Palette.Concrete);
                k.Cyl(new Vector3(x - 0.1f, 0.06f, z + 0.09f), 0.025f, 0.04f, Palette.Steel, -1, 6);
                k.Cyl(new Vector3(x + 0.1f, 0.06f, z + 0.09f), 0.025f, 0.04f, Palette.Steel, -1, 6);
            }

            k.Slab(0.14f, z - 0.09f, 2.72f, 0.18f, 0.03f, Palette.DarkIron, 0.06f);
            k.Slab(0.14f, z - 0.03f, 2.72f, 0.06f, 0.06f, Palette.DarkIron, 0.09f);
            k.Slab(0.14f, z - 0.09f, 2.72f, 0.18f, 0.03f, Palette.Steel, 0.15f);
            k.Rivets(new Vector3(0.2f, 0.185f, z + 0.065f), new Vector3(2.8f, 0.185f, z + 0.065f), 18, 0.013f, Palette.Steel);
        }

        // Saddles: braced dark blocks with a polished cradle rim the capsule rests in.
        foreach (float x in new[] { 0.95f, 2.05f })
        {
            k.Bevel(x - 0.13f, 0.98f, 0.26f, 1.16f, AssemblerMk3AxisY - AssemblerMk3R - AssemblerMk3Deck + 0.08f, 0.06f, AssemblerMk3Hull, AssemblerMk3Deck);
            k.Ring(new Vector3(x, AssemblerMk3AxisY, AssemblerMk3AxisZ), AssemblerMk3R - 0.01f, AssemblerMk3R + 0.07f, Palette.DarkIron, Roll(Mathf.Pi / 2));
            k.Rivets(new Vector3(x - 0.14f, 0.3f, 1.04f), new Vector3(x - 0.14f, 0.3f, 2.08f), 6, 0.013f, Palette.Steel);
            k.Rod(new Vector3(x, AssemblerMk3Deck, 0.98f), new Vector3(x, AssemblerMk3AxisY - 0.1f, 1.2f), 0.03f, Palette.Steel, 6);
            k.Rod(new Vector3(x, AssemblerMk3Deck, 2.12f), new Vector3(x, AssemblerMk3AxisY - 0.1f, 1.9f), 0.03f, Palette.Steel, 6);
        }

        // Hazard lip on the walk-up south side.
        k.Slab(0.75f, 2.22f, 1.5f, 0.05f, 0.03f, Palette.Hazard, AssemblerMk3Deck);
    }

    /// <summary>The containment capsule: glass tube, end flanges, coil packs, the work cradle and the plasma inside.</summary>
    private static void AssemblerMk3Capsule(Kit k, Color accent)
    {
        float y = AssemblerMk3AxisY, z = AssemblerMk3AxisZ, r = AssemblerMk3R;
        Basis ax = Roll(Mathf.Pi / 2);

        // Work cradle on a spine down the capsule floor, the part on it, and the plasma sheath round it.
        k.Rod(new Vector3(AssemblerMk3X0, y - r + 0.06f, z), new Vector3(AssemblerMk3X1, y - r + 0.06f, z), 0.04f, Palette.DarkIron, 8);
        k.Box(new Vector3(1.5f, y - r + 0.14f, z), new Vector3(0.28f, 0.1f, 0.22f), Palette.Steel);
        k.Box(new Vector3(1.5f, y - r + 0.21f, z), new Vector3(0.16f, 0.05f, 0.14f), Palette.Copper);

        float pulse = 0.5f + (0.5f * Mathf.Cos(k.Spin * 4));
        Vector3 core = new Vector3(1.5f, y - 0.05f, z);
        k.Ball(core, 0.07f + (0.02f * pulse), Palette.Glow(AssemblerMk3White, 4f));
        k.Ball(core, 0.15f, Palette.Glow(accent, 1.4f));

        // Sheath: two tilted rings turning round the axis, a third turn of symmetry each.
        Kit sheath = k.Group(core, new Basis(Vector3.Right, k.Spin));
        sheath.Ring(Vector3.Zero, 0.2f, 0.225f, Palette.Glow(accent, 2.6f), Yaw(0.6f) * ax);
        sheath.Ring(Vector3.Zero, 0.2f, 0.225f, Palette.Glow(accent, 2.6f), Yaw(-0.6f) * ax);
        k.Light(core + new Vector3(0, 0.1f, 0.2f), accent, 1.8f, 1.2f + (0.6f * pulse));

        // The glass.
        k.Rod(new Vector3(AssemblerMk3X0, y, z), new Vector3(AssemblerMk3X1, y, z), r, Palette.ClearGlass, 28);

        // Heavy polished end flanges with bolts.
        foreach (float x in new[] { AssemblerMk3X0, AssemblerMk3X1 })
        {
            k.Rod(new Vector3(x - 0.05f, y, z), new Vector3(x + 0.05f, y, z), r + 0.06f, AssemblerMk3Hull, 28);
            k.Ring(new Vector3(x, y, z), r - 0.02f, r + 0.07f, AssemblerMk3Polished, ax);
            AssemblerMk3BoltsX(k, x + (x < 1.5f ? 0.06f : -0.06f), r + 0.03f, 12, Palette.Steel);
        }

        // Coil packs: copper windings between dark clamp bands.
        foreach (float cx in new[] { 1.08f, 1.92f })
        {
            k.Ring(new Vector3(cx - 0.16f, y, z), r - 0.01f, r + 0.07f, AssemblerMk3Hull, ax);
            k.Ring(new Vector3(cx + 0.16f, y, z), r - 0.01f, r + 0.07f, AssemblerMk3Hull, ax);
            for (int i = 0; i < 8; i++)
            {
                k.Ring(new Vector3(cx - 0.12f + (i * 0.034f), y, z), r, r + 0.05f, Palette.Copper, ax);
            }

            AssemblerMk3BoltsX(k, cx - 0.185f, r + 0.04f, 8, Palette.Steel);
            AssemblerMk3BoltsX(k, cx + 0.185f, r + 0.04f, 8, Palette.Steel);
        }

        // The emitter port on top of the capsule.
        k.Cyl(new Vector3(1.5f, y + r - 0.04f, z), 0.13f, 0.08f, AssemblerMk3Hull, -1, 20);
        k.Ring(new Vector3(1.5f, y + r + 0.04f, z), 0.08f, 0.14f, AssemblerMk3Polished);
        k.BoltCircle(new Vector3(1.5f, y + r + 0.05f, z), 0.11f, 8, Palette.Steel);
    }

    /// <summary>The emitter: a braced column at the north, a cantilever over the capsule, and the head that drops into the port.</summary>
    private static void AssemblerMk3Emitter(Kit k, Color accent)
    {
        const float cx = 1.5f, cz = 0.6f, top = 1.95f;
        float y0 = AssemblerMk3Deck;

        // Base plate with anchor bolts, then the chamfered column.
        k.Bevel(cx - 0.3f, cz - 0.26f, 0.6f, 0.52f, 0.06f, 0.08f, Palette.DarkIron, y0);
        foreach ((float dx, float dz) in new[] { (-0.24f, -0.2f), (0.24f, -0.2f), (-0.24f, 0.2f), (0.24f, 0.2f) })
        {
            k.Cyl(new Vector3(cx + dx, y0 + 0.06f, cz + dz), 0.03f, 0.03f, Palette.Steel, -1, 6);
        }

        k.Bevel(cx - 0.18f, cz - 0.16f, 0.36f, 0.32f, top - y0 - 0.06f, 0.07f, AssemblerMk3Hull, y0 + 0.06f);
        k.Rivets(new Vector3(cx - 0.12f, y0 + 0.2f, cz + 0.165f), new Vector3(cx - 0.12f, top - 0.1f, cz + 0.165f), 8, 0.013f, Palette.Steel);
        k.Rivets(new Vector3(cx + 0.12f, y0 + 0.2f, cz + 0.165f), new Vector3(cx + 0.12f, top - 0.1f, cz + 0.165f), 8, 0.013f, Palette.Steel);
        k.Vent(new Vector3(cx, 0.55f, cz + 0.17f), 0.18f, 0.2f, Vector3.Back, Palette.Steel);

        // Twin cantilever girders south over the capsule, open between so the head shows, with braces and tie plates.
        float bz1 = AssemblerMk3AxisZ + 0.24f;
        foreach (float gx in new[] { cx - 0.2f, cx + 0.2f })
        {
            k.Slab(gx - 0.045f, cz - 0.16f, 0.09f, bz1 - cz + 0.16f, 0.14f, AssemblerMk3Hull, top);
            k.Slab(gx - 0.06f, cz - 0.17f, 0.12f, bz1 - cz + 0.18f, 0.025f, AssemblerMk3Polished, top + 0.14f);
            k.Rivets(new Vector3(gx, top + 0.17f, cz + 0.05f), new Vector3(gx, top + 0.17f, bz1 - 0.04f), 8, 0.013f, Palette.DarkIron);
            k.Rod(new Vector3(gx, 1.0f, cz + 0.16f), new Vector3(gx, top, cz + 0.66f), 0.035f, Palette.Steel, 8);
        }

        k.Slab(cx - 0.25f, bz1 - 0.08f, 0.5f, 0.08f, 0.1f, Palette.DarkIron, top + 0.02f);
        k.Slab(cx - 0.25f, cz + 0.2f, 0.5f, 0.08f, 0.1f, Palette.DarkIron, top + 0.02f);

        // Crosshead riding the girders, which the head hangs from.
        k.Box(new Vector3(cx, top + 0.1f, AssemblerMk3AxisZ), new Vector3(0.52f, 0.06f, 0.16f), Palette.DarkIron);
        k.Box(new Vector3(cx, top + 0.14f, AssemblerMk3AxisZ), new Vector3(0.18f, 0.04f, 0.12f), Palette.Copper);

        // Warning lamp at the tip.
        k.Ball(new Vector3(cx, top + 0.15f, bz1 - 0.04f), 0.03f, Palette.Glow(accent, 3f));

        // The head: a carriage, a coil-wound body and a nozzle, lowered into the port.
        float drop = AssemblerMk3Drop(k);
        float hy = AssemblerMk3AxisY + AssemblerMk3R + 0.1f + ((1 - drop) * 0.4f);
        Vector3 h = new Vector3(cx, hy, AssemblerMk3AxisZ);
        k.Rod(h + new Vector3(0, 0.5f, 0), new Vector3(cx, top, AssemblerMk3AxisZ), 0.035f, AssemblerMk3Polished, 10);
        k.Cyl(h + new Vector3(0, 0.12f, 0), 0.1f, 0.38f, AssemblerMk3Shell, 0.085f, 16);
        k.Ring(h + new Vector3(0, 0.12f, 0), 0.07f, 0.11f, Palette.Glow(accent, 2.4f));
        for (int i = 0; i < 4; i++)
        {
            k.Ring(h + new Vector3(0, 0.2f + (i * 0.05f), 0), 0.085f, 0.125f, Palette.Copper);
        }

        k.Ring(h + new Vector3(0, 0.5f, 0), 0.06f, 0.11f, AssemblerMk3Polished);
        k.Cyl(h, 0.03f, 0.12f, Palette.Steel, 0.08f, 12);
        k.Cable(h + new Vector3(0.09f, 0.4f, 0), new Vector3(cx + 0.12f, top + 0.05f, AssemblerMk3AxisZ - 0.25f), 0.12f, Palette.Rubber);

        if (AssemblerMk3Firing(k))
        {
            Vector3 core = new Vector3(cx, AssemblerMk3AxisY - 0.05f, AssemblerMk3AxisZ);
            k.Rod(core, h, 0.022f, Palette.Glow(AssemblerMk3White, 4f), 8);
            k.Rod(core, h, 0.045f, Palette.Glow(accent, 1.8f), 10);
            k.Light(h + new Vector3(0, 0.05f, 0.15f), accent.Lightened(0.4f), 1.3f, 1.4f);
        }
    }

    /// <summary>The west airlock under a feed hopper of blanks.</summary>
    private static void AssemblerMk3Input(Kit k, Color accent, int frame)
    {
        const float x = 0.14f, z = 1.22f, w = 0.48f, d = 0.66f, h = 1.0f;
        float y0 = AssemblerMk3Deck;
        k.Bevel(x, z, w, d, h - y0, 0.08f, AssemblerMk3Hull, y0);
        k.Slab(x - 0.02f, z - 0.02f, w + 0.04f, d + 0.04f, 0.04f, Palette.DarkIron, h);

        // South face: a sliding hatch in a polished frame, its rivets and a lamp.
        float fz = z + d + 0.01f;
        k.Box(new Vector3(x + (w / 2), 0.55f, fz), new Vector3(0.34f, 0.5f, 0.02f), Palette.DarkIron);
        k.Box(new Vector3(x + (w / 2), 0.55f, fz + 0.015f), new Vector3(0.28f, 0.42f, 0.02f), AssemblerMk3Hull);
        k.Box(new Vector3(x + (w / 2), 0.8f, fz + 0.02f), new Vector3(0.36f, 0.03f, 0.03f), AssemblerMk3Polished);
        k.Box(new Vector3(x + (w / 2), 0.3f, fz + 0.02f), new Vector3(0.36f, 0.03f, 0.03f), AssemblerMk3Polished);
        k.Rivets(new Vector3(x + 0.06f, 0.92f, fz), new Vector3(x + w - 0.06f, 0.92f, fz), 4, 0.013f, Palette.Steel);
        bool cyc = frame % 8 < 4;
        k.Ball(new Vector3(x + w - 0.07f, 0.88f, fz + 0.02f), 0.025f, cyc ? Palette.Glow(accent, 3f) : Palette.Paint(accent.Darkened(0.6f), 0.1f, 0.3f));

        // Collar into the capsule.
        k.Rod(new Vector3(x + w, AssemblerMk3AxisY, AssemblerMk3AxisZ), new Vector3(AssemblerMk3X0 - 0.05f, AssemblerMk3AxisY, AssemblerMk3AxisZ), 0.2f, Palette.DarkIron, 16);

        // Hopper on the roof: a frustum of plates under a pale lid, fed from the west.
        Vector3 hp = new Vector3(x + (w / 2), h + 0.04f, z + (d / 2));
        k.Cyl(hp, 0.1f, 0.12f, Palette.DarkIron, -1, 12);
        k.Cyl(hp + new Vector3(0, 0.12f, 0), 0.12f, 0.3f, AssemblerMk3Hull, 0.22f, 8);
        k.Ring(hp + new Vector3(0, 0.42f, 0), 0.2f, 0.25f, AssemblerMk3Polished);
        for (int i = 0; i < 3; i++)
        {
            k.Box(hp + new Vector3(-0.05f + (i * 0.05f), 0.4f + (i * 0.012f), -0.02f + (i * 0.03f)), new Vector3(0.14f, 0.02f, 0.1f), i == 1 ? Palette.Copper : Palette.Iron, Yaw(i * 0.5f));
        }

        k.Rivets(hp + new Vector3(-0.17f, 0.3f, 0.08f), hp + new Vector3(-0.17f, 0.3f, -0.08f), 3, 0.013f, Palette.Steel);
    }

    /// <summary>The east airlock, a chute south off it and the tote finished parts drop into.</summary>
    private static void AssemblerMk3Output(Kit k, Color accent, int frame)
    {
        const float x = 2.4f, z = 1.26f, w = 0.44f, d = 0.58f, h = 0.98f;
        float y0 = AssemblerMk3Deck;
        k.Bevel(x, z, w, d, h - y0, 0.08f, AssemblerMk3Hull, y0);
        k.Slab(x - 0.02f, z - 0.02f, w + 0.04f, d + 0.04f, 0.04f, Palette.DarkIron, h);
        k.Vent(new Vector3(x + (w / 2), h + 0.045f, z + (d / 2)), 0.26f, 0.3f, Vector3.Up, Palette.Steel);
        k.Rivets(new Vector3(x + 0.05f, h + 0.045f, z + d - 0.01f), new Vector3(x + w - 0.05f, h + 0.045f, z + d - 0.01f), 4, 0.013f, Palette.Steel);
        k.Rod(new Vector3(AssemblerMk3X1 + 0.05f, AssemblerMk3AxisY, AssemblerMk3AxisZ), new Vector3(x, AssemblerMk3AxisY, AssemblerMk3AxisZ), 0.2f, Palette.DarkIron, 16);

        // The chute: polished trough out of the south face down to the tote.
        Vector3 a = new Vector3(x + 0.22f, 0.55f, z + d), b = new Vector3(x + 0.18f, 0.4f, 2.34f);
        Vector3 mid = (a + b) / 2;
        Basis turn = Basis.LookingAt((b - a).Normalized(), Vector3.Up);
        float len = a.DistanceTo(b);
        k.Box(mid, new Vector3(0.2f, 0.025f, len), AssemblerMk3Polished, turn);
        k.Box(mid + (turn * new Vector3(0.1f, 0.04f, 0)), new Vector3(0.025f, 0.08f, len), AssemblerMk3Hull, turn);
        k.Box(mid + (turn * new Vector3(-0.1f, 0.04f, 0)), new Vector3(0.025f, 0.08f, len), AssemblerMk3Hull, turn);

        // A finished part sliding down the chute after each shot.
        float s = k.Phase * 2;
        float t = s - Mathf.Floor(s);
        if (t > 0.7f)
        {
            Vector3 p = a.Lerp(b, (t - 0.7f) / 0.3f) + new Vector3(0, 0.04f, 0);
            k.Box(p, new Vector3(0.1f, 0.04f, 0.1f), Palette.Copper, turn);
        }

        // The tote.
        const float tx = 2.22f, tz = 2.3f, tw = 0.62f, td = 0.5f, th = 0.28f;
        k.Slab(tx, tz, tw, td, 0.03f, Palette.DarkIron, 0.0f);
        k.Bevel(tx + 0.02f, tz + 0.02f, tw - 0.04f, td - 0.04f, th, 0.05f, AssemblerMk3Hull, 0.03f);
        k.Slab(tx + 0.06f, tz + 0.06f, tw - 0.12f, td - 0.12f, 0.01f, AssemblerMk3Black, 0.03f + th);
        k.Box(new Vector3(tx + 0.2f, th + 0.035f, tz + 0.22f), new Vector3(0.12f, 0.04f, 0.12f), Palette.Copper, Yaw(0.4f));
        k.Box(new Vector3(tx + 0.4f, th + 0.035f, tz + 0.3f), new Vector3(0.12f, 0.03f, 0.09f), AssemblerMk3Polished, Yaw(-0.3f));
        k.Rivets(new Vector3(tx + 0.06f, 0.12f, tz + td - 0.005f), new Vector3(tx + tw - 0.06f, 0.12f, tz + td - 0.005f), 5, 0.013f, Palette.Steel);
        bool ready = frame % 8 == 7 || frame % 8 == 0;
        k.Ball(new Vector3(tx + tw - 0.07f, th + 0.06f, tz + td - 0.07f), 0.03f, ready ? Palette.Glow(accent, 3f) : Palette.Paint(accent.Darkened(0.6f), 0.1f, 0.3f));
    }

    /// <summary>The cooling tower at the north-east, with its fan and coolant lines to the coil packs.</summary>
    private static void AssemblerMk3Tower(Kit k)
    {
        Vector3 b = new Vector3(2.42f, AssemblerMk3Deck, 0.56f);
        k.Cyl(b, 0.36f, 0.06f, Palette.DarkIron, -1, 20);
        k.BoltCircle(b + new Vector3(0, 0.06f, 0), 0.32f, 12, Palette.Steel);

        // Three braced legs, then the waisted shell.
        for (int i = 0; i < 3; i++)
        {
            float a = (i * Mathf.Tau / 3) + 0.4f;
            Vector3 o = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            k.Rod(b + (o * 0.3f) + new Vector3(0, 0.06f, 0), b + (o * 0.24f) + new Vector3(0, 0.36f, 0), 0.03f, Palette.Steel, 6);
        }

        k.Cyl(b + new Vector3(0, 0.3f, 0), 0.3f, 0.6f, AssemblerMk3Shell, 0.21f, 24);
        k.Cyl(b + new Vector3(0, 0.9f, 0), 0.21f, 0.42f, AssemblerMk3Shell, 0.26f, 24);
        k.Ring(b + new Vector3(0, 0.3f, 0), 0.28f, 0.33f, Palette.DarkIron);
        k.Ring(b + new Vector3(0, 0.9f, 0), 0.19f, 0.24f, AssemblerMk3Polished);
        k.Ring(b + new Vector3(0, 1.32f, 0), 0.23f, 0.29f, AssemblerMk3Polished);
        k.Cyl(b + new Vector3(0, 1.2f, 0), 0.22f, 0.02f, AssemblerMk3Black, -1, 20);

        Kit fan = k.Group(b + new Vector3(0, 1.26f, 0), Yaw(-k.Spin));
        for (int i = 0; i < 4; i++)
        {
            fan.Box(Vector3.Zero, new Vector3(0.4f, 0.012f, 0.06f), Palette.Steel, Yaw(i * Mathf.Tau / 4) * Pitch(0.4f));
        }

        fan.Cyl(new Vector3(0, -0.02f, 0), 0.05f, 0.04f, Palette.DarkIron, -1, 10);
        k.Rod(b + new Vector3(-0.24f, 1.3f, 0), b + new Vector3(0.24f, 1.3f, 0), 0.012f, Palette.DarkIron, 4);
        k.Rivets(b + new Vector3(-0.2f, 0.6f, 0.21f), b + new Vector3(0.2f, 0.6f, 0.21f), 5, 0.013f, Palette.Steel);

        // Coolant lines down to the east coil pack.
        k.Pipe(0.035f, Palette.Copper, b + new Vector3(-0.18f, 0.45f, 0.18f), new Vector3(2.24f, 0.63f, 0.95f), new Vector3(1.92f, 0.63f, 0.95f), new Vector3(1.92f, AssemblerMk3AxisY - 0.05f, AssemblerMk3AxisZ - AssemblerMk3R - 0.06f));
        k.Pipe(0.03f, AssemblerMk3Polished, b + new Vector3(0.05f, 0.3f, 0.3f), new Vector3(2.47f, 0.3f, 1.12f));
        k.Valve(new Vector3(2.1f, 0.63f, 0.95f), Palette.Steel);
    }

    /// <summary>The capacitor bank at the north-west: porcelain insulator stacks on a cabinet, bussed to the column.</summary>
    private static void AssemblerMk3Capacitors(Kit k, Color accent, int frame)
    {
        const float x = 0.14f, z = 0.2f, w = 0.96f, d = 0.6f, h = 0.6f;
        float y0 = AssemblerMk3Deck;
        k.Bevel(x, z, w, d, h - y0, 0.07f, AssemblerMk3Hull, y0);
        k.Slab(x - 0.02f, z - 0.02f, w + 0.04f, d + 0.04f, 0.035f, Palette.DarkIron, h);
        k.Vent(new Vector3(x + 0.3f, 0.38f, z + d + 0.01f), 0.4f, 0.2f, Vector3.Back, Palette.Steel);
        k.Rivets(new Vector3(x + 0.05f, h - 0.05f, z + d + 0.005f), new Vector3(x + w - 0.05f, h - 0.05f, z + d + 0.005f), 7, 0.013f, Palette.Steel);
        k.Gauge(new Vector3(x + 0.75f, 0.4f, z + d + 0.01f));

        // Three insulator stacks: porcelain discs, copper caps, a charge lamp each.
        for (int i = 0; i < 3; i++)
        {
            Vector3 p = new Vector3(x + 0.18f + (i * 0.3f), h + 0.035f, z + 0.3f);
            k.Cyl(p, 0.08f, 0.05f, Palette.DarkIron, -1, 12);
            int discs = i == 1 ? 6 : 5;
            for (int j = 0; j < discs; j++)
            {
                k.Cyl(p + new Vector3(0, 0.06f + (j * 0.07f), 0), 0.085f, 0.03f, AssemblerMk3Porcelain, 0.05f, 14);
                k.Cyl(p + new Vector3(0, 0.09f + (j * 0.07f), 0), 0.045f, 0.04f, AssemblerMk3Porcelain, -1, 10);
            }

            float ty = 0.06f + (discs * 0.07f);
            k.Cyl(p + new Vector3(0, ty, 0), 0.06f, 0.06f, Palette.Copper, 0.04f, 12);
            k.Ball(p + new Vector3(0, ty + 0.08f, 0), 0.035f, ((frame + (i * 3)) % 8) < 5 ? Palette.Glow(accent, 2.8f) : Palette.Paint(accent.Darkened(0.6f), 0.1f, 0.3f));
            if (i < 2)
            {
                k.Rod(p + new Vector3(0, ty + 0.03f, 0), p + new Vector3(0.3f, ty + 0.03f + (i == 0 ? 0.07f : -0.07f), 0), 0.015f, Palette.Copper, 6);
            }
        }

        // Bus bar from the bank into the emitter column.
        k.Pipe(0.03f, Palette.Copper, new Vector3(x + w - 0.02f, 0.9f, z + 0.3f), new Vector3(1.32f, 0.9f, z + 0.3f), new Vector3(1.32f, 0.9f, 0.55f));
        k.Cyl(new Vector3(1.24f, h, z + 0.3f), 0.04f, 0.3f, AssemblerMk3Porcelain, -1, 10);
    }

    /// <summary>The control console at the south-west, facing the camera, with the plasma readout.</summary>
    private static void AssemblerMk3Console(Kit k, Color accent, int frame)
    {
        const float x = 0.2f, z = 2.3f;
        k.Slab(x, z, 0.5f, 0.32f, 0.04f, Palette.DarkIron, 0);
        k.Bevel(x + 0.04f, z + 0.04f, 0.42f, 0.24f, 0.42f, 0.05f, AssemblerMk3Hull, 0.04f);
        Vector3 top = new Vector3(x + 0.25f, 0.5f, z + 0.16f);
        k.Box(top, new Vector3(0.44f, 0.04f, 0.3f), Palette.DarkIron, Pitch(-0.45f));
        k.Box(top + new Vector3(0, 0.025f, 0), new Vector3(0.34f, 0.02f, 0.2f), AssemblerMk3Black, Pitch(-0.45f));
        k.Box(top + new Vector3(-0.05f, 0.035f, 0), new Vector3(0.2f, 0.02f, 0.15f), Palette.Glow(accent.Darkened(0.5f), 1f), Pitch(-0.45f));
        for (int b = 0; b < 3; b++)
        {
            float bh = 0.03f + (0.08f * ((frame + (b * 5)) % 8) / 7f);
            k.Box(top + new Vector3(-0.11f + (b * 0.06f), 0.05f, 0.05f - (bh / 2)), new Vector3(0.03f, 0.015f, bh), Palette.Glow(accent, 2.6f), Pitch(-0.45f));
        }

        k.Ball(top + new Vector3(0.12f, 0.05f, 0.02f), 0.025f, (frame % 5) < 2 ? Palette.Glow(new Color(1f, 0.6f, 0.2f), 3f) : Palette.Paint(new Color(0.3f, 0.16f, 0.07f), 0.1f, 0.4f));
        k.Cyl(top + new Vector3(0.12f, 0.03f, -0.07f), 0.025f, 0.03f, AssemblerMk3Polished, -1, 8);
        k.Light(top + new Vector3(0, 0.2f, 0.15f), accent, 0.7f, 0.35f);
        k.Cable(new Vector3(x + 0.25f, 0.06f, z + 0.04f), new Vector3(0.5f, AssemblerMk3Deck, 2.12f), 0.02f, Palette.Rubber);
    }
}
