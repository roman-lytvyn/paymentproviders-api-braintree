using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ExternalProcessorResponseInput</c> input.</summary>
public class ExternalProcessorResponseInput
{
	[JsonProperty("avsResponseCode")]
	public string? AvsResponseCode { get; set; }

	[JsonProperty("cvvResponseCode")]
	public string? CvvResponseCode { get; set; }
}
