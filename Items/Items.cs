using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Raylib_cs;
using System;
using System.Numerics;
using Aventuria.GameLevels.Layout.Interface;

namespace Aventuria.Items
{
    internal class Items : Entity
    {
        private Random random;
        private bool drop;
        protected int lifeTimer = 10;

        public Items(float x, float y, bool drop = false)
        {
            this.X = x;
            this.Y = y;
            this.drop = drop;
            random = new Random();
            if (drop) // only happens if a chest is opened
            {
                SpawnRandomPosition(); //spawning in a small radius of the chest
                int itemType = random.Next(0,3);
                switch (itemType)
                {
                    case 1:
                         new PowerUpDamage(X, Y);
                         break;
                    case 2:
                        new PowerUpHealth(X, Y);
                        break;
                    case 0:
                        new PowerUpSpeed(X, Y);
                        break;
                    default:
                        break;
                }
            }
        }

        private void SpawnRandomPosition() 
        {
            int spawnRange = 15;
            int randomX = random.Next(-spawnRange, spawnRange + 1);
            int randomY = random.Next(-spawnRange, spawnRange + 1);
            this.X += randomX;
            this.Y += randomY;
            
        }
        public override void OnLogic()
        {
            float interactionRange = 15.0f;
            float distance = Vector2.Distance(this.Position, EntitySpawner.player.Position);
            if (distance <= interactionRange)
            {
                if (lifeTimer > 0)
                {
                    lifeTimer--; // takes a bit of time to pick up item
                }
                else
                {
                    EntitySpawner.Inventory.addItem(this);
                }
            }
        }
        public virtual void Effect() { }
    }
}
