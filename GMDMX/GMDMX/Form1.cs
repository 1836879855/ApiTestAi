using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Newtonsoft.Json;

namespace GMDMX
{
    public partial class Form1 : XtraForm
    {
        // 千问API相关配置
        //private const string API_URL = "https://dashscope.aliyuncs.com/api/v1/services/aigc/text-generation/generation";
        //private string _apiKey = "sk-6f4987a787504160a4065691add5ce64"; // 请替换为你的API Key
        //http://localhost:5247/api/User/StreamTest 本地测试流式输出（单元测试）

        private readonly HttpClient _httpClient;
        private string _httpCode;

        public Form1()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(60);
            txt_token.Text = "fdb49703461b482aab743221812ddb44";//token
            //txt_token.Text = "d8jm7cHVRoGeE31A2AZPFZoLLDBmgB8o";//token
            txt_interface.Text = "https://dashscope.aliyuncs.com/api/v1/services/aigc/text-generation/generation";//API_URL
            txt_xsm.Text = string.Empty;
            txt_request.Text = @"
             {
             ""model"": ""qwen-turbo"",
             ""input"": {
             ""prompt"": ""你好""
                 },
             ""parameters"": { 
             ""temperature"": 0.7,
             ""top_p"": 0.9,
             ""max_tokens"": 1024
                 }
             }
            ";
        }

        /// <summary>
        /// 发送请求
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btn_send_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_token.Text))
            {
                XtraMessageBox.Show("请输入API Key", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(txt_interface.Text))
            {
                XtraMessageBox.Show("请输入接口地址", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var prompt = txt_request.Text;
            try
            {
                btn_send.Enabled = false;
                txt_response.Text = "正在请求..." + "\r\n";

                // 异步调用API
                await CallQianWenAPI(prompt);

            }
            catch (Exception ex)
            {
                txt_response.Text = $"请求失败: {ex.Message}" + "\r\n";
            }
            finally
            {
                btn_send.Enabled = true;
            }
        }

         
        /// <summary>
        /// 调用大模型并解析
        /// </summary>
        /// <param name="prompt"></param>
        /// <returns></returns>
        private async Task CallQianWenAPI(string prompt)
        {
            try
            {
                // 设置请求头
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                //_httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {txt_token.Text}");
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"{txt_token.Text}");//新的接口不需要Bearer 
                if (radioGroup2.SelectedIndex == 1)//流式输出
                {
                    _httpClient.DefaultRequestHeaders.Add("X-DashScope-SSE", "enable");
                }
                if (!string.IsNullOrWhiteSpace(txt_xsm.Text))
                {
                    _httpClient.DefaultRequestHeaders.Add("x-sfm-workspacecode", txt_xsm.Text);
                }

                var content = string.IsNullOrWhiteSpace(prompt)
                              ? null
                              : new StringContent(prompt, Encoding.UTF8, "application/json");

                var response = radioGroup2.SelectedIndex == 0
                               ? await _httpClient.PostAsync(txt_interface.Text, content)
                               : await _httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Post, txt_interface.Text) { Content = content }, HttpCompletionOption.ResponseHeadersRead);

                _httpCode = response.StatusCode.ToString();
                response.EnsureSuccessStatusCode();
                if (radioGroup2.SelectedIndex == 0)//非流式输出
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var temp = JsonConvert.DeserializeObject(responseContent);
                    string res = JsonConvert.SerializeObject(temp, Formatting.Indented);
                    if (string.IsNullOrWhiteSpace(res))
                    {
                        return;
                    }
                    txt_response.Text = $"返回代码:{_httpCode}" + "\r\n" + res + "\r\n";
                }
                else
                {
                    txt_response.Text = string.Empty;
                    await Task.Run(async () =>
                    {
                        using (var stream = await response.Content.ReadAsStreamAsync())
                        {
                            using (var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, bufferSize: 1024))
                            {

                                while (!reader.EndOfStream)
                                {
                                    string line = await reader.ReadLineAsync();
                                    if (!string.IsNullOrWhiteSpace(line))
                                    {
                                        #region 格式化
                                        //// 每一行可能是形如：data: { "content": "hello" }
                                        //if (line.StartsWith("content:"))
                                        //{
                                        //    var jsonStr = line.Substring("content: ".Length);
                                        //    var obj = JsonConvert.DeserializeObject<QianWenStreamResponse>(jsonStr);
                                        //    if (!string.IsNullOrWhiteSpace(obj?.Content))
                                        //    {
                                        //        AppendOutput(obj.Content); // UI线程更新
                                        //    }
                                        //} 
                                        #endregion
                                        AppendOutput(line); // UI线程更新
                                        //await Task.Delay(10000);
                                    }
                                }
                            }
                        }
                    });
                }
            }
            catch (HttpRequestException ex)
            {
                txt_response.Text = $"返回代码:{_httpCode}\r\nHTTP请求错误: {ex.ToString()}";
            }
            catch (JsonException ex)
            {
                txt_response.Text = $"返回代码:{_httpCode}\r\nJSON解析错误: {ex.Message}";
            }
            catch (Exception ex)
            {
                txt_response.Text = $"返回代码:{_httpCode}\r\n发生错误: {ex.Message}";
            }
        }

        private void AppendOutput(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() =>
                {
                    txt_response.AppendText(text + Environment.NewLine); // 输出控件
                }));
            }
            else
            {
                txt_response.AppendText(text + Environment.NewLine); // 输出控件
            }
        }


    }

}

