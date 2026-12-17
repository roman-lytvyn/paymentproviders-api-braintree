using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalTransactionRiskContextInput</c> input.</summary>
public class PayPalTransactionRiskContextInput
{
	[JsonProperty("fields")]
	public List<PayPalTransactionRiskContextDataFieldInput>? Fields { get; set; }
}
