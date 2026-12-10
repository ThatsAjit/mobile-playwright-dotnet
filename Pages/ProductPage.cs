using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace MobileStoreTests.Pages;

/// <summary>Product details (route=product/product).</summary>
public class ProductPage : StorePage
{
    public ProductPage(IPage page) : base(page)
    {
    }

    private ILocator Name => Page.Locator("#content h1").First;
    private ILocator Price => Page.Locator("#content .list-unstyled h2").First;
    private ILocator AddToCartButton => Page.Locator("#button-cart");

    public async Task<ProductPage> WaitForLoadAsync()
    {
        await AddToCartButton.WaitForAsync();
        // The store binds its button handlers in scripts loaded at the end of the page; wait for the load event.
        await Page.WaitForLoadStateAsync(LoadState.Load);
        return this;
    }

    public async Task<string> NameAsync() => (await Name.InnerTextAsync()).Trim();

    public async Task<string> PriceAsync() => (await Price.InnerTextAsync()).Trim();

    /// <summary>Adds the product to the comparison; the store confirms with an AJAX alert.</summary>
    public async Task<ProductPage> AddToCompareAsync()
    {
        await Page.Locator("button[onclick^='compare.add']").First.ClickAsync(); // the related-products strip repeats the button
        await SuccessAlert.WaitForAsync();
        return this;
    }

    /// <summary>Switches the store currency (EUR, GBP, USD) through the header dropdown; the page reloads with converted prices.</summary>
    public async Task<ProductPage> SwitchCurrencyAsync(string code)
    {
        await Page.Locator("#form-currency .dropdown-toggle").ClickAsync();
        await Page.RunAndWaitForNavigationAsync(() => Page.Locator($"#form-currency button[name='{code}']").ClickAsync());
        return await WaitForLoadAsync();
    }

    /// <summary>Submits the review form on the Reviews tab; a rating of 0 leaves the stars unselected. Returns the store's reply.</summary>
    public async Task<string> WriteReviewAsync(string name, int rating, string text)
    {
        await Page.Locator("a[href='#tab-review']").ClickAsync();
        await Page.Locator("#input-name").FillAsync(name);
        await Page.Locator("#input-review").FillAsync(text);
        if (rating > 0)
        {
            await Page.Locator($"input[name='rating'][value='{rating}']").CheckAsync(new() { Force = true });
        }
        await Page.Locator("#button-review").ClickAsync();
        var alert = Page.Locator("#tab-review .alert, #form-review ~ .alert").First;
        await alert.WaitForAsync();
        return (await alert.InnerTextAsync()).Replace("×", "").Trim();
    }

    /// <summary>Adds one unit; the store confirms with an AJAX alert and updates the header cart total.</summary>
    public async Task<ProductPage> AddToCartAsync()
    {
        await AddToCartButton.ClickAsync();
        await SuccessAlert.WaitForAsync();
        await Expect(CartTotal).Not.ToHaveTextAsync(new System.Text.RegularExpressions.Regex("^\\s*0 item"));
        return this;
    }
}
