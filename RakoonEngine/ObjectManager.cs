using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Numerics;
using Raylib_cs;
using Color = Raylib_cs.Color;
using Rectangle = Raylib_cs.Rectangle;

public static class ObjectManager
{
    //master lists with all objects that we need to check in different scenarios
    public static List<GameObject> AllObjects = new List<GameObject>();
    public static List<GameObject> Solids = new List<GameObject>();
    public static List<GameObject> SemiSolids = new List<GameObject>();
    public static List<CameraZone> CameraZones = new List<CameraZone>();

    //persistant list of everything that can be drawn kept in order by DrawOrder
    //this survives frames
    static readonly List<GameObject> drawList = new List<GameObject>();

    //set this to true whenever we need to remove an object
    static bool drawListNeedsPurge = false;

    //array of objects that are currently on screen
    static readonly List<GameObject> debugVisible = new List<GameObject>(256);

    public static Font DebugFont = LoadDebugFont();
    
    //values to do with the spacial grid system
    const float CellSize = 64.0f;
    
    static readonly SpacialGrid staticGrid = new SpacialGrid(CellSize); //walls, floors, any object that doesnt move
    static readonly SpacialGrid frameGrid = new SpacialGrid(CellSize); //everything, gets rebuilt each frame
    
    static readonly List<GameObject> DynamicSolids = new List<GameObject>();
    static readonly List<GameObject> nearby = new List<GameObject>(64); // reused: solids near current entity
    static readonly List<GameObject> queryBuffer = new List<GameObject>(64); // reaused: neighbours for currentlycolliding
    
    static Font LoadDebugFont()
    {
        if (!File.Exists("assets/debug.ttf")) return Raylib.GetFontDefault();
        Font f = Raylib.LoadFontEx("assets/debug.ttf", 64, null, 0);
        Raylib.GenTextureMipmaps(ref f.Texture);
        Raylib.SetTextureFilter(f.Texture, TextureFilter.Trilinear);

        return f;
    }

    //a function to add an object into the master lists
    public static void AddObject(GameObject obj)
    {
        AllObjects.Add(obj);
        drawList.Add(obj);
        obj.Start();
        if (obj.IsSolid)
        {
            Solids.Add(obj);
            if (obj.CanMove) DynamicSolids.Add(obj);
            else staticGrid.Insert(obj);
        }
        if (obj is CameraZone cz) CameraZones.Add(cz);
        if (obj is SemiSolidRect) SemiSolids.Add(obj);
        if (obj.DebugColor == default) obj.DebugColor = Color.Blue;
        for(int i = 0; i < obj.Components?.Count; i++)
        {
            obj.Components[i].Owner = obj; //apply the owner of the components to the owner feild of each
        }
    }

    //hendles clearing out unused objects each frame
    static void EnsureDrawListReady()
    {
        //if something was removed, remove the now dead objects
        if (drawListNeedsPurge)
        {
            int w = 0; //write index-- where the next surviving object goes

            //r is the read index, it goes through each list entry
            for (int r = 0; r < drawList.Count; r++)
            {
                //object is active? move it  to the write position where not dead objects go
                if (drawList[r].Active) drawList[w++] = drawList[r];

                //dead objects are skipped and r moves one, but w doesnt
            }

            //remove leftover dupes
            drawList.RemoveRange(w, drawList.Count - w);
            drawListNeedsPurge = false; //reset
        }

        //insertion sort by draw order
        //if the list is already sorted, the while loop never runs, thus saving time
        for(int i = 1; i < drawList.Count; i++)
        {
            var item = drawList[i]; //object we are placing
            int j = i - 1; //compare against the one just before by draw order
            while(j >= 0 && drawList[j].DrawOrder > item.DrawOrder)
            {
                drawList[j + 1] = drawList[j];
                j--;
            }
            drawList[j + 1] = item;
        }
    }

    //deletes all objects, great for switching a scene(forshadowing is a literary de-)
    public static void ClearWorld()
    {
        AllObjects.Clear();
        Solids.Clear();
        CameraZones.Clear();
        SemiSolids.Clear();
        drawList.Clear();
        DynamicSolids.Clear();
        staticGrid.Clear();
        frameGrid.Clear();
    }

    //this is really game specific, and shouldnt be a part of the engine at ALL, but as the quite goes, "if it works. just don't touch it."
    static bool PassesThrough(GameObject e, Rectangle semi)
    {
        if(e.ClimbingOn == null) return false;
        Rectangle l = e.ClimbingOn.BoundingBox;
        return l.Y + l.Height > semi.Y + 1;
    }

