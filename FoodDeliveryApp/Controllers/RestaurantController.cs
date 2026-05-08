using Microsoft.AspNetCore.Mvc;

namespace FoodDeliveryApp.Controllers
{
    [Route("restaurant")]
    public class RestaurantController : Controller
    {
        // ATTRIBUTE ROUTE
        [Route("menu")]
        [HttpGet("/order-food")]
        public IActionResult Menu()
        {
            return Content("Restaurant Menu");
        }


        // ROUTE CONSTRAINT
        [Route("details/{id:int}")]
        public IActionResult Details(int id)
        {
            return Content("Restaurant Details ID: " + id);
        }
    }
}