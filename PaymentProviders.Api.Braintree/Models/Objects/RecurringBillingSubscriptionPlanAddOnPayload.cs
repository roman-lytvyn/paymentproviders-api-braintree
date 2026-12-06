using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionPlanAddOnPayload</c> type.</summary>
public class RecurringBillingSubscriptionPlanAddOnPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("addOn")]
	public RecurringBillingSubscriptionPlanAddOn? AddOn { get; set; }
}
