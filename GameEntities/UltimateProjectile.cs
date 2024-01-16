using Aventuria.GameEntities.Players;
using Aventuria.Methods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities
{
    internal class UltimateProjectile : Projectile
  {
	double nr;

	public UltimateProjectile(double nr, float X, float Y, double Direction, double Speed) : base(X, Y, Direction, Speed)
	{
	  this.nr = nr;
	  this.lifeTimer = 60;
	}

	public override void OnLogic()
	{
	  this.Direction += nr;

	  base.OnLogic();
	}
  }
}
