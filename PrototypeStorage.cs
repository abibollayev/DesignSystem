using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignSystem
{
    public sealed class PrototypeStorage
    {
        private readonly Dictionary<string, DesignObject> _storage = new();

        public void Register(string key, DesignObject prototype)
        {
            _storage[key] = prototype;
        }

        public DesignObject Create(string key)
        {
            return _storage[key].Clone();
        }
    }

}
