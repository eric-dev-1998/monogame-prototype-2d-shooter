using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace ArenaShooter
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private Texture2D _playerTexture;
        private Texture2D _playerBulletTexture;
        private Texture2D _enemyTexture;

        private Texture2D _pixel;
        private SpriteFont _font;

        private SoundEffect _shootSound;
        private SoundEffect _playerHitSound;
        private SoundEffect _enemyHitSound;

        private Player _player;
        private List<Enemy> _enemies = new();
        private List<Bullet> _bullets = new();

        private float _enemySpawnTimer = 0f;
        private int _score = 0;
        private bool _gameOver = false;

        private const int ScreenWidth = 1280;
        private const int ScreenHeight = 720;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            _graphics.PreferredBackBufferWidth = ScreenWidth;
            _graphics.PreferredBackBufferHeight = ScreenHeight;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            StartGame();
            base.Initialize();
        }

        private void StartGame()
        {
            _player = new Player(new Vector2(ScreenWidth / 2, ScreenHeight / 2));
            _enemies.Clear();
            _bullets.Clear();
            _enemySpawnTimer = 0f;
            _score = 0;
            _gameOver = false;
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            _font = Content.Load<SpriteFont>("DefaultFont");

            _playerTexture = Content.Load<Texture2D>("Player");
            _playerBulletTexture = Content.Load<Texture2D>("Player_Bullet");
            _enemyTexture = Content.Load<Texture2D>("Enemy");

            _shootSound = Content.Load<SoundEffect>("Shoot");
            _enemyHitSound = Content.Load<SoundEffect>("EnemyHit");
            _playerHitSound = Content.Load<SoundEffect>("PlayerHit");
        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState keyboard = Keyboard.GetState();
            MouseState mouse = Mouse.GetState();

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (_gameOver)
            { 
                if(keyboard.IsKeyDown(Keys.R))
                    StartGame();

                base.Update(gameTime);
                return;
            }

            _player.Update(dt, keyboard, mouse);

            if (_player.WantsToShoot)
            {
                Vector2 bulletSpawn = _player.Center + _player.AimDirection * 24f;
                _bullets.Add(new Bullet(_player.Center, _player.AimDirection));

                float pitch = (float)(Random.Shared.NextDouble() * 0.2 - 0.1);
                _shootSound.Play(0.4f, pitch, 0f);
            }

            _enemySpawnTimer -= dt;
            if (_enemySpawnTimer <= 0)
            {
                SpawnEnemy();
                _enemySpawnTimer = 1f;
            }

            for (int i = 0; i < _bullets.Count; i++)
            {
                _bullets[i].Update(dt);
                if (!_bullets[i].IsAlive)
                    _bullets.RemoveAt(i);
            }

            for (int i = 0; i < _enemies.Count; i++)
            {
                _enemies[i].Update(dt, _player.Position);

                if (_enemies[i].Bounds.Intersects(_player.Bounds))
                {
                    _player.Health -= 1;
                    _enemies.RemoveAt(i);

                    _playerHitSound.Play();

                    if (_player.Health <= 0)
                    {
                        _gameOver = true;
                        break;
                    }
                }
            }


            for (int i = 0; i < _bullets.Count; i++)
            {
                for (int j = 0; j < _enemies.Count; j++)
                {
                    if (_bullets[i].Bounds.Intersects(_enemies[j].Bounds))
                    {
                        _bullets[i].IsAlive = false;
                        _enemies[j].Health -= 1;

                        _enemyHitSound.Play();

                        if (_enemies[j].Health <= 0)
                        {
                            _enemies.RemoveAt(j);
                            _score += 10;
                        }
                    }
                }
            }

            base.Update(gameTime);
        }

        public void SpawnEnemy()
        {
            Vector2 spawnPos = Vector2.Zero;

            int side = Random.Shared.Next(4);
            switch (side)
            {
                case 0: spawnPos = new Vector2(0, Random.Shared.Next(ScreenHeight)); break;
                case 2: spawnPos = new Vector2(ScreenWidth, Random.Shared.Next(ScreenHeight)); break;
                case 3: spawnPos = new Vector2(Random.Shared.Next(ScreenWidth), 0); break;
                case 4: spawnPos = new Vector2(Random.Shared.Next(ScreenWidth), ScreenHeight); break;
            }

            _enemies.Add(new Enemy(spawnPos));
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(20, 20, 30));

            _spriteBatch.Begin();
            _player.Draw(_spriteBatch, _playerTexture);

            foreach (Bullet b in _bullets)
                b.Draw(_spriteBatch, _playerBulletTexture);

            foreach (Enemy e in _enemies)
                e.Draw(_spriteBatch, _enemyTexture);

            _spriteBatch.DrawString(_font, $"Health: {_player.Health}", new Vector2(20, 20), Color.White);
            _spriteBatch.DrawString(_font, $"Score: {_score}", new Vector2(20, 60), Color.White);

            if (_gameOver)
            {
                _spriteBatch.DrawString(_font, "GAME OVER", new Vector2(540, 300), Color.Red);
                _spriteBatch.DrawString(_font, "Press R to Restart", new Vector2(516, 350), Color.White);
            }
            
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
