using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Braintree;

/// <summary>Details of a <see cref="BraintreeGraphQLError"/>.</summary>
public class BraintreeErrorExtensions
{
	/// <summary>Kind of the error, see <see cref="BraintreeErrorClasses"/>.</summary>
	[JsonProperty("errorClass")]
	public string? ErrorClass { get; set; }

	/// <summary>Deprecated by Braintree in favor of <see cref="ErrorClass"/>.</summary>
	[JsonProperty("errorType")]
	public string? ErrorType { get; set; }

	[JsonProperty("legacyCode")]
	public string? LegacyCode { get; set; }

	/// <summary>Path of the input field that was rejected.</summary>
	[JsonProperty("inputPath")]
	public JArray? InputPath { get; set; }
}
