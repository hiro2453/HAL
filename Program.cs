
using Microsoft.Data.Sqlite;
using System.Configuration;
using System.Data;
using System.Runtime.Loader;
using static haiandro.AI;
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
			AssemblyLoadContext.Default.Resolving += (context, assemblyName) =>
			{
				string libPath = Path.Combine(AppContext.BaseDirectory, "lib", $"{assemblyName.Name}.dll");
				if (File.Exists(libPath))
				{
					return context.LoadFromAssemblyPath(libPath);
				}
				return null;
			};
			// To customize application configuration such as set high DPI settings or default font,
			// see https://aka.ms/applicationconfiguration.

			// 1. 保存したいフォルダのパスを組み立てる（例: exeと同じ階層にある「Data」フォルダ）
			string folderPath = Path.Combine(Application.StartupPath, "Data");

            // 2. フォルダが存在しない場合は自動で作成する（※これがないとエラーになります）
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // 3. データベースファイルのフルパスを作成
            string dbPath = Path.Combine(folderPath, "History.db");

            var connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = $"{dbPath}",
                Password = "test" // ここに好きな鍵を設定
            }.ToString();

            using (var connection = new SqliteConnection(connectionString))
			{
                connection.Open();

                var sql = @"
						CREATE TABLE IF NOT EXISTS Battle_History (
							id INTEGER NOT NULL,
							point INTEGER NOT NULL,
							mode TEXT NOT NULL,
							battle_set INTEGER NOT NULL,
							date TEXT NOT NULL
						);";

                using var command = new SqliteCommand(sql, connection);
                command.ExecuteNonQuery();
            }

            ApplicationConfiguration.Initialize();
			Application.Run(new Game_Duo("123","456"));
		}
	}
}