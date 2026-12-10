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
        //プレイヤーの得点
        int player1_pt = 0;
        int player2_pt = 0;
        //どのプレイヤー番？
        bool player1 = false;
        bool player2 = false;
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
			dbPath = Path.Combine(folderPath, $"d{Data_id + 1}.db");

			if (File.Exists(dbPath))
			{
				File.Delete(dbPath);
			}

			connectionString = $"Data Source={dbPath}";
			using (var connection = new SqliteConnection(connectionString))
			{
				connection.Open();

                //2.SQL文
                var sql = @"CREATE TABLE battledetail (
						id INTEGER NOT NULL,
						playerName TEXT NOT NULL,
						guess TEXT NOT NULL,
						LeftCard TEXT NOT NULL,
						RightCard TEXT NOT NULL,
						result TEXT NOT NULL,
						SelectTime TEXT NOT NULL
						);";

                //3.テーブル作成
                using var command2 = new SqliteCommand(sql, connection);
				command2.ExecuteNonQuery();
			}
            #endregion

            InitializeComponent();
            Player1_Name.Text = P1;
			Player2_Name.Text = P2;
            Start_Label2.Text = $"全{Properties.Settings.Default.set}回";
			Ready();
		}
		private async void Ready()
		{
			tableLayoutPanel4.Visible = true;
			tableLayoutPanel3.Visible = false;
			Action_table.Visible = false;
			await Task.Delay(2000);

            Start_Label1.Text = Start_Label2.Text;
            int start_p = RandomNumberGenerator.GetInt32(2);
			if (start_p==0)
			{
                player1 = true;
				Start_Label2.Text = $"最初は{Player1_Name.Text}の番です";
			}
			else
			{
				player2 = true;
				Start_Label2.Text = $"最初は{Player2_Name.Text}の番です";
			}

            await Task.Delay(3000);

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
            Battle_Count_label.Text = now_battle.ToString();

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

            while (Width > 5)
            {
                Width -= 10;
                await Task.Delay(15);
                Right_Card.Size = new Size(Width, 220);
            }

            string image_name = d.Card_kure();
            Console.WriteLine(image_name);
            Image? img = Properties.Resources.ResourceManager.GetObject(image_name) as Image;
            Right_Card.Image = img;

            while (Width < 150)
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
                    case "High": 
                        High = true;
                        High_button.Enabled = false;
                        Low_button.Visible = false;
                        break;
                    case "Low": 
                        Low = true;
                        Low_button.Enabled = false;
                        Low_button.Visible = false;
                        break;
                }
                battle();
            }
        }
        #endregion

        #region 勝負する処理
        private async void battle()
        {
            //色々な処理
            Answer = true;
            Timer_table.Visible = false;
            Select_Time.Enabled = false;
            Action_label.Visible= false;

            await Task.Delay(1000);

            //トランプをめくるアニメーション
            int Width = 150;

            while (Width > 5)
            {
                Width -= 10;
                await Task.Delay(15);
                Right_Card.Size = new Size(Width, 220);
            }
            string image_name = d.Card_kure();
            Image? img = Properties.Resources.ResourceManager.GetObject(image_name) as Image;

            if (img == null)
            {
                // 画像が取得できなかった場合、何が渡されたかメッセージボックスやデバッグ出力で知らせる
                MessageBox.Show($"画像が見つかりません: 「{image_name}」");
            }
            else
            {
                Right_Card.Image = img;
            }

            Right_Card.Image = img;

            while (Width < 150)
            {
                Width += 10;
                await Task.Delay(15);
                Right_Card.Size = new Size(Width, 220);
            }

            card_num2.Text = d.What_number();

            //引き分けかの判定
            if (int.Parse(card_num1.Text) == int.Parse(card_num2.Text))
            {
                await Result_display('d');
            }
            else
            {
                //Highを選んだ時の処理
                if (High == true)
                {
                    if (int.Parse(card_num1.Text) < int.Parse(card_num2.Text))
                    {
                        Console.WriteLine($"[デバック]あなたの勝ちです");
                        await Result_display('w');
                    }
                    else
                    {
                        Console.WriteLine($"[デバック]あなたの負けです");
                        await Result_display('l');
                    }
                }

                //Lowを選んだ時の処理
                if (Low == true)
                {
                    if (int.Parse(card_num1.Text) > int.Parse(card_num2.Text))
                    {
                        Console.WriteLine($"[デバック]あなたの勝ちです");
                        await Result_display('w');
                    }
                    else
                    {
                        Console.WriteLine($"[デバック]あなたの負けです");
                        await Result_display('l');
                    }
                }
            }
            if (Form_end)
            {
                //ウィンドウが閉じられたら処理を実行しないように
                Console.WriteLine("ウィンドウ閉じられたからもう処理を行わないよ");
                return;
            }
            string folderPath = Path.Combine(Application.StartupPath, "Data");
            var dbPath = Path.Combine(folderPath, $"d{Data_id + 1}.db");
            var connectionString = $"Data Source={dbPath}";
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var sql = "INSERT INTO battledetail (id,playerName,guess,LeftCard,RightCard,result,SelectTime) VALUES (@id, @playerName, @guess, @LeftCard, @RightCard, @result, @SelectTime)";
                using var command = new SqliteCommand(sql, connection);

                command.Parameters.AddWithValue("@id", int.Parse(Battle_Count_label.Text));
                if (player1)
                {
                    command.Parameters.AddWithValue("@playerName", $"{Player1_Name.Text}");
                }
                else
                {
                    command.Parameters.AddWithValue("@playerName", $"{Player2_Name.Text}");
                }

                if (timeup)
                {
                    command.Parameters.AddWithValue("@guess", "未選択");
                }
                else
                {
                    command.Parameters.AddWithValue("@guess", controlName);
                }

                command.Parameters.AddWithValue("@LeftCard", int.Parse(card_num1.Text));
                command.Parameters.AddWithValue("@RightCard", int.Parse(card_num2.Text));

                if (win)
                {
                    command.Parameters.AddWithValue("@result", "勝ち");
                }
                if (lose)
                {
                    command.Parameters.AddWithValue("@result", "負け");
                }
                if (drow)
                {
                    command.Parameters.AddWithValue("@result", "ひきわけ");
                }

                if (timeup)
                {
                    command.Parameters.AddWithValue("@SelectTime", "時間切れ");
                }
                else
                {
                    string text = Time_down.ToString("00");
                    string display = text.Insert(text.Length - 1, "."); // 結果: "3.9" （Time=5 なら "0.5"）
                    command.Parameters.AddWithValue("@SelectTime", display.ToString());
                }


                command.ExecuteNonQuery();
            }


            await Task.Delay(1000);

            if (point)
            {
                if (player1_pt == Properties.Settings.Default.set || player2_pt == Properties.Settings.Default.set)
                {
                    await Game_end();
                    return;
                }
            }

            if (int.Parse(Battle_Count_label.Text) == battle_Count)
            {
                await Game_end();
                return;
            }

            await Move_card(Right_Card.Image);
            Start();
        }
        #endregion

        private async Task Game_end()
        {
            Action_table.Visible = true;
            High_button.Visible = false;
            Low_button.Visible = false;
            Action_label.Text = "試合終了";

            await Task.Delay(1000);

            if (Form_end)
            {
                //ウィンドウが閉じられたら処理を実行しないように
                Console.WriteLine("ウィンドウ閉じられたからもう処理を行わないよ");
                return;
            }
            //データベース接続
            string dbPath = Path.Combine(Application.StartupPath, "History.db");
            var connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = $"{dbPath}",
                Password = $"{pass}" // ここに好きな鍵を設定
            }.ToString();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                //変数用意
                string sql;
                int id = 0;

                //id列にいくつ行が何個あるかカウント
                sql = "SELECT COUNT(id) FROM battlesduo";

                using var command2 = new SqliteCommand(sql, connection);
                using var reader = command2.ExecuteReader();

                while (reader.Read())
                {
                    id = reader.GetInt32(0);
                }

                //データベース処理
                sql = "INSERT INTO battlesolo (id, player1, player2, winer, battletime, playdate, mode) VALUES (@id, @player1, @player2, @winer, @battletime, @playdate, @mode)";
                using var command = new SqliteCommand(sql, connection);

                string today = DateTime.Now.ToString("yyyy-MM-dd");

                command.Parameters.Clear();
                command.Parameters.AddWithValue("@id", id + 1);
                command.Parameters.AddWithValue("@player1", Player1_Name.Text);
                command.Parameters.AddWithValue("@player2", Player2_Name.Text);

                if (point)
                {
                    command.Parameters.AddWithValue("@mode","ポイント");
                }
                else
                {
                    command.Parameters.AddWithValue("@mode", "通常プレイ");
                }

                command.Parameters.AddWithValue("@set", Properties.Settings.Default.set);
                command.Parameters.AddWithValue("@playdate", today);

                command.ExecuteNonQuery();

                if (point)
                {
                    MessageBox.Show($"指定したポイントに達しました。\n保存日時：{today}\n\nOKを押すとタイトル画面に戻ります。", "試合終了", MessageBoxButtons.OK, MessageBoxIcon.None);
                }
                else
                {
                    MessageBox.Show($"試合終了。お疲れさまでした。\n保存日時：{today}\n\nOKを押すとタイトル画面に戻ります。", "結果発表", MessageBoxButtons.OK, MessageBoxIcon.None);
                }
            }

            SqliteConnection.ClearAllPools();//SQLがファイルを手放してくれる
            GD.HashSave(dbPath);

            Properties.Settings.Default.ID++;
            Properties.Settings.Default.Save();
            End_Game = true;
            this.Close();
            return;
        }

        #region 「あたり」「はずれ」「ドロー」を表示する処理
        private async Task Result_display(char Check)
        {
            Result_Table.Visible = true;
            Result_Table.BringToFront();


            switch (Check)
            {
                case 'w':
                    Result_img.Image = Properties.Resources.WIN;
                    win = true;
                    player1_pt = player1_pt + 1;
                    break;
                case 'l':
                    Result_img.Image = Properties.Resources.LOSE;
                    lose = true;
                    break;
                case 'd':
                    Result_img.Image = Properties.Resources.DRAW;
                    drow = true;
                    break;
            }
            Result_img.Visible = true;
            Result_img.Size = new Size(120, 0);
            int Width = 0;

            while (Result_img.Size.Height < 55)
            {
                Width += 5;
                await Task.Delay(30);
                Result_img.Size = new Size(120, Width);
            }

            await Task.Delay(2000);

            while (Result_img.Size.Height > 0)
            {
                Width -= 5;
                await Task.Delay(30);
                Result_img.Size = new Size(120, Width);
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
			var dbPath = Path.Combine(folderPath, $"d{Data_id + 1}.db");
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
