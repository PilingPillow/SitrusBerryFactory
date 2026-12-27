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

namespace SitrusBerryFactory._forms
{
    [FormGroup(FormGroup.TrainerSprite)]
    public partial class TrainerSprite : Form, IEditorRefresh
    {
        private Table _image = null;
        private Table _palette = null;
        private Table _unkVal1 = null;
        private Table _animPointer = null;
        private EventBinder _eventBinder = new EventBinder();

        private int _currentSpriteIndex = 0;
        private int _entryCount = 0;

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

        }

        private void InitializeControls()
        {

        }

        private void InitializeEventHandlers()
        {

        }

        public void RefreshUI()
        {

        }
    }
}
