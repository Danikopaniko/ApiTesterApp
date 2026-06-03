using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Text.Json;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using ApiTesterApp.Services;
using ApiTesterApp.Models;

namespace ApiTesterApp.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private const string CollectionsFile = "collections.json";
        private const string RequestsFile = "requests.json";
        private const string ResponsesFile = "responses.json";
        private const string EnvironmentsFile = "environments.json";

        private Guid _currentUserId = Guid.Empty;
        private string _userName = "Гість";
        private string _apiUrl = "{{baseUrl}}/posts/1";
        private string _selectedMethod = "GET";
        private string _requestBody = "{\n  \"title\": \"Тест\",\n  \"env\": \"{{envName}}\"\n}";
        private string _responseContent = string.Empty;
        private string _newCollectionName = string.Empty;
        private string _newRequestName = "Новий запит";

        private string _searchQuery = string.Empty;
        private string _filterMethod = "ALL";
        private int _currentPage = 1;
        private const int PageSize = 20;

        private Collection? _selectedCollection = null;
        private Request? _selectedRequest = null;

        public string UserName { get => _userName; set => SetProperty(ref _userName, value); }
        public string ApiUrl { get => _apiUrl; set => SetProperty(ref _apiUrl, value); }
        public string SelectedMethod { get => _selectedMethod; set => SetProperty(ref _selectedMethod, value); }
        public string RequestBody { get => _requestBody; set => SetProperty(ref _requestBody, value); }
        public string ResponseContent { get => _responseContent; set => SetProperty(ref _responseContent, value); }
        public string NewCollectionName { get => _newCollectionName; set => SetProperty(ref _newCollectionName, value); }
        public string NewRequestName { get => _newRequestName; set => SetProperty(ref _newRequestName, value); }

        public string SearchQuery { get => _searchQuery; set { if (SetProperty(ref _searchQuery, value)) ApplyFilter(); } }
        public string FilterMethod { get => _filterMethod; set { if (SetProperty(ref _filterMethod, value)) ApplyFilter(); } }
        public int CurrentPage { get => _currentPage; set { if (SetProperty(ref _currentPage, value)) ApplyFilter(); } }

        public ObservableCollection<Collection> Collections { get; set; } = new ObservableCollection<Collection>();
        public ObservableCollection<Request> Requests { get; set; } = new ObservableCollection<Request>();

        public Collection? SelectedCollection
        {
            get => _selectedCollection;
            set { if (SetProperty(ref _selectedCollection, value)) ApplyFilter(); }
        }

        public Request? SelectedRequest
        {
            get => _selectedRequest;
            set
            {
                if (SetProperty(ref _selectedRequest, value) && value != null)
                {
                    ApiUrl = value.Url;
                    SelectedMethod = value.Method;
                    RequestBody = value.Body;
                    NewRequestName = value.Name;
                }
            }
        }

        public ICommand SendRequestCommand { get; }
        public ICommand AddCollectionCommand { get; }
        public ICommand SaveRequestCommand { get; }
        public ICommand UpdateRequestCommand { get; }
        public ICommand DeleteCollectionCommand { get; }
        public ICommand DeleteRequestCommand { get; }
        public ICommand NextPageCommand { get; }
        public ICommand PrevPageCommand { get; }

        public MainViewModel()
        {
            SendRequestCommand = new RelayCommand(async _ => await ExecuteSendRequest());
            AddCollectionCommand = new RelayCommand(_ => ExecuteAddCollection());
            SaveRequestCommand = new RelayCommand(_ => ExecuteSaveRequest());
            UpdateRequestCommand = new RelayCommand(_ => ExecuteUpdateRequest());
            DeleteCollectionCommand = new RelayCommand(p => ExecuteDeleteCollection(p));
            DeleteRequestCommand = new RelayCommand(p => ExecuteDeleteRequest(p));
            NextPageCommand = new RelayCommand(_ => { CurrentPage++; });
            PrevPageCommand = new RelayCommand(_ => { if (CurrentPage > 1) CurrentPage--; });
            LoadData();
        }

        public MainViewModel(User user) : this()
        {
            if (user != null)
            {
                UserName = user.Login;
                _currentUserId = user.Id;
            }
            EnsureDefaultEnvironment();
            Collections.Clear();
            LoadData();
        }

        private async System.Threading.Tasks.Task ExecuteSendRequest()
        {
            if (string.IsNullOrWhiteSpace(ApiUrl)) return;

            ResponseContent = "Надсилання запиту...";

            string parsedUrl = CryptoAndEnvService.ReplaceVariables(ApiUrl, "Development", _currentUserId.ToString());
            string parsedBody = CryptoAndEnvService.ReplaceVariables(RequestBody, "Development", _currentUserId.ToString());

            var headersDict = new Dictionary<string, string>();
            var response = await HttpService.SendRequestAsync(SelectedMethod, parsedUrl, parsedBody, headersDict);

            string formattedBody = response.Body;
            try
            {
                if (!string.IsNullOrWhiteSpace(response.Body) && (response.Body.Trim().StartsWith("{") || response.Body.Trim().StartsWith("[")))
                {
                    using (var jsonDoc = JsonDocument.Parse(response.Body))
                    {
                        var options = new JsonSerializerOptions
                        {
                            WriteIndented = true,
                            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
                        };
                        formattedBody = JsonSerializer.Serialize(jsonDoc.RootElement, options);
                    }
                }
            }
            catch { }

            ResponseContent = $"[Середовище: Development]\n" +
                              $"Статус: {response.StatusCode} {response.StatusDescription}\n" +
                              $"Час: {response.ResponseTimeMs} мс\n" +
                              $"----------------------------------------\n\n{formattedBody}";

            try
            {
                var historyList = FileService.LoadData<Response>(ResponsesFile);
                historyList.Add(new Response
                {
                    Id = Guid.NewGuid(),
                    RequestId = SelectedRequest?.Id ?? Guid.Empty,
                    StatusCode = response.StatusCode,
                    HeadersJson = JsonSerializer.Serialize(headersDict),
                    Body = response.Body ?? string.Empty,
                    ResponseTimeMs = response.ResponseTimeMs,
                    Timestamp = DateTime.UtcNow
                });
                FileService.SaveData(ResponsesFile, historyList);
            }
            catch { }
        }

        private void ExecuteAddCollection()
        {
            if (string.IsNullOrWhiteSpace(NewCollectionName)) return;

            Collections.Add(new Collection
            {
                Id = Guid.NewGuid(),
                Name = NewCollectionName,
                UserId = _currentUserId,
                CreatedAt = DateTime.UtcNow
            });
            SaveCollections();
            NewCollectionName = string.Empty;
        }

        private void ExecuteSaveRequest()
        {
            if (SelectedCollection == null) return;

            var newRequest = new Request
            {
                Id = Guid.NewGuid(),
                CollectionId = SelectedCollection.Id,
                Name = NewRequestName,
                Method = SelectedMethod,
                Url = ApiUrl,
                Body = RequestBody,
                HeadersJson = "{}",
                AuthType = "None",
                AuthData = string.Empty
            };

            var allRequests = FileService.LoadData<Request>(RequestsFile);
            allRequests.Add(newRequest);
            FileService.SaveData(RequestsFile, allRequests);

            ApplyFilter();
        }

        private void ExecuteUpdateRequest()
        {
            if (SelectedRequest == null) return;

            var allRequests = FileService.LoadData<Request>(RequestsFile);
            var req = allRequests.FirstOrDefault(r => r.Id == SelectedRequest.Id);
            if (req != null)
            {
                req.Name = NewRequestName;
                req.Url = ApiUrl;
                req.Method = SelectedMethod;
                req.Body = RequestBody;

                FileService.SaveData(RequestsFile, allRequests);
                ApplyFilter();
                MessageBox.Show("Зміни збережено!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ApplyFilter()
        {
            Requests.Clear();
            if (SelectedCollection == null) return;

            var allRequests = FileService.LoadData<Request>(RequestsFile)
                .Where(r => r.CollectionId == SelectedCollection.Id);

            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                allRequests = allRequests.Where(r => r.Name.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ||
                                                     r.Url.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase));
            }

            if (FilterMethod != "ALL")
            {
                allRequests = allRequests.Where(r => r.Method.Equals(FilterMethod, StringComparison.OrdinalIgnoreCase));
            }

            allRequests = allRequests.OrderBy(r => r.Name);

            var pagedRequests = allRequests.Skip((CurrentPage - 1) * PageSize).Take(PageSize);
            foreach (var req in pagedRequests)
            {
                Requests.Add(req);
            }
        }

        private void ExecuteDeleteCollection(object? param)
        {
            if (param is not Collection col) return;
            Collections.Remove(col);
            SaveCollections();

            var allRequests = FileService.LoadData<Request>(RequestsFile);
            FileService.SaveData(RequestsFile, allRequests.Where(r => r.CollectionId != col.Id).ToList());
            ApplyFilter();
        }

        private void ExecuteDeleteRequest(object? param)
        {
            if (param is not Request req) return;
            var allRequests = FileService.LoadData<Request>(RequestsFile);
            FileService.SaveData(RequestsFile, allRequests.Where(r => r.Id != req.Id).ToList());
            ApplyFilter();
        }

        private void EnsureDefaultEnvironment()
        {
            var allEnvs = FileService.LoadData<ApiTesterApp.Models.Environment>(EnvironmentsFile);
            if (!allEnvs.Any(e => e.Name == "Development"))
            {
                var dict = new Dictionary<string, string>
                {
                    { "baseUrl", "https://jsonplaceholder.typicode.com" },
                    { "envName", "Режим-Розробника" }
                };

                allEnvs.Add(new ApiTesterApp.Models.Environment
                {
                    Name = "Development",
                    VariablesJson = JsonSerializer.Serialize(dict)
                });
                FileService.SaveData(EnvironmentsFile, allEnvs);
            }
        }

        private void SaveCollections()
        {
            var all = FileService.LoadData<Collection>(CollectionsFile).Where(c => c.UserId != _currentUserId).ToList();
            all.AddRange(Collections);
            FileService.SaveData(CollectionsFile, all);
        }

        private void LoadData()
        {
            foreach (var col in FileService.LoadData<Collection>(CollectionsFile).Where(c => c.UserId == _currentUserId))
            {
                Collections.Add(col);
            }
        }
    }
}