using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MahjongAndWords
{
    public partial class StartForm: Form
    {
        public StartForm()
        {
            InitializeComponent();
        }

        private void btn_Rules_Click(object sender, EventArgs e)
        {
            RulesForm rulesForm = new RulesForm(); // создаём форму с настройками игры
            rulesForm.Owner = this; // делаем владельца второй формы - эту форму
            Hide(); // скрываем текущую форму
            rulesForm.Show(); // показываем форму с настройками игры в режиме диалога
        }

        private void Btn_Exit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_Play_Click(object sender, EventArgs e)
        {
            GameForm gameForm = new GameForm(); // создаём форму с настройками игры
            gameForm.Owner = this; // делаем владельца второй формы - эту форму
            Hide(); // скрываем текущую форму
            gameForm.Show(); // показываем форму с настройками игры в режиме диалога
        }
    }
}
