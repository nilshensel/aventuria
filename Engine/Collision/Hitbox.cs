using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;

namespace Aventuria.Collision
{
	public class Hitbox
	{
		protected bool enabled = true;

		protected Rectangle rect = new(0, 0, 0, 0);
		protected Vector2 offset = new(0, 0);


		public virtual bool Enabled { 
			get => enabled; 
			set => enabled = value; 
		}

		public virtual Rectangle Rect { get => rect; }
		public virtual Vector2 Offset { 
			get => offset; 
			set => offset = value; 
		}

		public virtual float X {
			get => rect.X;
			set => rect.X = value - Offset.X;
		}
		public virtual float Y {
			get => rect.Y;
			set => rect.Y = value - Offset.Y;
		}

		public virtual float Width {
			get => rect.Width;
			set => rect.Width = value;
		}
		public virtual float Height {
			get => rect.Height;
			set => rect.Height = value;
		}
		
		public float Left { get => Rect.X; }
		public float Top { get => Rect.Y; }
		public float Right { get => Rect.X + Width; }
		public float Bottom { get => Rect.Y + Height; }
		

		//constructors
		public Hitbox() {}
		public Hitbox(float width, float height, Vector2 offset) {
			Width = width;
			Height = height;
			Offset = offset;
		}


		//methods
		/// <summary>
		/// sets the width, height and origin of the hitbox
		/// </summary>
		/// <param name="width"></param>
		/// <param name="height"></param>
		/// <param name="offset"></param>
		public void Set(float width, float height, Vector2 offset = default) {
			Width = width;
			Height = height;

			Offset = offset;
		}

		/// <summary>
		/// toggles whether the hitbox is enabled or not
		/// </summary>
		/// <param name="state"></param>
		public void Toggle(bool? state = null) {
			if(state == null) state = !Enabled;
			Enabled = (bool)state;
		}

		/// <summary>
		/// draws a rectangle where the hitbox is
		/// </summary>
		public void Draw() {
            Raylib.DrawRectangleLines((int)Rect.X-1, (int)Rect.Y-1, (int)Rect.Width+2, (int)Rect.Height+2, Enabled ? Color.RED : Color.BLUE);
        }
	}
}