    static void Step(GameObject entity, float MoveX, float MoveY)
    {
        //if the object uses points then send them to their code
        if(entity.Points != null)
        {
            StepPoints(entity, MoveX, MoveY);
            return;
        }

        //x axis first-- resolved separately for wall sliding
        entity.Position.X += MoveX;
        Rectangle boxX = entity.BoundingBox; //snapshot of where we are after moving

        foreach(var solid  in nearby)
        {
            if(!IsBlocking(entity, solid)) continue;

            Rectangle sb = solid.BoundingBox;

            if(Raylib.CheckCollisionRecs(boxX, sb))
            {
                if(MoveX > 0)
                    entity.Position.X = sb.X - entity.ColliderSize.X - entity.ColliderOffset.X;
                else if (MoveX < 0)
                    entity.Position.X = sb.X + sb.Width - entity.ColliderOffset.X;

                entity.Velocity.X = 0;
                boxX = entity.BoundingBox; //refresh the snapshot
            }
        }

        // y axis
        entity.Position.Y += MoveY;
        Rectangle boxY = entity.BoundingBox; //snapshot of where we are after moving

        foreach (var solid in nearby)
        {
            if (!IsBlocking(entity, solid)) continue;

            Rectangle sb = solid.BoundingBox;

            if (Raylib.CheckCollisionRecs(boxY, sb))
            {
                if (MoveY > 0)
                    entity.Position.Y = sb.Y - entity.ColliderSize.Y - entity.ColliderOffset.Y;
                else if (MoveY < 0)
                    entity.Position.Y = sb.Y + sb.Height - entity.ColliderOffset.Y;

                entity.Velocity.Y = 0;
                boxY = entity.BoundingBox; //refresh the snapshot
            }
        }

        //semisolids
        if(MoveY > 0)
        {
            foreach(var semi in SemiSolids)
            {
                if(!semi.Active) continue;

                Rectangle sb = semi.BoundingBox;

                if (PassesThrough(entity, sb)) continue;

                float prevBottom = boxY.Y + boxY.Height - MoveY;

                if (prevBottom > sb.Y) continue;

                if (Raylib.CheckCollisionRecs(boxY, sb))
                {
                    entity.Position.Y = sb.Y - entity.ColliderSize.Y - entity.ColliderOffset.Y;
                    entity.Velocity.Y = 0;
                    boxY = entity.BoundingBox; //refresh the snapshot
                    
                }
            }
        }
    }

    static void StepPoints(GameObject e, float moveX, float moveY)
    {
        e.Position.X += moveX;
        PushOut(e, horizontal: true);
        PushOut(e, horizontal: false);
        
        e.Position.Y += moveY;
        PushOut(e, horizontal: false);

        if (moveY > 0)
        {
                foreach(var p  in e.Points!)
                {
                    if (p.Side != Side.South) continue;

                    foreach(var semi in SemiSolids)
                    {
                        if(!semi.Active) continue;
                        Rectangle sb = semi.BoundingBox;
                        Vector2 wp = e.Position + p.Offset;

                        if (wp.Y - moveY > sb.Y) continue;
                        if (!Raylib.CheckCollisionPointRec(wp, sb)) continue;

                        e.Position.Y = sb.Y - p.Offset.Y;
                        e.Velocity.Y = 0;
                    }
                }
        }

        PushOut(e, horizontal: true);
    }

