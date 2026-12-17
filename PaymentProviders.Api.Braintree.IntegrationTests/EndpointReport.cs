namespace PaymentProviders.Api.Braintree.IntegrationTests;

/// <summary>
/// After a run, writes one line per operation (query or mutation) of the client: <c>OK</c> (Braintree carried out a
/// call), <c>REFUSED</c> or <c>NOT-RUN</c> (listed in <see cref="SandboxLimits"/> with the reason), <c>MISSING</c> (no
/// result and no reason) or <c>STALE</c> (listed as a limit although a call succeeded). The pipeline fails on the last
/// two. The report goes to the file named by <c>ENDPOINT_REPORT</c>, or next to the test assembly.
/// </summary>
[SetUpFixture]
public class EndpointReport
{
	[OneTimeTearDown]
	public void Write()
	{
		if (EndpointRecorder.Calls.IsEmpty)
			return;

		var operations = Operations.All();
		var results = EndpointRecorder.Calls.ToLookup(call => call.Operation);

		var lines = operations.Select(operation =>
		{
			var calls = results[operation].ToList();
			var succeeded = calls.Any(call => call.Succeeded);
			var seen = calls.Count > 0 ? $" [{calls.Count(call => call.Succeeded)}/{calls.Count} ok]" : "";
			if (SandboxLimits.Reasons.TryGetValue(operation, out var reason))
				return $"{(succeeded ? "STALE" : calls.Count > 0 ? "REFUSED" : "NOT-RUN")} {operation}{seen} - {reason}";
			if (!succeeded && calls.Count > 0 && SandboxLimits.DependingOnData.TryGetValue(operation, out var dependency))
				return $"REFUSED {operation}{seen} - {dependency}";
			return $"{(succeeded ? "OK" : "MISSING")} {operation}{seen}";
		}).ToList();

		var totals = lines.GroupBy(line => line.Split(' ')[0]).Select(group => $"{group.Key} {group.Count()}");
		lines.Insert(0, $"# {operations.Count} operations: {string.Join(", ", totals)}");

		var path = Environment.GetEnvironmentVariable("ENDPOINT_REPORT");
		if (string.IsNullOrWhiteSpace(path))
			path = Path.Combine(AppContext.BaseDirectory, "endpoints.txt");
		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
		File.WriteAllLines(path, lines);
	}
}
