using System;
using System.Numerics;

using Aventuria.Methods;
using Raylib_cs;

namespace Aventuria
{
	public class Entity {
		protected Entity() {
			Program.entityList.Add(this);
		}

		//persistency - entities that aren't marked persistent will be removed from the entity list when a new level is loaded.
		private bool isPersistent = false;
		public bool IsPersistent {
			get { return isPersistent; }
			set { isPersistent = value; }
		}


		//position
		private Vector2 position = new Vector2();
		public Vector2 Position {
			get { return position; }
			set { position = value; }
		}
		public float X {
			get { return position.X; }
			set { position.X = value; }
		}
		public float Y {
			get { return position.Y; }
			set { position.Y = value; }
		}


		//movement
		private double speed = 0;
		private double horizontalSpeed = 0;
		private double verticalSpeed = 0;
		private double direction = 0;
		private double friction = 0;
		public double Speed {
			get { return speed; }
			set {
				speed = value;

				horizontalSpeed = Method.LengthDirectionX(speed, direction);
				verticalSpeed = Method.LengthDirectionY(speed, direction);
			}
		}
		public double HorizontalSpeed {
			get { return horizontalSpeed; }
			set {
				horizontalSpeed = value;
				speed = Method.PointDistance(position.X, position.Y, position.X + horizontalSpeed, position.Y + verticalSpeed);	//I think this is correct? contact me if ou get issues from this
				direction = Method.PointDirection(0,0,horizontalSpeed,verticalSpeed);
			}
		}
		public double VerticalSpeed {
			get { return verticalSpeed; }
			set {
				verticalSpeed = value;
				speed = Method.PointDistance(position.X, position.Y, position.X + horizontalSpeed, position.Y + verticalSpeed);
				direction = Method.PointDirection(0,0,horizontalSpeed,verticalSpeed);
			}
		}
		public double Direction {
			get { return direction; }
			set { 
				direction = value % 360; 
				
				horizontalSpeed = Method.LengthDirectionX(speed, direction);
				verticalSpeed = Method.LengthDirectionY(speed, direction);

				speed = Method.PointDistance(position.X, position.Y, position.X + horizontalSpeed, position.Y + verticalSpeed);
			}
		}
		public double Friction {
			get { return friction; }
			set { friction = value; }
		}

		//hitboxes - TODO
		private bool collisionEnabled = true;
		private Rectangle hitbox = new Rectangle(0,0,0,0);
		public bool CollisionEnabled {
			get { return collisionEnabled; }
			set { collisionEnabled = value; }
		}
		public Rectangle Hitbox {
			get { return hitbox; }
			set { hitbox = value; }
		}
		public float HitboxLeft {
			get { return X; }
		}
		public float HitboxTop {
			get { return Y; }
		}
		public float HitboxRight {
			get { return HitboxLeft + hitbox.Width; }
		}
		public float HitboxBottom {
			get { return HitboxTop + hitbox.Height; }
		}

		public void DrawHitbox(Color c) {
			Raylib.DrawRectangle((int)hitbox.X, (int)hitbox.Y, (int)hitbox.Width, (int)hitbox.Height, c);
		}

		//sprites - TODO

		//events
			//logic
			public void InternalLogic() {	//this should not be public probably. I don't know how to make it so a class in a seperate file would be able to access this otherwise though. will have to change this later.
				Speed = Math.Max(0, Speed - Friction);
				
				X += (float)HorizontalSpeed;
				Y += (float)VerticalSpeed;

				hitbox.X = X;
				hitbox.Y = Y;
			}

			public virtual void BeginLogic() { }
			public virtual void OnLogic() { }
			public virtual void EndLogic() { }

			//draw
			public virtual void BeginDraw() { }
			public virtual void OnDraw() { }
			public virtual void EndDraw() { }

			//GUI
			public virtual void BeginGUI() { }
			public virtual void OnGUI() { }
			public virtual void EndGUI() { }

			//destroy
			public void Destroy(bool runOnDestroy = true) {
				if (runOnDestroy) OnDestroy();
				Program.entityList.Remove(this);
			}
			public virtual void OnDestroy() { }
	}
}
