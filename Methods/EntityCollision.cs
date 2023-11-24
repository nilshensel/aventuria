using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;

namespace Aventuria.Methods
{
	public static partial class Collision {
		
		/// <summary>
		/// checks if an entity is colliding with another entity
		/// </summary>
		/// <param name="origin"></param>
		/// <param name="target"></param>
		/// <returns>true if they are colliding, false if not</returns>
		public static bool EntityCollision(Entity origin, Entity target) {
			if(!origin.HitboxEnabled || !target.HitboxEnabled) return false;
			return Raylib.CheckCollisionRecs(origin.Hitbox, target.Hitbox);
		}


		/// <summary>
		/// checks if the entity is colliding with any other entity
		/// </summary>
		/// <param name="entity"></param>
		/// <param name="targetType"></param>
		/// <returns> the first entity that is found, or null if there is none </returns>
		public static Entity? EntityCollision(Entity entity, Type? targetType = null) {
			if(!entity.HitboxEnabled) return null;

			foreach(Entity e in Program.entityList) {
				if(!e.HitboxEnabled) continue;
				if(targetType != null && e.GetType() != targetType) continue;

				if(Raylib.CheckCollisionRecs(entity.Hitbox, e.Hitbox)) return e;
			}

			return null;
		}


		/// <summary>
		/// checks if the entity is colliding with any other entity
		/// </summary>
		/// <param name="entity"></param>
		/// <param name="targetType"></param>
		/// <returns> a List of entities that were found </returns>
		public static List<Entity> EntityCollisionList(Entity entity, Type? targetType = null) {
			List<Entity> returnList = new List<Entity>();
			if(!entity.HitboxEnabled) return returnList;

			foreach(Entity e in Program.entityList) {
				if(!e.HitboxEnabled) continue;
				if(targetType != null && e.GetType() != targetType) continue;

				if(Raylib.CheckCollisionRecs(entity.Hitbox, e.Hitbox)) returnList.Add(e);
			}

			return returnList;
		}
	}
}
