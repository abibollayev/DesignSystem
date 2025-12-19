using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignSystem
{
    public sealed class Effect
    {
        public string Type { get; }
        public float Value { get; }

        public Effect(string type, float value)
        {
            Type = type;
            Value = value;
        }

        public Effect Clone()
        {
            return new Effect(Type, Value);
        }
    }

}
