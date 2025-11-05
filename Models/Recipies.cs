using System.ComponentModel.DataAnnotations;

namespace CourseProject.Models
{
    public class Recipies
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public double Fat { get; set; }
        public double Calories { get; set; }
        public double Protein { get; set; }
        public double Carb { get; set; }
        public string AllIngredients { get; set; }

    }
}
