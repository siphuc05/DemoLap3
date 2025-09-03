using System.ComponentModel;
using DemoLab.Models;
using Microsoft.AspNetCore.Mvc;

namespace DemoLab.ViewComponents
{
    public class HotProductViewComponent:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            // Tạm tạo list sản phẩm (sau này có thể lấy từ DB)
            var products = new List<Product>
            {
                new Product { Id=1, Name="Nồi cơm điện cao tần Nagakawa NAG0102", Image="/Image/Producs/b4.jpg"},
                new Product { Id=2, Name="Nồi cơm điện cao tần Nagakawa NAG0102", Image="/Image/Producs/b4.jpg"},
                new Product { Id=3, Name="Nồi cơm điện cao tần Nagakawa NAG0102", Image="/Image/Producs/b4.jpg"}
            };

            return View(products);
        }
    }
}
