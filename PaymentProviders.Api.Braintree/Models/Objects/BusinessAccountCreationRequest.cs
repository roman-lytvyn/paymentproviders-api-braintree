using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>BusinessAccountCreationRequest</c> type.</summary>
public class BusinessAccountCreationRequest
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("merchantAccount")]
	public MerchantAccount? MerchantAccount { get; set; }

	[JsonProperty("creationStatus")]
	public string? CreationStatus { get; set; }

	[JsonProperty("completedAt")]
	public string? CompletedAt { get; set; }

	[JsonProperty("submittedAt")]
	public string? SubmittedAt { get; set; }
}
