using Microsoft.EntityFrameworkCore;

namespace CURDUSingRepoDI5._0.Models
{
	public class CompanyContext:DbContext
	{
		public CompanyContext(DbContextOptions<CompanyContext> options) : base(options) { }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Dept>().HasData(new Dept() {DeptID=1,DeptName="Computer"},
				new Dept() {DeptID=2,DeptName="Sales"},
				new Dept() {DeptID=3,DeptName="Purchase"});

			modelBuilder.Entity<Emp>().HasData(
				 new Emp() { 
				  EmpID=1,
				  EmpName="Amol",
				  Address="Akurdi Pune",
				   EmailID="Amol@hotmail.com",
				   MobileNo="98987878",
				   DeptID=1,
				   Salary=45000
				 },
				 new Emp()
				 {
					 EmpID = 2,
					 EmpName = "Amit",
					 Address = "Nigdi Pune",
					 EmailID = "amit@hotmail.com",
					 MobileNo = "78987878",
					 DeptID = 1,
					 Salary = 85000
				 },
				 new Emp()
				 {
					 EmpID = 3,
					 EmpName = "Akash",
					 Address = "Akurdi Pune",
					 EmailID = "akash@hotmail.com",
					 MobileNo = "98987878",
					 DeptID = 3,
					 Salary = 95000
				 }
				);
		}
		public DbSet<Emp> Emps { get; set; }
		public DbSet<Dept> Depts { get; set; }
	}
}
