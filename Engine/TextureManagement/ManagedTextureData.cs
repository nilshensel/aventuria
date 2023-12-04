using Raylib_cs;

namespace Aventuria.TextureManagement
{
	public class ManagedTexture
	{
		public Texture2D Texture { get; }
		public int FrameCount { get; }	//how many frames the texture has

		public int Width { get => Texture.Width / FrameCount; }	//the width of a frame
		public int Height { get => Texture.Height; } //the height of a frame

		public int TotalWidth { get => Texture.Width; }	//the width of the whole image strip

		//constructor
		public ManagedTexture(Texture2D tex, int frameCount = 1) 
		{
			Texture = tex;
			FrameCount = frameCount;
		}
	}
}
