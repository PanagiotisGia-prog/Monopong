using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input;

namespace Pong;

public class Line
{
    private Texture2D _lineTexture;
    private Color _lineColor;

    public Line(Color color)
    {
	_lineColor = color;
    }

    public void Load(ContentManager content)
    {
	_lineTexture = content.Load<Texture2D>("Line");
    }

    public void Update(GameTime gameTime){}

    public void Draw()
    {
	for(int y = 0; y < Globals.scrHeight; y += 32)
	{
	    Globals.spriteBatch.Draw(_lineTexture, new Vector2((Globals.scrWidth - _lineTexture.Width) / 2, y), _lineColor);
	}
    }
}
