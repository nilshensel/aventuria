
using Raylib_cs;

namespace Aventuria.Methods
{
	/*
    public static partial class Collision {
		
		/// <summary>
		/// checks if an entity is colliding with another entity
		/// </summary>
		/// <param name="entity"></param>
		/// <param name="otherEntity"></param>
		/// <returns>true if they are colliding, false if not</returns>
		public static bool EntityCollision(Entity entity, Entity otherEntity) {
			if(!entity.Hitbox.Enabled || !otherEntity.Hitbox.Enabled) return false;
			return Raylib.CheckCollisionRecs(entity.Hitbox.Rect, otherEntity.Hitbox.Rect);
		}


		/// <summary>
		/// checks if the entity is colliding with any other entity
		/// </summary>
		/// <param name="entity"></param>
		/// <param name="otherType"></param>
		/// <returns> the first entity that is found, or null if there is none </returns>
		public static Entity? EntityCollision(Entity entity, Type? otherType = null) {
			if(!entity.Hitbox.Enabled) return null;

			foreach(Entity e in Program.entityList) {
				if(!e.Hitbox.Enabled) continue;
				if(otherType != null && e.GetType() != otherType) continue;

				if(Raylib.CheckCollisionRecs(entity.Hitbox.Rect, e.Hitbox.Rect)) return e;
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
			if(!entity.Hitbox.Enabled) return returnList;

			foreach(Entity e in Program.entityList) {
				if(!e.Hitbox.Enabled) continue;
				if(otherType != null && e.GetType() != otherType) continue;

				if(Raylib.CheckCollisionRecs(entity.Hitbox.Rect, e.Hitbox.Rect)) returnList.Add(e);
			}

			return returnList;
		}
	}
	*/
}
