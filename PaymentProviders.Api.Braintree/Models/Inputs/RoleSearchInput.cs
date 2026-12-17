using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RoleSearchInput</c> input.</summary>
public class RoleSearchInput
{
	[JsonProperty("id")]
	public SearchValueInput? Id { get; set; }
}
