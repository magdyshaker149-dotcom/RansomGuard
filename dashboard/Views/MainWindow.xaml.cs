using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using RansomGuard.Dashboard.Models;
using RansomGuard.Dashboard.Services;

namespace RansomGuard.Dashboard.Views
{
    public partial class MainWindow : Window
    {
        private readonly RansomGuardApiClient _apiClient;
        private readonly DispatcherTimer _autoSyncTimer;

        public ObservableCollection<EndpointDevice> Endpoints { get; set; } = new();
        public ObservableCollection<RansomwareIncident> Incidents { get; set; } = new();

        private EndpointDevice? _selectedEndpoint;
        private RansomwareIncident? _selectedIncident;

        public MainWindow()
        {
            InitializeComponent();

            // 1. Initialize API Client
            _apiClient = new RansomGuardApiClient("http://localhost:8000");

            // 2. Bind Collections to DataGrids
            DgEndpoints.ItemsSource = Endpoints;
            DgIncidents.ItemsSource = Incidents;

            // 3. Initialize Live Auto-Sync Timer (every 5 seconds)
            _autoSyncTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5)
            };
            _autoSyncTimer.Tick += async (s, e) => await LoadDashboardDataAsync();

            // 4. Initial Window Load
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadDashboardDataAsync();
            _autoSyncTimer.Start();
        }

        /// <summary>
        /// Asynchronously pulls live data from FastAPI endpoints (/api/v1/endpoints and /api/v1/incidents)
        /// </summary>
        public async Task LoadDashboardDataAsync()
        {
            try
            {
                TxtStatusBarMessage.Text = "Synchronizing live telemetry from FastAPI server...";

                var endpointsTask = _apiClient.GetEndpointsAsync();
                var incidentsTask = _apiClient.GetIncidentsAsync();

                await Task.WhenAll(endpointsTask, incidentsTask);

                var fetchedEndpoints = await endpointsTask;
                var fetchedIncidents = await incidentsTask;

                // Sync Endpoints collection without losing selection
                var currentSelectedId = _selectedEndpoint?.Id;
                Endpoints.Clear();
                foreach (var ep in fetchedEndpoints)
                {
                    Endpoints.Add(ep);
                }

                if (!string.IsNullOrEmpty(currentSelectedId))
                {
                    _selectedEndpoint = Endpoints.FirstOrDefault(x => x.Id == currentSelectedId);
                    DgEndpoints.SelectedItem = _selectedEndpoint;
                }

                // Sync Incidents collection
                Incidents.Clear();
                foreach (var inc in fetchedIncidents)
                {
                    Incidents.Add(inc);
                }

                // Update Executive Stat Metrics
                UpdateDashboardMetrics();

                // Update Server Status Indicator
                if (_apiClient.IsConnected)
                {
                    ConnectionLedIndicator.Fill = new SolidColorBrush(Color.FromRgb(16, 185, 129)); // Emerald Green
                    ConnectionStatusText.Text = $"FastAPI Backend: CONNECTED ({_apiClient.BaseUrl})";
                }
                else
                {
                    ConnectionLedIndicator.Fill = new SolidColorBrush(Color.FromRgb(245, 158, 11)); // Amber (Fallback mode)
                    ConnectionStatusText.Text = $"FastAPI Backend: OFFLINE (Telemetry Demo Simulation Active)";
                }

                TxtLastPollTime.Text = $"Last Sync: {DateTime.Now:HH:mm:ss}";
                TxtStatusBarMessage.Text = $"Telemetry sync complete. {Endpoints.Count} endpoints tracked, {Incidents.Count} threat records.";
            }
            catch (Exception ex)
            {
                TxtStatusBarMessage.Text = $"Sync Notice: {ex.Message}";
            }
        }

        private void UpdateDashboardMetrics()
        {
            try
            {
                int totalEndpoints = Endpoints.Count;
                int isolatedCount = Endpoints.Count(e => e.IsIsolated || e.Status == "Isolated");
                int activeThreats = Incidents.Count(i => i.Status.Equals("Active", StringComparison.OrdinalIgnoreCase));

                TxtTotalEndpoints.Text = $"{totalEndpoints} Monitored";
                TxtDeviceCountBadge.Text = $"{totalEndpoints} Endpoints";
                TxtIsolatedEndpoints.Text = $"{isolatedCount} {(isolatedCount == 1 ? "Node" : "Nodes")}";
                TxtActiveIncidents.Text = $"{activeThreats} {(activeThreats == 1 ? "Critical" : "Critical")}";

                if (activeThreats > 0)
                {
                    TxtActiveIncidents.Foreground = new SolidColorBrush(Color.FromRgb(239, 68, 68)); // Crimson Red
                }
                else
                {
                    TxtActiveIncidents.Foreground = new SolidColorBrush(Color.FromRgb(16, 185, 129)); // Green
                }
            }
            catch
            {
                // Suppress UI metric update errors
            }
        }

        #region User Interaction & Administrative Action Infrastructure

        private void DgEndpoints_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                _selectedEndpoint = DgEndpoints.SelectedItem as EndpointDevice;
                if (_selectedEndpoint != null)
                {
                    TxtSelectedHostLabel.Text = $"{_selectedEndpoint.Hostname} ({_selectedEndpoint.IpAddress}) — [{_selectedEndpoint.Status.ToUpper()}]";

                    BtnIsolateEndpoint.IsEnabled = !_selectedEndpoint.IsIsolated;
                    BtnUnisolateEndpoint.IsEnabled = _selectedEndpoint.IsIsolated;
                }
                else
                {
                    TxtSelectedHostLabel.Text = "[Select an Endpoint Above]";
                    BtnIsolateEndpoint.IsEnabled = true;
                    BtnUnisolateEndpoint.IsEnabled = true;
                }
            }
            catch
            {
            }
        }

        private void DgIncidents_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                _selectedIncident = DgIncidents.SelectedItem as RansomwareIncident;
                if (_selectedIncident != null)
                {
                    TxtSelectedIncidentDetails.Text = $"Alert #{_selectedIncident.Id}: {_selectedIncident.ProcessName} (PID {_selectedIncident.SuspectPid}) on {_selectedIncident.EndpointHostname} | Drive: {_selectedIncident.AffectedDrive} | Entropy: {_selectedIncident.EntropyScore:F2}";
                    BtnMitigateIncident.IsEnabled = _selectedIncident.Status.Equals("Active", StringComparison.OrdinalIgnoreCase);
                }
                else
                {
                    TxtSelectedIncidentDetails.Text = "Select an alert above to view heuristic indicators or perform rapid mitigation.";
                    BtnMitigateIncident.IsEnabled = false;
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// Administrative Action: Emergency Network & Process Isolation Trigger
        /// </summary>
        private async void BtnIsolateEndpoint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedEndpoint == null)
                {
                    MessageBox.Show("Please select an endpoint from the Devices list to isolate.", "No Target Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (_selectedEndpoint.IsIsolated)
                {
                    MessageBox.Show($"Endpoint '{_selectedEndpoint.Hostname}' is already in network quarantine.", "Already Isolated", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var confirmResult = MessageBox.Show(
                    $"EMERGENCY CONTAINMENT TRIGGER:\n\nAre you sure you want to sever all network interfaces for endpoint '{_selectedEndpoint.Hostname}' ({_selectedEndpoint.IpAddress})?\n\nThis will instantly halt outbound lateral movement and quarantine the host.",
                    "Confirm Endpoint Quarantine",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Stop);

                if (confirmResult == MessageBoxResult.Yes)
                {
                    TxtStatusBarMessage.Text = $"Initiating containment payload for {_selectedEndpoint.Hostname}...";
                    bool success = await _apiClient.IsolateEndpointAsync(_selectedEndpoint.Id);

                    if (success)
                    {
                        _selectedEndpoint.IsIsolated = true;
                        _selectedEndpoint.Status = "Isolated";

                        UpdateDashboardMetrics();
                        TxtSelectedHostLabel.Text = $"{_selectedEndpoint.Hostname} ({_selectedEndpoint.IpAddress}) — [ISOLATED]";
                        BtnIsolateEndpoint.IsEnabled = false;
                        BtnUnisolateEndpoint.IsEnabled = true;

                        TxtStatusBarMessage.Text = $"CONTAINMENT ACTIVE: {_selectedEndpoint.Hostname} network interfaces isolated successfully.";
                        MessageBox.Show($"Endpoint '{_selectedEndpoint.Hostname}' has been quarantined successfully.", "Isolation Enforced", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to dispatch isolation command to FastAPI server.", "Action Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during isolation: {ex.Message}", "Isolation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Administrative Action: Protected Secure Unisolate Trigger (Opens Authorization Modal)
        /// </summary>
        private void BtnUnisolateEndpoint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedEndpoint == null)
                {
                    MessageBox.Show("Please select an endpoint from the Devices list to restore.", "No Target Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!_selectedEndpoint.IsIsolated && _selectedEndpoint.Status != "Isolated")
                {
                    MessageBox.Show($"Endpoint '{_selectedEndpoint.Hostname}' is not currently isolated.", "Device Is Active", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Populate and open secure authorization modal dialog
                TxtModalTargetEndpoint.Text = $"HOSTNAME: {_selectedEndpoint.Hostname} ({_selectedEndpoint.IpAddress})";
                TxtOverrideKey.Password = string.Empty;
                TxtModalError.Visibility = Visibility.Collapsed;

                UnisolateModal.Visibility = Visibility.Visible;
                TxtOverrideKey.Focus();
            }
            catch
            {
            }
        }

        private void BtnCancelModal_Click(object sender, RoutedEventArgs e)
        {
            UnisolateModal.Visibility = Visibility.Collapsed;
        }

        private async void BtnConfirmUnisolate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedEndpoint == null)
                {
                    UnisolateModal.Visibility = Visibility.Collapsed;
                    return;
                }

                string overrideKey = TxtOverrideKey.Password.Trim();

                if (string.IsNullOrWhiteSpace(overrideKey))
                {
                    TxtModalError.Text = "Authorization Key is mandatory to release an isolated host.";
                    TxtModalError.Visibility = Visibility.Visible;
                    return;
                }

                BtnConfirmUnisolate.IsEnabled = false;
                TxtStatusBarMessage.Text = $"Validating security override credentials for {_selectedEndpoint.Hostname}...";

                bool isAuthorized = await _apiClient.UnisolateEndpointAsync(_selectedEndpoint.Id, overrideKey);

                BtnConfirmUnisolate.IsEnabled = true;

                if (isAuthorized)
                {
                    _selectedEndpoint.IsIsolated = false;
                    _selectedEndpoint.Status = "Active";

                    UnisolateModal.Visibility = Visibility.Collapsed;

                    UpdateDashboardMetrics();
                    TxtSelectedHostLabel.Text = $"{_selectedEndpoint.Hostname} ({_selectedEndpoint.IpAddress}) — [ACTIVE]";
                    BtnIsolateEndpoint.IsEnabled = true;
                    BtnUnisolateEndpoint.IsEnabled = false;

                    TxtStatusBarMessage.Text = $"AUDIT LOG: Reconnect authorized for {_selectedEndpoint.Hostname}. Network adapters re-enabled.";
                    MessageBox.Show($"Authorization verified.\n\nEndpoint '{_selectedEndpoint.Hostname}' has been successfully restored to the production network.", "Security Override Accepted", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    TxtModalError.Text = "Invalid Administrative Override Key! Access Denied.";
                    TxtModalError.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                BtnConfirmUnisolate.IsEnabled = true;
                TxtModalError.Text = $"Authorization error: {ex.Message}";
                TxtModalError.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Incident Mitigation Trigger
        /// </summary>
        private async void BtnMitigateIncident_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedIncident == null) return;

                var result = MessageBox.Show(
                    $"Terminate malicious process '{_selectedIncident.ProcessName}' (PID {_selectedIncident.SuspectPid}) and mark threat as mitigated?",
                    "Incident Response Mitigation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    bool success = await _apiClient.MitigateIncidentAsync(_selectedIncident.Id);
                    if (success)
                    {
                        _selectedIncident.Status = "Mitigated";
                        UpdateDashboardMetrics();
                        BtnMitigateIncident.IsEnabled = false;
                        TxtStatusBarMessage.Text = $"Incident #{_selectedIncident.Id} mitigated. Host defense agent confirmed process killed.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error mitigating incident: {ex.Message}", "Mitigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnRefreshData_Click(object sender, RoutedEventArgs e)
        {
            await LoadDashboardDataAsync();
        }

        private void ToggleAutoSync_Checked(object sender, RoutedEventArgs e)
        {
            _autoSyncTimer?.Start();
            if (TxtStatusBarMessage != null)
                TxtStatusBarMessage.Text = "Auto-sync telemetry enabled (5s interval).";
        }

        private void ToggleAutoSync_Unchecked(object sender, RoutedEventArgs e)
        {
            _autoSyncTimer?.Stop();
            if (TxtStatusBarMessage != null)
                TxtStatusBarMessage.Text = "Auto-sync telemetry paused.";
        }

        #endregion
    }
}
