using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Windows.Forms;

namespace SitrusBerryFactory._managers._formGroup
{
    public sealed class FormGroupData
    {
        // To refresh other editors in the same group
        public event EventHandler<IEnumerable<Form>> RefreshRequested = null;
        public dynamic CommonData = new ExpandoObject();

        public void ClearData()
        {
            var dict = (IDictionary<string, object>)CommonData;
            dict.Clear();
        }

        /// <summary>
        /// Request UI refresh in other editors.
        /// </summary>
        public void RefreshOtherEditors(IEnumerable<Form> senderForms)
        {
            RefreshRequested?.Invoke(this, senderForms ?? Array.Empty<Form>());
        }
    }
}
