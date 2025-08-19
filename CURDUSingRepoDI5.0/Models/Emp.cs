using System;

namespace CURDUSingRepoDI5._0.Models
{
	public class Emp
	{
		public Int64 EmpID { get; set; }
		public string EmpName { get; set; }
		public string Address { get; set; }
		public string EmailID { get; set; }
		public string MobileNo { get; set; }
		public decimal Salary { get; set; }
		public Int64 DeptID { get; set; }
		public virtual Dept Dept { get; set; }
	}
}
