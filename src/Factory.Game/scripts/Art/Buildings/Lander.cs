using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The Colony Lander: the colonists' descent craft, set down on scorched ground and opened up as the first base.</summary>
    private static ModelDef LanderModel => new("lander", 3, 3, 2.65f, LanderBuild, Frames: 16, Fps: 8, Glows: true, Reach: 1.4f, Overhang: 0.15f, Puffs: [(new Vector3(2.18f, 0.86f, 2.3f), Emit.Sparks), (new Vector3(0.62f, 1.55f, 1.05f), Emit.Steam)]);

    private static Material LanderScorch => Palette.Weathered(new Color(0.09f, 0.075f, 0.06f), 0f, 1f, rust: 0f, grime: 0.4f, streaks: 0f, wear: 0f);

    private static Material LanderDirt => Palette.Weathered(new Color(0.3f, 0.24f, 0.17f), 0f, 1f, rust: 0f, grime: 0.6f, streaks: 0f, wear: 0f);

    private static Material LanderDark => Palette.Paint(new Color(0.04f, 0.035f, 0.03f), 0, 1);

    private static void LanderBuild(Kit k, Color accent)
    {
        const float deckY = 0.4f, deckH = 0.26f, top = deckY + deckH;

        LanderGround(k);
        LanderLegs(k);
        LanderDescentStage(k, deckY, top);
        LanderCapsule(k, top, accent);
        LanderCargoBay(k, top, accent);
        LanderCrane(k, top);
        LanderYard(k, top);
    }

    /// <summary>Scorched, fused ground under the engines, ragged at the edge.</summary>
    private static void LanderGround(Kit k)
    {
        k.Cyl(new Vector3(1.5f, 0, 1.45f), 1.32f, 0.008f, LanderScorch, -1, 13);
        k.Cyl(new Vector3(1.32f, 0, 1.62f), 1.18f, 0.01f, LanderScorch, -1, 11);
        k.Cyl(new Vector3(1.72f, 0, 1.3f), 1.1f, 0.01f, LanderScorch, -1, 9);
        k.Cyl(new Vector3(1.45f, 0, 1.4f), 0.55f, 0.014f, Palette.Weathered(new Color(0.06f, 0.05f, 0.045f), 0.3f, 0.35f, rust: 0f, grime: 0.2f, streaks: 0f, wear: 0f), -1, 10);
    }

    /// <summary>Four splayed legs with shock struts, their pads dug into heaped dirt.</summary>
    private static void LanderLegs(Kit k)
    {
        foreach ((float px, float pz, float hx, float hz) in new[] { (0.28f, 0.34f, 0.72f, 0.72f), (2.74f, 0.3f, 2.3f, 0.72f), (0.24f, 2.68f, 0.72f, 2.2f), (2.78f, 2.62f, 2.3f, 2.2f) })
        {
            Vector3 pad = new Vector3(px, 0.02f, pz);
            Vector3 hip = new Vector3(hx, 0.52f, hz);
            Vector3 knee = new Vector3(Mathf.Lerp(px, hx, 0.4f), 0.36f, Mathf.Lerp(pz, hz, 0.4f));

            // Dirt pushed up round the pad as it dug in.
            k.Cyl(pad + new Vector3(0, -0.02f, 0), 0.24f, 0.05f, LanderDirt, 0.12f, 9);
            k.Cyl(pad, 0.17f, 0.05f, Palette.HullDark, 0.12f, 14);
            k.BoltCircle(pad + new Vector3(0, 0.05f, 0), 0.09f, 5, Palette.Steel);

            // Main leg: a piston in a sleeve, then the upper strut to the deck.
            k.Rod(pad + new Vector3(0, 0.05f, 0), knee, 0.032f, Palette.Steel, 10);
            k.Rod(knee, hip, 0.05f, Palette.HullDark, 10);
            k.Cyl(knee - new Vector3(0, 0.03f, 0), 0.06f, 0.06f, Palette.Rubber, -1, 10);
            k.Rod(pad + new Vector3(0, 0.05f, 0), new Vector3(Mathf.Lerp(px, hx, 0.7f), 0.4f, pz < 1.5f ? 0.55f : 2.42f), 0.022f, Palette.DarkIron, 6);
            k.Ball(hip, 0.06f, Palette.DarkIron);
        }
    }

    /// <summary>The descent stage: a dark deck on a girder frame, propellant tanks and the scorched engine bells beneath.</summary>
    private static void LanderDescentStage(Kit k, float deckY, float top)
    {
        // Engine bells and tanks under the deck.
        k.Cyl(new Vector3(1.45f, 0.06f, 1.42f), 0.34f, deckY - 0.06f, Palette.Weathered(new Color(0.16f, 0.13f, 0.11f), 0.6f, 0.5f, rust: 0.3f, grime: 0.8f, streaks: 0.3f, wear: 0.5f), 0.16f, 20);
        k.Ring(new Vector3(1.45f, 0.08f, 1.42f), 0.31f, 0.35f, Palette.DarkIron);
        foreach ((float x, float z) in new[] { (0.85f, 1.0f), (2.05f, 1.0f), (0.88f, 1.95f), (2.0f, 1.98f) })
        {
            k.Ball(new Vector3(x, deckY - 0.12f, z), 0.17f, Palette.Weathered(new Color(0.5f, 0.47f, 0.42f), 0.4f, 0.4f, rust: 0.2f, grime: 0.7f, streaks: 0.5f, wear: 0.6f));
            k.Rod(new Vector3(x, deckY - 0.3f, z), new Vector3(x, deckY, z), 0.02f, Palette.DarkIron, 6);
        }

        // The deck: octagon-cut dark plate with a bright worn rim.
        k.Bevel(0.42f, 0.48f, 2.18f, 1.98f, top - deckY, 0.3f, Palette.HullDark, deckY);
        k.Bevel(0.4f, 0.46f, 2.22f, 2.02f, 0.04f, 0.31f, Palette.Steel, top - 0.04f);
        k.Rivets(new Vector3(0.75f, deckY + 0.13f, 2.495f), new Vector3(2.25f, deckY + 0.13f, 2.495f), 14, 0.016f, Palette.Steel);
        k.Rivets(new Vector3(2.625f, deckY + 0.13f, 0.8f), new Vector3(2.625f, deckY + 0.13f, 2.15f), 10, 0.016f, Palette.Steel);
        k.Rivets(new Vector3(0.395f, deckY + 0.13f, 0.8f), new Vector3(0.395f, deckY + 0.13f, 2.15f), 10, 0.016f, Palette.Steel);

        // A side panel stripped off for parts: dark ribs showing through on the south face.
        k.Box(new Vector3(1.02f, deckY + 0.13f, 2.49f), new Vector3(0.42f, 0.18f, 0.02f), LanderDark);
        for (int i = 0; i < 4; i++)
        {
            k.Box(new Vector3(0.86f + (i * 0.11f), deckY + 0.13f, 2.495f), new Vector3(0.03f, 0.18f, 0.03f), Palette.Rust);
        }

        // A thruster block on each south corner.
        foreach (float x in new[] { 0.62f, 2.4f })
        {
            k.Box(new Vector3(x, deckY + 0.12f, 2.38f), new Vector3(0.16f, 0.14f, 0.16f), Palette.DarkIron, Yaw(0.785f));
            k.Cyl(new Vector3(x, deckY - 0.04f, 2.38f), 0.05f, 0.1f, LanderScorch, 0.035f, 10);
        }
    }

    /// <summary>The crew capsule: a tapered hull with a heat-shield collar, windows, thruster quads, a hatch and a mast.</summary>
    private static void LanderCapsule(Kit k, float top, Color accent)
    {
        Vector3 c = new Vector3(1.12f, top, 1.18f);
        k.Cyl(c, 0.68f, 0.08f, Palette.DarkIron, 0.7f, 24);
        k.BoltCircle(c + new Vector3(0, 0.08f, 0), 0.62f, 18, Palette.Steel);
        k.Cyl(c + new Vector3(0, 0.08f, 0), 0.62f, 0.82f, Palette.Hull, 0.42f, 24);
        k.Ring(c + new Vector3(0, 0.38f, 0), 0.54f, 0.565f, Palette.HullDark);
        k.Ring(c + new Vector3(0, 0.66f, 0), 0.46f, 0.485f, Palette.HullDark);
        k.Cyl(c + new Vector3(0, 0.9f, 0), 0.42f, 0.1f, Palette.Steel, 0.3f, 20);
        k.Cyl(c + new Vector3(0, 1.0f, 0), 0.26f, 0.06f, Palette.HullDark, 0.24f, 16);
        k.BoltCircle(c + new Vector3(0, 1.06f, 0), 0.19f, 8, Palette.Steel);

        // A patch of riveted iron plate bolted over a breach, and a newer, cleaner panel beside it.
        Basis face = Yaw(-0.5f) * Pitch(-0.24f);
        Vector3 patch = c + new Vector3(-0.28f, 0.34f, 0.5f);
        k.Box(patch, new Vector3(0.3f, 0.22f, 0.03f), Palette.Iron, face);
        k.Rivets(patch + (face * new Vector3(-0.12f, 0.09f, 0.02f)), patch + (face * new Vector3(0.12f, 0.09f, 0.02f)), 5, 0.012f, Palette.Steel);
        k.Rivets(patch + (face * new Vector3(-0.12f, -0.09f, 0.02f)), patch + (face * new Vector3(0.12f, -0.09f, 0.02f)), 5, 0.012f, Palette.Steel);
        Basis face2 = Yaw(0.95f) * Pitch(-0.24f);
        k.Box(c + new Vector3(0.47f, 0.3f, 0.36f), new Vector3(0.26f, 0.3f, 0.03f), Palette.Weathered(new Color(0.66f, 0.63f, 0.56f), 0.08f, 0.45f, rust: 0f, grime: 0.25f, streaks: 0.2f, wear: 0.5f, panel: 0.5f, wearColor: new Color(0.88f, 0.86f, 0.82f)), face2);

        // Windows on the camera side, lit warm from inside.
        Material warm = Palette.Glow(new Color(1f, 0.78f, 0.5f), 1.6f);
        foreach (float a in new[] { 0.1f, 0.55f })
        {
            Basis w = Yaw(-a) * Pitch(-0.27f);
            Vector3 at = c + new Vector3(Mathf.Sin(a) * 0.52f, 0.58f, Mathf.Cos(a) * 0.52f);
            k.Box(at, new Vector3(0.2f, 0.13f, 0.05f), Palette.HullDark, w);
            k.Box(at + (w * new Vector3(0, 0, 0.016f)), new Vector3(0.15f, 0.085f, 0.04f), warm, w);
        }

        k.Light(c + new Vector3(0.3f, 0.58f, 0.6f), new Color(1f, 0.78f, 0.5f), 0.8f, 0.6f);

        // Thruster quads round the shoulder.
        foreach (float a in new[] { 1.1f, 2.6f, 4.2f })
        {
            Vector3 at = c + new Vector3(Mathf.Sin(a) * 0.5f, 0.6f, Mathf.Cos(a) * 0.5f);
            k.Box(at, new Vector3(0.1f, 0.1f, 0.1f), Palette.DarkIron, Yaw(a));
            k.Ball(at + new Vector3(Mathf.Sin(a) * 0.07f, 0, Mathf.Cos(a) * 0.07f), 0.03f, LanderScorch);
        }

        // Vent pipe off the west shoulder (coolant boil-off).
        k.Pipe(0.03f, Palette.Steel, c + new Vector3(-0.42f, 0.4f, -0.1f), c + new Vector3(-0.55f, 0.4f, -0.12f), c + new Vector3(-0.55f, 0.36f, -0.13f));

        // The mast: an aerial with a turning dish and a blinking beacon.
        Vector3 m0 = c + new Vector3(0.12f, 1.06f, -0.06f);
        Vector3 m1 = m0 + new Vector3(0, 0.8f, 0);
        k.Rod(m0, m1, 0.025f, Palette.Steel, 8);
        k.Rod(m0 + new Vector3(0, 0.2f, 0), m0 + new Vector3(0.14f, 0, 0.06f), 0.01f, Palette.DarkIron, 4);
        k.Rod(m0 + new Vector3(0, 0.2f, 0), m0 + new Vector3(-0.12f, 0, 0.08f), 0.01f, Palette.DarkIron, 4);
        Kit dish = k.Group(m0 + new Vector3(0, 0.5f, 0), Yaw(k.Spin));
        dish.Box(new Vector3(0.06f, 0, 0), new Vector3(0.12f, 0.03f, 0.03f), Palette.DarkIron);
        Kit bowl = dish.Group(new Vector3(0.12f, 0, 0), Roll(0.7f));
        bowl.Cyl(Vector3.Zero, 0.05f, 0.08f, Palette.HullDark, 0.24f, 20);
        bowl.Cyl(new Vector3(0, 0.075f, 0), 0.22f, 0.012f, Palette.Steel, 0.23f, 20);
        bowl.Rod(new Vector3(0, 0.08f, 0), new Vector3(0, 0.22f, 0), 0.012f, Palette.Steel, 4);
        bool blink = ((int)(k.Phase * 16) % 4) == 0;
        k.Ball(m1, 0.035f, Palette.Glow(new Color(1f, 0.28f, 0.2f), blink ? 2.6f : 0.4f));
        if (blink)
        {
            k.Light(m1, new Color(1f, 0.3f, 0.2f), 0.5f, 0.4f);
        }

        k.Ball(m0 + new Vector3(0, 0.7f, 0), 0.03f, Palette.Glow(accent, 2f));
    }

    /// <summary>The cargo bay on the east: its south door dropped as a ramp, the fabricator working inside.</summary>
    private static void LanderCargoBay(Kit k, float top, Color accent)
    {
        const float x0 = 1.78f, x1 = 2.56f, z0 = 0.62f, z1 = 2.38f, h = 0.66f;
        k.Bevel(x0, z0, x1 - x0, z1 - z0, h, 0.08f, Palette.Hull, top);
        k.Slab(x0 - 0.02f, z0 - 0.02f, x1 - x0 + 0.04f, z1 - z0 + 0.04f, 0.05f, Palette.Hull, top + h);
        k.Slab(x0 + 0.08f, z0 + 0.12f, x1 - x0 - 0.16f, 0.5f, 0.04f, Palette.HullDark, top + h + 0.05f);
        k.Clutter(x0 + 0.08f, z0 + 0.7f, x1 - x0 - 0.16f, 0.45f, top + h + 0.05f, 31, 4, Palette.HullDark);

        // A round roof hatch on a dark panel, and a strapped-down spare canister.
        float roof = top + h + 0.05f;
        k.Slab(x0 + 0.06f, 1.72f, x1 - x0 - 0.12f, 0.56f, 0.03f, Palette.HullDark, roof);
        k.Cyl(new Vector3(x0 + 0.26f, roof + 0.03f, 2.0f), 0.17f, 0.05f, Palette.DarkIron, 0.15f, 20);
        k.BoltCircle(new Vector3(x0 + 0.26f, roof + 0.08f, 2.0f), 0.12f, 8, Palette.Steel);
        k.Box(new Vector3(x0 + 0.26f, roof + 0.09f, 2.16f), new Vector3(0.12f, 0.03f, 0.04f), Palette.Steel);
        k.Rod(new Vector3(x1 - 0.14f, roof + 0.1f, 1.78f), new Vector3(x1 - 0.14f, roof + 0.1f, 2.22f), 0.08f, Palette.Weathered(new Color(0.58f, 0.55f, 0.48f), 0.5f, 0.35f, rust: 0.15f, grime: 0.5f, streaks: 0.4f, wear: 0.7f), 14);
        foreach (float z in new[] { 1.88f, 2.12f })
        {
            k.Ring(new Vector3(x1 - 0.14f, roof + 0.1f, z), 0.075f, 0.095f, Palette.Rubber, Pitch(Mathf.Pi / 2));
        }

        k.Rivets(new Vector3(x1 + 0.005f, top + h - 0.06f, z0 + 0.15f), new Vector3(x1 + 0.005f, top + h - 0.06f, z1 - 0.15f), 12, 0.015f, Palette.Steel);
        k.Rivets(new Vector3(x1 + 0.005f, top + 0.08f, z0 + 0.15f), new Vector3(x1 + 0.005f, top + 0.08f, z1 - 0.15f), 12, 0.015f, Palette.Steel);
        k.Vent(new Vector3(x1 + 0.01f, top + 0.38f, 1.1f), 0.36f, 0.18f, Vector3.Right, Palette.Steel);

        // The open door: a dark bay, the lit fabricator and its arm.
        float cx = (x0 + x1) / 2;
        k.Box(new Vector3(cx, top + 0.3f, z1 + 0.005f), new Vector3(0.6f, 0.52f, 0.02f), LanderDark);
        k.Box(new Vector3(cx, top + 0.58f, z1 + 0.02f), new Vector3(0.7f, 0.06f, 0.04f), Palette.Hazard);
        foreach (float sx in new[] { cx - 0.33f, cx + 0.33f })
        {
            k.Box(new Vector3(sx, top + 0.3f, z1 + 0.02f), new Vector3(0.05f, 0.56f, 0.04f), Palette.HullDark);
        }

        Material lit = Palette.Glow(accent, 1.8f);
        k.Box(new Vector3(cx, top + 0.08f, z1 - 0.06f), new Vector3(0.46f, 0.06f, 0.1f), lit);
        k.Box(new Vector3(cx - 0.16f, top + 0.42f, z1 - 0.02f), new Vector3(0.08f, 0.05f, 0.02f), lit);
        Kit arm = k.Group(new Vector3(cx + 0.12f, top + 0.46f, z1 - 0.04f), Roll(0.5f * Mathf.Sin(k.Spin * 2)));
        arm.Rod(Vector3.Zero, new Vector3(-0.14f, -0.22f, 0.02f), 0.022f, Palette.Steel, 6);
        arm.Ball(new Vector3(-0.14f, -0.24f, 0.02f), 0.03f, Palette.Glow(new Color(1f, 0.95f, 0.8f), (k.Phase * 4 % 1) < 0.5f ? 4f : 1.5f));
        k.Light(new Vector3(cx, top + 0.25f, z1 + 0.25f), accent, 1.2f, 1.4f);

        // The door lowered as a ramp onto the ground, with treads and side rails.
        Vector3 hinge = new Vector3(cx, top, z1 + 0.02f);
        Vector3 foot = new Vector3(cx, 0.03f, 3.1f);
        Vector3 run = foot - hinge;
        float tilt = Mathf.Atan2(run.Y, run.Z);
        Basis ramp = Pitch(tilt);
        k.Box(hinge.Lerp(foot, 0.5f), new Vector3(0.62f, 0.04f, run.Length()), Palette.HullDark, ramp);
        for (int i = 1; i < 7; i++)
        {
            Vector3 at = hinge.Lerp(foot, i / 7f) + new Vector3(0, 0.025f, 0);
            k.Rod(at - new Vector3(0.26f, 0, 0), at + new Vector3(0.26f, 0, 0), 0.012f, Palette.Steel, 5);
        }

        foreach (float sx in new[] { -0.3f, 0.3f })
        {
            k.Rod(hinge + new Vector3(sx, 0.03f, 0), foot + new Vector3(sx, 0.03f, 0), 0.018f, Palette.Hazard, 6);
        }

        k.Rod(hinge + new Vector3(-0.34f, 0, 0), hinge + new Vector3(0.34f, 0, 0), 0.03f, Palette.DarkIron, 10);
        k.Ball(new Vector3(x1 - 0.06f, top + h + 0.1f, z1 - 0.06f), 0.03f, Palette.Glow(accent, 2.2f));

        // A whip aerial on the bay roof.
        k.Rod(new Vector3(x1 - 0.12f, top + h + 0.05f, z0 + 0.12f), new Vector3(x1 - 0.12f, top + h + 0.75f, z0 + 0.12f), 0.012f, Palette.Steel, 4);

        // A solar wing folded out from the east roof edge on a prop.
        Basis wing = Roll(0.4f);
        Vector3 hingeE = new Vector3(x1, top + h, 1.45f);
        k.Box(hingeE + (wing * new Vector3(0.22f, 0, 0)), new Vector3(0.44f, 0.03f, 0.9f), Palette.HullDark, wing);
        k.Box(hingeE + (wing * new Vector3(0.22f, 0.02f, 0)), new Vector3(0.4f, 0.012f, 0.84f), Palette.Cells, wing);
        k.Rod(new Vector3(x1 + 0.02f, top + 0.15f, 1.45f), hingeE + (wing * new Vector3(0.32f, -0.02f, 0)), 0.016f, Palette.DarkIron, 6);
        k.Rod(hingeE + new Vector3(0, 0.01f, -0.45f), hingeE + new Vector3(0, 0.01f, 0.45f), 0.022f, Palette.Steel, 8);
    }

    /// <summary>A davit crane on the south-west of the deck, swinging crates down to the yard.</summary>
    private static void LanderCrane(Kit k, float top)
    {
        Vector3 post = new Vector3(0.6f, top, 2.2f);
        k.Cyl(post, 0.09f, 0.06f, Palette.DarkIron, -1, 10);
        k.BoltCircle(post + new Vector3(0, 0.06f, 0), 0.07f, 6, Palette.Steel);
        k.Cyl(post, 0.045f, 0.95f, Palette.Yellow, 0.04f, 10);
        Vector3 tip = new Vector3(0.2f, top + 0.92f, 2.75f);
        k.Rod(post + new Vector3(0, 0.9f, 0), tip, 0.035f, Palette.Yellow, 8);
        k.Rod(post + new Vector3(0, 0.5f, 0), post.Lerp(tip, 0.6f) + new Vector3(0, 0.5f, 0), 0.02f, Palette.DarkIron, 6);
        k.Cyl(post + new Vector3(0.06f, 0.22f, 0.05f), 0.06f, 0.1f, Palette.DarkIron, -1, 10);
        k.Box(tip + new Vector3(0, -0.02f, 0), new Vector3(0.07f, 0.07f, 0.07f), Palette.DarkIron);

        // A work lamp on the post lighting the yard.
        Vector3 lamp = post + new Vector3(-0.06f, 0.98f, 0.04f);
        k.Box(lamp, new Vector3(0.09f, 0.06f, 0.06f), Palette.DarkIron);
        k.Box(lamp + new Vector3(-0.02f, -0.02f, 0.03f), new Vector3(0.06f, 0.03f, 0.02f), Palette.Glow(new Color(1f, 0.85f, 0.6f), 3f));
        k.Light(lamp + new Vector3(-0.15f, -0.1f, 0.2f), new Color(1f, 0.85f, 0.6f), 1.4f, 1.2f);

        // The load: a crate swinging gently as it is lowered and raised.
        float lift = 0.5f - (0.5f * Mathf.Cos(k.Spin));
        float sway = 0.03f * Mathf.Sin(k.Spin * 2);
        Vector3 hook = new Vector3(tip.X + sway, 0.3f + (lift * 0.5f), tip.Z);
        k.Rod(tip, hook + new Vector3(0, 0.14f, 0), 0.012f, Palette.DarkIron, 4);
        k.Rod(hook + new Vector3(0, 0.14f, 0), hook + new Vector3(-0.08f, 0.04f, 0), 0.011f, Palette.DarkIron, 4);
        k.Rod(hook + new Vector3(0, 0.14f, 0), hook + new Vector3(0.08f, 0.04f, 0), 0.011f, Palette.DarkIron, 4);
        k.Box(hook - new Vector3(0, 0.06f, 0), new Vector3(0.2f, 0.2f, 0.2f), Palette.Timber);
        k.Box(hook - new Vector3(0, 0.06f, 0), new Vector3(0.21f, 0.04f, 0.21f), Palette.DarkIron);
    }

    /// <summary>Supplies unloaded round the lander, and cables run out across the ground.</summary>
    private static void LanderYard(Kit k, float top)
    {
        // Crates and a hull cargo pod stacked in the south-west.
        k.Slab(0.04f, 2.3f, 0.26f, 0.26f, 0.24f, Palette.Timber);
        k.Slab(0.04f, 2.3f, 0.26f, 0.04f, 0.24f, Palette.DarkIron);
        k.Slab(0.1f, 2.62f, 0.3f, 0.24f, 0.22f, Palette.Timber);
        k.Slab(0.12f, 2.64f, 0.26f, 0.2f, 0.2f, Palette.Timber, 0.22f);
        k.Box(new Vector3(0.25f, 0.11f, 2.88f), new Vector3(0.28f, 0.03f, 0.25f), Palette.DarkIron);
        k.Box(new Vector3(1.0f, 0.1f, 2.86f), new Vector3(0.42f, 0.2f, 0.22f), Palette.Hull, Yaw(0.12f));
        k.Box(new Vector3(1.0f, 0.1f, 2.975f), new Vector3(0.3f, 0.06f, 0.02f), Palette.Hazard, Yaw(0.12f));
        k.Rivets(new Vector3(0.82f, 0.205f, 2.86f), new Vector3(1.18f, 0.205f, 2.82f), 5, 0.014f, Palette.Steel);

        // Barrels and a crate by the north-east leg.
        foreach ((float x, float z) in new[] { (2.6f, 0.06f), (2.82f, 0.12f) })
        {
            k.Cyl(new Vector3(x, 0, z + 0.08f), 0.08f, 0.22f, Palette.Oxide, -1, 12);
            k.Ring(new Vector3(x, 0.15f, z + 0.08f), 0.075f, 0.088f, Palette.DarkIron);
        }

        k.Slab(2.84f, 0.95f, 0.15f, 0.3f, 0.18f, Palette.Timber);

        // A hand rail along the south deck edge and a ladder down to the ground.
        foreach (float x in new[] { 0.85f, 1.25f, 1.65f })
        {
            k.Rod(new Vector3(x, top, 2.4f), new Vector3(x, top + 0.24f, 2.4f), 0.012f, Palette.Steel, 5);
        }

        k.Rod(new Vector3(0.85f, top + 0.24f, 2.4f), new Vector3(1.65f, top + 0.24f, 2.4f), 0.012f, Palette.Steel, 5);
        k.Rod(new Vector3(0.85f, top + 0.13f, 2.4f), new Vector3(1.65f, top + 0.13f, 2.4f), 0.01f, Palette.Steel, 5);
        k.Ladder(new Vector3(1.45f, 0, 2.78f), new Vector3(1.45f, top + 0.02f, 2.5f), Vector3.Back, Palette.Steel);

        // Power cables from the deck out across the ground, to a junction box west of the lander.
        Vector3 jb = new Vector3(0.1f, 0, 1.35f);
        k.Slab(jb.X - 0.06f, jb.Z - 0.08f, 0.12f, 0.16f, 0.2f, Palette.DarkIron);
        k.Box(jb + new Vector3(0.065f, 0.14f, 0), new Vector3(0.01f, 0.04f, 0.04f), Palette.Glow(new Color(0.5f, 1f, 0.4f), 2f));
        k.Cable(new Vector3(0.42f, top - 0.1f, 1.3f), jb + new Vector3(0.06f, 0.12f, -0.02f), 0.12f, Palette.Rubber);
        k.Cable(new Vector3(0.42f, top - 0.12f, 1.5f), jb + new Vector3(0.06f, 0.08f, 0.04f), 0.16f, Palette.Rubber);
        k.Rod(jb + new Vector3(-0.05f, 0.01f, 0), new Vector3(-0.1f, 0.01f, 1.2f), 0.014f, Palette.Rubber, 6);
        k.Rod(new Vector3(1.6f, 0.01f, 0.4f), new Vector3(1.7f, 0.01f, -0.1f), 0.014f, Palette.Rubber, 6);
        k.Cable(new Vector3(1.6f, top - 0.1f, 0.5f), new Vector3(1.6f, 0.01f, 0.4f), 0.04f, Palette.Rubber);
    }
}
