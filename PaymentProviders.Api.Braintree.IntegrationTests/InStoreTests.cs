using PaymentProviders.Api.Braintree.Models;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

public class InStoreTests : TestsBase
{
	[Test]
	public async Task Location_IsCreatedChangedListedSearchedAndDeleted()
	{
		var id = Ok(await Client.InStore.CreateInStoreLocationAsync(new CreateInStoreLocationInput
		{
			Location = new InStoreLocationInput
			{
				Name = Unique("loc"), InternalName = Unique("internal"), EnableQRCodePayments = false,
				Address = new InStoreLocationAddressInput { StreetAddress = "1 Main St", Locality = "Chicago", Region = "IL", PostalCode = "60601", CountryCode = "US" }
			}
		})).Value!.Location!.Id!;
		try
		{
			Ok(await Client.InStore.UpdateInStoreLocationAsync(new UpdateInStoreLocationInput { LocationId = id, Location = new InStoreLocationUpdateInput { Name = Unique("loc") } }));
			Ok(await Client.InStore.ListLocationsAsync(first: 5));
			Ok(await Client.InStore.SearchLocationsAsync(new InStoreLocationSearchInput(), first: 5));
			Ok(await Client.InStore.SearchReadersAsync(new InStoreReaderSearchInput(), first: 5));
		}
		finally
		{
			Ok(await Client.InStore.DeleteInStoreLocationAsync(new DeleteInStoreLocationInput { LocationId = id }));
		}
	}

	[Test]
	public async Task Reader_IsRefusedWhenNoneIsPaired()
	{
		Refused(await Client.InStore.PairInStoreReaderAsync(new PairInStoreReaderInput { UserCode = "000000", Reader = new InStoreReaderSetupInput { LocationId = "unknown", Name = "Example" } }));
		Refused(await Client.InStore.PingReaderAsync("unknown"));
		Refused(await Client.InStore.UpdateInStoreReaderAsync(new UpdateInStoreReaderInput { ReaderId = "unknown", Name = "Example" }));
	}
}
