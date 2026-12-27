namespace SitrusBerryFactory._managers._history
{
    public sealed class VariableDataCommand : ICommand
    {
        public string Desc { get; }

        private VariableDataHolder _varData = null;

        // Before VariableData change
        private int _oldOffset = 0;
        private byte[] _oldData = null;

        // After VariableData change
        private int _newOffset = 0;
        private byte[] _newData = null;

        // Original data at newOffset
        private byte[] _oldTargetData = null;

        public VariableDataCommand(
            VariableDataHolder varData,
            int oldOffset,
            byte[] oldData,
            int newOffset,
            byte[] newData,
            byte[] oldTargetData,
            string desc)
        {
            _varData = varData;

            _oldOffset = oldOffset;
            _oldData = (byte[])oldData.Clone(); // Clone to detach reference

            _newOffset = newOffset;
            _newData = (byte[])newData.Clone();

            _oldTargetData = oldTargetData;

            Desc = desc;
        }

        public void Undo()
        {
            // Restore original data at target offset
            _varData.Write(_newOffset, _oldTargetData);

            // Restore VariableData
            _varData.Set(_oldOffset, _oldData);
        }

        public void Redo()
        {
            // Reapply new data to target offset
            _varData.Write(_newOffset, _newData);

            // Apply new state to VariableData
            _varData.Set(_newOffset, _newData);
        }
    }
}
