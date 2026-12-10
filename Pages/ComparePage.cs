using Microsoft.Playwright;
using MobileStoreTests.Support;

namespace MobileStoreTests.Pages;

/// <summary>Product comparison (route=product/compare): one column per product, one row per attribute.</summary>
public class ComparePage : StorePage
{
    public ComparePage(IPage page) : base(page)
    {
    }

    private ILocator ProductNames => Page.Locator("xpath=//div[@id='content']//table//tr[td[1][normalize-space()='Product']]/td[position()>1]//strong");
    private ILocator Prices => Page.Locator("xpath=//div[@id='content']//table//tr[td[1][normalize-space()='Price']]/td[position()>1]");

    public async Task<ComparePage> OpenAsync()
    {
        await Page.GotoAsync(TestConfig.BaseUrl.TrimEnd('/') + "/index.php?route=product/compare");
        await ContentHeading.WaitForAsync();
        return this;
    }

    public async Task<IReadOnlyList<string>> ProductNamesComparedAsync() => (await ProductNames.AllInnerTextsAsync()).Select(t => t.Trim()).ToList();

    public async Task<IReadOnlyList<string>> PricesAsync() => (await Prices.AllInnerTextsAsync()).Select(t => t.Trim()).ToList();
}
