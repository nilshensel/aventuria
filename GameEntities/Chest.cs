using Aventuria;
using Aventuria.Engine.Methods;
using Aventuria.Items;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

internal class Chest : Entity
{

    private bool isOpen; // Add a variable to track chest state
    private bool itemSpawned;


    public Chest(float X, float Y, int width = 16, int height = 16)
    {
        this.X = X;
        this.Y = Y;
        TextureManager.LoadMTexture("chestOpen", @"Objects\chest_open_anim.png", new Vector2(0, 0), 4);
        TextureSpeed = 0f;
        Texture = TextureManager.Get("chestOpen");
        isOpen = false; // Initialize as closed
        itemSpawned = false;
    }

    public override void OnLogic()
    {
        if (isOpen && TextureFrame >= 3.9)
        {
            TextureSpeed = 0f;
            Texture = TextureManager.Get("chestOpen");
            Console.WriteLine("a");
            if (!itemSpawned)
            {
                new Items(this.X, this.Y, true);
                itemSpawned = true;
            }
        }
        if (!isOpen && EntitySpawner.player != null)
        {
            float interactionRange = 30.0f;
            float distance = Vector2.Distance(this.Position, EntitySpawner.player.Position);

            if (distance <= interactionRange)
            {
                TextureSpeed = 0.08f;
                isOpen = true; // Change the state to open when player is in range
            }
        }
    }


}
