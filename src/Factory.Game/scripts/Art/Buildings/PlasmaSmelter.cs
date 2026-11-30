using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Plasma Smelter: a tilting crucible on trunnion stands under a cantilevered plasma torch, pouring down a launder into a chain of ingot moulds on the north.</summary>
    private static ModelDef PlasmaSmelterModel => new("plasma-smelter", 2, 2, 1.85f, PlasmaSmelterBuild, Frames: 16, Fps: 12, Glows: true, Reach: 1.4f, Puffs: [(new Vector3(0.8f, 0.92f, 1.03f), Emit.Sparks), (new Vector3(0.42f, 0.32f, 0.34f), Emit.Steam)]);

    /// <summary>The crucible's trunnion axis (north-south) runs through this point.</summary>
    private static readonly Vector3 _plasmaSmelterPivot = new Vector3(0.86f, 0.66f, 1.0f);

    /// <summary>The crucible's mouth (top rim) radius and its height above the trunnions.</summary>
    private const float PlasmaSmelterMouthR = 0.3f, PlasmaSmelterRimY = 0.2f;

    /// <summary>Where the launder pours into the mould chain (x).</summary>
    private const float PlasmaSmelterPourX = 0.42f;

    /// <summary>Where the mould chain's top runs.</summary>
    private const float PlasmaSmelterMouldY = 0.24f;

    /// <summary>Centre line (z) of the mould chain along the north face.</summary>
    private const float PlasmaSmelterMouldZ = 0.3f;

    /// <summary>Spacing of the moulds on the chain; the chain moves one pitch west per loop.</summary>
    private const float PlasmaSmelterPitch = 0.2f;

    /// <summary>Stellar dark hull: deep warm grey composite, worn pale at the edges.</summary>
    private static Material PlasmaSmelterHull => Palette.Weathered(new Color(0.2f, 0.185f, 0.17f), 0.5f, 0.4f, rust: 0.04f, grime: 0.45f, streaks: 0.35f, wear: 0.75f, panel: 0.5f, wearColor: new Color(0.7f, 0.68f, 0.64f));

    /// <summary>Polished steel for collars, rails, trunnion caps and cold ingots.</summary>
    private static Material PlasmaSmelterPolished => Palette.Weathered(new Color(0.84f, 0.82f, 0.78f), 0.6f, 0.25f, rust: 0f, grime: 0.15f, streaks: 0.1f, wear: 0.6f);

    /// <summary>The crucible's refractory shell: a scorched pale ceramic, sooty and streaked.</summary>
    private static Material PlasmaSmelterCeramic => Palette.Weathered(new Color(0.38f, 0.35f, 0.31f), 0f, 0.8f, rust: 0.15f, grime: 0.75f, streaks: 0.7f, wear: 0.35f, panel: 0.3f, wearColor: new Color(0.78f, 0.75f, 0.7f), rustColor: new Color(0.16f, 0.12f, 0.1f));

    /// <summary>Flat black for holes and screens.</summary>
    private static Material PlasmaSmelterBlack => Palette.Paint(new Color(0.04f, 0.035f, 0.035f), 0, 1);

    /// <summary>The plasma: a deep blue-violet, so it stays violet over the orange melt instead of going pink.</summary>
    private static Color PlasmaSmelterViolet => new Color(0.42f, 0.18f, 1f);

    /// <summary>The plasma's hottest core: a paler violet, still clearly blue of magenta.</summary>
    private static Color PlasmaSmelterCore => new Color(0.6f, 0.42f, 1f);

    /// <summary>Molten metal colour.</summary>
    private static Color PlasmaSmelterMolten => new Color(1f, 0.52f, 0.16f);

    /// <summary>The crucible's tilt toward the west this frame: it rocks forward and back once a loop.</summary>
    private static float PlasmaSmelterTilt(Kit k) => 0.44f + (0.08f * Mathf.Sin(k.Spin));

    /// <summary>How hard the torch is driven this frame (quantised), pulsing three times a loop.</summary>
    private static float PlasmaSmelterPulse(Kit k, float offset = 0) => Mathf.Snapped(0.5f + (0.5f * Mathf.Cos((k.Spin * 3) + offset)), 0.25f);

    private static void PlasmaSmelterBuild(Kit k, Color accent)
    {
        PlasmaSmelterStands(k);
        PlasmaSmelterCrucible(k);
        PlasmaSmelterMoulds(k);
        PlasmaSmelterColumn(k, accent);
        PlasmaSmelterHopper(k);
        PlasmaSmelterPower(k, accent);
        PlasmaSmelterCabinet(k, accent);
    }

    /// <summary>Two A-frame trunnion stands (north and south of the crucible) on concrete footings, the tilt motor on the south one.</summary>
    private static void PlasmaSmelterStands(Kit k)
    {
        Vector3 p = _plasmaSmelterPivot;
        foreach (float z in new[] { p.Z - 0.36f, p.Z + 0.36f })
        {
            k.Slab(p.X - 0.34f, z - 0.08f, 0.68f, 0.16f, 0.05f, Palette.Concrete);
            k.Box(new Vector3(p.X, 0.07f, z), new Vector3(0.62f, 0.04f, 0.11f), Palette.DarkIron);
            foreach (float s in new[] { -1f, 1f })
            {
                Vector3 foot = new Vector3(p.X + (s * 0.27f), 0.08f, z);
                k.Rod(foot, new Vector3(p.X + (s * 0.05f), p.Y - 0.04f, z), 0.04f, PlasmaSmelterHull, 8);
                k.Cyl(new Vector3(foot.X + (s * 0.02f), 0.05f, z - 0.04f), 0.022f, 0.03f, Palette.Steel, -1, 6);
                k.Cyl(new Vector3(foot.X + (s * 0.02f), 0.05f, z + 0.04f), 0.022f, 0.03f, Palette.Steel, -1, 6);
            }

            // Cross tie and the bearing block.
            k.Box(new Vector3(p.X, 0.32f, z), new Vector3(0.36f, 0.04f, 0.05f), PlasmaSmelterHull);
            k.Box(new Vector3(p.X, p.Y - 0.02f, z), new Vector3(0.16f, 0.12f, 0.12f), Palette.DarkIron);
            k.Box(new Vector3(p.X, p.Y + 0.05f, z), new Vector3(0.17f, 0.025f, 0.13f), PlasmaSmelterPolished);
            k.Rivets(new Vector3(p.X - 0.06f, p.Y + 0.07f, z + 0.04f), new Vector3(p.X + 0.06f, p.Y + 0.07f, z + 0.04f), 2, 0.022f, Palette.Steel);
            k.Rivets(new Vector3(p.X - 0.06f, p.Y - 0.02f, z + 0.065f), new Vector3(p.X + 0.06f, p.Y - 0.02f, z + 0.065f), 3, 0.022f, Palette.Steel);
        }

        // Tilt motor under the south trunnion, its pinion meshing with the crucible's sector gear.
        float mz = p.Z + 0.48f;
        k.Box(new Vector3(p.X + 0.14f, p.Y - 0.3f, mz), new Vector3(0.18f, 0.13f, 0.11f), PlasmaSmelterHull);
        k.Rod(new Vector3(p.X + 0.05f, p.Y - 0.3f, mz), new Vector3(p.X + 0.24f, p.Y - 0.3f, mz), 0.05f, Palette.DarkIron, 12);
        k.Box(new Vector3(p.X + 0.14f, p.Y - 0.3f, mz + 0.06f), new Vector3(0.1f, 0.04f, 0.012f), Palette.Hazard);
        k.Box(new Vector3(p.X + 0.14f, (p.Y - 0.37f) / 2, mz), new Vector3(0.05f, p.Y - 0.37f, 0.05f), PlasmaSmelterHull);
        Kit pinion = k.Group(new Vector3(p.X + 0.05f, p.Y - 0.22f, mz), Pitch(Mathf.Pi / 2) * new Basis(Vector3.Up, k.Spin * 2));
        pinion.Cyl(new Vector3(0, -0.02f, 0), 0.05f, 0.04f, Palette.Steel, -1, 8);
    }

    /// <summary>The crucible on its trunnions, tipped west to pour into the launder; a ring of molten metal round a violet hot spot where the torch strikes.</summary>
    private static void PlasmaSmelterCrucible(Kit k)
    {
        Vector3 p = _plasmaSmelterPivot;
        float tilt = PlasmaSmelterTilt(k);
        Basis tb = Roll(tilt);
        Kit c = k.Group(p, tb);
        const float r = PlasmaSmelterMouthR, top = PlasmaSmelterRimY;

        // Shell: a tapered pot of scorched ceramic in a steel cage, a polished lip ring and a pour spout to the west.
        c.Cyl(new Vector3(0, -0.3f, 0), r * 0.62f, 0.06f, Palette.DarkIron, r * 0.72f, 20);
        c.Cyl(new Vector3(0, -0.25f, 0), r * 0.76f, top + 0.23f, PlasmaSmelterCeramic, r * 0.98f, 24);
        foreach (float y in new[] { -0.17f, 0.02f })
        {
            float rr = r * (0.8f + ((y + 0.25f) / 0.45f * 0.18f));
            c.Ring(new Vector3(0, y, 0), rr - 0.005f, rr + 0.03f, Palette.DarkIron);
        }

        for (int i = 0; i < 8; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 8;
            Vector3 lo = new Vector3(Mathf.Cos(a) * r * 0.78f, -0.24f, Mathf.Sin(a) * r * 0.78f);
            Vector3 hi = new Vector3(Mathf.Cos(a) * r * 0.99f, top - 0.03f, Mathf.Sin(a) * r * 0.99f);
            c.Rod(lo, hi, 0.018f, Palette.DarkIron, 6);
        }

        c.Ring(new Vector3(0, top, 0), r - 0.035f, r + 0.02f, Palette.Steel);
        c.Box(new Vector3(-r - 0.04f, top - 0.02f, 0), new Vector3(0.14f, 0.05f, 0.12f), PlasmaSmelterCeramic);
        c.Box(new Vector3(-r - 0.05f, top - 0.005f, 0), new Vector3(0.13f, 0.02f, 0.05f), Palette.Glow(PlasmaSmelterMolten, 2.4f));

        // Trunnion stubs out to the bearings, with a polished end cap; the sector gear on the south stub.
        c.Rod(new Vector3(0, 0, -0.38f), new Vector3(0, 0, 0.38f), 0.045f, Palette.DarkIron, 12);
        foreach (float s in new[] { -1f, 1f })
        {
            c.Rod(new Vector3(0, 0, s * 0.25f), new Vector3(0, 0, s * 0.29f), 0.085f, PlasmaSmelterHull, 12);
            c.Rod(new Vector3(0, 0, s * 0.42f), new Vector3(0, 0, s * 0.45f), 0.06f, PlasmaSmelterPolished, 12);
        }

        const float gz = 0.47f;
        c.Ring(new Vector3(0, 0, gz), 0.13f, 0.17f, Palette.Steel, Pitch(Mathf.Pi / 2));
        for (int i = 0; i < 10; i++)
        {
            float a = Mathf.Pi + (i * Mathf.Pi / 9);
            c.Box(new Vector3(Mathf.Cos(a) * 0.18f, Mathf.Sin(a) * 0.18f, gz), new Vector3(0.03f, 0.04f, 0.03f), Palette.Steel, Roll(a));
        }

        for (int i = 0; i < 4; i++)
        {
            float a = (i * Mathf.Tau / 4) + 0.4f;
            c.Rod(new Vector3(0, 0, gz), new Vector3(Mathf.Cos(a) * 0.14f, Mathf.Sin(a) * 0.14f, gz), 0.016f, Palette.Steel, 6);
        }

        // The melt: molten metal brimming at the rim, hotter toward the middle, and the violet spot where the plasma strikes.
        c.Cyl(new Vector3(0, top - 0.02f, 0), r - 0.03f, 0.02f, Palette.Glow(new Color(0.9f, 0.3f, 0.08f), 0.9f), -1, 24);
        c.Cyl(new Vector3(0, top - 0.012f, 0), r * 0.62f, 0.02f, Palette.Glow(new Color(1f, 0.45f, 0.12f), 1f), -1, 20);
        float pulse = PlasmaSmelterPulse(k);
        c.Cyl(new Vector3(0.03f, top - 0.005f, 0.02f), r * (0.36f + (0.06f * pulse)), 0.02f, Palette.Glow(PlasmaSmelterViolet, 2f), -1, 16);
        c.Cyl(new Vector3(0.03f, top, 0.02f), r * 0.16f, 0.02f, Palette.Glow(PlasmaSmelterCore, 2.2f), -1, 12);

        // The pour: a stream from the spout's lip into the launder head, swelling as the crucible tips.
        Color stream = new Color(1f, 0.7f, 0.28f);
        Vector3 lip = p + (tb * new Vector3(-r - 0.11f, top, 0));
        Vector3 head = new Vector3(PlasmaSmelterPourX - 0.03f, 0.5f, p.Z - 0.02f);
        float w = 0.018f + (0.012f * (Mathf.Sin(k.Spin) + 1) / 2);
        k.Rod(lip, head + new Vector3(0, 0.03f, 0), w, Palette.Glow(stream, 3.2f), 8);
        k.Ball(lip, w * 1.2f, Palette.Glow(stream, 3.2f));

        // The launder: a refractory-lined trough sloping north from under the spout to the mould chain, metal running in it.
        Vector3 end = new Vector3(PlasmaSmelterPourX, PlasmaSmelterMouldY + 0.12f, PlasmaSmelterMouldZ + 0.1f);
        Basis along = Basis.LookingAt(end - head, Vector3.Up);
        Vector3 mid = (head + end) / 2;
        float len = head.DistanceTo(end);
        k.Box(mid, new Vector3(0.13f, 0.04f, len + 0.08f), Palette.DarkIron, along);
        k.Box(mid + (along * new Vector3(0.06f, 0.035f, 0)), new Vector3(0.025f, 0.07f, len + 0.08f), PlasmaSmelterCeramic, along);
        k.Box(mid + (along * new Vector3(-0.06f, 0.035f, 0)), new Vector3(0.025f, 0.07f, len + 0.08f), PlasmaSmelterCeramic, along);
        k.Box(mid + (along * new Vector3(0, 0.025f, 0)), new Vector3(0.06f, 0.02f, len), Palette.Glow(PlasmaSmelterMolten, 2.4f), along);
        k.Rivets(head + new Vector3(0.075f, 0.03f, 0.02f), end + new Vector3(0.075f, 0.04f, 0.04f), 5, 0.022f, Palette.Steel);
        k.Rod(new Vector3(head.X, 0.04f, head.Z - 0.04f), head - new Vector3(0, 0.03f, 0.04f), 0.02f, Palette.DarkIron, 6);
        k.Rod(new Vector3(mid.X, 0.04f, mid.Z), mid - new Vector3(0, 0.03f, 0), 0.02f, Palette.DarkIron, 6);
        k.Cyl(new Vector3(head.X, 0, head.Z - 0.04f), 0.035f, 0.03f, Palette.Concrete, -1, 6);
        k.Cyl(new Vector3(mid.X, 0, mid.Z), 0.035f, 0.03f, Palette.Concrete, -1, 6);
        Vector3 drop = new Vector3(PlasmaSmelterPourX, PlasmaSmelterMouldY + 0.02f, PlasmaSmelterMouldZ + 0.02f);
        k.Rod(end + (along * new Vector3(0, 0.02f, -0.04f)), drop, w * 0.8f, Palette.Glow(stream, 3.2f), 8);

        k.Light(new Vector3(p.X - 0.05f, p.Y + 0.45f, p.Z + 0.12f), PlasmaSmelterViolet, 1.0f, 0.35f);
        k.Light(new Vector3(PlasmaSmelterPourX, 0.45f, PlasmaSmelterMouldZ + 0.2f), _fire, 1.0f, 0.9f);
    }

    /// <summary>The ingot casting chain along the north face: open moulds stepping west under the pour, filling and cooling as they go.</summary>
    private static void PlasmaSmelterMoulds(Kit k)
    {
        const float x0 = 0.04f, x1 = 1.42f, z = PlasmaSmelterMouldZ, y = PlasmaSmelterMouldY;

        // Frame: two side rails on legs, sprocket drums at each end.
        foreach (float dz in new[] { -0.16f, 0.16f })
        {
            k.Box(new Vector3((x0 + x1) / 2, y - 0.06f, z + dz), new Vector3(x1 - x0, 0.05f, 0.03f), PlasmaSmelterHull);
            k.Rivets(new Vector3(x0 + 0.1f, y - 0.06f, z + dz + (dz > 0 ? 0.02f : -0.02f)), new Vector3(x1 - 0.1f, y - 0.06f, z + dz + (dz > 0 ? 0.02f : -0.02f)), 7, 0.022f, Palette.Steel);
            foreach (float x in new[] { x0 + 0.06f, 0.74f, x1 - 0.06f })
            {
                k.Box(new Vector3(x, (y - 0.08f) / 2, z + dz), new Vector3(0.04f, y - 0.08f, 0.04f), PlasmaSmelterHull);
                k.Cyl(new Vector3(x, 0, z + dz), 0.035f, 0.03f, Palette.Concrete, -1, 6);
            }
        }

        foreach (float x in new[] { x0 + 0.02f, x1 - 0.02f })
        {
            Kit drum = k.Group(new Vector3(x, y - 0.06f, z), Pitch(k.Spin));
            drum.Rod(new Vector3(0, 0, -0.18f), new Vector3(0, 0, 0.18f), 0.05f, Palette.DarkIron, 8);
            drum.Box(Vector3.Zero, new Vector3(0.02f, 0.11f, 0.3f), Palette.Steel);
        }

        // Moulds: a dark iron boat each, the ingot in it hot under the pour and cooling to polished steel westward.
        float off = k.Phase * PlasmaSmelterPitch;
        const float pour = PlasmaSmelterPourX;
        for (int i = -1; i < 8; i++)
        {
            float x = x1 - 0.1f - (i * PlasmaSmelterPitch) - off;
            if (x < x0 + 0.06f || x > x1 - 0.08f)
            {
                continue;
            }

            k.Slab(x - 0.08f, z - 0.13f, 0.16f, 0.26f, 0.05f, Palette.DarkIron, y - 0.04f);
            k.Slab(x - 0.06f, z - 0.11f, 0.12f, 0.22f, 0.012f, PlasmaSmelterBlack, y + 0.005f);
            if (x > pour + 0.07f)
            {
                continue;
            }

            float age = Mathf.Clamp((pour - x) / 0.34f, 0, 1);
            Material ingot = age switch
            {
                < 0.25f => Palette.Glow(PlasmaSmelterMolten, 2.8f),
                < 0.55f => Palette.Glow(new Color(0.85f, 0.3f, 0.08f), 1.8f),
                < 0.8f => Palette.Glow(new Color(0.5f, 0.15f, 0.05f), 1f),
                _ => PlasmaSmelterPolished,
            };
            k.Slab(x - 0.05f, z - 0.1f, 0.1f, 0.2f, 0.02f, ingot, y + 0.01f);
        }
    }

    /// <summary>The torch column on the east: a braced box mast with a cantilever boom carrying the plasma torch down over the crucible.</summary>
    private static void PlasmaSmelterColumn(Kit k, Color accent)
    {
        const float cx = 1.62f, cz = 1.0f, top = 1.55f;
        Vector3 p = _plasmaSmelterPivot;
        float tx = p.X - 0.06f;

        // Mast on a footing, riveted corner angles, a ladder on its south face.
        k.Slab(cx - 0.2f, cz - 0.2f, 0.4f, 0.4f, 0.05f, Palette.Concrete);
        k.Slab(cx - 0.17f, cz - 0.17f, 0.34f, 0.34f, 0.04f, Palette.DarkIron, 0.05f);
        k.Bevel(cx - 0.12f, cz - 0.12f, 0.24f, 0.24f, top - 0.09f, 0.04f, PlasmaSmelterHull, 0.09f);
        foreach ((float dx, float dz) in new[] { (-0.125f, 0.125f), (0.125f, 0.125f), (-0.125f, -0.125f), (0.125f, -0.125f) })
        {
            k.Box(new Vector3(cx + dx, (top + 0.09f) / 2, cz + dz), new Vector3(0.03f, top - 0.09f, 0.03f), Palette.DarkIron);
        }

        k.Rivets(new Vector3(cx - 0.125f, 0.2f, cz + 0.145f), new Vector3(cx - 0.125f, top - 0.1f, cz + 0.145f), 9, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(cx + 0.125f, 0.2f, cz + 0.145f), new Vector3(cx + 0.125f, top - 0.1f, cz + 0.145f), 9, 0.022f, Palette.Steel);
        k.Vent(new Vector3(cx, 0.4f, cz + 0.125f), 0.16f, 0.2f, Vector3.Back, Palette.DarkIron);
        k.Ladder(new Vector3(cx + 0.18f, 0.05f, cz + 0.05f), new Vector3(cx + 0.18f, top - 0.05f, cz + 0.05f), Vector3.Right, Palette.Steel);
        k.Box(new Vector3(cx, 0.72f, cz + 0.13f), new Vector3(0.16f, 0.06f, 0.02f), Palette.Hazard);

        // Mast head: a turntable collar and the boom reaching west over the crucible, braced by a tie.
        k.Cyl(new Vector3(cx, top, cz), 0.17f, 0.05f, PlasmaSmelterPolished, -1, 20);
        k.BoltCircle(new Vector3(cx, top + 0.05f, cz), 0.14f, 10, Palette.DarkIron);
        k.Cyl(new Vector3(cx, top + 0.05f, cz), 0.12f, 0.1f, PlasmaSmelterHull, -1, 16);
        float by = top + 0.11f, bx = tx - 0.06f;
        k.Box(new Vector3((bx + cx + 0.14f) / 2, by, cz), new Vector3(cx + 0.14f - bx, 0.1f, 0.13f), PlasmaSmelterHull);
        foreach (float dz in new[] { -0.06f, 0.06f })
        {
            k.Box(new Vector3((bx + cx + 0.14f) / 2, by + 0.055f, cz + dz), new Vector3(cx + 0.14f - bx, 0.015f, 0.025f), PlasmaSmelterPolished);
        }

        k.Rivets(new Vector3(bx + 0.06f, by, cz + 0.07f), new Vector3(cx - 0.02f, by, cz + 0.07f), 8, 0.022f, Palette.Steel);
        k.Rod(new Vector3(cx, by + 0.06f, cz), new Vector3(cx, by + 0.18f, cz), 0.03f, PlasmaSmelterPolished, 8);
        k.Rod(new Vector3(cx, by + 0.18f, cz), new Vector3(bx + 0.12f, by + 0.05f, cz), 0.012f, Palette.Steel, 6);
        k.Rod(new Vector3(cx, by - 0.05f, cz), new Vector3(cx - 0.3f, by - 0.3f, cz), 0.02f, PlasmaSmelterHull, 6);

        // The torch: a carriage on the boom end, a steel barrel wound with three short copper field rings, pointing down into the melt.
        Vector3 head = new Vector3(tx, by - 0.06f, p.Z);
        k.Box(head + new Vector3(0, 0.02f, 0), new Vector3(0.18f, 0.1f, 0.2f), Palette.DarkIron);
        k.Rivets(head + new Vector3(-0.07f, 0.03f, 0.102f), head + new Vector3(0.07f, 0.03f, 0.102f), 3, 0.022f, Palette.Steel);
        Vector3 tip = new Vector3(tx, p.Y + 0.42f, p.Z + 0.03f);
        k.Rod(head, tip + new Vector3(0, 0.08f, 0), 0.05f, PlasmaSmelterPolished, 12);
        for (int i = 0; i < 3; i++)
        {
            float ry = head.Y - 0.12f - (i * 0.08f);
            k.Cyl(new Vector3(tx, ry - 0.025f, p.Z + 0.01f), 0.085f, 0.05f, Palette.Copper, -1, 18);
            k.Ball(new Vector3(tx, ry, p.Z + 0.1f), 0.022f, Palette.Glow(accent, 0.5f + (3f * PlasmaSmelterPulse(k, i * 1.1f))));
        }

        k.Cyl(tip, 0.04f, 0.08f, Palette.DarkIron, 0.06f, 12);

        // The plasma jet: a violet cone from the nozzle into the melt, its inner core pale violet, length flickering.
        float melt = p.Y + PlasmaSmelterRimY - 0.08f;
        float len = tip.Y - melt;
        float flick = 0.85f + (0.15f * PlasmaSmelterPulse(k, 0.7f));
        Vector3 jet = new Vector3(tx, melt + (len * (1 - flick)), p.Z + 0.03f);
        k.Cyl(jet, 0.075f, len * flick, Palette.Glow(PlasmaSmelterViolet, 1.6f), 0.03f, 12);
        k.Cyl(jet, 0.035f, len * flick, Palette.Glow(PlasmaSmelterCore, 2f), 0.015f, 10);

        // Leads along the boom: a rubber power cable and a coolant hose from the mast to the torch carriage.
        Material coolant = Palette.Paint(new Color(0.22f, 0.3f, 0.34f), 0.3f, 0.5f);
        k.Cable(new Vector3(cx - 0.05f, by + 0.04f, cz - 0.08f), new Vector3(head.X + 0.09f, head.Y + 0.04f, cz - 0.08f), 0.1f, Palette.Rubber);
        k.Cable(new Vector3(cx - 0.05f, by + 0.04f, cz + 0.09f), new Vector3(head.X + 0.09f, head.Y + 0.04f, cz + 0.09f), 0.07f, coolant);
        k.Cable(new Vector3(cx - 0.13f, 1.1f, cz + 0.05f), new Vector3(cx - 0.05f, by + 0.04f, cz + 0.09f), 0.04f, coolant);
    }

    /// <summary>The ore feed on the west: a funnel hopper on four legs and an inclined screw feeder lifting ore up over the crucible's rim.</summary>
    private static void PlasmaSmelterHopper(Kit k)
    {
        Vector3 p = _plasmaSmelterPivot;
        Vector3 h = new Vector3(0.2f, 0.5f, 1.4f);
        foreach ((float dx, float dz) in new[] { (-0.13f, -0.13f), (0.13f, -0.13f), (-0.13f, 0.13f), (0.13f, 0.13f) })
        {
            k.Cyl(new Vector3(h.X + dx, 0, h.Z + dz), 0.035f, 0.04f, Palette.Concrete, -1, 6);
            k.Box(new Vector3(h.X + dx, (h.Y + 0.08f) / 2, h.Z + dz), new Vector3(0.035f, h.Y + 0.08f, 0.035f), Palette.DarkIron);
        }

        k.Box(new Vector3(h.X, 0.22f, h.Z + 0.13f), new Vector3(0.3f, 0.03f, 0.03f), Palette.DarkIron);
        k.Box(new Vector3(h.X, 0.22f, h.Z - 0.13f), new Vector3(0.3f, 0.03f, 0.03f), Palette.DarkIron);
        k.Cyl(h + new Vector3(0, 0.02f, 0), 0.07f, 0.28f, Palette.Iron, 0.21f, 8);
        k.Cyl(h + new Vector3(0, 0.3f, 0), 0.225f, 0.035f, PlasmaSmelterHull, -1, 8);
        k.Ring(h + new Vector3(0, 0.335f, 0), 0.195f, 0.225f, PlasmaSmelterPolished);
        k.Cyl(h + new Vector3(0, 0.31f, 0), 0.19f, 0.02f, Palette.Paint(new Color(0.16f, 0.12f, 0.1f), 0.1f, 0.95f), -1, 8);
        for (int i = 0; i < 9; i++)
        {
            float a = i * 2.4f;
            float rr = 0.03f + (i % 3 * 0.05f);
            k.Ball(h + new Vector3(Mathf.Cos(a) * rr, 0.34f, Mathf.Sin(a) * rr), 0.035f, i % 2 == 0 ? Palette.Rust : Palette.Iron);
        }

        k.Box(new Vector3(h.X, h.Y + 0.15f, h.Z + 0.165f), new Vector3(0.1f, 0.05f, 0.02f), Palette.Hazard);

        // The screw feeder: a flanged tube from the hopper's throat up north-east to a drop spout over the melt, its drive motor at the foot.
        Vector3 from = new Vector3(h.X + 0.02f, h.Y - 0.02f, h.Z - 0.02f), to = new Vector3(p.X - 0.14f, p.Y + PlasmaSmelterRimY + 0.2f, p.Z + 0.26f);
        k.Rod(from, to, 0.05f, PlasmaSmelterHull, 12);
        Vector3 dir = (to - from).Normalized() * 0.012f;
        for (int i = 0; i < 4; i++)
        {
            Vector3 at = from.Lerp(to, 0.15f + (i * 0.25f));
            k.Rod(at - dir, at + dir, 0.065f, i % 2 == 0 ? PlasmaSmelterPolished : Palette.DarkIron, 12);
        }

        // Ore riding up the open top of the flight, two pitches per loop.
        for (int i = 0; i < 4; i++)
        {
            float t = 0.12f + ((i + (k.Phase * 2)) % 4 * 0.2f);
            k.Ball(from.Lerp(to, t) + new Vector3(0, 0.045f, 0.02f), 0.024f, i % 2 == 0 ? Palette.Rust : PlasmaSmelterPolished);
        }

        k.Cyl(to - new Vector3(0, 0.1f, 0), 0.04f, 0.1f, Palette.DarkIron, 0.055f, 10);
        k.Box(from + new Vector3(-0.08f, 0.02f, 0.02f), new Vector3(0.1f, 0.12f, 0.12f), PlasmaSmelterHull);
        k.Rod(from + new Vector3(-0.08f, 0.02f, 0.08f), from + new Vector3(-0.08f, 0.02f, 0.11f), 0.04f, Palette.DarkIron, 10);
        k.Rod(new Vector3(to.X - 0.05f, 0.04f, to.Z + 0.05f), to + new Vector3(-0.05f, -0.04f, 0.05f), 0.016f, Palette.DarkIron, 6);
    }

    /// <summary>Power at the south-east: a finned torch transformer on a skid, copper bushings cabled into the mast, and the grid feed.</summary>
    private static void PlasmaSmelterPower(Kit k, Color accent)
    {
        const float x = 1.26f, z = 1.5f, w = 0.62f, d = 0.32f, h = 0.36f;
        k.Slab(x - 0.02f, z - 0.02f, w + 0.04f, d + 0.04f, 0.04f, Palette.Concrete);
        k.Slab(x, z, w, d, 0.04f, Palette.DarkIron, 0.04f);
        k.Bevel(x + 0.04f, z + 0.03f, w - 0.08f, d - 0.1f, h, 0.04f, PlasmaSmelterHull, 0.08f);
        k.Slab(x + 0.02f, z + 0.01f, w - 0.04f, d - 0.06f, 0.025f, Palette.DarkIron, 0.08f + h);
        k.Box(new Vector3(x + (w / 2), 0.095f + h, z + d - 0.05f), new Vector3(w - 0.04f, 0.02f, 0.025f), PlasmaSmelterPolished);

        // Cooling fins down the south face.
        for (int i = 0; i < 9; i++)
        {
            k.Box(new Vector3(x + 0.08f + (i * 0.058f), 0.08f + (h / 2), z + d - 0.05f), new Vector3(0.022f, h - 0.06f, 0.08f), PlasmaSmelterHull);
        }

        k.Rivets(new Vector3(x + 0.07f, 0.08f + h - 0.02f, z + d - 0.07f), new Vector3(x + w - 0.07f, 0.08f + h - 0.02f, z + d - 0.07f), 6, 0.022f, Palette.Steel);

        // Three copper bushings on dark stand-offs, each with a load lamp, cabled to the mast.
        int frame = (int)(k.Phase * 16);
        for (int i = 0; i < 3; i++)
        {
            Vector3 b = new Vector3(x + 0.16f + (i * 0.15f), 0.105f + h, z + 0.12f);
            k.Cyl(b, 0.04f, 0.06f, Palette.DarkIron, 0.03f, 10);
            k.Cyl(b + new Vector3(0, 0.06f, 0), 0.022f, 0.08f, Palette.Copper, -1, 8);
            k.Ball(b + new Vector3(0, 0.15f, 0), 0.026f, Palette.Copper);
            k.Cable(b + new Vector3(0, 0.15f, 0), new Vector3(1.55f + (i * 0.06f), 0.6f, 1.12f), 0.06f, Palette.Rubber);
            k.Ball(new Vector3(x + 0.16f + (i * 0.15f), 0.2f, z + d - 0.005f), 0.024f, Palette.Glow(accent, i == frame / 4 % 3 ? 3f : 0.6f));
        }

        k.Box(new Vector3(x + w - 0.1f, 0.3f, z + d - 0.01f), new Vector3(0.12f, 0.05f, 0.02f), Palette.Hazard);
        k.Cyl(new Vector3(1.94f, 0, 1.1f), 0.05f, 0.04f, Palette.Concrete, -1, 8);
        k.Pipe(0.03f, Palette.Rubber, new Vector3(1.94f, 0.04f, 1.1f), new Vector3(1.94f, 0.25f, 1.1f), new Vector3(1.76f, 0.25f, 1.1f));
    }

    /// <summary>The operator cabinet at the south-west: a slanted screen in the building's colour, lamps, a gauge.</summary>
    private static void PlasmaSmelterCabinet(Kit k, Color accent)
    {
        const float x = 0.66f, z = 1.56f, w = 0.4f, d = 0.32f;
        k.Slab(x - 0.02f, z - 0.02f, w + 0.04f, d + 0.04f, 0.04f, Palette.Concrete);
        k.Bevel(x, z, w, d, 0.46f, 0.04f, PlasmaSmelterHull, 0.04f);
        k.Box(new Vector3(x + (w / 2), 0.54f, z + (d / 2) + 0.02f), new Vector3(w, 0.05f, d - 0.04f), PlasmaSmelterHull, Pitch(0.45f));
        Vector3 scr = new Vector3(x + (w / 2), 0.56f, z + (d / 2) + 0.04f);
        k.Box(scr, new Vector3(w - 0.1f, 0.02f, d - 0.14f), Palette.Glow(accent.Darkened(0.65f), 1f), Pitch(0.45f));
        int frame = (int)(k.Phase * 16);
        for (int i = 0; i < 4; i++)
        {
            float bh = 0.04f + (0.05f * PlasmaSmelterPulse(k, i * 1.3f));
            k.Box(scr + new Vector3(-0.1f + (i * 0.06f), 0.012f, 0), new Vector3(0.035f, 0.012f, bh), Palette.Glow(accent, 2.6f), Pitch(0.45f));
        }

        k.Box(new Vector3(x + (w / 2), 0.26f, z + d + 0.005f), new Vector3(w - 0.08f, 0.28f, 0.01f), Palette.DarkIron);
        k.Rivets(new Vector3(x + 0.06f, 0.43f, z + d + 0.01f), new Vector3(x + w - 0.06f, 0.43f, z + d + 0.01f), 4, 0.022f, Palette.Steel);
        for (int i = 0; i < 3; i++)
        {
            bool lit = i == 2 ? frame % 8 < 6 : i != frame / 3 % 3;
            k.Cyl(new Vector3(x + 0.12f + (i * 0.09f), 0.33f, z + d), 0.024f, 0.02f, Palette.Glow(i == 2 ? new Color(0.4f, 1f, 0.45f) : accent, lit ? 3f : 0.6f), -1, 10);
        }

        k.Gauge(new Vector3(x + 0.33f, 0.18f, z + d + 0.04f));
        k.Cable(new Vector3(x + w, 0.3f, z + 0.1f), new Vector3(1.5f, 0.3f, 1.12f), 0.08f, Palette.Rubber);
    }
}
