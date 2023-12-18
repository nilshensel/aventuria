using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Raylib_cs;

namespace Aventuria.GameEntities
{
    internal class Ladder : Entity
    {
        public Ladder(float x, float y)
        {
            X = x;
            Y = y;
            Hitbox.Set(16, 16);
        }

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.WHITE);
        }

        public override void OnLogic()
        {
            if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
            {
                if (Program.currentLevel == Defaults.level1)
                {
                    Level.Load(Defaults.level2);
                    EntitySpawner.player.X = 150;
                    EntitySpawner.player.Y = 150;

                }
                if (Program.currentLevel == Defaults.level2)
                {
                    Level.Load(Defaults.bossLevel);
                }
            }
        }
    }
}
