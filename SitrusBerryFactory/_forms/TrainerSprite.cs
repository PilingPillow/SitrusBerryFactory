using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SitrusBerryFactory._helpers;
using SitrusBerryFactory._helpers._match;
using SitrusBerryFactory._managers._entry;
using SitrusBerryFactory._managers._formGroup;
using SitrusBerryFactory._managers._history;
using SitrusBerryFactory._utilities;
using SitrusBerryFactory.definitions.trainer;
using SitrusBerryFactory.settings;

namespace SitrusBerryFactory._forms
{
    [FormGroup(FormGroup.TrainerSprite)]
    public partial class TrainerSprite : Form, IEditorRefresh
    {
        private Table _image = null;
        private Table _palette = null;
        private Table _unknown = null;
        private Table _animPointer = null;
        private EventBinder _eventBinder = new EventBinder();

        private int _currentSpriteIndex = 0;
        private int _entryCount = 0;

        private enum SpriteData { Image, Palette }
        private VariableDataHolder _imageData = null;
        private VariableDataHolder _paletteData = null;

        public TrainerSprite()
        {
            InitializeComponent();

            InitializeEntries();
            InitializeControls();
            InitializeEventHandlers();

            RefreshUI();
        }

        private void InitializeEntries()
        {
            // Image table
            int tableOffset = SharedData.Config.GetInt(nameof(ConfigKey.TrainerSpriteImageTableOffset));
            // Calculate number of entries
            var pattern = new List<TokenData>()
            {
                TokenData.Pointer(),
                TokenData.Exact(sizeof(ushort), exactValues: new int[]{ 0x800, 0x1000 }),
                TokenData.Wildcard(1),
                TokenData.Exact(sizeof(byte), exactValues: 0x0)
            };
            _entryCount = PatternMatcher.TryCountByPattern(
                pattern,
                SharedData.RomData,
                tableOffset);
            _image = new Table("TrainerSpriteImage", tableOffset, _entryCount);

            // Palette table
            tableOffset = SharedData.Config.GetInt(nameof(ConfigKey.TrainerSpritePaletteTableOffset));
            _palette = new Table("TrainerSpritePalette", tableOffset, _entryCount);

            // Unknown Value talbe
            tableOffset = SharedData.Config.GetInt(nameof(ConfigKey.TrainerSpriteUnknownTableOffset));
            _unknown = new Table("TrainerSpriteUnknown", tableOffset, _entryCount);

            // Anim pointer table
            tableOffset = SharedData.Config.GetInt(nameof(ConfigKey.TrainerSpriteAnimPointerTableOffset));
            _animPointer = new Table("TrainerSpriteAnimPointer", tableOffset, _entryCount);
        }

        private void InitializeControls()
        {
            nudSprite.Maximum = _entryCount - 1;
            nudUnknown.Maximum = byte.MaxValue;

            txtAnimPointerOffset.ReadOnly = true;
            txtAnimDataOffset.ReadOnly = true;

            btnImportImage.Tag = SpriteData.Image;
            btnImportPalette.Tag = SpriteData.Palette;
        }

        private void InitializeEventHandlers()
        {
            _eventBinder.BindCustom(
                () => DrawExternalBorder.AttachExternalBorder(this, picSprite),
                () => DrawExternalBorder.DetachExternalBorder(this));
            _eventBinder.BindCustom(
                () => LinkNudToBtns.AttachBtnsToNud(
                    nudSprite,
                    btnSpritePrev,
                    btnSpriteNext),
                () => LinkNudToBtns.DetachBtnsToNud(
                    nudSprite,
                    btnSpritePrev,
                    btnSpriteNext));

            _eventBinder.BindCtrl(
                h => this.Disposed += h,
                h => this.Disposed -= h);
        }

        public void RefreshUI()
        {
            LoadDataToUI(_currentSpriteIndex);
        }

        private void LoadDataToUI(int index)
        {
            _currentSpriteIndex = index;

            // Image
            txtImageOffset.Text =
                ConvHelper.ToHexString(_image.Entries[index][nameof(TrainerSpriteImage.SpriteImageOffset)].GetData<int>());
            // Palette
            txtPaletteOffset.Text =
                ConvHelper.ToHexString(_palette.Entries[index][nameof(TrainerSpritePalette.SpritePaletteOffset)].GetData<int>());
            // Unknown
            nudUnknown.Value =
                _unknown.Entries[index][nameof(TrainerSpriteUnknown.SpriteUnknownValue)].GetData<int>();

            // Anim pointer
            var offset = _animPointer.Entries[index][nameof(TrainerSpriteAnimPointer.SpriteAnimPointerOffset)].GetData<int>();
            txtAnimPointerOffset.Text = offset.ToHexString();
            // Anim data
            txtAnimDataOffset.Text = 
                IoHelper.TryReadPointer(SharedData.RomData, offset, out int resultOffset)
                && resultOffset != InvalidConstant.Val
                    ? resultOffset.ToHexString()
                    : string.Empty;

            DisplayTrainerSprite();
        }

        private void DisplayTrainerSprite()
        {
            try
            {
                // Get image
                var imageOffset = txtImageOffset.Text.ParseHexToInt();
                var imageData = ImageHelper.DecompressLZ77(SharedData.RomData, imageOffset);
                // Keep as VarData
                var imageDataLz77 = ImageHelper.CompressLZ77(imageData);
                _imageData = new VariableDataHolder(SpriteData.Image, imageOffset, imageDataLz77);

                // Get palette
                var paletteOffset = txtPaletteOffset.Text.ParseHexToInt();
                var paletteData = ImageHelper.DecompressPalette(SharedData.RomData, paletteOffset);
                // Keep as VarData
                var paletteDataLz77 = ImageHelper.CompressPalette(paletteData);
                _paletteData = new VariableDataHolder(SpriteData.Palette, paletteOffset, paletteDataLz77);

                // Create sprite
                var sprite = ImageHelper.CreateBitmap(
                    imageData,
                    paletteData,
                    ImageConstant.SpriteSize,
                    ImageConstant.SpriteSize);
                // Scale
                var scaled = ImageHelper.ScaleBitmap(sprite);

                picSprite.Image?.Dispose();
                picSprite.Image = scaled;
                picSprite.Refresh();
            }
            catch
            {
                picSprite.Image?.Dispose();
                picSprite.Image = null;
            }
        }
    }
}
