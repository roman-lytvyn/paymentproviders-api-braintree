using PaymentProviders.Api.Braintree.Models;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

public class CustomersTests : TestsBase
{
	[Test]
	public async Task Customer_IsCreatedChangedSearchedAndDeleted()
	{
		var id = await CreateCustomerAsync();
		try
		{
			var updated = Ok(await Client.Customers.UpdateCustomerAsync(new UpdateCustomerInput
			{
				CustomerId = id,
				Customer = new CustomerInput { Company = "Example Ltd" }
			}));
			Assert.That(updated.Value?.Customer?.Company, Is.EqualTo("Example Ltd"));
			var found = Ok(await Client.Customers.SearchAsync(new CustomerSearchInput { Id = new SearchValueInput { Is = id } }, first: 5));
			Assert.That(found.Value?.Edges, Is.Not.Empty);
		}
		finally
		{
			await DeleteCustomerAsync(id);
		}
	}

	[Test]
	public async Task UnknownCustomer_IsRefused()
	{
		Refused(await Client.Customers.DeleteCustomerAsync(new DeleteCustomerInput { CustomerId = "unknown-" + Guid.NewGuid().ToString("N") }));
	}

	[Test]
	public async Task CustomerWithVaultedCard_CannotBeDeletedBeforeTheCard()
	{
		await using var customer = await CustomerScope.CreateAsync();
		await customer.VaultCardAsync();
		Refused(await Client.Customers.DeleteCustomerAsync(new DeleteCustomerInput { CustomerId = customer.Id }));
	}
}
