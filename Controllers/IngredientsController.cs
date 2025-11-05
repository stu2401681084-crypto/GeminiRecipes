using CourseProject.AppDbContext;
using CourseProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace CourseProject.Controllers
{
    public class IngredientsController : Controller
    {
        private AppDb _db;
        public IngredientsController(AppDb db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            var items = _db.Ingredients.ToList();
            return View(items);
        }
        [HttpGet]
        public async Task<IActionResult> Add()
        {   
             return View(new Ingredients());
        }
        [HttpPost]
        public async Task<IActionResult> Add(Ingredients ing)
        {
            var apiKey = "a1faa34adf8d4cd59e296c3ceb32f773";
            var client = new HttpClient();
            var call = await client.GetFromJsonAsync<JsonElement>(
                $"https://api.spoonacular.com/food/ingredients/search?query={ing.Name}&apiKey={apiKey}");

            var id = call.GetProperty("results")[0].GetProperty("id").GetInt32();

            var secondCall = await client.GetFromJsonAsync<JsonElement>(
                $"https://api.spoonacular.com/food/ingredients/{id}/information?amount=100&unit=gram&apiKey={apiKey}");

            var nutrition = secondCall.GetProperty("nutrition").GetProperty("nutrients").EnumerateArray();

            foreach (var item in nutrition)
            {
                string name = item.GetProperty("name").ToString();
                double amount = item.GetProperty("amount").GetDouble();

                ing.Calories = name == "Calories" ? amount : ing.Calories;
                ing.Fat = name == "Fat" ? amount : ing.Fat;
                ing.Protein = name == "Protein" ? amount : ing.Protein;
                ing.Carb = name == "Carbohydrates" ? amount : ing.Carb;
            }

            _db.Ingredients.Add(ing);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var item = _db.Ingredients.FirstOrDefault(x => x.Id == id);
             _db.Ingredients.Remove(item);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

    }
}
