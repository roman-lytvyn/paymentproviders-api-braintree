using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ThreeDSecureLookupCardholderInformationInput</c> input.</summary>
public class ThreeDSecureLookupCardholderInformationInput
{
	[JsonProperty("billingAddress")]
	public ThreeDSecureLookupBillingAddressInput? BillingAddress { get; set; }
}
