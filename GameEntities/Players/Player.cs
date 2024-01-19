using Aventuria.Collision;
using Aventuria.Engine.Methods;
using Aventuria.Engine.SaveSystem;
using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameLevels;
using Aventuria.GameLevels.Layout.Interface;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Players
{
    internal class Player : Entity
    {
        public int currentHP;
        public int maxHP;
        public int healAmount;
        public int attackDmg;
        public int dashDuration;
        public double movementSpeed;
        public double dashSpeed;
        public double projSpeed;
        public int dashCooldown;
        public int shotCooldown;
        public int maxAmmo;
        public int currentAmmo;
        public int ultCD;

        public bool hasKey = false;
        public bool ultimateUp = true;
        public bool dashing = false;
        public bool healUp = false;
        public int dashDurationCounter = 0;
        public int remainingShotCooldown = 0;
        public int remainingDashCooldown = 0;
        public int remainingUltCooldown = 0;
        public int rechargingCounter = 0;
		
		public Weapon? wep;

        public bool recharging = false;

		public int hurtFrames = 0;
		public int maxHurtFrames = 15;

        public Inventory inventory;
		
		protected ManagedTexture idleTexture = TextureManager.LoadMTexture("defaultPlayerIdle", @"Objects\wizard_idle.png", new Vector2(10, 6), 2);
		protected ManagedTexture movingTexture = TextureManager.LoadMTexture("defaultPlayerMove", @"Objects\wizard_move.png", new Vector2(10, 6), 2);
		protected ManagedTexture hurtTexture = TextureManager.LoadMTexture("defaultPlayerHurt", @"Objects\wizard_hurt.png", new Vector2(10, 6), 2);

		private ManagedTexture darknessTexture = TextureManager.LoadMTexture("playerDarkness", @"Objects\UI\darkness_new.png", new Vector2(400, 400), 1);

        public Player(float X = 100, float Y = 100, int width = 8, int height = 12, 
                  double movementSpeed = 2.5, int dashSpeed = 10, int dashDuration = 15, double projSpeed = 5,
                  int shotCooldown = 10, int dashCooldown = 120, int currentHP = 150, int maxHP = 200, int healAmount = 50,
                  int currentAmmo = 30, int maxAmmo = 60, int attackDmg = 50, int ultCD = 300)
        {

            Depth--;
            Hitbox.Set(width, height, new Vector2(4, 2));
            IsPersistent = true;
            View.followEntity = this;

			TextureSpeed = 0.15f;

            this.X = X;
            this.Y = Y;
            this.movementSpeed = movementSpeed;
            this.dashSpeed = dashSpeed;
            this.dashDuration = dashDuration;
            this.dashCooldown = dashCooldown;
            this.currentHP = currentHP;
            this.maxHP = maxHP;
            this.dashSpeed = dashSpeed;
            this.attackDmg = attackDmg;
            this.ultCD = ultCD;
            this.healAmount = maxHP / 4;

            this.projSpeed = projSpeed;
            this.shotCooldown = shotCooldown;
            this.currentAmmo = currentAmmo;
            this.maxAmmo = maxAmmo;

			darknessTexture.Origin.X = darknessTexture.Width / 2;
			darknessTexture.Origin.Y = darknessTexture.Height / 2;
        }

		public void PlacePlayer(float X, float Y)
		{
			this.X = X;
			this.Y = Y;
		}

		public virtual void takeDamage(int amount)
        {
			if(hurtFrames > 0) return;
			TextureFrame = 0;
			hurtFrames = maxHurtFrames;
            SoundManager soundManager = new SoundManager("/Sounds/Player_Damage.wav");
            soundManager.PlaySound(0.05f);
            View.SetScreenshake(4, 20);

            currentHP -= amount;
            if (currentHP <= 0)
            {
                EntitySpawner.Inventory.clearInventory();
                Destroy();
                SaveLoadSystem.DeleteSaveFile();
                Level.Load(new DeathScreen());
            }
        }

		public virtual void Dash()
		{
			if (Speed > 0 && dashDurationCounter == 0) // Dash into current direction. Only while already moving and dash not on CD.
			{
				SoundManager soundManager = new SoundManager("/Sounds/dash.wav");
				soundManager.PlaySound(0.1f);

				remainingDashCooldown = dashCooldown;
				dashing = true;
			}
		}

        public virtual void Heal()
        {
            if (currentHP < maxHP)
            {
                SoundManager soundManager = new SoundManager("/Sounds/heal.wav");
                soundManager.PlaySound(0.1f);
                currentHP = Math.Clamp(currentHP + healAmount, 0, maxHP);
                healUp = false;
            }
        }

		public override void EndLogic() {

			if(Texture == null) Depth = -(int)Y;
			else Depth = -(int)(Y + Texture.Height - Texture.Origin.Y);

			//display hurt animation
			if(hurtFrames > 0) {
				Texture = hurtTexture;
				hurtFrames--;
			}

			//display moving or idle animation
			else {
				Texture = (Speed > 0) ? movingTexture : idleTexture;
			}
		}

		public override void OnDestroy()
        {
			if(wep != null) wep.Parent = null;
            base.OnDestroy();
        }

		public override void BeginGUI() {
			double darknessX = Raylib.GetScreenWidth() / View.Camera.Zoom * 0.5;
			double darknessY = Raylib.GetScreenHeight() / View.Camera.Zoom * 0.5;

			TextureManager.DrawMTexture(darknessTexture, 0, (int)darknessX, (int)darknessY);
		}
        
        protected void Cheats()
        {
            currentHP = int.MaxValue;
            currentAmmo = int.MaxValue;
        }
    }
}
