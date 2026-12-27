using System.Collections.Generic;

namespace SitrusBerryFactory._managers._history
{
    public sealed class CombinedCommand : ICommand
    {
        public string Desc { get; }

        private List<ICommand> _commands = null;

        /// <summary>
        /// Treats multiple commands as a single command.
        /// </summary>
        public CombinedCommand(string desc)
        {
            _commands = new List<ICommand>();
            Desc = desc;
        }

        /// <summary>
        /// Appends a non-null command.
        /// </summary>
        public void Add(ICommand command)
        {
            if (command != null)
            {
                _commands.Add(command);
            }
        }

        /// <summary>
        /// Gets whether any commands are stored.
        /// </summary>
        public bool HasCommands => _commands.Count > 0;

        public void Undo()
        {
            // Undo in reverse order
            for (int i = _commands.Count - 1; i >= 0; i--)
            {
                _commands[i].Undo();
            }
        }

        public void Redo()
        {
            foreach (var command in _commands)
            {
                command.Redo();
            }
        }
    }
}
