using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace haiandro
{
	public partial class Game_Duo : Form
	{
		public Game_Duo(string P1,string P2)
		{
			InitializeComponent();
			Player1_Name.Text = P1;
            Player2_Name.Text = P2;
			Start_Label2.Text = $"全　{Properties.Settings.Default.set}";

            Display_num(true);
		}

		private void Display_num(bool pos)
		{
			Num dis = new Num();
			//true
			if (pos)
			{
				flowLayoutPanel1.Controls.Clear();
				foreach (char item in "382")
				{
					PictureBox pic = new PictureBox
					{
						SizeMode = PictureBoxSizeMode.AutoSize,
						Margin = new Padding(2, 0, 2, 0)
					};

					pic.Image = dis.Display(item);

					flowLayoutPanel1.Controls.Add(pic);
				}
			}

			//false
			if (!pos)
			{
				flowLayoutPanel2.Controls.Clear();
				foreach (char item in "382")
				{
					PictureBox pic = new PictureBox
					{
						SizeMode = PictureBoxSizeMode.AutoSize,
						Margin = new Padding(2, 0, 2, 0)
					};

					pic.Image = dis.Display(item);

					flowLayoutPanel2.Controls.Add(pic);
				}
			}
			
		}
	}

	public class Num
    {
        public Image? Display(char num)
        {
            switch (num)
            {
				case '0':
					return Properties.Resources._0;
				case '1':
					return Properties.Resources._1;
				case '2':
					return Properties.Resources._2;
				case '3':
					return Properties.Resources._3;
				case '4':
					return Properties.Resources._4;
				case '5':
					return Properties.Resources._5;
				case '6':
					return Properties.Resources._6;
				case '7':
					return Properties.Resources._7;
				case '8':
					return Properties.Resources._8;
				case '9':
					return Properties.Resources._9;
				default: return null;
            }
        }
    }
}
