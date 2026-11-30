using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The landed ferry: the launch pad's rocket standing on splayed legs on scorched ground, hatches open and its hold being unloaded.</summary>
    private static ModelDef FerryModel => new("ferry", 3, 3, 3.85f, FerryBuild, Frames: 16, Fps: 8, Glows: true, Reach: 1.3f, Overhang: 0.1f, Puffs: [(new Vector3(1.86f, 1.3f, 1.12f), Emit.Vapor), (new Vector3(1.5f, 0.05f, 1.6f), Emit.Dust)]);

    /// <summary>Centre of the rocket's axis on the ground.</summary>
    private static readonly Vector3 FerryAxis = new Vector3(1.5f, 0, 1.4f);

    /// <summary>Height of the skirt base above the ground, held up by the landing legs.</summary>
    private const float FerrySkirt = 0.42f;

    /// <summary>Hull radius (same as the rocket on the pad).</summary>
    private const float FerryR = 0.4f;

    /// <summary>Direction of the cargo hold door (radians from east toward south).</summary>
    private const float FerryHoldAngle = 1.05f;

    /// <summary>Direction of the crew hatch.</summary>
    private const float FerryHatchAngle = 2.25f;

    private static Material FerryDark => Palette.Paint(new Color(0.035f, 0.03f, 0.025f), 0, 1);

    private static Material FerryScorch => Palette.Weathered(new Color(0.09f, 0.075f, 0.06f), 0f, 0.95f, rust: 0.05f, grime: 0.5f, streaks: 0.1f, wear: 0.05f);

    private static Material FerryDirt => Palette.Weathered(new Color(0.3f, 0.24f, 0.17f), 0f, 1f, rust: 0f, grime: 0.6f, streaks: 0f, wear: 0f);

    private static Material FerryBody => Palette.Weathered(new Color(0.7f, 0.68f, 0.63f), 0.25f, 0.4f, rust: 0.12f, grime: 0.65f, streaks: 0.8f, wear: 0.55f, panel: 0.8f, wearColor: new Color(0.85f, 0.84f, 0.8f));

    private static Material FerryHullDark => Palette.Weathered(new Color(0.2f, 0.19f, 0.18f), 0.4f, 0.45f, rust: 0.2f, grime: 0.5f, streaks: 0.5f, wear: 0.6f, panel: 0.5f);

    /// <summary>Outward direction at an angle round the hull.</summary>
    private static Vector3 FerryDir(float a) => new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));

    /// <summary>Basis turning a panel (thin along local z) to face outward at angle <paramref name="a"/>.</summary>
    private static Basis FerryFace(float a) => Yaw((Mathf.Pi / 2) - a);

    private static void FerryBuild(Kit k, Color accent)
    {
        Vector3 c = FerryAxis + new Vector3(0, FerrySkirt, 0);
        FerryGround(k);
        FerryLegs(k, c);
        FerryHull(k, c, accent);
        FerryHold(k, c, accent);
        FerryHatch(k, c, accent);
        FerryNose(k, c, accent);
        FerryYard(k, accent);
    }

    /// <summary>Scorched, blasted ground under the engine: ragged burn discs, radial blast streaks and thrown clods.</summary>
    private static void FerryGround(Kit k)
    {
        k.Cyl(FerryAxis, 1.22f, 0.008f, FerryScorch, -1, 11);
        k.Cyl(FerryAxis + new Vector3(-0.12f, 0, 0.14f), 1.04f, 0.01f, FerryScorch, -1, 9);
        k.Cyl(FerryAxis + new Vector3(0.16f, 0, -0.08f), 0.96f, 0.011f, FerryScorch, -1, 7);
        k.Cyl(FerryAxis, 0.5f, 0.016f, Palette.Weathered(new Color(0.055f, 0.045f, 0.04f), 0.3f, 0.35f, rust: 0f, grime: 0.2f, streaks: 0f, wear: 0f), -1, 10);

        // A shallow crater lip of dirt pushed out by the blast.
        k.Ring(FerryAxis + new Vector3(0, 0.0f, 0), 0.52f, 0.58f, FerryDirt, Basis.FromScale(new Vector3(1, 0.35f, 1)));

        // Blast streaks fanning out from the crater.
        for (int i = 0; i < 11; i++)
        {
            float a = (i * 0.571f) + 0.2f;
            float len = 0.3f + (0.2f * Mathf.Abs(Mathf.Sin(i * 2.3f)));
            Vector3 mid = FerryAxis + (FerryDir(a) * (0.58f + (len * 0.5f))) + new Vector3(0, 0.012f, 0);
            k.Box(mid, new Vector3(len, 0.006f, 0.05f + (0.03f * (i % 3))), FerryDark, Yaw(-a));
        }

        // Clods and stones thrown out by the landing.
        for (int i = 0; i < 14; i++)
        {
            float a = (i * 2.4f) + 0.3f;
            float d = 1.05f + (0.06f * (i * 7 % 5));
            Vector3 at = FerryAxis + (FerryDir(a) * d);
            if (at.X < 0.1f || at.X > 2.9f || at.Z < 0.1f || at.Z > 2.9f)
            {
                continue;
            }

            k.Ball(at, 0.025f + (0.012f * (i % 3)), i % 2 == 0 ? FerryDirt : Palette.DarkIron, true);
        }
    }

    /// <summary>Four landing legs swung down from the fins: main struts to dug-in footpads, shock struts, and dirt heaped round the pads.</summary>
    private static void FerryLegs(Kit k, Vector3 c)
    {
        foreach (float a in new[] { Mathf.Pi / 4, Mathf.Pi * 0.75f, Mathf.Pi * 1.25f, Mathf.Pi * 1.75f })
        {
            Vector3 dir = FerryDir(a);
            Basis turn = Yaw(-a);
            Vector3 root = c + (dir * (FerryR + 0.1f));

            // The fin (same as on the pad), its rivets and the hinge where the leg swung out.
            k.Box(root + new Vector3(0, 0.42f, 0), new Vector3(0.2f, 0.6f, 0.035f), Palette.Oxide, turn);
            k.Rivets(root + (dir * -0.06f) + new Vector3(0, 0.18f, 0), root + (dir * -0.06f) + new Vector3(0, 0.66f, 0), 3, 0.022f, Palette.Steel);
            k.Rod(root + (dir * 0.12f) + new Vector3(0, 0.02f, 0), c + (dir * (FerryR + 0.02f)) + new Vector3(0, 0.62f, 0), 0.025f, Palette.Steel, 8);

            // The leg's empty stowage slot in the fin.
            k.Box(root + (dir * 0.07f) + new Vector3(0, 0.36f, 0), new Vector3(0.05f, 0.3f, 0.04f), FerryDark, turn * Roll(0.25f));

            Vector3 hip = root + (dir * 0.1f) + new Vector3(0, 0.08f, 0);
            Vector3 pad = FerryAxis + (dir * 1.14f) + new Vector3(0, 0.05f, 0);
            Vector3 knee = hip.Lerp(pad, 0.55f);
            k.Ball(hip, 0.05f, Palette.DarkIron);
            k.Rod(hip, knee, 0.042f, Palette.Oxide, 10);
            k.Cyl(knee - new Vector3(0, 0.03f, 0), 0.05f, 0.06f, Palette.Rubber, -1, 10);
            k.Rod(knee, pad + new Vector3(0, 0.04f, 0), 0.028f, Palette.Steel, 10);

            // Shock strut from high on the fin down to the knee.
            Vector3 upper = root + (dir * 0.04f) + new Vector3(0, 0.52f, 0);
            k.Rod(upper, upper.Lerp(knee, 0.55f), 0.026f, Palette.DarkIron, 8);
            k.Rod(upper.Lerp(knee, 0.5f), knee, 0.017f, Palette.Steel, 6);
            k.Ball(upper, 0.03f, Palette.DarkIron);

            // Footpad sunk in heaped dirt.
            k.Cyl(new Vector3(pad.X, 0, pad.Z), 0.22f, 0.05f, FerryDirt, 0.1f, 9);
            k.Cyl(new Vector3(pad.X, 0.01f, pad.Z), 0.15f, 0.05f, Palette.DarkIron, 0.11f, 14);
            k.BoltCircle(new Vector3(pad.X, 0.06f, pad.Z), 0.08f, 5, Palette.Steel);
            k.Ring(new Vector3(pad.X, 0.058f, pad.Z), 0.1f, 0.125f, Palette.Steel);
            k.Ball(pad + new Vector3(0, 0.035f, 0), 0.045f, Palette.Steel);
        }
    }

    /// <summary>Engine, skirt and kerogen tank section, matching the rocket on the pad.</summary>
    private static void FerryHull(Kit k, Vector3 c, Color accent)
    {
        Material body = FerryBody;
        Material dark = FerryHullDark;

        // Engine bell hanging under the skirt, sooty and heat-blued at the lip.
        k.Cyl(c + new Vector3(0, -0.22f, 0), 0.27f, 0.24f, FerryScorch, 0.15f, 20);
        k.Ring(c + new Vector3(0, -0.21f, 0), 0.25f, 0.28f, Palette.Weathered(new Color(0.22f, 0.2f, 0.24f), 0.7f, 0.3f, rust: 0f, grime: 0.3f, streaks: 0f, wear: 0.7f));
        k.Cyl(c, FerryR + 0.04f, 0.3f, dark, FerryR, 28);
        k.Ring(c + new Vector3(0, 0.3f, 0), FerryR - 0.01f, FerryR + 0.03f, Palette.DarkIron);
        k.Cyl(c + new Vector3(0, 0.26f, 0), FerryR + 0.042f, 0.045f, FerryScorch, FerryR + 0.005f, 28);

        // Tank section with riveted bands, as on the pad.
        float y0 = 0.3f;
        k.Cyl(c + new Vector3(0, y0, 0), FerryR, 1.3f, body, -1, 28);
        foreach (float y in new[] { y0 + 0.02f, y0 + 0.64f, y0 + 1.26f })
        {
            k.Cyl(c + new Vector3(0, y, 0), FerryR + 0.012f, 0.04f, Palette.DarkIron, -1, 28);
            for (int i = 0; i < 7; i++)
            {
                float a = Mathf.Pi * (0.1f + (i * 0.13f));
                k.Ball(c + new Vector3(Mathf.Cos(a) * (FerryR + 0.015f), y + 0.02f, Mathf.Sin(a) * (FerryR + 0.015f)), 0.022f, Palette.Steel);
            }
        }

        // Soot streaks climbing the lower hull from the landing burn.
        foreach (float a in new[] { 0.3f, 1.6f, 2.7f })
        {
            k.Box(c + (FerryDir(a) * (FerryR + 0.004f)) + new Vector3(0, y0 + 0.16f, 0), new Vector3(0.1f, 0.26f, 0.01f), FerryScorch, FerryFace(a));
        }

        // Darker replaced panel, stringer and the hazard band at the interstage.
        k.Box(c + (FerryDir(1.75f) * (FerryR + 0.002f)) + new Vector3(0, y0 + 0.95f, 0), new Vector3(0.26f, 0.3f, 0.02f), dark, FerryFace(1.75f));
        k.Box(c + new Vector3(-0.35f, y0 + 0.64f, 0.19f), new Vector3(0.03f, 1.2f, 0.04f), Palette.DarkIron, Yaw(0.5f));
        k.Cyl(c + new Vector3(0, y0 + 1.28f, 0), FerryR + 0.015f, 0.1f, Palette.Hazard, -1, 28);

        // Fuel-fill port on the north-east, with the return-fuel relief vent beside it.
        float fa = -0.78f;
        Vector3 port = c + (FerryDir(fa) * (FerryR + 0.01f)) + new Vector3(0, y0 + 0.26f, 0);
        k.Box(port, new Vector3(0.12f, 0.12f, 0.03f), Palette.Paint(Muted(accent), 0.4f, 0.4f), FerryFace(fa));
        k.BoltCircle(port + (FerryDir(fa) * 0.02f), 0.05f, 6, Palette.Steel);
        Vector3 vent = c + (FerryDir(-0.35f) * (FerryR + 0.02f)) + new Vector3(0, y0 + 0.55f, 0);
        k.Pipe(0.025f, Palette.Steel, vent, vent + (FerryDir(-0.35f) * 0.08f), vent + (FerryDir(-0.35f) * 0.08f) + new Vector3(0, 0.12f, 0));
        k.Cyl(vent + (FerryDir(-0.35f) * 0.08f) + new Vector3(0, 0.12f, 0), 0.035f, 0.04f, Palette.DarkIron, -1, 8);
    }

    /// <summary>The cargo hold on the south-east: its door swung open on hinges, a lit hold of crates, and a hoist boom lowering a crate to the ground.</summary>
    private static void FerryHold(Kit k, Vector3 c, Color accent)
    {
        float a = FerryHoldAngle;
        Vector3 dir = FerryDir(a);
        Vector3 side = Vector3.Up.Cross(dir);
        Basis face = FerryFace(a);
        float sill = 0.5f, h = 0.5f;
        Vector3 mid = c + (dir * FerryR) + new Vector3(0, sill + (h / 2), 0);

        // The opening: dark interior, lit crates and a lamp inside.
        k.Box(mid - (dir * 0.01f), new Vector3(0.34f, h, 0.03f), FerryDark, face);
        Material crate = Palette.Timber;
        k.Box(mid - (dir * 0.02f) + new Vector3(0, -0.15f, 0) + (side * 0.06f), new Vector3(0.16f, 0.16f, 0.02f), crate, face);
        k.Box(mid - (dir * 0.02f) + new Vector3(0, -0.15f, 0) - (side * 0.1f), new Vector3(0.12f, 0.14f, 0.02f), Palette.Oxide, face);
        k.Box(mid - (dir * 0.015f) + new Vector3(0, 0.2f, 0), new Vector3(0.14f, 0.03f, 0.02f), Palette.Glow(new Color(1f, 0.85f, 0.6f), 2.2f), face);
        k.Light(mid + (dir * 0.3f) + new Vector3(0, -0.1f, 0), new Color(1f, 0.85f, 0.6f), 1.0f, 0.9f);

        // A floodlight clamped to the hull above the door, lighting the unloading yard.
        Vector3 flood = c + (FerryDir(a + 0.5f) * (FerryR + 0.06f)) + new Vector3(0, 1.08f, 0);
        k.Rod(flood - (FerryDir(a + 0.5f) * 0.06f), flood, 0.015f, Palette.DarkIron, 6);
        k.Box(flood, new Vector3(0.1f, 0.07f, 0.06f), Palette.DarkIron, FerryFace(a + 0.5f) * Pitch(0.5f));
        k.Box(flood + (FerryDir(a + 0.5f) * 0.03f) + new Vector3(0, -0.015f, 0), new Vector3(0.08f, 0.045f, 0.02f), Palette.Glow(new Color(1f, 0.9f, 0.7f), 4f), FerryFace(a + 0.5f) * Pitch(0.5f));
        k.Light(flood + (FerryDir(a + 0.5f) * 0.5f) + new Vector3(0, -0.6f, 0), new Color(1f, 0.88f, 0.65f), 1.2f, 1.1f);

        // Hold status lamp above the door: the hold is open for unloading.
        k.Box(mid + new Vector3(0, (h / 2) + 0.08f, 0) + (side * 0.12f) + (dir * 0.02f), new Vector3(0.06f, 0.04f, 0.03f), Palette.Glow(accent, 2.4f), face);

        // Frame round the opening, hazard sill, hinge pins.
        foreach (float s in new[] { -0.19f, 0.19f })
        {
            k.Box(mid + (side * s) + (dir * 0.005f), new Vector3(0.04f, h + 0.06f, 0.035f), Palette.DarkIron, face);
            k.Rivets(mid + (side * s) + (dir * 0.025f) + new Vector3(0, -0.2f, 0), mid + (side * s) + (dir * 0.025f) + new Vector3(0, 0.2f, 0), 3, 0.022f, Palette.Steel);
        }

        k.Box(mid + new Vector3(0, -(h / 2) - 0.02f, 0) + (dir * 0.01f), new Vector3(0.42f, 0.04f, 0.05f), Palette.Hazard, face);
        k.Box(mid + new Vector3(0, (h / 2) + 0.02f, 0) + (dir * 0.01f), new Vector3(0.42f, 0.04f, 0.04f), Palette.DarkIron, face);

        // The door, swung open to the east on its hinge.
        Vector3 hinge = mid + (side * -0.21f) + (dir * 0.02f);
        Kit door = k.Group(hinge, face * Yaw(1.9f));
        door.Box(new Vector3(0.17f, 0, 0.0f), new Vector3(0.34f, h, 0.035f), FerryBody);
        door.Box(new Vector3(0.17f, 0, -0.025f), new Vector3(0.28f, h - 0.08f, 0.02f), FerryHullDark);
        door.Box(new Vector3(0.3f, 0, 0.03f), new Vector3(0.03f, 0.12f, 0.03f), Palette.Steel);
        door.Rivets(new Vector3(0.03f, -0.2f, 0.02f), new Vector3(0.03f, 0.2f, 0.02f), 3, 0.022f, Palette.Steel);

        // Folding steps from the sill to the ground.
        Vector3 top = mid + new Vector3(0, -(h / 2), 0) + (dir * 0.04f);
        Vector3 foot = new Vector3(top.X, 0.02f, top.Z) + (dir * 0.42f);
        for (int i = 0; i < 5; i++)
        {
            Vector3 at = top.Lerp(foot, (i + 0.5f) / 5f);
            k.Box(at, new Vector3(0.24f, 0.02f, 0.08f), Palette.Steel, face);
        }

        foreach (float s in new[] { -0.13f, 0.13f })
        {
            k.Rod(top + (side * s), foot + (side * s), 0.018f, Palette.Yellow, 6);
        }

        // Hoist boom over the door: a yellow arm on a pivot at the interstage, slewing as it swings crates down.
        Vector3 pivot = c + (FerryDir(a - 0.35f) * (FerryR + 0.03f)) + new Vector3(0, 1.45f, 0);
        k.Box(pivot, new Vector3(0.1f, 0.14f, 0.1f), Palette.DarkIron, FerryFace(a - 0.35f));
        k.BoltCircle(pivot + new Vector3(0, -0.075f, 0), 0.05f, 4, Palette.Steel);
        float slew = 0.25f * Mathf.Sin(k.Spin);
        Vector3 reach = FerryDir(a - 0.35f + slew);
        Vector3 tip = pivot + (reach * 0.72f) + new Vector3(0, 0.15f, 0);
        k.Rod(pivot, tip, 0.03f, Palette.Yellow, 8);
        k.Rod(pivot + new Vector3(0, -0.35f, 0) + (reach * 0.02f), pivot.Lerp(tip, 0.55f), 0.018f, Palette.DarkIron, 6);
        k.Box(pivot + new Vector3(0, -0.35f, 0), new Vector3(0.06f, 0.06f, 0.06f), Palette.DarkIron, FerryFace(a - 0.35f));
        k.Box(tip, new Vector3(0.07f, 0.07f, 0.07f), Palette.DarkIron, Yaw(-(a - 0.35f + slew)));
        k.Cyl(pivot + (reach * 0.1f) + new Vector3(0, 0.03f, 0), 0.04f, 0.07f, Palette.DarkIron, -1, 10);

        // The crate on the hook: down at the pile at frame 0, lifted and lowered again once per loop.
        float lift = 0.5f - (0.5f * Mathf.Cos(k.Spin));
        Vector3 hook = new Vector3(tip.X, 0.21f + (lift * 0.85f), tip.Z);
        k.Rod(tip, hook + new Vector3(0, 0.1f, 0), 0.01f, Palette.DarkIron, 4);
        k.Ball(hook + new Vector3(0, 0.1f, 0), 0.025f, Palette.Steel);
        Basis cr = Yaw(-(a + slew));
        k.Box(hook, new Vector3(0.2f, 0.16f, 0.2f), crate, cr);
        k.Box(hook + new Vector3(0, 0.0f, 0), new Vector3(0.21f, 0.03f, 0.21f), Palette.DarkIron, cr);
        k.Rod(hook + new Vector3(0, 0.08f, 0), hook + new Vector3(0, 0.08f, 0) + (cr * new Vector3(0.09f, 0, 0.09f)), 0.006f, Palette.DarkIron, 4);
    }

    /// <summary>The crew capsule with its hatch swung open on the south-west and a boarding ladder clipped down the hull.</summary>
    private static void FerryHatch(Kit k, Vector3 c, Color accent)
    {
        float cy = 0.3f + 1.38f;
        Material body = FerryBody;
        k.Cyl(c + new Vector3(0, cy, 0), FerryR, 0.58f, body, FerryR * 0.86f, 28);
        k.Ring(c + new Vector3(0, cy + 0.58f, 0), (FerryR * 0.86f) - 0.02f, (FerryR * 0.86f) + 0.02f, Palette.DarkIron);

        // Portholes, lit warm from inside now the crew is home.
        foreach (float a in new[] { 1.1f, 1.7f })
        {
            Vector3 dir = FerryDir(a);
            Vector3 at = c + (dir * (FerryR * 0.93f)) + new Vector3(0, cy + 0.32f, 0);
            k.Ball(at, 0.055f, Palette.Glow(new Color(1f, 0.8f, 0.55f), 1.5f));
            k.Ring(at + (dir * 0.01f), 0.05f, 0.07f, Palette.Steel, Yaw(-a) * Roll(Mathf.Pi / 2));
        }

        // The open hatch: dark doorway, a hinged door standing out, status strip beside it.
        float ha = FerryHatchAngle;
        Vector3 hd = FerryDir(ha);
        Vector3 hs = Vector3.Up.Cross(hd);
        Basis face = FerryFace(ha) * Pitch(-0.07f);
        Vector3 door = c + (hd * (FerryR * 0.93f)) + new Vector3(0, cy + 0.26f, 0);
        k.Box(door, new Vector3(0.22f, 0.32f, 0.03f), FerryDark, face);
        k.Box(door + (hd * 0.01f) + new Vector3(0, -0.17f, 0), new Vector3(0.26f, 0.035f, 0.04f), Palette.DarkIron, face);
        k.Box(door + (hd * 0.01f) + new Vector3(0, 0.17f, 0), new Vector3(0.26f, 0.035f, 0.04f), Palette.DarkIron, face);
        k.Box(door - (hd * 0.005f) + new Vector3(0, 0.08f, 0), new Vector3(0.12f, 0.04f, 0.02f), Palette.Glow(new Color(1f, 0.8f, 0.55f), 1.6f), face);
        Vector3 hinge = door + (hs * 0.12f) + (hd * 0.02f);
        Kit hatch = k.Group(hinge, FerryFace(ha) * Yaw(-1.7f));
        hatch.Box(new Vector3(-0.11f, 0, 0), new Vector3(0.22f, 0.3f, 0.035f), FerryHullDark);
        hatch.Box(new Vector3(-0.11f, 0, 0.025f), new Vector3(0.14f, 0.04f, 0.02f), Palette.Steel);
        hatch.Rivets(new Vector3(-0.2f, -0.12f, 0.02f), new Vector3(-0.2f, 0.12f, 0.02f), 3, 0.022f, Palette.Steel);
        k.Box(c + (FerryDir(ha - 0.75f) * (FerryR * 0.92f)) + new Vector3(0, cy + 0.1f, 0), new Vector3(0.12f, 0.04f, 0.03f), Palette.Glow(accent, 2.2f), FerryFace(ha - 0.75f));
        k.Rivets(c + (FerryDir(ha + 0.4f) * (FerryR * 0.97f)) + new Vector3(0, cy + 0.05f, 0), c + (FerryDir(ha + 0.4f) * (FerryR * 0.88f)) + new Vector3(0, cy + 0.5f, 0), 4, 0.022f, Palette.Steel);

        // Boarding ladder clipped down the hull from the hatch sill to the ground, standing off on brackets.
        Vector3 ladTop = c + (hd * (FerryR + 0.1f)) + new Vector3(0, cy + 0.08f, 0);
        Vector3 ladFoot = FerryAxis + (hd * (FerryR + 0.36f)) + new Vector3(0, 0.02f, 0);
        k.Ladder(ladFoot, ladTop, hd, Palette.Steel);
        foreach (float f in new[] { 0.45f, 0.8f })
        {
            Vector3 at = ladFoot.Lerp(ladTop, f);
            Vector3 hull = c + (hd * (FerryR + 0.01f));
            k.Rod(at, new Vector3(hull.X, at.Y, hull.Z), 0.012f, Palette.DarkIron, 4);
        }

        k.Cyl(ladFoot - new Vector3(0, 0.02f, 0), 0.1f, 0.03f, FerryDirt, 0.06f, 8);
    }

    /// <summary>Service module, nose cone, comms mast with turning dish, and the blinking tip beacon.</summary>
    private static void FerryNose(Kit k, Vector3 c, Color accent)
    {
        float ny = 0.3f + 1.38f + 0.58f;
        Material body = FerryBody;
        Material dark = FerryHullDark;
        k.Cyl(c + new Vector3(0, ny, 0), FerryR * 0.86f, 0.18f, dark, FerryR * 0.8f, 28);
        foreach (float a in new[] { 0.6f, 2.2f, 3.8f, 5.4f })
        {
            k.Box(c + new Vector3(Mathf.Cos(a) * FerryR * 0.85f, ny + 0.09f, Mathf.Sin(a) * FerryR * 0.85f), new Vector3(0.06f, 0.08f, 0.06f), Palette.DarkIron, Yaw(-a));
        }

        k.Cyl(c + new Vector3(0, ny + 0.18f, 0), FerryR * 0.8f, 0.7f, body, 0.05f, 28);
        k.Cyl(c + new Vector3(0, ny + 0.4f, 0), (FerryR * 0.8f * 0.72f) + 0.012f, 0.06f, Palette.Oxide, (FerryR * 0.8f * 0.64f) + 0.012f, 28);
        k.Cyl(c + new Vector3(0, ny + 0.86f, 0), 0.06f, 0.1f, Palette.Steel, 0.01f, 12);
        k.Rod(c + new Vector3(0, ny + 0.94f, 0), c + new Vector3(0, ny + 1.1f, 0), 0.008f, Palette.Steel, 4);

        // Re-entry scorch on the windward side of the nose.
        k.Box(c + (FerryDir(-2.4f) * 0.25f) + new Vector3(0, ny + 0.4f, 0), new Vector3(0.16f, 0.3f, 0.01f), FerryScorch, FerryFace(-2.4f) * Pitch(-0.35f));

        // Comms mast raised from the service module on the north-west, with a turning dish.
        Vector3 m0 = c + (FerryDir(-2.0f) * (FerryR * 0.86f)) + new Vector3(0, ny + 0.05f, 0);
        Vector3 m1 = m0 + (FerryDir(-2.0f) * 0.22f) + new Vector3(0, 0.5f, 0);
        k.Box(m0, new Vector3(0.08f, 0.1f, 0.08f), Palette.DarkIron, Yaw(2.0f));
        k.Rod(m0, m1, 0.02f, Palette.Steel, 8);
        Kit dish = k.Group(m1, Yaw(k.Spin));
        dish.Box(new Vector3(0.05f, 0, 0), new Vector3(0.1f, 0.025f, 0.025f), Palette.DarkIron);
        Kit bowl = dish.Group(new Vector3(0.1f, 0, 0), Roll(0.8f));
        bowl.Cyl(Vector3.Zero, 0.04f, 0.06f, dark, 0.17f, 18);
        bowl.Cyl(new Vector3(0, 0.055f, 0), 0.16f, 0.01f, Palette.Steel, 0.17f, 18);
        bowl.Rod(new Vector3(0, 0.06f, 0), new Vector3(0, 0.16f, 0), 0.01f, Palette.Steel, 4);

        // Beacon on the tip: a 4-on, 4-off beat, red so the colony can see the ferry is down.
        bool blink = ((int)(k.Phase * 16) % 8) < 4;
        Vector3 beacon = c + new Vector3(0, ny + 1.12f, 0);
        k.Ball(beacon, 0.03f, Palette.Glow(new Color(1f, 0.28f, 0.2f), blink ? 3f : 0.4f));
        if (blink)
        {
            k.Light(beacon, new Color(1f, 0.3f, 0.2f), 0.35f, 0.25f);
        }

        k.Ball(m1 + new Vector3(0, 0.06f, 0), 0.025f, Palette.Glow(accent, ((int)(k.Phase * 16) % 4) < 2 ? 2.4f : 0.8f));
    }

    /// <summary>Unloaded cargo on the south-east, return-fuel drums and their hose on the north-east, a tarp and a tool chest.</summary>
    private static void FerryYard(Kit k, Color accent)
    {
        // Crate pile and pallet where the hoist sets down.
        k.Slab(2.14f, 1.88f, 0.66f, 0.56f, 0.05f, Palette.Timber, 0);
        for (int i = 0; i < 4; i++)
        {
            k.Box(new Vector3(2.2f + (i * 0.18f), 0.06f, 2.16f), new Vector3(0.025f, 0.02f, 0.56f), Palette.DarkIron);
        }

        k.Box(new Vector3(2.64f, 0.16f, 2.0f), new Vector3(0.22f, 0.22f, 0.2f), Palette.Timber, Yaw(0.1f));
        k.Box(new Vector3(2.64f, 0.16f, 2.0f), new Vector3(0.23f, 0.03f, 0.21f), Palette.DarkIron, Yaw(0.1f));
        k.Box(new Vector3(2.62f, 0.14f, 2.3f), new Vector3(0.22f, 0.18f, 0.22f), Palette.Oxide, Yaw(-0.15f));
        k.Rivets(new Vector3(2.52f, 0.19f, 2.42f), new Vector3(2.72f, 0.19f, 2.4f), 3, 0.022f, Palette.Steel);
        k.Box(new Vector3(2.62f, 0.35f, 2.04f), new Vector3(0.16f, 0.15f, 0.16f), Palette.Timber, Yaw(-0.3f));

        // Sacks under a cargo net by the steps.
        Material sack = Palette.Weathered(new Color(0.56f, 0.5f, 0.38f), 0f, 0.9f, rust: 0f, grime: 0.5f, streaks: 0.1f, wear: 0.3f);
        foreach ((float x, float z, float s) in new[] { (2.5f, 2.66f, 0.1f), (2.66f, 2.74f, 0.09f), (2.38f, 2.76f, 0.09f) })
        {
            k.Cyl(new Vector3(x, 0, z), s, 0.11f, sack, s * 0.7f, 9);
        }

        k.Rod(new Vector3(2.3f, 0.06f, 2.6f), new Vector3(2.76f, 0.08f, 2.84f), 0.008f, Palette.Rubber, 4);
        k.Rod(new Vector3(2.3f, 0.08f, 2.86f), new Vector3(2.74f, 0.07f, 2.6f), 0.008f, Palette.Rubber, 4);

        // Return-fuel drums on the north-east, hosed to the fill port.
        Material drum = Palette.Weathered(new Color(0.42f, 0.2f, 0.12f), 0.3f, 0.5f, rust: 0.4f, grime: 0.6f, streaks: 0.4f, wear: 0.6f);
        foreach ((float x, float z) in new[] { (2.55f, 0.42f), (2.78f, 0.6f) })
        {
            k.Cyl(new Vector3(x, 0, z), 0.11f, 0.3f, drum, -1, 14);
            k.Ring(new Vector3(x, 0.1f, z), 0.105f, 0.12f, Palette.DarkIron);
            k.Ring(new Vector3(x, 0.22f, z), 0.105f, 0.12f, Palette.DarkIron);
            k.Cyl(new Vector3(x + 0.04f, 0.3f, z), 0.025f, 0.02f, Palette.Steel, -1, 8);
        }

        k.Cyl(new Vector3(2.3f, 0, 0.25f), 0.11f, 0.3f, drum, -1, 14);
        k.Box(new Vector3(2.62f, 0.14f, 0.82f), new Vector3(0.3f, 0.12f, 0.12f), drum, Yaw(0.6f) * Pitch(0));
        Vector3 port = FerryAxis + new Vector3(0, FerrySkirt, 0) + (FerryDir(-0.78f) * (FerryR + 0.04f)) + new Vector3(0, 0.56f, 0);
        k.Pipe(0.022f, Palette.Rubber, port, port + new Vector3(0.18f, -0.3f, -0.12f), new Vector3(2.32f, 0.1f, 0.5f), new Vector3(2.55f, 0.32f, 0.42f));
        k.Valve(new Vector3(2.45f, 0.0f, 0.62f), Palette.Paint(Muted(accent), 0.3f, 0.5f));

        // A pump handcart between the drums and the legs.
        k.Box(new Vector3(2.22f, 0.12f, 0.68f), new Vector3(0.16f, 0.12f, 0.12f), Palette.DarkIron, Yaw(0.3f));
        k.Cyl(new Vector3(2.22f, 0.18f, 0.68f), 0.035f, 0.14f, Palette.Yellow, -1, 8);
        k.Ring(new Vector3(2.14f, 0.06f, 0.72f), 0.03f, 0.055f, Palette.Rubber, Yaw(0.3f) * Roll(Mathf.Pi / 2));

        // A cargo pod in the ferry's own paint, unloaded and strapped to skids, with stones chocking it.
        Vector3 p0 = new Vector3(0.2f, 0.16f, 2.56f), p1 = new Vector3(0.62f, 0.16f, 2.68f);
        foreach (float f in new[] { 0.2f, 0.8f })
        {
            Vector3 at = p0.Lerp(p1, f);
            k.Box(new Vector3(at.X, 0.03f, at.Z), new Vector3(0.05f, 0.05f, 0.3f), Palette.DarkIron, Yaw(-0.28f));
            k.Box(at, new Vector3(0.04f, 0.27f, 0.27f), Palette.Rubber, Yaw(-0.28f));
        }

        k.Rod(p0, p1, 0.12f, FerryBody, 16);
        k.Ball(p0, 0.12f, FerryHullDark);
        k.Ball(p1, 0.12f, FerryBody);
        k.Rivets(p0 + new Vector3(0.05f, 0.11f, 0.01f), p1 + new Vector3(-0.05f, 0.11f, -0.01f), 5, 0.022f, Palette.Steel);
        k.Box(p0.Lerp(p1, 0.5f) + new Vector3(0, 0.02f, 0.12f), new Vector3(0.12f, 0.06f, 0.02f), Palette.Hazard, Yaw(-0.28f));
        foreach ((float x, float z) in new[] { (0.16f, 2.36f), (0.72f, 2.88f), (0.34f, 2.84f) })
        {
            k.Ball(new Vector3(x, 0.03f, z), 0.035f, Palette.DarkIron, true);
        }

        k.Box(new Vector3(0.9f, 0.08f, 2.7f), new Vector3(0.26f, 0.14f, 0.14f), Palette.Oxide, Yaw(-0.1f));
        k.Box(new Vector3(0.9f, 0.16f, 2.7f), new Vector3(0.12f, 0.025f, 0.03f), Palette.Steel, Yaw(-0.1f));

        // Ground lamp at the hold steps.
        Vector3 lamp = new Vector3(1.72f, 0, 2.5f);
        k.Rod(lamp, lamp + new Vector3(0, 0.36f, 0), 0.015f, Palette.DarkIron, 6);
        k.Box(lamp + new Vector3(0, 0.38f, 0), new Vector3(0.08f, 0.05f, 0.06f), Palette.DarkIron);
        k.Box(lamp + new Vector3(-0.02f, 0.36f, 0.02f), new Vector3(0.05f, 0.025f, 0.03f), Palette.Glow(new Color(1f, 0.85f, 0.6f), 4f));
        k.Light(lamp + new Vector3(0.15f, 0.25f, -0.15f), new Color(1f, 0.85f, 0.6f), 0.8f, 0.8f);
    }
}
