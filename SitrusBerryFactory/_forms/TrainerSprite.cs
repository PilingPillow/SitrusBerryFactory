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
using SitrusBerryFactory._utilities._quickInput;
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

        private enum Sprite { Image, Palette }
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

            btnImportImage.Tag = Sprite.Image;
            btnImportPalette.Tag = Sprite.Palette;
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

            // Image offset
            _eventBinder.BindCtrl(
                h => txtImageOffset.Validated += h,
                h => txtImageOffset.Validated -= h,
                (sender, e) =>
                {
                    var ctrl = (TextBox)sender;
                    var text = ctrl.Text;

                    var desc = $"[{this.Text}] Image Offset (ID:{_currentSpriteIndex:D4})";
                    _image.Entries[_currentSpriteIndex][nameof(TrainerSpriteImage.SpriteImageOffset)]
                        .UpdateData(text.ParseHexToInt(), desc);
                });
            // Palette offset
            _eventBinder.BindCtrl(
                h => txtPaletteOffset.Validated += h,
                h => txtPaletteOffset.Validated -= h,
                (sender, e) =>
                {
                    var ctrl = (TextBox)sender;
                    var text = ctrl.Text;

                    var desc = $"[{this.Text}] Palette Offset (ID:{_currentSpriteIndex:D4})";
                    _palette.Entries[_currentSpriteIndex][nameof(TrainerSpritePalette.SpritePaletteOffset)]
                        .UpdateData(text.ParseHexToInt(), desc);
                });
            // Unknown
            _eventBinder.BindCtrl(
                h => nudUnknown.ValueChanged += h,
                h => nudUnknown.ValueChanged -= h,
                (sender, e) =>
                {
                    var ctrl = (NumericUpDown)sender;
                    var value = ctrl.Value;

                    var desc = $"[{this.Text}] Unknown Value (ID:{_currentSpriteIndex:D4})";
                    _unknown.Entries[_currentSpriteIndex][nameof(TrainerSpriteUnknown.SpriteUnknownValue)]
                        .UpdateData(value, desc);
                });

            // Sprite index
            _eventBinder.BindCtrl(
                h => nudSprite.ValueChanged += h,
                h => nudSprite.ValueChanged -= h,
                (_, __) =>
                {
                    var newIndex = (int)nudSprite.Value;
                    LoadDataToUI(newIndex);
                });

            // Export
            _eventBinder.BindCtrl(
                h => btnExportSprite.Click += h,
                h => btnExportSprite.Click -= h,
                (_, __) =>
                {
                    if (picSprite.Image == null)
                    {
                        return;
                    }

                    using (var sfd = new SaveFileDialog())
                    {
                        sfd.Filter = FilterConstant.ImageExport;
                        sfd.FileName = $"trainer_sprite_{_currentSpriteIndex:D4}";

                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            var imageData = ImageHelper.DecompressLZ77(_imageData.BinaryData);
                            var paletteData = ImageHelper.DecompressPalette(_paletteData.BinaryData);
                            var sprite = ImageHelper.CreateBitmap(
                                imageData,
                                paletteData,
                                ImageConstant.SpriteSize,
                                ImageConstant.SpriteSize);
                            ImageHelper.ExportIndexedImage(sprite, sfd.FileName);
                        }
                    }
                });
            // Import
            _eventBinder.BindCtrl(
                h => btnImportImage.Click += h,
                h => btnImportImage.Click -= h,
                SpriteImport_Click);
            _eventBinder.BindCtrl(
                h => btnImportPalette.Click += h,
                h => btnImportPalette.Click -= h,
                SpriteImport_Click);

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
                _imageData = new VariableDataHolder(Sprite.Image, imageOffset, imageDataLz77);

                // Get palette
                var paletteOffset = txtPaletteOffset.Text.ParseHexToInt();
                var paletteData = ImageHelper.DecompressPalette(SharedData.RomData, paletteOffset);
                // Keep as VarData
                var paletteDataLz77 = ImageHelper.CompressPalette(paletteData);
                _paletteData = new VariableDataHolder(Sprite.Palette, paletteOffset, paletteDataLz77);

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

        private void SpriteImport_Click(object sender, EventArgs e)
        {
            var importKind = (Sprite)((Button)sender).Tag;
            var inputResult = new QuickInputBuilder()
                .WithOffset(0x0)
                .WithFile(FilterConstant.ImageImport)
                .ShowDialog();
            if (inputResult == null)
            {
                return;
            }

            int newOffset = inputResult.Offset;
            string filePath = inputResult.Path;

            using (Bitmap bmp = new Bitmap(filePath))
            {
                // Get a byte array
                if (!ImageHelper.ExtractImageAndPalette(
                    bmp,
                    ImageConstant.SpriteSize,
                    ImageConstant.SpriteSize,
                    out byte[] imageByteArray,
                    out byte[] paletteByteArray))
                {
                    return;
                }

                bool isImage = importKind == Sprite.Image;
                string targetName = isImage
                    ? "Image"
                    : "Palette";
                string desc =
                    $"[{this.Text}] Import {targetName} (ID:{_currentSpriteIndex:D4})";

                // Compress
                byte[] compressedData = isImage
                    ? ImageHelper.CompressLZ77(imageByteArray)
                    : ImageHelper.CompressPalette(paletteByteArray);

                // Create a combined command
                var targetEntry = isImage
                    ? _image.Entries[_currentSpriteIndex][nameof(TrainerSpriteImage.SpriteImageOffset)]
                    : _palette.Entries[_currentSpriteIndex][nameof(TrainerSpritePalette.SpritePaletteOffset)];
                var targetData = isImage
                    ? _imageData
                    : _paletteData;
                var combine = new CombinedCommand(desc);
                combine.Add(targetEntry.CreateUpdateCommand(newOffset, desc)); // offset
                combine.Add(targetData.Update(newOffset, compressedData, desc)); // data

                if (combine.HasCommands)
                {
                    SharedData.History.PushCommand(combine);
                }
            }
        }
    }
}
