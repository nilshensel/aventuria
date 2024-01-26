using Aventuria;
using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Items;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

internal class Chest : Entity
{

    public bool isOpen; // Add a variable to track chest state
    public bool itemSpawned;

    public Chest(float X, float Y)
    {
        this.X = 16 * X;
        this.Y = 16 * Y;
        TextureManager.LoadMTexture("chestOpen", @"Objects\props\chest_open_anim.png", new Vector2(5, 5), 4);
        TextureSpeed = 0f;
        Texture = TextureManager.Get("chestOpen");
        isOpen = false; // Initialize as closed
        itemSpawned = false;

        if (EntitySpawner.currentLevelChest != null)
        {
            EntitySpawner.currentLevelChest.Destroy();
        }
        EntitySpawner.currentLevelChest = this;
    }

    public override void OnLogic()
    {
        if (isOpen && TextureFrame >= 3.9)
        {
            TextureSpeed = 0f;
            Texture = TextureManager.Get("chestOpen");
            if (!itemSpawned)
            {
                new Items(this.X, this.Y, true);
                itemSpawned = true;
            }
        }
        if (!isOpen && EntitySpawner.player != null)
        {
            float interactionRange = 20.0f;
            float distance = Vector2.Distance(this.Position, EntitySpawner.player.Position);
            if (distance <= interactionRange && isOpen == false)
            {
                ESymbole eSymbole = new ESymbole(this.X, this.Y, this, 20f);
                if (Raylib.IsKeyDown(KeyboardKey.KEY_E))
                {
                    SoundManager soundManager = new SoundManager("/Sounds/chest_open.wav");
                    soundManager.PlaySound(0.1f);
                    TextureSpeed = 0.08f;
                    isOpen = true;
                    eSymbole.Destroy();
                }
            }

        }
    }


}
