using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities.Enemies;
using Aventuria.Items;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Obsticle
{
    internal class ESymbole : Entity
    {
        Entity Obsticle;
        float interactionRange;
        public ESymbole(float x, float y, Entity Obsticle, float interactionRange)
        {
            X = x - 2;
            Y = y - 11;
            this.Obsticle = Obsticle;
            this.interactionRange = interactionRange;
            TextureManager.LoadMTexture("E", @"Objects\props\E_button.png", new Vector2(-2, 0), 2);
        }
        public override void OnLogic()
        {
            float distance = Vector2.Distance(Obsticle.Position, EntitySpawner.player.Position);
            if ((distance <= interactionRange))
            {
                Texture = TextureManager.Get("E");
                TextureFrame = 0;
                if (Raylib.IsKeyDown(KeyboardKey.KEY_E))
                    Destroy();
            }
            else
                TextureFrame = 1;
        }
    }
}


