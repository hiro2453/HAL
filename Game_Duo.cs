using Microsoft.Data.Sqlite;
using Microsoft.ML.Data;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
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
        // メソッドが終わっても消えないように、クラスのフィールドとして保持する
        private IWavePlayer? _player;
        private WaveStream? _reader;
        //ウィンドウを閉じたかの確認用
        bool Form_end = false;
        bool End_Game = false;
        //ポイント制
        bool point = false;
        Deck d = new Deck();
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
        double Time_down = 5.0;
        string pass = "Password=test";
        public Game_Duo(string P1, string P2)
        {
            #region IDを確定させるためのSQL
            // 1. フォルダを指定 -> ファイル名確定 ->SQLiteにdbファイルを指定 -> 接続
            string folderPath = Path.Combine(Application.StartupPath, "Data");
            string dbPath = Path.Combine(folderPath, "History.db");
            var connectionString = $"Data Source={dbPath};{pass}";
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
                        Player TEXT NOT NULL,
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

            Player1_Name.Text = P1;
            Player2_Name.Text = P2;
            Start_Label2.Text = $"全{Properties.Settings.Default.set}回";

            Ready();
            Display_num(true);
        }
        private async void Ready()
        {
            // リソース（byte[]）をメモリストリーム経由で読み込む
            // ※WAVファイルの場合は WaveFileReader、MP3の場合は Mp3FileReader を使用
            _reader = new Mp3FileReader(Properties.Resources.Ready_sound);
            _player = new WasapiPlayerBuilder().Build();
            _player.Init(_reader);
            _player.Play();

            // 再生が終わった（またはStopされた）ときに呼ばれる処理を登録
            _player.PlaybackStopped += (sender, e) =>
            {
                // 再生終了後に実行したい処理（例：リソースの片付けや次の処理）
                _player?.Dispose();
                _reader?.Dispose();
                _player = null;
                _reader = null;

                Ready_();
            };
        }

        private async void Ready_()
        {
            tableLayoutPanel3.Visible = true;
            Action_table.Visible = true;
            tableLayoutPanel4.Visible = false;
        }

        private async void Start()
        {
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
