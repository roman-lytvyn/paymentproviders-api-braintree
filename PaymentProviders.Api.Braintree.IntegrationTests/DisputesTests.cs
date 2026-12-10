using PaymentProviders.Api.Braintree.Models;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

/// <summary>The dispute test card raises an open dispute as soon as it is charged; disputes cannot be removed afterwards.</summary>
public class DisputesTests : TestsBase
{
	[Test]
	public async Task OpenDispute_ReceivesAndLosesTextEvidenceAndIsFinalized()
	{
		await using var customer = await CustomerScope.CreateAsync();
		var (transaction, dispute) = await OpenDisputeAsync(customer);

		var found = Ok(await Client.Disputes.SearchAsync(new DisputeSearchInput { Transaction = new DisputeTransactionSearchInput { TransactionId = new SearchValueInput { Is = transaction } } }, first: 5));
		Assert.That(found.Value!.Edges!.First().Node!.Status, Is.EqualTo(DisputeStatus.Open));

		var evidence = Ok(await Client.Disputes.CreateDisputeTextEvidenceAsync(new CreateDisputeTextEvidenceInput { DisputeId = dispute, Category = DisputeTextEvidenceCategory.PurchaserName, Content = "Jane Doe" }));
		Ok(await Client.Disputes.DeleteDisputeEvidenceAsync(new DeleteDisputeEvidenceInput { DisputeId = dispute, EvidenceId = evidence.Value!.Evidence!.Id }));
		foreach (var (category, content) in new[]
		{
			(DisputeTextEvidenceCategory.PurchaserName, "Jane Doe"),
			(DisputeTextEvidenceCategory.DownloadDateTime, "2026-01-15T10:00:00Z"),
			(DisputeTextEvidenceCategory.DeviceId, "device-1"),
			(DisputeTextEvidenceCategory.DeviceName, "Example Phone"),
			(DisputeTextEvidenceCategory.PurchaserIpAddress, "203.0.113.7"),
			(DisputeTextEvidenceCategory.PurchaserEmailAddress, "jane.doe@example.com"),
			(DisputeTextEvidenceCategory.GeographicalLocation, "Chicago, IL")
		})
			Ok(await Client.Disputes.CreateDisputeTextEvidenceAsync(new CreateDisputeTextEvidenceInput { DisputeId = dispute, Category = category, Content = content }));
		Ok(await Client.Disputes.FinalizeDisputeAsync(new FinalizeDisputeInput { DisputeId = dispute }));
	}

	[Test]
	public async Task OpenDispute_IsAccepted()
	{
		await using var customer = await CustomerScope.CreateAsync();
		var (_, dispute) = await OpenDisputeAsync(customer);
		Ok(await Client.Disputes.AcceptDisputeAsync(new AcceptDisputeInput { DisputeId = dispute }));
	}

	[Test]
	public async Task FileEvidence_IsRefusedByTheSandbox()
	{
		await using var customer = await CustomerScope.CreateAsync();
		var (_, dispute) = await OpenDisputeAsync(customer);
		var png = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==");
		Refused(await Client.Disputes.CreateDisputeFileEvidenceAsync(new CreateDisputeFileEvidenceInput { DisputeId = dispute, Category = DisputeFileEvidenceCategory.General }, new BraintreeFile(new MemoryStream(png), "proof.png")));
		await Client.Disputes.AcceptDisputeAsync(new AcceptDisputeInput { DisputeId = dispute });
	}

	[Test]
	public async Task UnknownDispute_IsRefused()
	{
		Refused(await Client.Disputes.AcceptDisputeAsync(new AcceptDisputeInput { DisputeId = "unknown" }));
		Refused(await Client.Disputes.FinalizeDisputeAsync(new FinalizeDisputeInput { DisputeId = "unknown" }));
		Refused(await Client.Disputes.CreateDisputeTextEvidenceAsync(new CreateDisputeTextEvidenceInput { DisputeId = "unknown", Content = "x" }));
		Refused(await Client.Disputes.DeleteDisputeEvidenceAsync(new DeleteDisputeEvidenceInput { DisputeId = "unknown", EvidenceId = "unknown" }));
		Refused(await Client.Disputes.SubmitDisputeFeedbackAsync(new SubmitDisputeFeedbackInput { ExternalTransactionId = "unknown", AmountDisputed = "1.00", DisputeReason = DisputeReason.Fraud, DisputeStatus = DisputeStatus.Open }));
	}
}
