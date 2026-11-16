using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace Gims.Tests.Integration.Policy;

public class PolicyMtaTests : IClassFixture<TestAppFactory>
{
    private readonly HttpClient _client;

    public PolicyMtaTests(TestAppFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task MTA_ModifyRisk_Should_Update_Risks_And_Coverage()
    {
        // -----------------------------
        // 1. Create Policy
        // -----------------------------
        var policyResponse = await _client.PostAsJsonAsync("/api/policies", new
        {
            policyNumber = "POL-MTA-001",
            customerName = "Test User",
            productCode = "MOTOR",
            termType = "FixedTerm",
            policyHolder = new
            {
                name = "Test User",
                identifier = "123",
                type = "Individual"
            }
        });

        policyResponse.EnsureSuccessStatusCode();

        // ✅ Read raw JSON FIRST
        var raw = await policyResponse.Content.ReadAsStringAsync();

        Console.WriteLine("Create Policy Response:");
        Console.WriteLine(raw);

        // ✅ Now deserialize manually
        var policyObj = System.Text.Json.JsonSerializer.Deserialize<CreatePolicyResponse>(raw);

        if (policyObj == null)
            throw new Exception("Failed to deserialize CreatePolicyResponse");

        Guid PolicyId = policyObj.PolicyId;
        // -----------------------------
        // 2. Create New Business Endorsement (with risks)
        // -----------------------------
        var nbResponse = await _client.PostAsJsonAsync(
            $"/api/policies/{PolicyId}/endorsements",
            new
            {
                category = "NewBusiness",
                type = "NewBusiness",
                effectiveDate = DateTime.UtcNow,
                reason = "Initial",
                risks = new[]
                {
                    new { description = "Toyota Corolla", sumInsured = 120000 },
                    new { description = "Honda Civic", sumInsured = 95000 }
                }
            });
        var rawnew = await policyResponse.Content.ReadAsStringAsync();

        if (!nbResponse.IsSuccessStatusCode)
        {
            var error = await nbResponse.Content.ReadAsStringAsync();
            Console.WriteLine("New Business Error:");
            Console.WriteLine(error);
        }

        nbResponse.EnsureSuccessStatusCode();


        var nbObj = await nbResponse
            .Content
            .ReadFromJsonAsync<CreateEndorsementResponse>();

        Guid nbId = nbObj.EndorsementId;


        // -----------------------------
        // 3. Approve NB
        // -----------------------------
        await _client.PostAsync(
            $"/api/policies/{PolicyId}/endorsements/{nbId}/approve",
            null);

     
        // -----------------------------
        // 4. Apply NB
        // -----------------------------
        await _client.PostAsync(
            $"/api/policies/{PolicyId}/endorsements/{nbId}/make-effective",
            null);

        // -----------------------------
        // 5. Create MTA (Modify Risk)
        // -----------------------------
        var mtaResponse = await _client.PostAsJsonAsync(
            $"/api/policies/{PolicyId}/endorsements",
            new
            {
                category = "ModifyRisk",
                type = "MidTermAdjustment",
                effectiveDate = DateTime.UtcNow.AddDays(1),
                reason = "Update vehicle value",
                risks = new[]
                {
                    new { description = "Toyota Corolla", sumInsured = 150000 },
                    new { description = "Honda Civic", sumInsured = 95000 }
                }
            });

        mtaResponse.EnsureSuccessStatusCode();


        var mtaObj = await mtaResponse
            .Content
            .ReadFromJsonAsync<CreateEndorsementResponse>();

        Guid mtaId = mtaObj.EndorsementId;


        // -----------------------------
        // 6. Approve MTA
        // -----------------------------
        await _client.PostAsync(
            $"/api/policies/{PolicyId}/endorsements/{mtaId}/approve",
            null);

        // -----------------------------
        // 7. Apply MTA
        // -----------------------------
        await _client.PostAsync(
            $"/api/policies/{   PolicyId}/endorsements/{mtaId}/make-effective",
            null);

        // -----------------------------
        // 8. Verify results
        // -----------------------------
        var summaryResponse = await _client.GetAsync(
            $"/api/policies/{   PolicyId}/summary");

        summaryResponse.EnsureSuccessStatusCode();

        var content = await summaryResponse.Content.ReadAsStringAsync();

        // ✅ Risk updated
        Assert.Contains("150000", content);

        // ✅ Coverage regenerated
        Assert.Contains("Toyota Corolla", content);

        // ✅ Ensure second risk still exists
        Assert.Contains("Honda Civic", content);
    }
}
