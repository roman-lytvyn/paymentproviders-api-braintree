using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ThreeDSecureLookupClientInformationInput</c> input.</summary>
public class ThreeDSecureLookupClientInformationInput
{
	[JsonProperty("sdkVersion")]
	public string? SdkVersion { get; set; }

	[JsonProperty("requestedThreeDSecureVersion")]
	public string? RequestedThreeDSecureVersion { get; set; }

	[JsonProperty("issuerDeviceDataCollectionMillisecondsElapsed")]
	public long? IssuerDeviceDataCollectionMillisecondsElapsed { get; set; }

	[JsonProperty("issuerDeviceDataCollectionResult")]
	public bool? IssuerDeviceDataCollectionResult { get; set; }

	[JsonProperty("threeDSecureServerDeviceDataCollectionMillisecondsElapsed")]
	public long? ThreeDSecureServerDeviceDataCollectionMillisecondsElapsed { get; set; }
}
