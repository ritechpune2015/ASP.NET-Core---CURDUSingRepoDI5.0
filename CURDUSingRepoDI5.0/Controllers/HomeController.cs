using CURDUSingRepoDI5._0.Models;
using CURDUSingRepoDI5._0.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;

namespace CURDUSingRepoDI5._0.Controllers
{
	public class HomeController : Controller
	{
		IEmp repo;
		IDept drepo;
		public HomeController(IEmp repo, IDept drepo)
		{
			this.repo = repo;
			this.drepo = drepo;
		}

		public IActionResult Index()
		{
			var res = this.repo.GetAll();
			ViewBag.Depts = new SelectList(this.drepo.GetAll(), "DeptID", "DeptName");
			return View(res);
		}

		public IActionResult SearchByName(string EName)
		{
			ViewBag.Depts = new SelectList(this.drepo.GetAll(), "DeptID", "DeptName");

			if (EName == null)
				return View("Index", this.repo.GetAll());
			else
			{
				var res=this.repo.GetEmpByName(EName);	
				return View("Index",res);
			}
		}

		public IActionResult SearchByDept(Int64 did=0)
		{

			ViewBag.Depts = new SelectList(this.drepo.GetAll(), "DeptID", "DeptName");

			if (did == 0)
				return View("Index", this.repo.GetAll());
			else
			{
				var res = this.repo.GetEmpByDeptID(did);
				return View("Index", res);
			}
		}

		[HttpGet]
		public IActionResult Create() 
		{
			ViewBag.Depts = new SelectList(this.drepo.GetAll(),"DeptID","DeptName");
			return View();
		}

		[HttpPost]
		public IActionResult Create(Emp rec)
		{
			if (ModelState.IsValid)
			{
				this.repo.Create(rec);
				return RedirectToAction("Index");
			}
			ViewBag.Depts = new SelectList(this.drepo.GetAll(), "DeptID", "DeptName");
			return View(rec);
		}

		[HttpGet]
		public IActionResult Edit(Int64 id)
		{
			var rec = this.repo.GetById(id);
			ViewBag.Depts = new SelectList(this.drepo.GetAll(), "DeptID", "DeptName");
			return View(rec);
		}

		[HttpPost]
		public IActionResult Edit(Emp rec)
		{
			ViewBag.Depts = new SelectList(this.drepo.GetAll(), "DeptID", "DeptName");
			if (ModelState.IsValid)
			{
				this.repo.Update(rec);
				return RedirectToAction("Index");
			}

			return View(rec);
	   }

		[HttpGet]
		public IActionResult Delete(Int64 id)
		{
			this.repo.Delete(id);
			return RedirectToAction("Index");
		}
	}
}
