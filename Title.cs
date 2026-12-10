using Microsoft.VisualBasic.Logging;
using System.Diagnostics;

namespace haiandro
{
	public partial class Title : Form
	{

		public Title()
		{
			InitializeComponent();
			Warning_label.Visible = false;
		}

		private void Link_Click(object sender, LinkLabelLinkClickedEventArgs e)
		{
			// 実行ファイルと同じ階層にあるファイルのパスを取得
			string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "acknowledgments.rtf");
			if (File.Exists(filePath))
			{
				try
				{
					// .NET Core / .NET 5以降では UseShellExecute = true の指定が必須です
					Process.Start(new ProcessStartInfo
					{
						FileName = filePath,
						UseShellExecute = true
					});
				}
				catch (Exception ex)
				{
					MessageBox.Show($"ファイルを開けませんでした。\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			else
			{
				MessageBox.Show("ライセンスファイルが見つかりません。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void Info_Link(object sender, EventArgs e)
		{
			Info_Label.Text = "ライセンス情報を見ることができます";
		}
		
		private void Button_Hover(object sender, EventArgs e)
		{
			if (sender is Control control)
			{
				// デザイナーで設定した (Name) を取得
				string controlName = control.Name;
				switch (controlName)
				{
					case "Pic_start":
						Info_Label.Text = "一人でプレイします";
						Pic_start.Image = Properties.Resources.Solo_hover;
						break;

					case "Pic_Duo":
						Info_Label.Text = "二人でプレイします";
						Pic_Duo.Image = Properties.Resources.Duo_hover;
						break;

					case "Pic_endless":
						Info_Label.Text = "はずれるまで無限に続きます";
						Pic_endless.Image = Properties.Resources.Endless_hover;
						break;

					case "Pic_History":
						Info_Label.Text = "これまでプレイした履歴が見れます";
						Pic_History.Image = Properties.Resources.History_hover;
						break;

					case "Pic_Setting":
                        Info_Label.Text = "ゲーム設定や試合数を変更できます";
						Pic_Setting.Image = Properties.Resources.Setting_hover;
						break;

					case "Pic_Tutorial":
                        Info_Label.Text = "本アプリの遊び方が見れます（ブラウザが立ち上がります）";
						Pic_Tutorial.Image = Properties.Resources.Tutorial_Hover;
						break;
                }
			}
		}

		private void Button_Leave(object sender, EventArgs e)
		{
			if (sender is Control control)
			{
				// デザイナーで設定した (Name) を取得
				string controlName = control.Name;
				switch (controlName)
				{
					case "Pic_start":
						Pic_start.Image = Properties.Resources.Solo;
						break;

					case "Pic_Duo":
						Pic_Duo.Image = Properties.Resources.Duo;
						break;

					case "Pic_endless":
						Pic_endless.Image = Properties.Resources.Endless;
						break;

					case "Pic_History":
						Pic_History.Image = Properties.Resources.History;
						break;

					case "Pic_Setting":
						Pic_Setting.Image = Properties.Resources.Setting_Title;
						break;

                    case "Pic_Tutorial":
                        Pic_Tutorial.Image = Properties.Resources.Tutorial;
                        break;
                }
			}
		}

		private void Button_click(object sender, EventArgs e)
		{
			if (sender is Control control)
			{
				// デザイナーで設定した (Name) を取得
				string controlName = control.Name;

				this.Hide();
				switch (controlName)
				{
					case "Pic_start":
						using (var Game_window = new Game(false))
						{
							Game_window.ShowDialog();
						}

						if (Properties.Settings.Default.Warning_text)
						{
							Warning_label.Visible = true;
						}
						else
						{
							Warning_label.Visible = false;
						}
						break;

					case "Pic_Duo":
                        /*
						using (var name_window = new Textinput())
						{
							name_window.ShowDialog();
						}*/


                        using (var game = new Game_Duo("俺1さん", "私2さん"))
                        {
                            game.ShowDialog();
                        }
                        break;

					case "Pic_endless":
						using (var Game_window = new Game(true))
						{
							Game_window.ShowDialog();
						}

						if (Properties.Settings.Default.Warning_text)
						{
							Warning_label.Visible = true;
						}
						else
						{
							Warning_label.Visible = false;
						}
						break;

					case "Pic_History":
						using (var History = new History())
						{
							History.ShowDialog();
						}
						break;

					case "Pic_Setting":
                        using (var Setting_window = new Setting())
                        {
                            Setting_window.ShowDialog();
                        }
						break;

					case "Pic_Tutorial":
                        string url = "https://hiro2453.github.io/HAL_Docs/hajime"; // アクセスしたいURL

                        try
                        {
                            // 既定のブラウザでURLを開く
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = url,
                                UseShellExecute = true
                            });
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("ブラウザを開けませんでした: " + ex.Message);
                        }
                        break;
                }

				this.Show();
			}
		}
	}
}
