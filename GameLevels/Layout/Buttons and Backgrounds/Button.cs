using Aventuria.Engine.SoundManagement;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels.Layout.Buttons_and_Backgrounds
{
    internal class Button : Entity
    {
        protected int hoveredButtonIndex;

        public override void OnLogic()
        {
            hoveredButtonIndex = 0;
            if (Raylib.CheckCollisionPointRec(Method.GetMouseWorldPosition(), Hitbox.Rect))
            {
                hoveredButtonIndex = 1; // Set the index of the hovered button
            }
            if (Raylib.IsMouseButtonPressed(MouseButton.MOUSE_LEFT_BUTTON))
            {

                if (Raylib.CheckCollisionPointRec(Method.GetMouseWorldPosition(), Hitbox.Rect))
                {
                    SoundManager soundManager = new SoundManager("/Sounds/Button_picked.wav");
                    Raylib.SetSoundVolume(soundManager.loadSound, 0.01f);
                    soundManager.PlaySound(0.1f);
                    ButtonPressedLogic();
                }
            }
        }
        public virtual void ButtonPressedLogic() { }
    }
}

