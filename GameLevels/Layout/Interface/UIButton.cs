using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class UIButton : Entity
    {
        private int frame;
        private int MarginLeft;
        private int MarginTop;
        private int Offset;
        private ManagedTexture button = TextureManager.LoadMTexture("buttons", @"Objects\UI\buttons.png", new Vector2(0, 0), 8);

        public UIButton(char text, int marginLeft, int marginTop)
        {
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
                case 'e':
                    frame = 4;
                    break;
                case 'f':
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
            TextureManager.DrawMTexture(button, frame, MarginLeft, MarginTop);
        }
    }
}
