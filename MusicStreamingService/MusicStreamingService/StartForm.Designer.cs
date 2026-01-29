namespace MusicStreamingService
{
    partial class StartForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StartForm));
            this.deco3Label = new System.Windows.Forms.Label();
            this.deco1Label = new System.Windows.Forms.Label();
            this.startLabel = new System.Windows.Forms.Label();
            this.getStartedButton = new System.Windows.Forms.Button();
            this.deco2Label = new System.Windows.Forms.Label();
            this.languagesComboBox = new System.Windows.Forms.ComboBox();
            this.languagesLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // deco3Label
            // 
            resources.ApplyResources(this.deco3Label, "deco3Label");
            this.deco3Label.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.deco3Label.Name = "deco3Label";
            // 
            // deco1Label
            // 
            resources.ApplyResources(this.deco1Label, "deco1Label");
            this.deco1Label.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.deco1Label.Name = "deco1Label";
            // 
            // startLabel
            // 
            resources.ApplyResources(this.startLabel, "startLabel");
            this.startLabel.Name = "startLabel";
            // 
            // getStartedButton
            // 
            resources.ApplyResources(this.getStartedButton, "getStartedButton");
            this.getStartedButton.BackColor = System.Drawing.SystemColors.HighlightText;
            this.getStartedButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.getStartedButton.Name = "getStartedButton";
            this.getStartedButton.UseVisualStyleBackColor = false;
            this.getStartedButton.Click += new System.EventHandler(this.getStartedButton_Click);
            // 
            // deco2Label
            // 
            resources.ApplyResources(this.deco2Label, "deco2Label");
            this.deco2Label.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.deco2Label.Name = "deco2Label";
            // 
            // languagesComboBox
            // 
            resources.ApplyResources(this.languagesComboBox, "languagesComboBox");
            this.languagesComboBox.FormattingEnabled = true;
            this.languagesComboBox.Items.AddRange(new object[] {
            resources.GetString("languagesComboBox.Items"),
            resources.GetString("languagesComboBox.Items1")});
            this.languagesComboBox.Name = "languagesComboBox";
            this.languagesComboBox.SelectedIndexChanged += new System.EventHandler(this.languagesComboBox_SelectedIndexChanged);
            // 
            // languagesLabel
            // 
            resources.ApplyResources(this.languagesLabel, "languagesLabel");
            this.languagesLabel.BackColor = System.Drawing.Color.DarkOrange;
            this.languagesLabel.Name = "languagesLabel";
            // 
            // StartForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.BackgroundImage = global::MusicStreamingService.Properties.Resources.GPM;
            this.Controls.Add(this.languagesLabel);
            this.Controls.Add(this.languagesComboBox);
            this.Controls.Add(this.deco2Label);
            this.Controls.Add(this.deco3Label);
            this.Controls.Add(this.deco1Label);
            this.Controls.Add(this.startLabel);
            this.Controls.Add(this.getStartedButton);
            this.DoubleBuffered = true;
            this.Name = "StartForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label deco3Label;
        private System.Windows.Forms.Label deco1Label;
        private System.Windows.Forms.Label startLabel;
        private System.Windows.Forms.Button getStartedButton;
        private System.Windows.Forms.Label deco2Label;
        private System.Windows.Forms.ComboBox languagesComboBox;
        private System.Windows.Forms.Label languagesLabel;
    }
}