using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignSystem
{
    public sealed class DesignObject : IPrototype<DesignObject>
    {
        public string Id { get; }
        public IReadOnlyList<Layer> Layers { get; }

        public DesignObject(string id, IReadOnlyList<Layer> layers)
        {
            Id = id;
            Layers = layers;
        }

        public DesignObject Clone()
        {
            var layersCopy = new List<Layer>();
            foreach (var layer in Layers)
            {
                layersCopy.Add(layer.Clone());
            }

            return new DesignObject(Guid.NewGuid().ToString(), layersCopy);
        }
    }
}
