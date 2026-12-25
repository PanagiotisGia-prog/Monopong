using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Audio;

namespace Pong;

public class Ball
{
    private Texture2D _ballTexture;
    private Vector2 _ballPos;
    private Color _ballColor;

    private readonly int _x;
    private readonly int _y;

    // Ball Speed
    private float _ballSpd = 300f;
    private Vector2 _ballVel;

    // Font
    private SpriteFont _score;
    private static int _lScore;
    private static int _rScore;

	// Player Scores properties
	public int Lscore { get => _lScore; }

	private SpriteFont _winner;

	// SFX Sound
	private SoundEffect _sfx;

    public Ball(Color color)
    {
		_x = (Globals.scrWidth - 16) / 2;
		_y = (Globals.scrHeight - 16) / 2;
		_ballColor = color;
    }

    public void Load(ContentManager content)
    {
		_ballTexture = content.Load<Texture2D>("Ball");
		_score = content.Load<SpriteFont>("Fonts/Score");
		_sfx = content.Load<SoundEffect>("Hit");
		_winner = content.Load<SpriteFont>("Fonts/Score");

		ServeBall(1);
    }

    public void Update(GameTime gameTime, Player player1, Player player2)
    {
		float elapsedTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

		_ballPos += _ballVel * elapsedTime;

		if ((_ballPos.Y < 0 && _ballVel.Y < 0) ||
			( _ballPos.Y > Globals.scrHeight - _ballTexture.Height && _ballVel.Y > 0))
		{
			_ballVel.Y = -_ballVel.Y;
			_sfx.Play(0.5f, -0.5f, 0f);
		}

		if (_ballVel.X < 0 && GetBounds(_ballPos, _ballTexture).Intersects(GetBounds(player1.PlayerPos, player1.PlayerTexture)))
		{
			HitBall(player1.PlayerPos, player1.PlayerTexture);
		}
		else if (_ballVel.X > 0 && GetBounds(_ballPos, _ballTexture).Intersects(GetBounds(player2.PlayerPos, player2.PlayerTexture)))
		{
			HitBall(player2.PlayerPos, player2.PlayerTexture);
		}
		
		if(_ballPos.X < -_ballTexture.Width)
		{
			_rScore++;
			Globals.gameEnd = DoesGameEnds();
			ServeBall(-1);
		}
		else if(_ballPos.X > Globals.scrWidth)
		{
			_lScore++;
			Globals.gameEnd = DoesGameEnds();
			ServeBall(1);

		}
    }

    public void Draw()
    {
		// Drawing the score in the top-middle screen
		if (!Globals.gameEnd)
		{
			string scoreDisplay = $"{_lScore}    {_rScore}";
			Vector2 scoreSize = _score.MeasureString(scoreDisplay);
			Vector2 scorePos = new((Globals.scrWidth - scoreSize.X) / 2f, 20f);
			Globals.spriteBatch.DrawString(_score, scoreDisplay, scorePos, Color.White);
		
			Globals.spriteBatch.Draw(_ballTexture, _ballPos, _ballColor);
		}
		else
		{
			if (_lScore == 5)
			{
				string displayWinner = "P1 Wins";
				Vector2 winnerSize = _winner.MeasureString(displayWinner);
				Vector2 winnerPos = new((Globals.scrWidth - winnerSize.X) / 2f, 20f);
				Globals.spriteBatch.DrawString(_winner, displayWinner, winnerPos, Color.Blue);
			}
			else
			{
				string displayWinner = "P2 Wins";
				Vector2 winnerSize = _winner.MeasureString(displayWinner);
				Vector2 winnerPos = new((Globals.scrWidth - winnerSize.X) / 2f, 20f);
				Globals.spriteBatch.DrawString(_winner, displayWinner, winnerPos, Color.Red);				
			}
		}
	}

	private void ServeBall(int direction)
    {
		_ballPos = new Vector2(_x, _y);
		float verticalSpd = (Random.Shared.NextSingle() - 0.5f) * _ballSpd;
		_ballVel = new Vector2(direction * _ballSpd, verticalSpd);

		_sfx.Play(1f, -1f, 0f);
    }

    private static Rectangle GetBounds(Vector2 position, Texture2D texture)
    {
		return new Rectangle((int)position.X,(int)position.Y, texture.Width, texture.Height);
    }

    public void HitBall(Vector2 playerPos, Texture2D playerText)
    {
		// Send the ball back 5% faster
		_ballVel.X = -_ballVel.X * 1.05f;
		
		// Change the angle
		float ballCenter = _ballPos.Y + _ballTexture.Height / 2f;
		float playerCenter = playerPos.Y + playerText.Height / 2f;
		_ballVel.Y = (ballCenter - playerCenter) * 6f;
    
		_sfx.Play();
	}

	private bool DoesGameEnds()
	{
		if (_lScore == 5 || _rScore == 5)
		{
			return true;
		}
		else
		{
			return false;
		}
	}

	public void ResetScore()
	{
		if (_lScore > 0)
			_lScore = 0;
		
		if (_rScore > 0)
			_rScore = 0;
	}
}
