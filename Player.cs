using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArenaShooter
{
    public class Player
    {
        public Vector2 Position;
        public Vector2 AimDirection { get; private set; } = Vector2.UnitX;
        public Vector2 Center => Position + new Vector2(Size / 2f, Size / 2f);
        public float Rotation = 0f;
        public int Health = 5;
        public bool WantsToShoot { get; private set; } = false;

        private float _speed = 250f;
        private float _shootCooldown = 0f;
        private float _shootInterval = 0.2f;

        public const int Size = 48;

        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Size, Size);

        public Player(Vector2 position)
        {
            Position = position;
        }

        public void Update(float dt, KeyboardState keyboard, MouseState mouse)
        {
            WantsToShoot = false;

            Vector2 move = Vector2.Zero;

            if (keyboard.IsKeyDown(Keys.W)) move.Y -= 1;
            if (keyboard.IsKeyDown(Keys.S)) move.Y += 1;
            if (keyboard.IsKeyDown(Keys.D)) move.X += 1;
            if (keyboard.IsKeyDown(Keys.A)) move.X -= 1;

            if(move != Vector2.Zero)
                move.Normalize();

            Position += move * _speed * dt;

            Position.X = MathHelper.Clamp(Position.X, 0, 1280 - Size);
            Position.Y = MathHelper.Clamp(Position.Y, 0, 720 - Size);

            _shootCooldown -= dt;

            Vector2 playerCenter = Center;
            Vector2 mousePosition = new Vector2(mouse.X, mouse.Y);
            Vector2 aimDirection = mousePosition - playerCenter;

            if (aimDirection != Vector2.Zero)
            {
                aimDirection.Normalize();
                AimDirection = aimDirection;
                Rotation = (float)System.Math.Atan2(aimDirection.Y, aimDirection.X);
            }

            if (mouse.LeftButton == ButtonState.Pressed && _shootCooldown <= 0f)
            {
                WantsToShoot = true;
                _shootCooldown = _shootInterval;
            }
        }

        public void Draw(SpriteBatch spriteBatch, Texture2D texture)
        {
            Vector2 origin = new Vector2(texture.Width / 2f, texture.Height / 2f);
            Vector2 drawPosition = Position + new Vector2(Size / 2f, Size / 2f);
            float scale = Size / (float)texture.Width;

            spriteBatch.Draw(
                texture, 
                drawPosition,
                null,
                Color.White,
                Rotation,
                origin,
                scale,
                SpriteEffects.None,
                0f
                );
        }
    }
}
