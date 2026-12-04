using System;

namespace Console3DMaze
{
    public struct BoundingBox2D
    {
        public float MinX { get; }
        public float MinY { get; }
        public float MaxX { get; }
        public float MaxY { get; }

        public BoundingBox2D(float centerX, float centerY, float halfSize)
        {
            MinX = centerX - halfSize;
            MaxX = centerX + halfSize;
            MinY = centerY - halfSize;
            MaxY = centerY + halfSize;
        }

        public bool Intersects(BoundingBox2D other)
        {
            return MinX < other.MaxX && MaxX > other.MinX &&
                   MinY < other.MaxY && MaxY > other.MinY;
        }
    }

    public abstract class GameObject
    {
        public string Name { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Radius { get; set; }
        public bool IsSolid { get; set; }
        public bool IsActive { get; set; } = true;
        public ConsoleColor Color { get; set; } = ConsoleColor.White;
        public char SpriteChar { get; set; } = '?';

        protected GameObject(string name, float x, float y, float radius, bool isSolid)
        {
            Name = name;
            X = x;
            Y = y;
            Radius = radius;
            IsSolid = isSolid;
        }

        public BoundingBox2D GetBounds() => new BoundingBox2D(X, Y, Radius);

        public bool CheckCollision(GameObject other)
        {
            if (!IsActive || !other.IsActive || this == other) return false;
            return GetBounds().Intersects(other.GetBounds());
        }

        public virtual void Update(float deltaTime) { }
        public virtual void OnCollision(GameObject other) { }
    }

    public class PlayerObject : GameObject
    {
        public float Angle { get; set; }
        public float MoveSpeed { get; set; } = 3.5f;
        public float RotSpeed { get; set; } = 2.2f;
        public int KeysCollected { get; set; } = 0;

        public PlayerObject(float x, float y, float angle)
            : base("Player", x, y, 0.25f, true)
        {
            Angle = angle;
            Color = ConsoleColor.Green;
        }
    }

    public class WallObject : GameObject
    {
        public WallObject(float gridX, float gridY)
            : base("Wall", gridX + 0.5f, gridY + 0.5f, 0.5f, true)
        {
            Color = ConsoleColor.Gray;
        }
    }

    public class KeyItemObject : GameObject
    {
        public KeyItemObject(float x, float y)
            : base("Key", x, y, 0.3f, false)
        {
            Color = ConsoleColor.Yellow;
            SpriteChar = 'K';
        }

        public override void OnCollision(GameObject other)
        {
            if (other is PlayerObject player && IsActive)
            {
                player.KeysCollected++;
                IsActive = false;
            }
        }
    }

    public class ExitPortalObject : GameObject
    {
        public bool IsEscaped { get; private set; }

        public ExitPortalObject(float x, float y)
            : base("ExitPortal", x, y, 0.4f, false)
        {
            Color = ConsoleColor.Cyan;
            SpriteChar = 'E';
        }

        public override void OnCollision(GameObject other)
        {
            if (other is PlayerObject)
            {
                IsEscaped = true;
            }
        }
    }
}
