using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>Customer operations.</summary>
public partial class CustomersService
{
	private readonly BraintreeTransport _transport;

	internal CustomersService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>createCustomer</c> mutation.</summary>
	public Task<BraintreeResponse<CreateCustomerPayload>> CreateCustomerAsync(CreateCustomerInput? input = null, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<CreateCustomerPayload>("createCustomer", CustomersDocuments.CreateCustomer, CustomersDocuments.CreateCustomerSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>updateCustomer</c> mutation.</summary>
	public Task<BraintreeResponse<UpdateCustomerPayload>> UpdateCustomerAsync(UpdateCustomerInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<UpdateCustomerPayload>("updateCustomer", CustomersDocuments.UpdateCustomer, CustomersDocuments.UpdateCustomerSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>deleteCustomer</c> mutation.</summary>
	public Task<BraintreeResponse<DeleteCustomerPayload>> DeleteCustomerAsync(DeleteCustomerInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<DeleteCustomerPayload>("deleteCustomer", CustomersDocuments.DeleteCustomer, CustomersDocuments.DeleteCustomerSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>customers</c> query.</summary>
	public Task<BraintreeResponse<CustomerConnection>> SearchAsync(CustomerSearchInput input, long? first = null, string? after = null, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<CustomerConnection>("customers", CustomersDocuments.Customers, CustomersDocuments.CustomersSelection, new Dictionary<string, object?> { ["input"] = input, ["first"] = first, ["after"] = after }, requestOptions, cancellationToken);
}
