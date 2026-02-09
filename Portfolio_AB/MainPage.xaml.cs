using Portfolio_AB.Data;
using Portfolio_AB.Repositories;
using Portfolio_AB.Models;
using System.Text;

namespace Portfolio_AB;

/// <summary>
/// Main page for simple employee management (list, add, edit, delete, filter).
/// </summary>
public partial class MainPage : ContentPage
{
	/// <summary>
	/// Repository used to talk to the employees table in the database.
	/// </summary>
	private readonly EmployeeRepository _employeeRepo;

	/// <summary>
	/// Currently selected employee from the collection view.
	/// </summary>
	private Employee? _selectedEmployee;

	public MainPage()
	{
		InitializeComponent();

		// Create database connection and repository
		var db = new Database();
		_employeeRepo = new EmployeeRepository(db);

		// Load all employees when page opens
		LoadEmployees();
	}

	/// <summary>
	/// Loads all employees from the repository into the collection view.
	/// </summary>
	private void LoadEmployees()
	{
		var employees = _employeeRepo.GetAll();
		EmployeesCollection.ItemsSource = employees;
	}

	/// <summary>
	/// Button handler to reload all employees.
	/// </summary>
	private void OnLoadAllClicked(object sender, EventArgs e)
	{
		LoadEmployees();
	}

	/// <summary>
	/// Button handler to add a new employee.
	/// </summary>
	private async void OnAddClicked(object sender, EventArgs e)
	{
		try
		{
			// Basic validation: required fields
			if (string.IsNullOrWhiteSpace(GivenName.Text) ||
				string.IsNullOrWhiteSpace(FamilyName.Text) ||
				string.IsNullOrWhiteSpace(GrossSalary.Text) ||
				string.IsNullOrWhiteSpace(BranchId.Text))
			{
				await DisplayAlert("Error", "Given name, family name, salary and branch id are required.", "OK");
				return;
			}

			// Validate salary
			if (!long.TryParse(GrossSalary.Text, out var salary))
			{
				await DisplayAlert("Error", "Gross salary must be a number.", "OK");
				return;
			}

			// Validate branch id
			if (!long.TryParse(BranchId.Text, out var branchId))
			{
				await DisplayAlert("Error", "Branch id must be a number.", "OK");
				return;
			}

			// Optional supervisor id
			long? supervisorId = null;
			if (!string.IsNullOrWhiteSpace(SupervisorId.Text))
			{
				if (!long.TryParse(SupervisorId.Text, out var supId))
				{
					await DisplayAlert("Error", "Supervisor id must be a number.", "OK");
					return;
				}

				supervisorId = supId;
			}

			// Create new employee object from form
			var emp = new Employee
			{
				GivenName = GivenName.Text,
				FamilyName = FamilyName.Text,
				GenderIdentity = GenderIdentity.Text,
				GrossSalary = salary,
				SupervisorId = supervisorId,
				BranchId = branchId,
			};

			// Insert into DB
			_employeeRepo.Insert(emp);

			// Refresh list
			var employees = _employeeRepo.GetAll();
			EmployeesCollection.ItemsSource = employees;

			// Clear form inputs
			GivenName.Text = string.Empty;
			FamilyName.Text = string.Empty;
			GenderIdentity.Text = string.Empty;
			GrossSalary.Text = string.Empty;
			SupervisorId.Text = string.Empty;
			BranchId.Text = string.Empty;

			await DisplayAlert("OK", "Employee added.", "Close");
		}
		catch (Exception ex)
		{
			// Show DB exception if something goes wrong
			await DisplayAlert("DB Error", ex.ToString(), "OK");
		}
	}

