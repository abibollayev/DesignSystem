using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignSystem
{
    public sealed class Layer : IPrototype<Layer>
    {
        public string Name { get; }
        public Style Style { get; }
        public IReadOnlyList<Effect> Effects { get; }
        public IReadOnlyList<Interaction> Interactions { get; }

        public Layer(
            string name,
            Style style,
            IReadOnlyList<Effect> effects,
            IReadOnlyList<Interaction> interactions)
        {
            Name = name;
            Style = style;
            Effects = effects;
            Interactions = interactions;
        }

        public Layer Clone()
        {
            var effectsCopy = new List<Effect>();
            foreach (var effect in Effects)
            {
                effectsCopy.Add(effect.Clone());
            }

            var interactionsCopy = new List<Interaction>();
            foreach (var interaction in Interactions)
            {
                interactionsCopy.Add(interaction.Clone());
            }

            return new Layer(
                Name,
                Style.Clone(),
                effectsCopy,
                interactionsCopy
            );
        }
    }

}