#region 流式读取测试
//using System;
//using System.IO;
//using System.Net.Http;
//using System.Net.Http.Headers;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using DevExpress.XtraEditors;
//using Newtonsoft.Json;

//namespace GMDMX
//{
//    public partial class Form1 : XtraForm
//    {
//        // 千问API相关配置
//        //private const string API_URL = "https://dashscope.aliyuncs.com/api/v1/services/aigc/text-generation/generation";
//        //private string _apiKey = "sk-6f4987a787504160a4065691add5ce64"; // 请替换为你的API Key
//        //http://localhost:5247/api/User/StreamTest 本地测试流式输出（单元测试）

//        private readonly HttpClient _httpClient;
//        private string _httpCode;
//        public Form1()
//        {
//            InitializeComponent();
//            _httpClient = new HttpClient();
//            _httpClient.Timeout = TimeSpan.FromSeconds(60);
//            txt_token.Text = "sk-6f4987a787504160a4065691add5ce64";//token
//            txt_interface.Text = "http://localhost:5247/api/User/StreamTest";//API_URL
//            txt_xsm.Text = string.Empty;
//            //txt_request.Text = @"
//            // {
//            // ""model"": ""qwen-turbo"",
//            // ""input"": {
//            // ""prompt"": ""你好""
//            //     },
//            // ""parameters"": {
//            // ""temperature"": 0.7,
//            // ""top_p"": 0.9,
//            // ""max_tokens"": 1024
//            //     }
//            // }
//            //";

//        }

//        /// <summary>
//        /// 发送请求
//        /// </summary>
//        /// <param name="sender"></param>
//        /// <param name="e"></param>
//        private async void btn_send_Click(object sender, EventArgs e)
//        {
//            if (string.IsNullOrEmpty(txt_token.Text))
//            {
//                XtraMessageBox.Show("请输入API Key", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }
//            if (string.IsNullOrEmpty(txt_interface.Text))
//            {
//                XtraMessageBox.Show("请输入接口地址", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            var prompt = txt_request.Text;
//            try
//            {
//                btn_send.Enabled = false;
//                txt_response.Text = "正在请求..." + "\r\n";

//                // 异步调用API
//                await CallQianWenAPI(prompt);

//            }
//            catch (Exception ex)
//            {
//                txt_response.Text = $"请求失败: {ex.Message}" + "\r\n";
//            }
//            finally
//            {
//                btn_send.Enabled = true;
//            }
//        }

//        /// <summary>
//        /// 调用大模型并解析
//        /// </summary>
//        /// <param name="prompt"></param>
//        /// <returns></returns>
//        private async Task CallQianWenAPI(string prompt)
//        {
//            try
//            {
//                // 设置请求头
//                _httpClient.DefaultRequestHeaders.Clear();
//                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
//                //_httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {txt_token.Text}");

//                if (!string.IsNullOrWhiteSpace(txt_xsm.Text))
//                {
//                    _httpClient.DefaultRequestHeaders.Add("x-sfm-workspacecode", txt_xsm.Text);
//                }

//                var content = string.IsNullOrWhiteSpace(prompt)
//                              ? null
//                              : new StringContent(prompt, Encoding.UTF8, "application/json");

//                var response = radioGroup2.SelectedIndex == 0
//                               ? await _httpClient.PostAsync(txt_interface.Text, content)
//                               : await _httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Post, txt_interface.Text) { Content = content }, HttpCompletionOption.ResponseHeadersRead);

