using MySqlConnector;

namespace Portfolio_AB.Data
{
	/// <summary>
	/// Simple helper class for creating MySQL connections.
	/// Stores the connection string and returns a new connection when needed.
	/// </summary>
	public class Database
	{
		// Connection string for the local MySQL server.
		// You would normally move this to config, but for a small student project this is fine.
		private readonly string _connectionString =
			"Server=localhost;Port=3306;Database=AB_ictprg431;User Id=root;Password=;";

		/// <summary>
		/// Creates and returns a new MySqlConnection object.
		/// The caller is responsible for opening and disposing it.
		/// </summary>
		public MySqlConnection GetConnection()
		{
			return new MySqlConnection(_connectionString);
		}
	}
}