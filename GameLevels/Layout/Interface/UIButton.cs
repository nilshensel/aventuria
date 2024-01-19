using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;
using Aventuria.Engine.SaveSystem;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class UIButton : Entity
    {
        private int frame;
        private int MarginLeft;
        private int MarginTop;
        private bool Show;
        private ManagedTexture button = TextureManager.LoadMTexture("buttons", @"Objects\UI\buttons.png", new Vector2(0, 0), 8);

        public UIButton(char text, int marginLeft, int marginTop, bool show = true)
        {
            Show = show;
            MarginLeft = marginLeft;
            MarginTop = marginTop;

            switch(text)
            {
                case '1':
                    frame = 1;
                    break;
                case '2':
                    frame = 2;
                    break;
                case '3':
                    frame = 3;
                    break;
                case 'f':
                    frame = 4;
                    break;
                case 'p':
                    frame = 5;
                    break;
                case 'r':
                    frame = 6;
                    break;
                case ')':
                    frame = 7;
                    break;
                default:
                    frame = 0;
                    break;
            }
        }

        public override void OnGUI()
        {
            if (Show)
            {
                TextureManager.DrawMTexture(button, frame, MarginLeft, MarginTop);
            }
            else
            {
                TextureManager.DrawMTexture(button, 0, MarginLeft, MarginTop);
            }
        }

        public override void OnLogic()
        {
        }

        public void SetPositon(int X, int Y)
        {
            MarginLeft = X;
            MarginTop = Y;
        }

        public void Toggle(bool status)
        {
            Show = status;
        }
    }
}
