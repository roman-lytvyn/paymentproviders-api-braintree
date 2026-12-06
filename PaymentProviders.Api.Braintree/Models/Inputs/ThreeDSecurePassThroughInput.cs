using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ThreeDSecurePassThroughInput</c> input.</summary>
public class ThreeDSecurePassThroughInput
{
	[JsonProperty("eciFlag")]
	public string? EciFlag { get; set; }

	[JsonProperty("cavv")]
	public string? Cavv { get; set; }

	[JsonProperty("xId")]
	public string? XId { get; set; }

	[JsonProperty("threeDSecureServerTransactionId")]
	public string? ThreeDSecureServerTransactionId { get; set; }

	[JsonProperty("version")]
	public string? Version { get; set; }

	[JsonProperty("directoryServerResponse")]
	public string? DirectoryServerResponse { get; set; }

	[JsonProperty("cavvAlgorithm")]
	public string? CavvAlgorithm { get; set; }

	[JsonProperty("directoryServerTransactionId")]
	public string? DirectoryServerTransactionId { get; set; }

	[JsonProperty("network")]
	public string? Network { get; set; }
}
