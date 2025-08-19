using System;
using System.Collections.Generic;

namespace CURDUSingRepoDI5._0.Models
{
	public class Dept
	{
		public Int64 DeptID { get; set; }
		public string DeptName { get; set; }
		public virtual List<Emp>	Emps { get; set; }
	}
}
