namespace MahjongAndWords
{
    partial class StartForm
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
            this.btn_Play = new System.Windows.Forms.Button();
            this.NameGame = new System.Windows.Forms.Label();
            this.Btn_Exit = new System.Windows.Forms.Button();
            this.btn_Rules = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_Play
            // 
            this.btn_Play.Font = new System.Drawing.Font("Noto Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_Play.Location = new System.Drawing.Point(249, 237);
            this.btn_Play.Name = "btn_Play";
            this.btn_Play.Size = new System.Drawing.Size(377, 62);
            this.btn_Play.TabIndex = 0;
            this.btn_Play.Text = "Играть";
            this.btn_Play.UseVisualStyleBackColor = true;
            this.btn_Play.Click += new System.EventHandler(this.btn_Play_Click);
            // 
            // NameGame
            // 
            this.NameGame.AutoSize = true;
            this.NameGame.Font = new System.Drawing.Font("Noto Serif", 36F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.NameGame.Location = new System.Drawing.Point(202, 118);
            this.NameGame.Name = "NameGame";
            this.NameGame.Size = new System.Drawing.Size(570, 87);
            this.NameGame.TabIndex = 3;
            this.NameGame.Text = "Слова и Маджонг";
            // 
            // Btn_Exit
            // 
            this.Btn_Exit.Font = new System.Drawing.Font("Noto Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Btn_Exit.Location = new System.Drawing.Point(249, 373);
            this.Btn_Exit.Name = "Btn_Exit";
            this.Btn_Exit.Size = new System.Drawing.Size(377, 62);
            this.Btn_Exit.TabIndex = 4;
            this.Btn_Exit.Text = "Выход";
            this.Btn_Exit.UseVisualStyleBackColor = true;
            this.Btn_Exit.Click += new System.EventHandler(this.Btn_Exit_Click);
            // 
            // btn_Rules
            // 
            this.btn_Rules.Font = new System.Drawing.Font("Noto Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_Rules.Location = new System.Drawing.Point(249, 305);
            this.btn_Rules.Name = "btn_Rules";
            this.btn_Rules.Size = new System.Drawing.Size(377, 62);
            this.btn_Rules.TabIndex = 5;
            this.btn_Rules.Text = "Правила игры";
            this.btn_Rules.UseVisualStyleBackColor = true;
            this.btn_Rules.Click += new System.EventHandler(this.btn_Rules_Click);
            // 
            // StartForm
            // 
            this.BackgroundImage = global::MahjongAndWords.Properties.Resources.Фон;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(868, 522);
            this.Controls.Add(this.btn_Rules);
            this.Controls.Add(this.Btn_Exit);
            this.Controls.Add(this.NameGame);
            this.Controls.Add(this.btn_Play);
            this.MaximizeBox = false;
            this.Name = "StartForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Слова и Маджонг";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_Play;
        private System.Windows.Forms.Label NameGame;
        private System.Windows.Forms.Button Btn_Exit;
        private System.Windows.Forms.Button btn_Rules;
    }
}

