using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The storage chest: a timber strongbox strapped with scrap iron, on drag skids, under a salvaged hull-panel lid.</summary>
    private static ModelDef ChestModel => new("chest", 1, 1, 0.78f, ChestBuild);

    private static void ChestBuild(Kit k, Color accent)
    {
        const float x0 = 0.17f, x1 = 0.83f, z0 = 0.2f, z1 = 0.8f, yb = 0.08f, yt = 0.5f;

        // Drag skids: two timber runners, ends cut at an angle and sticking out past the box.
        foreach (float sx in new[] { 0.21f, 0.79f })
        {
            k.Slab(sx - 0.055f, 0.13f, 0.11f, 0.74f, yb, Palette.Timber);
            k.Box(new Vector3(sx, 0.05f, 0.115f), new Vector3(0.11f, 0.06f, 0.06f), Palette.Timber, Pitch(0.6f));
            k.Box(new Vector3(sx, 0.05f, 0.885f), new Vector3(0.11f, 0.06f, 0.06f), Palette.Timber, Pitch(-0.6f));
            k.Rivets(new Vector3(sx, yb, 0.16f), new Vector3(sx, yb, 0.84f), 2, 0.022f, Palette.DarkIron);
        }

        // Body: planked timber.
        k.Slab(x0, z0, x1 - x0, z1 - z0, yt - yb, Palette.Timber, yb);

        // Iron corner angles with rivets.
        foreach ((float cx, float cz) in new[] { (x0, z0), (x1, z0), (x0, z1), (x1, z1) })
        {
            k.Slab(cx - 0.025f, cz - 0.025f, 0.05f, 0.05f, yt - yb + 0.01f, Palette.DarkIron, yb);
            k.Rivets(new Vector3(cx + (cx < 0.5f ? 0.04f : -0.04f), yb + 0.06f, z1 + 0.015f), new Vector3(cx + (cx < 0.5f ? 0.04f : -0.04f), yt - 0.05f, z1 + 0.015f), cz > 0.5f ? 3 : 0, 0.022f, Palette.Steel);
            k.Rivets(new Vector3(cx + (cx < 0.5f ? -0.033f : 0.033f), yb + 0.06f, cz + (cz < 0.5f ? 0.04f : -0.04f)), new Vector3(cx + (cx < 0.5f ? -0.033f : 0.033f), yt - 0.05f, cz + (cz < 0.5f ? 0.04f : -0.04f)), 3, 0.022f, Palette.Steel);
        }

        // Two iron straps round the body.
        foreach (float y in new[] { 0.15f, 0.4f })
        {
            k.Slab(x0 - 0.012f, z0 - 0.012f, x1 - x0 + 0.024f, z1 - z0 + 0.024f, 0.03f, Palette.Iron, y);
            k.Rivets(new Vector3(0.28f, y + 0.015f, z1 + 0.014f), new Vector3(0.72f, y + 0.015f, z1 + 0.014f), 4, 0.022f, Palette.Steel);
        }

        // A repair plank nailed across the west side.
        k.Box(new Vector3(x0 - 0.018f, 0.3f, 0.5f), new Vector3(0.025f, 0.06f, 0.5f), Palette.Timber, Pitch(0.35f));
        k.Rivets(new Vector3(x0 - 0.03f, 0.37f, 0.34f), new Vector3(x0 - 0.03f, 0.23f, 0.66f), 2, 0.022f, Palette.DarkIron);

        // Lid: planked timber in an iron rim, overhanging the box, half of it a salvaged lander hull panel.
        const float ly = yt + 0.01f;
        k.Slab(x0 - 0.035f, z0 - 0.03f, x1 - x0 + 0.07f, z1 - z0 + 0.06f, 0.035f, Palette.DarkIron, yt);
        // The lid boards are old, sun-darkened timber, so the most numerous building isn't the brightest thing on
        // screen; dark grooves between the boards break the flat area up.
        Material lidWood = Palette.Weathered(new Color(0.3f, 0.2f, 0.12f), 0f, 0.9f, rust: 0f, grime: 0.65f, streaks: 0.45f, wear: 0.45f, wearColor: new Color(0.62f, 0.47f, 0.3f));
        k.Slab(x0 - 0.02f, z0 - 0.015f, x1 - x0 + 0.04f, z1 - z0 + 0.03f, 0.045f, lidWood, ly);
        float top = ly + 0.045f;
        foreach (float gx in new[] { 0.29f, 0.43f, 0.57f, 0.71f })
        {
            k.Slab(gx - 0.011f, z0 - 0.015f, 0.022f, z1 - z0 + 0.03f, 0.004f, Palette.DarkIron, top);
        }

        // The salvaged hull panel, grimy and dulled, its edges rubbed bright.
        Material lidHull = Palette.Weathered(new Color(0.36f, 0.34f, 0.3f), 0.08f, 0.6f, rust: 0.15f, grime: 0.75f, streaks: 0.5f, wear: 0.8f, panel: 0.5f, wearColor: new Color(0.82f, 0.8f, 0.76f));
        k.Slab(x0 - 0.005f, z0, 0.36f, 0.34f, 0.022f, lidHull, top);
        k.Rivets(new Vector3(x0 + 0.03f, top + 0.022f, z0 + 0.03f), new Vector3(x0 + 0.32f, top + 0.022f, z0 + 0.03f), 4, 0.022f, Palette.DarkIron);
        k.Rivets(new Vector3(x0 + 0.33f, top + 0.022f, z0 + 0.08f), new Vector3(x0 + 0.33f, top + 0.022f, z0 + 0.31f), 3, 0.022f, Palette.DarkIron);

        // A steel grab lip along the lid's front edge, worn bright by hands, and steel caps on its corners.
        k.Box(new Vector3(0.5f, ly + 0.03f, z1 + 0.025f), new Vector3(x1 - x0 - 0.16f, 0.03f, 0.03f), Palette.Steel);
        foreach ((float cx, float cz) in new[] { (x0, z0), (x1, z0), (x0, z1), (x1, z1) })
        {
            k.Slab(cx - 0.04f, cz - 0.035f, 0.08f, 0.07f, 0.02f, Palette.Steel, top);
        }

        // Iron battens across the lid, bolted at the ends.
        foreach (float bz in new[] { 0.3f, 0.7f })
        {
            k.Slab(x0 - 0.02f, bz - 0.025f, x1 - x0 + 0.04f, 0.05f, 0.025f, Palette.DarkIron, top + (bz < 0.5f ? 0.022f : 0f));
            k.Rivets(new Vector3(x0 + 0.03f, top + 0.05f, bz), new Vector3(x1 - 0.03f, top + 0.05f, bz), 5, 0.022f, Palette.Steel);
        }

        // An iron strap running front to back down the east boards, bolted, and strap-hinge leaves reaching
        // onto the lid from the back hinges.
        k.Slab(0.75f, z0 - 0.02f, 0.05f, z1 - z0 + 0.04f, 0.016f, Palette.Iron, top);
        k.Rivets(new Vector3(0.775f, top + 0.02f, z0 + 0.04f), new Vector3(0.775f, top + 0.02f, z1 - 0.04f), 4, 0.022f, Palette.Steel);
        foreach (float hx in new[] { 0.3f, 0.7f })
        {
            k.Slab(hx - 0.025f, z0 - 0.04f, 0.05f, 0.12f, 0.03f, Palette.DarkIron, top);
            k.Cyl(new Vector3(hx, top + 0.03f, z0 + 0.05f), 0.014f, 0.01f, Palette.Steel, -1, 6);
        }

        // A chalk tally of what is inside, scrawled on the lid boards between the battens.
        Material chalk = Palette.Paint(new Color(0.78f, 0.75f, 0.66f), 0f, 0.9f);
        for (int i = 0; i < 4; i++)
        {
            float tx = 0.56f + (i * 0.045f);
            k.Box(new Vector3(tx, top + 0.003f, 0.5f), new Vector3(0.022f, 0.006f, 0.16f), chalk, Yaw(0.08f * (i - 1.5f)));
        }

        k.Box(new Vector3(0.625f, top + 0.006f, 0.5f), new Vector3(0.022f, 0.006f, 0.24f), chalk, Yaw(-0.95f));

        // Lifting eye on the lid, off-centre toward the camera.
        k.Cyl(new Vector3(0.45f, top, 0.6f), 0.05f, 0.025f, Palette.DarkIron, 0.04f, 8);
        k.Ring(new Vector3(0.45f, top + 0.09f, 0.6f), 0.035f, 0.065f, Palette.Steel, new Basis(Vector3.Right, Mathf.Pi / 2) * Yaw(0.3f));

        // Hinges at the back.
        foreach (float hx in new[] { 0.3f, 0.7f })
        {
            k.Rod(new Vector3(hx - 0.05f, yt + 0.02f, z0 - 0.04f), new Vector3(hx + 0.05f, yt + 0.02f, z0 - 0.04f), 0.022f, Palette.DarkIron, 8);
        }

        // Hasp and padlock on the front, off-centre, with the tally tag (accent) hanging from it.
        const float hx2 = 0.58f;
        k.Slab(hx2 - 0.03f, z1 - 0.1f, 0.06f, 0.13f, 0.012f, Palette.Steel, top);
        k.Box(new Vector3(hx2, ly - 0.03f, z1 + 0.04f), new Vector3(0.08f, 0.12f, 0.02f), Palette.Steel);
        k.Box(new Vector3(hx2, yt - 0.12f, z1 + 0.035f), new Vector3(0.05f, 0.03f, 0.03f), Palette.Steel);
        k.Ring(new Vector3(hx2, yt - 0.135f, z1 + 0.06f), 0.012f, 0.03f, Palette.Steel, new Basis(Vector3.Right, Mathf.Pi / 2));
        k.Box(new Vector3(hx2, yt - 0.19f, z1 + 0.06f), new Vector3(0.07f, 0.065f, 0.035f), Palette.Rust);
        k.Rod(new Vector3(hx2 + 0.03f, yt - 0.2f, z1 + 0.07f), new Vector3(hx2 + 0.08f, yt - 0.28f, z1 + 0.07f), 0.008f, Palette.Rubber, 4);
        k.Box(new Vector3(hx2 + 0.09f, yt - 0.31f, z1 + 0.075f), new Vector3(0.08f, 0.1f, 0.014f), Palette.Paint(accent, 0f, 0.7f), Roll(-0.25f));

        // Rope lift handles out to east and west.
        foreach (float side in new[] { -1f, 1f })
        {
            float fx = side < 0 ? x0 - 0.03f : x1 + 0.03f;
            float ox = side < 0 ? x0 - 0.1f : x1 + 0.1f;
            k.Slab(fx - 0.015f, 0.42f, 0.03f, 0.16f, 0.06f, Palette.DarkIron, 0.3f);
            k.Pipe(0.016f, Palette.Paint(new Color(0.45f, 0.38f, 0.27f), 0f, 0.9f),
                new Vector3(fx, 0.33f, 0.44f), new Vector3(ox, 0.28f, 0.47f), new Vector3(ox, 0.28f, 0.53f), new Vector3(fx, 0.33f, 0.56f));
        }

        // A pry bar leaning on the east side.
        k.Rod(new Vector3(x1 + 0.08f, 0.01f, 0.72f), new Vector3(x1 + 0.025f, 0.42f, 0.64f), 0.014f, Palette.Rust, 6);
        k.Rod(new Vector3(x1 + 0.08f, 0.01f, 0.72f), new Vector3(x1 + 0.12f, 0.03f, 0.74f), 0.014f, Palette.Rust, 6);
    }
}
