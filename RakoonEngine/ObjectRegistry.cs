using System;
using System.Collections.Generic;
using System.Text;

public static class ObjectRegistry
{
    //keywords/ object names to tell the engine to do something if a specific type is found
    static readonly Dictionary<string, Func<GameObject>> factories = new(StringComparer.OrdinalIgnoreCase)
    {
        //plain solid rect
        ["solid_rect"] = () => new StaticSolid(),

        ["camera_zone"] = () => new CameraZone(),

        ["semisolid_rect"] = () => new SemiSolidRect(),

        ["ladder"] = () => new Ladder(),

        ["EnemyTrigger"] = () => new EnemyTrigger()
    };

    public static IEnumerable<string> Names => factories.Keys;
    public static void Register(string name, Func<GameObject> factory) => factories[name] = factory;

    public static GameObject? Create(string name) =>
        factories.TryGetValue(name, out var factory) ? factory() : null;
}