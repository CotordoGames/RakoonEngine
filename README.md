# Rakoon Engine

Ciao! I go by Djalroid, and this is my first "big" custom game engine(2000 lines is quite small actually)

This documentation will NOT be very thorough, as my intentions with this engine weren't to make it public, but rather use it for a few games.

### What is the engine for?

This engine aims to make the development of 2d, tile based pixel art games as easy as possible for me, with (somewhat) lower resource usage than the "big 3" engines(unity, unreal, godot).

in my tests, the engine averages around 100 MB of usage, which is still too high for my liking, but most of it is Raylib's OpenGl driver(64 MB right out of the box!!)

## Documentation

### GameObjects
`GameObject`s are the primary part of the engine, they are basically *the engine itself* to be honest, so its important that I document at least them.

the `GameObject` class looks like this:
```
public abstract class GameObject
{
    //debug
    static int nextId;
    public readonly int Id = ++nextId;

    //transform
    public Vector2 Position;
    public Vector2 Velocity;
    public Vector2 Size;
    public Vector2 VisualScale = Vector2.One;
    public Vector2 ColliderOffset;
    public bool IsGrounded = false;
    public bool IsTouchingWallLeft = false;
    public bool IsTouchingWallRight = false;
    public bool TracksCollisions = true;
    public List<GameObject>? CurrentlyColliding = new List<GameObject>();
    public List<Component>? Components = new List<Component>();
    public int DrawOrder = 0;

    //mainly for the player
    public CollisionPoint[]? Points;
    public bool[] PointTouching = Array.Empty<bool>(); //1px outwards
    public GameObject?[] PointSolid = Array.Empty<GameObject>(); //what u hit boi

    //for building out the points around the player
    public void BuildPoints(float insetX, float insetY)
    {
        float l = ColliderOffset.X, t = ColliderOffset.Y;
        float r = l + ColliderSize.X, b = l + ColliderSize.Y;

        Points = new[]
        {
            //north
            new CollisionPoint(new Vector2(l + insetX, t), Side.North),
            new CollisionPoint(new Vector2(r - insetX, t), Side.North),

            //south
            new CollisionPoint(new Vector2(l + insetX, b), Side.South),
            new CollisionPoint(new Vector2(r - insetX, b), Side.South),

            //west
            new CollisionPoint(new Vector2(l, t + insetY), Side.West),
            new CollisionPoint(new Vector2(l, b - insetY), Side.West),

            //east
            new CollisionPoint(new Vector2(r, t + insetY), Side.East),
            new CollisionPoint(new Vector2(r, b - insetY), Side.East)
        };

        PointTouching = new bool[Points.Length];
        PointSolid = new GameObject[Points.Length];
    }

    //what object is it resting against
    public GameObject? GroundObject;
    public GameObject? WallLeftObject;
    public GameObject? WallRightObject;

    public uint Layer = 1;
    public uint BlockedBy = ~0u;

    //default set to size but can be changed
    Vector2? colliderSizeOverride = null;
    public Vector2 ColliderSize
    {
        get => colliderSizeOverride ?? Size;
        set => colliderSizeOverride = value;
    }

    //extra info
    public bool IsSolid = false;
    public bool CanMove = false;
    public bool Active = true;

    //graphics
    public Drawable? Graphic { get; set; } = null;
    public Color DebugColor { get; set; } = Color.Blue;
    public Color TintColor { get; set; } = Color.White;

    //the collider
    public Rectangle BoundingBox => new Rectangle(
            Position.X + ColliderOffset.X,
            Position.Y + ColliderOffset.Y,
            ColliderSize.X,
            ColliderSize.Y
        );


    //to load objects from a JSON file
    public virtual void LoadFromJson(JsonElement json) { }
    public virtual void AdditionalDraw() { }

    //functions that the object uses to change itself
    public abstract void Start();
    public abstract void Update(float deltaTime);

    public static bool TryGetPropertyCI(JsonElement json, string name, out JsonElement value)
    {
        foreach(var prop in json.EnumerateObject())
        {
            if(string.Equals(prop.Name, name, System.StringComparison.OrdinalIgnoreCase))
            {
                value = prop.Value;
                return true;
            }
        }
        value = default;
        return false;
    }

    public void UpdateComponents(float deltaTime)
    {
        for(int i = 0; i < Components?.Count; i++)
        {
            Components[i].Update(deltaTime);
        }
    }
}
```
It's quite a lot to take in, I know, so heres a list of values and what they mean/do:

`Position`: Describes and controls the 2D position of the given object

`Velocity`: Describes and controls how much the object is moving per frame

`Size`: Describes and controls the size of the given object, the origin is the top right center of the object(the raw position)

`VisualScale`: Describes and controls the scale of the `Drawable` attached to the object that gets rendered ever frame

`ColliderOffset`: Controls the offset of the collider so that colliders aren't "stuck" to the top-left corners of objects

`IsGrounded`: Returns `true` if the object is touching another solid object directly below it

`IsTouchingWallLeft`/`IsTouchingWallRight`: returns `true` if the object is touching another solid object immediately to the described direction

`TracksCollisions`: If this is on, the object loops through all of the objects currently colliding with it and adds them to an accessible list. this is expensive, which is why it's a toggle.

`CurrentlyColliding`: This is the list mentioned above, look for objects you want to do something on collision with the object here

`Components`: A list of components of the object, criminally unused in my own game

`DrawOrder`: what order the object should be drawn in, useful for things like fog or decoration

`Points`: an alternative 8-point based collision system for the player similar to that of SMWs, it is very buggy, only use it if you know what you're doing

`PointTouching`: ***Imma be honest I have to reread my DAMN code cause I forgor***

`PointSolid`: Returns the object that each of the given points are touching

`BuildPoints()`: Sets up and enables the aforementioned collision system

`GroundObject`/`WallLeftObject`/`WallRightObject`: the objects that the source object is touching immediately to its left/right/down

`Layer`/`BlockedBy`: Almost exclusively made for resolving player/enemy collisions earlier in the engine's life when it was more limited with what objects can be detected. mark this for *depreciation* in your mind

`colliderSizeOverride`: Used internally to decide what to set `ColliderSize` to(object size vs custom)

`ColliderSize`: Set this if you want your object's collider not to just be its size

TBC...
