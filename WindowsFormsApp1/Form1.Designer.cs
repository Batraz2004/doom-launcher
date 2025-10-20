
namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.listMods = new System.Windows.Forms.ListBox();
            this.ListWads = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.StartButton = new System.Windows.Forms.Button();
            this.AddMod = new System.Windows.Forms.Button();
            this.RemMod = new System.Windows.Forms.Button();
            this.Up = new System.Windows.Forms.Button();
            this.Down = new System.Windows.Forms.Button();
            this.SaveModsList = new System.Windows.Forms.Button();
            this.ClearListButton = new System.Windows.Forms.Button();
            this.AddPort = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listMods
            // 
            this.listMods.FormattingEnabled = true;
            this.listMods.ItemHeight = 16;
            this.listMods.Location = new System.Drawing.Point(12, 54);
            this.listMods.Name = "listMods";
            this.listMods.Size = new System.Drawing.Size(540, 308);
            this.listMods.TabIndex = 0;
            // 
            // ListWads
            // 
            this.ListWads.FormattingEnabled = true;
            this.ListWads.ItemHeight = 16;
            this.ListWads.Location = new System.Drawing.Point(571, 86);
            this.ListWads.Name = "ListWads";
            this.ListWads.Size = new System.Drawing.Size(540, 276);
            this.ListWads.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "External Files";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(568, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 17);
            this.label2.TabIndex = 4;
            this.label2.Text = "Source Port";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(571, 54);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(540, 24);
            this.comboBox1.TabIndex = 5;
            // 
            // StartButton
            // 
            this.StartButton.Location = new System.Drawing.Point(868, 377);
            this.StartButton.Name = "StartButton";
            this.StartButton.Size = new System.Drawing.Size(115, 41);
            this.StartButton.TabIndex = 6;
            this.StartButton.Text = "Start";
            this.StartButton.UseVisualStyleBackColor = true;
            this.StartButton.Click += new System.EventHandler(this.StartButton_Click);
            // 
            // AddMod
            // 
            this.AddMod.Location = new System.Drawing.Point(12, 383);
            this.AddMod.Name = "AddMod";
            this.AddMod.Size = new System.Drawing.Size(89, 29);
            this.AddMod.TabIndex = 7;
            this.AddMod.Text = "Add";
            this.AddMod.UseVisualStyleBackColor = true;
            this.AddMod.Click += new System.EventHandler(this.AddMod_Click);
            // 
            // RemMod
            // 
            this.RemMod.Location = new System.Drawing.Point(107, 383);
            this.RemMod.Name = "RemMod";
            this.RemMod.Size = new System.Drawing.Size(89, 29);
            this.RemMod.TabIndex = 8;
            this.RemMod.Text = "Rem";
            this.RemMod.UseVisualStyleBackColor = true;
            this.RemMod.Click += new System.EventHandler(this.RemMod_Click);
            // 
            // Up
            // 
            this.Up.Location = new System.Drawing.Point(368, 383);
            this.Up.Name = "Up";
            this.Up.Size = new System.Drawing.Size(89, 29);
            this.Up.TabIndex = 9;
            this.Up.Text = "Up";
            this.Up.UseVisualStyleBackColor = true;
            this.Up.Click += new System.EventHandler(this.Up_Click);
            // 
            // Down
            // 
            this.Down.Location = new System.Drawing.Point(463, 383);
            this.Down.Name = "Down";
            this.Down.Size = new System.Drawing.Size(89, 29);
            this.Down.TabIndex = 10;
            this.Down.Text = "Down";
            this.Down.UseVisualStyleBackColor = true;
            // 
            // SaveModsList
            // 
            this.SaveModsList.Enabled = false;
            this.SaveModsList.Location = new System.Drawing.Point(197, 383);
            this.SaveModsList.Name = "SaveModsList";
            this.SaveModsList.Size = new System.Drawing.Size(89, 29);
            this.SaveModsList.TabIndex = 11;
            this.SaveModsList.Text = "Save";
            this.SaveModsList.UseVisualStyleBackColor = true;
            this.SaveModsList.Click += new System.EventHandler(this.SaveModsList_Click);
            // 
            // ClearListButton
            // 
            this.ClearListButton.Location = new System.Drawing.Point(292, 383);
            this.ClearListButton.Name = "ClearListButton";
            this.ClearListButton.Size = new System.Drawing.Size(70, 29);
            this.ClearListButton.TabIndex = 12;
            this.ClearListButton.Text = "Clear";
            this.ClearListButton.UseVisualStyleBackColor = true;
            this.ClearListButton.Click += new System.EventHandler(this.ClearListButton_Click);
            // 
            // AddPort
            // 
            this.AddPort.Location = new System.Drawing.Point(726, 377);
            this.AddPort.Name = "AddPort";
            this.AddPort.Size = new System.Drawing.Size(115, 41);
            this.AddPort.TabIndex = 13;
            this.AddPort.Text = "Add";
            this.AddPort.UseVisualStyleBackColor = true;
            this.AddPort.Click += new System.EventHandler(this.AddPort_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.settingsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1212, 28);
            this.menuStrip1.TabIndex = 14;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new System.Drawing.Size(76, 24);
            this.settingsToolStripMenuItem.Text = "Settings";
            this.settingsToolStripMenuItem.Click += new System.EventHandler(this.settingsToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1212, 465);
            this.Controls.Add(this.AddPort);
            this.Controls.Add(this.ClearListButton);
            this.Controls.Add(this.SaveModsList);
            this.Controls.Add(this.Down);
            this.Controls.Add(this.Up);
            this.Controls.Add(this.RemMod);
            this.Controls.Add(this.AddMod);
            this.Controls.Add(this.StartButton);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ListWads);
            this.Controls.Add(this.listMods);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listMods;
        private System.Windows.Forms.ListBox ListWads;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button StartButton;
        private System.Windows.Forms.Button AddMod;
        private System.Windows.Forms.Button RemMod;
        private System.Windows.Forms.Button Up;
        private System.Windows.Forms.Button Down;
        private System.Windows.Forms.Button SaveModsList;
        private System.Windows.Forms.Button ClearListButton;
        private System.Windows.Forms.Button AddPort;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
    }
}

