using System;
using System.Collections.Generic;
using Portfolio_AB.Data;
using Portfolio_AB.Models;
using MySqlConnector;

namespace Portfolio_AB.Repositories
{
	/// <summary>
	/// Repository class for basic CRUD and queries for employees.
	/// Talks to the MySQL database using the Database helper.
	/// </summary>
	public class EmployeeRepository
	{
		/// <summary>
		/// Database helper used to create MySQL connections.
		/// </summary>
		private readonly Database _database;

		/// <summary>
		/// Create a new repository and store the database dependency.
		/// </summary>
		public EmployeeRepository(Database database)
		{
			_database = database;
		}

		/// <summary>
		/// Get all employees from the database.
		/// </summary>
		public List<Employee> GetAll()
		{
			var list = new List<Employee>();

			using var connection = _database.GetConnection();
			connection.Open();

			const string sql = @"
				SELECT
					id,
					given_name,
					family_name,
					date_of_birth,
					gender_identity,
					gross_salary,
					supervisor_id,
					branch_id,
					created_at,
					updated_at
				FROM employees;";

			using var cmd = new MySqlCommand(sql, connection);
			using var reader = cmd.ExecuteReader();

			// Simple helper methods to safely read values from the reader
			static long GetLong(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? 0L : Convert.ToInt64(value);
			}

			static long? GetNullableLong(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? (long?)null : Convert.ToInt64(value);
			}

			static DateTime GetDateTime(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(value);
			}

			static string GetString(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? "" : value.ToString()!;
			}

			// Read each row and map it to an Employee object
			while (reader.Read())
			{
				var emp = new Employee
				{
					Id = GetLong(reader, "id"),
					GivenName = GetString(reader, "given_name"),
					FamilyName = GetString(reader, "family_name"),
					DateOfBirth = GetDateTime(reader, "date_of_birth"),
					GenderIdentity = GetString(reader, "gender_identity"),
					GrossSalary = GetLong(reader, "gross_salary"),
					SupervisorId = GetNullableLong(reader, "supervisor_id"),
					BranchId = GetLong(reader, "branch_id"),
					CreatedAt = GetDateTime(reader, "created_at"),
					UpdatedAt = GetDateTime(reader, "updated_at")
				};

				list.Add(emp);
			}

			return list;
		}

		/// <summary>
		/// Insert a new employee record into the database.
		/// </summary>
		public void Insert(Employee emp)
		{
			using var connection = _database.GetConnection();
			connection.Open();

			const string sql = @"
				INSERT INTO employees
					(given_name, family_name, date_of_birth,
					gender_identity, gross_salary, supervisor_id, branch_id)
				VALUES
					(@given, @family, @dob,
					@gender, @salary, @supervisor, @branch);";

			using var cmd = new MySqlCommand(sql, connection);

			// Map properties to query parameters
			cmd.Parameters.AddWithValue("@given", emp.GivenName);
			cmd.Parameters.AddWithValue("@family", emp.FamilyName);
			cmd.Parameters.AddWithValue("@dob", emp.DateOfBirth);
			cmd.Parameters.AddWithValue("@gender", emp.GenderIdentity);
			cmd.Parameters.AddWithValue("@salary", emp.GrossSalary);
			cmd.Parameters.AddWithValue("@supervisor", (object?)emp.SupervisorId ?? DBNull.Value);
			cmd.Parameters.AddWithValue("@branch", emp.BranchId);

			cmd.ExecuteNonQuery();
		}

		/// <summary>
		/// Delete an employee by id.
		/// </summary>
		public void Delete(long id)
		{
			using var connection = _database.GetConnection();
			connection.Open();

			const string sql = "DELETE FROM employees WHERE id = @id;";

			using var cmd = new MySqlCommand(sql, connection);
			cmd.Parameters.AddWithValue("@id", id);

			cmd.ExecuteNonQuery();
		}

