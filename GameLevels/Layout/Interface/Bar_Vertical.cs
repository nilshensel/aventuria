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
    internal class Bar_Vertical : Entity
    {
        string Type;
        int MarginTop;
        int MarginLeft;
        int Offset;
        ManagedTexture edge = TextureManager.LoadMTexture("bar_edge_v", @"Objects\UI\bar_edge_v.png", new Vector2(0, 0), 2);
        ManagedTexture color = TextureManager.LoadMTexture("bar_color_v", @"Objects\UI\bar_color_v.png", new Vector2(0, 0), 2);
        // 0: gray, 1: red, 2: yellow, 3: green, 4: purple

        public Bar_Vertical(string type, int margintop, int marginleft) : base()
        {
            Type = type;
            MarginTop = margintop;
            MarginLeft = marginleft;
        }

        public override void OnGUI()
        {
            int maxcooldown = EntitySpawner.player.dashCooldown;
            int currentcooldown = EntitySpawner.player.remainingDashCooldown;

            TextureManager.DrawMTexture(edge, 0, MarginLeft, MarginTop);
            TextureManager.DrawMTexture(edge, 1, MarginLeft, MarginTop + (int)maxcooldown + 4);
            fillDashBar(currentcooldown, maxcooldown);
        }

        public void fillDashBar(double current, double max)
        {
            for (int i = 0; i <= max; i++)
            {
                Offset = MarginTop + i + 4;

                if (i < current)
                {
                    TextureManager.DrawMTexture(color, 0, MarginLeft, Offset);
                }
                else
                {
                    TextureManager.DrawMTexture(color, 1, MarginLeft, Offset);
                }
            }
        }
    }
}
