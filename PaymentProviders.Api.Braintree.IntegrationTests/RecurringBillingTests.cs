using PaymentProviders.Api.Braintree.Models;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

public class RecurringBillingTests : TestsBase
{
	private const string SubscriptionPlanName = "integration-tests-subscription-plan";

	private static CreateRecurringBillingSubscriptionPlanInput PlanInput(string name) => new()
	{
		Name = name,
		BillingFrequency = 1,
		NumberOfBillingCycles = 12,
		MonetaryAmount = new MonetaryAmountInput { Value = "10.00", CurrencyCode = "USD" }
	};

	/// <summary>A price no earlier charge had, so that the first charge is not rejected as a duplicate.</summary>
	internal static string UniquePrice() => $"{Random.Shared.Next(10, 90)}.{Random.Shared.Next(10, 99)}";

	[Test]
	public async Task Plan_IsCreatedChangedListedAndDeleted()
	{
		var id = Ok(await Client.RecurringBilling.CreateRecurringBillingSubscriptionPlanAsync(PlanInput(Unique("plan")))).Value!.Plan!.Id!;
		try
		{
			Ok(await Client.RecurringBilling.UpdateRecurringBillingSubscriptionPlanAsync(new UpdateRecurringBillingSubscriptionPlanInput { Id = id, Description = "Monthly" }));
			Ok(await Client.RecurringBilling.ListPlansAsync());
		}
		finally
		{
			Ok(await Client.RecurringBilling.DeleteRecurringBillingSubscriptionPlanAsync(new DeleteRecurringBillingSubscriptionPlanInput { Id = id }));
		}
	}

	[Test]
	public async Task AddOnTemplate_IsCreatedChangedListedAndDeleted()
	{
		var id = Ok(await Client.RecurringBilling.CreateRecurringBillingSubscriptionPlanAddOnTemplateAsync(new CreateRecurringBillingSubscriptionPlanAddOnTemplateInput { Name = Unique("addon"), Amount = "1.00" })).Value!.AddOn!.Id!;
		try
		{
			Ok(await Client.RecurringBilling.UpdateRecurringBillingSubscriptionPlanAddOnTemplateAsync(new UpdateRecurringBillingSubscriptionPlanAddOnTemplateInput { Id = id, Description = "Extra" }));
			Ok(await Client.RecurringBilling.ListPlanAddOnsAsync());
		}
		finally
		{
			Ok(await Client.RecurringBilling.DeleteRecurringBillingSubscriptionPlanAddOnTemplateAsync(new DeleteRecurringBillingSubscriptionPlanAddOnTemplateInput { Id = id }));
		}
	}

	[Test]
	public async Task DiscountTemplate_IsCreatedChangedListedAndDeleted()
	{
		var id = Ok(await Client.RecurringBilling.CreateRecurringBillingSubscriptionPlanDiscountTemplateAsync(new CreateRecurringBillingSubscriptionPlanDiscountTemplateInput { Name = Unique("disc"), Amount = "1.00" })).Value!.Discount!.Id!;
		try
		{
			Ok(await Client.RecurringBilling.UpdateRecurringBillingSubscriptionPlanDiscountTemplateAsync(new UpdateRecurringBillingSubscriptionPlanDiscountTemplateInput { Id = id, Description = "Promo" }));
			Ok(await Client.RecurringBilling.ListPlanDiscountsAsync());
		}
		finally
		{
			Ok(await Client.RecurringBilling.DeleteRecurringBillingSubscriptionPlanDiscountTemplateAsync(new DeleteRecurringBillingSubscriptionPlanDiscountTemplateInput { Id = id }));
		}
	}

	/// <summary>A plan with subscriptions cannot be deleted, so the subscription tests share one plan.</summary>
	internal static async Task<string> SubscriptionPlanAsync()
	{
		var plans = Ok(await Client.RecurringBilling.ListPlansAsync());
		var existing = plans.Value?.Plans?.FirstOrDefault(plan => plan.Name == SubscriptionPlanName)?.Id;
		return existing ?? Ok(await Client.RecurringBilling.CreateRecurringBillingSubscriptionPlanAsync(PlanInput(SubscriptionPlanName))).Value!.Plan!.Id!;
	}

	[Test]
	public async Task Subscription_IsCreatedChangedSearchedAndCancelled()
	{
		var plan = await SubscriptionPlanAsync();
		await using var customer = await CustomerScope.CreateAsync();
		var method = await customer.VaultCardAsync();

		var subscription = Ok(await Client.RecurringBilling.CreateRecurringBillingSubscriptionAsync(new CreateRecurringBillingSubscriptionInput { PlanId = plan, PaymentMethodId = method, Price = UniquePrice() })).Value!.Subscription!.Id!;
		try
		{
			Ok(await Client.RecurringBilling.UpdateRecurringBillingSubscriptionAsync(new UpdateRecurringBillingSubscriptionInput { SubscriptionId = subscription, Price = "11.00" }));
			Ok(await Client.RecurringBilling.SearchSubscriptionsAsync(new RecurringBillingSubscriptionSearchInput(), first: 5));
			Refused(await Client.RecurringBilling.ChargeRecurringBillingSubscriptionAsync(new ChargeRecurringBillingSubscriptionInput { SubscriptionId = subscription, Amount = "3.00" }));
		}
		finally
		{
			Ok(await Client.RecurringBilling.CancelRecurringBillingSubscriptionAsync(new CancelRecurringBillingSubscriptionInput { SubscriptionId = subscription }));
		}
	}

	[Test]
	public async Task PlanWithSubscriptions_CannotBeDeleted()
	{
		var plan = await SubscriptionPlanAsync();
		await using var customer = await CustomerScope.CreateAsync();
		var subscription = Ok(await Client.RecurringBilling.CreateRecurringBillingSubscriptionAsync(new CreateRecurringBillingSubscriptionInput { PlanId = plan, PaymentMethodId = await customer.VaultCardAsync(), Price = UniquePrice() })).Value!.Subscription!.Id!;
		Ok(await Client.RecurringBilling.CancelRecurringBillingSubscriptionAsync(new CancelRecurringBillingSubscriptionInput { SubscriptionId = subscription }));
		Refused(await Client.RecurringBilling.DeleteRecurringBillingSubscriptionPlanAsync(new DeleteRecurringBillingSubscriptionPlanInput { Id = plan }));
	}
}
