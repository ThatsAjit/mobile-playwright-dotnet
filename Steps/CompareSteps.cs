using MobileStoreTests.Pages;
using MobileStoreTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace MobileStoreTests.Steps;

[Binding]
public sealed class CompareSteps
{
    private readonly ScenarioState _state;
    private ComparePage? _compare;
    private string? _reviewReply;

    public CompareSteps(ScenarioState state)
    {
        _state = state;
    }

    [Given("I add the product to the comparison")]
    [When("I add the product to the comparison")]
    public Task WhenIAddTheProductToTheComparison() => _state.RequireProduct().AddToCompareAsync();

    [When("I open the comparison page")]
    public async Task WhenIOpenTheComparisonPage()
    {
        _compare = await new ComparePage(_state.Page).OpenAsync();
        _state.Current = _compare;
    }

    [When("I switch the currency to {string}")]
    public Task WhenISwitchTheCurrencyTo(string code) => _state.RequireProduct().SwitchCurrencyAsync(code);

    [When("I write a review as {string} rated {int} saying {string}")]
    public async Task WhenIWriteAReviewAsRatedSaying(string name, int rating, string text) =>
        _reviewReply = await _state.RequireProduct().WriteReviewAsync(name, rating, text);

    [Then("the comparison lists:")]
    public async Task ThenTheComparisonLists(DataTable table)
    {
        var rows = new List<(string, string)> { (table.Header.First(), table.Header.Last()) };
        rows.AddRange(table.Rows.Select(r => (r[0], r[1])));
        Assert.That(await _compare!.ProductNamesComparedAsync(), Is.EqualTo(rows.Select(r => r.Item1).ToList()), "Products compared");
        Assert.That(await _compare.PricesAsync(), Is.EqualTo(rows.Select(r => r.Item2).ToList()), "Prices compared");
    }

    [Then("the review warning is {string}")]
    public void ThenTheReviewWarningIs(string warning) => Assert.That(_reviewReply, Is.EqualTo(warning));
}
