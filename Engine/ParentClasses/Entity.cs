using System.Numerics;

using Raylib_cs;
using Aventuria.Methods;

using Aventuria.TextureManagement;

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
        }

        //destructor
        ~Entity()
        {
            Console.WriteLine($"{this} was properly removed."); //TODO - figure out why the first instance of an entity doesn't get garbage collected; this may not be a problem because it seems to still get removed from the game but maybe this could cause some kinda leak?
            Destroy(false);
        }


        /// <summary>
        /// Persistency - entities that aren't marked persistent will be removed from the entity list when a different level is loaded.
        /// </summary>
        public bool IsPersistent = false;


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
                Hitbox.X = value;
            }
        }
        public float Y
        {
            get => Position.Y;
            set
            {
                position.Y = value;
                Hitbox.Y = value;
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


        #region hiboxes

        public Rectangle Hitbox = new Rectangle(0, 0, 0, 0);
        public bool HitboxEnabled = false;

        public float HitboxLeft { get => Hitbox.X - Hitbox.Width / 2; }
        public float HitboxTop { get => Hitbox.Y - Hitbox.Height / 2; }
        public float HitboxRight { get => Hitbox.X + Hitbox.Width / 2; }
        public float HitboxBottom { get => Hitbox.Y + Hitbox.Height / 2; }

        /// <summary>
        /// sets an entity's hitbox width and height.
        /// <para>optional argument sets whether the hitbox is enabled or disabled</para>
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="hitboxEnabled"></param>
        public void SetHitbox(float width, float height, bool? hitboxEnabled = null)
        {
            Hitbox.Width = width;
            Hitbox.Height = height;

            if (hitboxEnabled != null) HitboxEnabled = (bool)hitboxEnabled;
        }

        /// <summary>
        /// draws an entity's hitbox
        /// </summary>
        public void DrawHitbox()
        {
            Raylib.DrawRectangleLines((int)Hitbox.X - 1, (int)Hitbox.Y - 1, (int)Hitbox.Width + 1, (int)Hitbox.Height + 1, HitboxEnabled ? Color.BLUE : Color.RED);
        }

        #endregion


        #region visuals

        //sprites
        private ManagedTexture? texture = null; //the managed texture the entity uses

        private Rectangle drawDest = new Rectangle(); //internal rectangle for drawing the entity's texture

        private float drawXscale = 1;   //the horizontal scale at which the texture will be drawn
        private float drawYscale = 1;   //the vertical scale at which the texture will be drawn

        public float TextureFrame = 0;  //the current frame of the texture that will be drawn
        public float TextureSpeed = 0.1f;   //how fast the frame will update

        public Color BlendColor = Color.WHITE;  //the color that the texture will blend with

        public ManagedTexture? MTexture
        {
            get => texture;
            set
            {
                texture = value;

                if (texture != null)
                {
                    drawDest.Width = DrawXScale * texture.Texture.Width;
                    drawDest.Height = DrawYScale * texture.Texture.Height;

                    TextureFrame %= texture.FrameCount;
                }
            }
        }

        public float DrawXScale
        {
            get => drawXscale;
            set
            {
                drawXscale = Math.Clamp(value, -1, 1);

                if (MTexture != null)
                {
                    drawDest.Width = value * MTexture.Width;
                }
            }
        }
        public float DrawYScale
        {
            get => drawYscale;
            set
            {
                drawYscale = Math.Clamp(value, -1, 1);

                if (MTexture != null)
                {
                    drawDest.Height = value * MTexture.Height;
                }
            }
        }

        /// <summary>
        /// default way to draw an entitie's sprite
        /// </summary>
        public void DrawSelf()
        {
            if (MTexture == null) return;
            TextureManager.DrawMTextureExt(
                MTexture,
                (int)TextureFrame,
                (int)X,
                (int)Y,
                DrawXScale,
                DrawYScale,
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
                Program.layerList[depth].Remove(this);
                if (Program.layerList[depth].Count <= 0) Program.layerList.Remove(depth);   //remove old layer if list is empty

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
            if (MTexture != null)
            {
                TextureFrame += TextureSpeed;
                TextureFrame %= MTexture.FrameCount;

                drawDest.X = (int)TextureFrame * drawDest.Width;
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

            if (Program.layerList[Depth].Contains(this))
            {
                Program.layerList[Depth].Remove(this);
                if (Program.layerList[Depth].Count <= 0) Program.layerList.Remove(Depth);
            }

            if (Program.entityList.Contains(this)) Program.entityList.Remove(this);
        }

        public virtual void OnDestroy() { }

        #endregion
    }
}
