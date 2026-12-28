using System;
using System.ComponentModel;
using System.Windows.Forms;
using SitrusBerryFactory._helpers;

namespace SitrusBerryFactory._utilities._customCtrls
{
    public sealed class HexTextBox : TextBox
    {
        private int _digits = BinaryConstant.OffsetDigits;

        /// <summary>
        /// Sets the number of digits for formatted hexadecimal values.
        /// </summary>
        [Browsable(true)]
        [Category("Appearance")]
        [DefaultValue(BinaryConstant.OffsetDigits)]
        [Description("Specifies the number of digits when formatting on focus loss.")]
        public int Digits
        {
            get => _digits;
            set
            {
                // Prevent invalid values
                if (value < 1)
                {
                    value = 1;
                }
                _digits = value;
            }
        }

        /// <summary>
        /// Validates hexadecimal character input.
        /// </summary>
        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);

            // Allow control characters
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Validate the input character
            if (!Uri.IsHexDigit(e.KeyChar))
            {
                e.Handled = true; // Cancel input
            }
        }

        /// <summary>
        /// Formats the value to the specified number of digits when focus is lost.
        /// </summary>
        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);

            // Convert to an integer
            int value = Text.ParseHexToInt();

            // Convert back to a string and assign it
            Text = value.ToHexString(Digits);
        }
    }
}
