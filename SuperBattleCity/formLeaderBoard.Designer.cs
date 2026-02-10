namespace SuperBattleCity
{
    partial class formLeaderBoard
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
            this.listBoxLead = new System.Windows.Forms.ListBox();
            this.buttonMainMenu = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SUPERBATTLECITY = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listBoxLead
            // 
            this.listBoxLead.Font = new System.Drawing.Font("Bauhaus 93", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxLead.FormattingEnabled = true;
            this.listBoxLead.ItemHeight = 30;
            this.listBoxLead.Location = new System.Drawing.Point(126, 114);
            this.listBoxLead.Name = "listBoxLead";
            this.listBoxLead.Size = new System.Drawing.Size(585, 244);
            this.listBoxLead.TabIndex = 1;
            // 
            // buttonMainMenu
            // 
            this.buttonMainMenu.BackColor = System.Drawing.Color.YellowGreen;
            this.buttonMainMenu.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonMainMenu.Font = new System.Drawing.Font("Bauhaus 93", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonMainMenu.ForeColor = System.Drawing.Color.White;
            this.buttonMainMenu.Location = new System.Drawing.Point(251, 379);
            this.buttonMainMenu.Name = "buttonMainMenu";
            this.buttonMainMenu.Size = new System.Drawing.Size(356, 84);
            this.buttonMainMenu.TabIndex = 3;
            this.buttonMainMenu.Text = "MainMenu";
            this.buttonMainMenu.UseVisualStyleBackColor = false;
            this.buttonMainMenu.Click += new System.EventHandler(this.buttonMainMenu_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bauhaus 93", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Yellow;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(569, 91);
            this.label1.TabIndex = 6;
            this.label1.Text = "LEADERBOARD";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // SUPERBATTLECITY
            // 
            this.SUPERBATTLECITY.AutoSize = true;
            this.SUPERBATTLECITY.Font = new System.Drawing.Font("Bauhaus 93", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SUPERBATTLECITY.ForeColor = System.Drawing.Color.Red;
            this.SUPERBATTLECITY.Location = new System.Drawing.Point(34, -6);
            this.SUPERBATTLECITY.Name = "SUPERBATTLECITY";
            this.SUPERBATTLECITY.Size = new System.Drawing.Size(0, 91);
            this.SUPERBATTLECITY.TabIndex = 5;
            this.SUPERBATTLECITY.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // formLeaderBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(869, 491);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.SUPERBATTLECITY);
            this.Controls.Add(this.buttonMainMenu);
            this.Controls.Add(this.listBoxLead);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "formLeaderBoard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LeaderBoard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ListBox listBoxLead;
        private System.Windows.Forms.Button buttonMainMenu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label SUPERBATTLECITY;
    }
}