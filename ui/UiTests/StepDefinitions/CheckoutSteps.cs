using OpenQA.Selenium;
using Reqnroll;
using UiTests.Models;
using UiTests.Pages;
using UiTests.Support;

namespace UiTests.StepDefinitions;

[Binding]
public sealed class CheckoutSteps(IWebDriver driver, ShoppingState state, IReqnrollOutputHelper output)
{
    private CheckoutCompletePage? _complete;

    [When("I check out with valid customer information")]
    public void WhenICheckOutWithValidCustomerInformation() =>
        state.Overview = StartCheckout().Fill(TestDataFactory.Customer()).Continue();

    [When("I try to check out with valid customer information")]
    public void WhenITryToCheckOutWithValidCustomerInformation() =>
        StartCheckout().Fill(TestDataFactory.Customer()).Submit();

    [When("I continue the checkout without customer information")]
    public void WhenIContinueTheCheckoutWithoutCustomerInformation() =>
        StartCheckout().ContinueExpectingError();

    [When("I check out with first name {string}, last name {string} and postal code {string}")]
    public void WhenICheckOutWith(string firstName, string lastName, string postalCode) =>
        StartCheckout().Fill(new CustomerInfo(firstName, lastName, postalCode)).ContinueExpectingError();

    [Then("I see the checkout error {string}")]
    public void ThenISeeTheCheckoutError(string expected) =>
        Assert.That(state.RequireInformation().ErrorMessage, Is.EqualTo(expected));

    [Then("I stay on the customer information step")]
    public void ThenIStayOnTheCustomerInformationStep() =>
        Assert.That(state.RequireInformation().IsStillOnInformationStep, Is.True, "Checkout must not advance.");

    [Then("I am not taken to the order overview")]
    public void ThenIAmNotTakenToTheOrderOverview() =>
        Assert.That(state.RequireInformation().IsOnOverviewStep, Is.False,
            "An order with an empty cart must not reach the overview step.");

    [Then("the overview lists exactly the selected products")]
    public void ThenTheOverviewListsExactlyTheSelectedProducts() =>
        Assert.That(state.RequireOverview().GetItems(), Is.EquivalentTo(state.SelectedProducts));

    [Then("the item total equals the sum of the selected product prices")]
    public void ThenTheItemTotalEqualsTheSumOfTheSelectedProductPrices() =>
        Assert.That(Summary().ItemTotal, Is.EqualTo(state.SelectedProducts.Sum(p => p.Price)));

    [Then("the item total plus tax equals the total")]
    public void ThenTheItemTotalPlusTaxEqualsTheTotal()
    {
        var summary = Summary();
        output.WriteLine($"Item total {summary.ItemTotal} + Tax {summary.Tax} = Total {summary.Total}");

        Assert.Multiple(() =>
        {
            Assert.That(summary.Tax, Is.GreaterThan(0m), "Tax must be a positive amount.");
            Assert.That(summary.ItemTotal + summary.Tax, Is.EqualTo(summary.Total), "Business rule: Subtotal + Tax = Total.");
        });
    }

    [When("I finish the purchase")]
    public void WhenIFinishThePurchase() => _complete = state.RequireOverview().Finish();

    [Then("I see the order confirmation {string}")]
    public void ThenISeeTheOrderConfirmation(string expected)
    {
        var complete = _complete ?? throw new InvalidOperationException("Finish the purchase first.");
        Assert.Multiple(() =>
        {
            Assert.That(complete.IsOnCompletePage, Is.True);
            Assert.That(complete.HeaderText, Is.EqualTo(expected));
        });
    }

    private CheckoutInformationPage StartCheckout()
    {
        state.Cart ??= new Header(driver).OpenCart();
        state.Information = state.Cart.Checkout();
        return state.Information;
    }

    private OrderSummary Summary() => state.RequireOverview().GetSummary();
}
