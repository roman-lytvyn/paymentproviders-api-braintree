using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateTransactionPackageTrackingInput</c> input.</summary>
public class CreateTransactionPackageTrackingInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("transactionId")]
	public string? TransactionId { get; set; }

	[JsonProperty("trackingNumber")]
	public string? TrackingNumber { get; set; }

	[JsonProperty("carrier")]
	public string? Carrier { get; set; }

	[JsonProperty("notifyPayer")]
	public bool? NotifyPayer { get; set; }

	[JsonProperty("lineItems")]
	public List<TransactionPackageTrackingLineItemInput>? LineItems { get; set; }
}
