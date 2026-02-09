namespace Portfolio_AB.Models
{
	public class Employee
	{
		public long Id { get; set; }
		public string GivenName { get; set; } = "";
		public string FamilyName { get; set; } = "";
		public DateTime? DateOfBirth { get; set; } = DateTime.Now;
		public string GenderIdentity { get; set; } = "";
		public long GrossSalary { get; set; }
		public long? SupervisorId { get; set; }
		public long BranchId { get; set; }
		public DateTime CreatedAt { get; set; }
		public DateTime UpdatedAt { get; set; }

		// ← ← ← Добавляешь сюда вот этот метод
		public override string ToString()
		{
			return $"Id: {Id} | {GivenName} {FamilyName} | Salary: {GrossSalary}$ | Branch:{BranchId} | Supervisor: {SupervisorId} | Birthday: {DateOfBirth:dd/MM/yyyy}";
		}
	}
}