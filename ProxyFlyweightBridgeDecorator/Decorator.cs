using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProxyFlyweightBridgeDecorator
{
    // Базовый декоратор
    public abstract class DrawableDecorator : IDrawable
    {
        protected IDrawable _wrapper;

        public DrawableDecorator(IDrawable wrapper)
        {
            _wrapper = wrapper;
        }

        public virtual void Draw()
        {
            _wrapper.Draw();
        }
    }

    // Декоратор рамки
    public class BorderDecorator : DrawableDecorator
    {
        private int _borderWidth;

        public BorderDecorator(IDrawable wrappee, int borderWidth) : base(wrappee)
        {
            _borderWidth = borderWidth;
        }

        public override void Draw()
        {
            base.Draw();
            Console.Write($" [Рамка толщиной {_borderWidth}]");
        }
    }

    // Декоратор тени
    public class ShadowDecorator : DrawableDecorator
    {
        private int _shadowOffset;

        public ShadowDecorator(IDrawable wrappee, int shadowOffset) : base(wrappee)
        {
            _shadowOffset = shadowOffset;
        }

        public override void Draw()
        {
            base.Draw();
            Console.Write($" [Тень со смещением {_shadowOffset}]");
        }
    }

    // Декоратор прозрачности
    public class TransparencyDecorator : DrawableDecorator
    {
        private int _transparencyLevel;

        public TransparencyDecorator(IDrawable wrappee, int transparencyLevel) : base(wrappee)
        {
            _transparencyLevel = transparencyLevel;
        }

        public override void Draw()
        {
            base.Draw();
            Console.Write($" [Прозрачность {_transparencyLevel}%]");
        }
    }
}
