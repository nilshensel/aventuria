using Aventuria.Engine.Methods;
using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class Orb : Entity
    {
        int MarginLeft;
        int MarginTop;
        ManagedTexture texture;

        public Orb(int marginbottom, int marginright)
        {
            MarginTop = marginbottom;
            MarginLeft = marginright;
            texture = TextureManager.LoadMTexture("ult_orb", @"Objects\UI\ult_orb.png", new Vector2(0, 0), 2);
        }

        public override void OnGUI()
        {
            if(EntitySpawner.player.ultimateUp)
            {
                TextureManager.DrawMTexture(texture, 0, MarginLeft, MarginTop);
            }
            else
            {
                TextureManager.DrawMTexture(texture, 1, MarginLeft, MarginTop);
            }

        }
    }
}
