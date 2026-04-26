using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Windows;
using System.Windows.Controls;

namespace pcsm2.Views
{
    public partial class MainWindow : Window
    {
        private List<NetworkInterfaceInfo> networkInterfaces;
        private BindingList<UrlHistoryItem> urlHistory;

        public MainWindow()
        {
            InitializeComponent();
            LoadNetworkInterfaces();
            urlHistory = new BindingList<UrlHistoryItem>();
            HistoryListBox.ItemsSource = urlHistory;
        }

        private void LoadNetworkInterfaces()
        {
            networkInterfaces = new List<NetworkInterfaceInfo>();
            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                var info = new NetworkInterfaceInfo();
                info.Name = ni.Name;
                info.Description = ni.Description;
                info.InterfaceType = ni.NetworkInterfaceType.ToString();
                info.OperationalStatus = ni.OperationalStatus.ToString();
                info.Speed = ni.Speed > 0 ? (ni.Speed / 1000000) + " Мбит/с" : "Недоступно";
                info.MacAddress = BitConverter.ToString(ni.GetPhysicalAddress().GetAddressBytes());

                var ipProps = ni.GetIPProperties();
                foreach (var ip in ipProps.UnicastAddresses)
                {
                    if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                    {
                        info.IpAddress = ip.Address.ToString();
                        info.SubnetMask = ip.IPv4Mask?.ToString();
                        break;
                    }
                }

                networkInterfaces.Add(info);
            }
            InterfacesListBox.ItemsSource = networkInterfaces;
        }

        private void InterfacesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (InterfacesListBox.SelectedItem is NetworkInterfaceInfo selected)
            {
                IpAddressText.Text = selected.IpAddress ?? "Нет IPv4 адреса";
                SubnetMaskText.Text = selected.SubnetMask ?? "Нет маски";
                MacAddressText.Text = selected.MacAddress;
                OperationalStatusText.Text = selected.OperationalStatus;
                SpeedText.Text = selected.Speed;
                InterfaceTypeText.Text = selected.InterfaceType;
            }
        }

        private void ParseUrlButton_Click(object sender, RoutedEventArgs e)
        {
            string input = UrlInputTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                StatusTextBlock.Text = "Введите URL";
                return;
            }

            try
            {
                if (!input.StartsWith("http://") && !input.StartsWith("https://"))
                {
                    input = "http://" + input;
                }

                Uri uri = new Uri(input);
                UrlSchemeText.Text = uri.Scheme;
                UrlHostText.Text = uri.Host;
                UrlPortText.Text = uri.Port.ToString();
                UrlPathText.Text = string.IsNullOrEmpty(uri.AbsolutePath) ? "/" : uri.AbsolutePath;
                UrlQueryText.Text = string.IsNullOrEmpty(uri.Query) ? "Нет" : uri.Query;
                UrlFragmentText.Text = string.IsNullOrEmpty(uri.Fragment) ? "Нет" : uri.Fragment;

                DetermineAddressType(uri.Host);

                urlHistory.Add(new UrlHistoryItem { Url = input, Timestamp = DateTime.Now });

                StatusTextBlock.Text = "URL успешно разобран";
            }
            catch (UriFormatException)
            {
                StatusTextBlock.Text = "Некорректный формат URL";
                ClearUrlFields();
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void DetermineAddressType(string host)
        {
            if (IPAddress.TryParse(host, out IPAddress ip))
            {
                if (IPAddress.IsLoopback(ip))
                {
                    AddressTypeText.Text = "Loopback (локальный)";
                }
                else if (ip.AddressFamily == AddressFamily.InterNetwork || ip.AddressFamily == AddressFamily.InterNetworkV6)
                {
                    if (IsPrivateIp(ip))
                    {
                        AddressTypeText.Text = "Локальный (частный)";
                    }
                    else
                    {
                        AddressTypeText.Text = "Публичный";
                    }
                }
                else
                {
                    AddressTypeText.Text = "Неизвестный тип";
                }
            }
            else
            {
                AddressTypeText.Text = "Доменное имя";
            }
        }

        private bool IsPrivateIp(IPAddress ip)
        {
            byte[] bytes = ip.GetAddressBytes();
            if (bytes[0] == 10) return true;
            if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) return true;
            if (bytes[0] == 192 && bytes[1] == 168) return true;
            return false;
        }

        private void ClearUrlFields()
        {
            UrlSchemeText.Text = "";
            UrlHostText.Text = "";
            UrlPortText.Text = "";
            UrlPathText.Text = "";
            UrlQueryText.Text = "";
            UrlFragmentText.Text = "";
            AddressTypeText.Text = "";
            PingResultText.Text = "";
            DnsInfoText.Text = "";
        }

        private async void PingHostButton_Click(object sender, RoutedEventArgs e)
        {
            string host = UrlHostText.Text;
            if (string.IsNullOrEmpty(host))
            {
                StatusTextBlock.Text = "Сначала разберите URL";
                return;
            }

            try
            {
                Ping ping = new Ping();
                PingReply reply = await ping.SendPingAsync(host);
                if (reply.Status == IPStatus.Success)
                {
                    PingResultText.Text = $"Успешно, время: {reply.RoundtripTime} мс";
                }
                else
                {
                    PingResultText.Text = $"Ошибка: {reply.Status}";
                }
            }
            catch (Exception ex)
            {
                PingResultText.Text = $"Ошибка: {ex.Message}";
            }
        }

        private async void GetDnsButton_Click(object sender, RoutedEventArgs e)
        {
            string host = UrlHostText.Text;
            if (string.IsNullOrEmpty(host))
            {
                StatusTextBlock.Text = "Сначала разберите URL";
                return;
            }

            try
            {
                var entries = await Dns.GetHostEntryAsync(host);
                string addresses = string.Join(", ", entries.AddressList.Select(a => a.ToString()));
                DnsInfoText.Text = string.IsNullOrEmpty(addresses) ? "Нет записей" : addresses;
            }
            catch (Exception ex)
            {
                DnsInfoText.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void HistoryListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (HistoryListBox.SelectedItem is UrlHistoryItem selected)
            {
                UrlInputTextBox.Text = selected.Url;
                ParseUrlButton_Click(null, null);
            }
        }

        private void ClearHistoryButton_Click(object sender, RoutedEventArgs e)
        {
            urlHistory.Clear();
            StatusTextBlock.Text = "История очищена";
        }
    }

    public class NetworkInterfaceInfo
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string IpAddress { get; set; }
        public string SubnetMask { get; set; }
        public string MacAddress { get; set; }
        public string OperationalStatus { get; set; }
        public string Speed { get; set; }
        public string InterfaceType { get; set; }
    }

    public class UrlHistoryItem
    {
        public string Url { get; set; }
        public DateTime Timestamp { get; set; }
        public override string ToString()
        {
            return $"{Timestamp:HH:mm:ss} - {Url}";
        }
    }
}