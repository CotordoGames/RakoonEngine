using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Text.Json;
using Raylib_cs;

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
    public GameObject? ClimbingOn;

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

