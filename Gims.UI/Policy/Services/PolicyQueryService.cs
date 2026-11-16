using System.Net.Http.Json;
using Gims.Contracts.Policy;

namespace Gims.UI.Policy.Services;

public class PolicyQueryService
{
    private readonly HttpClient _http;

    public PolicyQueryService(HttpClient http)
    {
        _http = http;
    }

    // ✅ GET ALL POLICIES
    public async Task<List<PolicyVm>> GetPoliciesAsync()
    {
        var result = await _http.GetFromJsonAsync<List<PolicyVm>>("api/policies");
        return result ?? new List<PolicyVm>();
    }

    // ✅ GET POLICY BY ID (temporary approach)
    public async Task<PolicyVm?> GetPolicyByIdAsync(Guid policyId)
    {
        var policies = await GetPoliciesAsync();
        return policies.FirstOrDefault(p => p.PolicyId == policyId);
    }

    // ✅ GET POLICY SUMMARY
    public async Task<PolicySummaryDto> GetPolicySummaryAsync(Guid policyId)
    {
        var result = await _http.GetFromJsonAsync<PolicySummaryDto>(
            $"api/policies/{policyId}/summary");

        if (result == null)
            throw new Exception("Summary not found");

        return result;
    }
    public async Task<List<PolicyEndorsementDto>>
    GetPolicyEndorsementsAsync(Guid policyId)
    {
        var result =
            await _http.GetFromJsonAsync<List<PolicyEndorsementDto>>(
                $"api/policies/{policyId}/endorsements");

        return result ?? new();
    }

    public async Task<List<PolicyRiskDto>>
        GetPolicyRisksAsync(Guid policyId)
    {
        var result =
            await _http.GetFromJsonAsync<List<PolicyRiskDto>>(
                $"api/policies/{policyId}/risks");

        return result ?? new();
    }
}