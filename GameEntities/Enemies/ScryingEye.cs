using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class ScryingEye : Enemy
    {
        private int CDCounter;
        private bool active = false;

        public ScryingEye(float x, float y) : base()
        {
            X = x;
            Y = y;
            MaxHP = 250;
            CurrentHP = MaxHP;
            AttackCD = 180;
            CDCounter = AttackCD;

            new ScryingEyePillar(X, Y);
            TextureManager.LoadMTexture("eye_sleep", @"Objects\enemies\eye\eye_sleep.png", new Vector2(0, 0), 2);
            TextureManager.LoadMTexture("eye_wake", @"Objects\enemies\eye\eye_wake.png", new Vector2(0, 0), 4);
            TextureManager.LoadMTexture("eye_open", @"Objects\enemies\eye\eye_open.png", new Vector2(0, 0), 1);
        }

        public override void OnLogic()
        {
            if (active)
            {
                Texture = TextureManager.Get("eye_open");

                if (CDCounter >= AttackCD)
                {
                    new ScryingEyeProjectile(X, Y);
                    CDCounter = 0;
                }
                else
                {
                    CDCounter++;
                }
            }
            else
            {
                Texture = TextureManager.Get("eye_sleep");

                if (Method.PointDistance(this.Position, EntitySpawner.player.Position) <= 64)
                {
                    Texture = TextureManager.Get("eye_wake");
                    Hitbox.Set(16, 16);
                    active = true;
                }
            }
        }

    }
}
