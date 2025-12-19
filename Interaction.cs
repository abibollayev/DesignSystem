using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignSystem
{
    public sealed class Interaction
    {
        public string Event { get; }
        public string Action { get; }

        public Interaction(string @event, string action)
        {
            Event = @event;
            Action = action;
        }

        public Interaction Clone()
        {
            return new Interaction(Event, Action);
        }
    }

}
