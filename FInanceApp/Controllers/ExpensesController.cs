using FInanceApp.Data;
using FInanceApp.Data.Service;
using FInanceApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FInanceApp.Controllers
{
    public class ExpensesController : Controller
    {
        private readonly IExpensesService _expenseService;
        public ExpensesController(IExpensesService expensesService)
        {
            _expenseService = expensesService;
        }
        public async Task<IActionResult> Index()
        {
            var expenses = await _expenseService.GetAll();
            return View(expenses);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Expense expense)
        {
            if(ModelState.IsValid)
            {
                await _expenseService.Add(expense);
                return RedirectToAction("Index");
            }
            return View(expense);
        }
        public IActionResult GetChart()
        {
            var data = _expenseService.GetChartData();
            return Json(data);
        }
    }
}
