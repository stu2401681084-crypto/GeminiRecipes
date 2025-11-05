using System.ComponentModel.DataAnnotations;

namespace CourseProject.Models
{
    public class Ingredients
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public double Fat { get; set; }
        public double Calories { get; set; }
        public double Protein { get; set; }

        public double Carb { get; set; }

    }
}
