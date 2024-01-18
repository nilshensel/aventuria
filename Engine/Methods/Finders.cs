using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.Methods {
	public static partial class Method {

		public static List<Entity> FindAllEntitiesOfType(Type? entityType) {
			if(entityType == null) return new List<Entity>(Program.entityList);
			return new List<Entity>(Program.entityList.FindAll(entity => entity.GetType() == entityType || entity.GetType().IsSubclassOf(entityType)));
		}

	}
}
