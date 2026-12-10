namespace PaymentProviders.Api.Braintree.IntegrationTests;

public class RecurringBillingTests : TestsBase
{
	[Test]
	public async Task Plans_AddOnsAndDiscounts_AreListed()
	{
		Answered(await Client.RecurringBilling.ListPlansAsync());
		Answered(await Client.RecurringBilling.ListPlanAddOnsAsync());
		Answered(await Client.RecurringBilling.ListPlanDiscountsAsync());
		Answered(await Client.RecurringBilling.SearchSubscriptionsAsync(new Models.RecurringBillingSubscriptionSearchInput(), first: 5));
	}
}
