
namespace SitrusBerryFactory._utilities._quickInput
{
    partial class QuickInputForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblOffset = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblFile = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.nudCount = new System.Windows.Forms.NumericUpDown();
            this.txtFilePath = new System.Windows.Forms.TextBox();
            this.txtOffset = new SitrusBerryFactory._utilities._customCtrls.HexTextBox();
            this.btnFileSelect = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).BeginInit();
            this.SuspendLayout();
            // 
            // lblOffset
            // 
            this.lblOffset.AutoSize = true;
            this.lblOffset.Location = new System.Drawing.Point(20, 20);
            this.lblOffset.Margin = new System.Windows.Forms.Padding(0);
            this.lblOffset.Name = "lblOffset";
            this.lblOffset.Size = new System.Drawing.Size(45, 15);
            this.lblOffset.TabIndex = 0;
            this.lblOffset.Text = "Offset :";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(20, 50);
            this.lblType.Margin = new System.Windows.Forms.Padding(0);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(37, 15);
            this.lblType.TabIndex = 1;
            this.lblType.Text = "Type :";
            // 
            // lblFile
            // 
            this.lblFile.AutoSize = true;
            this.lblFile.Location = new System.Drawing.Point(20, 110);
            this.lblFile.Margin = new System.Windows.Forms.Padding(0);
            this.lblFile.Name = "lblFile";
            this.lblFile.Size = new System.Drawing.Size(31, 15);
            this.lblFile.TabIndex = 3;
            this.lblFile.Text = "File :";
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(20, 80);
            this.lblCount.Margin = new System.Windows.Forms.Padding(0);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(45, 15);
            this.lblCount.TabIndex = 2;
            this.lblCount.Text = "Count :";
            // 
            // cmbType
            // 
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new System.Drawing.Point(80, 46);
            this.cmbType.Margin = new System.Windows.Forms.Padding(0);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(152, 23);
            this.cmbType.TabIndex = 5;
            // 
            // nudCount
            // 
            this.nudCount.Location = new System.Drawing.Point(80, 76);
            this.nudCount.Margin = new System.Windows.Forms.Padding(0);
            this.nudCount.Name = "nudCount";
            this.nudCount.Size = new System.Drawing.Size(72, 23);
            this.nudCount.TabIndex = 6;
            // 
            // txtFilePath
            // 
            this.txtFilePath.Location = new System.Drawing.Point(80, 106);
            this.txtFilePath.Margin = new System.Windows.Forms.Padding(0);
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.Size = new System.Drawing.Size(176, 23);
            this.txtFilePath.TabIndex = 7;
            // 
            // txtOffset
            // 
            this.txtOffset.Location = new System.Drawing.Point(80, 16);
            this.txtOffset.Margin = new System.Windows.Forms.Padding(0);
            this.txtOffset.Name = "txtOffset";
            this.txtOffset.Size = new System.Drawing.Size(96, 23);
            this.txtOffset.TabIndex = 4;
            // 
            // btnFileSelect
            // 
            this.btnFileSelect.Location = new System.Drawing.Point(268, 106);
            this.btnFileSelect.Margin = new System.Windows.Forms.Padding(0);
            this.btnFileSelect.Name = "btnFileSelect";
            this.btnFileSelect.Size = new System.Drawing.Size(80, 23);
            this.btnFileSelect.TabIndex = 8;
            this.btnFileSelect.Text = "Select";
            this.btnFileSelect.UseVisualStyleBackColor = true;
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(20, 136);
            this.btnApply.Margin = new System.Windows.Forms.Padding(0);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(328, 31);
            this.btnApply.TabIndex = 9;
            this.btnApply.Text = "Apply";
            this.btnApply.UseVisualStyleBackColor = true;
            // 
            // QuickInputForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(370, 183);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnFileSelect);
            this.Controls.Add(this.txtFilePath);
            this.Controls.Add(this.nudCount);
            this.Controls.Add(this.cmbType);
            this.Controls.Add(this.txtOffset);
            this.Controls.Add(this.lblFile);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.lblOffset);
            this.Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "QuickInputForm";
            this.Text = "Input";
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblOffset;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblFile;
        private System.Windows.Forms.Label lblCount;
        private _customCtrls.HexTextBox txtOffset;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.NumericUpDown nudCount;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Button btnFileSelect;
        private System.Windows.Forms.Button btnApply;
    }
}