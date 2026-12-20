
namespace SitrusBerryFactory._forms
{
    partial class TrainerClass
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
            this.lblClassNameIndex = new System.Windows.Forms.Label();
            this.nudClassNameIndex = new System.Windows.Forms.NumericUpDown();
            this.cmbClassNameIndex = new System.Windows.Forms.ComboBox();
            this.grpClassData = new System.Windows.Forms.GroupBox();
            this.lblClassNameStr = new System.Windows.Forms.Label();
            this.txtClassNameStr = new SitrusBerryFactory._utilities._customCtrls.StrTextBox();
            this.lblPrizeMulti = new System.Windows.Forms.Label();
            this.nudPrizeMulti = new System.Windows.Forms.NumericUpDown();
            this.grpExtraData = new System.Windows.Forms.GroupBox();
            this.lblEncMusic = new System.Windows.Forms.Label();
            this.nudEncounterMusic = new System.Windows.Forms.NumericUpDown();
            this.nudBattleMusic = new System.Windows.Forms.NumericUpDown();
            this.lblBattleMusic = new System.Windows.Forms.Label();
            this.nudBaseIv = new System.Windows.Forms.NumericUpDown();
            this.lblBaseIv = new System.Windows.Forms.Label();
            this.nudPokeBall = new System.Windows.Forms.NumericUpDown();
            this.lblPokeBall = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudClassNameIndex)).BeginInit();
            this.grpClassData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrizeMulti)).BeginInit();
            this.grpExtraData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEncounterMusic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBattleMusic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBaseIv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPokeBall)).BeginInit();
            this.SuspendLayout();
            // 
            // lblClassNameIndex
            // 
            this.lblClassNameIndex.AutoSize = true;
            this.lblClassNameIndex.Location = new System.Drawing.Point(20, 20);
            this.lblClassNameIndex.Margin = new System.Windows.Forms.Padding(0);
            this.lblClassNameIndex.Name = "lblClassNameIndex";
            this.lblClassNameIndex.Size = new System.Drawing.Size(29, 15);
            this.lblClassNameIndex.TabIndex = 0;
            this.lblClassNameIndex.Text = "No. ";
            // 
            // nudClassNameIndex
            // 
            this.nudClassNameIndex.Location = new System.Drawing.Point(56, 16);
            this.nudClassNameIndex.Margin = new System.Windows.Forms.Padding(0);
            this.nudClassNameIndex.Name = "nudClassNameIndex";
            this.nudClassNameIndex.Size = new System.Drawing.Size(56, 23);
            this.nudClassNameIndex.TabIndex = 1;
            // 
            // cmbClassNameIndex
            // 
            this.cmbClassNameIndex.FormattingEnabled = true;
            this.cmbClassNameIndex.Location = new System.Drawing.Point(128, 16);
            this.cmbClassNameIndex.Margin = new System.Windows.Forms.Padding(0);
            this.cmbClassNameIndex.Name = "cmbClassNameIndex";
            this.cmbClassNameIndex.Size = new System.Drawing.Size(160, 23);
            this.cmbClassNameIndex.TabIndex = 2;
            // 
            // grpClassData
            // 
            this.grpClassData.Controls.Add(this.nudPrizeMulti);
            this.grpClassData.Controls.Add(this.lblPrizeMulti);
            this.grpClassData.Controls.Add(this.txtClassNameStr);
            this.grpClassData.Controls.Add(this.lblClassNameStr);
            this.grpClassData.Location = new System.Drawing.Point(20, 50);
            this.grpClassData.Margin = new System.Windows.Forms.Padding(0);
            this.grpClassData.Name = "grpClassData";
            this.grpClassData.Padding = new System.Windows.Forms.Padding(0);
            this.grpClassData.Size = new System.Drawing.Size(290, 94);
            this.grpClassData.TabIndex = 3;
            this.grpClassData.TabStop = false;
            this.grpClassData.Text = "Class Data";
            // 
            // lblClassNameStr
            // 
            this.lblClassNameStr.AutoSize = true;
            this.lblClassNameStr.Location = new System.Drawing.Point(20, 28);
            this.lblClassNameStr.Margin = new System.Windows.Forms.Padding(0);
            this.lblClassNameStr.Name = "lblClassNameStr";
            this.lblClassNameStr.Size = new System.Drawing.Size(73, 15);
            this.lblClassNameStr.TabIndex = 0;
            this.lblClassNameStr.Text = "Class Name :";
            // 
            // txtClassNameStr
            // 
            this.txtClassNameStr.Location = new System.Drawing.Point(108, 24);
            this.txtClassNameStr.Margin = new System.Windows.Forms.Padding(0);
            this.txtClassNameStr.Name = "txtClassNameStr";
            this.txtClassNameStr.Size = new System.Drawing.Size(160, 23);
            this.txtClassNameStr.TabIndex = 1;
            // 
            // lblPrizeMulti
            // 
            this.lblPrizeMulti.AutoSize = true;
            this.lblPrizeMulti.Location = new System.Drawing.Point(20, 58);
            this.lblPrizeMulti.Margin = new System.Windows.Forms.Padding(0);
            this.lblPrizeMulti.Name = "lblPrizeMulti";
            this.lblPrizeMulti.Size = new System.Drawing.Size(69, 15);
            this.lblPrizeMulti.TabIndex = 2;
            this.lblPrizeMulti.Text = "Prize Multi :";
            // 
            // nudPrizeMulti
            // 
            this.nudPrizeMulti.Location = new System.Drawing.Point(108, 54);
            this.nudPrizeMulti.Margin = new System.Windows.Forms.Padding(0);
            this.nudPrizeMulti.Name = "nudPrizeMulti";
            this.nudPrizeMulti.Size = new System.Drawing.Size(56, 23);
            this.nudPrizeMulti.TabIndex = 3;
            // 
            // grpExtraData
            // 
            this.grpExtraData.Controls.Add(this.nudBaseIv);
            this.grpExtraData.Controls.Add(this.lblBaseIv);
            this.grpExtraData.Controls.Add(this.nudPokeBall);
            this.grpExtraData.Controls.Add(this.lblPokeBall);
            this.grpExtraData.Controls.Add(this.nudBattleMusic);
            this.grpExtraData.Controls.Add(this.lblBattleMusic);
            this.grpExtraData.Controls.Add(this.nudEncounterMusic);
            this.grpExtraData.Controls.Add(this.lblEncMusic);
            this.grpExtraData.Location = new System.Drawing.Point(20, 154);
            this.grpExtraData.Margin = new System.Windows.Forms.Padding(0);
            this.grpExtraData.Name = "grpExtraData";
            this.grpExtraData.Padding = new System.Windows.Forms.Padding(0);
            this.grpExtraData.Size = new System.Drawing.Size(236, 154);
            this.grpExtraData.TabIndex = 4;
            this.grpExtraData.TabStop = false;
            this.grpExtraData.Text = "Extra Data";
            // 
            // lblEncMusic
            // 
            this.lblEncMusic.AutoSize = true;
            this.lblEncMusic.Location = new System.Drawing.Point(20, 28);
            this.lblEncMusic.Margin = new System.Windows.Forms.Padding(0);
            this.lblEncMusic.Name = "lblEncMusic";
            this.lblEncMusic.Size = new System.Drawing.Size(102, 15);
            this.lblEncMusic.TabIndex = 3;
            this.lblEncMusic.Text = "Encounter Music :";
            // 
            // nudEncounterMusic
            // 
            this.nudEncounterMusic.Location = new System.Drawing.Point(140, 24);
            this.nudEncounterMusic.Margin = new System.Windows.Forms.Padding(0);
            this.nudEncounterMusic.Name = "nudEncounterMusic";
            this.nudEncounterMusic.Size = new System.Drawing.Size(72, 23);
            this.nudEncounterMusic.TabIndex = 4;
            // 
            // nudBattleMusic
            // 
            this.nudBattleMusic.Location = new System.Drawing.Point(140, 54);
            this.nudBattleMusic.Margin = new System.Windows.Forms.Padding(0);
            this.nudBattleMusic.Name = "nudBattleMusic";
            this.nudBattleMusic.Size = new System.Drawing.Size(72, 23);
            this.nudBattleMusic.TabIndex = 6;
            // 
            // lblBattleMusic
            // 
            this.lblBattleMusic.AutoSize = true;
            this.lblBattleMusic.Location = new System.Drawing.Point(20, 58);
            this.lblBattleMusic.Margin = new System.Windows.Forms.Padding(0);
            this.lblBattleMusic.Name = "lblBattleMusic";
            this.lblBattleMusic.Size = new System.Drawing.Size(78, 15);
            this.lblBattleMusic.TabIndex = 5;
            this.lblBattleMusic.Text = "Battle Music :";
            // 
            // nudBaseIv
            // 
            this.nudBaseIv.Location = new System.Drawing.Point(140, 114);
            this.nudBaseIv.Margin = new System.Windows.Forms.Padding(0);
            this.nudBaseIv.Name = "nudBaseIv";
            this.nudBaseIv.Size = new System.Drawing.Size(56, 23);
            this.nudBaseIv.TabIndex = 10;
            // 
            // lblBaseIv
            // 
            this.lblBaseIv.AutoSize = true;
            this.lblBaseIv.Location = new System.Drawing.Point(20, 118);
            this.lblBaseIv.Margin = new System.Windows.Forms.Padding(0);
            this.lblBaseIv.Name = "lblBaseIv";
            this.lblBaseIv.Size = new System.Drawing.Size(50, 15);
            this.lblBaseIv.TabIndex = 9;
            this.lblBaseIv.Text = "Base IV :";
            // 
            // nudPokeBall
            // 
            this.nudPokeBall.Location = new System.Drawing.Point(140, 84);
            this.nudPokeBall.Margin = new System.Windows.Forms.Padding(0);
            this.nudPokeBall.Name = "nudPokeBall";
            this.nudPokeBall.Size = new System.Drawing.Size(56, 23);
            this.nudPokeBall.TabIndex = 8;
            // 
            // lblPokeBall
            // 
            this.lblPokeBall.AutoSize = true;
            this.lblPokeBall.Location = new System.Drawing.Point(20, 88);
            this.lblPokeBall.Margin = new System.Windows.Forms.Padding(0);
            this.lblPokeBall.Name = "lblPokeBall";
            this.lblPokeBall.Size = new System.Drawing.Size(75, 15);
            this.lblPokeBall.TabIndex = 7;
            this.lblPokeBall.Text = "Poké Ball ID :";
            // 
            // TrainerClass
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(332, 325);
            this.Controls.Add(this.grpExtraData);
            this.Controls.Add(this.grpClassData);
            this.Controls.Add(this.cmbClassNameIndex);
            this.Controls.Add(this.nudClassNameIndex);
            this.Controls.Add(this.lblClassNameIndex);
            this.Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "TrainerClass";
            this.Text = "Trainer Class";
            ((System.ComponentModel.ISupportInitialize)(this.nudClassNameIndex)).EndInit();
            this.grpClassData.ResumeLayout(false);
            this.grpClassData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrizeMulti)).EndInit();
            this.grpExtraData.ResumeLayout(false);
            this.grpExtraData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEncounterMusic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBattleMusic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBaseIv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPokeBall)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblClassNameIndex;
        private System.Windows.Forms.NumericUpDown nudClassNameIndex;
        private System.Windows.Forms.ComboBox cmbClassNameIndex;
        private System.Windows.Forms.GroupBox grpClassData;
        private System.Windows.Forms.Label lblClassNameStr;
        private System.Windows.Forms.NumericUpDown nudPrizeMulti;
        private System.Windows.Forms.Label lblPrizeMulti;
        private _utilities._customCtrls.StrTextBox txtClassNameStr;
        private System.Windows.Forms.GroupBox grpExtraData;
        private System.Windows.Forms.NumericUpDown nudBaseIv;
        private System.Windows.Forms.Label lblBaseIv;
        private System.Windows.Forms.NumericUpDown nudPokeBall;
        private System.Windows.Forms.Label lblPokeBall;
        private System.Windows.Forms.NumericUpDown nudBattleMusic;
        private System.Windows.Forms.Label lblBattleMusic;
        private System.Windows.Forms.NumericUpDown nudEncounterMusic;
        private System.Windows.Forms.Label lblEncMusic;
    }
}