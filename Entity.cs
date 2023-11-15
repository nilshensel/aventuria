using System;
using System.Numerics;

using Aventuria.Methods;

namespace Aventuria
{
	//vectors work with floats and raylib also seems to prefer them. gonna attempt to make things be floats for now but may have to change it later if math errors pop up
	internal class Entity {
		protected Entity() {
			Engine.entityList.Add(this);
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
		private float speed = 0;
		private float horizontalSpeed = 0;
		private float verticalSpeed = 0;
		private float direction = 0;
		private float friction = 0;
		public float Speed {
			get { return speed; }
			set {
				speed = value;

				horizontalSpeed = (float)(Method.LengthDirectionX(speed, direction));
				verticalSpeed = (float)(Method.LengthDirectionY(speed, direction));
			}
		}
		public float HorizontalSpeed {
			get { return horizontalSpeed; }
			set {
				horizontalSpeed = value;
				speed = (float)Method.PointDistance(position.X, position.Y, position.X + horizontalSpeed, position.Y + verticalSpeed);	//I think this is correct? contact me if ou get issues from this
			}
		}
		public float VerticalSpeed {
			get { return verticalSpeed; }
			set {
				verticalSpeed = value;
				speed = (float)Method.PointDistance(position.X, position.Y, position.X + horizontalSpeed, position.Y + verticalSpeed);
			}
		}
		public float Direction {
			get { return direction; }
			set { direction = value % 360; }
		}
		public float Friction {
			get { return friction; }
			set { friction = value; }
		}

		//hitboxes - TODO

		//sprites - TODO

		//events
			//logic
			public void InternalLogic() {	//this should not be public probably. I don't know how to make it so a class in a seperate file would be able to access this otherwise though. will have to change this later.
				speed = Math.Max(0, speed - friction);
				
				position.X += horizontalSpeed;
				position.Y += verticalSpeed;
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
				Engine.entityList.Remove(this);
			}
			public virtual void OnDestroy() { }
	}
}
