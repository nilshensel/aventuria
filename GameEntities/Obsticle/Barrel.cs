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
    internal class Barrel : DestroyableObsticle
    {
		private ManagedTexture paticleTexture = TextureManager.LoadMTexture("barrel_particles", @"Objects\FX\barrelParticles.png", new Vector2(8, 8), 4);
        public Barrel(float x, float y) : base()
        {
			Depth = 9998;

            X = 16 * x;
            Y = 16 * y - 5;
            Hitbox.Set(16, 21, new Vector2(-1, -2));
            MaxHP = 150;
            CurrentHP = MaxHP;
            TextureManager.LoadMTexture("Barrel", @"Objects\props\Barrel.png", new Vector2(0, 0), 3);
            Texture = TextureManager.Get("Barrel");
			TextureSpeed = 0;
        }
        public override void takeDamage(double amount)
        {
            if (amount > 0)
            {
                //particles
                for (int i = 0; i < Program.GameRandom.Next(1, 3); i++)
                {

                    FXParticle particle = new FXParticle(
                        X + Texture.Width / 2,
                        Y + Texture.Height / 2,
                        paticleTexture,
                        0,
                        Program.GameRandom.Next(360),
                        Program.GameRandom.Next(1, 3) * 0.75
                    );

                    particle.DrawRotation = Program.GameRandom.Next(360);
                    particle.Depth = Depth + 1;

                    particle.Friction = 0.05;
                    particle.BounceOffSolid = true;

                    particle.TextureFrame = Program.GameRandom.Next(paticleTexture.FrameCount);
                    particle.LifeTimer = (int)Math.Floor(Defaults.TargetFPS * 1.75);
                }
                // textures when barrel gets damaged
                CurrentHP -= amount;
                if (CurrentHP <= 100 && CurrentHP > 50)
                {
                    TextureFrame = 1;
                    SoundManager soundManager = new SoundManager("/Sounds/Barrel3.wav");
                    soundManager.PlaySound(0.05f);
                }
                else if (CurrentHP <= 50 && CurrentHP > 0)
                {
                    TextureFrame = 2;
                    SoundManager soundManager = new SoundManager("/Sounds/Barrel4.wav");
                    soundManager.PlaySound(0.05f);
                }
                else if (CurrentHP <= 0)
                {
                    SoundManager soundManager = new SoundManager("/Sounds/Barrel2.wav");
                    soundManager.PlaySound(0.05f);
                    Destroy();
                    int itemType = Program.GameRandom.Next(0, 10);
                    // dropping item after getting destroyed with a chance of 1/10
                    switch (itemType)
                    {
                        case 1:
                            new HealthPack(X, Y);
                            break;
                        default:
                            break;
                    }
                }
            }
        }
    }
}


