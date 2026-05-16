using Microsoft.AspNetCore.Mvc;
using MvcTodoApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace MvcTodoApp.Controllers
{
    public class HomeController : Controller
    {
        private static List<TaskItem> tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "التدرب على MVC", IsComplete = false },
            new TaskItem { Id = 2, Title = "التدرب على N-tier", IsComplete = false },
            new TaskItem { Id = 3, Title = "التدرب على Git", IsComplete = false }
        };

        public IActionResult Index()
        {
            return View(tasks);
        }

        [HttpPost]
        public IActionResult AddTask(string title)
        {
            if (!string.IsNullOrWhiteSpace(title))
            {
                int newId = tasks.Max(t => t.Id) + 1;

                tasks.Add(new TaskItem
                {
                    Id = newId,
                    Title = title,
                    IsComplete = false
                });
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult CompleteTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);

            if (task != null)
            {
                task.IsComplete = true;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult EditTask(int id, string newTitle)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);

            if (task != null && !string.IsNullOrWhiteSpace(newTitle))
            {
                task.Title = newTitle;
            }

            return RedirectToAction("Index");
        }
    }
}