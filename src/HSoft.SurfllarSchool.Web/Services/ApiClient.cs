using HSoft.SurfllarSchool.Web.Models.Classes;
using HSoft.SurfllarSchool.Web.Models.Common;
using HSoft.SurfllarSchool.Web.Models.Enrollments;
using HSoft.SurfllarSchool.Web.Models.Expenses;
using HSoft.SurfllarSchool.Web.Models.Monitors;
using HSoft.SurfllarSchool.Web.Models.Statistics;
using HSoft.SurfllarSchool.Web.Models.Students;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace HSoft.SurfllarSchool.Web.Services
{
    public sealed class ApiClient
    {
        private const long FileUploadLimitBytes = 50 * 1024 * 1024;

        private readonly HttpClient _httpClient;

        public ApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public Task<PagedResponse<MonitorDto>> GetMonitorsAsync(string? email, string? name, int page, int pageSize, CancellationToken cancellationToken = default) =>
            GetAsync<PagedResponse<MonitorDto>>(
                BuildQuery("api/monitors", ("email", email), ("name", name), ("page", page), ("pageSize", pageSize)),
                cancellationToken);

        public async Task<Guid> CreateMonitorAsync(CreateMonitorRequest request, CancellationToken cancellationToken = default)
        {
            using var response = await _httpClient.PostAsJsonAsync("api/monitors", request, cancellationToken);
            return (await ReadAsync<IdResponse>(response, cancellationToken)).Id;
        }

        public Task DeleteMonitorAsync(Guid id, CancellationToken cancellationToken = default) =>
            SendWithoutContentAsync(HttpMethod.Delete, $"api/monitors/{id}", cancellationToken);

        public Task UploadMonitorPhotoAsync(Guid id, IBrowserFile file, CancellationToken cancellationToken = default) =>
            SendMultipartAsync(HttpMethod.Put, $"api/monitors/{id}/photo", file, cancellationToken);

        public Task DeleteMonitorPhotoAsync(Guid id, CancellationToken cancellationToken = default) =>
            SendWithoutContentAsync(HttpMethod.Delete, $"api/monitors/{id}/photo", cancellationToken);

        public Task<PagedResponse<StudentDto>> GetStudentsAsync(string? email, string? name, string? level, int page, int pageSize, CancellationToken cancellationToken = default) =>
            GetAsync<PagedResponse<StudentDto>>(
                BuildQuery("api/students", ("email", email), ("name", name), ("level", level), ("page", page), ("pageSize", pageSize)),
                cancellationToken);

        public Task<StudentDto> GetStudentAsync(Guid id, CancellationToken cancellationToken = default) =>
            GetAsync<StudentDto>($"api/students/{id}", cancellationToken);

        public async Task<Guid> CreateStudentAsync(CreateStudentRequest request, CancellationToken cancellationToken = default)
        {
            using var response = await _httpClient.PostAsJsonAsync("api/students", request, cancellationToken);
            return (await ReadAsync<IdResponse>(response, cancellationToken)).Id;
        }

        public Task UpdateStudentAsync(Guid id, UpdateStudentRequest request, CancellationToken cancellationToken = default) =>
            SendJsonAsync(HttpMethod.Put, $"api/students/{id}", request, cancellationToken);

        public async Task<List<StudentEnrollmentDto>> GetStudentEnrollmentsAsync(Guid studentId, CancellationToken cancellationToken = default) =>
            await GetAsync<List<StudentEnrollmentDto>>($"api/students/{studentId}/enrollments", cancellationToken);

        public Task UploadStudentPhotoAsync(Guid id, IBrowserFile file, CancellationToken cancellationToken = default) =>
            SendMultipartAsync(HttpMethod.Put, $"api/students/{id}/photo", file, cancellationToken);

        public Task DeleteStudentPhotoAsync(Guid id, CancellationToken cancellationToken = default) =>
            SendWithoutContentAsync(HttpMethod.Delete, $"api/students/{id}/photo", cancellationToken);

        public Task<FileContent> GetPhotoAsync(string photoUrl, CancellationToken cancellationToken = default) =>
            GetFileAsync(photoUrl, cancellationToken);

        public Task<PagedResponse<ClassDto>> GetClassesAsync(
            string? from,
            string? to,
            string? spot,
            Guid? monitorId,
            bool includeDeleted,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            GetAsync<PagedResponse<ClassDto>>(
                BuildQuery(
                    "api/classes",
                    ("from", from),
                    ("to", to),
                    ("spot", spot),
                    ("monitorId", monitorId),
                    ("includeDeleted", includeDeleted),
                    ("page", page),
                    ("pageSize", pageSize)),
                cancellationToken);

        public Task<ClassDto> GetClassAsync(Guid id, CancellationToken cancellationToken = default) =>
            GetAsync<ClassDto>($"api/classes/{id}", cancellationToken);

        public async Task<Guid> CreateClassAsync(CreateClassRequest request, CancellationToken cancellationToken = default)
        {
            using var response = await _httpClient.PostAsJsonAsync("api/classes", request, cancellationToken);
            return (await ReadAsync<IdResponse>(response, cancellationToken)).Id;
        }

        public Task UpdateClassPriceAsync(Guid id, decimal price, CancellationToken cancellationToken = default) =>
            SendJsonAsync(
                HttpMethod.Put,
                $"api/classes/{id}/price",
                new UpdateClassPriceRequest(price),
                cancellationToken);

        public Task DeleteClassAsync(Guid id, CancellationToken cancellationToken = default) =>
            SendWithoutContentAsync(HttpMethod.Delete, $"api/classes/{id}", cancellationToken);

        public async Task<List<EnrollmentDto>> GetEnrollmentsAsync(Guid classId, CancellationToken cancellationToken = default) =>
            await GetAsync<List<EnrollmentDto>>($"api/classes/{classId}/enrollments", cancellationToken);

        public async Task<Guid> CreateEnrollmentAsync(Guid classId, Guid studentId, CancellationToken cancellationToken = default)
        {
            using var response = await _httpClient.PostAsJsonAsync(
                $"api/classes/{classId}/enrollments",
                new CreateEnrollmentRequest(studentId),
                cancellationToken);
            return (await ReadAsync<IdResponse>(response, cancellationToken)).Id;
        }

        public Task UpdateEnrollmentStatusAsync(Guid enrollmentId, string status, CancellationToken cancellationToken = default) =>
            SendJsonAsync(
                HttpMethod.Patch,
                $"api/enrollments/{enrollmentId}/status",
                new UpdateEnrollmentStatusRequest(status),
                cancellationToken);

        public Task UpdateEnrollmentCommentAsync(Guid enrollmentId, string? comment, CancellationToken cancellationToken = default) =>
            SendJsonAsync(
                HttpMethod.Put,
                $"api/enrollments/{enrollmentId}/comment",
                new UpdateEnrollmentCommentRequest(comment),
                cancellationToken);

        public Task UploadAttachmentAsync(Guid enrollmentId, IBrowserFile file, CancellationToken cancellationToken = default) =>
            SendMultipartAsync(HttpMethod.Post, $"api/enrollments/{enrollmentId}/attachments", file, cancellationToken);

        public Task<FileContent> DownloadAttachmentAsync(Guid attachmentId, CancellationToken cancellationToken = default) =>
            GetFileAsync($"api/attachments/{attachmentId}", cancellationToken);

        public Task DeleteAttachmentAsync(Guid attachmentId, CancellationToken cancellationToken = default) =>
            SendWithoutContentAsync(HttpMethod.Delete, $"api/attachments/{attachmentId}", cancellationToken);

        public Task<ExpenseListResponse> GetExpensesAsync(
            string? from,
            string? to,
            string? type,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            GetAsync<ExpenseListResponse>(
                BuildQuery(
                    "api/expenses",
                    ("from", from),
                    ("to", to),
                    ("type", type),
                    ("page", page),
                    ("pageSize", pageSize)),
                cancellationToken);

        public async Task<Guid> CreateExpenseAsync(CreateExpenseRequest request, CancellationToken cancellationToken = default)
        {
            using var response = await _httpClient.PostAsJsonAsync("api/expenses", request, cancellationToken);
            return (await ReadAsync<IdResponse>(response, cancellationToken)).Id;
        }

        public Task UpdateExpenseAsync(Guid id, UpdateExpenseRequest request, CancellationToken cancellationToken = default) =>
            SendJsonAsync(HttpMethod.Put, $"api/expenses/{id}", request, cancellationToken);

        public Task DeleteExpenseAsync(Guid id, CancellationToken cancellationToken = default) =>
            SendWithoutContentAsync(HttpMethod.Delete, $"api/expenses/{id}", cancellationToken);

        public Task<StatisticsResponse> GetStatisticsAsync(string? from, string? to, CancellationToken cancellationToken = default) =>
            GetAsync<StatisticsResponse>(
                BuildQuery("api/statistics", ("from", from), ("to", to)),
                cancellationToken);

        private async Task<T> GetAsync<T>(string url, CancellationToken cancellationToken)
        {
            using var response = await _httpClient.GetAsync(url, cancellationToken);
            return await ReadAsync<T>(response, cancellationToken);
        }

        private async Task SendJsonAsync<T>(HttpMethod method, string url, T body, CancellationToken cancellationToken)
        {
            using var request = new HttpRequestMessage(method, url)
            {
                Content = JsonContent.Create(body)
            };
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);
        }

        private async Task SendWithoutContentAsync(HttpMethod method, string url, CancellationToken cancellationToken)
        {
            using var request = new HttpRequestMessage(method, url);
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);
        }

        private async Task SendMultipartAsync(HttpMethod method, string url, IBrowserFile file, CancellationToken cancellationToken)
        {
            await using var stream = file.OpenReadStream(FileUploadLimitBytes, cancellationToken);
            using var content = new MultipartFormDataContent();
            var streamContent = new StreamContent(stream);
            streamContent.Headers.ContentType = new MediaTypeHeaderValue(
                string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType);
            content.Add(streamContent, "file", file.Name);

            using var request = new HttpRequestMessage(method, url)
            {
                Content = content
            };
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);
        }

        private async Task<T> ReadAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
        {
            await EnsureSuccessAsync(response, cancellationToken);
            var value = await response.Content.ReadFromJsonAsync<T>(cancellationToken);
            return value ?? throw new ApiException((int)response.StatusCode, "Respuesta vacía del servidor.");
        }

        private async Task<FileContent> GetFileAsync(string url, CancellationToken cancellationToken)
        {
            var path = url.TrimStart('/');
            using var response = await _httpClient.GetAsync(path, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);
            var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
            return new FileContent(contentType, bytes);
        }

        private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
        {
            if (response.IsSuccessStatusCode)
                return;

            ProblemDetailsDto? problem = null;
            try
            {
                problem = await response.Content.ReadFromJsonAsync<ProblemDetailsDto>(cancellationToken);
            }
            catch (JsonException)
            {
            }

            var errors = problem?.Errors?.Values.SelectMany(v => v).ToList() ?? [];
            var message = problem?.Detail
                ?? (errors.Count > 0 ? string.Join(" ", errors) : problem?.Title)
                ?? $"La petición falló con estado {(int)response.StatusCode}.";

            throw new ApiException((int)response.StatusCode, message, errors);
        }

        private static string BuildQuery(string path, params (string Key, object? Value)[] parameters)
        {
            var parts = new List<string>();
            foreach (var (key, value) in parameters)
            {
                if (value is null)
                    continue;

                var text = value switch
                {
                    bool boolean => boolean ? "true" : "false",
                    string stringValue when string.IsNullOrWhiteSpace(stringValue) => null,
                    string stringValue => stringValue.Trim(),
                    _ => value.ToString()
                };

                if (string.IsNullOrWhiteSpace(text))
                    continue;

                parts.Add($"{Uri.EscapeDataString(key)}={Uri.EscapeDataString(text)}");
            }

            return parts.Count == 0 ? path : $"{path}?{string.Join("&", parts)}";
        }
    }
}
