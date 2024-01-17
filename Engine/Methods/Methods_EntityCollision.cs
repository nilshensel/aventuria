using Aventuria.Engine.Helpers;
using Raylib_cs;
using System.Drawing;
using System.Numerics;



namespace Aventuria.Methods
{
	public static partial class Method
	{
		
		/// <summary>
		/// checks if an entity is colliding with another entity
		/// </summary>
		/// <param name="entity"></param>
		/// <param name="position"></param>
		/// <param name="other"></param>
		/// <returns> bool </returns>
		public static bool EntityCollisionPlace(Entity entity, Vector2 position, Entity other) {
			if(!entity.Hitbox.Enabled || !other.Hitbox.Enabled) return false;
			return Raylib.CheckCollisionRecs(entity.Hitbox.Rect, other.Hitbox.Rect);
		}


		/// <summary>
		/// checks if an entity is colliding with any other entity at a given position
		/// </summary>
		/// <param name="entity"> the origin entity </param>
		/// <param name="position"> the position at which to check </param>
		/// <param name="otherType"> the specific type to check for </param>
		/// <returns> the first entity found or null </returns>
		public static Entity? EntityCollisionPlace(Entity entity, Vector2 position, Type? otherType) { 
			if(!entity.Hitbox.Enabled) return null;

			Vector2 prevPos = entity.Position;
			entity.Position = position;

			Entity? result =  Program.entityList.Find(
				other
				=> other != entity
				&& other.Hitbox.Enabled 
				&& otherType == null || Helpers.IsType(ref other, otherType)
				&& Raylib.CheckCollisionRecs(entity.Hitbox.Rect, other.Hitbox.Rect)
			);

			entity.Position = prevPos;

			if(entity != result)
            {
                return result;
            }
			else
			{
				return null;
			}
		}
		/// <summary>
		/// checks if an entity is colliding with any other entity at a given position
		/// </summary>
		/// <param name="entity"> the origin entity </param>
		/// <param name="x"> the x position at which to check </param>
		/// <param name="y"> the y position at which to check </param>
		/// <param name="otherType"> the specific type to check for </param>
		/// <returns> the first entity found or null </returns>
		public static Entity? EntityCollisionPlace(Entity entity, float x, float y, Type? otherType) { 
			return EntityCollisionPlace(entity, new Vector2(x,y), otherType);
		}


		/// <summary>
		/// checks if an entity is colliding with any other entity at a given position
		/// </summary>
		/// <param name="entity"> the origin entity </param>
		/// <param name="position"> the position at which to check </param>
		/// <param name="otherType"> the specific type to check for </param>
		/// <returns> a list of entites found </returns>
		public static List<Entity> EntityCollisionPlaceList(Entity entity, Vector2 position, Type? otherType) { 
			if(!entity.Hitbox.Enabled) return new List<Entity>();

			Vector2 prevPos = entity.Position;
			entity.Position = position;

			List<Entity> result = new List<Entity>(
				Program.entityList.Where(
					other
					=> other != entity 
					&& other.Hitbox.Enabled 
					&& otherType == null || Helpers.IsType(ref other, otherType)
					&& Raylib.CheckCollisionRecs(entity.Hitbox.Rect, other.Hitbox.Rect)
				)
			);
			
			entity.Position = prevPos;
			return result;
		}
		/// <summary>
		/// checks if an entity is colliding with any other entity at a given position
		/// </summary>
		/// <param name="entity"> the origin entity </param>
		/// <param name="x"> the x position at which to check </param>
		/// <param name="y"> the y position at which to check </param>
		/// <param name="otherType"> the specific type to check for </param>
		/// <returns> a list of entites found </returns>
		public static List<Entity> EntityCollisionPlaceList(Entity entity, float x, float y, Type? otherType) { 
			return EntityCollisionPlaceList(entity, new Vector2(x, y), otherType);
		}

	}
}
