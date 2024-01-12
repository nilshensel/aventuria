
using Raylib_cs;
using System.Numerics;

using static Aventuria.Defaults;

namespace Aventuria.TextureManagement
{
	internal static class TextureManager {
		
		private static Dictionary<string, ManagedTexture> managedTextures = new Dictionary<string, ManagedTexture>();

		//getter - can't have an indexer in a static class
		public static ManagedTexture? Get(string key) {
			if(managedTextures.ContainsKey(key)) return managedTextures[key];
			return null;
		}

		#region loading/unloading methods

			/// <summary>
			/// loads a texture as a ManagedTexture.
			/// </summary>
			/// <param name="key"> the key used to get the texture later </param>
			/// <param name="fileName"> the path of the file to load </param>
			/// <param name="frameCount"> how many frames the file will be cut into </param>
			public static ManagedTexture LoadMTexture(string key, string fileName, Vector2 origin = default, int frameCount = 1) {
				string filePath = DirectoryString + fileName;

				//throw an exception if the file doesn't exist
				try { if(!File.Exists(filePath)) throw new FileNotFoundException(); }
				catch(FileNotFoundException) {
					Console.WriteLine($"TextureManager: could not load '{fileName}'");
					throw;
				}

				//check if key already exists
				if(Get(key) != null) {
					Console.WriteLine($"TextureManager: '{key}' already has a texture assigned to it!");
					return managedTextures[key];
				}

				//load teture and return managed texture
				managedTextures[key] = new ManagedTexture(Raylib.LoadTexture(filePath), origin, frameCount);
				return managedTextures[key];
			}

			/// <summary>
			/// unloads a managed texture
			/// </summary>
			/// <param name="key"> the key of the texture </param>
			public static void UnloadMTexture(string key) {
				ManagedTexture data = managedTextures[key];

				if(Raylib.IsTextureReady(data.Texture)) Raylib.UnloadTexture(data.Texture);
				managedTextures.Remove(key);
			}

			/// <summary>
			/// unloads all managed textures
			/// </summary>
			public static void Flush() {
				for(var i = managedTextures.Count-1; i>=0; i--) 
				{
					KeyValuePair<string, ManagedTexture> keyVal = managedTextures.ElementAt(i);
					UnloadMTexture(keyVal.Key);
				}
			}
		#endregion

		#region draw methods

			/// <summary>
			/// draws a managed texture
			/// </summary>
			/// <param name="texture"> the managed texture to draw </param>
			/// <param name="frame"> the frame to draw </param>
			/// <param name="X"> the X position at which the texture will be drawn </param>
			/// <param name="Y"> the Y position at which the texture will be drawn </param>
			public static void DrawMTexture(ManagedTexture texture, int frame, int X, int Y) {
				Rectangle sourceRec = new Rectangle(texture.Width * frame, 0, texture.Width, texture.Height);
				Vector2 position = new Vector2(X - texture.Origin.X, Y - texture.Origin.Y);

				Raylib.DrawTextureRec(texture.Texture, sourceRec, position, Color.WHITE);
			}

			/// <summary>
			/// draws a managed texture
			/// </summary>
			/// <param name="texture"> the managed texture to draw </param>
			/// <param name="frame"> the frame to draw </param>
			/// <param name="X"> the X position at which the texture will be drawn </param>
			/// <param name="Y"> the Y position at which the texture will be drawn </param>
			/// <param name="xScale"> the horizontal scale at which the texture will be drawn </param>
			/// <param name="yScale"> the vertical scale at which the texture will be drawn </param>
			/// <param name="rotation"> the rotation at which the texture will be drawn </param>
			/// <param name="blendColor"> the blend color </param>
			public static void DrawMTextureExt(ManagedTexture texture, int frame, int X, int Y, float xScale, float yScale, float rotation, Color blendColor) {
				Rectangle sourceRec = new Rectangle(texture.Width * frame, 0, texture.Width * Math.Clamp(xScale, -1, 1), texture.Height * Math.Clamp(yScale, -1, 1));
				Rectangle destRec = new Rectangle(X, Y, texture.Width * Math.Abs(xScale), texture.Height * Math.Abs(yScale));

				Vector2 origin = new Vector2(
					Math.Sign(xScale) == 1 ? texture.Origin.X : texture.Width - texture.Origin.X,
					Math.Sign(yScale) == 1 ? texture.Origin.Y : texture.Height - texture.Origin.Y
				);

				Raylib.DrawTexturePro(texture.Texture, sourceRec, destRec, origin, -rotation, blendColor);
			}


			public static void DrawMTexturePart(ManagedTexture texture, int frame, int X, int Y, int originX, int originY, int width, int height) {
				
				width = Math.Clamp(width, 0, texture.Width - originX);
				height = Math.Clamp(height, 0, texture.Height - originY);

				Rectangle sourceRec = new Rectangle(
					(texture.Width * frame) + originX,
					originY,
					width,
					height
				);
				Rectangle destRec = new Rectangle(
					X,
					Y,
					width,
					height
				);
			
				Raylib.DrawTexturePro(texture.Texture, sourceRec, destRec, new Vector2(0,0), 0, Color.WHITE);	
			}
		#endregion
	}
}
