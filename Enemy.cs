using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArenaShooter
{
    public class Enemy
    {
        public Vector2 Position;
        public float Rotation = 0f;
        public int Health = 2;

        private float _speed = 120f;
        private const int Size = 48;

        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Size, Size);

        public Enemy(Vector2 position) 
        {
            Position = position;
        }

        public void Update(float dt, Vector2 playerPosition)
        {
            Vector2 center = Position + new Vector2(Size / 2f, Size / 2f);
            Vector2 aimDirection = playerPosition - center;

            Rotation = System.MathF.Atan2(aimDirection.Y, aimDirection.X);

            if(aimDirection != Vector2.Zero)
                aimDirection.Normalize();

            Position += aimDirection * _speed * dt;
        }

        public void Draw(SpriteBatch spriteBatch, Texture2D texture)
        {
            Vector2 origin = new Vector2(texture.Width / 2f, texture.Height / 2f);
            Vector2 drawPosition = Position + new Vector2(Size / 2f, Size / 2f);
            float scale = Size / (float)(texture.Width);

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
