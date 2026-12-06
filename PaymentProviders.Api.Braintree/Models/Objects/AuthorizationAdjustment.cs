using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>AuthorizationAdjustment</c> type.</summary>
public class AuthorizationAdjustment
{
	[JsonProperty("amount")]
	public MonetaryAmount? Amount { get; set; }

	[JsonProperty("successful")]
	public bool? Successful { get; set; }

	[JsonProperty("timestamp")]
	public string? Timestamp { get; set; }

	[JsonProperty("processorResponse")]
	public TransactionAuthorizationAdjustmentProcessorResponse? ProcessorResponse { get; set; }
}
