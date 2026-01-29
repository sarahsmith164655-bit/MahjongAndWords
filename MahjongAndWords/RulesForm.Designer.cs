namespace MahjongAndWords
{
    partial class RulesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RulesForm));
            this.lbl_Rules = new System.Windows.Forms.Label();
            this.btn_Back = new System.Windows.Forms.Button();
            this.lbl_RulesInfo = new System.Windows.Forms.Label();
            this.btn_Play = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_Rules
            // 
            this.lbl_Rules.AutoSize = true;
            this.lbl_Rules.Font = new System.Drawing.Font("Noto Serif", 36F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbl_Rules.Location = new System.Drawing.Point(246, 42);
            this.lbl_Rules.Name = "lbl_Rules";
            this.lbl_Rules.Size = new System.Drawing.Size(457, 87);
            this.lbl_Rules.TabIndex = 0;
            this.lbl_Rules.Text = "Правила игры";
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btn_Back.Font = new System.Drawing.Font("Noto Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_Back.Location = new System.Drawing.Point(23, 24);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(150, 65);
            this.btn_Back.TabIndex = 2;
            this.btn_Back.Text = "Меню";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // lbl_RulesInfo
            // 
            this.lbl_RulesInfo.Font = new System.Drawing.Font("Noto Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbl_RulesInfo.Location = new System.Drawing.Point(106, 154);
            this.lbl_RulesInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_RulesInfo.Name = "lbl_RulesInfo";
            this.lbl_RulesInfo.Size = new System.Drawing.Size(740, 422);
            this.lbl_RulesInfo.TabIndex = 9;
            this.lbl_RulesInfo.Text = resources.GetString("lbl_RulesInfo.Text");
            this.lbl_RulesInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Play
            // 
            this.btn_Play.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btn_Play.Font = new System.Drawing.Font("Noto Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_Play.Location = new System.Drawing.Point(767, 24);
            this.btn_Play.Name = "btn_Play";
            this.btn_Play.Size = new System.Drawing.Size(150, 65);
            this.btn_Play.TabIndex = 10;
            this.btn_Play.Text = "Играть";
            this.btn_Play.UseVisualStyleBackColor = false;
            this.btn_Play.Click += new System.EventHandler(this.btn_Play_Click);
            // 
            // RulesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MahjongAndWords.Properties.Resources.Фон;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(939, 627);
            this.Controls.Add(this.btn_Play);
            this.Controls.Add(this.lbl_RulesInfo);
            this.Controls.Add(this.btn_Back);
            this.Controls.Add(this.lbl_Rules);
            this.MaximizeBox = false;
            this.Name = "RulesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RulesForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.RulesForm_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Rules;
        private System.Windows.Forms.Button btn_Back;
        private System.Windows.Forms.Label lbl_RulesInfo;
        private System.Windows.Forms.Button btn_Play;
    }
}