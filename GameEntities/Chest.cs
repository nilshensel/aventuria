using Aventuria;
using Aventuria.Engine.Methods;
using Aventuria.Items;
using Raylib_cs;
using System.Numerics;

internal class Chest : Entity
{
    private Tiles chestClosed;
    private Tiles chestOpen;
    private Vector2 origin;
    private Rectangle destRec;
    private bool isOpen; // Add a variable to track chest state
    private bool itemSpawned;

    public Chest(float X, float Y, int width = 16, int height = 16)
    {
        Hitbox.Set(width, height);
        this.X = X;
        this.Y = Y;
        chestClosed = new Tiles(@"\Objects\chest_closed.png");
        chestOpen = new Tiles(@"\Objects\chest_open.png");
        destRec = new Rectangle(X, Y, chestClosed.FrameWidth * 2, chestClosed.FrameHeight * 2);
        isOpen = false; // Initialize as closed
        itemSpawned = false;
    }

    public override void OnDraw()
    {
        if (isOpen)
        {
            Raylib.DrawTexturePro(chestOpen.tile, chestOpen.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
        }
        else
        {
            Raylib.DrawTexturePro(chestClosed.tile, chestClosed.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
        }
    }

    public override void OnLogic()
    {
        if (!isOpen && EntitySpawner.player != null && EntitySpawner.player.Position != null)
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
