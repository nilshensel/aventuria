namespace Aventuria.GameLevels.Layout.Interface
{
    internal class LevelInterface
    {
        public LevelInterface()
        {
            new Bar("Health", 24, 24);
            new Bar("Ammo", 48, 24);
            new Orb(72, 24);
        }
    }
}
