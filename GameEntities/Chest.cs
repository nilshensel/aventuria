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
        TextureManager.LoadMTexture("chestOpen", @"Objects\chest_open.png", new Vector2(0, 0), 1);
        TextureManager.LoadMTexture("chestClosed", @"Objects\chest_closed.png", new Vector2(0, 0), 1);
        isOpen = false; // Initialize as closed
        itemSpawned = false;
    }

    public override void OnLogic()
    {
        if (isOpen)
        {
            Texture = TextureManager.Get("chestOpen");
        }
        else
        {
            Texture = TextureManager.Get("chestClosed");

        }
        if (!isOpen && EntitySpawner.player != null)
        {
            float interactionRange = 30.0f;
            float distance = Vector2.Distance(this.Position, EntitySpawner.player.Position);

            if (distance <= interactionRange)
            {
                isOpen = true; // Change the state to open when player is in range

            }
        }
        if(isOpen && !itemSpawned)
        {
            new Items(this.X, this.Y, true);
            itemSpawned = true;
        }
    }


}