		/// <summary>
		/// Get all employees that belong to a specific branch.
		/// </summary>
		public List<Employee> GetByBranch(long branchId)
		{
			var list = new List<Employee>();

			using var connection = _database.GetConnection();
			connection.Open();

			const string sql = @"
				SELECT
					id,
					given_name,
					family_name,
					date_of_birth,
					gender_identity,
					gross_salary,
					supervisor_id,
					branch_id,
					created_at,
					updated_at
				FROM employees
				WHERE branch_id = @branchId;";

			using var cmd = new MySqlCommand(sql, connection);
			cmd.Parameters.AddWithValue("@branchId", branchId);

			using var reader = cmd.ExecuteReader();

			// Local helpers for mapping columns
			static long GetLong(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? 0L : Convert.ToInt64(value);
			}

			static long? GetNullableLong(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? (long?)null : Convert.ToInt64(value);
			}

			static DateTime GetDateTime(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(value);
			}

			static string GetString(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? "" : value.ToString()!;
			}

			while (reader.Read())
			{
				var emp = new Employee
				{
					Id = GetLong(reader, "id"),
					GivenName = GetString(reader, "given_name"),
					FamilyName = GetString(reader, "family_name"),
					DateOfBirth = GetDateTime(reader, "date_of_birth"),
					GenderIdentity = GetString(reader, "gender_identity"),
					GrossSalary = GetLong(reader, "gross_salary"),
					SupervisorId = GetNullableLong(reader, "supervisor_id"),
					BranchId = GetLong(reader, "branch_id"),
					CreatedAt = GetDateTime(reader, "created_at"),
					UpdatedAt = GetDateTime(reader, "updated_at")
				};

				list.Add(emp);
			}

			return list;
		}

		/// <summary>
		/// Update an existing employee record by id.
		/// </summary>
		public void Update(Employee emp)
		{
			using var connection = _database.GetConnection();
			connection.Open();

			const string sql = @"
				UPDATE employees
				SET
					given_name      = @given,
					family_name     = @family,
					date_of_birth   = @dob,
					gender_identity = @gender,
					gross_salary    = @salary,
					supervisor_id   = @supervisor,
					branch_id       = @branch
				WHERE id = @id;";

			using var cmd = new MySqlCommand(sql, connection);

			cmd.Parameters.AddWithValue("@given", emp.GivenName);
			cmd.Parameters.AddWithValue("@family", emp.FamilyName);
			cmd.Parameters.AddWithValue("@dob", emp.DateOfBirth);
			cmd.Parameters.AddWithValue("@gender", emp.GenderIdentity);
			cmd.Parameters.AddWithValue("@salary", emp.GrossSalary);
			cmd.Parameters.AddWithValue("@supervisor", (object?)emp.SupervisorId ?? DBNull.Value);
			cmd.Parameters.AddWithValue("@branch", emp.BranchId);
			cmd.Parameters.AddWithValue("@id", emp.Id);

			cmd.ExecuteNonQuery();
		}

		/// <summary>
		/// Search employees by given name and/or family name (partial match with LIKE).
		/// </summary>
		public List<Employee> SearchByName(string? givenName, string? familyName)
		{
			var list = new List<Employee>();

			using var connection = _database.GetConnection();
			connection.Open();

			var sql = @"
				SELECT
					id,
					given_name,
					family_name,
					date_of_birth,
					gender_identity,
					gross_salary,
					supervisor_id,
					branch_id,
					created_at,
					updated_at
				FROM employees
				WHERE 1 = 1";

			using var cmd = new MySqlCommand();
			cmd.Connection = connection;

			// Add WHERE parts only if user entered values
			if (!string.IsNullOrWhiteSpace(givenName))
			{
				sql += " AND given_name LIKE @given";
				cmd.Parameters.AddWithValue("@given", "%" + givenName + "%");
			}

			if (!string.IsNullOrWhiteSpace(familyName))
			{
				sql += " AND family_name LIKE @family";
				cmd.Parameters.AddWithValue("@family", "%" + familyName + "%");
			}

			cmd.CommandText = sql;

			using var reader = cmd.ExecuteReader();

			static long GetLong(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? 0L : Convert.ToInt64(value);
			}

			static long? GetNullableLong(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? (long?)null : Convert.ToInt64(value);
			}

			static DateTime GetDateTime(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(value);
			}

			static string GetString(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? "" : value.ToString()!;
			}

			while (reader.Read())
			{
				var emp = new Employee
				{
					Id = GetLong(reader, "id"),
					GivenName = GetString(reader, "given_name"),
					FamilyName = GetString(reader, "family_name"),
					DateOfBirth = GetDateTime(reader, "date_of_birth"),
					GenderIdentity = GetString(reader, "gender_identity"),
					GrossSalary = GetLong(reader, "gross_salary"),
					SupervisorId = GetNullableLong(reader, "supervisor_id"),
					BranchId = GetLong(reader, "branch_id"),
					CreatedAt = GetDateTime(reader, "created_at"),
					UpdatedAt = GetDateTime(reader, "updated_at")
				};

				list.Add(emp);
			}

			return list;
		}

