using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    private const int RailStopFrames = 12;

    /// <summary>The Rail Stop: a trackside loading platform with a tally hut, a refuelling crane over the rail and a signal mast.</summary>
    private static ModelDef RailStopModel => new("rail-stop", 1, 1, 1.45f, RailStopBuild, Frames: RailStopFrames, Fps: 8, Turns: true, Glows: true, Reach: 0.7f, Overhang: 0.2f);

    private static void RailStopBuild(Kit k, Color accent)
    {
        int frame = Mathf.RoundToInt(k.Phase * RailStopFrames) % RailStopFrames;
        Material paint = Palette.Weathered(new Color(0.36f, 0.33f, 0.28f), 0.3f, 0.5f, rust: 0.35f, grime: 0.55f, streaks: 0.5f, wear: 0.7f, panel: 0.6f);

        // --- The loading platform along the north (track) edge: footings, girder legs, timber deck. ---
        const float deckY = 0.2f;
        const float px = 0.05f, pz = 0.04f, pw = 0.62f, pd = 0.5f;
        foreach (float x in new[] { px + 0.06f, px + pw - 0.06f })
        {
            foreach (float z in new[] { pz + 0.07f, pz + pd - 0.07f })
            {
                k.Slab(x - 0.05f, z - 0.05f, 0.1f, 0.1f, 0.05f, Palette.Concrete);
                k.Cyl(new Vector3(x, 0.05f, z), 0.028f, deckY - 0.09f, Palette.DarkIron, -1, 8);
                k.BoltCircle(new Vector3(x, 0.05f, z), 0.04f, 4, Palette.Steel);
            }
        }

        // Girder stringers under the deck and cross bracing on the visible south face.
        foreach (float z in new[] { pz + 0.07f, pz + pd - 0.07f })
        {
            k.Box(new Vector3(px + (pw / 2), deckY - 0.065f, z), new Vector3(pw - 0.02f, 0.05f, 0.04f), Palette.Oxide);
            k.Rivets(new Vector3(px + 0.04f, deckY - 0.065f, z + 0.022f), new Vector3(px + pw - 0.04f, deckY - 0.065f, z + 0.022f), 6, 0.022f, RailStopBright);
        }

        k.Rod(new Vector3(px + 0.06f, 0.06f, pz + pd - 0.06f), new Vector3(px + pw - 0.06f, deckY - 0.09f, pz + pd - 0.06f), 0.012f, Palette.DarkIron, 5);

        // The deck planks, the steel nosing and hazard edge over the rail.
        k.Slab(px, pz, pw, pd, 0.045f, Palette.Timber, deckY - 0.04f);
        k.Slab(px - 0.01f, pz - 0.01f, pw + 0.02f, 0.05f, 0.05f, Palette.Hazard, deckY - 0.04f);
        k.Rivets(new Vector3(px + 0.03f, deckY + 0.012f, pz + 0.015f), new Vector3(px + pw - 0.03f, deckY + 0.012f, pz + 0.015f), 7, 0.022f, RailStopBright);
        k.Slab(px - 0.01f, pz + pd - 0.03f, pw + 0.02f, 0.03f, 0.06f, RailStopBright, deckY - 0.05f);

        // A steel handrail along the west end of the deck, rubbed bright.
        foreach (float z in new[] { pz + 0.22f, pz + pd - 0.04f })
        {
            k.Rod(new Vector3(px + 0.02f, deckY, z), new Vector3(px + 0.02f, deckY + 0.2f, z), 0.012f, RailStopBright, 6);
        }

        k.Rod(new Vector3(px + 0.02f, deckY + 0.2f, pz + 0.22f), new Vector3(px + 0.02f, deckY + 0.2f, pz + pd - 0.04f), 0.014f, RailStopBright, 6);
        k.Rod(new Vector3(px + 0.02f, deckY + 0.1f, pz + 0.22f), new Vector3(px + 0.02f, deckY + 0.1f, pz + pd - 0.04f), 0.01f, RailStopBright, 6);

        // Rubber buffer pads on the track face.
        foreach (float x in new[] { px + 0.1f, px + pw - 0.1f })
        {
            k.Box(new Vector3(x, deckY - 0.08f, pz - 0.02f), new Vector3(0.08f, 0.06f, 0.04f), Palette.Rubber);
        }

        // Steps down off the deck at the south-west.
        for (int i = 0; i < 3; i++)
        {
            float y = deckY - 0.05f - (i * 0.05f);
            k.Slab(px + 0.12f, pz + pd + (i * 0.05f), 0.16f, 0.05f, 0.025f, RailStopBright, y - 0.02f);
        }

        k.Rod(new Vector3(px + 0.12f, 0.02f, pz + pd + 0.14f), new Vector3(px + 0.12f, deckY, pz + pd), 0.012f, Palette.DarkIron, 5);
        k.Rod(new Vector3(px + 0.28f, 0.02f, pz + pd + 0.14f), new Vector3(px + 0.28f, deckY, pz + pd), 0.012f, Palette.DarkIron, 5);

        // --- Cargo waiting on the deck: two crates and a drum. ---
        k.Box(new Vector3(0.22f, deckY + 0.065f, 0.17f), new Vector3(0.13f, 0.13f, 0.13f), Palette.Timber, new Basis(Vector3.Up, 0.15f));
        k.Box(new Vector3(0.22f, deckY + 0.065f, 0.17f), new Vector3(0.14f, 0.025f, 0.14f), Palette.DarkIron, new Basis(Vector3.Up, 0.15f));
        k.Box(new Vector3(0.21f, deckY + 0.17f, 0.16f), new Vector3(0.09f, 0.08f, 0.09f), Palette.Timber, new Basis(Vector3.Up, -0.3f));
        k.Box(new Vector3(0.38f, deckY + 0.05f, 0.14f), new Vector3(0.12f, 0.1f, 0.09f), paint);
        k.Rivets(new Vector3(0.33f, deckY + 0.1f, 0.186f), new Vector3(0.43f, deckY + 0.1f, 0.186f), 3, 0.022f, RailStopBright);
        k.Cyl(new Vector3(0.53f, deckY, 0.15f), 0.055f, 0.13f, Palette.Rust, -1, 16);
        k.Ring(new Vector3(0.53f, deckY + 0.04f, 0.15f), 0.05f, 0.062f, Palette.DarkIron);
        k.Ring(new Vector3(0.53f, deckY + 0.1f, 0.15f), 0.05f, 0.062f, Palette.DarkIron);

        // --- The tally hut on the south-east of the deck. ---
        const float hx = 0.35f, hz = 0.3f, hw = 0.3f, hd = 0.24f, hh = 0.3f;
        Material walls = Palette.Weathered(new Color(0.58f, 0.55f, 0.49f), 0.25f, 0.5f, rust: 0.3f, grime: 0.6f, streaks: 0.6f, wear: 0.6f, panel: 0.8f);
        k.Bevel(hx, hz, hw, hd, hh, 0.02f, walls, deckY);
        k.Slab(hx - 0.005f, hz - 0.005f, hw + 0.01f, hd + 0.01f, 0.05f, Palette.Oxide, deckY);
        k.Box(new Vector3(hx + (hw / 2), deckY + hh + 0.02f, hz + (hd / 2) + 0.01f), new Vector3(hw + 0.08f, 0.035f, hd + 0.1f), Palette.Iron, new Basis(Vector3.Right, -0.12f));
        Basis roofTilt = new Basis(Vector3.Right, -0.12f);
        for (int i = 0; i < 6; i++)
        {
            float rx = hx - 0.02f + (i * (hw + 0.04f) / 5f);
            Vector3 mid = new Vector3(rx, deckY + hh + 0.04f, hz + (hd / 2) + 0.01f);
            k.Box(mid - new Vector3(0, 0.008f, 0), new Vector3(0.022f, 0.014f, hd + 0.09f), i % 2 == 0 ? Palette.Steel : Palette.DarkIron, roofTilt);
        }

        k.Rivets(new Vector3(hx - 0.02f, deckY + hh + 0.03f, hz + hd + 0.05f), new Vector3(hx + hw + 0.02f, deckY + hh + 0.03f, hz + hd + 0.05f), 6, 0.022f, RailStopBright);
        k.Rivets(new Vector3(hx + hw + 0.005f, deckY + 0.04f, hz + 0.03f), new Vector3(hx + hw + 0.005f, deckY + 0.04f, hz + hd - 0.03f), 4, 0.022f, RailStopBright);

        // Lit window on the south face and a door on the east.
        k.Box(new Vector3(hx + 0.1f, deckY + 0.18f, hz + hd + 0.003f), new Vector3(0.11f, 0.08f, 0.012f), Palette.DarkIron);
        k.Box(new Vector3(hx + 0.1f, deckY + 0.18f, hz + hd + 0.008f), new Vector3(0.085f, 0.06f, 0.01f), Palette.Glow(new Color(1f, 0.72f, 0.4f), 1.6f));
        k.Box(new Vector3(hx + 0.1f, deckY + 0.18f, hz + hd + 0.014f), new Vector3(0.012f, 0.06f, 0.01f), Palette.DarkIron);
        k.Light(new Vector3(hx + 0.1f, deckY + 0.18f, hz + hd + 0.08f), new Color(1f, 0.7f, 0.4f), 0.45f, 0.5f);
        k.Box(new Vector3(hx + 0.23f, deckY + 0.11f, hz + hd + 0.006f), new Vector3(0.08f, 0.2f, 0.014f), paint);
        k.Ball(new Vector3(hx + 0.205f, deckY + 0.11f, hz + hd + 0.016f), 0.012f, Palette.Steel);

        // Stovepipe and a rotating beacon on the roof.
        k.Cyl(new Vector3(hx + 0.06f, deckY + hh, hz + 0.06f), 0.025f, 0.2f, Palette.DarkIron, -1, 10);
        k.Cyl(new Vector3(hx + 0.06f, deckY + hh + 0.2f, hz + 0.06f), 0.04f, 0.025f, Palette.Rust, 0.02f, 10);
        Vector3 beacon = new Vector3(hx + 0.21f, deckY + hh + 0.035f, hz + 0.1f);
        k.Cyl(beacon, 0.035f, 0.02f, Palette.DarkIron, -1, 10);
        k.Cyl(beacon + new Vector3(0, 0.02f, 0), 0.026f, 0.04f, Palette.ClearGlass, -1, 10);
        Kit rot = k.Group(beacon, new Basis(Vector3.Up, k.Spin));
        rot.Box(new Vector3(0.012f, 0.04f, 0), new Vector3(0.024f, 0.03f, 0.03f), Palette.Glow(new Color(1f, 0.65f, 0.25f), 2.2f));

        // --- Refuelling standpipe and its crane arm reaching out over the rail. ---
        Vector3 standBase = new Vector3(0.08f, 0, 0.7f);
        const float armY = 0.72f;
        k.Slab(standBase.X - 0.07f, standBase.Z - 0.07f, 0.14f, 0.14f, 0.05f, Palette.Concrete);
        k.BoltCircle(standBase + new Vector3(0, 0.05f, 0), 0.05f, 6, Palette.Steel);
        k.Cyl(standBase + new Vector3(0, 0.05f, 0), 0.045f, armY - 0.05f, Palette.Iron, -1, 14);
        k.Ring(standBase + new Vector3(0, 0.3f, 0), 0.04f, 0.058f, Palette.DarkIron);
        k.Ring(standBase + new Vector3(0, armY - 0.02f, 0), 0.04f, 0.06f, Palette.DarkIron);
        k.Valve(standBase + new Vector3(0.05f, 0.18f, 0.03f), Palette.Yellow);

        // The arm: a pipe out north with a tie rod, a hanging flexible spout and its nozzle.
        Vector3 tip = new Vector3(0.08f, armY, -0.16f);
        k.Pipe(0.03f, Palette.Iron, standBase + new Vector3(0, armY - 0.03f, 0), standBase + new Vector3(0, armY + 0.03f, 0), new Vector3(0.08f, armY + 0.03f, -0.1f), tip);
        k.Rod(standBase + new Vector3(0, armY + 0.18f, 0), new Vector3(0.08f, armY + 0.05f, -0.1f), 0.01f, Palette.DarkIron, 5);
        k.Cyl(standBase + new Vector3(0, armY + 0.04f, 0), 0.018f, 0.15f, Palette.DarkIron, -1, 8);
        k.Cable(tip + new Vector3(0, -0.02f, 0), tip + new Vector3(0, -0.3f, 0.02f), 0.02f, Palette.Rubber);
        k.Cyl(tip + new Vector3(0, -0.38f, 0.02f), 0.025f, 0.08f, Palette.Yellow, 0.035f, 10);

        // Low fuel tank on saddles south-east, piped to the standpipe.
        Vector3 ta = new Vector3(0.24f, 0.13f, 0.82f), tb = new Vector3(0.57f, 0.13f, 0.82f);
        foreach (float x in new[] { 0.29f, 0.52f })
        {
            k.Slab(x - 0.03f, 0.72f, 0.06f, 0.2f, 0.07f, Palette.Concrete);
        }

        k.Rod(ta, tb, 0.1f, paint, 20);
        k.Rod(new Vector3(0.38f, 0.13f, 0.82f), new Vector3(0.43f, 0.13f, 0.82f), 0.104f, RailStopBright, 20);
        k.Ring(new Vector3(0.32f, 0.13f, 0.82f), 0.098f, 0.112f, Palette.DarkIron, new Basis(Vector3.Back, Mathf.Pi / 2));
        k.Ring(new Vector3(0.49f, 0.13f, 0.82f), 0.098f, 0.112f, Palette.DarkIron, new Basis(Vector3.Back, Mathf.Pi / 2));
        k.Cyl(new Vector3(0.41f, 0.22f, 0.82f), 0.035f, 0.04f, Palette.DarkIron, -1, 10);
        k.Gauge(new Vector3(0.5f, 0.22f, 0.8f));
        k.Pipe(0.018f, Palette.Copper, new Vector3(0.28f, 0.2f, 0.78f), new Vector3(0.28f, 0.26f, 0.78f), new Vector3(0.28f, 0.26f, 0.7f), new Vector3(0.12f, 0.26f, 0.7f));

        // --- Signal mast at the north-east corner with a semaphore arm and the stop's lamp. ---
        Vector3 mast = new Vector3(0.9f, 0, 0.1f);
        const float mastH = 1.3f;
        k.Slab(mast.X - 0.06f, mast.Z - 0.06f, 0.12f, 0.12f, 0.05f, Palette.Concrete);
        k.Rod(mast + new Vector3(0, 0.05f, 0), mast + new Vector3(0, mastH, 0), 0.03f, Palette.Iron, 10);
        k.Cyl(mast + new Vector3(0, mastH, 0), 0.035f, 0.03f, Palette.Steel, 0.01f, 10);
        k.Cyl(mast + new Vector3(0, 0.05f, 0), 0.032f, 0.16f, Palette.Hazard, -1, 10);
        for (float y = 0.3f; y < mastH - 0.3f; y += 0.1f)
        {
            k.Rod(mast + new Vector3(-0.045f, y, 0.02f), mast + new Vector3(0.045f, y, 0.02f), 0.008f, RailStopBright, 4);
        }

        // The semaphore: dips from horizontal to 'proceed' and back once each loop.
        float dip = 0.6f * (1f - Mathf.Cos(k.Spin)) / 2f;
        Vector3 pivot = mast + new Vector3(-0.03f, mastH - 0.12f, 0.01f);
        Kit arm = k.Group(pivot, new Basis(Vector3.Back, dip));
        arm.Box(new Vector3(-0.15f, 0, 0), new Vector3(0.28f, 0.055f, 0.016f), Palette.Paint(accent.Lerp(new Color(0.4f, 0.35f, 0.3f), 0.25f), 0.1f, 0.5f));
        arm.Box(new Vector3(-0.22f, 0, 0.009f), new Vector3(0.05f, 0.057f, 0.01f), Palette.Paint(new Color(0.92f, 0.9f, 0.84f), 0.1f, 0.4f));
        arm.Box(new Vector3(0.05f, 0, 0), new Vector3(0.06f, 0.07f, 0.02f), Palette.DarkIron);
        arm.Ball(Vector3.Zero, 0.02f, Palette.Steel);

        // The relay cabinet at the mast's foot that works the signal, its cable run to the hut.
        k.Slab(0.78f, 0.28f, 0.16f, 0.12f, 0.04f, Palette.Concrete);
        k.Bevel(0.8f, 0.3f, 0.12f, 0.08f, 0.2f, 0.015f, paint, 0.04f);
        k.Slab(0.79f, 0.29f, 0.14f, 0.1f, 0.02f, Palette.DarkIron, 0.24f);
        k.Vent(new Vector3(0.86f, 0.15f, 0.381f), 0.08f, 0.08f, Vector3.Back, Palette.Iron);
        k.Rivets(new Vector3(0.81f, 0.22f, 0.381f), new Vector3(0.91f, 0.22f, 0.381f), 3, 0.022f, RailStopBright);
        k.Cable(new Vector3(0.86f, 0.2f, 0.3f), mast + new Vector3(0, 0.3f, 0.02f), 0.03f, Palette.Rubber);
        k.Cable(new Vector3(0.8f, 0.12f, 0.36f), new Vector3(0.66f, deckY - 0.04f, 0.44f), 0.05f, Palette.Rubber);

        // The lamp housing below the arm, blinking on a 4-frame beat.
        Vector3 lamp = mast + new Vector3(0, mastH - 0.27f, 0.035f);
        k.Box(lamp, new Vector3(0.07f, 0.09f, 0.05f), Palette.DarkIron);
        k.Box(lamp + new Vector3(0, 0.05f, 0.015f), new Vector3(0.08f, 0.015f, 0.06f), Palette.DarkIron);
        bool lit = frame % 4 < 2;
        StandardMaterial3D glow = Palette.Glow(accent, 3.2f);
        k.Ball(lamp + new Vector3(0, 0, 0.028f), 0.025f, lit ? glow : Palette.Dim(glow));
        if (lit)
        {
            k.Light(lamp + new Vector3(0, 0, 0.1f), accent, 0.5f, 0.6f);
        }

        // The name board on two posts at the south-east, for the station's sign.
        foreach (float x in new[] { 0.68f, 0.92f })
        {
            k.Rod(new Vector3(x, 0, 0.86f), new Vector3(x, 0.3f, 0.86f), 0.014f, Palette.DarkIron, 6);
        }

        k.Box(new Vector3(0.8f, 0.24f, 0.865f), new Vector3(0.3f, 0.1f, 0.018f), Palette.Paint(new Color(0.8f, 0.77f, 0.68f), 0.1f, 0.6f));
        k.Box(new Vector3(0.8f, 0.24f, 0.875f), new Vector3(0.2f, 0.025f, 0.006f), Palette.Paint(new Color(0.12f, 0.1f, 0.09f), 0, 0.8f));
        k.Rivets(new Vector3(0.67f, 0.28f, 0.876f), new Vector3(0.93f, 0.28f, 0.876f), 2, 0.022f, RailStopBright);
    }

    /// <summary>Polished steel, rubbed bright by hands and boots.</summary>
    private static Material RailStopBright => Palette.Weathered(new Color(0.82f, 0.8f, 0.76f), 0.35f, 0.35f, rust: 0.05f, grime: 0.2f, streaks: 0.1f, wear: 0.6f);
}
