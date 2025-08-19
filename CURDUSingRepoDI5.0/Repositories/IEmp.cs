using CURDUSingRepoDI5._0.Models;
using System;
using System.Collections.Generic;

namespace CURDUSingRepoDI5._0.Repositories
{
	public interface IEmp
	{
		List<Emp> GetAll();
		Emp GetById(Int64 id);
		void Create(Emp rec);
		void Update(Emp rec);
		void Delete(Int64 id);
		List<Emp> GetEmpByName(string nm);
		List<Emp> GetEmpByDeptID(Int64 deptid);
	}
}
