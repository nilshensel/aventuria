
namespace Aventuria
{
    internal class Projectile : Entity
  {
    int lifeTimer = 600;
    public Projectile(float X, float Y, double Direction, double Speed)
    {
	  Hitbox = new EntityHitbox(6,6);

      // todo: fix x, y
      this.X = X;
      this.Y = Y;
      this.Direction = Direction;
      this.Speed = Speed;
    }

    public override void OnLogic()
    {
      if (lifeTimer > 0) lifeTimer--;
      else Destroy();
    }
  }
}
