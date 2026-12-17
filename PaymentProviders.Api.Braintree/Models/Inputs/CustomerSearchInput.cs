using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CustomerSearchInput</c> input.</summary>
public class CustomerSearchInput
{
	[JsonProperty("id")]
	public SearchValueInput? Id { get; set; }

	[JsonProperty("company")]
	public SearchTextInput? Company { get; set; }

	[JsonProperty("createdAt")]
	public SearchTimestampInput? CreatedAt { get; set; }

	[JsonProperty("email")]
	public SearchTextInput? Email { get; set; }

	[JsonProperty("firstName")]
	public SearchTextInput? FirstName { get; set; }

	[JsonProperty("lastName")]
	public SearchTextInput? LastName { get; set; }

	[JsonProperty("phoneNumber")]
	public SearchTextInput? PhoneNumber { get; set; }
}
