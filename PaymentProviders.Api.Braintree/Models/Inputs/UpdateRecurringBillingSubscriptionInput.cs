using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateRecurringBillingSubscriptionInput</c> input.</summary>
public class UpdateRecurringBillingSubscriptionInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("subscriptionId")]
	public string? SubscriptionId { get; set; }

	[JsonProperty("planId")]
	public string? PlanId { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("price")]
	public string? Price { get; set; }

	[JsonProperty("numberOfBillingCycles")]
	public long? NumberOfBillingCycles { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("payPalDescription")]
	public string? PayPalDescription { get; set; }

	[JsonProperty("modifications")]
	public RecurringBillingSubscriptionModificationInput? Modifications { get; set; }

	[JsonProperty("overrides")]
	public UpdateRecurringBillingSubscriptionOptionsInput? Overrides { get; set; }

	[JsonProperty("descriptor")]
	public RecurringBillingSubscriptionDescriptorInput? Descriptor { get; set; }
}
