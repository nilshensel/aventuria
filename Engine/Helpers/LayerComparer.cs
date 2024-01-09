using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.Engine.Helpers
{
	internal class LayerComparer : IComparer<int> {
		public int Compare(int x, int y) {
			return -x.CompareTo(y);
		}
	}
}