    static void UpdateProbes(GameObject entity)
    {
        Rectangle b = entity.BoundingBox; //reuse for all 3 probes

        Rectangle groundProbe = new Rectangle(b.X, b.Y + b.Height, b.Width, 1);
        Rectangle wallProbeLeft = new Rectangle(b.X - 1, b.Y, 1, b.Height);
        Rectangle wallProbeRight = new Rectangle(b.X + b.Width, b.Y, 1, b.Height);

        //local bools rather than refs because simpler
        bool grounded = false;
        GameObject? ground = null, left = null, right = null;

        foreach(var solid in nearby)
        {
            //you cant be grounded on someting that isnt solid, ect
            if (!IsBlocking(entity, solid)) continue;

            Rectangle sb = solid.BoundingBox;

            //after a probe finds something, no need to check any more for that condition
            if (ground == null && Raylib.CheckCollisionRecs(groundProbe, sb)) ground = solid;
            if (left == null && Raylib.CheckCollisionRecs(wallProbeLeft, sb)) left = solid;
            if (right == null && Raylib.CheckCollisionRecs(wallProbeRight, sb)) right = solid;


            //nothing left to find
            if (ground != null && left != null && right != null) break;
        }

        //semisolids
        if(!grounded && entity.Velocity.Y == 0)
        {
            foreach(var semi in SemiSolids)
            {
                if(!semi.Active) continue;
                if(PassesThrough(entity, semi.BoundingBox)) continue;

                if(Raylib.CheckCollisionRecs(groundProbe, semi.BoundingBox) && groundProbe.Y + groundProbe.Height > semi.BoundingBox.Y)
                {
                    ground = semi;
                    break; //one is all it takes
                }
            }
        }

        if(ground != null && left != null && right != null)
        {
            entity.CurrentlyColliding?.Add(ground);
            entity.CurrentlyColliding?.Add(left);
            entity.CurrentlyColliding?.Add(right);
        }
        entity.GroundObject = ground;
        entity.WallLeftObject = left;
        entity.WallRightObject = right;

        //pass results to entity
        entity.IsGrounded = ground != null;
        entity.IsTouchingWallLeft = left != null;
        entity.IsTouchingWallRight = right != null;
    }

    static Vector2 Dir(Side s) => s switch
    {
        Side.North => new Vector2(0, -1),
        Side.South => new Vector2(0, 1),
        Side.West => new Vector2(-1, 0),
        _ => new Vector2(1, 0),
    };

    static void UpdateProbesPoints(GameObject e)
    {
        for(int i = 0; i < e.Points!.Length; i++)
        {
            var p = e.Points![i];
            Vector2 probe = e.Position + p.Offset + Dir(p.Side);

            e.PointTouching[i] = false;
            e.PointSolid[i] = null;

            foreach(var solid in nearby)
            {
                if (!IsBlocking(e, solid)) continue;
                if (!Raylib.CheckCollisionPointRec(probe, solid.BoundingBox)) continue;

                e.PointTouching[i] = true;
                e.PointSolid[i] = solid;
                break;
            }
        }

        if (e.Velocity.Y >= 0)
        {
            for (int i = PointID.S1; i <= PointID.S2; i++)
            {
                if (e.PointSolid[i] != null) continue;

                Vector2 wp = e.Position + e.Points[i].Offset;

                foreach (var semi in SemiSolids)
                {
                    if (!semi.Active) continue;
                    Rectangle sb = semi.BoundingBox;

                    if (wp.Y > sb.Y + 0.5f) continue;
                    if (!Raylib.CheckCollisionPointRec(wp + Dir(Side.South), sb)) continue;

                    e.PointTouching[i] = true;
                    e.PointSolid[i] = semi;
                    break;
                }
            }
        }

        e.GroundObject = e.PointSolid[PointID.S1] ?? e.PointSolid[PointID.S2];
        e.WallLeftObject = e.PointSolid[PointID.W1] ?? e.PointSolid[PointID.W2];
        e.WallRightObject = e.PointSolid[PointID.E1] ?? e.PointSolid[PointID.E2];

        e.IsGrounded = e.GroundObject != null;
        e.IsTouchingWallLeft = e.WallLeftObject != null;
        e.IsTouchingWallRight = e.WallRightObject != null;
    }


