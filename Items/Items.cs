using Aventuria.Engine.Methods;
using Raylib_cs;
using System;
using System.Numerics;

namespace Aventuria.Items
{
    internal class Items : Entity
    {
        private Random random;
        private bool drop;

        public Items(float x, float y, bool drop = false)
        {
            this.X = x;
            this.Y = y;
            this.drop = drop;
            random = new Random();

            if (drop)
            {
                SpawnRandomPosition();

                int itemType = random.Next(0,2);

                switch (itemType)
                {
                    case 0:
                        new HealthPack((int)X, (int)Y);
                        break;
                    case 1:
                         new PowerUpDamage((int)X, (int)Y);
                         break;
                    default:
                        break;
                }
            }

        }

        private void SpawnRandomPosition()
        {
            if (drop)
            {
                int spawnRange = 30;

                int randomX = random.Next(-spawnRange, spawnRange + 1);
                int randomY = random.Next(-spawnRange, spawnRange + 1);

                this.X += randomX;
                this.Y += randomY;
                Console.WriteLine(this.X);
                Console.WriteLine(this.Y);
            }
        }
        public override void OnLogic()
        {
            float interactionRange = 10.0f;
            float distance = Vector2.Distance(this.Position, EntitySpawner.player.Position);

            if (distance <= interactionRange)
            {
                Destroy();
                Effect();
            }
        }
        public virtual void Effect() { }
    }
}
