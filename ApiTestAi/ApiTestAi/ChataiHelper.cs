using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace enterpriseEnergyStats.Common.ChatAi
{
    /// <summary>
    /// ChataiHelper: 封装大模型/智能体相关 HTTP 接口调用（基于上传的接口规范文档）。
    /// 注：构造时传入 baseUrl（如 "http://IP:Port"）和 appKey（用于 Authorization 头），并注入 HttpClient。
    /// </summary>
    public class ChataiHelper
    {
        private static readonly HttpClient _http = new HttpClient();
        private readonly string _baseUrl;
        private readonly string _appKey;

        public ChataiHelper(string baseUrl, string appKey)
        {
            _baseUrl = baseUrl?.TrimEnd('/') ?? throw new ArgumentNullException(nameof(baseUrl));
            _appKey = appKey ?? throw new ArgumentNullException(nameof(appKey));

            // 确保 HttpClient 不会重复添加 header（每次使用时设置 Authorization）
            if (!_http.DefaultRequestHeaders.Contains("Accept"))
            {
                _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            }
        }

        #region --- 通用工具 ---

        /// <summary>
        /// 添加Authorization请求头
        /// </summary>
        /// <param name="req"></param>
        private void AddAuthHeader(HttpRequestMessage req)
        {
            // 文档要求 Authorization: APP_KEY
            if (!string.IsNullOrWhiteSpace(_appKey))
            {
                req.Headers.Remove("Authorization");
                req.Headers.Add("Authorization", _appKey);
            }
     
        }

        /// <summary>
        /// 通用post请求方法 直接使用json
        /// </summary>
        /// <param name="relativeUrl"></param>
        /// <param name="payload"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<GenerateDto> PostJsonAsync(string relativeUrl, string payload, CancellationToken cancellationToken = default)
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, relativeUrl)
            {
                Content = new StringContent(payload, Encoding.UTF8, "application/json")
            };
            AddAuthHeader(req);

            using var resp = await _http.SendAsync(req, cancellationToken).ConfigureAwait(false);
            var body = await resp.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

            if (!resp.IsSuccessStatusCode)
            {
                return new GenerateDto(null, false, $"HTTP {resp.StatusCode}: body:{body}");
            }

            if (!body.TrimStart().StartsWith("{") && !body.TrimStart().StartsWith("["))
            {
                return new GenerateDto(null, false, $"响应不是有效 JSON：{body}");
            }

            try
            {
                var result = JsonConvert.DeserializeObject<object>(body);
                return new GenerateDto(result);
            }
            catch (Exception ex)
            {
                return new GenerateDto(null, false, $"解析响应失败: {ex.Message} body:{body}");
            }
        }


        /// <summary>
        /// 通用post请求方法
        /// </summary>
        /// <param name="relativeUrl"></param>
        /// <param name="payload"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        private async Task<GenerateDto> PostJsonAsync(string relativeUrl, object payload, CancellationToken cancellationToken = default)
        {
            var url = $"{_baseUrl.TrimEnd('/')}/{relativeUrl.TrimStart('/')}";
            var json = JsonConvert.SerializeObject(payload);
            using var req = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            AddAuthHeader(req);

            using var resp = await _http.SendAsync(req, cancellationToken).ConfigureAwait(false);
            var body = await resp.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

            if (!resp.IsSuccessStatusCode)
            {
                return new GenerateDto(null, false, $"HTTP {resp.StatusCode}: body:{body}");
            }

            if (!body.TrimStart().StartsWith("{") && !body.TrimStart().StartsWith("["))
            {
                return new GenerateDto(null, false, $"响应不是有效 JSON：{body}");
            }

            try
            {
                var result = JsonConvert.DeserializeObject<object>(body);
                return new GenerateDto(result);
            }
            catch (Exception ex)
            {
                return new GenerateDto(null, false, $"解析响应失败: {ex.Message} body:{body}");
            }
        }

        /// <summary>
        /// 通用上传文件方法
        /// </summary>
        /// <param name="relativeUrl"></param>
        /// <param name="fieIds"></param>
        /// <param name="fileFormKey"></param>
        /// <param name="fileStream"></param>
        /// <param name="fileName"></param>
        /// <param name="contentType"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        private async Task<GenerateDto> PostFormFileAsync(
        string relativeUrl,
        Dictionary<string, string> fieIds,
        string fileFormKey,
        Stream fileStream,
        string fileName,
        string contentType = "application/octet-stream",
        CancellationToken cancellationToken = default)
        {
            var url = $"{_baseUrl.TrimEnd('/')}/{relativeUrl.TrimStart('/')}";

            try
            {
                using var content = new MultipartFormDataContent();

                if (fieIds?.Count > 0)
                {
                    foreach (var (key, value) in fieIds)
                    {
                        content.Add(new StringContent(value ?? ""), key);
                    }

                }

                if (fileStream.CanSeek)
                {
                    fileStream.Position = 0;
                }


                var fileContent = new StreamContent(fileStream);
                if (!string.IsNullOrEmpty(contentType))
                {
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                }


                content.Add(fileContent, fileFormKey, fileName);

                using var req = new HttpRequestMessage(HttpMethod.Post, url) { Content = content };
                AddAuthHeader(req);

                using var resp = await _http.SendAsync(req, cancellationToken).ConfigureAwait(false);
                var body = await resp.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

                if (!resp.IsSuccessStatusCode)
                {
                    return new GenerateDto(null, false, $"HTTP {resp.StatusCode}: body:{body}");
                }


                if (!body.TrimStart().StartsWith("{") && !body.TrimStart().StartsWith("["))
                {
                    return new GenerateDto(null, false, $"响应不是有效 JSON：{body}");
                }

                var result = JsonConvert.DeserializeObject<object>(body);
                return new GenerateDto(result);
            }
            catch (HttpRequestException ex)
            {
                return new GenerateDto(null, false, $"网络异常: {ex.Message}");
            }
            catch (Exception ex)
            {
                return new GenerateDto(null, false, $"上传失败: {ex.Message}");
            }
        }

        #endregion

        #region --- SSE / 流式响应辅助 ---

        /// <summary>
        /// 简单的 SSE/流式读取器 —— 将服务器返回的 event:data / data: 行拼装后以字符串流式返回。
        /// 适用于文档中说明的流式接口（返回 text/event-stream / data: ... 的情况）。
        /// </summary>
        public async IAsyncEnumerable<string> ReadServerSentEventsAsync(string relativeUrl, object payload, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var url = $"{_baseUrl.TrimEnd('/')}/{relativeUrl.TrimStart('/')}";

            var json = JsonConvert.SerializeObject(payload);
            using var req = new HttpRequestMessage(HttpMethod.Post, url);
            req.Content = new StringContent(json, Encoding.UTF8, "application/json");
            AddAuthHeader(req);
            req.Headers.Accept.Clear();
            req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));

            using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
            resp.EnsureSuccessStatusCode();

            using var stream = await resp.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            using var reader = new StreamReader(stream, Encoding.UTF8);

            var sb = new StringBuilder();
            while (!reader.EndOfStream && !cancellationToken.IsCancellationRequested)
            {
                var line = await reader.ReadLineAsync().ConfigureAwait(false);
                if (line == null) break;

                // SSE 行通常以 "data:" 开头
                if (line.StartsWith("data:"))
                {
                    var data = line.Substring(5);
                    sb.AppendLine(data);
                }
                else if (string.IsNullOrWhiteSpace(line))
                {
                    // 空行表示一个 event 结束 —— 返回当前拼接的数据（如果有）
                    if (sb.Length > 0)
                    {
                        yield return sb.ToString();
                        sb.Clear();
                    }
                }
                else
                {
                    // 可能收到其他元信息，忽略或按需扩展
                }
            }

            // 最后如果还有残余
            if (sb.Length > 0)
            {
                yield return sb.ToString();
                sb.Clear();
            }
        }

        #endregion

        #region --- 网关兼容智能体（通用 session create/delete/upload/run） ---

        /// <summary>
        /// 创建会话
        /// POST /lmp-cloud-ias-server/api/session/create
        /// 请求头 Authorization: APP_KEY
        /// 返回 data.sessionId/traceId
        /// </summary>
        public async Task<GenerateDto> CreateSessionAsync(CreateSessionRequest reqDto, CancellationToken cancellationToken = default)
        {
            return await PostJsonAsync("/lmp-cloud-ias-server/api/session/create", reqDto, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// 删除会话
        /// POST /lmp-cloud-ias-server/api/session/delete
        /// </summary>
        public async Task<GenerateDto> DeleteSessionAsync(DeleteSessionRequest reqDto, CancellationToken cancellationToken = default)
        {
            return await PostJsonAsync("/lmp-cloud-ias-server/api/session/delete", reqDto, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// 上传文件（multipart/form-data）
        /// POST /lmp-cloud-ias-server/api/session/file/upload
        /// fieIds: agentId, agentVersion(optional), sessionId
        /// 文件 key: "file"
        /// </summary>
        public async Task<GenerateDto> UploadFileAsync(string agentId, string sessionId, Stream fileStream, string fileName, string contentType = "application/octet-stream", string agentVersion = null, CancellationToken cancellationToken = default)
        {
            var fieIds = new Dictionary<string, string>
            {
                { "agentId", agentId },
                { "sessionId", sessionId }
            };
            if (!string.IsNullOrEmpty(agentVersion)) fieIds.Add("agentVersion", agentVersion);

            return await PostFormFileAsync("/lmp-cloud-ias-server/api/session/file/upload", fieIds, "file", fileStream, fileName, contentType, cancellationToken).ConfigureAwait(false);//这里的"file"可能需要问开发人员获取 一般是开发者定义 表示在那个字段中获取文件
        }

        /// <summary>
        /// 智能体会话（通用） - 文本对话
        /// POST /lmp-cloud-ias-server/api/session/run or /session/run/V2
        /// 支持 stream:true/false；files 为文件 id 列表
        /// 返回 data.answer / data.messageId / data.isEnd / data.metadata
        /// 如果需要流式处理请使用 ReadServerSentEventsAsync 来消费返回。
        /// </summary>
        public async Task<GenerateDto> AgentRunAsync(AgentRunRequest reqDto, bool useV2 = false, CancellationToken cancellationToken = default)
        {
            var path = useV2 ? "/lmp-cloud-ias-server/api/session/run/V2" : "/lmp-cloud-ias-server/api/session/run";
            return await PostJsonAsync(path, reqDto, cancellationToken).ConfigureAwait(false);//用V2版本接口时，流式输出是没有event:data事件类型
        }

        #endregion

        #region --- 百度智能体（bdAgent）简单封装 ---

        /// <summary>
        /// 创建会话
        /// </summary>
        /// <param name="reqDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<GenerateDto> Bd_CreateSessionAsync(BdCreateSessionRequest reqDto, CancellationToken cancellationToken = default)
        {
            return await PostJsonAsync("/lmp-cloud-ias-server/api/bdAgent/V1/sessionCreate", reqDto, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// 删除会话
        /// </summary>
        /// <param name="reqDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<GenerateDto> Bd_DeleteSessionAsync(BdDeleteSessionRequest reqDto, CancellationToken cancellationToken = default)
        {
            return await PostJsonAsync("/lmp-cloud-ias-server/api/bdAgent/V1/sessionDel", reqDto, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// 上传文件
        /// </summary>
        /// <param name="reqDto"></param>
        /// <param name="fileStream"></param>
        /// <param name="fileName"></param>
        /// <param name="contentType"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<GenerateDto> Bd_UploadFileAsync(BdUploadRequest reqDto, Stream fileStream, string fileName, string contentType = "application/octet-stream", CancellationToken cancellationToken = default)
        {
            var fieIds = new Dictionary<string, string>
            {
                { "app_id", reqDto.app_id },
                { "conversation_id", reqDto.conversation_id },
                { "department_id", reqDto.department_id },
                { "file", reqDto.file }
            };
            return await PostFormFileAsync("/lmp-cloud-ias-server/api/bdAgent/V1/sessionUpload", fieIds, "file", fileStream, fileName, contentType, cancellationToken).ConfigureAwait(false);

        }

        /// <summary>
        /// 普通请求
        /// </summary>
        /// <param name="reqDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<GenerateDto> Bd_RunAsync(BdRunRequest reqDto, CancellationToken cancellationToken = default)
        {
            return await PostJsonAsync("/lmp-cloud-ias-server/api/bdAgent/V1/sessionRun", reqDto, cancellationToken).ConfigureAwait(false);
        }

        #endregion

        #region --- 阿里智能体 (aliAgent) 简单封装 ---

        /// <summary>
        /// 创建会话
        /// </summary>
        /// <param name="reqDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<GenerateDto> Ali_CreateSessionAsync(AliCreateSessionRequest reqDto, CancellationToken cancellationToken = default)
        {
            return await PostJsonAsync("/lmp-cloud-ias-server/api/aliAgent/V1/sessionCreate", reqDto, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// 删除会话
        /// </summary>
        /// <param name="reqDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<GenerateDto> Ali_DeleteSessionAsync(AliDeleteSessionRequest reqDto, CancellationToken cancellationToken = default)
        {
            return await PostJsonAsync("/lmp-cloud-ias-server/api/aliAgent/V1/sessionDel", reqDto, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// 上传文件
        /// </summary>
        /// <param name="agentcode"></param>
        /// <param name="sessionId"></param>
        /// <param name="fileStream"></param>
        /// <param name="fileName"></param>
        /// <param name="agentVersion"></param>
        /// <param name="contentType"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<GenerateDto> Ali_UploadFileAsync(string agentcode, string sessionId, Stream fileStream, string fileName, string agentVersion = null, string contentType = "application/octet-stream", CancellationToken cancellationToken = default)
        {
            var fieIds = new Dictionary<string, string>
            {
                { "agentCode", agentcode },
                { "sessionId", sessionId }
            };
            if (!string.IsNullOrEmpty(agentVersion)) fieIds.Add("agentVersion", agentVersion);

            return await PostFormFileAsync("/lmp-cloud-ias-server/api/aliAgent/V1/sessionUpload", fieIds, "file", fileStream, fileName, contentType, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// 普通请求（非流式输出）
        /// </summary>
        /// <param name="reqDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<GenerateDto> Ali_RunAsync(AliRunRequest reqDto, CancellationToken cancellationToken = default)
        {
            return await PostJsonAsync("/lmp-cloud-ias-server/api/aliAgent/V1/sessionRun", reqDto, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// 流式输出
        /// </summary>
        /// <param name="reqDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async IAsyncEnumerable<string> Ali_RunAsyncStream(AliRunRequest reqDto, CancellationToken cancellationToken = default)
        {
            await foreach (var eventData in ReadServerSentEventsAsync("/lmp-cloud-ias-server/api/aliAgent/V1/sessionRun", reqDto, cancellationToken).ConfigureAwait(false))
            {
                //Console.WriteLine($"Received event: {eventData}");
                yield return eventData;
            }


        }

        #endregion

        #region --- 大模型服务（语义/视觉/多模态） ---

        /// <summary>
        /// 语义大模型（chat/completions）
        /// POST /mp-cloud-ias-server/api/llm/chat/completions/ 或 /lmp-cloud-ias-server/api/llm/chat/completions/V2
        /// 文档中 messages 必填，model 必填，stream 可选（流式时服务器会以 event:data 输出）
        /// </summary>
        public async Task<GenerateDto> SemanticChatAsync(LLMRequest reqDto, bool useV2 = false, CancellationToken cancellationToken = default)
        {
            var path = useV2 ? "/lmp-cloud-ias-server/api/llm/chat/completions/V2" : "/mp-cloud-ias-server/api/llm/chat/completions/";
            return await PostJsonAsync(path, reqDto, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// 视觉大模型（image recognition）
        /// POST /lmp-cloud-ias-server/api/lvm/completions/
        /// data: array of { image_name, image_type (url|base64), image_data }
        /// </summary>
        public async Task<GenerateDto> VisualModelAsync(VisualModelRequest reqDto, CancellationToken cancellationToken = default)
        {
            return await PostJsonAsync("/lmp-cloud-ias-server/api/lvm/completions/", reqDto, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// 多模态大模型 /vlm/chat/completions/
        /// </summary>
        public async Task<GenerateDto> MultimodalChatAsync(VLMRequest reqDto, bool useV2 = false, CancellationToken cancellationToken = default)
        {
            var path = useV2 ? "/lmp-cloud-ias-server/api/vlm/chat/completions/V2" : "/lmp-cloud-ias-server/api/vlm/chat/completions/";
            return await PostJsonAsync(path, reqDto, cancellationToken).ConfigureAwait(false);
        }

        #endregion

        #region --- 反馈接口（模型/智能体/小模型） ---

        public async Task<GenerateDto> ModelServiceFeedbackAsync(ModelFeedbackRequest reqDto, CancellationToken cancellationToken = default)
        {
            return await PostJsonAsync("/lmp-cloud-ias-server/api/callback/model", reqDto, cancellationToken).ConfigureAwait(false);
        }

        public async Task<GenerateDto> AgentServiceFeedbackAsync(AgentFeedbackRequest reqDto, CancellationToken cancellationToken = default)
        {
            return await PostJsonAsync("/lmp-cloud-ias-server/api/callback/agent", reqDto, cancellationToken).ConfigureAwait(false);
        }

        public async Task<GenerateDto> SmallModelFeedbackAsync(SmallModelFeedbackRequest reqDto, CancellationToken cancellationToken = default)
        {
            return await PostJsonAsync("/lmp-cloud-ias-server/api/callback/small/model", reqDto, cancellationToken).ConfigureAwait(false);
        }

        #endregion

        #region --- RequestDTOs 


    }

    /// <summary>
    /// 通用返回结构 这里只是做个透传 所以原封不动返回AI接口给们的数据 如果需要处理其中的字段可以用dynamic或者JObject 或者做部分字段的DTO用于映射
    /// </summary>
    public class GenerateDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }

        public GenerateDto(object data, bool success = true, string msg = "")
        {
            Data = data;
            Message = msg;
            Success = success;
        }
    }

    //网关兼容服务接口
    public class CreateSessionRequest
    {
        public string agentId { get; set; }
        public string agentVersion { get; set; } // 非必须 阿里请求必填
    }
    public class DeleteSessionRequest
    {
        public string sessionId { get; set; }
        public string agentId { get; set; }
        public string agentVersion { get; set; }
    }
    public class AgentRunRequest
    {
        public string agentId { get; set; }
        public string agentVersion { get; set; }
        public string sessionId { get; set; }
        public string text { get; set; } // 文档用 text 字段
        public bool stream { get; set; } = false;
        public List<string> files { get; set; }
        public object metadata { get; set; }
    }

    // 百度智能体 DTOs
    public class BdCreateSessionRequest
    {
        public string app_id { get; set; }
        public string department_id { get; set; }
    }
    public class BdDeleteSessionRequest
    {
        public string app_id { get; set; }
        public string conversation_id { get; set; }
        public string department_id { get; set; }
    }
    public class BdUploadRequest
    {
        public string app_id { get; set; }
        public string conversation_id { get; set; }
        public string department_id { get; set; }
        public string file { get; set; }
    }
    public class BdRunRequest
    {
        public string app_id { get; set; }
        public string conversation_id { get; set; }
        public string department_id { get; set; }
        public string file_ids { get; set; }
        public string query { get; set; }
        public bool stream { get; set; } = false;

    }

    // 阿里智能体 DTOs
    public class AliCreateSessionRequest
    {
        public string agentCode { get; set; }
        public string agentVersion { get; set; }
    }
    public class AliDeleteSessionRequest
    {
        public string sessionId { get; set; }
        public string agentCode { get; set; }
        public string agentVersion { get; set; }
    }
    public class AliRunRequest
    {
        public string agentCode { get; set; }
        public string agentVersion { get; set; }
        public bool delta { get; set; } = false;
        public AgentMessage message { get; set; }
        public string sessionId { get; set; }
        public bool stream { get; set; } = false;
        public bool trace { get; set; } = false;

    }
    public class AgentMessage
    {
        public string text { get; set; }
        public object metadata { get; set; }
        public List<Attachment> attachments { get; set; }
    }
    public class Attachment
    {
        public string url { get; set; }
        public string name { get; set; }
    }

    // LLM / VLM DTOs（语义/多模态）
    public class LLMRequest
    {
        public List<MessageItem> messages { get; set; }
        public string model { get; set; }
        public bool? stream { get; set; }
        public float? temperature { get; set; }
        public float? top_p { get; set; }
        public float? presence_penalty { get; set; }
        public int? max_tokens { get; set; }
        public Tools tools { get; set; }
        public object tool_choice { get; set; }

    }
    public class MessageItem
    {
        public string role { get; set; }
        public string content { get; set; }
    }
    public class Tools
    {
        public string type { get; set; }
        public Fun function { get; set; }

    }
    public class Fun
    {
        public string type { get; set; }
        public string escription { get; set; }
        public string parameters { get; set; }
    }

    // 视觉模型 DTOs
    public class VisualModelRequest
    {
        public List<VisualInput> data { get; set; }
        public string model { get; set; }
    }
    public class VisualInput
    {
        public string image_name { get; set; }
        public string image_type { get; set; }
        public string image_data { get; set; }
    }

    // VLM（多模态）DTOs
    public class VLMRequest
    {
        public List<VLMMessage> messages { get; set; }
        public string model { get; set; }
        public bool? stream { get; set; }
        public float? temperature { get; set; }
        public float? top_p { get; set; }
        public int? max_tokens { get; set; }
    }
    public class VLMMessage
    {
        public string role { get; set; }
        public List<VLMContent> content { get; set; }
    }
    public class VLMContent
    {
        public string type { get; set; }
        public string text { get; set; }
        public string image { get; set; }
    }

    // 反馈 DTOs
    public class ModelFeedbackRequest
    {
        public string model { get; set; }
        public string query { get; set; }
        public string answer { get; set; }
        public string status { get; set; }
        public string customEvaluation { get; set; }
        public string suggestion { get; set; }
    }
    public class AgentFeedbackRequest
    {
        public string agentId { get; set; }
        public string agentVersion { get; set; }
        public string sessionId { get; set; }
        public string messageId { get; set; }
        public string query { get; set; }
        public string answer { get; set; }
        public string status { get; set; }
        public string customEvaluation { get; set; }
        public string suggestion { get; set; }
        public string userId { get; set; }
    }
    public class SmallModelFeedbackRequest
    {
        public string sceneName { get; set; }
        public string model { get; set; }
        public string modelType { get; set; }
        public string feedBackType { get; set; }
        public string inputImageName { get; set; }
        public string inputImageData { get; set; }
        public string outputImageName { get; set; }
        public string outputImageData { get; set; }
        public object metadata { get; set; }
        public string customEvaluation { get; set; }
        public string suggestion { get; set; }
        public string dateTime { get; set; }
    }

    #endregion
}
