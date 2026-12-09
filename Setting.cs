using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace haiandro
{
    public partial class Setting : Form
    {
        public Setting()
        {
            InitializeComponent();
            A_check.Checked = Properties.Settings.Default.A_Strong ? true : false;
            Radio_Deck.Checked = Properties.Settings.Default.Deck_option ? true : false;
            Radio_CardCount.Checked = Properties.Settings.Default.Card_ALLCount ? true : false;
            Radio_Point.Checked = Properties.Settings.Default.Point_option ? true : false;
            Game_Radio_change(this, EventArgs.Empty);
            numericUpDown1.Value = Properties.Settings.Default.set;
            ValueChanged(this, EventArgs.Empty);
        }

        private void Mouse_Enter(object sender, EventArgs e)
        {
            if (sender is Control control)
            {
                string controlName = control.Name;
                switch (controlName)
                {
                    case "A_check":
                        StatusLabel.Text = "Aを最強にするか最弱にするかの設定です";
                        break;

                    case "Radio_Deck":
                        StatusLabel.Text = "デック基準で試合数を決定します";
                        break;

                    case "Radio_CardCount":
                        StatusLabel.Text = "何枚カードを使うかで試合数を決定します";
                        break;

                    case "Radio_Point":
                        StatusLabel.Text = "何ポイント達成でゲームを終えるか決定します";
                        break;

                    case "Setting":
                        StatusLabel.Text = "ここに説明が表示されます";
                        break;
                }
            }
        }

        private void A_change(object sender, EventArgs e)
        {
            if (A_check.Checked)
            {
                A_pic.Image = Properties.Resources.Rei2;
            }
            else
            {
                A_pic.Image = Properties.Resources.rei1;
            }
        }

        private void Game_Radio_change(object sender, EventArgs e)
        {
            label1.Text = "合計試合数";

            if (Radio_CardCount.Checked)
            {
                Properties.Settings.Default.Card_ALLCount = true;
                Properties.Settings.Default.Deck_option = false;
                Properties.Settings.Default.Point_option = false;
                Game_battle_info.Text = "※1-500以内で設定可能";
                Radio_Deck.Checked = false;
                Radio_Point.Checked= false;
                numericUpDown1.Maximum = 500;
                numericUpDown1.Increment = 5;
                numericUpDown1.Minimum = 1;
                numericUpDown1.Value = Properties.Settings.Default.set;
                ValueChanged(this, EventArgs.Empty);
                return;
            }

            if (Radio_Deck.Checked)
            {
                Properties.Settings.Default.Card_ALLCount = false;
                Properties.Settings.Default.Point_option = false;
                Properties.Settings.Default.Deck_option = true;
                Game_battle_info.Text = "※1-15以内で設定可能\n※1デック = 50試合";
                Radio_CardCount.Checked = false;
                Radio_Point.Checked = false;
                numericUpDown1.Maximum = 15;
                numericUpDown1.Increment = 1;
                numericUpDown1.Minimum = 1;
                numericUpDown1.Value = Properties.Settings.Default.set;
                ValueChanged(this, EventArgs.Empty);
                return;
            }

            if (Radio_Point.Checked)
            {
                Properties.Settings.Default.Point_option = true;
                Properties.Settings.Default.Card_ALLCount = false;
                Properties.Settings.Default.Deck_option = false;
                Game_battle_info.Text = "※1-300以内で設定可能";
                Radio_CardCount.Checked = false;
                Radio_Deck.Checked = false;
                numericUpDown1.Maximum = 300;
                numericUpDown1.Increment = 1;
                numericUpDown1.Minimum= 1;
                numericUpDown1.Value = Properties.Settings.Default.set;
                label1.Text = "達成pt数";
                ValueChanged (this, EventArgs.Empty);
                return;
            }
        }
        private void ValueChanged(object sender, EventArgs e)
        {
            if (Radio_Deck.Checked)
            {
                All_battle_Count.Text = (numericUpDown1.Value * 50).ToString();
            }

            if (Radio_CardCount.Checked)
            {
                All_battle_Count.Text = (numericUpDown1.Value).ToString();
            }

            if (Radio_Point.Checked)
            {
                All_battle_Count.Text = (numericUpDown1.Value).ToString();
            }
            Properties.Settings.Default.set = (int)numericUpDown1.Value;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.Save();
            MessageBox.Show("保存しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.FormClosing -= Exit_Check;
            this.Close();
        }

        private void Exit_Check(object sender, FormClosingEventArgs e)
        {
            
            DialogResult check = MessageBox.Show(this,"変更が保存されていない可能性があります！\n本当に設定画面を閉じますか？", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (check == DialogResult.No)
            {
                e.Cancel = true;
            }

            //MessageBox.Show("変更内容が破棄されました","保存せずに終了",MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}