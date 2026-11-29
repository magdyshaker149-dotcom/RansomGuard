using System;
using System.Threading;
using System.Threading.Tasks;

namespace RansomGuard.Agent
{
    internal class Program
    {
        private static ApiClient? _apiClient;
        private static CanaryEngine? _canaryEngine;

        static async Task Main(string[] args)
        {
            Console.Title = "RansomGuard Local Defense Agent (Endpoint Protection Engine)";

            PrintBanner();

            string serverUrl = args.Length > 0 ? args[0] : "http://192.168.101.135:8000";

            Console.WriteLine($"[INIT] Target Central Server: {serverUrl}");
            Console.WriteLine($"[INIT] Local Host: {Environment.MachineName}");
            Console.WriteLine("------------------------------------------------------------");

            // 1. Initialize API Client and auto-register with server
            _apiClient = new ApiClient(serverUrl);
            await _apiClient.RegisterAsync();

            // 2. Initialize Canary Honey-Token Engine
            _canaryEngine = new CanaryEngine();
            _canaryEngine.ThreatDetected += OnCanaryThreatDetected;
            _canaryEngine.InitializeCanaries();

            Console.WriteLine("------------------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("[STATUS] REAL-TIME DEFENSE SHIELD: ARMED & ACTIVE");
            Console.WriteLine("[STATUS] Monitoring file activities and canary tripwires...");
            Console.WriteLine("[INFO] Press CTRL+C to terminate agent.");
            Console.ResetColor();

            // Heartbeat background loop
            while (true)
            {
                await Task.Delay(15000);
                await _apiClient.RegisterAsync();
            }
        }

        private static async void OnCanaryThreatDetected(object? sender, ThreatEventArgs e)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n============================================================");
            Console.WriteLine("🚨 [RANSOMWARE ALERT DETECTED] CANARY TRIPWIRE COMPROMISED!");
            Console.WriteLine($"Affected File:  {e.FilePath}");
            Console.WriteLine($"Event Action:   {e.EventType}");
            Console.WriteLine($"Shannon Entropy: {e.EntropyScore:F2} (High Entropy / Suspected Encryption)");
            Console.ResetColor();

            // 1. Local Incident Response (Kill suspect process)
            var suspect = ProcessHunter.HuntAndKillThreat(e.FilePath);

            // 2. Network Incident Reporting (Send to Dashboard)
            if (_apiClient != null)
            {
                await _apiClient.ReportIncidentAsync(e.FilePath, suspect.Pid, suspect.ProcessName, e.EntropyScore);
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("🛡️ [CONTAINMENT] Local threats neutralized and alert broadcasted.");
            Console.WriteLine("============================================================\n");
            Console.ResetColor();
        }

        private static void PrintBanner()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
╔══════════════════════════════════════════════════════════════╗
║   RANSOMGUARD — LOCAL ENDPOINT DEFENSE AGENT (v1.0.0-PROD)   ║
║   Autonomous Behavioral Heuristics & Canary Honey-Tokens     ║
╚══════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
        }
    }
}
