using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace FakeConsole
{
    /// <summary>自动换装佩戴名单：自动按 StdMode 读取 HeroDB，再按职业勾选。</summary>
    public class AutoWearDialog : Form
    {
        private readonly string versionDir;
        private readonly List<WearItemSetting> dbItems = new List<WearItemSetting>();
        private readonly HashSet<string> dbNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly List<WearItemSetting> candidates = new List<WearItemSetting>();
        private readonly Dictionary<string, WearItemSetting> candidateByName =
            new Dictionary<string, WearItemSetting>(StringComparer.OrdinalIgnoreCase);
        private readonly List<HashSet<string>> selectedSets = new List<HashSet<string>>();
        private readonly UiButton[] jobButtons = new UiButton[3];
        private readonly List<UiButton> slotButtons = new List<UiButton>();
        private Label lblStats;

        private List<JobWearSetting> jobs = new List<JobWearSetting>();
        private int currentJob = 0;
        private string currentSlot = null;
        private bool loading = false;
        private bool errorShown = false;
        private string dbError = "";
        private int unknownCount = 0;
        private GoldCard card;
        private DarkListView list;
        private TextBox txtSearch, txtManual;
        private UiButton okButton, cancelButton;

        public List<JobWearSetting> ResultJobs { get; private set; }

        public AutoWearDialog(string versionDir, List<JobWearSetting> existingJobs, bool configured)
        {
            this.versionDir = versionDir ?? "";
            this.jobs = AutoWear.NormalizeJobs(existingJobs);
            this.Text = "自动换装列表";
            this.ClientSize = new Size(1000, 780);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.ShowInTaskbar = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.BackColor = UiTheme.Background;
            this.ForeColor = UiTheme.Text;
            this.Font = UiTheme.BodyFont;
            this.AutoScaleMode = AutoScaleMode.Dpi;
            try
            {
                Icon ico = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (ico != null) this.Icon = ico;
            }
            catch { }
            UiTheme.ApplyDarkTitleBar(this);

            card = new GoldCard();
            card.Text = "自动换装 · 佩戴列表";
            card.SetBounds(12, 12, 976, 756);
            this.Controls.Add(card);

            BuildUi();
            LoadInitial(configured);
            RebuildSelectedSets();
            UpdateJobButtons();
            UpdateSlotButtons();
            RefreshList();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!errorShown && dbError.Length > 0)
            {
                errorShown = true;
                MessageBox.Show(this,
                    "无法自动读取当前版本的 HeroDB：\n\n" + dbError +
                    "\n\n可以先保存已读取/手动添加的名单；如果想自动读取，请返回主界面选择包含 HeroDB.MDB 的版本，再打开这里。",
                    "自动换装列表", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BuildUi()
        {
            lblStats = MakeLabel(card, "", 400, 34, 560, 24);
            lblStats.TextAlign = ContentAlignment.MiddleRight;
            lblStats.ForeColor = UiTheme.Muted;

            MakeLabel(card, "职业", 18, 34, 42, 22);
            string[] jobsNames = AppSettings.JobNames;
            for (int j = 0; j < 3; j++)
            {
                int ji = j;
                UiButton b = MakeButton(card, jobsNames[j], 62 + j * 104, 28, 96, 30, null);
                b.Kind = UiButtonKind.Category;
                b.CornerRadius = 8;
                b.Font = UiTheme.BodyFont;
                b.Click += delegate(object s, EventArgs e) { SelectJob(ji); };
                jobButtons[j] = b;
            }

            FlowLayoutPanel slotFlow = new FlowLayoutPanel();
            slotFlow.SetBounds(14, 64, 948, 64);
            slotFlow.FlowDirection = FlowDirection.LeftToRight;
            slotFlow.WrapContents = true;
            slotFlow.BackColor = UiTheme.Surface;
            card.Controls.Add(slotFlow);
            UiButton all = MakeButton(slotFlow, "全部", 0, 0, 86, 25, null);
            all.Margin = new Padding(2);
            all.Kind = UiButtonKind.Category;
            all.CornerRadius = 7;
            all.Click += delegate(object s, EventArgs e) { SelectSlot(null); };
            slotButtons.Add(all);
            for (int s = 0; s < AutoWear.SlotNames.Length; s++)
            {
                string slot = AutoWear.SlotNames[s];
                UiButton b = MakeButton(slotFlow, slot, 0, 0, 86, 25, null);
                b.Margin = new Padding(2);
                b.Kind = UiButtonKind.Category;
                b.CornerRadius = 7;
                b.Click += delegate(object sender, EventArgs e) { SelectSlot(slot); };
                slotButtons.Add(b);
            }

            MakeLabel(card, "搜索:", 18, 140, 42, 20);
            txtSearch = new TextBox();
            txtSearch.SetBounds(62, 137, 220, 23);
            card.Controls.Add(txtSearch);
            UiTheme.FrameInput(card, txtSearch);
            txtSearch.TextChanged += delegate(object s, EventArgs e) { RefreshList(); };
            Label searchHint = MakeLabel(card, "输入名称实时筛选", 292, 140, 150, 20);
            searchHint.ForeColor = UiTheme.Muted;
            searchHint.Font = UiTheme.SmallFont;

            MakeLabel(card, "手动添加:", 18, 172, 62, 20);
            txtManual = new TextBox();
            txtManual.SetBounds(84, 169, 200, 23);
            card.Controls.Add(txtManual);
            UiTheme.FrameInput(card, txtManual);
            MakeButton(card, "添加到当前职业", 294, 167, 146, 28, OnManualAdd);
            Label manualHint = MakeLabel(card, "先选具体部位；数据库里没有的名字也可以手动加", 452, 172, 490, 20);
            manualHint.ForeColor = UiTheme.Muted;
            manualHint.Font = UiTheme.SmallFont;

            list = new DarkListView();
            list.SetBounds(16, 202, 944, 408);
            list.CheckBoxes = true;
            list.MultiSelect = false;
            list.Columns.Add("允许 / 装备名称", 470);
            list.Columns.Add("部位", 150);
            list.Columns.Add("来源", 300);
            list.FitLastColumn = true;
            list.ItemCheck += OnItemCheck;
            card.Controls.Add(list);

            MakeButton(card, "从 HeroDB 读取", 16, 616, 150, 30, OnRefreshFromDb);
            MakeButton(card, "全选当前显示", 174, 616, 112, 30, delegate(object s, EventArgs e) { SetAllVisible(true); });
            MakeButton(card, "全不选当前显示", 294, 616, 122, 30, delegate(object s, EventArgs e) { SetAllVisible(false); });
            MakeButton(card, "删除手动项", 424, 616, 100, 30, OnDeleteManual);

            cancelButton = MakeButton(card, "取消", 870, 616, 86, 30, null);
            cancelButton.Click += delegate(object s, EventArgs e) { this.DialogResult = DialogResult.Cancel; this.Close(); };
            cancelButton.Kind = UiButtonKind.Secondary;
            cancelButton.CornerRadius = 8;
            this.CancelButton = cancelButton;

            okButton = MakeButton(card, "确定", 768, 616, 90, 30, OnOk);
            okButton.Kind = UiButtonKind.Primary;
            okButton.Font = UiTheme.BodyBoldFont;
            okButton.CornerRadius = 8;

            string[] notes = new string[] {
                "· 自动读取按 HeroDB 的 StdMode 分部位，并按 Need/DC/MC/SC 推断职业生成默认勾选；未能推断的装备三职业都勾选，请重点检查。男/女衣服三职业都保留，性别由脚本处理。",
                "· “从 HeroDB 读取”会把三个职业重置为按推断勾选，并清空手动添加项；普通切换职业、修改勾选不会自动重置。",
                "· 点“确定”后还需要回主界面点“保存并写入版本”，佩戴名单才会写入 QuestDiary\\假人控制台\\假人穿戴。"
            };
            for (int i = 0; i < notes.Length; i++)
            {
                Label note = MakeLabel(card, notes[i], 18, 656 + i * 20, 930, 20);
                note.ForeColor = UiTheme.Muted;
                note.Font = UiTheme.SmallFont;
            }
        }

        private UiButton MakeButton(Control parent, string text, int x, int y, int w, int h, EventHandler click)
        {
            UiButton b = new UiButton();
            b.Text = text;
            b.SetBounds(x, y, w, h);
            b.Kind = UiButtonKind.Secondary;
            b.CornerRadius = 8;
            b.Font = UiTheme.BodyFont;
            if (click != null) b.Click += click;
            parent.Controls.Add(b);
            return b;
        }

        private Label MakeLabel(Control parent, string text, int x, int y, int w, int h)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = false;
            l.SetBounds(x, y, w, h);
            l.TextAlign = ContentAlignment.MiddleLeft;
            l.ForeColor = UiTheme.Text;
            l.BackColor = Color.Transparent;
            parent.Controls.Add(l);
            return l;
        }

        private void LoadInitial(bool configured)
        {
            List<WearItemSetting> read;
            string err;
            int unknown;
            if (AutoWear.TryReadDatabase(versionDir, out read, out err, out unknown))
            {
                unknownCount = unknown;
                dbItems.Clear();
                dbItems.AddRange(read);
                dbNames.Clear();
                foreach (WearItemSetting item in dbItems) dbNames.Add(item.Name);
                dbError = "";
                if (!configured) jobs = AutoWear.CreateDefault(dbItems);
            }
            else
            {
                dbError = err ?? "HeroDB.MDB 读取失败。";
            }
            BuildCandidates();
        }

        private void BuildCandidates()
        {
            candidates.Clear();
            candidateByName.Clear();
            foreach (WearItemSetting item in dbItems)
            {
                if (item == null || string.IsNullOrEmpty(item.Name)) continue;
                if (candidateByName.ContainsKey(item.Name)) continue;
                candidates.Add(item);
                candidateByName[item.Name] = item;
            }
            foreach (JobWearSetting job in jobs)
            {
                if (job == null || job.Items == null) continue;
                foreach (WearItemSetting item in job.Items)
                {
                    if (item == null || string.IsNullOrEmpty(item.Name)) continue;
                    WearItemSetting existing;
                    if (candidateByName.TryGetValue(item.Name, out existing))
                    {
                        item.Slot = existing.Slot;
                        continue;
                    }
                    string slot = NormalizeSlot(item.Slot);
                    if (slot == null) continue;
                    WearItemSetting c = new WearItemSetting();
                    c.Name = item.Name;
                    c.Slot = slot;
                    candidates.Add(c);
                    candidateByName[c.Name] = c;
                }
            }
            // 按部位排序，手工项留在同部位的后面。
            candidates.Sort(delegate(WearItemSetting a, WearItemSetting b)
            {
                int sa = AutoWear.SlotOrder(a.Slot);
                int sb = AutoWear.SlotOrder(b.Slot);
                if (sa != sb) return sa.CompareTo(sb);
                return 0;
            });
        }

        private string NormalizeSlot(string slot)
        {
            if (string.IsNullOrEmpty(slot)) return null;
            for (int i = 0; i < AutoWear.SlotNames.Length; i++)
                if (string.Equals(slot.Trim(), AutoWear.SlotNames[i], StringComparison.OrdinalIgnoreCase)) return AutoWear.SlotNames[i];
            return null;
        }

        private void RebuildSelectedSets()
        {
            selectedSets.Clear();
            for (int j = 0; j < jobs.Count; j++) selectedSets.Add(AutoWear.NameSet(jobs[j]));
        }

        private void SelectJob(int job)
        {
            if (job < 0 || job >= jobs.Count) return;
            currentJob = job;
            UpdateJobButtons();
            RefreshList();
        }

        private void SelectSlot(string slot)
        {
            currentSlot = slot;
            UpdateSlotButtons();
            RefreshList();
        }

        private void UpdateJobButtons()
        {
            for (int j = 0; j < jobButtons.Length; j++)
            {
                if (jobButtons[j] == null) continue;
                bool active = j == currentJob;
                jobButtons[j].Active = active;
                jobButtons[j].Font = active ? UiTheme.BodyBoldFont : UiTheme.BodyFont;
            }
        }

        private void UpdateSlotButtons()
        {
            for (int i = 0; i < slotButtons.Count; i++)
            {
                bool active = (i == 0 && currentSlot == null) ||
                              (i > 0 && string.Equals(slotButtons[i].Text, currentSlot, StringComparison.OrdinalIgnoreCase));
                slotButtons[i].Active = active;
                slotButtons[i].Font = active ? UiTheme.CategoryActiveFont : UiTheme.CategoryFont;
            }
        }

        private void RefreshList()
        {
            if (list == null || selectedSets.Count <= currentJob) return;
            string q = txtSearch.Text.Trim();
            loading = true;
            list.BeginUpdate();
            try
            {
                list.Items.Clear();
                foreach (WearItemSetting item in candidates)
                {
                    if (item == null) continue;
                    if (currentSlot != null && !string.Equals(item.Slot, currentSlot, StringComparison.OrdinalIgnoreCase)) continue;
                    if (q.Length > 0 && item.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    ListViewItem li = new ListViewItem(item.Name);
                    li.SubItems.Add(item.Slot);
                    string source = dbNames.Contains(item.Name)
                        ? (item.GuessJob >= 0 ? "HeroDB · 推断" + AppSettings.JobNames[item.GuessJob] : "HeroDB · 未能推断")
                        : (dbError.Length > 0 ? "已保存" : "手动");
                    li.SubItems.Add(source);
                    li.Tag = item;
                    li.Checked = selectedSets[currentJob].Contains(item.Name);
                    list.Items.Add(li);
                }
            }
            finally
            {
                list.EndUpdate();
                loading = false;
            }
            UpdateStats();
        }

        private void UpdateStats()
        {
            if (lblStats == null) return;
            string job = currentJob >= 0 && currentJob < jobs.Count ? jobs[currentJob].Job : "";
            string text = job + "：已选 " + (selectedSets.Count > currentJob ? selectedSets[currentJob].Count : 0) +
                " 件 · 显示 " + (list != null ? list.Items.Count : 0) + " 件";
            if (dbError.Length > 0) text += " · HeroDB 未读取";
            else text += " · HeroDB " + dbItems.Count + " 件" +
                (unknownCount > 0 ? " · " + unknownCount + " 件未能推断职业" : "");
            lblStats.Text = text;
            lblStats.ForeColor = dbError.Length > 0 ? UiTheme.DangerText : UiTheme.Muted;
        }

        private void OnItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (loading || e.Index < 0 || e.Index >= list.Items.Count) return;
            WearItemSetting item = list.Items[e.Index].Tag as WearItemSetting;
            if (item == null || currentJob < 0 || currentJob >= jobs.Count) return;
            bool check = e.NewValue == CheckState.Checked;
            if (check)
            {
                AutoWear.AddToJob(jobs[currentJob], item);
                selectedSets[currentJob].Add(item.Name);
            }
            else
            {
                AutoWear.RemoveFromJob(jobs[currentJob], item.Name);
                selectedSets[currentJob].Remove(item.Name);
            }
            UpdateStats();
        }

        private void SetAllVisible(bool check)
        {
            if (list.Items.Count == 0) return;
            loading = true;
            list.BeginUpdate();
            try
            {
                foreach (ListViewItem li in list.Items)
                {
                    WearItemSetting item = li.Tag as WearItemSetting;
                    if (item == null) continue;
                    li.Checked = check;
                    if (check)
                    {
                        AutoWear.AddToJob(jobs[currentJob], item);
                        selectedSets[currentJob].Add(item.Name);
                    }
                    else
                    {
                        AutoWear.RemoveFromJob(jobs[currentJob], item.Name);
                        selectedSets[currentJob].Remove(item.Name);
                    }
                }
            }
            finally
            {
                list.EndUpdate();
                loading = false;
            }
            UpdateStats();
        }

        private void OnManualAdd(object sender, EventArgs e)
        {
            string name = txtManual.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show(this, "先输入要添加的装备名称。", "自动换装列表");
                return;
            }
            WearItemSetting item;
            bool existed = candidateByName.TryGetValue(name, out item);
            if (!existed)
            {
                if (currentSlot == null)
                {
                    MessageBox.Show(this,
                        "手动添加数据库里没有的名字前，请先点选一个具体部位（例如武器、戒指、头盔）。",
                        "自动换装列表");
                    return;
                }
                item = new WearItemSetting();
                item.Name = name;
                item.Slot = currentSlot;
                candidates.Add(item);
                candidateByName[name] = item;
            }
            bool already = selectedSets[currentJob].Contains(item.Name);
            AutoWear.AddToJob(jobs[currentJob], item);
            selectedSets[currentJob].Add(item.Name);
            txtManual.Text = "";
            currentSlot = item.Slot;
            UpdateSlotButtons();
            if (txtSearch.Text.Length > 0) txtSearch.Text = "";
            else RefreshList();
            if (already)
                MessageBox.Show(this, "“" + item.Name + "”已经在当前职业的列表里。", "自动换装列表");
        }

        private void OnDeleteManual(object sender, EventArgs e)
        {
            if (list.SelectedItems.Count == 0)
            {
                MessageBox.Show(this, "先在列表里点选一个手动添加的装备，再点“删除手动项”。", "自动换装列表");
                return;
            }
            WearItemSetting item = list.SelectedItems[0].Tag as WearItemSetting;
            if (item == null) return;
            if (dbNames.Contains(item.Name))
            {
                MessageBox.Show(this, "这是 HeroDB 里的装备，不能删除；如果不想让某个职业使用，取消它的勾选即可。", "自动换装列表");
                return;
            }
            if (MessageBox.Show(this, "将从三个职业中删除手动项“" + item.Name + "”，是否继续？", "删除手动项",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            for (int j = 0; j < jobs.Count; j++)
            {
                AutoWear.RemoveFromJob(jobs[j], item.Name);
                if (j < selectedSets.Count) selectedSets[j].Remove(item.Name);
            }
            candidates.Remove(item);
            candidateByName.Remove(item.Name);
            RefreshList();
        }

        private void OnRefreshFromDb(object sender, EventArgs e)
        {
            List<WearItemSetting> read;
            string err;
            int unknown;
            if (!AutoWear.TryReadDatabase(versionDir, out read, out err, out unknown))
            {
                MessageBox.Show(this, "读取 HeroDB 失败：\n\n" + (err ?? "未知错误"), "自动换装列表",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string confirm = "从 HeroDB 读取到 " + read.Count + " 件可按部位识别的装备" +
                (unknown > 0 ? "，其中 " + unknown + " 件未能推断职业" : "") + "。\n\n" +
                "将把战士、法师、道士的勾选重置为按数据库字段推断的结果（未能推断的三职业都勾选），手动添加的项目会被清空。\n\n是否继续？";
            if (MessageBox.Show(this, confirm, "从 HeroDB 读取", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            unknownCount = unknown;
            dbItems.Clear();
            dbItems.AddRange(read);
            dbNames.Clear();
            foreach (WearItemSetting item in dbItems) dbNames.Add(item.Name);
            dbError = "";
            jobs = AutoWear.CreateDefault(dbItems);
            RebuildSelectedSets();
            BuildCandidates();
            currentJob = 0;
            currentSlot = null;
            txtSearch.Text = "";
            UpdateJobButtons();
            UpdateSlotButtons();
            RefreshList();
        }

        private void OnOk(object sender, EventArgs e)
        {
            jobs = AutoWear.NormalizeJobs(jobs);
            ResultJobs = AutoWear.CloneJobs(jobs);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
