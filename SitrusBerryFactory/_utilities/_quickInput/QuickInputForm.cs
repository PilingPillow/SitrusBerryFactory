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
            txtFilePath.ReadOnly = true;

            // disable all
            CtrlHelper.SetControlsEnabled(
                this, 
                enabled: false,
                includeSelf: false,
                excludeNames: new[] { "btnApply" });

            if (_config.HasOffset)
            {
                lblOffset.Enabled = true;
                txtOffset.Enabled = true;
                txtOffset.Text = _config.DefaultOffset.Value.ToHexString();
            }

            if (_config.HasCombo)
            {
                lblType.Enabled = true;
                cmbType.Enabled = true;

                cmbType.BeginUpdate();
                cmbType.Items.Clear();
                cmbType.Items.AddRange(_config.CmbItems);
                cmbType.EndUpdate();
                cmbType.SelectedIndex = 0;
            }

            if (_config.HasNumeric)
            {
                lblCount.Enabled = true;
                nudCount.Enabled = true;
                nudCount.Minimum = _config.NudMin.Value;
                nudCount.Maximum = _config.NudMax.Value;
                nudCount.Value = _config.NudMin.Value;
            }

            if (_config.HasFile)
            {
                lblFile.Enabled = true;
                txtFilePath.Enabled = true;
                btnFileSelect.Enabled = true;
            }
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
