using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.GameLevels.Layout.Buttons_and_Backgrounds;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class LevelInterface
    {
        public Inventory inventory;
        public LevelInterface(Items.Items item = null)
        {
            EntitySpawner.Inventory = new Inventory(24, 24, item);
            new PauseButton(24, 24);
            new Bar_Horizontal("Health", 24, 24);
            new Bar_Horizontal("Ammo", 24, 48);
            new Dash_Bar(24, 66);
            new Ult_Orb(40, 64);
        }
    }
}
