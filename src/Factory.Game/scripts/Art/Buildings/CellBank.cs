using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Charge Cell Bank: five salvaged charge cells strapped into a timber cradle, wired to a patched switch cabinet.</summary>
    private static ModelDef CellBankModel => new("cell-bank", 2, 2, 1.75f, CellBankBuild, Frames: 16, Fps: 8, Glows: true);

    private static void CellBankBuild(Kit k, Color accent)
    {
        Material lamp = Palette.Glow(accent, 2.4f);
        Material off = Palette.Paint(new Color(0.09f, 0.1f, 0.07f), 0.1f, 0.35f);
        Material insulator = Palette.Paint(new Color(0.9f, 0.86f, 0.76f), 0f, 0.25f);
        Material cable = Palette.Rubber;
        Material capMat = Palette.Weathered(new Color(0.66f, 0.63f, 0.56f), 0.08f, 0.45f, rust: 0.05f, grime: 0.45f, streaks: 0.3f, wear: 0.8f, panel: 0f, wearColor: new Color(0.86f, 0.84f, 0.8f));
        Material bus = Palette.Weathered(new Color(0.85f, 0.52f, 0.3f), 0.7f, 0.3f, rust: 0.1f, grime: 0.2f, streaks: 0.1f, wear: 0.8f, rustColor: new Color(0.3f, 0.42f, 0.32f));

        // Charge level shown by the cell lamps: three of five at rest, breathing up to five and down to one.
        int level = Mathf.Clamp(Mathf.RoundToInt(3 + (2 * Mathf.Sin(k.Spin))), 1, 5);

        // Timber sleepers across the width, spiked to the ground, carrying the cell cradle.
        foreach (float z in new[] { 0.22f, 0.92f, 1.6f })
        {
            k.Slab(0.1f, z, 1.36f, 0.18f, 0.08f, Palette.Timber);
            foreach (float x in new[] { 0.18f, 1.38f })
            {
                k.Cyl(new Vector3(x, 0.08f, z + 0.09f), 0.03f, 0.03f, Palette.Steel, -1, 6);
            }
        }

        // The cradle deck: planks running north-south, with a gap so the ground shows between.
        foreach (float x in new[] { 0.14f, 0.5f, 0.86f, 1.18f })
        {
            k.Slab(x, 0.18f, 0.26f, 1.66f, 0.04f, Palette.Timber, 0.08f);
        }

        // Five cells, mismatched: two dark iron, one rusted, one re-skinned in lander hull, one taller replacement.
        (float X, float Z, float R, float Hgt, Material Mat)[] cells =
        [
            (0.36f, 0.52f, 0.19f, 0.66f, Palette.DarkIron),
            (0.8f, 0.52f, 0.19f, 0.66f, Palette.Hull),
            (1.24f, 0.5f, 0.18f, 0.8f, Palette.Iron),
            (0.46f, 1.24f, 0.2f, 0.62f, Palette.Rust),
            (0.92f, 1.24f, 0.2f, 0.62f, Palette.DarkIron),
        ];
        float y0 = 0.12f;
        for (int i = 0; i < cells.Length; i++)
        {
            (float cx, float cz, float r, float h, Material mat) = cells[i];
            Vector3 b = new Vector3(cx, y0, cz);
            k.Cyl(b, r, h, mat, -1, 20);

            // Iron hoops and a domed cap with a bolted lid.
            foreach (float f in new[] { 0.18f, 0.72f })
            {
                k.Cyl(b + new Vector3(0, (h * f) - 0.025f, 0), r + 0.014f, 0.05f, Palette.Steel, -1, 20);
            }

            Vector3 top = b + new Vector3(0, h, 0);
            k.Cyl(top, r * 0.96f, 0.04f, capMat, r * 0.84f, 20);
            k.Cyl(top + new Vector3(0, 0.04f, 0), r * 0.5f, 0.012f, Palette.DarkIron, -1, 16);
            k.BoltCircle(top + new Vector3(0, 0.04f, 0), r * 0.7f, 6, Palette.DarkIron);

            // Terminals: copper positive to the west, steel negative to the east.
            foreach ((float side, Material post) in new[] { (-1f, Palette.Copper), (1f, Palette.Steel) })
            {
                Vector3 t = top + new Vector3(side * r * 0.45f, 0.04f, -0.02f);
                k.Cyl(t, 0.045f, 0.03f, Palette.Rubber, -1, 10);
                k.Cyl(t + new Vector3(0, 0.03f, 0), 0.032f, 0.07f, post, 0.026f, 8);
                k.Cyl(t + new Vector3(0, 0.07f, 0), 0.04f, 0.025f, Palette.Steel, -1, 6);
            }

            // A stencilled tag plate on the south face, its number in dark paint.
            Vector3 tag = b + new Vector3(r * 0.25f, h * 0.46f, r + 0.006f);
            k.Box(tag, new Vector3(0.14f, 0.09f, 0.012f), insulator);
            k.Box(tag + new Vector3(-0.025f + (i * 0.012f), 0, 0.007f), new Vector3(0.024f, 0.05f, 0.004f), Palette.Rubber);

            // The charge lamp on the cap's south lip, lit when the bank holds this cell's share.
            Vector3 at = top + new Vector3(0, 0.04f, r * 0.55f);
            k.Cyl(at, 0.036f, 0.02f, Palette.DarkIron, -1, 10);
            k.Ball(at + new Vector3(0, 0.02f, 0), 0.03f, i < level ? lamp : off);
        }

        // A patch plate riveted over a dent on the rusted cell, and a hand-painted tally stripe on the hull one.
        k.Box(new Vector3(0.34f, 0.56f, 1.41f), new Vector3(0.14f, 0.14f, 0.02f), Palette.Iron, Yaw(0.6f));
        k.Rivets(new Vector3(0.29f, 0.62f, 1.44f), new Vector3(0.37f, 0.62f, 1.39f), 2, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(0.29f, 0.5f, 1.44f), new Vector3(0.37f, 0.5f, 1.39f), 2, 0.022f, Palette.Steel);

        // In the empty bay: a coil of spare cable and a small tool crate.
        k.Ring(new Vector3(1.3f, 0.15f, 1.18f), 0.07f, 0.13f, cable);
        k.Ring(new Vector3(1.3f, 0.19f, 1.18f), 0.07f, 0.12f, cable);
        k.Slab(1.18f, 1.36f, 0.24f, 0.18f, 0.12f, Palette.Timber, 0.12f);
        k.Rod(new Vector3(1.2f, 0.27f, 1.45f), new Vector3(1.4f, 0.27f, 1.45f), 0.012f, Palette.DarkIron, 5);
        k.Box(new Vector3(1.26f, 0.26f, 1.4f), new Vector3(0.1f, 0.02f, 0.03f), Palette.Steel, Yaw(0.4f));

        // Cradle posts and rails strapping the cells in, with iron straps over the top.
        foreach ((float x, float z) in new[] { (0.12f, 0.24f), (1.46f, 0.24f), (0.12f, 1.62f), (1.2f, 1.62f), (0.12f, 0.9f), (1.46f, 0.9f) })
        {
            k.Slab(x - 0.04f, z - 0.04f, 0.08f, 0.08f, 0.46f, Palette.Timber, 0.08f);
            k.Cyl(new Vector3(x, 0.54f, z), 0.028f, 0.02f, Palette.Steel, -1, 6);
        }

        k.Slab(0.08f, 1.58f, 1.16f, 0.06f, 0.08f, Palette.Timber, 0.36f);
        k.Slab(0.08f, 0.2f, 1.42f, 0.06f, 0.08f, Palette.Timber, 0.36f);
        k.Slab(0.08f, 0.2f, 0.06f, 1.44f, 0.08f, Palette.Timber, 0.36f);
        k.Rivets(new Vector3(0.3f, 0.4f, 1.645f), new Vector3(1.1f, 0.4f, 1.645f), 5, 0.022f, Palette.Steel);

        // Copper bus bars along each row's terminals, then down to a junction block.
        k.Rod(new Vector3(0.27f, y0 + 0.75f, 0.54f), new Vector3(1.16f, y0 + 0.75f, 0.54f), 0.024f, bus, 8);
        k.Rod(new Vector3(0.37f, y0 + 0.71f, 1.26f), new Vector3(0.83f, y0 + 0.71f, 1.26f), 0.024f, bus, 8);
        k.Rod(new Vector3(0.44f, y0 + 0.75f, 0.54f), new Vector3(0.62f, y0 + 0.71f, 0.92f), 0.018f, bus, 6);
        k.Rod(new Vector3(0.62f, y0 + 0.71f, 0.92f), new Vector3(0.55f, y0 + 0.71f, 1.26f), 0.018f, bus, 6);
        k.Cable(new Vector3(1.32f, y0 + 0.87f, 0.52f), new Vector3(1.52f, 0.92f, 0.92f), 0.08f, cable);
        k.Cable(new Vector3(1.0f, y0 + 0.71f, 1.26f), new Vector3(1.52f, 0.62f, 1.3f), 0.12f, cable);
        k.Cable(new Vector3(1.4f, 0.9f, 0.4f), new Vector3(1.56f, 0.8f, 0.36f), 0.04f, Palette.Copper);

        // The switch cabinet on the east: a dark iron frame skinned in salvaged lander hull, on stubby legs.
        float cx0 = 1.52f, cz0 = 0.8f, cw = 0.4f, cd = 0.86f, ch = 1.02f, cy = 0.1f;
        foreach ((float x, float z) in new[] { (cx0 + 0.05f, cz0 + 0.05f), (cx0 + cw - 0.05f, cz0 + 0.05f), (cx0 + 0.05f, cz0 + cd - 0.05f), (cx0 + cw - 0.05f, cz0 + cd - 0.05f) })
        {
            k.Cyl(new Vector3(x, 0, z), 0.05f, 0.03f, Palette.DarkIron, -1, 8);
            k.Cyl(new Vector3(x, 0, z), 0.03f, cy, Palette.DarkIron, -1, 8);
        }

        k.Bevel(cx0, cz0, cw, cd, ch, 0.04f, Palette.HullDark, cy);
        k.Slab(cx0 + 0.02f, cz0 + 0.02f, cw - 0.04f, cd - 0.04f, 0.04f, Palette.DarkIron, cy + ch);
        k.Slab(cx0 - 0.015f, cz0 + 0.1f, 0.02f, 0.46f, 0.6f, Palette.Hull, cy + 0.3f);
        k.Rivets(new Vector3(cx0 - 0.03f, cy + 0.88f, cz0 + 0.16f), new Vector3(cx0 - 0.03f, cy + 0.88f, cz0 + 0.54f), 4, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(cx0 - 0.03f, cy + 0.34f, cz0 + 0.16f), new Vector3(cx0 - 0.03f, cy + 0.34f, cz0 + 0.54f), 4, 0.022f, Palette.Steel);

        // South face: the charge meter, a knife switch and a louvred vent.
        float face = cz0 + cd;
        Basis toCam = new Basis(Vector3.Right, Mathf.Pi / 2);
        Vector3 meter = new Vector3(cx0 + (cw / 2), cy + 0.78f, face + 0.012f);
        k.Add(Meshes.Cylinder(0.13f, 0.13f, 0.03f, 20, 0.008f), Palette.DarkIron, new Transform3D(toCam, meter));
        k.Add(Meshes.Cylinder(0.105f, 0.105f, 0.01f, 20, 0), Palette.Paint(new Color(0.88f, 0.84f, 0.72f), 0, 0.4f), new Transform3D(toCam, meter + new Vector3(0, 0, 0.022f)));
        float needle = (Mathf.Pi * 0.75f) - ((level - 1) / 4f * Mathf.Pi * 0.5f);
        k.Rod(meter + new Vector3(0, -0.03f, 0.03f), meter + new Vector3(Mathf.Cos(needle) * 0.085f, -0.03f + (Mathf.Sin(needle) * 0.085f), 0.03f), 0.006f, Palette.Paint(new Color(0.55f, 0.12f, 0.06f), 0, 0.5f), 4);
        k.Ball(meter + new Vector3(0, -0.03f, 0.03f), 0.022f, Palette.DarkIron);

        Vector3 sw = new Vector3(cx0 + (cw / 2), cy + 0.46f, face + 0.02f);
        k.Box(sw, new Vector3(0.24f, 0.18f, 0.04f), Palette.Timber);
        k.Box(sw + new Vector3(-0.07f, 0, 0.03f), new Vector3(0.04f, 0.1f, 0.03f), bus);
        k.Box(sw + new Vector3(0.07f, 0, 0.03f), new Vector3(0.04f, 0.1f, 0.03f), bus);
        k.Rod(sw + new Vector3(0, -0.06f, 0.05f), sw + new Vector3(0, 0.12f, 0.12f), 0.014f, Palette.Steel, 6);
        k.Ball(sw + new Vector3(0, 0.13f, 0.125f), 0.03f, Palette.Rubber);
        k.Vent(new Vector3(cx0 + (cw / 2), cy + 0.2f, face + 0.012f), 0.3f, 0.14f, Vector3.Back, Palette.DarkIron);
        k.Slab(cx0 + 0.06f, cz0 + 0.5f, 0.26f, 0.28f, 0.015f, Palette.Hull, cy + ch + 0.04f);
        k.Rivets(new Vector3(cx0 + 0.08f, cy + ch + 0.06f, cz0 + 0.52f), new Vector3(cx0 + 0.08f, cy + ch + 0.06f, cz0 + 0.76f), 3, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(cx0 + 0.3f, cy + ch + 0.06f, cz0 + 0.52f), new Vector3(cx0 + 0.3f, cy + ch + 0.06f, cz0 + 0.76f), 3, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(cx0 + 0.04f, cy + ch - 0.04f, face + 0.012f), new Vector3(cx0 + cw - 0.04f, cy + ch - 0.04f, face + 0.012f), 4, 0.022f, Palette.Steel);

        // A ready lamp over the meter, blinking on a four-frame beat while the bank works.
        bool blink = (int)(k.Phase * 16) % 4 < 2;
        k.Cyl(new Vector3(cx0 + 0.32f, cy + ch, face - 0.08f), 0.04f, 0.03f, Palette.DarkIron, -1, 10);
        k.Ball(new Vector3(cx0 + 0.32f, cy + ch + 0.04f, face - 0.08f), 0.035f, blink ? Palette.Glow(new Color(1f, 0.55f, 0.15f), 2.4f) : off);
        k.Light(new Vector3(0.75f, 1.0f, 1.0f), accent, 0.7f, 0.18f);

        // A cooling fan on the cabinet top: the bank leaks a quarter of its charge as heat.
        Vector3 fan = new Vector3(cx0 + (cw / 2), cy + ch + 0.04f, cz0 + 0.3f);
        k.Cyl(fan, 0.17f, 0.12f, Palette.DarkIron, 0.16f, 20);
        k.Cyl(fan + new Vector3(0, 0.12f, 0), 0.15f, 0.005f, Palette.Paint(new Color(0.04f, 0.035f, 0.03f), 0, 1), -1, 20);
        Kit blades = k.Group(fan + new Vector3(0, 0.1f, 0), Yaw(k.Spin * 2));
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            blades.Box(new Vector3(Mathf.Cos(a) * 0.075f, 0, Mathf.Sin(a) * 0.075f), new Vector3(0.12f, 0.012f, 0.05f), Palette.Steel, Yaw(-a) * Roll(0.35f));
        }

        blades.Cyl(new Vector3(0, -0.01f, 0), 0.03f, 0.03f, Palette.Steel, -1, 8);
        k.Rod(fan + new Vector3(-0.15f, 0.13f, 0), fan + new Vector3(0.15f, 0.13f, 0), 0.008f, Palette.DarkIron, 4);
        k.Rod(fan + new Vector3(0, 0.13f, -0.15f), fan + new Vector3(0, 0.13f, 0.15f), 0.008f, Palette.DarkIron, 4);

        // A finned heat sink at the north-east, where the bank sheds the charge it leaks, on its own iron feet.
        float hx = 1.54f, hz = 0.14f, hw = 0.36f, hd = 0.5f;
        foreach ((float x, float z) in new[] { (hx + 0.04f, hz + 0.04f), (hx + hw - 0.04f, hz + 0.04f), (hx + 0.04f, hz + hd - 0.04f), (hx + hw - 0.04f, hz + hd - 0.04f) })
        {
            k.Cyl(new Vector3(x, 0, z), 0.028f, 0.16f, Palette.DarkIron, -1, 8);
        }

        k.Slab(hx, hz, hw, hd, 0.06f, Palette.DarkIron, 0.14f);
        for (int i = 0; i < 6; i++)
        {
            float fx = hx + 0.03f + (i * (hw - 0.06f) / 5f);
            k.Slab(fx - 0.02f, hz + 0.03f, 0.04f, hd - 0.06f, 0.82f, i % 2 == 0 ? Palette.Iron : Palette.Rust, 0.2f);
        }

        k.Slab(hx - 0.01f, hz + 0.02f, hw + 0.02f, 0.05f, 0.06f, Palette.Copper, 0.98f);
        k.Slab(hx - 0.01f, hz + hd - 0.07f, hw + 0.02f, 0.05f, 0.06f, Palette.Copper, 0.98f);
        k.Rivets(new Vector3(hx + 0.02f, 1.05f, hz + hd - 0.045f), new Vector3(hx + hw - 0.02f, 1.05f, hz + hd - 0.045f), 4, 0.022f, Palette.Steel);
        k.Rivets(new Vector3(hx + 0.02f, 1.05f, hz + 0.045f), new Vector3(hx + hw - 0.02f, 1.05f, hz + 0.045f), 4, 0.022f, Palette.Steel);
        k.Pipe(0.03f, Palette.Copper, new Vector3(hx + (hw / 2), 0.5f, hz + hd), new Vector3(hx + (hw / 2), 0.5f, cz0 + 0.02f));

        // The feed mast at the north-west: a timber pole with a crossarm and two ceramic insulators, its cable
        // looping down to the cabinet top.
        Vector3 pole = new Vector3(0.12f, 0, 0.1f);
        k.Cyl(pole, 0.06f, 1.62f, Palette.Timber, 0.05f, 10);
        k.Rod(pole + new Vector3(0, 0.02f, 0), pole + new Vector3(0.3f, 0, 0.2f), 0.02f, Palette.DarkIron, 6);
        k.Box(pole + new Vector3(0.1f, 1.48f, 0), new Vector3(0.42f, 0.06f, 0.07f), Palette.Timber);
        k.Rod(pole + new Vector3(0, 1.2f, 0), pole + new Vector3(0.22f, 1.44f, 0), 0.015f, Palette.DarkIron, 5);
        foreach (float dx in new[] { -0.06f, 0.24f })
        {
            k.Cyl(pole + new Vector3(dx, 1.51f, 0), 0.045f, 0.1f, insulator, 0.03f, 10);
            k.Cyl(pole + new Vector3(dx, 1.55f, 0), 0.06f, 0.02f, insulator, -1, 10);
        }

        k.Cable(pole + new Vector3(0.24f, 1.58f, 0), new Vector3(cx0 + 0.1f, cy + ch + 0.04f, cz0 + 0.12f), 0.28f, cable);
        k.Cable(pole + new Vector3(0, 1.0f, 0.05f), new Vector3(0.3f, y0 + 0.75f, 0.54f), 0.08f, cable);
    }
}
