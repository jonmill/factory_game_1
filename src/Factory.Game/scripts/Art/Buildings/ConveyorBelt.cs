using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    private const int ConveyorBeltFrames = 16;

    // Cross-section, in tiles: the belt runs between the channels' inner faces; items ride on its top.
    private const float ConveyorBeltTop = 0.09f, ConveyorBeltEdge = 0.2f, ConveyorBeltRailTop = 0.13f, ConveyorBeltPitch = 0.25f;

    // Long parts run a little past both ends so their chamfers tuck under the neighbouring belt and the line reads unbroken.
    private const float ConveyorBeltRun = 1.016f;

    /// <summary>The Conveyor Belt: a cleated rubber belt between riveted steel side channels on concrete footings, laid end to end.</summary>
    private static ModelDef ConveyorBeltModel => new("conveyor-belt", 1, 1, 0.16f, ConveyorBeltBuild, Frames: ConveyorBeltFrames, Fps: 16, Turns: true, Drive: FrameSource.Travel);

    private static Material ConveyorBeltRubber => Palette.Weathered(new Color(0.1f, 0.09f, 0.08f), 0f, 0.8f, rust: 0f, grime: 0.2f, streaks: 0.1f, wear: 0.3f, wearColor: new Color(0.24f, 0.22f, 0.2f));

    private static Material ConveyorBeltRub => Palette.Weathered(new Color(0.86f, 0.85f, 0.8f), 0.7f, 0.25f, rust: 0f, grime: 0.05f, streaks: 0f, wear: 1f, wearColor: new Color(0.98f, 0.96f, 0.92f));

    private static void ConveyorBeltBuild(Kit k, Color accent)
    {
        // The carrying belt: a dark rubber band just below the running height, edge to edge along z.
        float bw = 1f - (2f * ConveyorBeltEdge);
        k.Box(new Vector3(0.5f, ConveyorBeltTop - 0.015f, 0.5f), new Vector3(bw, 0.03f, ConveyorBeltRun), ConveyorBeltRubber);

        // Steel cleats across it, a quarter tile apart, sliding north (toward z = 0) one tile per loop.
        float shift = k.Phase;
        for (int i = 0; i < 4; i++)
        {
            float z = Mathf.PosMod((i * ConveyorBeltPitch) + 0.125f - shift, 1f);
            ConveyorBeltClipped(k, 0.5f, z, 0.05f, ConveyorBeltTop + 0.006f, bw - 0.08f, 0.012f, Palette.DarkIron);

            // The belt's lacing: a row of steel hook clips across the rib, worn bright.
            for (int c = 0; c < 5; c++)
            {
                ConveyorBeltClipped(k, 0.5f + ((c - 2) * 0.095f), z - 0.006f, 0.026f, ConveyorBeltTop + 0.014f, 0.05f, 0.006f, ConveyorBeltRub);
            }
        }

        // The side channels: an outer web, a top flange with a worn steel rub strip, and stub legs.
        foreach (float side in new[] { -1f, 1f })
        {
            float web = 0.5f + (side * (0.5f - ConveyorBeltEdge + 0.03f));
            float flange = 0.5f + (side * (0.5f - ConveyorBeltEdge + 0.005f));
            k.Box(new Vector3(web, 0.08f, 0.5f), new Vector3(0.025f, 0.1f, ConveyorBeltRun), Palette.DarkIron);
            k.Box(new Vector3(flange, ConveyorBeltRailTop - 0.012f, 0.5f), new Vector3(0.075f, 0.024f, ConveyorBeltRun), Palette.DarkIron);
            k.Box(new Vector3(flange - (side * 0.018f), ConveyorBeltRailTop + 0.004f, 0.5f), new Vector3(0.024f, 0.01f, ConveyorBeltRun), ConveyorBeltRub);

            // A rubber skirt board sloping from the flange down onto the belt edge, holding items in.
            k.Box(new Vector3(0.5f + (side * (0.5f - ConveyorBeltEdge - 0.022f)), ConveyorBeltTop + 0.014f, 0.5f), new Vector3(0.05f, 0.012f, ConveyorBeltRun), Palette.Rubber, new Basis(Vector3.Back, side * 0.45f));

            // Rivets along the flange, and a splice plate bolted across each tile end.
            for (int j = 0; j < 4; j++)
            {
                k.Cyl(new Vector3(flange + (side * 0.018f), ConveyorBeltRailTop, 0.125f + (j * 0.25f)), 0.013f, 0.008f, Palette.Steel, -1, 6);
            }

            foreach (float zEnd in new[] { 0.035f, 0.965f })
            {
                k.Box(new Vector3(web + (side * 0.016f), 0.08f, zEnd), new Vector3(0.01f, 0.07f, 0.07f), Palette.Iron);
                k.Box(new Vector3(web + (side * 0.024f), 0.08f, zEnd), new Vector3(0.012f, 0.022f, 0.022f), Palette.Steel);
            }

            // The tier mark: a short painted dash on the flange.
            k.Box(new Vector3(flange + (side * 0.012f), ConveyorBeltRailTop + 0.002f, 0.5f), new Vector3(0.03f, 0.006f, 0.14f), Palette.Paint(accent, 0.2f, 0.55f));

            // Roller axles through the web, their hex nuts turning with the belt.
            foreach (float z in new[] { 0.25f, 0.75f })
            {
                Vector3 hub = new Vector3(web + (side * 0.02f), 0.075f, z);
                k.Rod(hub - new Vector3(side * 0.008f, 0, 0), hub + new Vector3(side * 0.006f, 0, 0), 0.028f, Palette.Iron, 12);
                Kit nut = k.Group(hub, new Basis(Vector3.Right, k.Spin * 2f));
                nut.Rod(new Vector3(side * 0.004f, 0, 0), new Vector3(side * 0.016f, 0, 0), 0.018f, Palette.Steel, 6);
            }

            // A concrete footing at mid-tile with the leg's foot plate anchor-bolted to it.
            float fx = 0.5f + (side * 0.4f);
            k.Bevel(fx - 0.08f, 0.38f, 0.16f, 0.24f, 0.03f, 0.03f, Palette.Concrete);
            k.Slab(fx - 0.05f, 0.42f, 0.1f, 0.16f, 0.012f, Palette.DarkIron, 0.03f);
            foreach (float z in new[] { 0.45f, 0.55f })
            {
                k.Cyl(new Vector3(fx + (side * 0.025f), 0.042f, z), 0.013f, 0.012f, Palette.Steel, -1, 6);
            }

            k.Box(new Vector3(0.5f + (side * 0.33f), 0.045f, 0.5f), new Vector3(0.05f, 0.04f, 0.1f), Palette.DarkIron);
        }
    }

    /// <summary>A cross bar centred at <paramref name="z"/>, clipped to the tile; the part past an end wraps to the other end.</summary>
    private static void ConveyorBeltClipped(Kit k, float x, float z, float d, float y, float w, float h, Material mat)
    {
        foreach (float c in new[] { z - 1f, z, z + 1f })
        {
            float a = Mathf.Max(0f, c - (d / 2)), b = Mathf.Min(1f, c + (d / 2));
            if (b - a > 0.004f)
            {
                k.Box(new Vector3(x, y, (a + b) / 2), new Vector3(w, h, b - a), mat);
            }
        }
    }
}
