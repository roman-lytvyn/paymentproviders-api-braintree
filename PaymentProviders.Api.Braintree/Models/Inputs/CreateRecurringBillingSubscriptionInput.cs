using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateRecurringBillingSubscriptionInput</c> input.</summary>
public class CreateRecurringBillingSubscriptionInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("planId")]
	public string? PlanId { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("descriptor")]
	public RecurringBillingSubscriptionDescriptorInput? Descriptor { get; set; }

	[JsonProperty("price")]
	public string? Price { get; set; }

	[JsonProperty("numberOfBillingCycles")]
	public long? NumberOfBillingCycles { get; set; }

	[JsonProperty("options")]
	public RecurringBillingSubscriptionOptionsInput? Options { get; set; }

	[JsonProperty("payPalDescription")]
	public string? PayPalDescription { get; set; }

	[JsonProperty("modifications")]
	public RecurringBillingSubscriptionModificationInput? Modifications { get; set; }
}