		/// <summary>
		/// Get employees with salary greater than the given minimum value.
		/// </summary>
		public List<Employee> GetByMinSalary(long minSalary)
		{
			var list = new List<Employee>();

			using var connection = _database.GetConnection();
			connection.Open();

			const string sql = @"
				SELECT
					id,
					given_name,
					family_name,
					date_of_birth,
					gender_identity,
					gross_salary,
					supervisor_id,
					branch_id,
					created_at,
					updated_at
				FROM employees
				WHERE gross_salary > @minSalary;";

			using var cmd = new MySqlCommand(sql, connection);
			cmd.Parameters.AddWithValue("@minSalary", minSalary);

			using var reader = cmd.ExecuteReader();

			static long GetLong(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? 0L : Convert.ToInt64(value);
			}

			static long? GetNullableLong(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? (long?)null : Convert.ToInt64(value);
			}

			static DateTime GetDateTime(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(value);
			}

			static string GetString(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? "" : value.ToString()!;
			}

			while (reader.Read())
			{
				var emp = new Employee
				{
					Id = GetLong(reader, "id"),
					GivenName = GetString(reader, "given_name"),
					FamilyName = GetString(reader, "family_name"),
					DateOfBirth = GetDateTime(reader, "date_of_birth"),
					GenderIdentity = GetString(reader, "gender_identity"),
					GrossSalary = GetLong(reader, "gross_salary"),
					SupervisorId = GetNullableLong(reader, "supervisor_id"),
					BranchId = GetLong(reader, "branch_id"),
					CreatedAt = GetDateTime(reader, "created_at"),
					UpdatedAt = GetDateTime(reader, "updated_at")
				};

				list.Add(emp);
			}

			return list;
		}

		/// <summary>
		/// Get employees with salary less than the given maximum value.
		/// </summary>
		public List<Employee> GetByMaxSalary(long maxSalary)
		{
			var list = new List<Employee>();

			using var connection = _database.GetConnection();
			connection.Open();

			const string sql = @"
				SELECT
					id, given_name, family_name, date_of_birth,
					gender_identity, gross_salary, supervisor_id,
					branch_id, created_at, updated_at
				FROM employees
				WHERE gross_salary < @maxSalary;";

			using var cmd = new MySqlCommand(sql, connection);
			cmd.Parameters.AddWithValue("@maxSalary", maxSalary);

			using var reader = cmd.ExecuteReader();

			static long GetLong(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? 0L : Convert.ToInt64(value);
			}

			static long? GetNullableLong(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? (long?)null : Convert.ToInt64(value);
			}

			static DateTime GetDateTime(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(value);
			}

			static string GetString(MySqlDataReader r, string column)
			{
				var value = r[column];
				return value == DBNull.Value ? "" : value.ToString()!;
			}

			while (reader.Read())
			{
				var emp = new Employee
				{
					Id = GetLong(reader, "id"),
					GivenName = GetString(reader, "given_name"),
					FamilyName = GetString(reader, "family_name"),
					DateOfBirth = GetDateTime(reader, "date_of_birth"),
					GenderIdentity = GetString(reader, "gender_identity"),
					GrossSalary = GetLong(reader, "gross_salary"),
					SupervisorId = GetNullableLong(reader, "supervisor_id"),
					BranchId = GetLong(reader, "branch_id"),
					CreatedAt = GetDateTime(reader, "created_at"),
					UpdatedAt = GetDateTime(reader, "updated_at")
				};

				list.Add(emp);
			}

			return list;
		}

		/// <summary>
		/// Get total sales per client for a given employee (by name).
		/// Returns a list of (ClientId, TotalSales) tuples.
		/// </summary>
		public List<(long ClientId, decimal TotalSales)> GetEmployeeSales(string givenName, string familyName)
		{
			var list = new List<(long, decimal)>();

			using var connection = _database.GetConnection();
			connection.Open();

			const string sql = @"
				SELECT
					w.client_id,
					SUM(w.total_sales) AS total_sales
				FROM employees e
				JOIN working_with w ON e.id = w.employee_id
				WHERE e.given_name = @given AND e.family_name = @family
				GROUP BY w.client_id;";

			using var cmd = new MySqlCommand(sql, connection);
			cmd.Parameters.AddWithValue("@given", givenName);
			cmd.Parameters.AddWithValue("@family", familyName);

			using var reader = cmd.ExecuteReader();

			// Map result rows into (clientId, totalSales) tuples
			while (reader.Read())
			{
				var clientIdObj = reader["client_id"];
				var totalObj = reader["total_sales"];

				var clientId = clientIdObj == DBNull.Value ? 0L : Convert.ToInt64(clientIdObj);
				var total = totalObj == DBNull.Value ? 0m : Convert.ToDecimal(totalObj);

				list.Add((clientId, total));
			}

			return list;
		}
	}
}