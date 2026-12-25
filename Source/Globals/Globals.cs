#pragma warning disable CA2211

using Microsoft.Xna.Framework.Graphics;

namespace Pong;

public class Globals
{
    public static SpriteBatch spriteBatch;
    public readonly static int scrWidth = 640;
    public readonly static int scrHeight = 480;

    public static bool gameEnd = false; 
}
