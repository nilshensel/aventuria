using System.Numerics;
using Raylib_cs;

namespace Aventuria.Collision
{
	// an EntityHitbox is just a hitbox that automatically updates it's coordinates according to it's parent Entity when needed

    public class EntityHitbox : Hitbox
    {
		private Entity parent;

		public Entity Parent
		{
			get => parent;
			set {
				if(value.Hitbox != this) value.Hitbox = this;
				parent = value;
			}
		}

		public override Rectangle Rect {
			get {
				rect.X = parent.X - (Math.Sign(parent.XScale) == 1 ? Offset.X : Width - Offset.X);
				rect.Y = parent.Y - (Math.Sign(parent.YScale) == 1 ? Offset.Y : Height - Offset.Y);
				
				return rect;
			}
		}

		public override float X { get => Rect.X; }
		public override float Y { get => Rect.Y; }

		public override float Width 
		{ 
			get => rect.Width * Math.Abs(parent.XScale);
			set => rect.Width = value;
		}
		public override float Height 
		{ 
			get => rect.Height * Math.Abs(parent.YScale);
			set => rect.Height = value;
		}

		//constructors
		public EntityHitbox(Entity parent) {
			Parent = parent;
		}
		public EntityHitbox(Entity parent, float width, float height, Vector2 offset) {
			Parent = parent;
			this.Width = width;
			this.Height = height;
			
			this.Offset = offset;
		}
    }
}
