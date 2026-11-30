using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The plasma drill: a copper-wound containment ring on three braced legs, plasma torches orbiting inside it cutting ore out of the ground, a cooling tower and a capacitor column feeding it.</summary>
    private static ModelDef PlasmaDrillModel => new("plasma-drill", 3, 3, 2.1f, PlasmaDrillBuild, Frames: 16, Fps: 12, Turns: true, Glows: true, Reach: 1.4f, Puffs: [(new Vector3(2.55f, 1.5f, 0.45f), Emit.Vapor), (new Vector3(1.5f, 0.08f, 1.6f), Emit.Sparks)]);

    /// <summary>Centre of the cut in the ground; the ring hangs over it.</summary>
    private static readonly Vector3 _plasmaDrillBore = new Vector3(1.5f, 0, 1.6f);

    /// <summary>Height of the containment ring's centre line.</summary>
    private const float PlasmaDrillRingY = 0.86f;

    /// <summary>Radius of the containment ring's centre line.</summary>
    private const float PlasmaDrillRingR = 0.78f;

    private static readonly Color _plasmaDrillViolet = new Color(0.78f, 0.5f, 1f);

    private static readonly Color _plasmaDrillWhite = new Color(0.95f, 0.88f, 1f);

    /// <summary>The stellar hull: a deep warm grey composite, worn to polished metal on its edges.</summary>
    private static Material PlasmaDrillHull() => Palette.Weathered(new Color(0.2f, 0.19f, 0.18f), 0.55f, 0.4f, rust: 0.05f, grime: 0.45f, streaks: 0.4f, wear: 0.85f, panel: 0.5f, wearColor: new Color(0.74f, 0.72f, 0.7f));

    /// <summary>A lighter heavy-frame steel for the legs and braces.</summary>
    private static Material PlasmaDrillFrame() => Palette.Weathered(new Color(0.33f, 0.32f, 0.31f), 0.6f, 0.4f, rust: 0.15f, grime: 0.45f, streaks: 0.45f, wear: 0.85f, panel: 0.2f, wearColor: new Color(0.8f, 0.79f, 0.76f));

    /// <summary>Polished steel races and flanges, bright where they catch the sun.</summary>
    private static Material PlasmaDrillPolished() => Palette.Weathered(new Color(0.78f, 0.77f, 0.75f), 0.45f, 0.28f, rust: 0f, grime: 0.25f, streaks: 0.2f, wear: 0.6f, wearColor: new Color(0.92f, 0.91f, 0.9f));

    /// <summary>Glazed porcelain for insulators.</summary>
    private static Material PlasmaDrillPorcelain() => Palette.Weathered(new Color(0.88f, 0.86f, 0.82f), 0.1f, 0.25f, rust: 0f, grime: 0.3f, streaks: 0.3f, wear: 0.5f);

    /// <summary>Plasma energy for this frame: a quick uneven flutter that closes over the loop.</summary>
    private static float PlasmaDrillPulse(Kit k) => 3f + ((int)(k.Phase * 16) * 5 % 7 * 0.25f);

    private static void PlasmaDrillBuild(Kit k, Color accent)
    {
        PlasmaDrillCut(k);
        PlasmaDrillLegs(k);
        PlasmaDrillRing(k);
        PlasmaDrillTorches(k);
        PlasmaDrillLift(k);
        PlasmaDrillTower(k);
        PlasmaDrillCapacitor(k, accent);
        PlasmaDrillCabinet(k, accent);
        PlasmaDrillTank(k);
    }

    /// <summary>The cut: a scorched slag apron, a glowing kerf where the orbiting torches cut, and a white-hot pool under the main torch.</summary>
    private static void PlasmaDrillCut(Kit k)
    {
        Vector3 b = _plasmaDrillBore;
        Material slag = Palette.Weathered(new Color(0.16f, 0.14f, 0.15f), 0.3f, 0.7f, rust: 0.1f, grime: 0.8f, streaks: 0f, wear: 0.4f, wearColor: new Color(0.45f, 0.4f, 0.48f));
        k.Cyl(b, 0.6f, 0.03f, slag, 0.54f, 24);
        k.Cyl(b + new Vector3(0, 0.03f, 0), 0.5f, 0.02f, Palette.Paint(new Color(0.06f, 0.05f, 0.06f), 0, 1), -1, 24);
        for (int i = 0; i < 12; i++)
        {
            float a = (i * 2.4f) + 0.3f;
            float r = 0.5f + (i % 3 * 0.05f);
            k.Ball(b + new Vector3(Mathf.Cos(a) * r, 0.02f, Mathf.Sin(a) * r), 0.03f + (i % 2 * 0.012f), slag);
        }

        float e = PlasmaDrillPulse(k);
        k.Ring(b + new Vector3(0, 0.05f, 0), 0.34f, 0.38f, Palette.Glow(_plasmaDrillViolet, e * 0.6f));
        k.Cyl(b + new Vector3(0, 0.04f, 0), 0.12f, 0.02f, Palette.Glow(_plasmaDrillWhite, e), -1, 16);
        k.Light(b + new Vector3(0, 0.2f, 0), _plasmaDrillViolet, 0.85f, 0.9f);
    }

    /// <summary>Three heavy box-section legs from concrete footings up to the ring, each with a knee brace.</summary>
    private static void PlasmaDrillLegs(Kit k)
    {
        Vector3 b = _plasmaDrillBore;
        Material f = PlasmaDrillFrame();
        foreach (float deg in new[] { 90f, 210f, 330f })
        {
            float a = Mathf.DegToRad(deg);
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 side = new Vector3(-dir.Z, 0, dir.X);
            Vector3 foot = b + (dir * 1.12f);
            Vector3 top = b + (dir * (PlasmaDrillRingR + 0.06f)) + new Vector3(0, PlasmaDrillRingY, 0);

            // Footing with anchor bolts and a bolted base plate.
            k.Box(foot + new Vector3(0, 0.03f, 0), new Vector3(0.3f, 0.06f, 0.3f), Palette.Concrete, Yaw(-a));
            k.Box(foot + new Vector3(0, 0.075f, 0), new Vector3(0.22f, 0.03f, 0.22f), Palette.DarkIron, Yaw(-a));
            foreach (float s in new[] { -0.08f, 0.08f })
            {
                foreach (float t in new[] { -0.08f, 0.08f })
                {
                    k.Cyl(foot + (side * s) + (dir * t) + new Vector3(0, 0.09f, 0), 0.022f, 0.025f, Palette.Steel, -1, 6);
                }
            }

            // Twin chords and lacing.
            foreach (float s in new[] { -0.07f, 0.07f })
            {
                k.Rod(foot + (side * s) + new Vector3(0, 0.09f, 0), top + (side * s) + new Vector3(0, -0.06f, 0), 0.035f, f, 6);
            }

            for (int i = 0; i < 4; i++)
            {
                float t0 = (i + 0.5f) / 4.5f, t1 = (i + 1.3f) / 4.5f;
                Vector3 p0 = foot.Lerp(top, t0) + (side * -0.07f);
                Vector3 p1 = foot.Lerp(top, t1) + (side * 0.07f);
                k.Rod(p0, p1, 0.014f, f, 5);
            }

            // Saddle clamp at the ring with bolts.
            k.Box(top + new Vector3(0, -0.02f, 0), new Vector3(0.2f, 0.12f, 0.24f), PlasmaDrillHull(), Yaw(-a));
            k.Box(top + new Vector3(0, 0.05f, 0), new Vector3(0.14f, 0.025f, 0.18f), PlasmaDrillPolished(), Yaw(-a));
            k.Rivets(top + (side * -0.09f) + new Vector3(0, 0.045f, 0) + (dir * 0.13f), top + (side * 0.09f) + new Vector3(0, 0.045f, 0) + (dir * 0.13f), 3, 0.02f, Palette.Steel);

            // Hydraulic damper beside the leg.
            k.Rod(foot + (side * 0.16f) + new Vector3(0, 0.1f, 0), foot.Lerp(top, 0.55f) + (side * 0.12f), 0.026f, Palette.Yellow, 8);
            k.Rod(foot.Lerp(top, 0.3f) + (side * 0.145f), foot.Lerp(top, 0.62f) + (side * 0.115f), 0.016f, Palette.Steel, 6);
        }
    }

    /// <summary>The containment ring: a dark hull torus with polished steel races and copper coil packs wound round it.</summary>
    private static void PlasmaDrillRing(Kit k)
    {
        Vector3 c = _plasmaDrillBore + new Vector3(0, PlasmaDrillRingY, 0);
        const float R = PlasmaDrillRingR;
        k.Ring(c, R - 0.1f, R + 0.1f, PlasmaDrillHull());
        k.Ring(c + new Vector3(0, 0.07f, 0), R - 0.075f, R - 0.035f, PlasmaDrillPolished());
        k.Ring(c + new Vector3(0, 0.07f, 0), R + 0.035f, R + 0.075f, PlasmaDrillPolished());
        k.Ring(c + new Vector3(0, -0.06f, 0), R - 0.13f, R - 0.1f, Palette.Steel);

        // Coil packs: nine, three windings each, between the legs.
        for (int i = 0; i < 9; i++)
        {
            float a = ((i + 0.5f) * Mathf.Tau / 9) + 0.15f;
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 tan = new Vector3(-dir.Z, 0, dir.X);
            for (int w = -1; w <= 1; w++)
            {
                Vector3 p = c + (dir * R) + (tan * (w * 0.045f));
                k.Ring(p, 0.1f, 0.135f, Palette.Copper, Yaw(-a - (w * 0.06f)) * Pitch(Mathf.Pi / 2));
            }

            k.Box(c + (dir * (R + 0.14f)) + new Vector3(0, 0, 0), new Vector3(0.04f, 0.08f, 0.1f), Palette.DarkIron, Yaw(-a));
        }

        // Bolt rows on the upper race.
        for (int i = 0; i < 24; i++)
        {
            float a = i * Mathf.Tau / 24;
            k.Ball(c + new Vector3(Mathf.Cos(a) * R, 0.1f, Mathf.Sin(a) * R), 0.022f, Palette.Steel, true);
        }
    }

    /// <summary>The main torch on a three-spoke spider over the bore, and three orbiting cutter heads on the ring's inner rail.</summary>
    private static void PlasmaDrillTorches(Kit k)
    {
        Vector3 b = _plasmaDrillBore;
        Vector3 c = b + new Vector3(0, PlasmaDrillRingY, 0);
        Material hull = PlasmaDrillHull();
        float e = PlasmaDrillPulse(k);

        // Spider: three spokes from the ring to a hub above it.
        Vector3 hub = c + new Vector3(0, 0.22f, 0);
        for (int i = 0; i < 3; i++)
        {
            float a = Mathf.DegToRad(30f + (i * 120f));
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            k.Box(((hub + c + (dir * (PlasmaDrillRingR - 0.05f))) / 2) + new Vector3(0, 0.02f, 0), new Vector3(0.07f, 0.06f, PlasmaDrillRingR), PlasmaDrillFrame(), Basis.LookingAt(c + (dir * PlasmaDrillRingR) - hub, Vector3.Up));
        }

        k.Cyl(hub + new Vector3(0, -0.06f, 0), 0.14f, 0.14f, hull, -1, 16);
        k.Cyl(hub + new Vector3(0, 0.08f, 0), 0.15f, 0.03f, PlasmaDrillPolished(), -1, 16);
        k.BoltCircle(hub + new Vector3(0, 0.11f, 0), 0.11f, 8, Palette.Steel);
        for (int i = 0; i < 4; i++)
        {
            k.Cyl(hub + new Vector3(0, 0.11f + (i * 0.045f), 0), 0.07f, 0.03f, Palette.Copper, -1, 12);
        }

        k.Cyl(hub + new Vector3(0, 0.29f, 0), 0.05f, 0.04f, PlasmaDrillPorcelain(), 0.03f, 10);

        // Torch column: a glass containment sleeve with steel bands, the plasma inside.
        k.Cyl(b + new Vector3(0, 0.22f, 0), 0.07f, hub.Y - 0.28f, hull, 0.08f, 14);
        k.Cyl(b + new Vector3(0, 0.1f, 0), 0.1f, 0.14f, Palette.ClearGlass, -1, 16);
        k.Cyl(b + new Vector3(0, 0.05f, 0), 0.04f, 0.2f, Palette.Glow(_plasmaDrillWhite, e * 1.2f), 0.06f, 10);
        foreach (float y in new[] { 0.1f, 0.24f })
        {
            k.Cyl(b + new Vector3(0, y, 0), 0.11f, 0.02f, Palette.Steel, -1, 16);
        }

        // Copper focusing coils up the torch column.
        for (int i = 0; i < 3; i++)
        {
            k.Cyl(b + new Vector3(0, 0.36f + (i * 0.16f), 0), 0.1f, 0.07f, Palette.Copper, -1, 14);
            k.Cyl(b + new Vector3(0, 0.43f + (i * 0.16f), 0), 0.105f, 0.015f, PlasmaDrillPolished(), -1, 14);
        }

        // Carousel: three cutter heads turning a third of a turn per loop, each firing a violet arc into the kerf.
        Kit car = k.Group(c, Yaw(-k.Spin / 3));
        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.Tau / 3;
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 head = (dir * (PlasmaDrillRingR - 0.2f)) + new Vector3(0, -0.12f, 0);
            car.Box(head + new Vector3(0, 0.06f, 0) + (dir * 0.08f), new Vector3(0.18f, 0.07f, 0.12f), hull, Yaw(-a));
            car.Cyl(head + new Vector3(0, -0.2f, 0), 0.055f, 0.24f, Palette.Steel, 0.04f, 10);
            car.Cyl(head + new Vector3(0, -0.27f, 0), 0.035f, 0.07f, Palette.Copper, 0.05f, 10);
            Vector3 tip = head + new Vector3(0, -0.27f, 0);
            Vector3 hit = (dir * 0.36f) + new Vector3(0, 0.06f - PlasmaDrillRingY, 0);
            car.Rod(tip, hit, 0.022f, Palette.Glow(_plasmaDrillViolet, e), 6);
        }
    }

    /// <summary>The ore lift: an enclosed inclined trough from the collar to a hopper and chute out of the front face.</summary>
    private static void PlasmaDrillLift(Kit k)
    {
        Material hull = PlasmaDrillHull();
        Vector3 lo = new Vector3(1.5f, 0.12f, 1.12f);
        Vector3 hi = new Vector3(1.5f, 0.5f, 0.42f);
        Vector3 mid = (lo + hi) / 2;
        float len = lo.DistanceTo(hi);
        Basis tilt = Pitch(Mathf.Atan2(hi.Y - lo.Y, lo.Z - hi.Z));
        k.Box(mid, new Vector3(0.24f, 0.04f, len), hull, tilt);
        k.Box(mid + new Vector3(-0.12f, 0.05f, 0), new Vector3(0.025f, 0.12f, len), Palette.Steel, tilt);
        k.Box(mid + new Vector3(0.12f, 0.05f, 0), new Vector3(0.025f, 0.12f, len), Palette.Steel, tilt);

        // Ore lumps riding up the trough.
        Material ore = Palette.Weathered(new Color(0.45f, 0.38f, 0.32f), 0.5f, 0.45f, rust: 0.5f, grime: 0.2f, streaks: 0f, wear: 0.8f);
        for (int i = 0; i < 4; i++)
        {
            float t = ((i / 4f) + k.Phase) % 1f;
            k.Ball(lo.Lerp(hi, t) + new Vector3((i % 2 * 0.08f) - 0.04f, 0.06f, 0), 0.035f, ore);
        }

        // Trestle under the trough.
        k.Rod(new Vector3(1.4f, 0, 0.7f), new Vector3(1.4f, 0.34f, 0.7f), 0.022f, PlasmaDrillFrame(), 6);
        k.Rod(new Vector3(1.6f, 0, 0.7f), new Vector3(1.6f, 0.34f, 0.7f), 0.022f, PlasmaDrillFrame(), 6);

        // Hopper and the front chute.
        k.Bevel(1.3f, 0.2f, 0.4f, 0.32f, 0.36f, 0.06f, hull, 0.22f);
        k.Slab(1.28f, 0.18f, 0.44f, 0.36f, 0.04f, PlasmaDrillFrame(), 0.58f);
        k.Slab(1.34f, 0.24f, 0.32f, 0.24f, 0.01f, Palette.Paint(new Color(0.05f, 0.045f, 0.05f), 0, 1), 0.62f);
        for (int i = 0; i < 5; i++)
        {
            k.Box(new Vector3(1.38f + (i * 0.06f), 0.635f, 0.36f), new Vector3(0.022f, 0.025f, 0.26f), PlasmaDrillPolished());
        }

        k.Rivets(new Vector3(1.33f, 0.5f, 0.53f), new Vector3(1.67f, 0.5f, 0.53f), 5, 0.02f, Palette.Steel);
        k.Rod(new Vector3(1.34f, 0, 0.24f), new Vector3(1.34f, 0.22f, 0.24f), 0.025f, PlasmaDrillFrame(), 6);
        k.Rod(new Vector3(1.66f, 0, 0.24f), new Vector3(1.66f, 0.22f, 0.24f), 0.025f, PlasmaDrillFrame(), 6);
        k.Box(new Vector3(1.5f, 0.17f, 0.1f), new Vector3(0.26f, 0.025f, 0.24f), Palette.Steel, Pitch(-0.35f));
        k.Box(new Vector3(1.37f, 0.21f, 0.1f), new Vector3(0.02f, 0.08f, 0.24f), hull, Pitch(-0.35f));
        k.Box(new Vector3(1.63f, 0.21f, 0.1f), new Vector3(0.02f, 0.08f, 0.24f), hull, Pitch(-0.35f));
    }

    /// <summary>A small hyperbolic cooling tower in the north-east corner, its fan turning, coolant pipes to the ring.</summary>
    private static void PlasmaDrillTower(Kit k)
    {
        Vector3 t = new Vector3(2.52f, 0, 0.46f);
        Material hull = PlasmaDrillHull();
        Material f = PlasmaDrillFrame();

        // Splayed legs under the shell, the shell itself in three courses.
        for (int i = 0; i < 6; i++)
        {
            float a = (i * Mathf.Tau / 6) + 0.3f;
            Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            k.Rod(t + (d * 0.36f), t + (d * 0.3f) + new Vector3(0, 0.22f, 0), 0.022f, f, 6);
        }

        k.Cyl(t + new Vector3(0, 0.2f, 0), 0.34f, 0.5f, hull, 0.25f, 24);
        k.Cyl(t + new Vector3(0, 0.7f, 0), 0.25f, 0.42f, hull, 0.24f, 24);
        k.Cyl(t + new Vector3(0, 1.12f, 0), 0.24f, 0.28f, hull, 0.28f, 24);
        foreach (float y in new[] { 0.2f, 0.7f, 1.12f, 1.38f })
        {
            float rr = y switch { 0.2f => 0.35f, 0.7f => 0.26f, 1.12f => 0.25f, _ => 0.29f };
            k.Cyl(t + new Vector3(0, y - 0.015f, 0), rr, 0.03f, PlasmaDrillPolished(), -1, 24);
        }

        // Vertical seam straps with rivets on the visible faces.
        foreach (float deg in new[] { 40f, 100f, 160f })
        {
            float a = Mathf.DegToRad(deg);
            Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            k.Rod(t + (d * 0.34f) + new Vector3(0, 0.22f, 0), t + (d * 0.255f) + new Vector3(0, 0.68f, 0), 0.018f, PlasmaDrillFrame(), 6);
            k.Rod(t + (d * 0.255f) + new Vector3(0, 0.72f, 0), t + (d * 0.25f) + new Vector3(0, 1.1f, 0), 0.018f, PlasmaDrillFrame(), 6);
            k.Rivets(t + (d * 0.355f) + new Vector3(0, 0.3f, 0), t + (d * 0.27f) + new Vector3(0, 0.64f, 0), 3, 0.02f, Palette.Steel);
        }

        // Fan in the throat, two turns per loop.
        k.Ring(t + new Vector3(0, 1.4f, 0), 0.255f, 0.31f, PlasmaDrillPolished());
        k.Cyl(t + new Vector3(0, 1.4f, 0), 0.26f, 0.01f, Palette.Paint(new Color(0.04f, 0.035f, 0.04f), 0, 1), -1, 20);
        Kit fan = k.Group(t + new Vector3(0, 1.43f, 0), Yaw(k.Spin * 2));
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            fan.Box(new Vector3(Mathf.Cos(a) * 0.12f, 0, Mathf.Sin(a) * 0.12f), new Vector3(0.22f, 0.015f, 0.08f), Palette.Steel, Yaw(-a) * Pitch(0.35f));
        }

        fan.Cyl(new Vector3(0, -0.01f, 0), 0.05f, 0.05f, PlasmaDrillPorcelain(), -1, 10);

        // Access ladder on the south side, maintenance hatch.
        k.Ladder(new Vector3(t.X - 0.05f, 0.05f, t.Z + 0.36f), new Vector3(t.X - 0.05f, 1.35f, t.Z + 0.28f), Vector3.Back, Palette.Yellow);
        k.Box(new Vector3(t.X + 0.2f, 0.45f, t.Z + 0.24f), new Vector3(0.14f, 0.18f, 0.03f), Palette.DarkIron, Yaw(-0.6f));

        // Coolant lines: copper flow and return from the tower to the ring.
        Vector3 r = _plasmaDrillBore + new Vector3(0, PlasmaDrillRingY - 0.05f, 0);
        k.Pipe(0.03f, Palette.Copper, new Vector3(t.X - 0.3f, 0.35f, t.Z + 0.12f), new Vector3(2.08f, 0.35f, 0.62f), new Vector3(2.08f, 0.8f, 0.62f), new Vector3(r.X + 0.48f, 0.8f, r.Z - 0.62f));
        k.Pipe(0.026f, Palette.Steel, new Vector3(t.X - 0.24f, 0.2f, t.Z + 0.24f), new Vector3(2.2f, 0.2f, 0.9f), new Vector3(2.2f, 0.6f, 0.9f), new Vector3(r.X + 0.6f, 0.75f, r.Z - 0.48f));
        k.Valve(new Vector3(2.08f, 0.55f, 0.62f), Palette.Oxide);
    }

    /// <summary>A capacitor column in the north-west: porcelain-insulated discharge stack under a polished corona ring, its tip arcing violet.</summary>
    private static void PlasmaDrillCapacitor(Kit k, Color accent)
    {
        Vector3 p = new Vector3(0.48f, 0, 0.44f);
        Material hull = PlasmaDrillHull();
        k.Bevel(p.X - 0.28f, p.Z - 0.26f, 0.56f, 0.52f, 0.3f, 0.08f, hull, 0.05f);
        k.Slab(p.X - 0.3f, p.Z - 0.28f, 0.6f, 0.56f, 0.04f, PlasmaDrillFrame(), 0.35f);
        k.Slab(p.X - 0.32f, p.Z - 0.3f, 0.64f, 0.6f, 0.05f, Palette.Concrete);
        k.Vent(new Vector3(p.X, 0.2f, p.Z + 0.265f), 0.36f, 0.16f, Vector3.Back, Palette.DarkIron);
        k.Rivets(new Vector3(p.X - 0.24f, 0.33f, p.Z + 0.27f), new Vector3(p.X + 0.24f, 0.33f, p.Z + 0.27f), 6, 0.02f, Palette.Steel);

        // The stack: alternating dark capacitor cans and porcelain sheds.
        float y = 0.39f;
        for (int i = 0; i < 4; i++)
        {
            k.Cyl(p + new Vector3(0, y, 0), 0.15f, 0.14f, hull, -1, 18);
            k.Cyl(p + new Vector3(0, y + 0.14f, 0), 0.17f, 0.025f, PlasmaDrillPolished(), -1, 18);
            k.BoltCircle(p + new Vector3(0, y + 0.165f, 0), 0.14f, 6, Palette.Steel);
            k.Cyl(p + new Vector3(0, y + 0.165f, 0), 0.1f, 0.06f, PlasmaDrillPorcelain(), 0.07f, 14);
            y += 0.24f;
        }

        // Corona ring and the arcing tip.
        float e = PlasmaDrillPulse(k);
        k.Rod(p + new Vector3(0, y, 0), p + new Vector3(0, y + 0.16f, 0), 0.03f, Palette.Copper, 8);
        k.Ring(p + new Vector3(0, y + 0.12f, 0), 0.14f, 0.2f, PlasmaDrillPolished());
        k.Ball(p + new Vector3(0, y + 0.2f, 0), 0.04f, Palette.Glow(_plasmaDrillViolet, e * 0.6f));
        k.Light(p + new Vector3(0, y + 0.2f, 0), _plasmaDrillViolet, 0.6f, 0.5f);

        // Bus bar over to the ring.
        Vector3 r = _plasmaDrillBore + new Vector3(-0.55f, PlasmaDrillRingY + 0.08f, -0.55f);
        k.Cable(p + new Vector3(0.12f, 1.1f, 0.08f), r, 0.1f, Palette.Copper);
        k.Cable(p + new Vector3(0.16f, 0.6f, 0.1f), r + new Vector3(0.05f, -0.1f, 0.05f), 0.14f, Palette.Rubber);

        // Status lamp on the plinth.
        bool on = ((int)(k.Phase * 16) % 4) < 2;
        k.Ball(new Vector3(p.X + 0.2f, 0.3f, p.Z + 0.27f), 0.025f, on ? Palette.Glow(accent, 3f) : Palette.Paint(Muted(accent), 0.1f, 0.3f));
    }

    /// <summary>The power converter in the south-east: a chamfered cabinet with heat-sink fins, a door, lamps and the grid cable entry.</summary>
    private static void PlasmaDrillCabinet(Kit k, Color accent)
    {
        Material hull = PlasmaDrillHull();
        Vector3 c = new Vector3(2.52f, 0.06f, 2.42f);
        k.Slab(c.X - 0.38f, c.Z - 0.34f, 0.76f, 0.66f, 0.06f, Palette.Concrete);
        k.Bevel(c.X - 0.33f, c.Z - 0.3f, 0.66f, 0.56f, 0.5f, 0.07f, hull, c.Y);
        k.Bevel(c.X - 0.35f, c.Z - 0.32f, 0.7f, 0.6f, 0.04f, 0.08f, PlasmaDrillFrame(), c.Y + 0.5f);

        // Heat-sink fins on the roof.
        for (int i = 0; i < 6; i++)
        {
            k.Box(new Vector3(c.X - 0.2f + (i * 0.07f), c.Y + 0.6f, c.Z - 0.05f), new Vector3(0.025f, 0.1f, 0.34f), Palette.Steel);
        }

        // Door with hinges, handle and warning plate.
        Vector3 door = new Vector3(c.X - 0.1f, c.Y + 0.25f, c.Z + 0.265f);
        k.Box(door, new Vector3(0.3f, 0.4f, 0.015f), PlasmaDrillFrame());
        k.Box(door + new Vector3(0.11f, 0, 0.012f), new Vector3(0.025f, 0.08f, 0.02f), Palette.Steel);
        k.Rivets(new Vector3(door.X - 0.16f, door.Y + 0.15f, door.Z + 0.01f), new Vector3(door.X - 0.16f, door.Y - 0.15f, door.Z + 0.01f), 2, 0.022f, Palette.Steel);
        k.Box(door + new Vector3(0, 0.13f, 0.01f), new Vector3(0.14f, 0.05f, 0.008f), Palette.Hazard);

        // Lamps: accent blinks, a white-violet one steady.
        bool on = (((int)(k.Phase * 16) + 2) % 4) < 2;
        k.Ball(new Vector3(c.X + 0.18f, c.Y + 0.4f, c.Z + 0.28f), 0.028f, on ? Palette.Glow(accent, 3f) : Palette.Paint(Muted(accent), 0.1f, 0.3f));
        k.Ball(new Vector3(c.X + 0.18f, c.Y + 0.3f, c.Z + 0.28f), 0.025f, Palette.Glow(new Color(0.5f, 1f, 0.6f), 2.2f));
        k.Ball(new Vector3(c.X + 0.18f, c.Y + 0.2f, c.Z + 0.28f), 0.025f, Palette.Glow(new Color(1f, 0.7f, 0.3f), 2f));
        k.Vent(new Vector3(c.X + 0.335f, c.Y + 0.25f, c.Z), 0.3f, 0.2f, Vector3.Right, Palette.DarkIron);

        // Grid cable entry on porcelain, and the feed to the ring.
        Vector3 ins = new Vector3(c.X + 0.2f, c.Y + 0.54f, c.Z - 0.22f);
        k.Cyl(ins, 0.045f, 0.05f, PlasmaDrillPorcelain(), 0.03f, 10);
        k.Cyl(ins + new Vector3(0, 0.05f, 0), 0.04f, 0.04f, PlasmaDrillPorcelain(), 0.026f, 10);
        k.Cyl(ins + new Vector3(0, 0.09f, 0), 0.018f, 0.04f, Palette.Copper, -1, 6);
        k.Pipe(0.03f, Palette.DarkIron, new Vector3(c.X - 0.3f, c.Y + 0.4f, c.Z - 0.2f), new Vector3(2.05f, 0.46f, 2.05f), new Vector3(2.05f, 0.78f, 2.05f));
        k.Cable(new Vector3(c.X - 0.2f, c.Y + 0.56f, c.Z - 0.2f), _plasmaDrillBore + new Vector3(0.55f, PlasmaDrillRingY, 0.5f), 0.12f, Palette.Rubber);
    }

    /// <summary>A gas tank on saddles in the south-west, with a regulator and the hose to the torch hub.</summary>
    private static void PlasmaDrillTank(Kit k)
    {
        Vector3 t = new Vector3(0.5f, 0.24f, 2.48f);
        foreach (float x in new[] { -0.24f, 0.24f })
        {
            k.Slab(t.X + x - 0.06f, t.Z - 0.18f, 0.12f, 0.36f, 0.06f, Palette.Concrete);
            k.Box(t + new Vector3(x, -0.12f, 0), new Vector3(0.08f, 0.14f, 0.3f), PlasmaDrillFrame());
        }

        k.Rod(t + new Vector3(-0.4f, 0, 0), t + new Vector3(0.4f, 0, 0), 0.17f, Palette.Weathered(new Color(0.5f, 0.48f, 0.5f), 0.7f, 0.3f, rust: 0.1f, grime: 0.4f, streaks: 0.4f, wear: 0.8f, panel: 0.3f, wearColor: new Color(0.85f, 0.84f, 0.86f)), 18);
        k.Ball(t + new Vector3(-0.4f, 0, 0), 0.17f, PlasmaDrillHull());
        k.Ball(t + new Vector3(0.4f, 0, 0), 0.17f, PlasmaDrillHull());
        foreach (float x in new[] { -0.24f, 0.24f })
        {
            k.Ring(t + new Vector3(x, 0, 0), 0.165f, 0.19f, Palette.DarkIron, Roll(Mathf.Pi / 2));
        }

        // Violet band: this is the plasma gas.
        k.Ring(t, 0.165f, 0.185f, Palette.Paint(new Color(0.45f, 0.3f, 0.6f), 0.2f, 0.5f), Roll(Mathf.Pi / 2));
        k.Gauge(t + new Vector3(0.1f, 0.18f, 0.06f));
        k.Valve(t + new Vector3(0.3f, 0.17f, 0), Palette.Oxide);
        k.Cable(t + new Vector3(0.3f, 0.22f, 0), _plasmaDrillBore + new Vector3(-0.3f, PlasmaDrillRingY + 0.1f, 0.3f), 0.2f, Palette.Rubber);
    }
}
