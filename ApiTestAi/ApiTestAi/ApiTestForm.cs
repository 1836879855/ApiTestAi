using System;
using DevExpress.XtraEditors;
using enterpriseEnergyStats.Common.ChatAi;
using Newtonsoft.Json;

namespace ApiTestAi
{
    public partial class ApiTestForm : XtraForm
    {

        //打包命令
        //dotnet publish -c Release -r win-x64 --self-contained

        public ApiTestForm()
        {


            InitializeComponent();
            //StringBuilder sb = new StringBuilder();

            //for (int i = 1; i < rdg_api.Properties.Items.Count; i++)
            //{
            //    sb.AppendLine(rdg_api.Properties.Items[i].Description);
            //}
            //mtxt_send.Text = sb.ToString();
            txt_cur.Text = "json字符串请求";
        }

        private void WriteRes<T>(T t)
        {
            memoEdit2.Text = JsonConvert.SerializeObject(t, Formatting.Indented);
        }

        private void OptStreamText(string s)
        {
            memoEdit2.Text += s;

        }

        private async void btn_send_Click(object sender, EventArgs e)
        {
            try
            {
                GenerateDto res = null;
                ChataiHelper chataiHelper = null;
                if (!string.IsNullOrWhiteSpace(textEdit3.Text) && string.IsNullOrWhiteSpace(textEdit1.Text))
                {
                    chataiHelper = new ChataiHelper(textEdit3.Text, textEdit2.Text);
                }
                else
                {
                    chataiHelper = new ChataiHelper(txt_curApi.Text, textEdit2.Text);
                }

                switch (txt_cur.Text)
                {
                    case "json字符串请求":
                        res = await chataiHelper.PostJsonAsync(textEdit1.Text, mtxt_send.Text);
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/session/create":
                        res = await chataiHelper.CreateSessionAsync(JsonConvert.DeserializeObject<CreateSessionRequest>(mtxt_send.Text));
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/session/delete":
                        res = await chataiHelper.DeleteSessionAsync(JsonConvert.DeserializeObject<DeleteSessionRequest>(mtxt_send.Text));
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/session/run":
                        res = await chataiHelper.AgentRunAsync(JsonConvert.DeserializeObject<AgentRunRequest>(mtxt_send.Text));
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/session/run/V2":
                        res = await chataiHelper.AgentRunAsync(JsonConvert.DeserializeObject<AgentRunRequest>(mtxt_send.Text));
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/bdAgent/V1/sessionCreate":
                        res = await chataiHelper.Bd_CreateSessionAsync(JsonConvert.DeserializeObject<BdCreateSessionRequest>(mtxt_send.Text));
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/bdAgent/V1/sessionDel":
                        res = await chataiHelper.Bd_DeleteSessionAsync(JsonConvert.DeserializeObject<BdDeleteSessionRequest>(mtxt_send.Text));
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/bdAgent/V1/sessionRun":
                        res = await chataiHelper.Bd_RunAsync(JsonConvert.DeserializeObject<BdRunRequest>(mtxt_send.Text));
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/aliAgent/V1/sessionCreate":
                        res = await chataiHelper.Ali_CreateSessionAsync(JsonConvert.DeserializeObject<AliCreateSessionRequest>(mtxt_send.Text));
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/aliAgent/V1/sessionDel":
                        res = await chataiHelper.Ali_DeleteSessionAsync(JsonConvert.DeserializeObject<AliDeleteSessionRequest>(mtxt_send.Text));
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/aliAgent/V1/sessionRun":
                        res = await chataiHelper.Ali_RunAsync(JsonConvert.DeserializeObject<AliRunRequest>(mtxt_send.Text));
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/aliAgent/V1/sessionRun(流式输出)":
                        await foreach (var eventData in chataiHelper.Ali_RunAsyncStream(JsonConvert.DeserializeObject<AliRunRequest>(mtxt_send.Text)))
                        {
                            OptStreamText(eventData); // 这里处理流式数据，写入每个事件的数据
                        }
                        break;
                    case "/lmp-cloud-ias-server/api/llm/chat/completions/":
                        res = await chataiHelper.SemanticChatAsync(JsonConvert.DeserializeObject<LLMRequest>(mtxt_send.Text));
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/llm/chat/completions/V2":
                        res = await chataiHelper.SemanticChatAsync(JsonConvert.DeserializeObject<LLMRequest>(mtxt_send.Text), useV2: false);
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/lvm/completions/":
                        res = await chataiHelper.VisualModelAsync(JsonConvert.DeserializeObject<VisualModelRequest>(mtxt_send.Text));
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/vlm/chat/completions/":
                        res = await chataiHelper.MultimodalChatAsync(JsonConvert.DeserializeObject<VLMRequest>(mtxt_send.Text));
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/vlm/chat/completions/V2":
                        res = await chataiHelper.MultimodalChatAsync(JsonConvert.DeserializeObject<VLMRequest>(mtxt_send.Text), useV2: false);
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/callback/model":
                        res = await chataiHelper.ModelServiceFeedbackAsync(JsonConvert.DeserializeObject<ModelFeedbackRequest>(mtxt_send.Text));
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/callback/agent":
                        res = await chataiHelper.AgentServiceFeedbackAsync(JsonConvert.DeserializeObject<AgentFeedbackRequest>(mtxt_send.Text));
                        WriteRes(res);
                        break;
                    case "/lmp-cloud-ias-server/api/callback/small/model":
                        res = await chataiHelper.SmallModelFeedbackAsync(JsonConvert.DeserializeObject<SmallModelFeedbackRequest>(mtxt_send.Text));  
                        WriteRes(res);
                        break;

                    // 文件上传接口（已注释）
                    // case "/lmp-cloud-ias-server/api/session/file/upload": ; break;
                    // case "/lmp-cloud-ias-server/api/bdAgent/V1/sessionUpload":  ; break;
                    // case "/lmp-cloud-ias-server/api/aliAgent/V1/sessionUpload":  ; break;

                    default:
                        break;
                }

            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("请求出错：" + ex.Message);
            }
        }