	/// <summary>
	/// Button handler to delete the selected employee.
	/// </summary>
	private async void OnDeleteClicked(object sender, EventArgs e)
	{
		// Make sure user selected an employee
		if (_selectedEmployee is null)
		{
			await DisplayAlert("Info", "Please select an employee first.", "OK");
			return;
		}

		// Ask user to confirm delete
		var confirm = await DisplayAlert(
			"Confirm delete",
			$"Delete employee {_selectedEmployee.GivenName} {_selectedEmployee.FamilyName}?",
			"Yes", "No");

		if (!confirm)
			return;

		try
		{
			// Delete from DB
			_employeeRepo.Delete(_selectedEmployee.Id);
			_selectedEmployee = null;

			// Reload list after delete
			var employees = _employeeRepo.GetAll();
			EmployeesCollection.ItemsSource = employees;

			// Clear form inputs
			GivenName.Text = string.Empty;
			FamilyName.Text = string.Empty;
			GenderIdentity.Text = string.Empty;
			GrossSalary.Text = string.Empty;
			SupervisorId.Text = string.Empty;
			BranchId.Text = string.Empty;
		}
		catch (Exception ex)
		{
			await DisplayAlert("DB Error", ex.ToString(), "OK");
		}
	}

	/// <summary>
	/// Event handler when user selects an employee from the collection view.
	/// Fills the form with selected employee data.
	/// </summary>
	private void SelectionChangedEmployees(object sender, SelectionChangedEventArgs e)
	{
		if (e.CurrentSelection.FirstOrDefault() is Employee emp)
		{
			_selectedEmployee = emp;

			// Fill form with selected employee details
			GivenName.Text = emp.GivenName;
			FamilyName.Text = emp.FamilyName;
			GenderIdentity.Text = emp.GenderIdentity;
			GrossSalary.Text = emp.GrossSalary.ToString();
			SupervisorId.Text = emp.SupervisorId?.ToString();
			BranchId.Text = emp.BranchId.ToString();
		}
		else
		{
			_selectedEmployee = null;
		}
	}

	/// <summary>
	/// Button handler to load employees by branch id (joined query).
	/// </summary>
	private async void OnLoadJoinedClicked(object sender, EventArgs e)
	{
		// Validate branch id input
		if (string.IsNullOrWhiteSpace(BranchId.Text) || !long.TryParse(BranchId.Text, out var branchId))
		{
			await DisplayAlert("Error", "Enter a valid branch id (number).", "OK");
			return;
		}

		try
		{
			// Get employees filtered by branch
			var employees = _employeeRepo.GetByBranch(branchId);
			EmployeesCollection.ItemsSource = employees;
		}
		catch (Exception ex)
		{
			await DisplayAlert("DB Error", ex.ToString(), "OK");
		}
	}

	/// <summary>
	/// Button handler to save edits for the selected employee.
	/// </summary>
	private async void OnSaveClicked(object sender, EventArgs e)
	{
		// Check that we have an employee selected
		if (_selectedEmployee is null)
		{
			await DisplayAlert("Info", "Please select an employee to edit.", "OK");
			return;
		}

		// Basic validation for required fields
		if (string.IsNullOrWhiteSpace(GivenName.Text) ||
			string.IsNullOrWhiteSpace(FamilyName.Text) ||
			string.IsNullOrWhiteSpace(GrossSalary.Text) ||
			string.IsNullOrWhiteSpace(BranchId.Text))
		{
			await DisplayAlert("Error", "Given name, family name, salary and branch id are required.", "OK");
			return;
		}

		// Validate salary
		if (!long.TryParse(GrossSalary.Text, out var salary))
		{
			await DisplayAlert("Error", "Gross salary must be a number.", "OK");
			return;
		}

		// Validate branch id
		if (!long.TryParse(BranchId.Text, out var branchId))
		{
			await DisplayAlert("Error", "Branch id must be a number.", "OK");
			return;
		}

		// Optional supervisor id
		long? supervisorId = null;
		if (!string.IsNullOrWhiteSpace(SupervisorId.Text))
		{
			if (!long.TryParse(SupervisorId.Text, out var supId))
			{
				await DisplayAlert("Error", "Supervisor id must be a number.", "OK");
				return;
			}

			supervisorId = supId;
		}

		// Create updated employee object with same Id
		var updated = new Employee
		{
			Id = _selectedEmployee.Id,
			GivenName = GivenName.Text,
			FamilyName = FamilyName.Text,
			GenderIdentity = GenderIdentity.Text,
			GrossSalary = salary,
			SupervisorId = supervisorId,
			BranchId = branchId,
		};

		try
		{
			// Update in DB
			_employeeRepo.Update(updated);

			// Reload list to show changes
			var employees = _employeeRepo.GetAll();
			EmployeesCollection.ItemsSource = employees;

			await DisplayAlert("OK", "Employee updated.", "Close");
		}
		catch (Exception ex)
		{
			await DisplayAlert("DB Error", ex.ToString(), "OK");
		}
	}

