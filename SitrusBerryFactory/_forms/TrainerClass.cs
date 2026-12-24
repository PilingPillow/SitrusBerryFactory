using System.Collections.Generic;
using System.Windows.Forms;
using SitrusBerryFactory._helpers._matchHelper;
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


        public void RefreshUI()
        {
            // LoadDataToUI(_currentClassNameIndex);
            // UpdateClassNameComboBox();
        }
    }
}