    //runs all object's update functions
    public static void UpdateWorld(float deltaTime)
    {
        for(int i = AllObjects.Count - 1; i >= 0; i--)
        {
            var obj = AllObjects[i];

            //if its not active, dont do anything
            if (!obj.Active)
            {
                drawListNeedsPurge = true;
                if (obj.IsSolid)
                {
                    Solids.Remove(obj);
                    if (obj.CanMove) DynamicSolids.Remove(obj);
                }
                if (obj is CameraZone cz2) CameraZones.Remove(cz2);
                if (obj is SemiSolidRect) SemiSolids.Remove(obj);
                AllObjects.RemoveAt(i);
                continue;
            }

            obj.Update(deltaTime);
            obj.Graphic?.Update(deltaTime);
            obj.UpdateComponents(deltaTime);

            if (obj.CanMove)
            {
                float stepX = obj.Velocity.X * deltaTime * 60.0f;
                float stepY = obj.Velocity.Y * deltaTime * 60.0f;

                //region the entity could touch this frame-- its collider grown by velocity + 2
                Rectangle b = obj.BoundingBox;
                float dx = MathF.Abs(stepX) + 2, dy = MathF.Abs(stepY) + 2;
                Rectangle region = new  Rectangle(b.X - dx, b.Y - dy, b.Width + dx * 2, b.Height + dy * 2);
                
                //ask the grid what objects are near
                nearby.Clear();
                staticGrid.Query(region, nearby);
                nearby.AddRange(DynamicSolids);
                
                int steps = Math.Max(1, (int)MathF.Ceiling(Math.Max(MathF.Abs(stepX), MathF.Abs(stepY)) / 4f));

                for(int s = 0; s < steps; s++)
                {
                    Step(obj, stepX / steps, stepY / steps);
                }

                if (obj.Points != null) UpdateProbesPoints(obj);
                else UpdateProbes(obj);
            } 

        }
        
        frameGrid.Clear();
        for(int i = 0; i < AllObjects.Count; i++)
            if(AllObjects[i].Active) frameGrid.Insert(AllObjects[i]);

        for (int i = 0; i < AllObjects.Count; i++)
        {
            var a = AllObjects[i];

            a.CurrentlyColliding?.Clear();

            if (!a.Active || !a.TracksCollisions) continue;

            Rectangle aBox = a.BoundingBox; //cache it
            aBox.X -= 1; aBox.Y -= 1; aBox.Width += 2; aBox.Height += 2; //grow it by 1 on all sides so we can detect collisions between solid flush objects

            queryBuffer.Clear();
            frameGrid.Query(aBox, queryBuffer);

            foreach (var b in queryBuffer)
            {
                if (!b.Active || b == a) continue;
                
                if (Raylib.CheckCollisionRecs(aBox, b.BoundingBox) && !a.CurrentlyColliding!.Contains(b))
                {
                    a.CurrentlyColliding.Add(b);
                }
            }
        }
    }

    //draw all of the objects
    public static void DrawWorld(Rectangle cameraView)
    {
        if (!DebugFlags.DrawObjects) return;

        //sort and comp[act first so the loop below has an accurate list
        EnsureDrawListReady();

        //just a plain for-loop
        for(int i = 0; i < drawList.Count; i++)
        {
            var obj = drawList[i];

            //skip all inactive or non-drawable objects before we do any work because we are lazy fucks
            if (!obj.Active || obj.Graphic == null) continue;

            //only render stuff the camera can see
            Rectangle drawBounds = new Rectangle(obj.Position.X, obj.Position.Y, obj.Size.X, obj.Size.Y);
            if (!Raylib.CheckCollisionRecs(drawBounds, cameraView)) continue;

            Vector2 drawSize = obj.Size * obj.VisualScale; // objects now can multiply the graphic's draw size
            Vector2 drawPosition = obj.Position + new Vector2((obj.Size.X - drawSize.X) / 2, obj.Size.Y - drawSize.Y); //adjust the position

            obj.Graphic.Draw(Vector2.Round(drawPosition), Vector2.Round(drawSize), obj.TintColor);
            obj.AdditionalDraw(); //for things like health bars that are not part of the main graphic
        }
    }

