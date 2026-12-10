
using haiandro.Properties;
using Microsoft.Data.Sqlite;
using System.Configuration;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
namespace haiandro
{
	internal static class Program
	{
		/// <summary>
		/// ここがアプリのスタート地点
		/// </summary>
		[STAThread]
		static void Main()
		{
			GameData GD = new GameData();
			// 1. 保存したいフォルダのパスを組み立てる（例: exeと同じ階層にある「Data」フォルダ）
			string folderPath = Path.Combine(Application.StartupPath, "Data");

			// 2. フォルダが存在しない場合は自動で作成する（※これがないとエラーになります）
			if (!Directory.Exists(folderPath))
			{
				Directory.CreateDirectory(folderPath);
			}
			
			// 3. データベースファイルのフルパスを作成
			string dbPath = Path.Combine(Application.StartupPath, "History.db");

			if (!File.Exists(dbPath))
			{
				var connectionString = new SqliteConnectionStringBuilder
				{
					DataSource = $"{dbPath}",
					Password = "test" // ここに好きな鍵を設定
				}.ToString();

				using (var connection = new SqliteConnection(connectionString))
				{
					connection.Open();

					var sql = @"
						CREATE TABLE battlesolo (
							id INTEGER NOT NULL,
							point INTEGER NOT NULL,
							mode TEXT NOT NULL,
							battle_set INTEGER NOT NULL,
							date TEXT NOT NULL
						);";

					using var command = new SqliteCommand(sql, connection);
					command.ExecuteNonQuery();
				}

				using (var connection = new SqliteConnection(connectionString))
				{
					connection.Open();

					var sql = @"
						CREATE TABLE battleduo (
						id INTEGER NOT NULL,
						mode INTEGER NOT NULL,
						player1 TEXT NOT NULL,
						player2 TEXT NOT NULL,
						winer TEXT NOT NULL,
						battletime TEXT NOT NULL,
						playdate TEXT NOT NULL);";

					using var command = new SqliteCommand(sql, connection);
					command.ExecuteNonQuery();
				}
				SqliteConnection.ClearAllPools();//SQLがファイルを手放してくれる
				GD.HashSave(dbPath);
			}
			else
			{
				//整合性チェック
				if (!(GD.HashCheck(dbPath)))
				{
					MessageBox.Show("セーブデータの整合性が確認できませんでした。\n再生成するためアプリを開きなおしてください。", "破損もしくは改ざん", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					File.Delete(dbPath);
					return;
				}
			}
			ApplicationConfiguration.Initialize();
			Application.Run(new Title());
		}
	}
}