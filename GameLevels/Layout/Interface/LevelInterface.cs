using Aventuria.Engine.Methods;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class LevelInterface
    {
        public LevelInterface(Items.Items item = null)
        {
            EntitySpawner.Inventory = new Inventory(24, 24, item);
            new PauseButton(24, 24);
            new BarHorizontal("Health", 24, 24);
            new BarHorizontal("Ammo", 24, 48);
            new DashBar(24, 66);
            new UltOrb(40, 64);
        }
    }
}
