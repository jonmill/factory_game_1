using Godot;

namespace Factory.Game.Art;

/// <summary>One building's 3D model and how to bake it.</summary>
/// <param name="Id">Building id it draws.</param>
/// <param name="W">Footprint width in tiles.</param>
/// <param name="H">Footprint depth in tiles.</param>
/// <param name="Height">Tallest point in tiles, for framing the camera.</param>
/// <param name="Build">Adds the parts; gets the kit and the building's accent colour.</param>
/// <param name="Frames">Animation frames; 1 for a still model.</param>
/// <param name="Fps">Animation speed while working.</param>
/// <param name="Turns">Whether it is baked in all four facings (built facing north).</param>
/// <param name="Glows">Whether it has emissive parts worth a glow layer.</param>
/// <param name="Anchor">Wire attachment point in model coordinates, for poles.</param>
/// <param name="Smoke">Chimney mouth in model coordinates, where smoke rises while working.</param>
/// <param name="Flicker">Whether its light flickers like fire.</param>
/// <param name="Reach">How far its light reaches past the footprint, in tiles.</param>
/// <param name="Puffs">Other things it gives off while working (steam, sparks, dust), in model coordinates.</param>
/// <param name="Drive">What picks the animation frame: the clock, the machine's progress, or belt travel.</param>
/// <param name="Overhang">How far parts reach outside the footprint, in tiles (a sorter's arm), so the bake frames them.</param>
public sealed record ModelDef(string Id, int W, int H, float Height, System.Action<Kit, Color> Build, int Frames = 1, float Fps = 10, bool Turns = false, bool Glows = false, Vector3? Anchor = null, Vector3? Smoke = null, bool Flicker = false, float Reach = 1.2f, (Vector3 At, Emit Kind)[]? Puffs = null, FrameSource Drive = FrameSource.Time, float Overhang = 0f)
{
    /// <summary>Everything it gives off while working, smoke included.</summary>
    public (Vector3 At, Emit Kind)[] Emitters => [.. Smoke is { } s ? new[] { (s, Emit.Smoke) } : [], .. Puffs ?? []];
}

/// <summary>What picks a model's animation frame.</summary>
public enum FrameSource
{
    /// <summary>The clock, at the model's frame rate, while the machine works.</summary>
    Time,

    /// <summary>
    /// The machine's progress through its cycle: frame 0 at the start, the last frame at the end. A sorter's
    /// frames are its arm from the pick-up side (frame 0) to the drop side (last frame).
    /// </summary>
    Progress,

    /// <summary>Belt travel: the frames are one tile of belt movement, so slats slide at the items' speed.</summary>
    Travel,
}

/// <summary>What a working machine gives off.</summary>
public enum Emit
{
    /// <summary>Grey-brown smoke from burning fuel, drifting downwind.</summary>
    Smoke,

    /// <summary>White steam, quick to rise and fade.</summary>
    Steam,

    /// <summary>Bright sparks that jump and fall.</summary>
    Sparks,

    /// <summary>Dust kicked up at ground level.</summary>
    Dust,

    /// <summary>A faint coloured vapour, for terraforming exhausts.</summary>
    Vapor,
}

/// <summary>
/// The building models. Each building has its own file in Art/Buildings (a static <see cref="ModelDef"/> or
/// <see cref="ModelDef"/>[] property of this class); <c>docs/art/design-language.md</c> is the shared brief
/// that keeps them one world.
/// </summary>
public static partial class Models
{
    private static readonly Color _fire = new(1f, 0.5f, 0.15f);

    /// <summary>Every model: each static <see cref="ModelDef"/> or <see cref="ModelDef"/>[] property of <see cref="Models"/>.</summary>
    public static ModelDef[] All { get => field ??= Collect(); }

    private static ModelDef[] Collect()
    {
        Dictionary<string, ModelDef> byId = [];
        const System.Reflection.BindingFlags any = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
        foreach (System.Reflection.PropertyInfo p in typeof(Models).GetProperties(any).Where(p => p.Name != nameof(All)).OrderBy(p => p.Name))
        {
            object? v = p.GetValue(null);
            foreach (ModelDef m in v switch { ModelDef one => [one], ModelDef[] many => many, _ => [] })
            {
                if (!byId.TryAdd(m.Id, m))
                {
                    throw new System.InvalidOperationException($"Two models share the id '{m.Id}'.");
                }
            }
        }

        return [.. byId.Values];
    }

    private static Basis Yaw(float a) => new(Vector3.Up, a);

    private static Basis Roll(float a) => new(Vector3.Back, a);

    private static Basis Pitch(float a) => new(Vector3.Right, a);

    /// <summary>A bed of burning fuel: a dark rim, a red-orange layer and a near-white core, hottest in the middle.</summary>
    private static void Embers(Kit k, Vector3 at, float radius)
    {
        k.Cyl(at, radius, 0.02f, Palette.Fire(2.2f), -1, 24);
        k.Cyl(at + new Vector3(0, 0.005f, 0), radius * 0.62f, 0.02f, Palette.Glow(new Color(1f, 0.55f, 0.15f), 3f), -1, 20);
        k.Cyl(at + new Vector3(0, 0.01f, 0), radius * 0.3f, 0.02f, Palette.Glow(new Color(1f, 0.88f, 0.6f), 4f), -1, 16);
    }

    /// <summary>A tongue of flame: an orange cone with a yellow-white inner cone, <paramref name="height"/> tall.</summary>
    private static void Flame(Kit k, Vector3 at, float radius, float height)
    {
        k.Cyl(at, radius, height, Palette.Glow(new Color(1f, 0.45f, 0.1f), 2.6f), 0f, 10);
        k.Cyl(at, radius * 0.5f, height * 0.6f, Palette.Glow(new Color(1f, 0.85f, 0.5f), 3.6f), 0f, 8);
    }

    /// <summary>A building's colour as paint: darker and less saturated, so it reads as material, not as a label.</summary>
    private static Color Muted(Color c) => Color.FromHsv(c.H, c.S * 0.55f, c.V * 0.55f);
}
