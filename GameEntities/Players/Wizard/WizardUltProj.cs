using Aventuria.Engine.SoundManagement;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Players
{
    internal class WizardUltProj : Projectile
    {
        double nr;

        public WizardUltProj(double nr, float X, float Y, double Direction, double Speed, int projDmg) : base(X, Y, Direction, Speed, projDmg)
        {
            this.nr = nr;
            lifeTimer = 60;

			Texture = TextureManager.LoadMTexture("projectile_purple", @"Objects\projectiles\projectile_purple.png", new Vector2(8, 8), 1);
			//SoundManager soundManager = new SoundManager("/Sounds/Player_Projectile.wav");
			//soundManager.PlaySound(0.1f);
		}

		public override void OnLogic()
        {
            Direction += nr;

            base.OnLogic();
        }
    }
}
