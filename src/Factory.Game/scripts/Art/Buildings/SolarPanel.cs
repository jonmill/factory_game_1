using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    private const float SolarPanelTilt = 0.42f;

    private const float SolarPanelHalfX = 0.96f;

    private const float SolarPanelHalfZ = 0.68f;

    private static readonly Vector3 _solarPanelCentre = new Vector3(1f, 0.92f, 0.76f);

    /// <summary>The solar panel: a fixed-tilt table of eight framed photonic modules on galvanised trestles, with an inverter, a sensor mast and a cleaning trolley that sweeps the cells.</summary>
    private static ModelDef SolarPanelModel => new("solar-panel", 2, 2, 1.62f, SolarPanelBuild, Frames: 16, Fps: 8, Glows: true, Reach: 0.8f);

    private static Material SolarPanelGalv => Palette.Weathered(new Color(0.6f, 0.6f, 0.57f), 0.7f, 0.3f, rust: 0.2f, grime: 0.5f, streaks: 0.5f, wear: 0.8f, wearColor: new Color(0.86f, 0.86f, 0.82f));

    private static Material SolarPanelFrame => Palette.Weathered(new Color(0.74f, 0.71f, 0.64f), 0.35f, 0.3f, rust: 0f, grime: 0.3f, streaks: 0.3f, wear: 0.9f, wearColor: new Color(0.92f, 0.92f, 0.9f));

    private static Material SolarPanelWafer => Palette.Weathered(new Color(0.2f, 0.21f, 0.26f), 0.1f, 0.15f, rust: 0f, grime: 0.15f, streaks: 0.1f, wear: 0f);

    private static Material SolarPanelBus => Palette.Weathered(new Color(0.5f, 0.52f, 0.55f), 0.8f, 0.3f, rust: 0f, grime: 0.3f, streaks: 0f, wear: 0f);

    private static Basis SolarPanelBasis => new Basis(Vector3.Right, SolarPanelTilt);

    /// <summary>A point in the table's own frame (x across, y normal, z down the slope) in model space.</summary>
    private static Vector3 SolarPanelAt(float lx, float ly, float lz) => _solarPanelCentre + (SolarPanelBasis * new Vector3(lx, ly, lz));

    private static void SolarPanelBuild(Kit k, Color accent)
    {
        SolarPanelTrestles(k);
        SolarPanelTable(k);
        SolarPanelTrolley(k, accent);
        SolarPanelInverter(k, accent);
        SolarPanelMast(k, accent);
    }

    /// <summary>Two trestles: a tall north post and a short south post per rafter on concrete piers, braced diagonally.</summary>
    private static void SolarPanelTrestles(Kit k)
    {
        Material galv = SolarPanelGalv;
        foreach (float lx in new[] { -0.62f, 0.62f })
        {
            Vector3 north = SolarPanelAt(lx, -0.12f, -0.5f);
            Vector3 south = SolarPanelAt(lx, -0.12f, 0.6f);
            Vector3 nf = north with { Y = 0 };
            Vector3 sf = south with { Y = 0 };
            foreach (Vector3 f in new[] { nf, sf })
            {
                k.Bevel(f.X - 0.08f, f.Z - 0.08f, 0.16f, 0.16f, 0.08f, 0.025f, Palette.Concrete, -0.01f);
                k.Box(f + new Vector3(0, 0.08f, 0), new Vector3(0.1f, 0.02f, 0.1f), Palette.DarkIron);
                foreach ((float dx, float dz) in new[] { (-0.035f, -0.035f), (0.035f, -0.035f), (0.035f, 0.035f), (-0.035f, 0.035f) })
                {
                    k.Cyl(f + new Vector3(dx, 0.088f, dz), 0.012f, 0.022f, Palette.Steel, -1, 6);
                }
            }

            k.Box(new Vector3(nf.X, (north.Y + 0.09f) / 2, nf.Z), new Vector3(0.06f, north.Y - 0.09f, 0.06f), galv);
            k.Box(new Vector3(sf.X, (south.Y + 0.09f) / 2, sf.Z), new Vector3(0.06f, south.Y - 0.09f, 0.06f), galv);

            // Diagonal brace from the south foot up to the north post, and a knee brace under the rafter.
            k.Rod(sf + new Vector3(0, 0.12f, -0.03f), nf + new Vector3(0, north.Y * 0.62f, 0.03f), 0.018f, galv, 6);
            k.Rod(nf + new Vector3(0.0f, north.Y * 0.55f, 0.03f), SolarPanelAt(lx, -0.12f, -0.05f), 0.016f, galv, 6);
            foreach (Vector3 p in new[] { north, south })
            {
                k.Box(p + new Vector3(0, -0.02f, 0), new Vector3(0.1f, 0.05f, 0.08f), Palette.DarkIron);
                k.Ball(p + new Vector3(0.04f, -0.02f, 0.045f), 0.014f, Palette.Steel);
                k.Ball(p + new Vector3(-0.04f, -0.02f, 0.045f), 0.014f, Palette.Steel);
            }

            // The rafter along the slope.
            k.Box(SolarPanelAt(lx, -0.08f, 0), new Vector3(0.06f, 0.07f, (SolarPanelHalfZ * 2) - 0.04f), galv, SolarPanelBasis);
        }

        // A ground tie between the south feet.
        Vector3 a = SolarPanelAt(-0.62f, -0.12f, 0.6f) with { Y = 0.06f };
        Vector3 b = SolarPanelAt(0.62f, -0.12f, 0.6f) with { Y = 0.06f };
        k.Rod(a + new Vector3(0.05f, 0.04f, 0), b + new Vector3(-0.05f, 0.04f, 0), 0.014f, galv, 6);
    }

    /// <summary>Purlins across the rafters and eight framed modules (4 x 2) clamped onto them.</summary>
    private static void SolarPanelTable(Kit k)
    {
        Basis t = SolarPanelBasis;
        Material galv = SolarPanelGalv;
        Material frame = SolarPanelFrame;
        foreach (float lz in new[] { -0.55f, -0.18f, 0.18f, 0.55f })
        {
            k.Box(SolarPanelAt(0, -0.035f, lz), new Vector3((SolarPanelHalfX * 2) - 0.06f, 0.035f, 0.05f), galv, t);
        }

        float colW = SolarPanelHalfX / 2f;
        float rowD = SolarPanelHalfZ;
        for (int col = 0; col < 4; col++)
        {
            for (int row = 0; row < 2; row++)
            {
                float cx = -SolarPanelHalfX + (colW * (col + 0.5f));
                float cz = -SolarPanelHalfZ + (rowD * (row + 0.5f));
                float w = colW - 0.016f;
                float d = rowD - 0.016f;
                k.Box(SolarPanelAt(cx, 0.0f, cz), new Vector3(w - 0.03f, 0.02f, d - 0.03f), Palette.Cells, t);
                k.Box(SolarPanelAt(cx, 0.012f, cz), new Vector3(w - 0.03f, 0.006f, d - 0.03f), SolarPanelWafer, t);
                foreach (float f in new[] { -0.25f, 0f, 0.25f })
                {
                    k.Box(SolarPanelAt(cx, 0.016f, cz + (f * d)), new Vector3(w - 0.04f, 0.004f, 0.014f), SolarPanelBus, t);
                }

                k.Box(SolarPanelAt(cx, 0.016f, cz), new Vector3(0.014f, 0.004f, d - 0.04f), SolarPanelBus, t);
                Material fm = col == 2 && row == 0 ? Palette.Steel : frame;
                k.Box(SolarPanelAt(cx, 0.006f, cz - (d / 2) + 0.012f), new Vector3(w, 0.032f, 0.024f), fm, t);
                k.Box(SolarPanelAt(cx, 0.006f, cz + (d / 2) - 0.012f), new Vector3(w, 0.032f, 0.024f), fm, t);
                k.Box(SolarPanelAt(cx - (w / 2) + 0.012f, 0.006f, cz), new Vector3(0.024f, 0.032f, d), fm, t);
                k.Box(SolarPanelAt(cx + (w / 2) - 0.012f, 0.006f, cz), new Vector3(0.024f, 0.032f, d), fm, t);
            }
        }

        // Clamps on the purlins between modules.
        for (int col = 0; col <= 4; col++)
        {
            float x = -SolarPanelHalfX + (colW * col);
            x = Mathf.Clamp(x, -SolarPanelHalfX + 0.02f, SolarPanelHalfX - 0.02f);
            foreach (float lz in new[] { -0.55f, -0.18f, 0.18f, 0.55f })
            {
                k.Box(SolarPanelAt(x, 0.03f, lz), new Vector3(0.03f, 0.016f, 0.05f), Palette.DarkIron, t);
                k.Ball(SolarPanelAt(x, 0.04f, lz), 0.013f, Palette.Steel);
            }
        }

        // Top rail for the trolley along the north edge.
        k.Box(SolarPanelAt(0, 0.03f, -SolarPanelHalfZ - 0.01f), new Vector3(SolarPanelHalfX * 2, 0.04f, 0.035f), galv, t);
        k.Box(SolarPanelAt(0, 0.0f, SolarPanelHalfZ + 0.01f), new Vector3(SolarPanelHalfX * 2, 0.03f, 0.025f), galv, t);
    }

    /// <summary>A cleaning trolley on the top rail with a brush down the slope; it sweeps east and back once a loop.</summary>
    private static void SolarPanelTrolley(Kit k, Color accent)
    {
        Basis t = SolarPanelBasis;
        float u = 0.5f - (0.5f * Mathf.Cos(k.Spin));
        float x = Mathf.Lerp(-SolarPanelHalfX + 0.012f, SolarPanelHalfX - 0.012f, u);
        k.Box(SolarPanelAt(x, 0.08f, -SolarPanelHalfZ - 0.01f), new Vector3(0.12f, 0.07f, 0.09f), Palette.HullDark, t);
        k.Box(SolarPanelAt(x, 0.12f, -SolarPanelHalfZ - 0.01f), new Vector3(0.09f, 0.02f, 0.07f), Palette.Hull, t);
        k.Box(SolarPanelAt(x, 0.05f, 0), new Vector3(0.035f, 0.025f, (SolarPanelHalfZ * 2) - 0.06f), Palette.Hull, t);
        k.Box(SolarPanelAt(x, 0.03f, 0), new Vector3(0.05f, 0.02f, (SolarPanelHalfZ * 2) - 0.08f), Palette.Rubber, t);
        k.Box(SolarPanelAt(x, 0.04f, SolarPanelHalfZ + 0.015f), new Vector3(0.07f, 0.05f, 0.05f), Palette.HullDark, t);
        bool lit = Mathf.RoundToInt(k.Phase * 16) % 4 < 2;
        k.Ball(SolarPanelAt(x + 0.035f, 0.125f, -SolarPanelHalfZ + 0.03f), 0.02f, lit ? Palette.Glow(accent, 2.5f) : Palette.Dim(Palette.Glow(accent, 2.5f)));
    }

    /// <summary>The inverter standing south-east of the table: a bone housing with fins, a vent, a status lamp and a cable loom from the rafter.</summary>
    private static void SolarPanelInverter(Kit k, Color accent)
    {
        Vector3 c = new Vector3(1.3f, 0, 1.76f);
        float w = 0.36f;
        float d = 0.2f;
        float h = 0.38f;
        k.Slab(c.X - (w / 2) - 0.02f, c.Z - (d / 2) - 0.02f, w + 0.04f, d + 0.04f, 0.05f, Palette.Concrete, -0.01f);
        k.Box(c + new Vector3(-0.12f, 0.06f, 0), new Vector3(0.04f, 0.03f, d), Palette.DarkIron);
        k.Box(c + new Vector3(0.12f, 0.06f, 0), new Vector3(0.04f, 0.03f, d), Palette.DarkIron);
        k.Bevel(c.X - (w / 2), c.Z - (d / 2), w, d, h, 0.03f, Palette.Hull, 0.075f);
        k.Bevel(c.X - (w / 2) - 0.015f, c.Z - (d / 2) - 0.015f, w + 0.03f, d + 0.03f, 0.03f, 0.03f, Palette.HullDark, 0.075f + h);

        // Heat-sink fins on the east side.
        for (int i = 0; i < 5; i++)
        {
            k.Box(new Vector3(c.X + (w / 2) + 0.03f, 0.27f, c.Z - 0.08f + (i * 0.04f)), new Vector3(0.06f, 0.3f, 0.014f), Palette.Steel);
        }

        // Front: a dark display window, status lamp, a vent and the door seam bolts.
        k.Box(c + new Vector3(-0.07f, 0.33f, (d / 2) + 0.004f), new Vector3(0.14f, 0.07f, 0.01f), Palette.Glass);
        k.Box(c + new Vector3(-0.07f, 0.33f, (d / 2) + 0.009f), new Vector3(0.1f, 0.03f, 0.004f), Palette.Glow(accent, 1.2f));
        int frame = Mathf.RoundToInt(k.Phase * 16) % 16;
        Color green = new Color(0.4f, 1f, 0.5f);
        k.Ball(c + new Vector3(0.1f, 0.34f, (d / 2) + 0.01f), 0.022f, frame % 8 < 5 ? Palette.Glow(green, 2.5f) : Palette.Dim(Palette.Glow(green, 2.5f)));
        k.Vent(c + new Vector3(0, 0.17f, (d / 2) + 0.005f), 0.26f, 0.12f, Vector3.Back, Palette.HullDark);
        k.Rivets(c + new Vector3(-0.16f, 0.43f, (d / 2) + 0.004f), c + new Vector3(0.16f, 0.43f, (d / 2) + 0.004f), 5, 0.011f, Palette.Steel);
        k.Box(c + new Vector3(0.05f, 0.25f, (d / 2) + 0.006f), new Vector3(0.1f, 0.02f, 0.008f), Palette.Hazard);
        k.Light(c + new Vector3(0, 0.33f, (d / 2) + 0.1f), accent, 0.5f, 0.3f);

        // Cable loom from the south-east rafter end down into the inverter top.
        Vector3 rafter = SolarPanelAt(0.62f, -0.12f, 0.6f);
        Vector3 top = c + new Vector3(0.06f, h + 0.1f, -0.03f);
        k.Pipe(0.022f, Palette.Rubber, rafter, rafter + new Vector3(0, -0.05f, 0.05f), top + new Vector3(0, 0.06f, 0), top);
        k.Cable(rafter + new Vector3(-0.08f, 0, 0), top + new Vector3(-0.08f, 0.0f, 0), 0.05f, Palette.Copper);
        k.Box(SolarPanelAt(0.5f, -0.1f, 0.55f), new Vector3(0.14f, 0.07f, 0.1f), Palette.HullDark, SolarPanelBasis);

        // Ground conduit leaving west to the grid.
        k.Pipe(0.02f, Palette.DarkIron, c + new Vector3(-0.14f, 0.1f, 0.0f), c + new Vector3(-0.24f, 0.03f, 0.0f), new Vector3(0.6f, 0.03f, c.Z));
        k.Box(new Vector3(0.58f, 0.02f, c.Z), new Vector3(0.08f, 0.04f, 0.08f), Palette.Concrete);
    }

    /// <summary>A sensor mast at the north-west corner: irradiance dome on a boom and a cup anemometer, with a beacon.</summary>
    private static void SolarPanelMast(Kit k, Color accent)
    {
        Vector3 foot = new Vector3(0.1f, 0, 0.06f);
        k.Bevel(foot.X - 0.06f, foot.Z - 0.06f, 0.12f, 0.12f, 0.06f, 0.02f, Palette.Concrete, -0.01f);
        k.Rod(foot + new Vector3(0, 0.05f, 0), foot + new Vector3(0, 1.5f, 0), 0.028f, SolarPanelGalv, 8);

        // Boom with an irradiance dome.
        Vector3 boom = foot + new Vector3(0, 1.34f, 0);
        k.Rod(boom, boom + new Vector3(0.2f, 0, 0.05f), 0.012f, SolarPanelGalv, 6);
        k.Cyl(boom + new Vector3(0.22f, -0.01f, 0.05f), 0.04f, 0.025f, Palette.HullDark, -1, 12);
        k.Ball(boom + new Vector3(0.22f, 0.015f, 0.05f), 0.03f, Palette.ClearGlass, true);
        k.Ball(boom + new Vector3(0.22f, 0.018f, 0.05f), 0.014f, Palette.Glass, true);

        // Anemometer on top: three cups, two turns a loop.
        Vector3 hub = foot + new Vector3(0, 1.52f, 0);
        Kit spin = k.Group(hub, new Basis(Vector3.Up, k.Spin * 2));
        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.Tau / 3f;
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 side = new Vector3(-dir.Z, 0, dir.X);
            spin.Rod(Vector3.Zero, dir * 0.09f, 0.007f, Palette.Steel, 4);
            spin.Ball((dir * 0.09f) + (side * 0.012f), 0.024f, i == 0 ? Palette.Hull : Palette.Steel, true);
        }

        spin.Cyl(new Vector3(0, -0.015f, 0), 0.018f, 0.03f, Palette.HullDark, 0.012f, 8);

        // A data logger clamped to the mast just above the table edge, with banding straps and a status lamp.
        Vector3 box = foot + new Vector3(0.0f, 1.24f, 0.045f);
        k.Box(box, new Vector3(0.11f, 0.1f, 0.05f), Palette.Hull);
        k.Box(box + new Vector3(0, 0.06f, 0.005f), new Vector3(0.13f, 0.02f, 0.065f), Palette.HullDark);
        k.Box(box + new Vector3(0, -0.035f, -0.03f), new Vector3(0.07f, 0.014f, 0.03f), Palette.Steel);
        k.Ball(box + new Vector3(0.03f, 0.0f, 0.028f), 0.014f, Palette.Glow(accent, 2f));
        k.Ball(box + new Vector3(-0.035f, 0.03f, 0.027f), 0.011f, Palette.Steel);
        k.Ball(box + new Vector3(-0.035f, -0.03f, 0.027f), 0.011f, Palette.Steel);
    }
}
