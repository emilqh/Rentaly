using Rentaly.DataContext.Entities;

namespace Rentaly.Models
{
    public class HomeViewModel
    {
        public List<Category> Categories { get; set; } = [];
        public List<Car> Cars { get; set; } = [];
    }
}
