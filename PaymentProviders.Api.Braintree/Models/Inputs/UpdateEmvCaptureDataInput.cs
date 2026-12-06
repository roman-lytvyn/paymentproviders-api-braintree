using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateEmvCaptureDataInput</c> input.</summary>
public class UpdateEmvCaptureDataInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("transactionId")]
	public string? TransactionId { get; set; }

	[JsonProperty("emvData")]
	public string? EmvData { get; set; }
}
