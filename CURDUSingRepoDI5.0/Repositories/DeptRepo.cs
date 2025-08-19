using CURDUSingRepoDI5._0.Models;
using System.Collections.Generic;
using System.Linq;

namespace CURDUSingRepoDI5._0.Repositories
{
	public class DeptRepo : IDept
	{
		CompanyContext cc;
		public DeptRepo(CompanyContext cc)
		{
			this.cc = cc;
		}
		public List<Dept> GetAll()
		{
			return this.cc.Depts.ToList();
		}
	}
}
