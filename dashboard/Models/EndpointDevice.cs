using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace RansomGuard.Dashboard.Models
{
    public class EndpointDevice : INotifyPropertyChanged
    {
        private string _id = string.Empty;
        private string _hostname = string.Empty;
        private string _ipAddress = string.Empty;
        private string _osInfo = "Windows 11 Pro 64-bit";
        private string _status = "Active";
        private bool _isIsolated;
        private DateTime _lastHeartbeat = DateTime.UtcNow;
        private int _activeThreatCount = 0;

        [JsonPropertyName("id")]
        public string Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("hostname")]
        public string Hostname
        {
            get => _hostname;
            set { _hostname = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("ip_address")]
        public string IpAddress
        {
            get => _ipAddress;
            set { _ipAddress = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("os_info")]
        public string OsInfo
        {
            get => _osInfo;
            set { _osInfo = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("status")]
        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("is_isolated")]
        public bool IsIsolated
        {
            get => _isIsolated;
            set { _isIsolated = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("last_heartbeat")]
        public DateTime LastHeartbeat
        {
            get => _lastHeartbeat;
            set { _lastHeartbeat = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("active_threat_count")]
        public int ActiveThreatCount
        {
            get => _activeThreatCount;
            set { _activeThreatCount = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
