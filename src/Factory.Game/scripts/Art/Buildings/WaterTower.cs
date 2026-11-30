using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    private static readonly Vector3 _waterTowerTank = new Vector3(0.47f, 1.3f, 0.42f);

    private static readonly (float X, float Z)[] _waterTowerFeet = [(0.11f, 0.08f), (0.85f, 0.08f), (0.11f, 0.8f), (0.85f, 0.8f)];

    /// <summary>The water tower: a riveted steel tank on a braced girder frame, filled by an electric pump from the water and emptied through a swinging spout over the track.</summary>
    private static ModelDef WaterTowerModel => new("water-tower", 1, 1, 2.45f, WaterTowerBuild, Frames: 16, Fps: 10, Glows: true, Reach: 0.9f, Overhang: 0.25f);

    private static Material WaterTowerPipe(Color accent) => Palette.Weathered(Muted(accent), 0.35f, 0.5f, rust: 0.35f, grime: 0.5f, streaks: 0.5f, wear: 0.6f);

    private static void WaterTowerBuild(Kit k, Color accent)
    {
        WaterTowerFrame(k);
        WaterTowerTank(k);
        WaterTowerCatwalk(k);
        WaterTowerPump(k, accent);
        WaterTowerSpout(k, accent);
        WaterTowerGauge(k);
    }

    /// <summary>Where a leg is at height <paramref name="y"/> (legs splay from the tank base out to their footings).</summary>
    private static Vector3 WaterTowerLeg(int i, float y)
    {
        (float fx, float fz) = _waterTowerFeet[i];
        Vector3 foot = new Vector3(fx, 0.1f, fz);
        Vector3 top = _waterTowerTank + new Vector3(fx < 0.5f ? -0.21f : 0.21f, -0.04f, fz < 0.5f ? -0.21f : 0.21f);

        return foot.Lerp(top, (y - 0.1f) / (top.Y - 0.1f));
    }

    /// <summary>A built-up girder: two channels side by side with zig-zag lacing between them.</summary>
    private static void WaterTowerGirder(Kit k, Vector3 a, Vector3 b, float half, Material mat)
    {
        Vector3 d = (b - a).Normalized();
        Vector3 side = Mathf.Abs(d.Dot(Vector3.Up)) > 0.9f ? Vector3.Right : d.Cross(Vector3.Up).Normalized();
        Vector3 o = side * half;
        k.Rod(a - o, b - o, 0.02f, mat, 6);
        k.Rod(a + o, b + o, 0.02f, mat, 6);
        float len = a.DistanceTo(b);
        int n = Mathf.Max(2, (int)(len / 0.12f));
        for (int i = 0; i < n; i++)
        {
            Vector3 p0 = a.Lerp(b, i / (float)n);
            Vector3 p1 = a.Lerp(b, (i + 1) / (float)n);
            k.Rod(p0 + (i % 2 == 0 ? -o : o), p1 + (i % 2 == 0 ? o : -o), 0.011f, mat, 4);
        }
    }

    /// <summary>Four splayed girder legs on concrete footings, with struts and cross-bracing.</summary>
    private static void WaterTowerFrame(Kit k)
    {
        Material steel = Palette.DarkIron;
        for (int i = 0; i < 4; i++)
        {
            (float fx, float fz) = _waterTowerFeet[i];
            Vector3 f = new Vector3(fx, 0, fz);

            // Footing: a poured block, a base plate and four anchor bolts.
            k.Bevel(fx - 0.08f, fz - 0.08f, 0.16f, 0.16f, 0.09f, 0.03f, Palette.Concrete);
            k.Slab(fx - 0.06f, fz - 0.06f, 0.12f, 0.12f, 0.02f, Palette.Iron, 0.09f);
            k.BoltCircle(f + new Vector3(0, 0.11f, 0), 0.045f, 4, Palette.Steel);
            WaterTowerGirder(k, WaterTowerLeg(i, 0.1f), WaterTowerLeg(i, 1.27f), 0.025f, steel);
        }

        // Horizontal struts at two levels and X-bracing in each bay (rods with a turnbuckle on the camera side).
        int[] ring = [0, 1, 3, 2];
        foreach (float y in new[] { 0.5f, 0.92f })
        {
            for (int s = 0; s < 4; s++)
            {
                k.Rod(WaterTowerLeg(ring[s], y), WaterTowerLeg(ring[(s + 1) % 4], y), 0.017f, Palette.Iron, 6);
            }
        }

        foreach ((float y0, float y1) in new[] { (0.12f, 0.5f), (0.5f, 0.92f), (0.92f, 1.24f) })
        {
            for (int s = 0; s < 4; s++)
            {
                int a = ring[s], b = ring[(s + 1) % 4];
                k.Rod(WaterTowerLeg(a, y0), WaterTowerLeg(b, y1), 0.009f, Palette.Iron, 4);
                k.Rod(WaterTowerLeg(b, y0), WaterTowerLeg(a, y1), 0.009f, Palette.Iron, 4);
            }
        }

        // Gusset plates where the struts meet the legs on the south face.
        foreach (int i in new[] { 2, 3 })
        {
            foreach (float y in new[] { 0.5f, 0.92f })
            {
                k.Box(WaterTowerLeg(i, y) + new Vector3(0, 0, 0.03f), new Vector3(0.08f, 0.08f, 0.02f), Palette.Iron);
                k.Ball(WaterTowerLeg(i, y) + new Vector3(0, 0, 0.045f), 0.022f, Palette.Steel);
            }
        }
    }

    /// <summary>The riveted steel tank with its banding, conical roof, vent, hatch and overflow.</summary>
    private static void WaterTowerTank(Kit k)
    {
        Vector3 c = _waterTowerTank;
        const float r = 0.31f;
        const float h = 0.62f;

        // Ring girder the tank sits on, then the shell.
        k.Cyl(c + new Vector3(0, -0.05f, 0), r + 0.02f, 0.06f, Palette.DarkIron, -1, 28);
        k.Cyl(c + new Vector3(0, -0.1f, 0), r - 0.05f, 0.06f, Palette.DarkIron, r, 24);
        k.Cyl(c, r, h, Palette.Oxide, -1, 28);

        // Lap seams with rivets round the visible half.
        foreach (float y in new[] { 0.02f, 0.21f, 0.41f, 0.6f })
        {
            k.Cyl(c + new Vector3(0, y - 0.012f, 0), r + 0.008f, 0.024f, y > 0.5f ? Palette.Steel : Palette.Oxide, -1, 28);
            for (int i = 0; i < 11; i++)
            {
                float a = Mathf.Pi * (-0.1f + (i * 0.12f));
                k.Ball(c + new Vector3(Mathf.Cos(a) * (r + 0.012f), y, Mathf.Sin(a) * (r + 0.012f)), 0.016f, (y < 0.1f) || (y > 0.5f) ? Palette.Steel : Palette.DarkIron);
            }
        }

        // A vertical seam and a cleaner replacement plate low on the south-west side.
        for (int i = 0; i < 6; i++)
        {
            float a = Mathf.Pi * 0.72f;
            k.Ball(c + new Vector3(Mathf.Cos(a) * (r + 0.01f), 0.07f + (i * 0.1f), Mathf.Sin(a) * (r + 0.01f)), 0.016f, Palette.DarkIron);
        }

        {
            float a = Mathf.Pi * 0.62f;
            Vector3 n = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            k.Box(c + (n * (r + 0.006f)) + new Vector3(0, 0.12f, 0), new Vector3(0.16f, 0.14f, 0.015f), Palette.Iron, Basis.LookingAt(-n, Vector3.Up));
        }

        // Conical roof with an eave lip, a vent cap and a hatch on the south-east slope.
        float roof = c.Y + h;
        Material roofing = Palette.Weathered(new Color(0.33f, 0.31f, 0.28f), 0.5f, 0.5f, rust: 0.5f, grime: 0.6f, streaks: 0.6f, wear: 0.7f, panel: 0.4f);
        k.Cyl(new Vector3(c.X, roof - 0.01f, c.Z), r + 0.03f, 0.03f, Palette.Steel, -1, 28);
        k.Cyl(new Vector3(c.X, roof + 0.02f, c.Z), r + 0.02f, 0.2f, roofing, 0.06f, 28);
        for (int i = 0; i < 12; i++)
        {
            float a = (i + 0.5f) * Mathf.Tau / 12;
            Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            k.Rod(new Vector3(c.X, roof + 0.035f, c.Z) + (d * (r + 0.02f)), new Vector3(c.X, roof + 0.2f, c.Z) + (d * 0.07f), 0.011f, Palette.Steel, 4);
        }

        k.Cyl(new Vector3(c.X, roof + 0.2f, c.Z), 0.05f, 0.08f, Palette.DarkIron, -1, 10);
        k.Cyl(new Vector3(c.X, roof + 0.28f, c.Z), 0.08f, 0.05f, Palette.DarkIron, 0.02f, 10);
        k.Rod(new Vector3(c.X, roof + 0.3f, c.Z), new Vector3(c.X, roof + 0.4f, c.Z), 0.011f, Palette.Steel, 5);
        const float yaw = 0.55f;
        Vector3 dir = new Vector3(Mathf.Sin(yaw), 0, Mathf.Cos(yaw));
        Basis slope = new Basis(Vector3.Up, yaw) * new Basis(Vector3.Right, 0.63f);
        Vector3 hatch = new Vector3(c.X, roof + 0.115f, c.Z) + (dir * 0.2f);
        k.Box(hatch, new Vector3(0.13f, 0.025f, 0.12f), Palette.DarkIron, slope);
        k.Box(hatch + (slope * new Vector3(0, 0.02f, 0)), new Vector3(0.1f, 0.02f, 0.09f), Palette.Iron, slope);

        // Upper ladder from the catwalk to the hatch, with a grab hoop.
        Vector3 wall = new Vector3(c.X, 0, c.Z) + (dir * (r + 0.06f));
        k.Ladder(new Vector3(wall.X, 1.3f, wall.Z), new Vector3(wall.X, roof + 0.04f, wall.Z), dir, Palette.Iron);
        k.Ring(new Vector3(wall.X, roof + 0.06f, wall.Z), 0.06f, 0.075f, Palette.Iron, new Basis(Vector3.Up, yaw) * new Basis(Vector3.Right, Mathf.Pi / 2));

        // Overflow pipe down the west side.
        k.Pipe(0.025f, Palette.Iron, c + new Vector3(-r - 0.01f, h - 0.08f, 0.06f), c + new Vector3(-r - 0.08f, h - 0.08f, 0.06f), new Vector3(c.X - r - 0.08f, 0.1f, c.Z + 0.06f));
        Vector3 drain = new Vector3(c.X - r - 0.08f, 0, c.Z + 0.06f);
        k.Box(drain + new Vector3(0.02f, 0.015f, 0.02f), new Vector3(0.12f, 0.03f, 0.16f), Palette.Concrete);
        k.Box(drain + new Vector3(0.03f, 0.004f, 0.12f), new Vector3(0.14f, 0.008f, 0.12f), Palette.Paint(new Color(0.12f, 0.11f, 0.1f), 0.2f, 0.25f), new Basis(Vector3.Up, 0.3f));
        foreach (float y in new[] { 0.45f, 0.85f })
        {
            k.Box(new Vector3(drain.X + 0.03f, y, drain.Z), new Vector3(0.06f, 0.022f, 0.022f), Palette.DarkIron);
        }
    }

    /// <summary>The catwalk round the tank base: a grating deck on brackets with a railing.</summary>
    private static void WaterTowerCatwalk(Kit k)
    {
        Vector3 c = _waterTowerTank;
        const float y = 1.26f;
        const int n = 20;
        for (int i = 0; i < n; i++)
        {
            float a = i * Mathf.Tau / n;
            Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Basis turn = new Basis(Vector3.Up, -a);
            k.Box(new Vector3(c.X, y, c.Z) + (d * 0.38f), new Vector3(0.13f, 0.022f, 0.125f), Palette.DarkIron, turn);
            if (i % 2 == 0)
            {
                Vector3 post = new Vector3(c.X, y, c.Z) + (d * 0.435f);
                k.Rod(post, post + new Vector3(0, 0.17f, 0), 0.011f, Palette.Iron, 5);
                k.Rod(new Vector3(c.X, y - 0.02f, c.Z) + (d * 0.33f), new Vector3(c.X, y - 0.16f, c.Z) + (d * 0.2f), 0.012f, Palette.Iron, 4);
            }
        }

        k.Ring(new Vector3(c.X, y + 0.17f, c.Z), 0.425f, 0.447f, Palette.Steel);
        k.Ring(new Vector3(c.X, y + 0.09f, c.Z), 0.428f, 0.444f, Palette.Steel);
        k.Ring(new Vector3(c.X, y + 0.015f, c.Z), 0.43f, 0.45f, Palette.DarkIron);

        // Lower ladder from the ground to the catwalk on the south side.
        k.Ladder(new Vector3(0.66f, 0, 0.95f), new Vector3(0.66f, y + 0.15f, 0.84f), Vector3.Back, Palette.Iron);
        k.Slab(0.6f, 0.9f, 0.12f, 0.08f, 0.03f, Palette.Concrete);
    }

    /// <summary>The electric pump at the foot: suction pipe to the water, motor, turning coupling, and the riser up to the tank.</summary>
    private static void WaterTowerPump(Kit k, Color accent)
    {
        Material pipe = WaterTowerPipe(accent);

        // Concrete plinth and motor.
        k.Bevel(0.2f, 0.42f, 0.42f, 0.26f, 0.06f, 0.03f, Palette.Concrete);
        k.Cyl(new Vector3(0.3f, 0.06f, 0.55f), 0.035f, 0.05f, Palette.DarkIron, -1, 6);
        Basis side = new Basis(Vector3.Back, Mathf.Pi / 2);
        k.Add(Meshes.Cylinder(0.08f, 0.08f, 0.2f, 16, 0.015f), Palette.Oxide, new Transform3D(side, new Vector3(0.39f, 0.16f, 0.55f)));
        for (int i = 0; i < 4; i++)
        {
            k.Box(new Vector3(0.24f + (i * 0.04f), 0.16f, 0.55f), new Vector3(0.015f, 0.18f, 0.18f), Palette.DarkIron);
        }

        k.Slab(0.21f, 0.47f, 0.2f, 0.16f, 0.03f, Palette.DarkIron, 0.06f);
        k.Box(new Vector3(0.3f, 0.28f, 0.6f), new Vector3(0.08f, 0.06f, 0.06f), Palette.DarkIron);
        bool on = ((int)(k.Phase * 16) % 4) < 2;
        k.Ball(new Vector3(0.3f, 0.32f, 0.62f), 0.026f, Palette.Glow(accent, on ? 2.2f : 0.6f));
        if (on)
        {
            k.Light(new Vector3(0.3f, 0.36f, 0.66f), accent, 0.4f, 0.25f);
        }

        // Coupling between motor and pump: a bolted disc that turns twice per loop.
        Kit cup = k.Group(new Vector3(0.45f, 0.16f, 0.55f), new Basis(Vector3.Right, k.Spin * 2));
        cup.Add(Meshes.Cylinder(0.06f, 0.06f, 0.04f, 14, 0.008f), Palette.Steel, new Transform3D(side, Vector3.Zero));
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Tau / 4;
            cup.Box(new Vector3(0, Mathf.Cos(a) * 0.045f, Mathf.Sin(a) * 0.045f), new Vector3(0.06f, 0.024f, 0.024f), Palette.Yellow);
        }

        // Pump volute and the pipes: suction out west to the water, riser up to the tank.
        k.Add(Meshes.Cylinder(0.075f, 0.075f, 0.06f, 16, 0.012f), pipe, new Transform3D(side, new Vector3(0.53f, 0.16f, 0.55f)));
        k.BoltCircle(new Vector3(0.53f, 0.24f, 0.55f), 0.05f, 6, Palette.Steel);
        k.Pipe(0.03f, pipe, new Vector3(0.53f, 0.1f, 0.47f), new Vector3(0.53f, 0.06f, 0.36f), new Vector3(0.0f, 0.06f, 0.36f), new Vector3(-0.08f, 0.02f, 0.36f));
        k.Cyl(new Vector3(-0.1f, 0f, 0.36f), 0.06f, 0.05f, Palette.DarkIron, 0.04f, 10);
        k.Pipe(0.032f, pipe, new Vector3(0.58f, 0.2f, 0.55f), new Vector3(0.58f, 0.3f, 0.5f), new Vector3(0.58f, 1.18f, 0.5f));
        k.Valve(new Vector3(0.58f, 0.4f, 0.54f), Palette.Oxide);
        foreach (float y in new[] { 0.5f, 0.92f })
        {
            k.Box(new Vector3(0.58f, y, 0.47f), new Vector3(0.09f, 0.025f, 0.06f), Palette.DarkIron);
        }

        // Cable from the motor to a disconnect box on the south-west leg.
        Vector3 box = WaterTowerLeg(2, 0.42f) + new Vector3(0.05f, 0, 0.04f);
        k.Box(box, new Vector3(0.09f, 0.12f, 0.05f), Palette.Iron);
        k.Rod(box + new Vector3(0.05f, 0.01f, 0.01f), box + new Vector3(0.09f, 0.06f, 0.03f), 0.01f, Palette.Yellow, 4);
        k.Cable(new Vector3(0.24f, 0.2f, 0.6f), box + new Vector3(0, -0.06f, 0), 0.05f, Palette.Rubber);
    }

    /// <summary>The water-crane spout: a valve body on the tank's east side and a braced arm reaching over the track with a swinging hose.</summary>
    private static void WaterTowerSpout(Kit k, Color accent)
    {
        Material pipe = WaterTowerPipe(accent);
        Vector3 c = _waterTowerTank;
        Vector3 pivot = new Vector3(c.X + 0.33f, c.Y + 0.08f, c.Z + 0.1f);

        // Outlet valve body bolted to the shell, with its handwheel.
        k.Box(pivot + new Vector3(-0.03f, 0, 0), new Vector3(0.1f, 0.12f, 0.12f), Palette.DarkIron);
        k.Rivets(pivot + new Vector3(0.025f, 0.05f, -0.05f), pivot + new Vector3(0.025f, 0.05f, 0.05f), 3, 0.016f, Palette.Steel);
        k.Cyl(pivot + new Vector3(0.02f, -0.06f, 0), 0.05f, 0.12f, Palette.Iron, -1, 12);

        // The arm, swung a little toward the camera, tapering to the mouth.
        Vector3 tip = new Vector3(1.18f, c.Y - 0.02f, c.Z + 0.3f);
        k.Rod(pivot + new Vector3(0.02f, 0, 0), tip, 0.04f, pipe, 12);
        k.Cyl(tip + new Vector3(0, -0.07f, 0), 0.045f, 0.09f, Palette.DarkIron, 0.04f, 10);
        k.Rod(pivot + new Vector3(0.02f, 0.3f, -0.02f), tip + new Vector3(0, 0.03f, 0), 0.011f, Palette.Iron, 5);
        k.Rivets(pivot.Lerp(tip, 0.3f) + new Vector3(0, 0.04f, 0), pivot.Lerp(tip, 0.8f) + new Vector3(0, 0.04f, 0), 3, 0.016f, Palette.Steel);
        k.Box(pivot.Lerp(tip, 0.5f), new Vector3(0.05f, 0.1f, 0.05f), Palette.DarkIron);

        // Canvas hose hanging from the mouth, swaying.
        float sway = 0.12f * Mathf.Sin(k.Spin);
        Kit hose = k.Group(tip + new Vector3(0, -0.07f, 0), new Basis(Vector3.Back, sway) * new Basis(Vector3.Right, 0.06f * Mathf.Cos(k.Spin)));
        hose.Rod(Vector3.Zero, new Vector3(0, -0.36f, 0), 0.034f, Palette.Rubber, 10);
        hose.Cyl(new Vector3(0, -0.42f, 0), 0.04f, 0.06f, Palette.Steel, -1, 10);

        // Pull chain with a counterweight hanging near the valve, to work the outlet from the ground.
        Vector3 chainTop = pivot + new Vector3(0.06f, -0.06f, 0.05f);
        k.Rod(chainTop, chainTop + new Vector3(0.02f, -0.55f, 0.02f), 0.01f, Palette.Steel, 4);
        k.Box(chainTop + new Vector3(0.02f, -0.6f, 0.02f), new Vector3(0.06f, 0.09f, 0.06f), Palette.Yellow);
    }

    /// <summary>The float gauge: a board on the south face with a marker that rides up and down on a cable over a pulley.</summary>
    private static void WaterTowerGauge(Kit k)
    {
        Vector3 c = _waterTowerTank;
        float x = c.X - 0.14f;
        float z = c.Z + 0.33f;
        k.Box(new Vector3(x, c.Y + 0.3f, z), new Vector3(0.08f, 0.5f, 0.02f), Palette.DarkIron);
        Material tick = Palette.Paint(new Color(0.8f, 0.78f, 0.7f), 0f, 0.6f);
        for (int i = 0; i < 6; i++)
        {
            k.Box(new Vector3(x - 0.02f, c.Y + 0.1f + (i * 0.08f), z + 0.012f), new Vector3(0.035f, 0.022f, 0.01f), tick);
        }

        foreach (float y in new[] { 0.08f, 0.52f })
        {
            k.Box(new Vector3(x, c.Y + y, z - 0.015f), new Vector3(0.05f, 0.025f, 0.03f), Palette.Iron);
        }

        // Pulley on the eave and the marker on its cable.
        Vector3 pulley = new Vector3(x + 0.04f, c.Y + 0.68f, z + 0.02f);
        k.Ring(pulley, 0.022f, 0.045f, Palette.Steel, new Basis(Vector3.Right, Mathf.Pi / 2));
        float level = 0.5f - (0.5f * Mathf.Cos(k.Spin));
        float my = c.Y + 0.12f + (level * 0.36f);
        k.Rod(pulley + new Vector3(0.02f, 0, 0.01f), new Vector3(x + 0.06f, my + 0.03f, z + 0.03f), 0.008f, Palette.Steel, 4);
        k.Box(new Vector3(x + 0.04f, my, z + 0.025f), new Vector3(0.08f, 0.035f, 0.025f), Palette.Yellow);
    }
}
