using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Players;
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
    internal class SecretDoor : DestroyableObsticle
    {
        LevelBuilder levelBuilder;
        private int[,] textureMap;
        public SecretDoor(float x, float y, LevelBuilder level) : base()
        {
			Depth = 9998;
            X = 16 * x;
            Y = 16 * y;
            Hitbox.Set(16, 16);
            MaxHP = 150;
            CurrentHP = MaxHP;
            levelBuilder = level;
            TextureManager.LoadMTexture("destroyable_wall", @"Objects\LevelTiles\destroyable_wall.png", new Vector2(0, 0), 1);
            TextureManager.LoadMTexture("destroyable_wall1", @"Objects\LevelTiles\destroyable_wall1.png", new Vector2(0, 0), 1);
            TextureManager.LoadMTexture("destroyable_wall2", @"Objects\LevelTiles\destroyable_wall2.png", new Vector2(0, 0), 1);
            Texture = TextureManager.Get("destroyable_wall1");
            textureMap = level.GetTextureMap();
            textureMap[(int)y,(int) x] = 5;
        }


        
        public override void takeDamage(double amount)
        {
            CurrentHP -= amount;
            if (amount > 0) // changes texture if it gets damaged
            {
                if (CurrentHP <= 100 && CurrentHP > 50)
                {
                    Texture = TextureManager.Get("destroyable_wall1");
                    SoundManager soundManager = new SoundManager("/Sounds/Barrel3.wav");
                    soundManager.PlaySound(0.05f);

                }
                else if (CurrentHP <= 50 && CurrentHP > 0)
                {
                    Texture = TextureManager.Get("destroyable_wall2");
                    SoundManager soundManager = new SoundManager("/Sounds/Barrel4.wav");
                    soundManager.PlaySound(0.05f);

                }
                else if (CurrentHP <= 0)
                {
                    SoundManager soundManager = new SoundManager("/Sounds/Barrel2.wav");
                    soundManager.PlaySound(0.05f);
                    Destroy();
                    levelBuilder.GenerateSecretRoom((int)Y / 16, (int)X / 16); // creates secret room according to the logic in the individual levels
                }
            }
		}

		public override void EndLogic()
		{
			List<Entity> projectiles = Method.EntityCollisionPlaceList(this, Position, typeof(Projectile));

			foreach (Projectile p in projectiles)
			{
				p.Destroy();
			}

            if (projectiles.Count > 0)
            {
				this.takeDamage(50);
			}
		}
	}
}
    

