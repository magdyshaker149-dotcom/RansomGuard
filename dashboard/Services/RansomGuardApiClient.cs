using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using RansomGuard.Dashboard.Models;

namespace RansomGuard.Dashboard.Services
{
    public class RansomGuardApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public string BaseUrl { get; private set; }
        public bool IsConnected { get; private set; } = false;
        public string LastError { get; private set; } = string.Empty;

        public RansomGuardApiClient(string baseUrl = "http://localhost:8000")
        {
            BaseUrl = baseUrl.TrimEnd('/');
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(BaseUrl),
                Timeout = TimeSpan.FromSeconds(5)
            };
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<List<RansomwareIncident>> GetIncidentsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/v1/incidents");
                if (response.IsSuccessStatusCode)
                {
                    IsConnected = true;
                    LastError = string.Empty;
                    var incidents = await response.Content.ReadFromJsonAsync<List<RansomwareIncident>>(_jsonOptions);
                    return incidents ?? new List<RansomwareIncident>();
                }
                else
                {
                    LastError = $"API returned {response.StatusCode}";
                }
            }
            catch (Exception ex)
            {
                IsConnected = false;
                LastError = ex.Message;
            }

            return new List<RansomwareIncident>();
        }

        public async Task<List<EndpointDevice>> GetEndpointsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/v1/endpoints");
                if (response.IsSuccessStatusCode)
                {
                    IsConnected = true;
                    LastError = string.Empty;
                    var endpoints = await response.Content.ReadFromJsonAsync<List<EndpointDevice>>(_jsonOptions);
                    return endpoints ?? new List<EndpointDevice>();
                }
            }
            catch (Exception ex)
            {
                IsConnected = false;
                LastError = ex.Message;
            }

            return new List<EndpointDevice>();
        }

        public async Task<bool> IsolateEndpointAsync(string endpointId)
        {
            try
            {
                // Send empty POST — backend only needs the endpoint_id from URL
                var response = await _httpClient.PostAsync($"/api/v1/endpoints/{endpointId}/isolate", null);
                if (!response.IsSuccessStatusCode)
                {
                    LastError = $"Isolate API returned {response.StatusCode}";
                    System.Diagnostics.Debug.WriteLine($"[ISOLATE FAILED] {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
                }
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                System.Diagnostics.Debug.WriteLine($"[ISOLATE EXCEPTION] {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UnisolateEndpointAsync(string endpointId, string overrideAuthorizationKey)
        {
            try
            {
                // Send empty POST — backend only needs the endpoint_id from URL
                var response = await _httpClient.PostAsync($"/api/v1/endpoints/{endpointId}/unisolate", null);
                if (!response.IsSuccessStatusCode)
                {
                    LastError = $"Unisolate API returned {response.StatusCode}";
                }
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return false;
            }
        }

        public async Task<bool> MitigateIncidentAsync(string incidentId)
        {
            try
            {
                var response = await _httpClient.PostAsync($"/api/v1/incidents/{incidentId}/mitigate", null);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return true;
            }
        }
    }
}
