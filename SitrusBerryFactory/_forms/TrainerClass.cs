using System.Collections.Generic;
using System.Windows.Forms;
using SitrusBerryFactory._helpers;
using SitrusBerryFactory._helpers._match;
using SitrusBerryFactory._managers._formGroup;
using SitrusBerryFactory._managers._entry;
using SitrusBerryFactory._utilities;
using SitrusBerryFactory.definitions.trainer;
using SitrusBerryFactory.settings;

namespace SitrusBerryFactory._forms
{
    [FormGroup(FormGroup.TrainerClass)]
    public partial class TrainerClass : Form, IEditorRefresh
    {
        private Table _className = null;
        private Table _prizeMulti = null;
        private Table _encMusic = null;
        private Table _battleMusic = null;
        private Table _pokeBall = null;
        private Table _baseIv = null;
        private EventBinder _eventBinder = new EventBinder();

        private bool _isEncMusicEnabled = false;
        private bool _isBattleMusicEnabled = false;
        private bool _isPokeBallEnabled = false;
        private bool _isBaseIvEnabled = false;

        private int _currentClassNameIndex = 0;
        private int _classNameEntryLength = 0;

        public TrainerClass()
        {
            InitializeComponent();

            InitializeEntries();
            InitializeControls();
            InitializeEventHandlers();

            RefreshUI();
        }

        private void InitializeEntries()
        {
            _classNameEntryLength = SharedData.Config.GetInt(nameof(ConfigKey.TrainerClassNameEntryLength));

            // Create trainer class name table
            var tableOffset = SharedData.Config.GetInt(nameof(ConfigKey.TrainerClassNameTableOffset));
            var entryCount = PatternMatcher.TryCountByTerminator(SharedData.RomData, _classNameEntryLength, tableOffset);
            _className = new Table("TrainerClassName", tableOffset, entryCount);

            // Check which additional data features are enabled
            _isEncMusicEnabled = SharedData.Config.GetBool(nameof(ConfigKey.EnableTrainerClassEncMusic));
            _isBattleMusicEnabled = SharedData.Config.GetBool(nameof(ConfigKey.EnableTrainerClassBattleMusic));
            _isPokeBallEnabled = SharedData.Config.GetBool(nameof(ConfigKey.EnableTrainerClassPokeBall));
            _isBaseIvEnabled = SharedData.Config.GetBool(nameof(ConfigKey.EnableTrainerClassBaseIV));

            if (_isEncMusicEnabled)
            {
                tableOffset = SharedData.Config.GetInt(nameof(ConfigKey.TrainerClassEncMusicTableOffset));
                _encMusic = new Table("TrainerClassEncMusic", tableOffset, entryCount);
            }

            if (_isBattleMusicEnabled)
            {
                tableOffset = SharedData.Config.GetInt(nameof(ConfigKey.TrainerClassBattleMusicTableOffset));
                _battleMusic = new Table("TrainerClassBattleMusic", tableOffset, entryCount);
            }

            if (_isPokeBallEnabled)
            {
                tableOffset = SharedData.Config.GetInt(nameof(ConfigKey.TrainerClassPokeBallTableOffset));
                _pokeBall = new Table("TrainerClassPokeBall", tableOffset, entryCount);
            }

            if (_isBaseIvEnabled)
            {
                tableOffset = SharedData.Config.GetInt(nameof(ConfigKey.TrainerClassBaseIVTableOffset));
                _baseIv = new Table("TrainerClassBaseIv", tableOffset, entryCount);
            }

            // Create prize multi table
            tableOffset = SharedData.Config.GetInt(nameof(ConfigKey.TrainerClassPrizeMultiTableOffset));
            // Calculate the number of entries
            var pattern = new List<TokenData>()
            {
                TokenData.Wildcard(2),
                TokenData.Exact(sizeof(byte), exactValues: 0x0),
                TokenData.Exact(sizeof(byte), exactValues: 0x0)
            };
            entryCount = PatternMatcher.TryCountByPattern(pattern, SharedData.RomData, tableOffset);
            _prizeMulti = new Table("TrainerClassPrizeMulti", tableOffset, entryCount);
        }

