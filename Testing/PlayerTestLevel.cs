using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aventuria.Methods;

namespace Aventuria.Testing
{
  internal class PlayerTestLevel : Level
  {
    public static Player p;
    public override void OnStart()
    {
      p = new Player();
    }
  }
}
