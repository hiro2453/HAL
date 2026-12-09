using haiandro.Properties;
using Microsoft.Data.Sqlite;
using Microsoft.ML.Data;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace haiandro
{

    public partial class Game_Duo : Form
	{
		//ウィンドウを閉じたかの確認用
		bool Form_end = false;
		bool End_Game = false;
		//ポイント制
		bool point = false;
		//Aが最強かの真偽
		bool A_strong = Properties.Settings.Default.A_Strong;
		int battle_Count = 0;
		int now_battle = 0;
		bool Answer = false;
		bool High = false;
		bool Low = false;
		int Data_id = 0;
		string controlName = "";
		bool win = false;
		bool lose = false;
		bool drow = false;
		bool timeup = false;
		bool Endless = false;
		int card_count = 0;
		int Time_down = 50;
		int Ready_time = 3;
		string pass = "test";
		GameData GD = new GameData();
		public Game_Duo(string P1, string P2)
		{
			Properties.Settings.Default.Warning_text = false;
			point = Properties.Settings.Default.Point_option ? true : false;

			#region IDを確定させるためのSQL
			// 1. フォルダを指定 -> ファイル名確定 ->SQLiteにdbファイルを指定 -> 接続
			string folderPath = Path.Combine(Application.StartupPath, "Data");
			string dbPath = Path.Combine(Application.StartupPath, "History.db");
			var connectionString = new SqliteConnectionStringBuilder
			{
				DataSource = $"{dbPath}",
				Password = $"{pass}" // ここに好きな鍵を設定
			}.ToString();
			using (var connection = new SqliteConnection(connectionString))
			{
				connection.Open();

				//2.SQL文
				var sql = "SELECT COUNT(id) FROM battleduo";

				//3.SQL文を実行
				using var command = new SqliteCommand(sql, connection);
				using var reader = command.ExecuteReader();

				//4.出力された列データをひとつずつ読み込み
				while (reader.Read())
				{
					Data_id = reader.GetInt32(0);
				}
			}

			#endregion

			#region 試合の詳細を記録するためのSQL
			//1.試合データ作成
			dbPath = Path.Combine(folderPath, $"{Data_id + 1}.db");

			if (File.Exists(dbPath))
			{
				File.Delete(dbPath);
			}

			connectionString = $"Data Source={dbPath}";
			using (var connection = new SqliteConnection(connectionString))
			{
				connection.Open();

				//2.SQL文
				var sql = @"CREATE TABLE Battle_detail (
						bc	INTEGER NOT NULL,
						Guess	TEXT NOT NULL,
						Result	TEXT NOT NULL,
						Left_Card	INTEGER NOT NULL,
						Right_Card	INTEGER NOT NULL,
						select_time	TEXT NOT NULL
					);";

				//3.テーブル作成
				using var command2 = new SqliteCommand(sql, connection);
				command2.ExecuteNonQuery();
			}

			#endregion

			/*
			if (WaveOut.DeviceCount <= 0)
			{
				MessageBox.Show("出力可能なオーディオデバイスが見つからなかったため、音声なしで進行します", "出力できるオーディオデバイスが不明", MessageBoxButtons.OK, MessageBoxIcon.Error);
				this.Close();
				return;
			}*/

			/*
			// リソース（byte[]）をメモリストリーム経由で読み込む
			// ※WAVファイルの場合は WaveFileReader、MP3の場合は Mp3FileReader を使用
			_reader = new Mp3FileReader(Properties.Resources.Ready_sound);
			_player = new WasapiPlayerBuilder().Build();
			_player.Init(_reader);

			
			_player.Play();
			Player1_Name.Text = P1;
			Player2_Name.Text = P2;
			Start_Label2.Text = $"全{Properties.Settings.Default.set}回";

			// 再生が終わった（またはStopされた）ときに呼ばれる処理を登録
			_player.PlaybackStopped += (sender, e) =>
			{
				// 再生終了後に実行したい処理（例：リソースの片付けや次の処理）
				_player?.Dispose();
				_reader?.Dispose();
				_player = null;
				_reader = null;

				Ready();
			};*/
			InitializeComponent();
            Ready();
		}
		private async void Ready()
		{
			tableLayoutPanel3.Visible = true;
			Action_table.Visible = true;
			tableLayoutPanel4.Visible = false;
			label3.Visible = false;
			label4.Text = "3";
			Ready_Time.Enabled = true;
		}

		private async void Start()
		{
			label3.Visible = true;

			if (Form_end)
			{
				//ウィンドウが閉じられたら処理を実行しないように
				Console.WriteLine("ウィンドウ閉じられたからもう処理を行わないよ");
				return;
			}

			card_count = int.Parse(d.What_AllCard());
			if (card_count == 0)
			{
				d.Shuffle();
				Console.WriteLine("[デバッグ] > カードが無くなったため、追加で補完しました");
			}

			now_battle++;
			win = false;
			lose = false;
			drow = false;
			High = false;
			Low = false;
			timeup = false;
			Answer = false;
			countdown();

            if (Properties.Settings.Default.Deck_option)
            {
                battle_Count = Properties.Settings.Default.set * 50;
            }
            if (Properties.Settings.Default.Card_ALLCount)
            {
                battle_Count = Properties.Settings.Default.set;
            }
			label6.Text = $"{(battle_Count-now_battle)}";
            this.Text = $"ハイアンドロー　二人プレイ　{now_battle.ToString()}{battle_Count.ToString()}";
		}

        #region カウントダウン処理
        private async void countdown()
        {
            Timer_table.Visible = true;
            Action_table.Visible = true;
            progressBar1.Value = 0;
            Time_down = 50;
            card_num2.Text = "？";
            Action_label.Text = "どっち？";
            string value = progressBar1.Value.ToString();
            char[] test = value.ToCharArray();
            card_num1.Text = d.What_number();
            Select_Time.Enabled = true;

			while (!timeup)
			{
				//待機させないと応答なし判定になる
				await Task.Delay(10);
				if (Answer)
				{
					return;
				}
			}

            if (Form_end)
            {
                //ウィンドウが閉じられたら処理を実行しないように
                Console.WriteLine("ウィンドウ閉じられたからもう処理を行わないよ");
                return;
            }

            label4.Text = "0.0";
            progressBar1.Visible = false;
            Action_label.Text = "時間切れ";
            Action_table.Visible = false;
            timeup = true;

            await Task.Delay(1000);
            await Card_rool();
            return;
        }
        #endregion

        #region トランプをめくるアニメーション
        private async Task Card_rool()
        {
            //トランプをめくるアニメーション
            int Width = 150;

            while (Right_Card.Size.Width > 5)
            {
                Width -= 10;
                await Task.Delay(15);
                Right_Card.Size = new Size(Width, 220);
            }

            string image_name = d.Card_kure();
            Console.WriteLine(image_name);
            Image? img = Properties.Resources.ResourceManager.GetObject(image_name) as Image;
            Right_Card.Image = img;

            while (Right_Card.Size.Width < 150)
            {
                Width += 10;
                await Task.Delay(15);
                Right_Card.Size = new Size(Width, 220);
            }

            card_num2.Text = d.What_number();
            await Task.Delay(3000);
            await Move_card(Right_Card.Image);
			
            if (int.Parse(label6.Text) == 0)
            {
                //await Game_end();
                return;
            }
			
            Start();
        }
        #endregion

		/*
        private async Task Game_end()
        {
            Action_label.Visible = true;
            Action_label.Text = "試合終了！";
            await Task.Delay(1000);

            //データベース接続
            string folderPath = Path.Combine(Application.StartupPath, "Data");
            string dbPath = Path.Combine(folderPath, "History.db");
            var connectionString = $"Data Source={dbPath};{pass}";
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                //変数用意
                string sql;
                int id = 0;

                //id列にいくつ行が何個あるかカウント
                sql = "SELECT COUNT(id) FROM Battle_History";

                using var command2 = new SqliteCommand(sql, connection);
                using var reader = command2.ExecuteReader();

                while (reader.Read())
                {
                    id = reader.GetInt32(0);
                }

                //データベース処理
                sql = "INSERT INTO Battle_History (id, point, mode, battle_set, date) VALUES (@id, @point, @mode, @set, @date)";
                using var command = new SqliteCommand(sql, connection);

                string today = DateTime.Now.ToString("yyyy-MM-dd");

                command.Parameters.Clear();
                command.Parameters.AddWithValue("@id", id + 1);
                command.Parameters.AddWithValue("@point", int.Parse(Point_label.Text));

                if (!Endless)
                {
                    command.Parameters.AddWithValue("@mode", "シングルプレイ");
                }
                else
                {
                    command.Parameters.AddWithValue("@mode", "エンドレス");
                }

                command.Parameters.AddWithValue("@set", Properties.Settings.Default.set);
                command.Parameters.AddWithValue("@date", today);

                command.ExecuteNonQuery();

                if (!Endless)
                {
                    MessageBox.Show($"試合終了。お疲れさまでした。\n\nポイント：{Point_label.Text}\n保存日時：{today}\n\nOKを押すとタイトル画面に戻ります。", "結果発表", MessageBoxButtons.OK, MessageBoxIcon.None);
                }
                else
                {
                    MessageBox.Show($"予想が外れたため終了です。\n\nポイント：{Point_label.Text}\n保存日時：{today}\n\nOKを押すとタイトル画面に戻ります。", "結果発表", MessageBoxButtons.OK, MessageBoxIcon.None);
                }
            }

            Properties.Settings.Default.ID++;
            Properties.Settings.Default.Save();
            End_Game = true;
            this.Close();
            return;
        }*/

        #region 右のカードを左に移動する処理
        private async Task Move_card(Image? img)
        {
            move_pic.Image = img;
            move_pic.Location = new Point(332, 116);
            move_pic.Visible = true;
            Right_Card.Image = Properties.Resources.card_back;
            int x = 332;

            while (move_pic.Location.X > 152)
            {
                x -= 10;
                move_pic.Location = new Point(x, 116);
                await Task.Delay(10);
            }

            Left_Card.Image = img;
            move_pic.Visible = false;

        }
        #endregion

        #region 「High」か「Low」を押した処理
        private void button_Click(object sender, EventArgs e)
        {
            if (sender is Control control)
            {
                // デザイナーで設定した (Name) を取得
                switch (control.Text)
                {
                    case "High": High = true; break;
                    case "Low": Low = true; break;
                }
                //battle();
                Action_label.Text = control.Text;
            }
        }
        #endregion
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

		private void Game_exit(object sender, FormClosingEventArgs e)
		{
			if (End_Game)
			{
				return;
			}
			Form_end = true;
			SqliteConnection.ClearAllPools();//SQLがファイルを手放してくれる
			string folderPath = Path.Combine(Application.StartupPath, "Data");
			var dbPath = Path.Combine(folderPath, $"{Data_id + 1}.db");
			File.Delete(dbPath);
			Properties.Settings.Default.Warning_text = true;
		}

		private void Ready_countdown(object sender, EventArgs e)
		{
			Ready_time--;
			label4.Text = Ready_time.ToString();
			if (Ready_time == 0)
			{
				label4.Text = "スタート！";
			}
			if (Ready_time == -1)
			{
				Ready_Time.Enabled = false;
                d.Shuffle();
                d.Card_kure();
                card_display();
                card_num1.Text = d.What_number();
                Start();
			}
		}

		private void CountDown(object sender, EventArgs e)
		{
			Time_down--;
			string text = Time_down.ToString("00");
			string display = text.Insert(text.Length - 1, "."); // 結果: "3.9" （Time=5 なら "0.5"）
			label4.Text = display;
			progressBar1.Value = 50 - Time_down;
			Console.WriteLine(Time_down);
		}

		#region カードを表示する処理
		private void card_display()
        {
            string image_name = d.Card_kure();
            Image? img = Properties.Resources.ResourceManager.GetObject(image_name) as Image;
            Left_Card.Image = img;
            card_num1.Text = d.What_number();
        }
        #endregion
    }
    public class dd
    {
        public static List<string> deck = new List<string>();
        public static int n { get; set; }
        public static int o { get; set; }
        public static string Mark = "";
        public static string result = "";
        public static void Shuffle()
        {
            Console.OutputEncoding = Encoding.UTF8;
            deck.Clear();

            for (int i = 0; i < Properties.Settings.Default.set; i++)
            {
                List<string> singleDeck = new List<string>();
                string[] suits = { "S", "H", "D", "C" };
                string[] ranks = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13" };

                foreach (var suit in suits)
                {
                    foreach (var rank in ranks)
                    {
                        singleDeck.Add($"{suit}{rank}");
                    }
                }

                deck.AddRange(singleDeck);
                Console.WriteLine($">> {i + 1}個目のデッキ完成");
                Console.WriteLine($">> {deck.Count}");
            }

            n = deck.Count - 1;
            o = deck.Count - 1;
            Console.WriteLine(n);

            for (int i = n; i > 0; i--)
            {
                int j = RandomNumberGenerator.GetInt32(0, i + 1);
                (deck[i], deck[j]) = (deck[j], deck[i]);
            }
        }

        public static string Card_kure()
        {
            string card = deck[n];

            char[] test = card.ToCharArray();
            switch (test[0])
            {
                case 'S':
                    Mark = "spade";
                    break;
                case 'H':
                    Mark = "heart";
                    break;
                case 'D':
                    Mark = "diamond";
                    break;
                case 'C':
                    Mark = "club";
                    break;
            }

            //charをstringに変換
            string Card_info = new string(test);

            //１文字目以降を取得
            result = Card_info.Substring(1);

            n--;

            return $"card_{Mark}_{result}";
        }

        public static string What_AllCard()
        {
            return (o - n).ToString();
        }

        public string What_Mark()
        {
            return Mark;
        }

        public static string What_number()
        {
            return result;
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