        private void rdg_api_SelectedIndexChanged(object sender, EventArgs e)
        {
            txt_cur.Text = rdg_api.Properties.Items[rdg_api.SelectedIndex].Description;

            if (!string.IsNullOrEmpty(textEdit3.Text) && string.IsNullOrEmpty(textEdit1.Text))
            {
                txt_curApi.Text = textEdit3.Text + rdg_api.Properties.Items[rdg_api.SelectedIndex].Description; ;
            }
            memoEdit2.Text = "";

            switch (txt_cur.Text)
            {
                case "/lmp-cloud-ias-server/api/session/create": mtxt_send.Text = JsonConvert.SerializeObject(new CreateSessionRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/session/delete": mtxt_send.Text = JsonConvert.SerializeObject(new DeleteSessionRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/session/run": mtxt_send.Text = JsonConvert.SerializeObject(new AgentRunRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/session/run/V2": mtxt_send.Text = JsonConvert.SerializeObject(new AgentRunRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/bdAgent/V1/sessionCreate": mtxt_send.Text = JsonConvert.SerializeObject(new BdCreateSessionRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/bdAgent/V1/sessionDel": mtxt_send.Text = JsonConvert.SerializeObject(new BdDeleteSessionRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/bdAgent/V1/sessionRun": mtxt_send.Text = JsonConvert.SerializeObject(new BdRunRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/aliAgent/V1/sessionCreate": mtxt_send.Text = JsonConvert.SerializeObject(new AliCreateSessionRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/aliAgent/V1/sessionDel": mtxt_send.Text = JsonConvert.SerializeObject(new AliDeleteSessionRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/aliAgent/V1/sessionRun": mtxt_send.Text = JsonConvert.SerializeObject(new AliRunRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/aliAgent/V1/sessionRun(流式输出)": mtxt_send.Text = JsonConvert.SerializeObject(new AliRunRequest(), Formatting.Indented); break;
                case "/mp-cloud-ias-server/api/llm/chat/completions/": mtxt_send.Text = JsonConvert.SerializeObject(new LLMRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/llm/chat/completions/V2": mtxt_send.Text = JsonConvert.SerializeObject(new LLMRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/lvm/completions/": mtxt_send.Text = JsonConvert.SerializeObject(new VisualModelRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/vlm/chat/completions/": mtxt_send.Text = JsonConvert.SerializeObject(new VLMRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/vlm/chat/completions/V2": mtxt_send.Text = JsonConvert.SerializeObject(new VLMRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/callback/model": mtxt_send.Text = JsonConvert.SerializeObject(new ModelFeedbackRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/callback/agent": mtxt_send.Text = JsonConvert.SerializeObject(new AgentFeedbackRequest(), Formatting.Indented); break;
                case "/lmp-cloud-ias-server/api/callback/small/model": mtxt_send.Text = JsonConvert.SerializeObject(new SmallModelFeedbackRequest(), Formatting.Indented); break;

                //文件的几种上传方式
                //case "/lmp-cloud-ias-server/api/session/file/upload": ; break;
                //case "/lmp-cloud-ias-server/api/bdAgent/V1/sessionUpload":  ; break;
                //case "/lmp-cloud-ias-server/api/aliAgent/V1/sessionUpload":  ; break;
                default:
                    break;
            }
        }

        private void textEdit1_EditValueChanged(object sender, EventArgs e)
        {
            textEdit3.Text = string.Empty;
            if (!string.IsNullOrEmpty(textEdit1.Text))
            {
                txt_curApi.Text = textEdit1.Text;
            }
        }

        private void textEdit3_EditValueChanged(object sender, EventArgs e)
        {
            textEdit1.Text = string.Empty;
            if (!string.IsNullOrEmpty(textEdit3.Text))
            {
                txt_curApi.Text = textEdit3.Text + rdg_api.Properties.Items[rdg_api.SelectedIndex].Description; ;
            }

        }
    }
}