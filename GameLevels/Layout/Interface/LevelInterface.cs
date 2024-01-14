using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class LevelInterface
    {
        public LevelInterface()
        {
            new Bar_Horizontal("Health", 24, 24);
            new Bar_Horizontal("Ammo", 24, 48);
            new Dash_Bar(24, 26);
            new Ult_Orb(40, 24);
        }
    }
}
