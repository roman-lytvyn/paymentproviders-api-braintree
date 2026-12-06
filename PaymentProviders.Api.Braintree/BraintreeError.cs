namespace PaymentProviders.Api.Braintree;

/// <summary>Why a call failed.</summary>
public class BraintreeError
{
	/// <summary>The <c>errors</c> of the GraphQL answer; empty when the answer was not a GraphQL one.</summary>
	public List<BraintreeGraphQLError> Errors { get; set; } = new();

	/// <summary>The first message, or the body when the answer could not be read.</summary>
	public string? Message { get; set; }

	/// <summary>Whether one of the errors has the class, see <see cref="BraintreeErrorClasses"/>.</summary>
	public bool Is(string errorClass) => Errors.Any(error => error.Extensions?.ErrorClass == errorClass);

	public override string ToString() =>
		Errors.Count > 0 ? string.Join(" ", Errors.Select(error => error.ToString())) : Message ?? "";
}
