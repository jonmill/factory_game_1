using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Plasma Smelter: a horizontal glass containment tube pinched by copper coils, a capacitor tower feeding it, ingots cast to the north.</summary>
    private static ModelDef PlasmaSmelterModel => new("plasma-smelter", 2, 2, 2.0f, PlasmaSmelterBuild, Frames: 16, Fps: 12, Glows: true, Reach: 1.4f, Puffs: [(new Vector3(1.5f, 0.85f, 1.7f), Emit.Vapor), (new Vector3(0.9f, 0.3f, 0.66f), Emit.Sparks)]);

    /// <summary>Height of the containment tube's axis.</summary>
    private const float PlasmaSmelterY = 0.66f;

    /// <summary>Depth (z) of the containment tube's axis.</summary>
    private const float PlasmaSmelterZ = 1.02f;

    /// <summary>West and east ends of the glass tube.</summary>
    private const float PlasmaSmelterX0 = 0.34f, PlasmaSmelterX1 = 1.5f;

    /// <summary>Where the coil packs sit along the tube.</summary>
    private static readonly float[] _plasmaSmelterCoils = [0.6f, 0.92f, 1.24f];

    /// <summary>Stellar dark hull: deep warm grey composite, worn pale at the edges.</summary>
    private static Material PlasmaSmelterHull => Palette.Weathered(new Color(0.2f, 0.185f, 0.17f), 0.5f, 0.4f, rust: 0.04f, grime: 0.45f, streaks: 0.35f, wear: 0.75f, panel: 0.5f, wearColor: new Color(0.7f, 0.68f, 0.64f));

    /// <summary>Polished steel for flanges, rails and the tower's crown.</summary>
    private static Material PlasmaSmelterPolished => Palette.Weathered(new Color(0.84f, 0.82f, 0.78f), 0.6f, 0.25f, rust: 0f, grime: 0.15f, streaks: 0.1f, wear: 0.6f);

    /// <summary>Flat black for holes and screens.</summary>
    private static Material PlasmaSmelterBlack => Palette.Paint(new Color(0.04f, 0.035f, 0.035f), 0, 1);

    /// <summary>A point on the tube's axis.</summary>
    private static Vector3 PlasmaSmelterAxis(float x) => new Vector3(x, PlasmaSmelterY, PlasmaSmelterZ);

    /// <summary>How hard coil <paramref name="i"/> is driven this frame: a pulse runs east to west twice a loop.</summary>
    private static float PlasmaSmelterPulse(Kit k, int i) => Mathf.Snapped(0.5f + (0.5f * Mathf.Cos((k.Spin * 2) + (i * 1.3f))), 0.25f);

    private static void PlasmaSmelterBuild(Kit k, Color accent)
    {
        PlasmaSmelterSaddles(k);
        PlasmaSmelterTube(k, accent);
        PlasmaSmelterEnds(k);
        PlasmaSmelterTower(k, accent);
        PlasmaSmelterCasting(k);
        PlasmaSmelterRadiator(k);
        PlasmaSmelterCabinet(k, accent);
    }

    /// <summary>Two heavy saddles on concrete footings carrying the tube.</summary>
    private static void PlasmaSmelterSaddles(Kit k)
    {
        foreach (float x in new[] { 0.64f, 1.2f })
        {
            k.Slab(x - 0.1f, PlasmaSmelterZ - 0.36f, 0.2f, 0.72f, 0.06f, Palette.Concrete);
            k.Box(new Vector3(x, 0.08f, PlasmaSmelterZ), new Vector3(0.14f, 0.05f, 0.66f), Palette.DarkIron);
            k.Box(new Vector3(x, 0.26f, PlasmaSmelterZ), new Vector3(0.1f, 0.32f, 0.5f), PlasmaSmelterHull);
            foreach (float s in new[] { -1f, 1f })
            {
                // Gussets flaring out to the feet, and anchor bolts.
                k.Box(new Vector3(x, 0.2f, PlasmaSmelterZ + (s * 0.27f)), new Vector3(0.06f, 0.2f, 0.08f), PlasmaSmelterHull, Pitch(s * 0.5f));
                k.Cyl(new Vector3(x - 0.05f, 0.06f, PlasmaSmelterZ + (s * 0.3f)), 0.022f, 0.03f, Palette.Steel, -1, 6);
                k.Cyl(new Vector3(x + 0.05f, 0.06f, PlasmaSmelterZ + (s * 0.3f)), 0.022f, 0.03f, Palette.Steel, -1, 6);
            }

            k.Rivets(new Vector3(x + 0.052f, 0.36f, PlasmaSmelterZ - 0.18f), new Vector3(x + 0.052f, 0.36f, PlasmaSmelterZ + 0.18f), 4, 0.022f, Palette.Steel);
        }
    }

    /// <summary>The glass tube with the plasma rope inside, pinched by copper coil packs on clamps.</summary>
    private static void PlasmaSmelterTube(Kit k, Color accent)
    {
        Vector3 a = PlasmaSmelterAxis(PlasmaSmelterX0), b = PlasmaSmelterAxis(PlasmaSmelterX1);
        Color hot = new Color(0.94f, 0.86f, 1f);

        // The plasma: a white-violet core and a twisted double helix of filaments turning round it once a loop.
        k.Rod(a, b, 0.065f, Palette.Glow(hot, 2.2f), 12);
        for (int s = 0; s < 2; s++)
        {
            for (int i = 0; i < 16; i++)
            {
                float t = (i + 0.5f) / 16f;
                float ang = (t * Mathf.Tau * 2) + k.Spin + (s * Mathf.Pi);
                float r = 0.11f + (0.03f * Mathf.Sin((t * Mathf.Tau * 3) - (k.Spin * 2)));
                Vector3 p = a.Lerp(b, t) + new Vector3(0, Mathf.Sin(ang) * r, Mathf.Cos(ang) * r);
                k.Ball(p, 0.05f, Palette.Glow(accent, 1.6f));
            }
        }

        k.Rod(a, b, 0.24f, Palette.ClearGlass, 24);

        // Coil packs: four tight copper windings each, a dark clamp band, a pulse lamp on the clamp.
        for (int i = 0; i < _plasmaSmelterCoils.Length; i++)
        {
            Vector3 c = PlasmaSmelterAxis(_plasmaSmelterCoils[i]);
            for (int w = 0; w < 4; w++)
            {
                k.Ring(c + new Vector3(-0.06f + (w * 0.04f), 0, 0), 0.245f, 0.3f, Palette.Copper, Roll(Mathf.Pi / 2));
            }

            k.Ring(c, 0.27f, 0.33f, PlasmaSmelterHull, Roll(Mathf.Pi / 2));
            k.Box(c + new Vector3(0, 0.3f, 0), new Vector3(0.12f, 0.06f, 0.14f), PlasmaSmelterHull);
            k.Box(c + new Vector3(0, 0.335f, 0), new Vector3(0.14f, 0.02f, 0.05f), PlasmaSmelterPolished);
            k.Ball(c + new Vector3(0, 0.3f, 0.075f), 0.026f, Palette.Glow(accent, 0.6f + (3f * PlasmaSmelterPulse(k, i))));
            k.Rivets(c + new Vector3(-0.045f, 0.28f, 0.072f), c + new Vector3(0.045f, 0.28f, 0.072f), 2, 0.022f, Palette.Steel);
        }

        // Steel tie rods along the tube between the flanges, holding the coils square.
        foreach ((float dy, float dz) in new[] { (0.21f, -0.21f), (-0.21f, 0.21f), (0.21f, 0.21f) })
        {
            k.Rod(a + new Vector3(0, dy, dz), b + new Vector3(0, dy, dz), 0.014f, PlasmaSmelterPolished, 6);
        }

        // Two copper bus bars from the tower westward over the tube, dropping into each clamp.
        float by = PlasmaSmelterY + 0.46f;
        foreach (float dz in new[] { -0.05f, 0.05f })
        {
            k.Rod(new Vector3(_plasmaSmelterCoils[0] - 0.04f, by, PlasmaSmelterZ + dz), new Vector3(1.62f, by, PlasmaSmelterZ + dz), 0.022f, Palette.Copper, 8);
        }

        foreach (float x in _plasmaSmelterCoils)
        {
            k.Box(new Vector3(x, by - 0.06f, PlasmaSmelterZ), new Vector3(0.05f, 0.1f, 0.16f), Palette.DarkIron);
            k.Box(new Vector3(x, by + 0.03f, PlasmaSmelterZ), new Vector3(0.04f, 0.03f, 0.16f), PlasmaSmelterPolished);
        }

        k.Light(new Vector3(0.92f, 0.25f, 1.5f), accent, 1.1f, 0.6f);
    }

    /// <summary>The torch-and-feed head at the west end: a chamfered housing with the ore hopper on its roof.</summary>
    private static void PlasmaSmelterEnds(Kit k)
    {
        Material hull = PlasmaSmelterHull;

        // Flanges where the tube meets each end, bolted round.
        foreach ((float x, float dir) in new[] { (PlasmaSmelterX0, -1f), (PlasmaSmelterX1, 1f) })
        {
            k.Rod(PlasmaSmelterAxis(x - (dir * 0.02f)), PlasmaSmelterAxis(x + (dir * 0.06f)), 0.3f, PlasmaSmelterPolished, 28);
            for (int i = 0; i < 12; i++)
            {
                float ang = i * Mathf.Tau / 12;
                k.Ball(PlasmaSmelterAxis(x - (dir * 0.03f)) + new Vector3(0, Mathf.Sin(ang) * 0.26f, Mathf.Cos(ang) * 0.26f), 0.022f, Palette.DarkIron);
            }
        }

        // Head housing on a concrete footing, a hatch and a hazard plate on its south face.
        k.Slab(0.03f, PlasmaSmelterZ - 0.33f, 0.3f, 0.66f, 0.04f, Palette.Concrete);
        k.Bevel(0.06f, PlasmaSmelterZ - 0.3f, 0.24f, 0.6f, 0.86f, 0.05f, hull, 0.04f);
        k.Slab(0.04f, PlasmaSmelterZ - 0.32f, 0.28f, 0.64f, 0.035f, Palette.DarkIron, 0.9f);
        k.Rivets(new Vector3(0.09f, 0.88f, PlasmaSmelterZ + 0.305f), new Vector3(0.27f, 0.88f, PlasmaSmelterZ + 0.305f), 4, 0.022f, Palette.Steel);

        Vector3 hatch = new Vector3(0.18f, 0.46f, PlasmaSmelterZ + 0.305f);
        k.Box(hatch, new Vector3(0.16f, 0.34f, 0.02f), Palette.DarkIron);
        k.Box(hatch + new Vector3(0.05f, 0, 0.015f), new Vector3(0.022f, 0.1f, 0.022f), PlasmaSmelterPolished);
        k.Rivets(hatch + new Vector3(-0.06f, 0.15f, 0.012f), hatch + new Vector3(-0.06f, -0.15f, 0.012f), 4, 0.022f, Palette.Steel);
        k.Box(new Vector3(0.18f, 0.74f, PlasmaSmelterZ + 0.305f), new Vector3(0.16f, 0.06f, 0.02f), Palette.Hazard);

        // Hopper: a faceted funnel on the roof, ore heaped inside, braced to the housing.
        Vector3 h = new Vector3(0.18f, 0.935f, PlasmaSmelterZ - 0.04f);
        k.Cyl(h, 0.08f, 0.1f, Palette.DarkIron, -1, 12);
        k.Cyl(h + new Vector3(0, 0.1f, 0), 0.08f, 0.26f, Palette.Iron, 0.2f, 8);
        k.Cyl(h + new Vector3(0, 0.36f, 0), 0.215f, 0.04f, PlasmaSmelterPolished, -1, 8);
        k.Cyl(h + new Vector3(0, 0.38f, 0), 0.18f, 0.02f, Palette.Paint(new Color(0.3f, 0.22f, 0.17f), 0.1f, 0.9f), -1, 8);
        for (int i = 0; i < 8; i++)
        {
            float ang = i * 2.4f;
            float r = 0.03f + (i % 3 * 0.05f);
            k.Ball(h + new Vector3(Mathf.Cos(ang) * r, 0.4f, Mathf.Sin(ang) * r), 0.035f, i % 2 == 0 ? Palette.Rust : Palette.Iron);
        }

        foreach (float s in new[] { -1f, 1f })
        {
            k.Rod(h + new Vector3(0, 0.36f, s * 0.19f), new Vector3(h.X, 0.93f, h.Z + (s * 0.22f)), 0.016f, Palette.DarkIron, 6);
        }

        // The torch injector: a stepped copper collar from the housing into the tube's west flange.
        for (int i = 0; i < 3; i++)
        {
            k.Rod(PlasmaSmelterAxis(0.29f + (i * 0.012f)), PlasmaSmelterAxis(0.302f + (i * 0.012f)), 0.33f - (i * 0.015f), Palette.Copper, 24);
        }
    }

    /// <summary>The coil driver tower on the east end (copper coil stack, polished crown, discharge spark) and its capacitor rack to the north.</summary>
    private static void PlasmaSmelterTower(Kit k, Color accent)
    {
        Vector3 t = new Vector3(1.74f, 0, PlasmaSmelterZ);
        k.Slab(t.X - 0.2f, t.Z - 0.24f, 0.42f, 0.48f, 0.05f, Palette.Concrete);
        k.Bevel(t.X - 0.17f, t.Z - 0.2f, 0.34f, 0.4f, 0.62f, 0.06f, PlasmaSmelterHull, 0.05f);
        k.Slab(t.X - 0.19f, t.Z - 0.22f, 0.38f, 0.44f, 0.03f, Palette.DarkIron, 0.67f);
        k.Rivets(new Vector3(t.X - 0.12f, 0.6f, t.Z + 0.205f), new Vector3(t.X + 0.12f, 0.6f, t.Z + 0.205f), 4, 0.022f, Palette.Steel);
        k.Vent(new Vector3(t.X, 0.34f, t.Z + 0.205f), 0.22f, 0.22f, Vector3.Back, Palette.DarkIron);

        // The coil stack: copper discs separated by dark insulating fins, tapering upward.
        float y = 0.7f;
        for (int i = 0; i < 8; i++)
        {
            float r = 0.12f - (i * 0.006f);
            k.Cyl(new Vector3(t.X, y, t.Z), r + 0.035f, 0.025f, PlasmaSmelterHull, -1, 20);
            k.Cyl(new Vector3(t.X, y + 0.025f, t.Z), r, 0.085f, Palette.Copper, -1, 20);
            y += 0.11f;
        }

        k.Cyl(new Vector3(t.X, y, t.Z), 0.04f, 0.1f, PlasmaSmelterPolished, -1, 10);
        k.Ring(new Vector3(t.X, y + 0.12f, t.Z), 0.09f, 0.17f, PlasmaSmelterPolished);
        k.Ball(new Vector3(t.X, y + 0.14f, t.Z), 0.065f, PlasmaSmelterPolished);

        // Four tie rods brace the stack to the plinth.
        foreach ((float dx, float dz) in new[] { (-0.14f, -0.16f), (0.14f, -0.16f), (-0.14f, 0.16f), (0.14f, 0.16f) })
        {
            k.Rod(new Vector3(t.X + dx, 0.69f, t.Z + dz), new Vector3(t.X + (dx * 0.35f), y, t.Z + (dz * 0.35f)), 0.012f, Palette.Steel, 6);
        }

        // A discharge arc off the crown's ring, flashing on a 5-frame beat.
        int frame = (int)(k.Phase * 16);
        if (frame % 5 < 2)
        {
            float ang = frame * 1.9f;
            Vector3 from = new Vector3(t.X + (Mathf.Cos(ang) * 0.17f), y + 0.12f, t.Z + (Mathf.Sin(ang) * 0.17f));
            Vector3 to = from + new Vector3(Mathf.Cos(ang) * 0.1f, 0.08f, Mathf.Sin(ang) * 0.1f);
            k.Rod(from, to, 0.016f, Palette.Glow(new Color(0.9f, 0.85f, 1f), 4f), 6);
            k.Ball(to, 0.028f, Palette.Glow(accent, 3f));
        }

        // The bus bars' standoff off the stack.
        k.Box(new Vector3(t.X - 0.13f, PlasmaSmelterY + 0.42f, t.Z), new Vector3(0.08f, 0.12f, 0.18f), PlasmaSmelterHull);

        // Capacitor rack at the north-east: three cans on a skid, polished terminal caps, cables to the tower.
        k.Slab(1.28f, 0.1f, 0.64f, 0.34f, 0.04f, Palette.Concrete);
        k.Slab(1.3f, 0.12f, 0.6f, 0.3f, 0.05f, Palette.DarkIron, 0.04f);
        for (int i = 0; i < 3; i++)
        {
            Vector3 can = new Vector3(1.4f + (i * 0.2f), 0.09f, 0.27f);
            k.Cyl(can, 0.085f, 0.36f, PlasmaSmelterHull, -1, 16);
            k.Cyl(can + new Vector3(0, 0.12f, 0), 0.09f, 0.025f, Palette.DarkIron, -1, 16);
            k.Cyl(can + new Vector3(0, 0.36f, 0), 0.075f, 0.03f, PlasmaSmelterPolished, -1, 16);
            k.Cyl(can + new Vector3(0, 0.39f, 0), 0.025f, 0.05f, Palette.Copper, -1, 8);
            k.Cable(can + new Vector3(0, 0.44f, 0), new Vector3(t.X - 0.05f + (i * 0.05f), 0.6f, t.Z - 0.2f), 0.1f, Palette.Rubber);
        }

        k.Box(new Vector3(1.6f, 0.22f, 0.43f), new Vector3(0.18f, 0.08f, 0.02f), Palette.Hazard);

        // Grid feed: a cable out of the ground into the rack.
        k.Cyl(new Vector3(1.94f, 0, 0.1f), 0.05f, 0.04f, Palette.Concrete, -1, 8);
        k.Pipe(0.03f, Palette.Rubber, new Vector3(1.94f, 0.04f, 0.1f), new Vector3(1.94f, 0.2f, 0.1f), new Vector3(1.88f, 0.2f, 0.2f));
    }

    /// <summary>The tap under the tube and the casting trough running north into the ingot moulds.</summary>
    private static void PlasmaSmelterCasting(Kit k)
    {
        Color molten = new Color(1f, 0.55f, 0.18f);

        // Tap nozzle under the tube's belly.
        Vector3 tap = new Vector3(0.92f, PlasmaSmelterY - 0.24f, PlasmaSmelterZ - 0.1f);
        k.Cyl(tap - new Vector3(0, 0.1f, 0), 0.06f, 0.12f, Palette.DarkIron, 0.08f, 12);
        float swell = 0.02f + (0.008f * (0.5f + (0.5f * Mathf.Sin(k.Spin * 4))));
        k.Cyl(new Vector3(tap.X, 0.24f, tap.Z), swell, tap.Y - 0.34f, Palette.Glow(new Color(1f, 0.75f, 0.35f), 3.4f), swell * 0.8f, 8);

        // The trough, sloping north-west down to the moulds, molten metal running in it.
        Vector3 from = new Vector3(0.92f, 0.24f, PlasmaSmelterZ - 0.1f), to = new Vector3(0.62f, 0.2f, 0.42f);
        Basis along = Basis.LookingAt(to - from, Vector3.Up);
        Vector3 mid = (from + to) / 2;
        k.Box(mid, new Vector3(0.1f, 0.05f, from.DistanceTo(to) + 0.06f), Palette.DarkIron, along);
        k.Box(mid + new Vector3(0, 0.03f, 0), new Vector3(0.05f, 0.02f, from.DistanceTo(to)), Palette.Glow(molten, 3f), along);
        k.Rod(new Vector3(0.88f, 0.04f, 0.78f), new Vector3(0.88f, 0.2f, 0.78f), 0.016f, Palette.DarkIron, 6);
        k.Rod(new Vector3(0.68f, 0.04f, 0.5f), new Vector3(0.68f, 0.17f, 0.5f), 0.016f, Palette.DarkIron, 6);

        // Mould tray on legs at the north face: three moulds, the newest still glowing.
        k.Slab(0.18f, 0.06f, 0.6f, 0.34f, 0.08f, Palette.DarkIron, 0.1f);
        foreach ((float x, float z) in new[] { (0.21f, 0.09f), (0.75f, 0.09f), (0.21f, 0.37f), (0.75f, 0.37f) })
        {
            k.Cyl(new Vector3(x, 0, z), 0.022f, 0.1f, Palette.Steel, -1, 6);
        }

        for (int i = 0; i < 3; i++)
        {
            float x = 0.3f + (i * 0.18f);
            k.Slab(x - 0.07f, 0.1f, 0.14f, 0.26f, 0.03f, PlasmaSmelterBlack, 0.18f);
            Material ingot = i switch
            {
                2 => Palette.Glow(molten, 2.6f),
                1 => Palette.Glow(new Color(0.75f, 0.25f, 0.08f), 1.6f),
                _ => PlasmaSmelterPolished,
            };
            k.Slab(x - 0.055f, 0.12f, 0.11f, 0.22f, 0.025f, ingot, 0.19f);
        }

        k.Rivets(new Vector3(0.22f, 0.15f, 0.402f), new Vector3(0.74f, 0.15f, 0.402f), 5, 0.022f, Palette.Steel);
        k.Light(new Vector3(0.66f, 0.45f, 0.5f), _fire, 1.0f, 0.9f);
    }

    /// <summary>The coil coolant radiator on the south-east: fins in a frame, a fan on top, pipes up to the coils.</summary>
    private static void PlasmaSmelterRadiator(Kit k)
    {
        const float x = 1.12f, z = 1.52f, w = 0.78f, d = 0.38f, h = 0.5f;
        foreach ((float fx, float fz) in new[] { (x, z), (x + w, z), (x, z + d), (x + w, z + d) })
        {
            k.Cyl(new Vector3(fx, 0, fz), 0.035f, 0.05f, Palette.Concrete, -1, 6);
            k.Box(new Vector3(fx, h / 2, fz), new Vector3(0.045f, h, 0.045f), PlasmaSmelterHull);
        }

        Material fin = Palette.Weathered(new Color(0.26f, 0.25f, 0.235f), 0.6f, 0.4f, rust: 0.05f, grime: 0.4f, streaks: 0.3f, wear: 0.6f);
        for (int i = 0; i < 12; i++)
        {
            k.Box(new Vector3(x + 0.05f + (i * 0.062f), 0.29f, z + (d / 2)), new Vector3(0.022f, 0.34f, d - 0.04f), fin);
        }

        foreach (float y in new[] { 0.1f, h })
        {
            k.Box(new Vector3(x + (w / 2), y, z), new Vector3(w, 0.04f, 0.04f), PlasmaSmelterHull);
            k.Box(new Vector3(x + (w / 2), y, z + d), new Vector3(w, 0.04f, 0.04f), PlasmaSmelterHull);
        }

        k.Rivets(new Vector3(x + 0.06f, h, z + d + 0.022f), new Vector3(x + w - 0.06f, h, z + d + 0.022f), 7, 0.022f, Palette.Steel);

        // A deck plate over the fins, the fan shroud on it, four blades turning once a loop.
        k.Slab(x - 0.02f, z - 0.02f, w + 0.04f, d + 0.04f, 0.03f, PlasmaSmelterHull, h + 0.02f);
        k.Rivets(new Vector3(x + 0.02f, h + 0.05f, z + 0.02f), new Vector3(x + 0.02f, h + 0.05f, z + d - 0.02f), 3, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(x + w - 0.02f, h + 0.05f, z + 0.02f), new Vector3(x + w - 0.02f, h + 0.05f, z + d - 0.02f), 3, 0.022f, Palette.Steel);
        Vector3 fan = new Vector3(1.5f, h + 0.05f, z + (d / 2));
        k.Cyl(fan, 0.17f, 0.07f, PlasmaSmelterHull, 0.17f, 20);
        k.Cyl(fan + new Vector3(0, 0.01f, 0), 0.15f, 0.07f, PlasmaSmelterBlack, -1, 20);
        Kit rotor = k.Group(fan + new Vector3(0, 0.06f, 0), Yaw(-k.Spin));
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            rotor.Box(new Vector3(Mathf.Cos(a) * 0.075f, 0, Mathf.Sin(a) * 0.075f), new Vector3(0.12f, 0.012f, 0.05f), PlasmaSmelterPolished, Yaw(-a) * Pitch(0.4f));
        }

        rotor.Cyl(new Vector3(0, -0.01f, 0), 0.035f, 0.03f, Palette.DarkIron, -1, 10);
        k.Rod(fan + new Vector3(-0.17f, 0.08f, 0), fan + new Vector3(0.17f, 0.08f, 0), 0.01f, Palette.Steel, 4);

        // Coolant pipes up to the coils.
        Material coolant = Palette.Paint(new Color(0.22f, 0.3f, 0.34f), 0.3f, 0.5f);
        k.Pipe(0.03f, coolant, new Vector3(1.2f, 0.35f, z + 0.02f), new Vector3(1.2f, 0.35f, PlasmaSmelterZ + 0.36f), new Vector3(1.2f, PlasmaSmelterY + 0.1f, PlasmaSmelterZ + 0.36f), new Vector3(1.2f, PlasmaSmelterY + 0.1f, PlasmaSmelterZ + 0.3f));
        k.Pipe(0.03f, coolant, new Vector3(1.82f, 0.35f, z + 0.02f), new Vector3(1.82f, 0.35f, PlasmaSmelterZ + 0.3f));
        k.Valve(new Vector3(1.2f, 0.42f, 1.44f), Palette.Oxide);
    }

    /// <summary>The operator cabinet at the south-west: a slanted screen in the building's colour, lamps, a gauge.</summary>
    private static void PlasmaSmelterCabinet(Kit k, Color accent)
    {
        const float x = 0.06f, z = 1.5f, w = 0.42f, d = 0.34f;
        k.Slab(x - 0.02f, z - 0.02f, w + 0.04f, d + 0.04f, 0.04f, Palette.Concrete);
        k.Bevel(x, z, w, d, 0.5f, 0.04f, PlasmaSmelterHull, 0.04f);
        k.Box(new Vector3(x + (w / 2), 0.58f, z + (d / 2) + 0.02f), new Vector3(w, 0.05f, d - 0.04f), PlasmaSmelterHull, Pitch(0.45f));
        Vector3 scr = new Vector3(x + (w / 2), 0.6f, z + (d / 2) + 0.04f);
        k.Box(scr, new Vector3(w - 0.1f, 0.02f, d - 0.14f), Palette.Glow(accent.Darkened(0.65f), 1f), Pitch(0.45f));
        int frame = (int)(k.Phase * 16);
        for (int i = 0; i < 4; i++)
        {
            float bh = 0.04f + (0.05f * PlasmaSmelterPulse(k, i));
            k.Box(scr + new Vector3(-0.1f + (i * 0.06f), 0.012f, 0), new Vector3(0.035f, 0.012f, bh), Palette.Glow(accent, 2.6f), Pitch(0.45f));
        }

        k.Box(new Vector3(x + (w / 2), 0.28f, z + d + 0.005f), new Vector3(w - 0.08f, 0.3f, 0.01f), Palette.DarkIron);
        k.Rivets(new Vector3(x + 0.06f, 0.46f, z + d + 0.01f), new Vector3(x + w - 0.06f, 0.46f, z + d + 0.01f), 4, 0.022f, Palette.Steel);
        for (int i = 0; i < 3; i++)
        {
            bool lit = i == 2 ? frame % 8 < 6 : i != frame / 3 % 3;
            k.Cyl(new Vector3(x + 0.12f + (i * 0.09f), 0.36f, z + d), 0.024f, 0.02f, Palette.Glow(i == 2 ? new Color(0.4f, 1f, 0.45f) : accent, lit ? 3f : 0.6f), -1, 10);
        }

        k.Gauge(new Vector3(x + 0.33f, 0.2f, z + d + 0.04f));
        k.Cable(new Vector3(x + w, 0.3f, z + 0.1f), new Vector3(0.64f, 0.3f, PlasmaSmelterZ + 0.3f), 0.08f, Palette.Rubber);
    }
}
