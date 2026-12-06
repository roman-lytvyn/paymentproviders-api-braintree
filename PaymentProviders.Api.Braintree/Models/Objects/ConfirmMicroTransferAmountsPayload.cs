using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ConfirmMicroTransferAmountsPayload</c> type.</summary>
public class ConfirmMicroTransferAmountsPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("verification")]
	public Verification? Verification { get; set; }

	[JsonProperty("status")]
	public string? Status { get; set; }
}
