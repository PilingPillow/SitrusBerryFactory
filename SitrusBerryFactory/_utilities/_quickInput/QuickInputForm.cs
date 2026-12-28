using System.Windows.Forms;
using SitrusBerryFactory._helpers;

namespace SitrusBerryFactory._utilities._quickInput
{
    public partial class QuickInputForm : Form
    {
        public QuickInputResult Result { get; }

        private QuickInputConfig _config = null;
        private EventBinder _eventBinder = new EventBinder();

        public QuickInputForm(QuickInputConfig config)
        {
            InitializeComponent();
            _config = config;
            Result = new QuickInputResult();

            InitializeControls();
            InitializeEventHandlers();
        }

        private void InitializeControls()
        {
            txtOffset.Enabled = _config.HasOffset;
            txtOffset.Text = _config.DefaultOffset.Value.ToHexString();

            cmbType.Enabled = _config.HasCombo;
            if (_config.HasCombo)
            {
                cmbType.BeginUpdate();
                cmbType.Items.Clear();
                cmbType.Items.AddRange(_config.CmbItems);
                cmbType.EndUpdate();
                cmbType.SelectedIndex = 0;
            }

            nudCount.Enabled = _config.HasNumeric;
            nudCount.Minimum = _config.NudMin.Value;
            nudCount.Maximum = _config.NudMax.Value;
            nudCount.Value = _config.NudMin.Value; // Set to min

            txtFilePath.Enabled = _config.HasFile;
            btnFileSelect.Enabled = _config.HasFile;
        }

        private void InitializeEventHandlers()
        {
            _eventBinder.BindCtrl(
                h => btnFileSelect.Click += h,
                h => btnFileSelect.Click -= h,
                (_, __) =>
                {
                    using (var ofd = new OpenFileDialog { Filter = _config.FileFilter })
                    {
                        if (ofd.ShowDialog() == DialogResult.OK)
                        {
                            txtFilePath.Text = ofd.FileName;
                        }
                    }
                });

            _eventBinder.BindCtrl(
                h => btnApply.Click += h,
                h => btnApply.Click -= h,
                (s, e) =>
                {
                    if (ValidateAndCollectInputs())
                    {
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                });
        }

        private bool ValidateAndCollectInputs()
        {
            if (_config.HasOffset)
            {
                if (string.IsNullOrWhiteSpace(txtOffset.Text))
                {
                    ShowWarning("Enter an offset.");
                    return false;
                }
                Result.Offset = txtOffset.Text.ParseHexToInt();
            }

            if (_config.HasCombo)
            {
                if (cmbType.SelectedIndex == InvalidConstant.Val)
                {
                    ShowWarning("Select a type.");
                    return false;
                }
                Result.Index = cmbType.SelectedIndex;
            }

            if (_config.HasNumeric)
            {
                var value = (int)nudCount.Value;
                if (value < nudCount.Minimum || value > nudCount.Maximum)
                {
                    ShowWarning("Enter a valid value.");
                    return false;
                }
                Result.Count = value;
            }

            if (_config.HasFile)
            {
                string path = txtFilePath.Text;
                if (string.IsNullOrEmpty(path))
                {
                    ShowWarning("Select a file.");
                    return false;
                }
                Result.Path = path;
            }

            return true;

            // Show warning dialog
            void ShowWarning(string message)
            {
                MessageBox.Show(
                    message,
                    "",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
