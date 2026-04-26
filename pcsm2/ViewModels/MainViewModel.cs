using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using pcsm2.Models;
using pcsm2.Services;

namespace pcsm2.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private NetworkInterfaceService networkService;
        private UrlParserService urlParserService;
        private PingService pingService;
        
        private List<NetworkInterfaceInfo> networkInterfaces;
        private BindingList<UrlHistoryItem> urlHistory;
        private NetworkInterfaceInfo selectedInterface;
        private string currentUrl;
        private string urlScheme;
        private string urlHost;
        private string urlPort;
        private string urlPath;
        private string urlQuery;
        private string urlFragment;
        private string addressType;
        private string pingResult;
        private string dnsInfo;
        private string statusMessage;

        public MainViewModel()
        {
            networkService = new NetworkInterfaceService();
            urlParserService = new UrlParserService();
            pingService = new PingService();
            
            networkInterfaces = networkService.GetAllInterfaces();
            urlHistory = new BindingList<UrlHistoryItem>();
        }

        public List<NetworkInterfaceInfo> NetworkInterfaces
        {
            get => networkInterfaces;
            set { networkInterfaces = value; OnPropertyChanged(); }
        }

        public BindingList<UrlHistoryItem> UrlHistory
        {
            get => urlHistory;
            set { urlHistory = value; OnPropertyChanged(); }
        }

        public NetworkInterfaceInfo SelectedInterface
        {
            get => selectedInterface;
            set { selectedInterface = value; OnPropertyChanged(); }
        }

        public string CurrentUrl
        {
            get => currentUrl;
            set { currentUrl = value; OnPropertyChanged(); }
        }

        public string UrlScheme
        {
            get => urlScheme;
            set { urlScheme = value; OnPropertyChanged(); }
        }

        public string UrlHost
        {
            get => urlHost;
            set { urlHost = value; OnPropertyChanged(); }
        }

        public string UrlPort
        {
            get => urlPort;
            set { urlPort = value; OnPropertyChanged(); }
        }

        public string UrlPath
        {
            get => urlPath;
            set { urlPath = value; OnPropertyChanged(); }
        }

        public string UrlQuery
        {
            get => urlQuery;
            set { urlQuery = value; OnPropertyChanged(); }
        }

        public string UrlFragment
        {
            get => urlFragment;
            set { urlFragment = value; OnPropertyChanged(); }
        }

        public string AddressType
        {
            get => addressType;
            set { addressType = value; OnPropertyChanged(); }
        }

        public string PingResult
        {
            get => pingResult;
            set { pingResult = value; OnPropertyChanged(); }
        }

        public string DnsInfo
        {
            get => dnsInfo;
            set { dnsInfo = value; OnPropertyChanged(); }
        }

        public string StatusMessage
        {
            get => statusMessage;
            set { statusMessage = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}