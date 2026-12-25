using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input;

namespace Pong;

public enum Scenes
{
    Main_Menu,
    Play,
    Game_Over,
}

public class SceneManager
{
    private SpriteFont _menuFont;
    private SpriteFont _endGameFont;

    private Scenes _current;

    private Player _player1;
    private Player _player2;
    private Line _line;
    private Ball _ball;

    private readonly  int _player2xPos = Globals.scrWidth - 20 - 16;
    private readonly  int _playerY = (Globals.scrHeight - 64) / 2;

    public SceneManager()
    {
        _current = Scenes.Main_Menu;
    }

    public void SceneInit()
    {
        _player1 = new(20, _playerY, Color.RoyalBlue);
        _player2 = new(_player2xPos, _playerY, Color.Crimson);
        _ball = new(Color.White);
        _line = new(Color.White);
    }

    public void LoadScene(ContentManager content)
    {
        if (_current == Scenes.Main_Menu)
        {
            _menuFont = content.Load<SpriteFont>("Fonts/Score");
        }
        
        if (_current == Scenes.Play)
        {
            _player1.Load(content);
            _player2.Load(content);
            _line.Load(content);
            _ball.Load(content);
        }
        
        if (_current == Scenes.Game_Over)
        {
            _endGameFont = content.Load<SpriteFont>("Fonts/Score");
        }
    }

    public void UpdateScene(GameTime gameTime, ContentManager content)
    {
        KeyboardState keyboard = Keyboard.GetState();
        
        if (_current == Scenes.Main_Menu)
        {
            if (keyboard.IsKeyDown(Keys.Enter))
                _current = Scenes.Play;

            _ball.ResetScore();

            LoadScene(content);
        }

        if (_current == Scenes.Play)
        {
	        _player1.Update(gameTime, Keys.W, Keys.S);
	        _player2.Update(gameTime, Keys.Up, Keys.Down);
	        _ball.Update(gameTime, _player1, _player2);            
        
            if (Globals.gameEnd)
            {
                _current = Scenes.Game_Over;
                LoadScene(content);
            }
        }

        if (_current == Scenes.Game_Over)
        {
            if (keyboard.IsKeyDown(Keys.Space))
            {
                _current = Scenes.Main_Menu;
                Globals.gameEnd = false;
                LoadScene(content);
            }
        }
    }

    public void DrawScene()
    {
        if (_current == Scenes.Main_Menu)
        {
            string title = "MONOPONG";
            Vector2 titleSize = _menuFont.MeasureString(title);
            Vector2 titlePos = new((Globals.scrWidth - titleSize.X) / 2f , 20f);
            Globals.spriteBatch.DrawString(_menuFont, title, titlePos, Color.Goldenrod);

            string startButton = "Press Enter to start";
            Vector2 startButtonSize = _menuFont.MeasureString(startButton);
            Vector2 startButtonPos = new((Globals.scrWidth - startButtonSize.X) / 2f, Globals.scrHeight - 100 - titlePos.Y);
            Globals.spriteBatch.DrawString(_menuFont, startButton, startButtonPos, Color.White);
        }
        else if (_current == Scenes.Play)
        {
            _player1.Draw();
            _player2.Draw();
            _line.Draw();
	        _ball.Draw();          
        }
        else
        {
            string gameOver = "Game Over";
            Vector2 gameOverSize = _endGameFont.MeasureString(gameOver);
            Vector2 gameOverPos = new((Globals.scrWidth - gameOverSize.X) / 2f, 20f);
            Globals.spriteBatch.DrawString(_endGameFont, gameOver, gameOverPos, Color.DarkOrange);

            string menuButton = "Press Space to return\n        to Main Menu";
            Vector2 menuButtonSize = _endGameFont.MeasureString(menuButton);
            Vector2 menuButtonPos = new((Globals.scrWidth - menuButtonSize.X) / 2f, Globals.scrHeight - 100 - gameOverSize.Y);
            Globals.spriteBatch.DrawString(_endGameFont, menuButton, menuButtonPos, Color.White);
        
            if (_ball.Lscore == 5)
            {
                string win = "PLAYER 1 WINS!";
                Vector2 winSize = _endGameFont.MeasureString(win);
                Vector2 winPos = new((Globals.scrWidth - winSize.X) / 2f, (Globals.scrHeight - winSize.Y) / 2f);
                Globals.spriteBatch.DrawString(_endGameFont, win, winPos, Color.RoyalBlue);
            }
            else
            {
                string win = "PLAYER 2 WINS!";
                Vector2 winSize = _endGameFont.MeasureString(win);
                Vector2 winPos = new((Globals.scrWidth - winSize.X) / 2f, (Globals.scrHeight - winSize.Y) / 2f);
                Globals.spriteBatch.DrawString(_endGameFont, win, winPos, Color.Crimson);                
            }
        
        }
    }
}