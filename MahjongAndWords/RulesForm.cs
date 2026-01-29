using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MahjongAndWords
{
    public partial class RulesForm: Form
    {
        public RulesForm()
        {
            InitializeComponent();
        }

        private void RulesForm_Load(object sender, EventArgs e)
        {
            lbl_RulesInfo.Text = "Отгадывайте и составляйте слова, формируя их из двух свободных плиток. " +
                "Плитка свободна, если не закрыта сверху, слева и справа. " +
                "Загаданные слова - нарицательные существительные. " +
                "Свободные плитки выглядят ярче других. " +
                "Обычно слова заданы в единственном числе. " +
                "В редких случаях используется множественное число, если для слова недопустима форма единственного числа.";
        }

        private void RulesForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Owner.Show(); // показываем владельца этой формы (форму главного меню)
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            StartForm startForm = new StartForm(); // создаём форму с настройками игры
            startForm.Owner = this; // делаем владельца второй формы - эту форму
            Hide(); // скрываем текущую форму
            startForm.Show(); // показываем форму с настройками игры в режиме диалога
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
