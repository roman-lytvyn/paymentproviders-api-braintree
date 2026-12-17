using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Braintree;

/// <summary>One entry of the <c>errors</c> of a GraphQL answer.</summary>
public class BraintreeGraphQLError
{
	[JsonProperty("message")]
	public string? Message { get; set; }

	/// <summary>Path of the answer field the error belongs to.</summary>
	[JsonProperty("path")]
	public JArray? Path { get; set; }

	[JsonProperty("locations")]
	public JArray? Locations { get; set; }

	[JsonProperty("extensions")]
	public BraintreeErrorExtensions? Extensions { get; set; }

	public override string ToString() =>
		Extensions?.ErrorClass == null ? Message ?? "" : $"{Extensions.ErrorClass}: {Message}";
}
