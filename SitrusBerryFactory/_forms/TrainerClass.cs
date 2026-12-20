using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SitrusBerryFactory._managers._formGroup;
using SitrusBerryFactory._utilities;
using SitrusBerryFactory.settings;

namespace SitrusBerryFactory._forms
{
    [FormGroup(FormGroup.TrainerClass)]
    public partial class TrainerClass : Form, IEditorRefresh
    {
        private EventBinder _eventBinder = new EventBinder();

        public TrainerClass()
        {
            InitializeComponent();

            RefreshUI();
        }




        public void RefreshUI()
        {
            // LoadDataToUI(_currentClassNameIndex);
            // UpdateClassNameComboBox();
        }
    }
}
