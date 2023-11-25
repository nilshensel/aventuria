using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;

namespace Aventuria.Enemies
{
    internal class SkeletonWizardProjectile : Entity
    {
        public SkeletonWizardProjectile(float x, float y)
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
