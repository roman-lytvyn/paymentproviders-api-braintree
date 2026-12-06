using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ClientTokenInput</c> input.</summary>
public class ClientTokenInput
{
	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("customerId")]
	public string? CustomerId { get; set; }

	[JsonProperty("version")]
	public long? Version { get; set; }

	[JsonProperty("domains")]
	public List<string>? Domains { get; set; }

	[JsonProperty("failOnDuplicatePaymentMethodForCustomer")]
	public bool? FailOnDuplicatePaymentMethodForCustomer { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }
}
