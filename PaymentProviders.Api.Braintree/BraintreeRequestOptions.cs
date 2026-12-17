namespace PaymentProviders.Api.Braintree;

/// <summary>Options of a single call.</summary>
public class BraintreeRequestOptions
{
	/// <summary>
	/// The fields to ask for, written as GraphQL without the surrounding braces, such as
	/// <c>transaction { id status }</c>. It replaces the whole default selection of the operation. Searches select
	/// inside the connection: <c>edges { node { id } } pageInfo { hasNextPage endCursor }</c>. Operations that return a
	/// plain value, such as <c>ping</c>, ignore it.
	/// </summary>
	public string? Selection { get; set; }
}
