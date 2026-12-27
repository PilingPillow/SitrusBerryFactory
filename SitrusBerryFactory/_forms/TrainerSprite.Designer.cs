
namespace SitrusBerryFactory._forms
{
    partial class TrainerSprite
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
            this.picSprite = new System.Windows.Forms.PictureBox();
            this.btnSpritePrev = new System.Windows.Forms.Button();
            this.btnSpriteNext = new System.Windows.Forms.Button();
            this.nudSprite = new System.Windows.Forms.NumericUpDown();
            this.btnExportSprite = new System.Windows.Forms.Button();
            this.lblImageOffset = new System.Windows.Forms.Label();
            this.lblPaletteOffset = new System.Windows.Forms.Label();
            this.lblUnknown = new System.Windows.Forms.Label();
            this.nudUnknown = new System.Windows.Forms.NumericUpDown();
            this.grpAnim = new System.Windows.Forms.GroupBox();
            this.lblAnimDataOffset = new System.Windows.Forms.Label();
            this.lblAnimPointerOffset = new System.Windows.Forms.Label();
            this.btnImportImage = new System.Windows.Forms.Button();
            this.btnImportPalette = new System.Windows.Forms.Button();
            this.txtAnimDataOffset = new SitrusBerryFactory._utilities._customCtrls.HexTextBox();
            this.txtAnimPointerOffset = new SitrusBerryFactory._utilities._customCtrls.HexTextBox();
            this.txtPaletteOffset = new SitrusBerryFactory._utilities._customCtrls.HexTextBox();
            this.txtImageOffset = new SitrusBerryFactory._utilities._customCtrls.HexTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.picSprite)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSprite)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnknown)).BeginInit();
            this.grpAnim.SuspendLayout();
            this.SuspendLayout();
            // 
            // picSprite
            // 
            this.picSprite.Location = new System.Drawing.Point(20, 20);
            this.picSprite.Margin = new System.Windows.Forms.Padding(0);
            this.picSprite.Name = "picSprite";
            this.picSprite.Size = new System.Drawing.Size(128, 128);
            this.picSprite.TabIndex = 0;
            this.picSprite.TabStop = false;
            // 
            // btnSpritePrev
            // 
            this.btnSpritePrev.Location = new System.Drawing.Point(20, 160);
            this.btnSpritePrev.Margin = new System.Windows.Forms.Padding(0);
            this.btnSpritePrev.Name = "btnSpritePrev";
            this.btnSpritePrev.Size = new System.Drawing.Size(26, 23);
            this.btnSpritePrev.TabIndex = 1;
            this.btnSpritePrev.Text = "<";
            this.btnSpritePrev.UseVisualStyleBackColor = true;
            // 
            // btnSpriteNext
            // 
            this.btnSpriteNext.Location = new System.Drawing.Point(122, 160);
            this.btnSpriteNext.Margin = new System.Windows.Forms.Padding(0);
            this.btnSpriteNext.Name = "btnSpriteNext";
            this.btnSpriteNext.Size = new System.Drawing.Size(26, 23);
            this.btnSpriteNext.TabIndex = 2;
            this.btnSpriteNext.Text = ">";
            this.btnSpriteNext.UseVisualStyleBackColor = true;
            // 
            // nudSprite
            // 
            this.nudSprite.Location = new System.Drawing.Point(56, 160);
            this.nudSprite.Margin = new System.Windows.Forms.Padding(0);
            this.nudSprite.Name = "nudSprite";
            this.nudSprite.Size = new System.Drawing.Size(56, 23);
            this.nudSprite.TabIndex = 3;
            // 
            // btnExportSprite
            // 
            this.btnExportSprite.Location = new System.Drawing.Point(20, 190);
            this.btnExportSprite.Margin = new System.Windows.Forms.Padding(0);
            this.btnExportSprite.Name = "btnExportSprite";
            this.btnExportSprite.Size = new System.Drawing.Size(128, 23);
            this.btnExportSprite.TabIndex = 4;
            this.btnExportSprite.Text = "Export";
            this.btnExportSprite.UseVisualStyleBackColor = true;
            // 
            // lblImageOffset
            // 
            this.lblImageOffset.AutoSize = true;
            this.lblImageOffset.Location = new System.Drawing.Point(168, 24);
            this.lblImageOffset.Margin = new System.Windows.Forms.Padding(0);
            this.lblImageOffset.Name = "lblImageOffset";
            this.lblImageOffset.Size = new System.Drawing.Size(84, 15);
            this.lblImageOffset.TabIndex = 5;
            this.lblImageOffset.Text = "Image Offfset :";
            // 
            // lblPaletteOffset
            // 
            this.lblPaletteOffset.AutoSize = true;
            this.lblPaletteOffset.Location = new System.Drawing.Point(168, 54);
            this.lblPaletteOffset.Margin = new System.Windows.Forms.Padding(0);
            this.lblPaletteOffset.Name = "lblPaletteOffset";
            this.lblPaletteOffset.Size = new System.Drawing.Size(88, 15);
            this.lblPaletteOffset.TabIndex = 7;
            this.lblPaletteOffset.Text = "Palette Offfset :";
            // 
            // lblUnknown
            // 
            this.lblUnknown.AutoSize = true;
            this.lblUnknown.Location = new System.Drawing.Point(168, 84);
            this.lblUnknown.Margin = new System.Windows.Forms.Padding(0);
            this.lblUnknown.Name = "lblUnknown";
            this.lblUnknown.Size = new System.Drawing.Size(95, 15);
            this.lblUnknown.TabIndex = 9;
            this.lblUnknown.Text = "Unknown Value :";
            // 
            // nudUnknown
            // 
            this.nudUnknown.Location = new System.Drawing.Point(276, 80);
            this.nudUnknown.Margin = new System.Windows.Forms.Padding(0);
            this.nudUnknown.Name = "nudUnknown";
            this.nudUnknown.Size = new System.Drawing.Size(56, 23);
            this.nudUnknown.TabIndex = 10;
            // 
            // grpAnim
            // 
            this.grpAnim.Controls.Add(this.txtAnimDataOffset);
            this.grpAnim.Controls.Add(this.lblAnimDataOffset);
            this.grpAnim.Controls.Add(this.txtAnimPointerOffset);
            this.grpAnim.Controls.Add(this.lblAnimPointerOffset);
            this.grpAnim.Location = new System.Drawing.Point(168, 114);
            this.grpAnim.Margin = new System.Windows.Forms.Padding(0);
            this.grpAnim.Name = "grpAnim";
            this.grpAnim.Padding = new System.Windows.Forms.Padding(0);
            this.grpAnim.Size = new System.Drawing.Size(234, 92);
            this.grpAnim.TabIndex = 11;
            this.grpAnim.TabStop = false;
            this.grpAnim.Text = "Animation";
            // 
            // lblAnimDataOffset
            // 
            this.lblAnimDataOffset.AutoSize = true;
            this.lblAnimDataOffset.Location = new System.Drawing.Point(20, 58);
            this.lblAnimDataOffset.Margin = new System.Windows.Forms.Padding(0);
            this.lblAnimDataOffset.Name = "lblAnimDataOffset";
            this.lblAnimDataOffset.Size = new System.Drawing.Size(76, 15);
            this.lblAnimDataOffset.TabIndex = 11;
            this.lblAnimDataOffset.Text = "Data Offfset :";
            // 
            // lblAnimPointerOffset
            // 
            this.lblAnimPointerOffset.AutoSize = true;
            this.lblAnimPointerOffset.Location = new System.Drawing.Point(20, 28);
            this.lblAnimPointerOffset.Margin = new System.Windows.Forms.Padding(0);
            this.lblAnimPointerOffset.Name = "lblAnimPointerOffset";
            this.lblAnimPointerOffset.Size = new System.Drawing.Size(90, 15);
            this.lblAnimPointerOffset.TabIndex = 9;
            this.lblAnimPointerOffset.Text = "Pointer Offfset :";
            // 
            // btnImportImage
            // 
            this.btnImportImage.Location = new System.Drawing.Point(370, 20);
            this.btnImportImage.Margin = new System.Windows.Forms.Padding(0);
            this.btnImportImage.Name = "btnImportImage";
            this.btnImportImage.Size = new System.Drawing.Size(104, 23);
            this.btnImportImage.TabIndex = 12;
            this.btnImportImage.Text = "Import";
            this.btnImportImage.UseVisualStyleBackColor = true;
            // 
            // btnImportPalette
            // 
            this.btnImportPalette.Location = new System.Drawing.Point(370, 50);
            this.btnImportPalette.Margin = new System.Windows.Forms.Padding(0);
            this.btnImportPalette.Name = "btnImportPalette";
            this.btnImportPalette.Size = new System.Drawing.Size(104, 23);
            this.btnImportPalette.TabIndex = 13;
            this.btnImportPalette.Text = "Import";
            this.btnImportPalette.UseVisualStyleBackColor = true;
            // 
            // txtAnimDataOffset
            // 
            this.txtAnimDataOffset.Location = new System.Drawing.Point(128, 54);
            this.txtAnimDataOffset.Margin = new System.Windows.Forms.Padding(0);
            this.txtAnimDataOffset.Name = "txtAnimDataOffset";
            this.txtAnimDataOffset.Size = new System.Drawing.Size(80, 23);
            this.txtAnimDataOffset.TabIndex = 12;
            // 
            // txtAnimPointerOffset
            // 
            this.txtAnimPointerOffset.Location = new System.Drawing.Point(128, 24);
            this.txtAnimPointerOffset.Margin = new System.Windows.Forms.Padding(0);
            this.txtAnimPointerOffset.Name = "txtAnimPointerOffset";
            this.txtAnimPointerOffset.Size = new System.Drawing.Size(80, 23);
            this.txtAnimPointerOffset.TabIndex = 10;
            // 
            // txtPaletteOffset
            // 
            this.txtPaletteOffset.Location = new System.Drawing.Point(276, 50);
            this.txtPaletteOffset.Margin = new System.Windows.Forms.Padding(0);
            this.txtPaletteOffset.Name = "txtPaletteOffset";
            this.txtPaletteOffset.Size = new System.Drawing.Size(80, 23);
            this.txtPaletteOffset.TabIndex = 8;
            // 
            // txtImageOffset
            // 
            this.txtImageOffset.Location = new System.Drawing.Point(276, 20);
            this.txtImageOffset.Margin = new System.Windows.Forms.Padding(0);
            this.txtImageOffset.Name = "txtImageOffset";
            this.txtImageOffset.Size = new System.Drawing.Size(80, 23);
            this.txtImageOffset.TabIndex = 6;
            // 
            // TrainerSprite
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(494, 231);
            this.Controls.Add(this.btnImportPalette);
            this.Controls.Add(this.btnImportImage);
            this.Controls.Add(this.grpAnim);
            this.Controls.Add(this.nudUnknown);
            this.Controls.Add(this.lblUnknown);
            this.Controls.Add(this.txtPaletteOffset);
            this.Controls.Add(this.lblPaletteOffset);
            this.Controls.Add(this.txtImageOffset);
            this.Controls.Add(this.lblImageOffset);
            this.Controls.Add(this.btnExportSprite);
            this.Controls.Add(this.nudSprite);
            this.Controls.Add(this.btnSpriteNext);
            this.Controls.Add(this.btnSpritePrev);
            this.Controls.Add(this.picSprite);
            this.Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "TrainerSprite";
            this.Text = "Trainer Sprite";
            ((System.ComponentModel.ISupportInitialize)(this.picSprite)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSprite)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnknown)).EndInit();
            this.grpAnim.ResumeLayout(false);
            this.grpAnim.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picSprite;
        private System.Windows.Forms.Button btnSpritePrev;
        private System.Windows.Forms.Button btnSpriteNext;
        private System.Windows.Forms.NumericUpDown nudSprite;
        private System.Windows.Forms.Button btnExportSprite;
        private System.Windows.Forms.Label lblImageOffset;
        private _utilities._customCtrls.HexTextBox txtImageOffset;
        private _utilities._customCtrls.HexTextBox txtPaletteOffset;
        private System.Windows.Forms.Label lblPaletteOffset;
        private System.Windows.Forms.Label lblUnknown;
        private System.Windows.Forms.NumericUpDown nudUnknown;
        private System.Windows.Forms.GroupBox grpAnim;
        private _utilities._customCtrls.HexTextBox txtAnimDataOffset;
        private System.Windows.Forms.Label lblAnimDataOffset;
        private _utilities._customCtrls.HexTextBox txtAnimPointerOffset;
        private System.Windows.Forms.Label lblAnimPointerOffset;
        private System.Windows.Forms.Button btnImportImage;
        private System.Windows.Forms.Button btnImportPalette;
    }
}