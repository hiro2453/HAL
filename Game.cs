using haiandro.Properties;
using Microsoft.Data.Sqlite;
using NAudio.Wave;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace haiandro
{
    public partial class Game : Form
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
        string pass = "test";
        GameData GD = new GameData();

        public Game(bool endless)
        {
            Properties.Settings.Default.Warning_text = false;
            point = Properties.Settings.Default.Point_option ? true : false;
            Endless = endless;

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
                var sql = "SELECT COUNT(id) FROM Battle_History";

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

            InitializeComponent();
            Result_Table.Visible = true;

            d.Shuffle();
            card_display();
            card_num1.Text = d.What_number();
            Start();
        }

        #region 勝負開始
        public async void Start()
        {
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
            if (!Endless)
            {
                if (Properties.Settings.Default.Deck_option)
                {
                    battle_Count = Properties.Settings.Default.set * 50;
                }
                if (Properties.Settings.Default.Card_ALLCount)
                {
                    battle_Count = Properties.Settings.Default.set;
                }
                Battle_AllCount_label.Text = battle_Count.ToString();
                battle_Count_label.Text = now_battle.ToString();
            }
            else
            {
                battle_Count_label.Visible = false;
                battle_Slash.Text = "エンドレスモード";
                Battle_AllCount_label.Visible = false;
                battle_kaime.Visible = false;
            }

            if (point)
            {
				battle_Count_label.Visible = false;
				battle_Slash.Text = $"{Properties.Settings.Default.set}";
				Battle_AllCount_label.Visible = false;
				battle_kaime.Text = "ポイント達成で終了";
			}
        }
        #endregion

        #region カウントダウン処理
        private async void countdown()
        {
            Timer_table.Visible = true;
            Action_table.Visible = true;
            progressBar1.Visible = true;
            progressBar1.Value = 0;
            Time_down = 50;
            card_num2.Text = "？";
            Answer_label.Text = "どっち？";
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

            await Task.Delay(100);
            label1.Text = "0.0";
            progressBar1.Visible = false;
            Select_Time.Enabled = false;
            Answer_label.Text = "時間切れ";
            Action_table.Visible = false;

            await Task.Delay(1000);
            await Card_rool();
            return;
        }
        #endregion

        #region カードを表示する処理
        private void card_display()
        {
            string image_name = d.Card_kure();
            Image? img = Properties.Resources.ResourceManager.GetObject(image_name) as Image;
            Left_Card.Image = img;
            string num = d.What_number();
            if (A_strong)
            {
                if (num =="A")
                {
                    card_num1.Text = "13";
                }
            }
            else
            {
                card_num1.Text = d.What_number();
            }
        }
        #endregion

        #region 「High」か「Low」を押した処理
        private void button_Click(object sender, EventArgs e)
        {
            if (sender is Control control)
            {
                // デザイナーで設定した (Name) を取得
                controlName = control.Text;
                Console.WriteLine(controlName);

                switch (controlName)
                {
                    case "High": High = true; break;
                    case "Low": Low = true; break;
                }
                battle();
                Answer_label.Text = controlName;
            }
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
            if (int.Parse(Battle_AllCount_label.Text) == int.Parse(battle_Count_label.Text))
            {
                await Game_end();
                return;
            }
            await Move_card(Right_Card.Image);
            Start();
        }
        #endregion

        #region 勝負する処理
        private async void battle()
        {

            //色々な処理
            Answer = true;
            Timer_table.Visible = false;
            Action_table.Visible = false;
            Select_Time.Enabled = false;

            //アニメーション用変数宣言
            int x = 450;
            info_label.Location = new Point(x, 30);
            info_label.Visible = true;

            //アニメーション
            while (info_label.Location.X > 150)
            {
                await Task.Delay(10);
                info_label.Location = new Point(x, 30);

                x -= 15;
            }

            await Task.Delay(1500);

            while (info_label.Location.X > -150)
            {
                await Task.Delay(10);
                info_label.Location = new Point(x, 30);
                x -= 15;
            }

            await Task.Delay(1000);

            //トランプをめくるアニメーション
            int Width = 150;

            while (Right_Card.Size.Width > 5)
            {
                Width -= 10;
                await Task.Delay(15);
                Right_Card.Size = new Size(Width, 220);
            }
            string image_name = d.Card_kure();
            Image? img = Properties.Resources.ResourceManager.GetObject(image_name) as Image;
            Right_Card.Image = img;

            while (Right_Card.Size.Width < 150)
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
            var dbPath = Path.Combine(folderPath, $"{Data_id + 1}.db");
            var connectionString = $"Data Source={dbPath}";
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var sql = "INSERT INTO Battle_detail (bc,Guess,Result,Left_Card,Right_Card,select_time) VALUES (@bc, @Guess, @Result, @Left_Card, @Right_Card, @select_time)";
                using var command = new SqliteCommand(sql, connection);

                command.Parameters.AddWithValue("@bc", int.Parse(battle_Count_label.Text));
                if (timeup)
                {
                    command.Parameters.AddWithValue("@Guess", "未選択");
                }
                else
                {
                    command.Parameters.AddWithValue("@Guess", controlName);
                }


                if (win)
                {
                    command.Parameters.AddWithValue("@Result", "勝ち");
                }
                if (lose)
                {
                    command.Parameters.AddWithValue("@Result", "負け");
                }
                if (drow)
                {
                    command.Parameters.AddWithValue("@Result", "ひきわけ");
                }

                command.Parameters.AddWithValue("@Left_Card", int.Parse(card_num1.Text));
                command.Parameters.AddWithValue("@Right_Card", int.Parse(card_num2.Text));

                if (timeup)
                {
                    command.Parameters.AddWithValue("@select_time", "時間切れ");
                }
                else
                {
                    string text = Time_down.ToString("00");
                    string display = text.Insert(text.Length - 1, "."); // 結果: "3.9" （Time=5 なら "0.5"）
                    command.Parameters.AddWithValue("@select_time", display.ToString());
                }


                command.ExecuteNonQuery();
            }


            await Task.Delay(1000);

            if (point)
            {
                if (int.Parse(Point_label.Text) == Properties.Settings.Default.set)
                {
                    await Game_end();
                    return;
                }
            }

            if (int.Parse(Battle_AllCount_label.Text) == int.Parse(battle_Count_label.Text))
            {
                await Game_end();
                return;
            }

            if (Endless && lose)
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
            Answer_label.Visible = true;
            Answer_label.Text = "試合終了！";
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
                    Point_label.Text = (int.Parse(Point_label.Text) + 1).ToString();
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

        #region 右のカードを左に移動する処理
        private async Task Move_card(Image? img)
        {
            move_pic.Image = img;
            move_pic.Location = new Point(227, 132);
            move_pic.Visible = true;
            Right_Card.Image = Properties.Resources.card_back;
            int x = 227;

            while (move_pic.Location.X > 47)
            {
                x -= 10;
                move_pic.Location = new Point(x, 132);
                await Task.Delay(10);
            }

            Console.WriteLine(img);
            Left_Card.Image = img;
            move_pic.Visible = false;

        }
        #endregion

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

        private void CountDown(object sender, EventArgs e)
        {
            Time_down--;
            string text = Time_down.ToString("00");
            string display = text.Insert(text.Length - 1, "."); // 結果: "3.9" （Time=5 なら "0.5"）
            label1.Text = display;
            progressBar1.Value = 50-Time_down;
            Console.WriteLine(Time_down);
        }

        private void test(object sender, EventArgs e)
        {
            if(sender is Label time_label)
            {
                string time = time_label.Text;
                if (time == "0.0")
                {
                    Select_Time.Enabled = false;
                    timeup = true;
                }
            }
        }
    }

    public class d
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
}