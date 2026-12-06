using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateRecurringBillingSubscriptionOptionsInput</c> input.</summary>
public class UpdateRecurringBillingSubscriptionOptionsInput
{
	[JsonProperty("prorateCharges")]
	public bool? ProrateCharges { get; set; }

	[JsonProperty("revertSubscriptionOnProrationFailure")]
	public bool? RevertSubscriptionOnProrationFailure { get; set; }
}
