namespace ApiTestAi
{
    partial class ApiTestForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            rdg_api = new DevExpress.XtraEditors.RadioGroup();
            mtxt_send = new DevExpress.XtraEditors.MemoEdit();
            btn_send = new DevExpress.XtraEditors.SimpleButton();
            memoEdit2 = new DevExpress.XtraEditors.MemoEdit();
            textEdit1 = new DevExpress.XtraEditors.TextEdit();
            textEdit2 = new DevExpress.XtraEditors.TextEdit();
            txt_cur = new DevExpress.XtraEditors.TextEdit();
            textEdit3 = new DevExpress.XtraEditors.TextEdit();
            txt_curApi = new DevExpress.XtraEditors.TextEdit();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem7 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem8 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem9 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)rdg_api.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)mtxt_send.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoEdit2.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEdit1.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEdit2.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txt_cur.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEdit3.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txt_curApi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem9).BeginInit();
            SuspendLayout();
            // 
            // layoutControl1
            // 
            layoutControl1.Controls.Add(rdg_api);
            layoutControl1.Controls.Add(mtxt_send);
            layoutControl1.Controls.Add(btn_send);
            layoutControl1.Controls.Add(memoEdit2);
            layoutControl1.Controls.Add(textEdit1);
            layoutControl1.Controls.Add(textEdit2);
            layoutControl1.Controls.Add(txt_cur);
            layoutControl1.Controls.Add(textEdit3);
            layoutControl1.Controls.Add(txt_curApi);
            layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl1.Location = new System.Drawing.Point(0, 0);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.Root = Root;
            layoutControl1.Size = new System.Drawing.Size(1071, 808);
            layoutControl1.TabIndex = 0;
            layoutControl1.Text = "layoutControl1";
            // 
            // rdg_api
            // 
            rdg_api.Location = new System.Drawing.Point(12, 84);
            rdg_api.Name = "rdg_api";
            rdg_api.Properties.AllowHtmlDraw = DevExpress.Utils.DefaultBoolean.True;
            rdg_api.Properties.Columns = 3;
            rdg_api.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] { new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "json字符串请求"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/session/create"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/session/delete"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/session/file/upload"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/session/run"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/bdAgent/V1/sessionCreate"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/bdAgent/V1/sessionDel"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/bdAgent/V1/sessionUpload"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/bdAgent/V1/sessionRun"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/aliAgent/V1/sessionCreate"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/aliAgent/V1/sessionDel"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/aliAgent/V1/sessionUpload"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/aliAgent/V1/sessionRun"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/aliAgent/V1/sessionRun(流式输出)"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/session/run/V2(智能体)"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/mp-cloud-ias-server/api/llm/chat/completions/"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/llm/chat/completions/V2"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/lvm/completions/"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/vlm/chat/completions/"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/vlm/chat/completions/V2"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/callback/model"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/callback/agent"), new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "/lmp-cloud-ias-server/api/callback/small/model") });
            rdg_api.Size = new System.Drawing.Size(1047, 242);
            rdg_api.StyleController = layoutControl1;
            rdg_api.TabIndex = 4;
            rdg_api.SelectedIndexChanged += rdg_api_SelectedIndexChanged;
            // 
            // mtxt_send
            // 
            mtxt_send.Location = new System.Drawing.Point(12, 378);
            mtxt_send.Name = "mtxt_send";
            mtxt_send.Size = new System.Drawing.Size(1047, 140);
            mtxt_send.StyleController = layoutControl1;
            mtxt_send.TabIndex = 5;
            // 
            // btn_send
            // 
            btn_send.Location = new System.Drawing.Point(12, 522);
            btn_send.Name = "btn_send";
            btn_send.Size = new System.Drawing.Size(1047, 22);
            btn_send.StyleController = layoutControl1;
            btn_send.TabIndex = 6;
            btn_send.Text = "发送请求";
            btn_send.Click += btn_send_Click;
            // 
            // memoEdit2
            // 
            memoEdit2.Location = new System.Drawing.Point(12, 548);
            memoEdit2.Name = "memoEdit2";
            memoEdit2.Size = new System.Drawing.Size(1047, 248);
            memoEdit2.StyleController = layoutControl1;
            memoEdit2.TabIndex = 7;
            // 
            // textEdit1
            // 
            textEdit1.Location = new System.Drawing.Point(311, 36);
            textEdit1.Name = "textEdit1";
            textEdit1.Size = new System.Drawing.Size(748, 20);
            textEdit1.StyleController = layoutControl1;
            textEdit1.TabIndex = 8;
            textEdit1.EditValueChanged += textEdit1_EditValueChanged;
            // 
            // textEdit2
            // 
            textEdit2.Location = new System.Drawing.Point(311, 60);
            textEdit2.Name = "textEdit2";
            textEdit2.Size = new System.Drawing.Size(748, 20);
            textEdit2.StyleController = layoutControl1;
            textEdit2.TabIndex = 9;
            // 
            // txt_cur
            // 
            txt_cur.Location = new System.Drawing.Point(311, 330);
            txt_cur.Name = "txt_cur";
            txt_cur.Size = new System.Drawing.Size(748, 20);
            txt_cur.StyleController = layoutControl1;
            txt_cur.TabIndex = 10;
            // 
            // textEdit3
            // 
            textEdit3.Location = new System.Drawing.Point(311, 12);
            textEdit3.Name = "textEdit3";
            textEdit3.Size = new System.Drawing.Size(748, 20);
            textEdit3.StyleController = layoutControl1;
            textEdit3.TabIndex = 11;
            textEdit3.EditValueChanged += textEdit3_EditValueChanged;
            // 
            // txt_curApi
            // 
            txt_curApi.Location = new System.Drawing.Point(311, 354);
            txt_curApi.Name = "txt_curApi";
            txt_curApi.Size = new System.Drawing.Size(748, 20);
            txt_curApi.StyleController = layoutControl1;
            txt_curApi.TabIndex = 12;
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem1, layoutControlItem2, layoutControlItem3, layoutControlItem4, layoutControlItem5, layoutControlItem6, layoutControlItem7, layoutControlItem8, layoutControlItem9 });
            Root.Name = "Root";
            Root.Size = new System.Drawing.Size(1071, 808);
            Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = rdg_api;
            layoutControlItem1.Location = new System.Drawing.Point(0, 72);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new System.Drawing.Size(1051, 246);
            layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = mtxt_send;
            layoutControlItem2.Location = new System.Drawing.Point(0, 366);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new System.Drawing.Size(1051, 144);
            layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem3
            // 
            layoutControlItem3.Control = btn_send;
            layoutControlItem3.Location = new System.Drawing.Point(0, 510);
            layoutControlItem3.Name = "layoutControlItem3";
            layoutControlItem3.Size = new System.Drawing.Size(1051, 26);
            layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            layoutControlItem3.TextVisible = false;
            // 
            // layoutControlItem4
            // 
            layoutControlItem4.Control = memoEdit2;
            layoutControlItem4.Location = new System.Drawing.Point(0, 536);
            layoutControlItem4.Name = "layoutControlItem4";
            layoutControlItem4.Size = new System.Drawing.Size(1051, 252);
            layoutControlItem4.TextSize = new System.Drawing.Size(0, 0);
            layoutControlItem4.TextVisible = false;
            // 
            // layoutControlItem5
            // 
            layoutControlItem5.Control = textEdit1;
            layoutControlItem5.Location = new System.Drawing.Point(0, 24);
            layoutControlItem5.Name = "layoutControlItem5";
            layoutControlItem5.Size = new System.Drawing.Size(1051, 24);
            layoutControlItem5.Text = "接口地址（用于json字符串请求测试）";
            layoutControlItem5.TextSize = new System.Drawing.Size(287, 14);
            // 
            // layoutControlItem6
            // 
            layoutControlItem6.Control = textEdit2;
            layoutControlItem6.Location = new System.Drawing.Point(0, 48);
            layoutControlItem6.Name = "layoutControlItem6";
            layoutControlItem6.Size = new System.Drawing.Size(1051, 24);
            layoutControlItem6.Text = "Token";
            layoutControlItem6.TextSize = new System.Drawing.Size(287, 14);
            // 
            // layoutControlItem7
            // 
            layoutControlItem7.Control = txt_cur;
            layoutControlItem7.Location = new System.Drawing.Point(0, 318);
            layoutControlItem7.Name = "layoutControlItem7";
            layoutControlItem7.Size = new System.Drawing.Size(1051, 24);
            layoutControlItem7.Text = "当前选中";
            layoutControlItem7.TextSize = new System.Drawing.Size(287, 14);
            // 
            // layoutControlItem8
            // 
            layoutControlItem8.Control = textEdit3;
            layoutControlItem8.Location = new System.Drawing.Point(0, 0);
            layoutControlItem8.Name = "layoutControlItem8";
            layoutControlItem8.Size = new System.Drawing.Size(1051, 24);
            layoutControlItem8.Text = "IP和端口，默认使用这个（和下面的接口地址二选一）";
            layoutControlItem8.TextSize = new System.Drawing.Size(287, 14);
            // 
            // layoutControlItem9
            // 
            layoutControlItem9.Control = txt_curApi;
            layoutControlItem9.Location = new System.Drawing.Point(0, 342);
            layoutControlItem9.Name = "layoutControlItem9";
            layoutControlItem9.Size = new System.Drawing.Size(1051, 24);
            layoutControlItem9.Text = "当前接口";
            layoutControlItem9.TextSize = new System.Drawing.Size(287, 14);
            // 
            // ApiTestForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1071, 808);
            Controls.Add(layoutControl1);
            Name = "ApiTestForm";
            Text = "ApiTestForm";
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)rdg_api.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)mtxt_send.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoEdit2.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEdit1.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEdit2.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txt_cur.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEdit3.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txt_curApi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem5).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem6).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem7).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem8).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem9).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraEditors.RadioGroup rdg_api;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraEditors.MemoEdit mtxt_send;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraEditors.SimpleButton btn_send;
        private DevExpress.XtraEditors.MemoEdit memoEdit2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraEditors.TextEdit textEdit1;
        private DevExpress.XtraEditors.TextEdit textEdit2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraEditors.TextEdit txt_cur;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem7;
        private DevExpress.XtraEditors.TextEdit textEdit3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem8;
        private DevExpress.XtraEditors.TextEdit txt_curApi;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem9;
    }
}