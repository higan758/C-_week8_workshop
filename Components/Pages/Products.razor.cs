using Microsoft.AspNetCore.Components;
using Workshop8.Components.NewFolder;

namespace Workshop8.Pages;

public partial class Products : ComponentBase
{
    protected List<Product> ProductsList { get; set; } = new()
    {
        new Product { Name="iPhone 15", Price=999m, Likes=120, ImageUrl="https://www.macsupportnepal.com/uploads/posts/Apple-iPhone-15-lineup-color-lineup-230912_big.jpg.large1701150567.jpg" },
        new Product { Name="MacBook Pro", Price=1999m, Likes=95, ImageUrl="https://www.macsupportnepal.com/uploads/posts/mbp14-silver-select-202410-1732786863.jpeg" },
        new Product { Name="AirPods Pro", Price=249m, Likes=210, ImageUrl="https://cdn.i-scmp.com/sites/default/files/d8/images/methode/2019/11/01/fca6da0e-fc77-11e9-acf9-cafedce87d15_image_hires_154757.jpg" },
        new Product { Name="Apple Watch", Price=399m, Likes=180, ImageUrl="https://media.gadgetbytenepal.com/2022/05/Apple-Watch-Series-7-Blue.jpg" },
        new Product { Name="iPad Air", Price=599m, Likes=160, ImageUrl="https://s.yimg.com/ny/api/res/1.2/Blw4etJtfN8.sRsI7avAnQ--/YXBwaWQ9aGlnaGxhbmRlcjt3PTEyNDI7aD04Mjg-/https://s.yimg.com/os/creatr-uploaded-images/2024-05/8c3bd270-113e-11ef-bff9-4f2a15b7df52" }
    };
}
