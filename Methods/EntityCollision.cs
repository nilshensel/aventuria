using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

using Raylib_cs;

namespace Aventuria.Methods
{
	public static partial class Collision {
		
		/// <summary>
		/// checks if an entity is colliding with another entity
		/// </summary>
		/// <param name="entity"></param>
		/// <param name="otherEntity"></param>
		/// <returns>true if they are colliding, false if not</returns>
		public static bool EntityCollision(Entity entity, Entity otherEntity) {
			if(!entity.HitboxEnabled || !otherEntity.HitboxEnabled) return false;
			return Raylib.CheckCollisionRecs(entity.Hitbox, otherEntity.Hitbox);
		}


		/// <summary>
		/// checks if the entity is colliding with any other entity
		/// </summary>
		/// <param name="entity"></param>
		/// <param name="otherType"></param>
		/// <returns> the first entity that is found, or null if there is none </returns>
		public static Entity? EntityCollision(Entity entity, Type? otherType = null) {
			if(!entity.HitboxEnabled) return null;

			foreach(Entity e in Program.entityList) {
				if(!e.HitboxEnabled) continue;
				if(otherType != null && e.GetType() != otherType) continue;

				if(Raylib.CheckCollisionRecs(entity.Hitbox, e.Hitbox)) return e;
			}

			return null;
		}

		/// <summary>
		/// checks if the entity is colliding with any other entity
		/// </summary>
		/// <param name="entity"></param>
		/// <param name="otherType"></param>
		/// <returns> a List of entities that were found </returns>
		public static List<Entity> EntityCollisionList(Entity entity, Type? otherType = null) {
			List<Entity> returnList = new List<Entity>();
			if(!entity.HitboxEnabled) return returnList;

			foreach(Entity e in Program.entityList) {
				if(!e.HitboxEnabled) continue;
				if(otherType != null && e.GetType() != otherType) continue;

				if(Raylib.CheckCollisionRecs(entity.Hitbox, e.Hitbox)) returnList.Add(e);
			}

			return returnList;
		}
	}
}
