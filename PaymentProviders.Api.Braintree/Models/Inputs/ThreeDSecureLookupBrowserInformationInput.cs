using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ThreeDSecureLookupBrowserInformationInput</c> input.</summary>
public class ThreeDSecureLookupBrowserInformationInput
{
	[JsonProperty("javaEnabled")]
	public bool? JavaEnabled { get; set; }

	[JsonProperty("javascriptEnabled")]
	public bool? JavascriptEnabled { get; set; }

	[JsonProperty("acceptHeader")]
	public string? AcceptHeader { get; set; }

	[JsonProperty("language")]
	public string? Language { get; set; }

	[JsonProperty("colorDepth")]
	public long? ColorDepth { get; set; }

	[JsonProperty("screenHeight")]
	public long? ScreenHeight { get; set; }

	[JsonProperty("screenWidth")]
	public long? ScreenWidth { get; set; }

	[JsonProperty("timeZone")]
	public long? TimeZone { get; set; }

	[JsonProperty("userAgent")]
	public string? UserAgent { get; set; }
}
