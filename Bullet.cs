using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArenaShooter
{
    public class Bullet
    {
        public Vector2 Position;
        public Vector2 Direction;
        public bool IsAlive = true;

        private float _speed = 500f;
        private const int Size = 8;

        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Size, Size);

        public Bullet(Vector2 position, Vector2 direction)
        {
            Position = position;
            Direction = direction;
        }

        public void Update(float dt)
        {
            Position += Direction * _speed * dt;

            if (Position.X < -Size || Position.X > 1280 || Position.Y < -Size || Position.Y > 720)
                IsAlive = false;
        }

        public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
        {
            spriteBatch.Draw(pixel, Bounds, Color.White);
        }
    }
}
