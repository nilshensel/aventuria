namespace Aventuria.GameLevels.Layout.Interface
{
    internal class LevelInterface
    {
        public LevelInterface()
        {
            new Bar_Vertical("Dash", 24, 24);
            new Bar_Horizontal("Health", 28, 48);
            new Bar_Horizontal("Ammo", 56, 48);
            new Orb(84, 48);
        }
    }
}
