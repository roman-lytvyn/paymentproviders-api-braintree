using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ConfirmMicroTransferAmountsInput</c> input.</summary>
public class ConfirmMicroTransferAmountsInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("verificationId")]
	public string? VerificationId { get; set; }

	[JsonProperty("amountsInCents")]
	public List<long>? AmountsInCents { get; set; }
}
