using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;

namespace Aventuria.Enemies
{
    internal class ScryingEyeProjectile : Entity
    {
        public ScryingEyeProjectile(float x, float y)
        {
            this.X = x;
            this.Y = y;
        }

        public override void OnLogic()
        {
            //...
            Destroy();
        }

    }
}