    public static void DrawDebugWorld(Rectangle cameraView, float LineThick)
    {
        EnsureDrawListReady(); //compact + sort yadayda

        //cull once-- empty the buffer and collect only active objects that overlap the camera
        debugVisible.Clear();
        for(int i = 0; i < drawList.Count; i++)
        {
            var o = drawList[i];
            if (!o.Active) continue;

            Rectangle bounds = new Rectangle(o.Position.X, o.Position.Y, o.Size.X, o.Size.Y);
            if (Raylib.CheckCollisionRecs(bounds, cameraView)) debugVisible.Add(o);
        }

        //since draw list was already sorted, this list is too by default.

        //loop over the rectangles only once and keep them separate from the text so raylib can batch them
        for (int i = 0; i < debugVisible.Count; i++)
        {
            if (!DebugFlags.DrawCollisions) break;

            var obj = debugVisible[i];

            //collider rect in world space rounded to whole pixels
            Rectangle debugRect = new Rectangle(Vector2.Round(obj.Position) + Vector2.Round(obj.ColliderOffset), Vector2.Round(obj.ColliderSize));

            if(obj is CameraZone)
            {
                if (DebugFlags.CameraZones)
                {
                    Raylib.DrawRectangleRec(debugRect, new Color(0, 255, 0, 24));
                    Raylib.DrawRectangleLinesEx(debugRect, LineThick, new Color(0, 255, 0, 255));
                }
            }
            else
            {
                Raylib.DrawRectangleRec(debugRect, new Color((byte)obj.DebugColor.R, (byte)obj.DebugColor.G, (byte)obj.DebugColor.B, (byte)48));
                Raylib.DrawRectangleLinesEx(debugRect, LineThick, obj.DebugColor);

                if (obj.Points != null)
                    for (int p = 0; p < obj.Points.Length; p++)
                        Raylib.DrawCircleV(Vector2.Round(obj.Position + obj.Points[p].Offset), LineThick,
                            obj.PointTouching[p] ? Color.Red : Color.Green);
            }
        }

        if (DebugFlags.DrawGrid)
        {
            DrawGrid2D(8, 8, cameraView, LineThick * 0.5f, new Color(128, 128, 128, 96));
            DrawGrid2D(64, 64, cameraView, LineThick * 0.5f, new Color(255, 255, 255, 128));
        }

        //second loop-- only text labels
        if (DebugFlags.Text)
        {
            for (int i = 0; i < debugVisible.Count; i++)
            {
                var textobj = debugVisible[i];

                //hide camera zone labels unless camera zone debugging is on
                if (textobj is CameraZone && !DebugFlags.CameraZones) continue;

                //camera zones get extra info, but everything else gets generalized becuase im hella racist
                string label = textobj is CameraZone camz ? $"{textobj.GetType()}\n" +
                    $"size: {textobj.ColliderSize}\n" +
                    $"border?: {camz.BorderX}, {camz.BorderY}\n" +
                    $"offsets: {camz.Offset}"
                    : 
                    $"{textobj.GetType()}\n" +
                    $"size: {textobj.ColliderSize}";

                Raylib.DrawTextPro(DebugFont, label, textobj.Position, Vector2.Zero, 0f, 4, 0, Color.White);
            }
        }
    }

    static void PushOut(GameObject e, bool horizontal)
    {
        foreach(var p in e.Points!)
        {
            bool isHorizontalPoint = p.Side == Side.West || p.Side == Side.East;
            if (isHorizontalPoint != horizontal) continue;

            foreach(var solid in nearby)
            {
                if (!IsBlocking(e, solid)) continue;

                Rectangle sb = solid.BoundingBox;
                if (!Raylib.CheckCollisionPointRec(e.Position + p.Offset, sb)) continue;

                switch(p.Side){
                    case Side.East:
                        e.Position.X = sb.X - p.Offset.X;
                        if (e.Velocity.X > 0) e.Velocity.X = 0;
                        break;

                    case Side.West:
                        e.Position.X = sb.X + sb.Width - p.Offset.X;
                        if (e.Velocity.X < 0) e.Velocity.X = 0;
                        break;

                    case Side.South:
                        e.Position.Y = sb.Y - p.Offset.Y;
                        if (e.Velocity.Y > 0) e.Velocity.Y = 0;
                        break;

                    case Side.North:
                        e.Position.Y = sb.Y + sb.Height - p.Offset.Y;
                        if (e.Velocity.Y < 0) e.Velocity.Y = 0;
                        break;
                }
            }
        }
    }

    //helper
    static bool IsBlocking(GameObject entity, GameObject solid)
    {
        return solid != entity
            && solid.Active
            && (entity.BlockedBy & solid.Layer) != 0;
    }

    public static void DrawGrid2D(float w, float h, Rectangle cameraView, float lineThick, Color color)
    {
        if (w <= 0.0f || h <= 0.0f) return;
        
        float right = cameraView.X + cameraView.Width;
        float bottom = cameraView.Y + cameraView.Height;
        
        int firstCol = (int)MathF.Floor(cameraView.X / w);
        int lastCol = (int)MathF.Ceiling(right / w);
        int firstRow = (int)MathF.Floor(cameraView.Y / h);
        int lastRow = (int)MathF.Ceiling(bottom / h);

        for (int col = firstCol; col < lastCol; col++)
        {
            float x = col * w;
            Raylib.DrawLineEx(
                new Vector2(x, cameraView.Y),
                new Vector2(x, bottom),
                lineThick,
                color
                );
        }

        for (int row = firstRow; row < lastRow; row++)
        {
            float y = row * h;
            Raylib.DrawLineEx(
                new Vector2(cameraView.X, y),
                new Vector2(right, y),
                lineThick,
                color
            );
        }
        
        

    }
}
