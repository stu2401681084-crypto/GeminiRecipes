using CourseProject.AppDbContext;
using CourseProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders.Composite;
using NuGet.Protocol;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace CourseProject.Controllers
{
    public class RecipesController : Controller
    {
        private readonly AppDb db;
        public RecipesController(AppDb _db)
        {
            db = _db;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var item = await db.Recipes.ToListAsync();
            return View(item);
        }

        [HttpGet]
        public async Task<IActionResult> Generate()
        {
            var item = await db.Ingredients.ToListAsync();
            return View(item);
        }
        [HttpPost]
        public async Task<IActionResult> Generate(string prompt, int[] choosenIngredient)
        {
            string apiKey = "AIzaSyCqMR25vYcsgM6-NsvETiShEZ8Y83h2kxY";
            var client = new HttpClient();
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={apiKey}";
            var IngredientsIds = await db.Ingredients.Where(x => choosenIngredient.Contains(x.Id)).ToListAsync();
            string IngredientsNames = string.Join(",", IngredientsIds.Select(x => x.Name));

            var allPrompt = $"{prompt} use only those ingredients in your recipe!! {IngredientsNames}. Split to sections - " +
                $"Title: give title of the recipe," +
                $"Description: (the grams of every ingredients and small description to the recipe)," +
                $"Calories,Carbs,Protein,Fat - without any filler words like aproximetly or about just the numbers without the .g or .kg,"+
                $"RETURN EVERYTHING AS JSON" +
                $"The JSon should look like thiss formt - Title\"\": \"\"Your recipe title\"\",\r\n    \"\"Description\"\": \"\"ingredient1 50, ingredient2 100 ... short description\"\",\r\n    \"\"Calories\"\": 250,\r\n    \"\"Protein\"\": 15,\r\n    \"\"Fat\"\": 10,\r\n    \"\"Carbs\"\": 30\r\n";

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = allPrompt }
                        }
                    }
                }
            };
            
            var serialize = JsonSerializer.Serialize(payload);
            var stringConv = new StringContent(serialize);
            var send = await client.PostAsync(url, stringConv);
            var recive = await send.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(recive);

            var text = doc.RootElement.
                GetProperty("candidates")[0].
                GetProperty("content").
                GetProperty("parts")[0].
                GetProperty("text").
                GetString();
            
            var all = text.Replace("```json", "").Replace("```","").Trim();

            Console.WriteLine(all);
            var root = JsonDocument.Parse(all).RootElement;

            var recipe = new Recipies
            {
               Title = root.GetProperty("Title").GetString(),
               Description = root.GetProperty("Description").ToString(),
               Calories = root.GetProperty("Calories").GetDouble(),
               Protein = root.GetProperty("Protein").GetDouble(),
               Carb = root.GetProperty("Carbs").GetDouble(),
               Fat = root.GetProperty("Fat").GetDouble(),
               AllIngredients = IngredientsNames
            };


            await db.Recipes.AddAsync(recipe);
            await db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var item = db.Recipes.FirstOrDefault(x => x.Id == id);
            db.Recipes.Remove(item);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
