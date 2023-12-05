using System.Numerics;
using Raylib_cs;

namespace Aventuria
{
    public class EntityHitbox
    {

        public bool Enabled = true; //whether the hitbox is enabled or disabled
        public int Team = 0;            //which team the hitbox belongs to (team 0 is the neutral team)

        public Vector2 Origin = new Vector2(0, 0);

        private Rectangle rect = new Rectangle(0, 0, 8, 8);

        public Rectangle Rect { get => rect; }
        public float X
        {
            get => rect.X;
            set => rect.X = value - Origin.X;
        }
        public float Y
        {
            get => rect.Y;
            set => rect.Y = value - Origin.Y;
        }

        public float Width
        {
            get => rect.Width;
            set => rect.Width = value;
        }
        public float Height
        {
            get => rect.Height;
            set => rect.Height = value;
        }


        public float Left { get => rect.X; }
        public float Top { get => rect.Y; }
        public float Right { get => rect.X + rect.Width; }
        public float Bottom { get => rect.Y + rect.Height; }


        public EntityHitbox() { }
        public EntityHitbox(float width = 16, float height = 16, float originX = 0, float originY = 0)
        {
            Origin = new Vector2(originX, originY);

            Width = width;
            Height = height;
        }
        public EntityHitbox(float width, float height, Vector2 origin)
        {
            Origin = origin;

            Width = width;
            Height = height;
        }

        public void Draw()
        {
            Raylib.DrawRectangleLines((int)X - 1, (int)Y - 1, (int)Width + 1, (int)Height + 1, Enabled ? Color.RED : Color.BLUE);
        }
    }
}