        private void InitializeControls()
        {
            nudClassNameIndex.ReadOnly = true;
            nudClassNameIndex.Increment = 0;
            nudClassNameIndex.Maximum = (decimal)byte.MaxValue;

            // Just in case
            UpdateClassNameComboBox();

            // txtClassNameStr
            txtClassNameStr.CharmapManager = SharedData.Charmap;
            txtClassNameStr.AllowedLength = _classNameEntryLength; // same
            txtClassNameStr.NeedTerminator = true;

            // nudPrizeMulti
            nudClassPrizeMulti.Maximum = (decimal)byte.MaxValue;

            // Extra data
            grpExtraData.SetControlsEnabled(false);
            if (!_isEncMusicEnabled &&
                !_isBattleMusicEnabled &&
                !_isPokeBallEnabled &&
                !_isBaseIvEnabled)
            {
                return;
            }

            grpExtraData.Enabled = true;
            if (_isEncMusicEnabled)
            {
                lblClassEncMusic.Enabled = true;
                nudClassEncMusic.Enabled = true;
                nudClassEncMusic.Maximum = (decimal)ushort.MaxValue;
            }
            if (_isBattleMusicEnabled)
            {
                lblClassBattleMusic.Enabled = true;
                nudClassBattleMusic.Enabled = true;
                nudClassBattleMusic.Maximum = (decimal)ushort.MaxValue;
            }
            if (_isPokeBallEnabled)
            {
                lblClassPokeBall.Enabled = true;
                nudClassPokeBall.Enabled = true;
                nudClassPokeBall.Maximum = (decimal)byte.MaxValue;
            }
            if (_isBaseIvEnabled)
            {
                lblClassBaseIv.Enabled = true;
                nudClassBaseIv.Enabled = true;
                nudClassBaseIv.Maximum = (decimal)byte.MaxValue;
            }
        }

        private void InitializeEventHandlers()
        {
            // Class Name
            _eventBinder.BindCtrl(
                h => cmbClassNameIndex.SelectedIndexChanged += h,
                h => cmbClassNameIndex.SelectedIndexChanged -= h,
                (_, __) =>
                {
                    var newIndex = cmbClassNameIndex.SelectedIndex;
                    LoadDataToUI(newIndex);
                });
            _eventBinder.BindCtrl(
                h => txtClassNameStr.Validated += h,
                h => txtClassNameStr.Validated -= h,
                (sender, e) =>
                {
                    var ctrl = (TextBox)sender;
                    var text = ctrl.Text;
                    var desc = $"[{this.Text}]Class Name(ID:{_currentClassNameIndex:D4})";
                    _className.Entries[_currentClassNameIndex][nameof(TrainerClassName.ClassNameStr)]
                        .UpdateData(text, desc);
                });

            // Prize Multi
            _eventBinder.BindCtrl(
                h => nudClassPrizeMulti.ValueChanged += h,
                h => nudClassPrizeMulti.ValueChanged -= h,
                (sender, e) =>
                {
                    var ctrl = (NumericUpDown)sender;
                    var value = (int)ctrl.Value;

                    // calculate the proper index
                    var calcIndex = CalcClassPrizeMultiIndex(_currentClassNameIndex);

                    var desc = $"[{this.Text}]Prize Multi(ID:{_currentClassNameIndex:D4})";
                    _prizeMulti.Entries[calcIndex][nameof(TrainerClassPrizeMulti.ClassPrizeMulti)]
                        .UpdateData(value, desc);
                });

            // Extra Data
            if (_isEncMusicEnabled)
            {
                _eventBinder.BindCtrl(
                    h => nudClassEncMusic.ValueChanged += h,
                    h => nudClassEncMusic.ValueChanged -= h,
                    (sender, e) =>
                    {
                        var ctrl = (NumericUpDown)sender;
                        var value = (int)ctrl.Value;
                        var desc = $"[{this.Text}]Encoutner Music(ID:{_currentClassNameIndex:D4})";
                        _encMusic.Entries[_currentClassNameIndex][nameof(TrainerClassEncMusic.EncMusic)]
                            .UpdateData(value, desc);
                    });
            }

            if (_isBattleMusicEnabled)
            {
                _eventBinder.BindCtrl(
                    h => nudClassBattleMusic.ValueChanged += h,
                    h => nudClassBattleMusic.ValueChanged -= h,
                    (sender, e) =>
                    {
                        var ctrl = (NumericUpDown)sender;
                        var value = (int)ctrl.Value;
                        var desc = $"[{this.Text}]Battle Music(ID:{_currentClassNameIndex:D4})";
                        _battleMusic.Entries[_currentClassNameIndex][nameof(TrainerClassBattleMusic.BattleMusic)]
                            .UpdateData(value, desc);
                    });
            }

            if (_isPokeBallEnabled)
            {
                _eventBinder.BindCtrl(
                    h => nudClassPokeBall.ValueChanged += h,
                    h => nudClassPokeBall.ValueChanged -= h,
                    (sender, e) =>
                    {
                        var ctrl = (NumericUpDown)sender;
                        var value = (int)ctrl.Value;
                        var desc = $"[{this.Text}]PokeBall ID(ID:{_currentClassNameIndex:D4})";
                        _pokeBall.Entries[_currentClassNameIndex][nameof(TrainerClassPokeBall.PokeBall)]
                            .UpdateData(value, desc);
                    });
            }

            if (_isBaseIvEnabled)
            {
                _eventBinder.BindCtrl(
                    h => nudClassBaseIv.ValueChanged += h,
                    h => nudClassBaseIv.ValueChanged -= h,
                    (sender, e) =>
                    {
                        var ctrl = (NumericUpDown)sender;
                        var value = (int)ctrl.Value;
                        var desc = $"[{this.Text}]Base IV(ID:{_currentClassNameIndex:D4})";
                        _baseIv.Entries[_currentClassNameIndex][nameof(TrainerClassBaseIv.BaseIv)]
                            .UpdateData(value, desc);
                    });
            }

            _eventBinder.BindCtrl(
                h => this.Disposed += h,
                h => this.Disposed -= h);
        }

