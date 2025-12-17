using Microsoft.AspNetCore.Components;
using Workshop8.Components.NewFolder;

namespace Workshop8.Components.Pages;

public partial class ProductCard
{
    [Parameter]
    public Product Item { get; set; } = default!;
}
