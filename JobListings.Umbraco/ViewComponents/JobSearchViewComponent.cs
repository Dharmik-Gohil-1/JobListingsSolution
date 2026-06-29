using Microsoft.AspNetCore.Mvc;

namespace JobListings.Umbraco.ViewComponents
{
    public class JobSearchViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