        public void RefreshUI()
        {
            LoadDataToUI(_currentClassNameIndex);
            UpdateClassNameComboBox();
        }

        private void LoadDataToUI(int index)
        {
            // Update the current index
            _currentClassNameIndex = index;
            cmbClassNameIndex.SelectedIndex = index;
            nudClassNameIndex.Value = (decimal)index;

            // Class Name
            txtClassNameStr.Text =
                _className.Entries[index][nameof(TrainerClassName.ClassNameStr)].GetData<string>();

            // Prize Multi, need to calculate the proper index
            int calcIndex = CalcClassPrizeMultiIndex(index);
            nudClassPrizeMulti.Value =
                (decimal)_prizeMulti.Entries[calcIndex][nameof(TrainerClassPrizeMulti.ClassPrizeMulti)].GetData<int>();

            // Extra Data
            if (_isEncMusicEnabled)
            {
                nudClassEncMusic.Value =
                    (decimal)_encMusic.Entries[index][nameof(TrainerClassEncMusic.EncMusic)].GetData<int>();
            }
            if (_isBattleMusicEnabled)
            {
                nudClassBattleMusic.Value =
                    (decimal)_battleMusic.Entries[index][nameof(TrainerClassBattleMusic.BattleMusic)].GetData<int>();
            }
            if (_isPokeBallEnabled)
            {
                nudClassPokeBall.Value =
                    (decimal)_pokeBall.Entries[index][nameof(TrainerClassPokeBall.PokeBall)].GetData<int>();
            }
            if (_isBaseIvEnabled)
            {
                nudClassBaseIv.Value =
                    (decimal)_baseIv.Entries[index][nameof(TrainerClassBaseIv.BaseIv)].GetData<int>();
            }
        }

        private void UpdateClassNameComboBox()
        {
            try
            {
                cmbClassNameIndex.BeginUpdate();
                cmbClassNameIndex.Items.Clear();

                foreach (var entry in _className.Entries)
                {
                    string className = entry[nameof(TrainerClassName.ClassNameStr)].GetData<string>();
                    cmbClassNameIndex.Items.Add(className);
                }
            }
            finally
            {
                cmbClassNameIndex.EndUpdate();
            }

            // To reselect
            if (cmbClassNameIndex.Items.Count > 0)
            {
                cmbClassNameIndex.SelectedIndex = _currentClassNameIndex;
            }
        }

        private int CalcClassPrizeMultiIndex(int index)
        {
            int fallbackIndex = 0;
            var entries = _prizeMulti.Entries;

            for (int i = 0; i < entries.Count; i++)
            {
                int currentClassNameIndex = entries[i][nameof(TrainerClassPrizeMulti.ClassNameIndex)].GetData<int>();

                // If exists
                if (currentClassNameIndex == index)
                {
                    return i;
                }

                // If ID_0xFF
                if (currentClassNameIndex == 0xFF)
                {
                    fallbackIndex = i;
                }
            }

            return fallbackIndex;
        }
    }
}
