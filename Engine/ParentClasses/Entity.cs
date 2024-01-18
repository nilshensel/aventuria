using System.Numerics;

using Raylib_cs;

using Aventuria.Collision;
using Aventuria.TextureManagement;

using Aventuria.Methods;
using Aventuria.Engine.Helpers;

namespace Aventuria
{
	public class Entity
    {

        //constructor
        protected Entity()
        {
            Program.entityList.Add(this);

            //add to layer
            depth = 0;
            if (!Program.layerList.ContainsKey(depth)) Program.layerList.Add(depth, new List<Entity>());
            Program.layerList[depth].Add(this);

			//set up hitbox
			Hitbox = new EntityHitbox(this);
        }

        //destructor
        ~Entity()
        {
            Destroy(false);
        }


        /// <summary>
        /// Persistency - entities that aren't marked persistent will be removed from the entity list when a different level is loaded.
        /// </summary>
        public bool IsPersistent = false;

		public bool IsAlive { get => Program.entityList.Contains(this); }

        #region position

        private Vector2 position = new Vector2();
        public Vector2 Position
        {
            get => position;
            set
            {
                X = value.X;
                Y = value.Y;
            }
        }

        public float X
        {
            get => Position.X;
            set
            {
                position.X = value;
            }
        }
        public float Y
        {
            get => Position.Y;
            set
            {
                position.Y = value;
            }
        }

        #endregion


        #region movement

        private double speed = 0;
        private double horizontalSpeed = 0;
        private double verticalSpeed = 0;
        private double direction = 0;

        public double Friction = 0;

        public double Speed
        {
            get { return speed; }
            set
            {
                speed = value;

                horizontalSpeed = Method.LengthDirectionX(speed, direction);
                verticalSpeed = Method.LengthDirectionY(speed, direction);
            }
        }
        public double HorizontalSpeed
        {
            get { return horizontalSpeed; }
            set
            {
                horizontalSpeed = value;
                speed = Method.PointDistance(Position.X, Position.Y, Position.X + horizontalSpeed, Position.Y + verticalSpeed); //I think this is correct? contact me if ou get issues from this
                direction = Method.PointDirection(0, 0, horizontalSpeed, verticalSpeed);
            }
        }
        public double VerticalSpeed
        {
            get { return verticalSpeed; }
            set
            {
                verticalSpeed = value;
                speed = Method.PointDistance(Position.X, Position.Y, Position.X + horizontalSpeed, Position.Y + verticalSpeed);
                direction = Method.PointDirection(0, 0, horizontalSpeed, verticalSpeed);
            }
        }
        public double Direction
        {
            get { return direction; }
            set
            {
                direction = value % 360;

                horizontalSpeed = Method.LengthDirectionX(speed, direction);
                verticalSpeed = Method.LengthDirectionY(speed, direction);

                speed = Method.PointDistance(Position.X, Position.Y, Position.X + horizontalSpeed, Position.Y + verticalSpeed);
            }
        }

		#endregion


		#region scale
			//raylib's draw methods work really weirdly with scaling. for the moment I reccomend keeping these to 1/-1.

			public float XScale = 1;
			public float YScale = 1;
		#endregion


		#region hitboxes
			public Hitbox Hitbox;
        #endregion


        #region visuals

		public bool visible = true;	//whether the entity should be drawn; when this is false any draw/gui events will be skipped entirely!

        //sprites
        public ManagedTexture? texture = null; //the managed texture the entity uses

		private double drawRotation = 0;

        public float TextureFrame = 0;  //the current frame of the texture that will be drawn
        public float TextureSpeed = 0.1f;   //how fast the frame will update

        public Color BlendColor = Color.WHITE;  //the color that the texture will blend with

        public ManagedTexture? Texture
        {
            get => texture;
            set
            {
                texture = value;

                if (texture != null)
                {
                    TextureFrame %= texture.FrameCount;
                }
            }
        }

		public double DrawRotation
		{
			get => drawRotation;
			set => drawRotation = value%360;
		}

        /// <summary>
        /// default way to draw an entitie's sprite
        /// </summary>
        public void DrawSelf()
        {
            if (Texture == null) return;
            TextureManager.DrawMTextureExt(
                Texture,
                (int)TextureFrame,
                (int)X,
                (int)Y,
                XScale,
                YScale,
				(float)drawRotation,
                BlendColor
            );

        }

        //depth
        private int depth = 0;

        public int Depth
        {
            get { return depth; }
            set
            {
                //remove from old layer		// it would probably be good to check if the layer exists first, but if it didn't that meant something would have gone horribly wrong anyway and we probably *want* that to cause an error
				if(Program.layerList.ContainsKey(depth)) {
					Program.layerList[depth].Remove(this);
					if (Program.layerList[depth].Count <= 0) Program.layerList.Remove(depth);   //remove old layer if list is empty
				}

                //update depth
                depth = value;

                //add to new layer
                if (!Program.layerList.ContainsKey(depth)) Program.layerList.Add(depth, new List<Entity>());    // make new layer if this is the first entity to be added
                Program.layerList[depth].Add(this);
            }
        }

        #endregion


        #region events

        //logic
        internal void InternalLogic()
        {
            //update speed	
            Speed = Math.Max(0, Speed - Friction);

            //update position
            X += (float)HorizontalSpeed;
            Y += (float)VerticalSpeed;


            //update texture
            if (Texture != null)
            {
                TextureFrame += TextureSpeed;
                TextureFrame %= Texture.FrameCount;
            }
        }

        public virtual void BeginLogic() { }
        public virtual void OnLogic() { }
        public virtual void EndLogic() { }

        //draw
        public virtual void BeginDraw() { }
        public virtual void OnDraw() { DrawSelf(); }
        public virtual void EndDraw() { }

        //GUI
        public virtual void BeginGUI() { }
        public virtual void OnGUI() { }
        public virtual void EndGUI() { }

        //destroy
        /// <summary>
        /// deletes an entity for deletion from the game. 
        /// </summary>
        /// <param name="runOnDestroy"></param>
        public void Destroy(bool runOnDestroy = true)
        {
            if (runOnDestroy) OnDestroy();

            if (Program.layerList.ContainsKey(Depth) && Program.layerList[Depth].Contains(this))
            {
                Program.layerList[Depth].Remove(this);
                if (Program.layerList[Depth].Count <= 0) Program.layerList.Remove(Depth);
            }

            if (Program.entityList.Contains(this)) Program.entityList.Remove(this);
        }

        public virtual void OnDestroy() { }
		#endregion


		#region static methods
			/// <summary>
			/// gets a list of living entities of a given type
			/// </summary>
			/// <param name="entityType"></param>
			/// <returns></returns>
			public static List<Entity> GetAll(Type entityType) {
				return Program.entityList.FindAll((Entity x) => Helpers.IsType(ref x, entityType));
			}

			/// <summary>
			/// gets the amount of living entities of a given type
			/// </summary>
			/// <param name="entityType"></param>
			/// <returns></returns>
			public static int Count(Type entityType) {
				return Program.entityList.Count((Entity x) => Helpers.IsType(ref x, entityType));
			}

			/// <summary>
			/// gets the amount of living entities of multiple types
			/// </summary>
			/// <param name="entityType"></param>
			/// <returns></returns>
			public static int Count(Type[] entityType) {
				int num = 0;
				foreach (Type t in entityType) num += Count(t);

				return num;
			}
		#endregion
	}
}