//                _httpCode = response.StatusCode.ToString();
//                response.EnsureSuccessStatusCode();
//                if (radioGroup2.SelectedIndex == 0)//非流式输出
//                {
//                    var responseContent = await response.Content.ReadAsStringAsync();
//                    var temp = JsonConvert.DeserializeObject(responseContent);
//                    string res = JsonConvert.SerializeObject(temp, Formatting.Indented);
//                    if (string.IsNullOrWhiteSpace(res))
//                    {
//                        return;
//                    }
//                    txt_response.Text = $"返回代码:{_httpCode}" + "\r\n" + res + "\r\n";
//                }
//                else
//                {
//                    await Task.Run(async () =>
//                    {
//                        using (var stream = await response.Content.ReadAsStreamAsync())
//                        {
//                            using (var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, bufferSize: 1024))
//                            {
//                                while (!reader.EndOfStream)
//                                {
//                                    string line = await reader.ReadLineAsync();
//                                    if (!string.IsNullOrWhiteSpace(line))
//                                    {
//                                        #region 格式化
//                                        //// 每一行可能是形如：data: { "content": "hello" }
//                                        //if (line.StartsWith("content:"))
//                                        //{
//                                        //    var jsonStr = line.Substring("content: ".Length);
//                                        //    var obj = JsonConvert.DeserializeObject<QianWenStreamResponse>(jsonStr);
//                                        //    if (!string.IsNullOrWhiteSpace(obj?.Content))
//                                        //    {
//                                        //        AppendOutput(obj.Content); // UI线程更新
//                                        //    }
//                                        //} 
//                                        #endregion
//                                        AppendOutput(line); // UI线程更新
//                                    }
//                                }
//                            }
//                        }
//                    });
//                }
//            }
//            catch (HttpRequestException ex)
//            {
//                txt_response.Text = $"返回代码:{_httpCode}\r\nHTTP请求错误: {ex.Message}";
//            }
//            catch (JsonException ex)
//            {
//                txt_response.Text = $"返回代码:{_httpCode}\r\nJSON解析错误: {ex.Message}";
//            }
//            catch (Exception ex)
//            {
//                txt_response.Text = $"返回代码:{_httpCode}\r\n发生错误: {ex.Message}";
//            }
//        }

//        private void AppendOutput(string text)
//        {

//            if (InvokeRequired)
//            {
//                Invoke(new Action(() =>
//                {
//                    txt_response.AppendText(text + Environment.NewLine); // 输出控件
//                }));
//            }
//            else
//            {
//                txt_response.AppendText(text + Environment.NewLine); // 输出控件
//            }
//        }
//    }
//}
#endregion

#region AI请求头修正 废弃

///// <summary>
///// 调用大模型并解析
///// </summary>
///// <param name="prompt"></param>
///// <returns></returns>
//private async Task CallQianWenAPI(string prompt)
//{
//    try
//    {
//        // 创建HttpRequestMessage对象
//        var requestMessage = new HttpRequestMessage(HttpMethod.Post, txt_interface.Text);

//        // 设置请求头
//        requestMessage.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

//        // 添加Authorization请求头，注意接口要求不需要Bearer前缀
//        requestMessage.Headers.Add("Authorization", txt_token.Text);

//        // 如果是流式输出
//        if (radioGroup2.SelectedIndex == 1)
//        {
//            requestMessage.Headers.Add("X-DashScope-SSE", "enable");
//        }

//        // 如果提供了xsm（工作空间代码），则添加该头
//        if (!string.IsNullOrWhiteSpace(txt_xsm.Text))
//        {
//            requestMessage.Headers.Add("x-sfm-workspacecode", txt_xsm.Text);
//        }

//        // 设置请求内容
//        var content = string.IsNullOrWhiteSpace(prompt)
//                       ? null
//                       : new StringContent(prompt, Encoding.UTF8, "application/json");

//        // 设置 Content-Type 请求头到 HttpContent.Headers 中
//        if (content != null)
//        {
//            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
//            requestMessage.Content = content;
//        }

//        // 发送请求
//        var response = radioGroup2.SelectedIndex == 0
//                        ? await _httpClient.SendAsync(requestMessage)
//                        : await _httpClient.SendAsync(requestMessage, HttpCompletionOption.ResponseHeadersRead);

//        _httpCode = response.StatusCode.ToString();
//        response.EnsureSuccessStatusCode();

//        if (radioGroup2.SelectedIndex == 0) // 非流式输出
//        {
//            var responseContent = await response.Content.ReadAsStringAsync();
//            var temp = JsonConvert.DeserializeObject(responseContent);
//            string res = JsonConvert.SerializeObject(temp, Formatting.Indented);
//            if (string.IsNullOrWhiteSpace(res))
//            {
//                return;
//            }
//            txt_response.Text = $"返回代码:{_httpCode}" + "\r\n" + res + "\r\n";
//        }
//        else // 流式输出
//        {
//            txt_response.Text = string.Empty;
//            await Task.Run(async () =>
//            {
//                using (var stream = await response.Content.ReadAsStreamAsync())
//                {
//                    using (var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, bufferSize: 1024))
//                    {
//                        while (!reader.EndOfStream)
//                        {
//                            string line = await reader.ReadLineAsync();
//                            if (!string.IsNullOrWhiteSpace(line))
//                            {
//                                // 格式化输出
//                                AppendOutput(line); // UI线程更新
//                            }
//                        }
//                    }
//                }
//            });
//        }
//    }
//    catch (HttpRequestException ex)
//    {
//        txt_response.Text = $"返回代码:{_httpCode}\r\nHTTP请求错误: {ex.ToString()}";
//    }
//    catch (JsonException ex)
//    {
//        txt_response.Text = $"返回代码:{_httpCode}\r\nJSON解析错误: {ex.Message}";
//    }
//    catch (Exception ex)
//    {
//        txt_response.Text = $"返回代码:{_httpCode}\r\n发生错误: {ex.Message}";
//    }
//} 
#endregion
