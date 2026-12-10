using System.Numerics;

public enum Side { North, South, East, West }

public struct CollisionPoint
{
    public Vector2 Offset;
    public Side Side;

    public CollisionPoint(Vector2 offset, Side side) { Offset = offset; Side = side; }
}

public static class PointID
{
    public const int N1 = 0, N2 = 1, S1 = 2, S2 = 3, W1 = 4, W2 = 5, E1 = 6, E2 = 7;
}