using System.Collections.Generic;

namespace SamplePlugin.Models
{
    public static class BlackjackGameEngine
    {
        public static BlackjackGameEngine Instance { get; } = new BlackjackGameEngine();

        private BlackjackGameEngine() { }

        public void ProcessCardInput(PlayerId playerId, string card)
        {
            // Implementation would go here
        }
    }
}