	/// <summary>
	/// Button handler to search employees by given and/or family name.
	/// </summary>
	private async void OnSearchClicked(object sender, EventArgs e)
	{
		var given = GivenName.Text?.Trim();
		var family = FamilyName.Text?.Trim();

		// At least one name is required for search
		if (string.IsNullOrWhiteSpace(given) && string.IsNullOrWhiteSpace(family))
		{
			await DisplayAlert("Info", "Enter given name and/or family name to search.", "OK");
			return;
		}

		try
		{
			var employees = _employeeRepo.SearchByName(given, family);
			EmployeesCollection.ItemsSource = employees;
		}
		catch (Exception ex)
		{
			await DisplayAlert("DB Error", ex.ToString(), "OK");
		}
	}

	/// <summary>
	/// Button handler to show employees with salary less than the entered value.
	/// </summary>
	private async void OnShowLessClicked(object sender, EventArgs e)
	{
		// Validate salary input
		if (string.IsNullOrWhiteSpace(GrossSalary.Text) || !long.TryParse(GrossSalary.Text, out var maxSalary))
		{
			await DisplayAlert("Error", "Enter a valid salary number.", "OK");
			return;
		}

		try
		{
			var employees = _employeeRepo.GetByMaxSalary(maxSalary);
			EmployeesCollection.ItemsSource = employees;
		}
		catch (Exception ex)
		{
			await DisplayAlert("DB Error", ex.ToString(), "OK");
		}
	}

	/// <summary>
	/// Button handler to show employees with salary more than the entered value.
	/// </summary>
	private async void OnShowMoreClicked(object sender, EventArgs e)
	{
		// Validate salary input
		if (string.IsNullOrWhiteSpace(GrossSalary.Text) || !long.TryParse(GrossSalary.Text, out var minSalary))
		{
			await DisplayAlert("Error", "Enter a valid salary number.", "OK");
			return;
		}

		try
		{
			var employees = _employeeRepo.GetByMinSalary(minSalary);
			EmployeesCollection.ItemsSource = employees;
		}
		catch (Exception ex)
		{
			await DisplayAlert("DB Error", ex.ToString(), "OK");
		}
	}

	/// <summary>
	/// Button handler to show total sales for the selected employee (or name in the form).
	/// </summary>
	private async void OnTotalSalesClicked(object sender, EventArgs e)
	{
		var given = GivenName.Text?.Trim();
		var family = FamilyName.Text?.Trim();

		// Need both names to find exact employee
		if (string.IsNullOrWhiteSpace(given) || string.IsNullOrWhiteSpace(family))
		{
			await DisplayAlert("Info", "Enter given name and family name or select an employee.", "OK");
			return;
		}

		try
		{
			// Get sales records for this employee
			var sales = _employeeRepo.GetEmployeeSales(given, family);

			if (sales.Count == 0)
			{
				await DisplayAlert("Info", $"No sales found for {given} {family}.", "OK");
				return;
			}

			decimal total = 0m;
			var sb = new StringBuilder();

			sb.AppendLine($"Total sales for {given} {family}:");

			// Sum all sales
			foreach (var s in sales)
			{
				total += s.TotalSales;
			}

			// Show total as currency (no decimals)
			sb.AppendLine(total.ToString("C0"));

			// If there are multiple clients, also show breakdown by client
			if (sales.Count > 1)
			{
				sb.AppendLine();
				sb.AppendLine("By company:");

				foreach (var s in sales)
				{
					sb.AppendLine($"Client {s.ClientId}: {s.TotalSales.ToString("C0")}");
				}
			}

			await DisplayAlert("Sales", sb.ToString(), "Close");
		}
		catch (Exception ex)
		{
			await DisplayAlert("DB Error", ex.ToString(), "OK");
		}
	}
}