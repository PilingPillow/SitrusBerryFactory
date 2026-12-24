using System.Collections.Generic;
using System.Windows.Forms;
using SitrusBerryFactory._helpers;
using SitrusBerryFactory._helpers._match;
using SitrusBerryFactory._managers._formGroup;
using SitrusBerryFactory._managers._entry;
using SitrusBerryFactory._utilities;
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
            // InitializeControls();
            // InitializeEventHandlers();

            RefreshUI();
        }

        private void InitializeEntries()
        {
            _classNameEntryLength = SharedData.Config.GetInt(nameof(Config.TrainerClassNameEntryLength));

            // Create trainer class name table
            var tableOffset = SharedData.Config.GetInt(nameof(Config.TrainerClassNameTableOffset));
            var entryCount = PatternMatcher.TryCountByTerminator(SharedData.RomData, _classNameEntryLength, tableOffset);
            _className = new Table("TrainerClassNameEntry", tableOffset, entryCount);

            // Check which additional data features are enabled
            _isEncMusicEnabled = SharedData.Config.GetBool(nameof(Config.EnableTrainerClassEncMusic));
            _isBattleMusicEnabled = SharedData.Config.GetBool(nameof(Config.EnableTrainerClassBattleMusic));
            _isPokeBallEnabled = SharedData.Config.GetBool(nameof(Config.EnableTrainerClassPokeBall));
            _isBaseIvEnabled = SharedData.Config.GetBool(nameof(Config.EnableTrainerClassBaseIV));

            if (_isEncMusicEnabled)
            {
                tableOffset = SharedData.Config.GetInt(nameof(Config.TrainerClassEncMusicTableOffset));
                _encMusic = new Table("TrainerClassEncMusicEntry", tableOffset, entryCount);
            }

            if (_isBattleMusicEnabled)
            {
                tableOffset = SharedData.Config.GetInt(nameof(Config.TrainerClassBattleMusicTableOffset));
                _battleMusic = new Table("TrainerClassBattleMusicEntry", tableOffset, entryCount);
            }

            if (_isPokeBallEnabled)
            {
                tableOffset = SharedData.Config.GetInt(nameof(Config.TrainerClassPokeBallTableOffset));
                _pokeBall = new Table("TrainerClassPokeBallEntry", tableOffset, entryCount);
            }

            if (_isBaseIvEnabled)
            {
                tableOffset = SharedData.Config.GetInt(nameof(Config.TrainerClassBaseIVTableOffset));
                _baseIv = new Table("TrainerClassBaseIvEntry", tableOffset, entryCount);
            }

            // Create prize multi table
            tableOffset = SharedData.Config.GetInt(nameof(Config.TrainerClassPrizeMultiTableOffset));
            // Calculate the number of entries
            var pattern = new List<TokenData>()
            {
                TokenData.Wildcard(2),
                TokenData.Exact(sizeof(byte), exactValues: 0x0),
                TokenData.Exact(sizeof(byte), exactValues: 0x0)
            };
            entryCount = PatternMatcher.TryCountByPattern(pattern, SharedData.RomData, tableOffset);
            _prizeMulti = new Table("TrainerClassPrizeMultiEntry", tableOffset, entryCount);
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
            nudPrizeMulti.Maximum = (decimal)byte.MaxValue;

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
                lblEncMusic.Enabled = true;
                nudEncMusic.Enabled = true;
                nudEncMusic.Maximum = (decimal)ushort.MaxValue;
            }
            if (_isBattleMusicEnabled)
            {
                lblBattleMusic.Enabled = true;
                nudBattleMusic.Enabled = true;
                nudBattleMusic.Maximum = (decimal)ushort.MaxValue;
            }
            if (_isPokeBallEnabled)
            {
                lblPokeBall.Enabled = true;
                nudPokeBall.Enabled = true;
                nudPokeBall.Maximum = (decimal)byte.MaxValue;
            }
            if (_isBaseIvEnabled)
            {
                lblBaseIv.Enabled = true;
                nudBaseIv.Enabled = true;
                nudBaseIv.Maximum = (decimal)byte.MaxValue;
            }
        }

        private void InitializeEventHandlers()
        {
 
        }

        public void RefreshUI()
        {
            // LoadDataToUI(_currentClassNameIndex);
            // UpdateClassNameComboBox();
        }

        private void LoadDataToUI(int index)
        {
            // Update the current index
            _currentClassNameIndex = index;
            cmbClassNameIndex.SelectedIndex = index;
            nudClassNameIndex.Value = (decimal)index;

            // Class Name
            txtClassNameStr.Text =
                _classNameEntry.Entries[index].AsDynamic().ClassNameStr.GetData<string>();


            /*
             * 
            // Prize Multi, need to calculate the proper index
            int calcIndex = CalcClassPrizeMultiIndex(index);
            nudClassPrizeMultiValue.Value =
                (decimal)_prizeMultiEntry.Entries[calcIndex].AsDynamic().ClassPrizeMultiValue.GetData<int>();

            // Extra Data
            if (_isEncMusicEnabled)
            {
                nudEncMusicIndex.Value =
                    (decimal)_encMusicEntry.Entries[index].AsDynamic().EncounterMusicIndex.GetData<int>();
            }
            if (_isBattleMusicEnabled)
            {
                nudBattleMusicIndex.Value =
                    (decimal)_battleMusicEntry.Entries[index].AsDynamic().BattleMusicIndex.GetData<int>();
            }
            if (_isPokeBallEnabled)
            {
                nudPokeBallIndex.Value =
                    (decimal)_pokeBallEntry.Entries[index].AsDynamic().PokeBallIndex.GetData<int>();
            }
            if (_isBaseIvEnabled)
            {
                nudBaseIvValue.Value =
                    (decimal)_baseIvEntry.Entries[index].AsDynamic().BaseIvValue.GetData<int>();
            }

            */
        }

        private void UpdateClassNameComboBox()
        {
            try
            {
                cmbClassNameIndex.BeginUpdate();
                cmbClassNameIndex.Items.Clear();

                foreach (var entry in _className.Entries)
                {
                    string className = entry.AsDynamic().ClassNameStr.GetData<string>();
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
                int currentClassNameIndex = entries[i].ClassNameIndex.GetData<int>();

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
