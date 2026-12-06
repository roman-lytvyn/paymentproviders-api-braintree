using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CustomerInput</c> input.</summary>
public class CustomerInput
{
	[JsonProperty("company")]
	public string? Company { get; set; }

	[JsonProperty("customFields")]
	public List<CustomFieldInput>? CustomFields { get; set; }

	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("firstName")]
	public string? FirstName { get; set; }

	[JsonProperty("lastName")]
	public string? LastName { get; set; }

	[JsonProperty("phoneNumber")]
	public string? PhoneNumber { get; set; }

	[JsonProperty("fax")]
	public string? Fax { get; set; }

	[JsonProperty("website")]
	public string? Website { get; set; }

	[JsonProperty("taxIdentifiers")]
	public List<CustomerTaxIdentifierInput>? TaxIdentifiers { get; set; }
}
