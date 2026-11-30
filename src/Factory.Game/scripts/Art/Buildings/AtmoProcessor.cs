using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Atmospheric Processor: an intake fan, a catalyst mixing housing and a tall emitter tower that blows charged vapour into the sky.</summary>
    private static ModelDef AtmoProcessorModel => new("atmo-processor", 3, 3, 3.3f, AtmoProcessorBuild, Frames: 16, Fps: 8, Glows: true, Reach: 1.3f, Puffs: [(new Vector3(0.95f, 3.0f, 1.25f), Emit.Vapor), (new Vector3(1.1f, 2.98f, 1.2f), Emit.Vapor)]);

    /// <summary>Base of the housing (top of the skids).</summary>
    private const float AtmoProcessorFloor = 0.1f;

    /// <summary>Top of the housing's roof deck.</summary>
    private const float AtmoProcessorRoof = 0.86f;

    /// <summary>Axis of the emitter tower (on the roof).</summary>
    private static readonly Vector3 AtmoProcessorTower = new Vector3(0.95f, 0, 1.25f);

    /// <summary>Axis of the intake fan.</summary>
    private static readonly Vector3 AtmoProcessorFan = new Vector3(2.33f, 0, 0.95f);

    private static Material AtmoProcessorBlack => Palette.Paint(new Color(0.03f, 0.028f, 0.025f), 0, 1);

    private static void AtmoProcessorBuild(Kit k, Color accent)
    {
        AtmoProcessorSkids(k);
        AtmoProcessorHousing(k, accent);
        AtmoProcessorEmitter(k, accent);
        AtmoProcessorIntake(k);
        AtmoProcessorCatalyst(k, accent);
        AtmoProcessorRadiator(k);
        AtmoProcessorMast(k, accent);
        AtmoProcessorPower(k);
    }

    /// <summary>A lamp beat: true on the frames a lamp with this offset is lit.</summary>
    private static bool AtmoProcessorBlink(Kit k, int offset, int period = 8, int on = 2) => (((int)(k.Phase * 16) + offset) % period) < on;

    /// <summary>Two composite skid beams on concrete footings, so the housing stands off the ground.</summary>
    private static void AtmoProcessorSkids(Kit k)
    {
        foreach (float z in new[] { 0.62f, 2.0f })
        {
            foreach (float x in new[] { 0.3f, 1.75f })
            {
                k.Slab(x - 0.1f, z - 0.02f, 0.2f, 0.2f, 0.05f, Palette.Concrete);
                k.Cyl(new Vector3(x - 0.06f, 0.05f, z + 0.08f), 0.022f, 0.03f, Palette.Steel, -1, 6);
                k.Cyl(new Vector3(x + 0.06f, 0.05f, z + 0.08f), 0.022f, 0.03f, Palette.Steel, -1, 6);
            }

            k.Slab(0.18f, z + 0.02f, 1.72f, 0.12f, 0.06f, Palette.HullDark, 0.04f);
            k.Rivets(new Vector3(0.45f, 0.1f, z + 0.08f), new Vector3(1.55f, 0.1f, z + 0.08f), 5, 0.022f, Palette.Steel);
        }
    }

    /// <summary>The sealed mixing housing: a chamfered bone hull with composite bands, hatch, vents, status lamps, ladder and a railed roof deck.</summary>
    private static void AtmoProcessorHousing(Kit k, Color accent)
    {
        const float x0 = 0.25f, z0 = 0.5f, w = 1.6f, d = 1.65f;
        float top = AtmoProcessorRoof - 0.04f;

        // Composite plinth band, bone hull above, composite roof deck.
        k.Bevel(x0 - 0.03f, z0 - 0.03f, w + 0.06f, d + 0.06f, 0.12f, 0.16f, Palette.HullDark, AtmoProcessorFloor);
        k.Bevel(x0, z0, w, d, top - AtmoProcessorFloor - 0.12f, 0.14f, Palette.Hull, AtmoProcessorFloor + 0.12f);
        k.Bevel(x0 + 0.02f, z0 + 0.02f, w - 0.04f, d - 0.04f, 0.04f, 0.13f, Palette.HullDark, top);

        // Vertical composite seam strips on the south and west faces, with rivet rows.
        float sz = z0 + d;
        foreach (float x in new[] { 0.98f, 1.5f })
        {
            k.Box(new Vector3(x, (AtmoProcessorFloor + top) / 2, sz + 0.005f), new Vector3(0.05f, top - AtmoProcessorFloor - 0.05f, 0.02f), Palette.HullDark);
            k.Rivets(new Vector3(x, AtmoProcessorFloor + 0.2f, sz + 0.02f), new Vector3(x, top - 0.08f, sz + 0.02f), 4, 0.022f, Palette.Steel);
        }

        foreach (float z in new[] { 0.95f, 1.6f })
        {
            k.Box(new Vector3(x0 - 0.005f, (AtmoProcessorFloor + top) / 2, z), new Vector3(0.02f, top - AtmoProcessorFloor - 0.05f, 0.05f), Palette.HullDark);
            k.Rivets(new Vector3(x0 - 0.02f, AtmoProcessorFloor + 0.2f, z), new Vector3(x0 - 0.02f, top - 0.08f, z), 4, 0.022f, Palette.Steel);
        }

        // Horizontal rivet line under the roof lip on the south face.
        k.Rivets(new Vector3(x0 + 0.2f, top - 0.04f, sz + 0.01f), new Vector3(x0 + w - 0.2f, top - 0.04f, sz + 0.01f), 9, 0.022f, Palette.DarkIron);

        // Sealed access hatch on the south face (west bay), hinges and a wheel latch.
        k.Box(new Vector3(0.62f, 0.45f, sz + 0.015f), new Vector3(0.38f, 0.48f, 0.03f), Palette.HullDark);
        k.Box(new Vector3(0.62f, 0.45f, sz + 0.03f), new Vector3(0.3f, 0.4f, 0.01f), Palette.Hull);
        foreach (float y in new[] { 0.3f, 0.6f })
        {
            k.Box(new Vector3(0.44f, y, sz + 0.04f), new Vector3(0.04f, 0.07f, 0.03f), Palette.Steel);
        }

        k.Ring(new Vector3(0.7f, 0.46f, sz + 0.05f), 0.035f, 0.05f, Palette.Steel, Pitch(Mathf.Pi / 2));

        // A cleaner replaced panel in the middle bay and a louvred vent in the east bay.
        k.Box(new Vector3(1.24f, 0.62f, sz + 0.008f), new Vector3(0.36f, 0.26f, 0.015f), Palette.Weathered(new Color(0.6f, 0.57f, 0.5f), 0.08f, 0.45f, rust: 0.02f, grime: 0.3f, streaks: 0.2f, wear: 0.5f, panel: 0.3f));
        k.Vent(new Vector3(1.68f, 0.42f, sz + 0.012f), 0.24f, 0.3f, Vector3.Back, Palette.Steel);

        // Status lamps over the hatch: catalyst flow lights, chasing.
        for (int i = 0; i < 3; i++)
        {
            bool lit = AtmoProcessorBlink(k, 8 - (i * 2), 8, 3);
            k.Box(new Vector3(1.12f + (i * 0.09f), 0.36f, sz + 0.015f), new Vector3(0.05f, 0.05f, 0.03f), lit ? Palette.Glow(accent, 2.5f) : Palette.Dim(Palette.Glow(accent, 2.5f)));
        }

        k.Box(new Vector3(1.21f, 0.36f, sz + 0.006f), new Vector3(0.32f, 0.09f, 0.015f), AtmoProcessorBlack);

        // Ladder up the west face to the roof deck.
        k.Ladder(new Vector3(x0 - 0.05f, AtmoProcessorFloor, 1.3f), new Vector3(x0 - 0.05f, AtmoProcessorRoof + 0.2f, 1.3f), Vector3.Left, Palette.Steel);

        // Roof: deck plates, a hatch and fittings in the east half, railing along the south and west edges.
        k.Rivets(new Vector3(x0 + 0.15f, AtmoProcessorRoof, 0.62f), new Vector3(x0 + w - 0.15f, AtmoProcessorRoof, 0.62f), 8, 0.022f, Palette.Steel);
        k.Slab(1.42f, 1.55f, 0.3f, 0.3f, 0.03f, Palette.Hull, AtmoProcessorRoof);
        k.BoltCircle(new Vector3(1.57f, AtmoProcessorRoof + 0.03f, 1.7f), 0.12f, 8, Palette.Steel);
        k.Clutter(1.4f, 0.85f, 0.35f, 0.15f, AtmoProcessorRoof, 7, 2, Palette.HullDark);
        // Vaporiser chamber on the roof's east half: a bone dome on a bolted collar, fed by the catalyst line.
        Vector3 vd = new Vector3(1.55f, AtmoProcessorRoof, 1.12f);
        k.Cyl(vd, 0.24f, 0.08f, Palette.HullDark, 0.23f, 24);
        k.BoltCircle(vd + new Vector3(0, 0.08f, 0), 0.2f, 10, Palette.Steel);
        k.Ball(vd + new Vector3(0, 0.08f, 0), 0.2f, Palette.Hull, true);
        k.Cyl(vd + new Vector3(0, 0.26f, 0), 0.05f, 0.05f, Palette.Steel, 0.04f, 10);
        k.Pipe(0.03f, Palette.Steel, vd + new Vector3(-0.16f, 0.14f, 0.05f), new Vector3(1.22f, AtmoProcessorRoof + 0.3f, 1.25f));

        // A maintenance hatch in the north-west of the roof and a capped breather pipe beside the railing.
        k.Slab(0.38f, 0.64f, 0.26f, 0.24f, 0.035f, Palette.Hull, AtmoProcessorRoof);
        k.Rivets(new Vector3(0.41f, AtmoProcessorRoof + 0.035f, 0.67f), new Vector3(0.61f, AtmoProcessorRoof + 0.035f, 0.67f), 4, 0.022f, Palette.DarkIron);
        k.Rod(new Vector3(0.44f, AtmoProcessorRoof + 0.06f, 0.82f), new Vector3(0.58f, AtmoProcessorRoof + 0.06f, 0.82f), 0.012f, Palette.Steel, 5);
        k.Cyl(new Vector3(0.45f, AtmoProcessorRoof, 1.12f), 0.045f, 0.32f, Palette.Steel, -1, 10);
        k.Cyl(new Vector3(0.45f, AtmoProcessorRoof + 0.32f, 1.12f), 0.08f, 0.05f, Palette.HullDark, 0.04f, 10);

        // Bone deck plates breaking up the dark roof.
        k.Slab(0.36f, 1.78f, 0.5f, 0.28f, 0.02f, Palette.Hull, AtmoProcessorRoof);
        k.Slab(1.4f, 0.62f, 0.34f, 0.2f, 0.02f, Palette.Hull, AtmoProcessorRoof);

        float ry = AtmoProcessorRoof + 0.2f;
        Vector3[] rail = [new Vector3(x0 + 0.06f, ry, 0.95f), new Vector3(x0 + 0.06f, ry, sz - 0.06f), new Vector3(1.0f, ry, sz - 0.06f)];
        k.Rod(rail[0], rail[1], 0.012f, Palette.Steel, 6);
        k.Rod(rail[1], rail[2], 0.012f, Palette.Steel, 6);
        foreach (Vector3 p in new[] { rail[0], rail[1], rail[2], (rail[0] + rail[1]) / 2, (rail[1] + rail[2]) / 2 })
        {
            k.Rod(new Vector3(p.X, AtmoProcessorRoof, p.Z), p, 0.012f, Palette.Steel, 6);
        }
    }

    /// <summary>The emitter tower: tapering composite segments with injection collars that pulse upward, a riser pipe, guy struts and a flared vane crown.</summary>
    private static void AtmoProcessorEmitter(Kit k, Color accent)
    {
        Vector3 c = AtmoProcessorTower + new Vector3(0, AtmoProcessorRoof, 0);
        k.Cyl(c, 0.38f, 0.12f, Palette.HullDark, 0.34f, 24);
        k.BoltCircle(c + new Vector3(0, 0.12f, 0), 0.32f, 12, Palette.Steel);

        float[] radii = [0.27f, 0.245f, 0.22f, 0.195f];
        float y = c.Y + 0.12f;
        const float seg = 0.4f;
        for (int i = 0; i < radii.Length; i++)
        {
            float r = radii[i];
            float rTop = i + 1 < radii.Length ? radii[i + 1] + 0.01f : r - 0.02f;
            k.Cyl(new Vector3(c.X, y, c.Z), r, seg, i == 1 || i == 3 ? Palette.Hull : Palette.HullDark, rTop, 24);

            // Injection collar at the top of the segment: a steel band with glowing ports, lit as a pulse climbs the tower.
            float collar = y + seg;
            k.Cyl(new Vector3(c.X, collar - 0.03f, c.Z), rTop + 0.035f, 0.07f, Palette.Steel, -1, 24);
            float t = ((k.Phase * 2) - (i * 0.25f)) % 1f;
            if (t < 0)
            {
                t += 1;
            }

            bool lit = t < 0.25f;
            Material port = lit ? Palette.Glow(accent, 3f) : Palette.Dim(Palette.Glow(accent, 3f));
            for (int p = 0; p < 6; p++)
            {
                float a = (p * Mathf.Tau / 6) + (i * 0.4f);
                k.Box(new Vector3(c.X + (Mathf.Cos(a) * (rTop + 0.04f)), collar + 0.005f, c.Z + (Mathf.Sin(a) * (rTop + 0.04f))), new Vector3(0.04f, 0.035f, 0.04f), port, Yaw(-a));
            }

            if (lit)
            {
                k.Light(new Vector3(c.X, collar, c.Z + rTop + 0.12f), accent, 0.5f, 0.15f);
            }

            // Riveted seam up the south face of each segment.
            k.Rivets(new Vector3(c.X - 0.08f, y + 0.06f, c.Z + r - 0.01f), new Vector3(c.X - 0.08f, y + seg - 0.08f, c.Z + rTop), 3, 0.022f, Palette.Steel);
            y = collar + 0.04f;
        }

        // The crown: a flared bell with a dark bore, a glowing atomiser cone in its throat, six diffuser petals splayed round the rim and a sensor spike.
        float cr = y;
        k.Cyl(new Vector3(c.X, cr, c.Z), 0.2f, 0.18f, Palette.HullDark, 0.28f, 24);
        k.Cyl(new Vector3(c.X, cr + 0.18f, c.Z), 0.29f, 0.03f, Palette.Steel, 0.28f, 24);
        k.Cyl(new Vector3(c.X, cr + 0.21f, c.Z), 0.24f, 0.004f, AtmoProcessorBlack, -1, 24);
        float throb = 0.5f + (0.5f * Mathf.Cos(k.Spin * 2));
        k.Cyl(new Vector3(c.X, cr + 0.2f, c.Z), 0.1f, 0.07f, Palette.Glow(accent, throb > 0.5f ? 1.4f : 0.9f), 0.03f, 14);
        for (int v = 0; v < 6; v++)
        {
            float a = (v + 0.5f) * Mathf.Tau / 6;
            Vector3 at = new Vector3(c.X + (Mathf.Cos(a) * 0.36f), cr + 0.24f, c.Z + (Mathf.Sin(a) * 0.36f));
            k.Box(at, new Vector3(0.03f, 0.2f, 0.15f), Palette.Hull, Yaw(-a) * Roll(-0.85f));
            k.Ball(new Vector3(c.X + (Mathf.Cos(a) * 0.27f), cr + 0.2f, c.Z + (Mathf.Sin(a) * 0.27f)), 0.022f, Palette.DarkIron);
        }

        k.Rod(new Vector3(c.X, cr + 0.25f, c.Z), new Vector3(c.X, cr + 0.48f, c.Z), 0.015f, Palette.Steel, 6);
        k.Ball(new Vector3(c.X, cr + 0.48f, c.Z), 0.025f, Palette.Steel);
        k.Light(new Vector3(c.X, cr + 0.3f, c.Z), accent, 0.8f, 0.2f + (0.12f * throb));

        // Riser pipe from the roof up the tower's south-east side, clamped at each collar.
        Vector3 rb = new Vector3(c.X + 0.25f, AtmoProcessorRoof, c.Z + 0.28f);
        k.Pipe(0.04f, Palette.Steel, rb, rb + new Vector3(0, 1.45f, 0), new Vector3(c.X + 0.18f, AtmoProcessorRoof + 1.55f, c.Z + 0.14f));
        foreach (float h in new[] { 0.4f, 0.85f, 1.3f })
        {
            k.Box(rb + new Vector3(-0.04f, h, -0.04f), new Vector3(0.1f, 0.035f, 0.1f), Palette.HullDark);
        }

        // Guy struts from mid tower to the roof corners.
        Vector3 g = new Vector3(c.X, c.Y + 1.0f, c.Z);
        foreach (Vector3 foot in new[] { new Vector3(0.38f, AtmoProcessorRoof, 0.65f), new Vector3(1.6f, AtmoProcessorRoof, 0.7f), new Vector3(0.4f, AtmoProcessorRoof, 2.0f) })
        {
            k.Rod(foot, g + ((foot - g).Normalized() * 0.25f), 0.018f, Palette.Steel, 6);
            k.Slab(foot.X - 0.05f, foot.Z - 0.05f, 0.1f, 0.1f, 0.03f, Palette.HullDark, AtmoProcessorRoof);
        }
    }

    /// <summary>The intake: a big ducted fan on four legs east of the housing, its rotor turning under a guard grille, ducted into the housing.</summary>
    private static void AtmoProcessorIntake(Kit k)
    {
        Vector3 f = AtmoProcessorFan;
        const float r = 0.46f, y0 = 0.36f;

        // Legs on footings.
        foreach (float a in new[] { 0.785f, 2.356f, 3.927f, 5.498f })
        {
            Vector3 foot = f + new Vector3(Mathf.Cos(a) * 0.38f, 0, Mathf.Sin(a) * 0.38f);
            k.Slab(foot.X - 0.06f, foot.Z - 0.06f, 0.12f, 0.12f, 0.04f, Palette.Concrete);
            k.Rod(foot + new Vector3(0, 0.04f, 0), foot + new Vector3(0, y0, 0), 0.028f, Palette.HullDark, 8);
        }

        // Plenum underneath, then the shroud: a composite drum with a steel lip and a dark throat.
        k.Cyl(f + new Vector3(0, y0, 0), r - 0.02f, 0.12f, Palette.HullDark, r, 28);
        k.Cyl(f + new Vector3(0, y0 + 0.12f, 0), r - 0.03f, 0.005f, AtmoProcessorBlack, -1, 28);

        // The shroud wall: tangent bone panels round the rim, a composite rib every fourth, so the rotor shows inside.
        for (int i = 0; i < 24; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 24;
            Vector3 at = f + new Vector3(Mathf.Cos(a) * (r - 0.015f), y0 + 0.2f, Mathf.Sin(a) * (r - 0.015f));
            k.Box(at, new Vector3(0.03f, 0.16f, 0.13f), i % 4 == 0 ? Palette.HullDark : Palette.Hull, Yaw(-a));
        }

        k.Ring(f + new Vector3(0, y0 + 0.28f, 0), r - 0.05f, r + 0.01f, Palette.Steel);
        k.BoltCircle(f + new Vector3(0, y0 + 0.3f, 0), r - 0.02f, 16, Palette.DarkIron);
        k.Rivets(f + new Vector3(-0.2f, y0 + 0.2f, r + 0.01f), f + new Vector3(0.2f, y0 + 0.2f, r + 0.01f), 4, 0.022f, Palette.Steel);

        // Rotor, a full turn per loop.
        Kit rot = k.Group(f + new Vector3(0, y0 + 0.13f, 0), Yaw(-k.Spin));
        rot.Cyl(Vector3.Zero, 0.09f, 0.08f, Palette.Steel, 0.06f, 14);
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.Tau / 5;
            rot.Box(new Vector3(Mathf.Cos(a) * 0.22f, 0.04f, Mathf.Sin(a) * 0.22f), new Vector3(0.34f, 0.02f, 0.12f), Palette.Steel, Yaw(-a) * Pitch(0.4f));
        }

        // Guard grille: steel bars across the mouth and a centre ring.
        float gy = y0 + 0.31f;
        for (int i = -2; i <= 2; i++)
        {
            float z = i * 0.15f;
            float half = Mathf.Sqrt(Mathf.Max(0.01f, ((r - 0.05f) * (r - 0.05f)) - (z * z)));
            k.Rod(f + new Vector3(-half, gy, z), f + new Vector3(half, gy, z), 0.01f, Palette.Steel, 5);
        }

        k.Ring(f + new Vector3(0, gy, 0), 0.1f, 0.13f, Palette.Steel);

        // Duct from the plenum into the housing's east face.
        k.Pipe(0.11f, Palette.HullDark, f + new Vector3(-r + 0.05f, y0 + 0.06f, 0), new Vector3(1.82f, y0 + 0.06f, f.Z));
        k.Ring(new Vector3(1.95f, y0 + 0.06f, f.Z), 0.11f, 0.14f, Palette.Steel, Roll(Mathf.Pi / 2));
    }

    /// <summary>The catalyst rack in front of the housing: three glass canisters of glowing catalyst, a manifold and its feed into the housing.</summary>
    private static void AtmoProcessorCatalyst(Kit k, Color accent)
    {
        const float x0 = 0.3f, z0 = 2.3f, w = 1.1f, d = 0.5f;
        k.Slab(x0, z0, w, d, 0.06f, Palette.HullDark, 0.03f);
        foreach (float x in new[] { x0 + 0.08f, x0 + w - 0.08f })
        {
            k.Slab(x - 0.05f, z0 + 0.02f, 0.1f, d - 0.04f, 0.03f, Palette.Concrete);
        }

        float[] levels = [0.26f, 0.14f, 0.21f];
        for (int i = 0; i < 3; i++)
        {
            Vector3 b = new Vector3(x0 + 0.2f + (i * 0.35f), 0.09f, z0 + 0.25f);
            k.Cyl(b, 0.14f, 0.05f, Palette.Steel, 0.13f, 16);
            k.Cyl(b + new Vector3(0, 0.05f, 0), 0.105f, levels[i], Palette.Glow(accent, 0.8f), -1, 16);
            k.Cyl(b + new Vector3(0, 0.05f, 0), 0.12f, 0.32f, Palette.ClearGlass, -1, 16);
            k.Cyl(b + new Vector3(0, 0.37f, 0), 0.13f, 0.06f, Palette.HullDark, 0.11f, 16);
            k.Cyl(b + new Vector3(0, 0.43f, 0), 0.04f, 0.05f, Palette.Steel, -1, 8);

            // Clamping straps.
            k.Ring(b + new Vector3(0, 0.15f, 0), 0.12f, 0.135f, Palette.HullDark);
            k.Ring(b + new Vector3(0, 0.3f, 0), 0.12f, 0.135f, Palette.HullDark);
        }

        k.Light(new Vector3(x0 + 0.55f, 0.4f, z0 + 0.45f), accent, 0.55f, 0.12f);

        // Manifold over the canister caps, running north into the housing.
        float my = 0.6f;
        k.Pipe(0.03f, Palette.Steel, new Vector3(x0 + 0.2f, my, z0 + 0.25f), new Vector3(x0 + 0.9f, my, z0 + 0.25f), new Vector3(x0 + 0.9f, my, 2.12f));
        for (int i = 0; i < 3; i++)
        {
            k.Rod(new Vector3(x0 + 0.2f + (i * 0.35f), 0.57f, z0 + 0.25f), new Vector3(x0 + 0.2f + (i * 0.35f), my, z0 + 0.25f), 0.018f, Palette.Steel, 6);
        }

        k.Valve(new Vector3(x0 + 0.9f, my + 0.03f, z0 + 0.1f), Palette.Paint(new Color(0.35f, 0.5f, 0.6f), 0.3f, 0.5f));

        // Rack posts and top rail.
        foreach (float x in new[] { x0 + 0.02f, x0 + w - 0.02f })
        {
            k.Rod(new Vector3(x, 0.09f, z0 + d - 0.04f), new Vector3(x, 0.55f, z0 + d - 0.04f), 0.018f, Palette.HullDark, 6);
        }

        k.Rod(new Vector3(x0 + 0.02f, 0.55f, z0 + d - 0.04f), new Vector3(x0 + w - 0.02f, 0.55f, z0 + d - 0.04f), 0.014f, Palette.Steel, 6);
    }

    /// <summary>The radiator bank in the south-east: a framed stack of fins with coolant lines to the housing.</summary>
    private static void AtmoProcessorRadiator(Kit k)
    {
        const float x0 = 1.98f, z0 = 1.72f, w = 0.84f, d = 1.0f, h = 0.48f;
        foreach (float z in new[] { z0 + 0.1f, z0 + d - 0.1f })
        {
            k.Slab(x0 + 0.02f, z - 0.06f, w - 0.04f, 0.12f, 0.06f, Palette.Concrete);
        }

        k.Slab(x0, z0, w, d, 0.05f, Palette.HullDark, 0.06f);

        // Two finned panels leaning together in an A-frame, a ridge cap along the top.
        foreach (int side in new[] { -1, 1 })
        {
            Vector3 pc = new Vector3(x0 + (w / 2) + (side * 0.2f), 0.11f + (h / 2), z0 + (d / 2));
            Kit p = k.Group(pc, Roll(side * 0.42f));
            p.Box(Vector3.Zero, new Vector3(0.03f, h + 0.06f, d - 0.06f), Palette.HullDark);
            for (int j = 0; j < 8; j++)
            {
                float y = (-h / 2) + 0.04f + (j * (h - 0.06f) / 7);
                p.Box(new Vector3(side * 0.03f, y, 0), new Vector3(0.035f, 0.022f, d - 0.12f), Palette.Steel);
            }

            p.Box(new Vector3(side * 0.02f, 0, -(d / 2) + 0.05f), new Vector3(0.05f, h + 0.06f, 0.04f), Palette.Hull);
            p.Box(new Vector3(side * 0.02f, 0, (d / 2) - 0.05f), new Vector3(0.05f, h + 0.06f, 0.04f), Palette.Hull);
            p.Rivets(new Vector3(side * 0.05f, (-h / 2) + 0.05f, (d / 2) - 0.05f), new Vector3(side * 0.05f, (h / 2) - 0.05f, (d / 2) - 0.05f), 4, 0.022f, Palette.Steel);
        }

        float ridge = 0.11f + h + 0.01f;
        k.Box(new Vector3(x0 + (w / 2), ridge, z0 + (d / 2)), new Vector3(0.12f, 0.05f, d - 0.02f), Palette.Hull);
        k.Rivets(new Vector3(x0 + (w / 2), ridge + 0.03f, z0 + 0.08f), new Vector3(x0 + (w / 2), ridge + 0.03f, z0 + d - 0.08f), 6, 0.022f, Palette.Steel);

        // Coolant headers along the west side, into the housing.
        foreach (float y in new[] { 0.25f, 0.45f })
        {
            k.Pipe(0.035f, Palette.Steel, new Vector3(x0 + 0.04f, y, z0 + d - 0.15f), new Vector3(x0 - 0.06f, y, z0 + d - 0.15f), new Vector3(x0 - 0.06f, y, 1.95f), new Vector3(1.86f, y, 1.95f));
        }

        k.Gauge(new Vector3(x0 + 0.06f, 0.11f, z0 + d - 0.06f));
    }

    /// <summary>The weather mast in the north-west corner: a slim pole with an anemometer spinning and a beacon.</summary>
    private static void AtmoProcessorMast(Kit k, Color accent)
    {
        Vector3 b = new Vector3(0.16f, 0, 0.2f);
        const float top = 2.0f;
        k.Slab(b.X - 0.1f, b.Z - 0.1f, 0.2f, 0.2f, 0.05f, Palette.Concrete);
        k.Cyl(b + new Vector3(0, 0.05f, 0), 0.06f, 0.1f, Palette.HullDark, 0.04f, 10);
        k.Cyl(b + new Vector3(0, 0.15f, 0), 0.028f, top - 0.15f, Palette.Steel, 0.02f, 10);

        // Stays to the housing.
        k.Rod(b + new Vector3(0, 1.0f, 0), new Vector3(0.32f, 0.7f, 0.55f), 0.012f, Palette.Steel, 5);

        // Crossarm with the sensor pod and beacon.
        k.Box(b + new Vector3(0.1f, top - 0.2f, 0), new Vector3(0.28f, 0.03f, 0.03f), Palette.HullDark);
        k.Box(b + new Vector3(0.2f, top - 0.26f, 0), new Vector3(0.07f, 0.1f, 0.07f), Palette.Hull);
        k.Ball(b + new Vector3(-0.03f, top - 0.16f, 0), 0.03f, AtmoProcessorBlink(k, 0) ? Palette.Glow(accent, 3f) : Palette.Dim(Palette.Glow(accent, 3f)));

        // Anemometer: three cups turning twice per loop.
        Kit an = k.Group(b + new Vector3(0, top, 0), Yaw(k.Spin * 2));
        an.Cyl(Vector3.Zero, 0.025f, 0.05f, Palette.HullDark, -1, 8);
        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.Tau / 3;
            Vector3 tip = new Vector3(Mathf.Cos(a) * 0.14f, 0.035f, Mathf.Sin(a) * 0.14f);
            an.Rod(new Vector3(0, 0.035f, 0), tip, 0.008f, Palette.Steel, 4);
            an.Ball(tip, 0.035f, Palette.Hull);
        }
    }

    /// <summary>The power entry: a junction cabinet in the north-east with a cable loom to the housing.</summary>
    private static void AtmoProcessorPower(Kit k)
    {
        Vector3 b = new Vector3(2.72f, 0, 0.2f);
        k.Slab(b.X - 0.12f, b.Z - 0.08f, 0.24f, 0.16f, 0.04f, Palette.Concrete);
        k.Slab(b.X - 0.1f, b.Z - 0.06f, 0.2f, 0.12f, 0.32f, Palette.HullDark, 0.04f);
        k.Slab(b.X - 0.11f, b.Z - 0.07f, 0.22f, 0.14f, 0.03f, Palette.Hull, 0.36f);
        k.Box(new Vector3(b.X, 0.22f, b.Z + 0.065f), new Vector3(0.14f, 0.2f, 0.01f), Palette.Hull);
        k.Rivets(new Vector3(b.X - 0.06f, 0.33f, b.Z + 0.07f), new Vector3(b.X + 0.06f, 0.33f, b.Z + 0.07f), 2, 0.022f, Palette.Steel);
        k.Cable(new Vector3(b.X - 0.1f, 0.3f, b.Z), new Vector3(1.86f, 0.6f, 0.62f), 0.12f, Palette.Rubber);
        k.Cable(new Vector3(b.X - 0.1f, 0.24f, b.Z + 0.03f), new Vector3(1.86f, 0.5f, 0.66f), 0.1f, Palette.Rubber);
    }
}
