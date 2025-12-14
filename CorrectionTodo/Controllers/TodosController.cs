using CorrectionTodo.Mappers;
using CorrectionTodo.Models;
using CorrectionTodo.ViewModels.Todo;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;


namespace CorrectionTodo.Controllers
{
    public class TodosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            // Traitements
            List<Todo> todos;
            if (HttpContext.Session.GetString("todos") == null)
            {
                todos = new List<Todo>();
            }
            else
            {
                todos = JsonSerializer.Deserialize<List<Todo>>(HttpContext.Session.GetString("todos")); ;
            }


                TodoMapper mapper = new TodoMapper();
            Todo todo = mapper.GetTodoFromTodoAddVM(vm);
            vm = null;
            todos.Add(todo);


            string SerializedTodos = JsonSerializer.Serialize(todos);
            HttpContext.Session.SetString("todos", SerializedTodos);

            return RedirectToAction(nameof(Index)); // header Location 
        }
    }
}
