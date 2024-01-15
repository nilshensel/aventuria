using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class LevelInterface
    {
        public Inventory inventory;

		private int interfaceDepth = -9999;

        public LevelInterface(Items.Items item = null)
        {
            EntitySpawner.Inventory = new Inventory(24, 24, item);
			EntitySpawner.Inventory.Depth = interfaceDepth;

            new Bar_Horizontal("Health", 24, 24).Depth = interfaceDepth;
            new Bar_Horizontal("Ammo", 24, 48).Depth = interfaceDepth;
            new Dash_Bar(24, 58).Depth = interfaceDepth;
            new Ult_Orb(40, 56).Depth = interfaceDepth;
        }
    }
}
