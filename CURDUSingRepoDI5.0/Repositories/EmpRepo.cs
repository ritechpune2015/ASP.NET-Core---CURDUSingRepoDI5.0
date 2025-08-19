using CURDUSingRepoDI5._0.Models;
using System.Collections.Generic;
using System.Linq;

namespace CURDUSingRepoDI5._0.Repositories
{
	public class EmpRepo : IEmp
	{
		CompanyContext cc;
		public EmpRepo(CompanyContext cc)
		{ 
		  this.cc= cc;
		}
		public void Create(Emp rec)
		{
			this.cc.Emps.Add(rec);
			this.cc.SaveChanges();
		}

		public void Delete(long id)
		{
			var rec = this.cc.Emps.Find(id);
			this.cc.Emps.Remove(rec);
			this.cc.SaveChanges();
		}

		public List<Emp> GetAll()
		{
			return this.cc.Emps.ToList();
		}

		public Emp GetById(long id)
		{
			return this.cc.Emps.Find(id);
		}

		public List<Emp> GetEmpByDeptID(long deptid)
		{
			return this.cc.Emps.Where(p=>p.DeptID == deptid).ToList();
		}

		public List<Emp> GetEmpByName(string nm)
		{
			return this.cc.Emps.Where(p => p.EmpName.StartsWith(nm)).ToList();
		}

		public void Update(Emp rec)
		{
			this.cc.Entry(rec).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
			this.cc.SaveChanges();
		}
	}
}
