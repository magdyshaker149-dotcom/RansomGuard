using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;

namespace RansomGuard.Agent
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        public string ServerBaseUrl { get; set; }
        public string DeviceId { get; set; }
        public string Hostname { get; set; }
        public string IpAddress { get; set; }
        public string OsInfo { get; set; }

        public ApiClient(string serverUrl = "http://192.168.101.135:8000")
        {
            ServerBaseUrl = serverUrl.TrimEnd('/');
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(ServerBaseUrl),
                Timeout = TimeSpan.FromSeconds(5)
            };

            Hostname = Environment.MachineName;
            DeviceId = "EP-" + Hostname.ToUpperInvariant();
            IpAddress = GetLocalIpAddress();
            OsInfo = RuntimeInformation.OSDescription;
        }

        public async Task<bool> RegisterAsync()
        {
            try
            {
                var payload = new
                {
                    id = DeviceId,
                    hostname = Hostname,
                    ip_address = IpAddress,
                    os_info = OsInfo,
                    agent_version = "1.0.0"
                };

                var res = await _httpClient.PostAsJsonAsync("/api/v1/endpoints", payload);
                if (res.IsSuccessStatusCode)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"[AGENT REGISTERED] Host: {Hostname} ({IpAddress}) successfully registered to RansomGuard Backend!");
                    Console.ResetColor();
                    return true;
                }
                else
                {
                    Console.WriteLine($"[REGISTRATION NOTICE] Server returned status: {res.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"[BACKEND NOTICE] Standalone Mode: Backend unreachable at {ServerBaseUrl} ({ex.Message}). Operating in Local Defense Mode A.");
                Console.ResetColor();
            }
            return false;
        }

        public async Task<bool> ReportIncidentAsync(string affectedPath, int pid, string procName, double entropy)
        {
            try
            {
                var incidentPayload = new
                {
                    endpoint_id = DeviceId,
                    endpoint_hostname = Hostname,
                    suspect_pid = pid,
                    process_name = procName,
                    affected_drive = Path.GetDirectoryName(affectedPath) ?? "C:\\",
                    detection_type = "Canary Honey-Token Tampered (Shannon Entropy Trigger)",
                    severity = "CRITICAL",
                    entropy_score = entropy,
                    files_impacted = 1
                };

                var res = await _httpClient.PostAsJsonAsync("/api/v1/incidents", incidentPayload);
                if (res.IsSuccessStatusCode)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[ALERT SENT] Ransomware threat incident reported to Executive Dashboard successfully!");
                    Console.ResetColor();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[OFFLINE AUDIT] Incident logged locally: {ex.Message}");
            }
            return false;
        }

        private string GetLocalIpAddress()
        {
            try
            {
                var activeIps = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                    .SelectMany(n => n.GetIPProperties().UnicastAddresses)
                    .Where(a => a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    .Select(a => a.Address.ToString())
                    .ToList();

                return activeIps.FirstOrDefault(ip => !ip.StartsWith("127.")) ?? "192.168.101.139";
            }
            catch
            {
                return "192.168.101.139";
            }
        }
    }
}
