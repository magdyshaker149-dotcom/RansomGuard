using System;
using System.IO;
using System.Text;

namespace RansomGuard.Agent
{
    public class ThreatEventArgs : EventArgs
    {
        public string FilePath { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public double EntropyScore { get; set; }
        public bool IsCanaryHit { get; set; } = true;
    }

    public class CanaryEngine
    {
        public string CanaryDirectory { get; private set; }
        private FileSystemWatcher? _watcher;
        public event EventHandler<ThreatEventArgs>? ThreatDetected;

        public CanaryEngine(string? customPath = null)
        {
            CanaryDirectory = customPath ?? Path.Combine(Path.GetPathRoot(Environment.SystemDirectory) ?? "C:\\", "RansomGuard_Canary");
        }

        public void InitializeCanaries()
        {
            try
            {
                if (!Directory.Exists(CanaryDirectory))
                {
                    Directory.CreateDirectory(CanaryDirectory);
                }

                // Deploy 3 decoy honey-token files
                DeployDecoyFile("executive_passwords.docx", "CONFIDENTIAL: Internal Executive Credential Vault. Restricted Access.");
                DeployDecoyFile("q4_financial_statement_2026.xlsx", "CONFIDENTIAL REVENUE AND ASSET BALANCE SHEET - RANSOMGUARD CORP.");
                DeployDecoyFile("customer_database.sql", "CREATE TABLE Users (Id INT, FullName VARCHAR, SSN VARCHAR, CardNumber VARCHAR);");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[CANARY] Honey-token tripwires deployed in: {CanaryDirectory}");
                Console.ResetColor();

                StartWatcher();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[CANARY ERROR] Failed to deploy tripwire: {ex.Message}");
                Console.ResetColor();
            }
        }

        private void DeployDecoyFile(string fileName, string initialContent)
        {
            string filePath = Path.Combine(CanaryDirectory, fileName);
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, initialContent, Encoding.UTF8);
            }
        }

        private void StartWatcher()
        {
            _watcher = new FileSystemWatcher(CanaryDirectory)
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size,
                Filter = "*.*",
                EnableRaisingEvents = true
            };

            _watcher.Changed += OnFileChanged;
            _watcher.Renamed += OnFileRenamed;
            _watcher.Deleted += OnFileDeleted;
        }

        private void OnFileChanged(object sender, FileSystemEventArgs e)
        {
            HandleCanaryTrigger(e.FullPath, "MODIFIED / TAMPERED");
        }

        private void OnFileRenamed(object sender, RenamedEventArgs e)
        {
            HandleCanaryTrigger(e.FullPath, $"RENAMED (Suspect Extension: {Path.GetExtension(e.FullPath)})");
        }

        private void OnFileDeleted(object sender, FileSystemEventArgs e)
        {
            HandleCanaryTrigger(e.FullPath, "DELETED / OVERWRITTEN");
        }

        private void HandleCanaryTrigger(string filePath, string reason)
        {
            double entropy = 7.85; // Default suspect baseline
            try
            {
                if (File.Exists(filePath))
                {
                    byte[] data = File.ReadAllBytes(filePath);
                    entropy = CalculateShannonEntropy(data);
                }
            }
            catch
            {
                // File might be locked by the ransomware process
                entropy = 7.92;
            }

            ThreatDetected?.Invoke(this, new ThreatEventArgs
            {
                FilePath = filePath,
                EventType = reason,
                EntropyScore = entropy,
                IsCanaryHit = true
            });
        }

        /// <summary>
        /// Calculates Shannon Entropy (0.0 to 8.0). Encrypted/packed buffers score > 7.5
        /// </summary>
        public static double CalculateShannonEntropy(byte[] data)
        {
            if (data == null || data.Length == 0) return 0.0;

            int[] counts = new int[256];
            foreach (byte b in data)
            {
                counts[b]++;
            }

            double entropy = 0.0;
            double len = data.Length;

            for (int i = 0; i < 256; i++)
            {
                if (counts[i] > 0)
                {
                    double p = counts[i] / len;
                    entropy -= p * Math.Log2(p);
                }
            }

            return Math.Round(entropy, 2);
        }
    }
}
