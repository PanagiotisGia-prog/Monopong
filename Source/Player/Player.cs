using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;

namespace Pong;

public class Player
{
    private Texture2D _playerTexture;
    private Vector2 _playerPosition;
    private Color _playerColor;

    // For positioning the player
    private int _x;
    private int _y;

    // Player speed
    private readonly float _playerSpd = 300f;

    // Properties
    public Texture2D PlayerTexture { get => _playerTexture; }
    public Vector2 PlayerPos { get => _playerPosition; }
    
    public Player(int x, int y, Color color)
    {
        _x = x;
        _y = y;
        _playerColor = color;
    }
    
    public void Load(ContentManager content)
    {	
	    _playerTexture = content.Load<Texture2D>("Player");
	    _playerPosition = new Vector2(_x, _y);
    }
    
    public void Update(GameTime gameTime, Keys up, Keys down)
    {
	    KeyboardState keyboard = Keyboard.GetState();
	
	    float elapsedTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
	
	    _playerPosition.Y += MovePlayer(keyboard, up, down) * _playerSpd * elapsedTime;
	    _playerPosition.Y = MathHelper.Clamp(_playerPosition.Y, 0, Globals.scrHeight - _playerTexture.Height);
    }

    public void Draw()
    {
	    Globals.spriteBatch.Draw(_playerTexture, _playerPosition, _playerColor);
    }

    public static float MovePlayer(KeyboardState keyboard, Keys up, Keys down)
    {
        if (keyboard.IsKeyDown(up))
            return -1;
        else if (keyboard.IsKeyDown(down))
            return 1;
        
        return 0;
    }
}
