using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace haiandro
{
    public partial class Textinput : Form
    {
        public Textinput()
        {
            InitializeComponent();
        }

        private void Text_Change(object sender, EventArgs e)
        {
            if (sender is TextBox btn)
            {
                Console.WriteLine(btn.Name);
                switch (btn.Name)
                {
                    case "Player1_text":

                        Player1.Text = Player1_text.Text;

                        if (Player1.Text == "")
                        {
                            Player1.Text = "プレイヤー1";
                            return;
                        }

                        break;

                    case "Player2_text":

                        Player2.Text = Player2_text.Text;

                        if (Player2.Text == "")
                        {
                            Player2.Text = "プレイヤー2";
                            return;
                        }

                        break;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Enter_Button_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show($"P1 >{Player1_text.Text}\nP2 >{Player2_text.Text}\n\nこの名前でよろしいですか？", "確認", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (DialogResult == DialogResult.Cancel)
            {
                return;
            }

            string p1 = Player1_text.Text;
            string p2 = Player2_text.Text;

            Console.WriteLine($"player1 >{p1}");
            Console.WriteLine($"player2 >{p2}");

            this.Hide();
            using (var game = new Game_Duo(p1, p2))
            {
                game.ShowDialog();
            }

            this.Close();
        }
    }
}
