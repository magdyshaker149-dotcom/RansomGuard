using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace RansomGuard.Dashboard.Models
{
    public class RansomwareIncident : INotifyPropertyChanged
    {
        private string _id = string.Empty;
        private string _endpointHostname = string.Empty;
        private int _suspectPid;
        private string _processName = string.Empty;
        private string _affectedDrive = string.Empty;
        private string _detectionType = "Canary File Tampering";
        private string _severity = "CRITICAL";
        private string _status = "Active";
        private DateTime _attackTime = DateTime.UtcNow;
        private double _entropyScore = 7.85;
        private int _filesImpacted = 4;

        [JsonPropertyName("id")]
        public string Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("endpoint_hostname")]
        public string EndpointHostname
        {
            get => _endpointHostname;
            set { _endpointHostname = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("suspect_pid")]
        public int SuspectPid
        {
            get => _suspectPid;
            set { _suspectPid = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("process_name")]
        public string ProcessName
        {
            get => _processName;
            set { _processName = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("affected_drive")]
        public string AffectedDrive
        {
            get => _affectedDrive;
            set { _affectedDrive = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("detection_type")]
        public string DetectionType
        {
            get => _detectionType;
            set { _detectionType = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("severity")]
        public string Severity
        {
            get => _severity;
            set { _severity = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("status")]
        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("attack_time")]
        public DateTime AttackTime
        {
            get => _attackTime;
            set { _attackTime = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("entropy_score")]
        public double EntropyScore
        {
            get => _entropyScore;
            set { _entropyScore = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("files_impacted")]
        public int FilesImpacted
        {
            get => _filesImpacted;
            set { _filesImpacted = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
