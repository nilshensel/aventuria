using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels.Layout.Buttons
{
    internal class Button : Entity
    {
        public int hoveredButtonIndex;
        public Rectangle hitbox;
        public Button()
        {

        }
        public override void OnLogic()
        {
            // Check for mouse hover over buttons
            hoveredButtonIndex = 0;
            if (Raylib.IsKeyPressed(KeyboardKey.KEY_F11))
            {
                hitbox.X *= 3;
                hitbox.Y *= 3;
                hitbox.Width *= 3;
                hitbox.Height *= 3;
            }
            Raylib.DrawRectangleLines((int)hitbox.X - 1, (int)hitbox.Y - 1, (int)hitbox.Width + 2, (int)hitbox.Height + 2, Color.RED);

            if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), hitbox))
            {
                hoveredButtonIndex = 1; // Set the index of the hovered button
            }
            if (Raylib.IsMouseButtonPressed(MouseButton.MOUSE_LEFT_BUTTON))
            {

                if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), hitbox))
                {
                    ButtonPressedLogic();
                }
            }
        }
        protected void SetHitbox(Rectangle Hitbox)
        {
            this.hitbox = Hitbox;
            hitbox.X += View.WindowWidth / 2;
            hitbox.Y += View.WindowHeight / 2;
        }
        public virtual void ButtonPressedLogic() { }
    }
}

