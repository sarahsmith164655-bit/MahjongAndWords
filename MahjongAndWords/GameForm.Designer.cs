namespace MahjongAndWords
{
    partial class GameForm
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
            this.bnt_Hint = new System.Windows.Forms.Button();
            this.btn_End = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // bnt_Hint
            // 
            this.bnt_Hint.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.bnt_Hint.Font = new System.Drawing.Font("Noto Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.bnt_Hint.Location = new System.Drawing.Point(979, 11);
            this.bnt_Hint.Name = "bnt_Hint";
            this.bnt_Hint.Size = new System.Drawing.Size(178, 72);
            this.bnt_Hint.TabIndex = 0;
            this.bnt_Hint.Text = "Подсказка";
            this.bnt_Hint.UseVisualStyleBackColor = false;
            this.bnt_Hint.Click += new System.EventHandler(this.Btn_Hint_Click);
            // 
            // btn_End
            // 
            this.btn_End.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btn_End.Font = new System.Drawing.Font("Noto Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_End.Location = new System.Drawing.Point(13, 13);
            this.btn_End.Name = "btn_End";
            this.btn_End.Size = new System.Drawing.Size(155, 71);
            this.btn_End.TabIndex = 1;
            this.btn_End.Text = "Завершить игру";
            this.btn_End.UseVisualStyleBackColor = false;
            this.btn_End.Click += new System.EventHandler(this.btn_End_Click);
            // 
            // GameForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MahjongAndWords.Properties.Resources.Фон;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1175, 917);
            this.Controls.Add(this.btn_End);
            this.Controls.Add(this.bnt_Hint);
            this.MaximizeBox = false;
            this.Name = "GameForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Слова и Маджонг";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.GameForm_FormClosed);
            this.Load += new System.EventHandler(this.GameForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button bnt_Hint;
        private System.Windows.Forms.Button btn_End;
    }
}