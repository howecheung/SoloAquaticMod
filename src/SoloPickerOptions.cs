using System;
using System.Collections.Generic;
using System.IO;
using PeterHan.PLib;
using PeterHan.PLib.Options;
using PeterHan.PLib.UI;
using UnityEngine;

namespace SoloAquaticMod
{
    internal static class SoloIcons
    {
        private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        public static Sprite Get(string icon)
        {
            if (string.IsNullOrEmpty(icon)) return null;
            Sprite sprite;
            if (cache.TryGetValue(icon, out sprite)) return sprite;
            sprite = null;
            try
            {
                string modPath = SoloAquaticModEntry.ModPath;
                if (!string.IsNullOrEmpty(modPath))
                {
                    string path = Path.Combine(modPath, "thumbnails", icon + ".png");
                    if (File.Exists(path))
                    {
                        sprite = PUIUtils.LoadSpriteFile(path);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[SoloAquaticMod] Could not load thumbnail " + icon + ": " + e.Message);
            }
            cache[icon] = sprite;
            return sprite;
        }
    }

    /// <summary>
    /// An option entry that displays a button. Clicking the button opens a candidate
    /// picker with thumbnails. Count-capable pickers add -/+/count controls to each row.
    /// </summary>
    public abstract class SoloPickerEntryBase : OptionsEntry
    {
        private readonly SoloCandidate[] candidates;
        private readonly string pickerTitle;
        private readonly bool singleSelect;
        private readonly bool countMode;
        private readonly int maxCount;
        private Dictionary<string, int> counts;
        private GameObject realizedButton;

        protected SoloPickerEntryBase(
            string field,
            string title,
            string tooltip,
            string category,
            string pickerTitle,
            SoloCandidate[] candidates,
            bool singleSelect = false,
            bool countMode = false,
            int maxCount = 1)
            : base(field, new PeterHan.PLib.Options.OptionAttribute(title, tooltip, category))
        {
            this.candidates = candidates ?? new SoloCandidate[0];
            this.pickerTitle = pickerTitle;
            this.singleSelect = singleSelect;
            this.countMode = countMode;
            this.maxCount = Math.Max(1, maxCount);
            counts = new Dictionary<string, int>();
        }

        public override object Value
        {
            get
            {
                if (countMode)
                {
                    return new Dictionary<string, int>(counts);
                }
                List<string> selected = new List<string>();
                foreach (SoloCandidate candidate in candidates)
                {
                    if (counts.ContainsKey(candidate.Id)) selected.Add(candidate.Id);
                }
                return selected;
            }
            set
            {
                counts = new Dictionary<string, int>();
                IDictionary<string, int> dictionary = value as IDictionary<string, int>;
                if (dictionary != null)
                {
                    foreach (KeyValuePair<string, int> pair in dictionary)
                    {
                        AddCount(pair.Key, pair.Value);
                    }
                }
                else
                {
                    IEnumerable<string> values = value as IEnumerable<string>;
                    if (values != null)
                    {
                        foreach (string item in values)
                        {
                            AddCount(item, 1);
                            if (singleSelect && counts.Count > 0) break;
                        }
                    }
                }
                RefreshButtonText();
            }
        }

        private void AddCount(string id, int count)
        {
            if (string.IsNullOrEmpty(id)) return;
            if (SoloCandidates.Find(candidates, id) == null) return;
            int value = Math.Max(0, Math.Min(maxCount, count));
            if (value <= 0)
            {
                counts.Remove(id);
                return;
            }
            if (singleSelect) counts.Clear();
            counts[id] = value;
        }

        public override GameObject GetUIComponent()
        {
            PButton button = new PButton(Field + "_picker");
            button.Text = GetButtonText();
            button.ToolTip = Tooltip;
            button.OnClick = OnPickerButtonClicked;
            button.AddOnRealize(delegate(GameObject realized)
            {
                realizedButton = realized;
                RefreshButtonText();
            });
            return button.SetKleiBlueStyle().Build();
        }

        private string GetButtonText()
        {
            if (singleSelect)
            {
                foreach (SoloCandidate candidate in candidates)
                {
                    if (counts.ContainsKey(candidate.Id)) return candidate.Name;
                }
                return pickerTitle;
            }
            int kindCount = 0;
            foreach (SoloCandidate candidate in candidates)
            {
                if (counts.ContainsKey(candidate.Id)) kindCount++;
            }
            return kindCount > 0 ? kindCount.ToString() : "0";
        }

        private void RefreshButtonText()
        {
            if (realizedButton != null)
            {
                LocText text = realizedButton.GetComponentInChildren<LocText>();
                if (text != null) text.text = GetButtonText();
            }
        }

        private void OnPickerButtonClicked(GameObject _)
        {
            SoloCandidatePickerDialog dialog = new SoloCandidatePickerDialog(
                candidates, counts, pickerTitle, singleSelect, countMode, maxCount,
                delegate(Dictionary<string, int> result)
                {
                    counts = result;
                    RefreshButtonText();
                });
            dialog.Show();
        }
    }

    public sealed class FeaturePickerEntry : SoloPickerEntryBase
    {
        public FeaturePickerEntry(string field)
            : base(field, "泉 / 火山", "选择泉、火山或特殊设施，并用 −/＋ 设置生成份数；默认不额外添加，保留星球原生随机规则。",
                "泉、火山与地形", "选择泉/火山", SoloCandidates.Features, false, true, 20)
        {
        }
    }

    public sealed class StartPlanetPickerEntry : SoloPickerEntryBase
    {
        public StartPlanetPickerEntry(string field)
            : base(field, "星球类型", "选择新开局初始星球的类型；不同星球的原始生态和地图大小不同，只对新开存档生效。",
                "初始星球", "选择星球", SoloCandidates.StartPlanets, true, false, 1)
        {
        }
    }

    public sealed class BiomePickerEntry : SoloPickerEntryBase
    {
        public BiomePickerEntry(string field)
            : base(field, "地形生态", "额外混入生态地形；地图越大越容易全部出现，小地图可能跳过部分。",
                "泉、火山与地形", "选择生态", SoloCandidates.Biomes)
        {
        }
    }

    public sealed class PlantPickerEntry : SoloPickerEntryBase
    {
        public PlantPickerEntry(string field)
            : base(field, "植物", "选择野生植物，并用 −/＋ 设置密度倍率；最终密度 = 基础密度 × 倍率 × 总密度%。不是精确株数。",
                "植物与动物", "选择植物", SoloCandidates.Plants, false, true, 10)
        {
        }
    }

    public sealed class CritterPickerEntry : SoloPickerEntryBase
    {
        public CritterPickerEntry(string field)
            : base(field, "动物", "选择野生动物，并用 −/＋ 设置密度倍率；最终密度 = 基础密度 × 倍率 × 总密度%。不是精确只数。",
                "植物与动物", "选择动物", SoloCandidates.Critters, false, true, 10)
        {
        }
    }

    internal sealed class SoloCandidatePickerDialog
    {
        private readonly SoloCandidate[] candidates;
        private readonly Dictionary<string, int> counts = new Dictionary<string, int>();
        private readonly string title;
        private readonly bool singleSelect;
        private readonly bool countMode;
        private readonly int maxCount;
        private readonly Action<Dictionary<string, int>> onConfirm;
        private readonly Dictionary<string, GameObject> buttons = new Dictionary<string, GameObject>();
        private readonly Dictionary<string, GameObject> countLabels = new Dictionary<string, GameObject>();
        private PDialog dialog;

        public SoloCandidatePickerDialog(
            SoloCandidate[] candidates,
            Dictionary<string, int> current,
            string title,
            bool singleSelect,
            bool countMode,
            int maxCount,
            Action<Dictionary<string, int>> onConfirm)
        {
            this.candidates = candidates ?? new SoloCandidate[0];
            this.title = title ?? "选择候选";
            this.singleSelect = singleSelect;
            this.countMode = countMode;
            this.maxCount = Math.Max(1, maxCount);
            this.onConfirm = onConfirm;
            if (current != null)
            {
                foreach (SoloCandidate candidate in this.candidates)
                {
                    int value;
                    if (!current.TryGetValue(candidate.Id, out value)) continue;
                    value = Math.Max(0, Math.Min(GetMaxCount(candidate), value));
                    if (value > 0) counts[candidate.Id] = value;
                    if (singleSelect && counts.Count > 0) break;
                }
            }
        }

        public void Show()
        {
            if (dialog != null) return;
            int columns = candidates.Length > 27 ? 4 : (candidates.Length > 12 ? 3 : 2);
            if (columns < 1) columns = 1;
            int rows = (candidates.Length + columns - 1) / columns;
            if (rows < 1) rows = 1;
            float width = countMode
                ? (columns > 3 ? 1240f : (columns > 2 ? 1000f : 760f))
                : (columns > 3 ? 1180f : (columns > 2 ? 920f : 760f));
            float height = Mathf.Clamp(150f + rows * 56f, 340f, 780f);
            dialog = new PDialog("SoloCandidatePicker")
            {
                Title = title,
                Size = new Vector2(width, height),
                MaxSize = new Vector2(width + 120f, 820f),
                SortKey = 200f,
                DialogClosed = OnDialogClosed
            };

            PPanel toolbar = new PPanel("PickerToolbar")
            {
                Direction = PanelDirection.Horizontal,
                Spacing = 8,
                Alignment = TextAnchor.MiddleLeft,
                FlexSize = Vector2.right
            };
            if (!singleSelect)
            {
                toolbar.AddChild(new PButton("select_all")
                {
                    Text = "全选",
                    ToolTip = countMode ? "每种至少生成 1 份" : "选中当前列表里的全部候选",
                    OnClick = delegate(GameObject _) { SetAll(true); }
                }.SetKleiBlueStyle());
                toolbar.AddChild(new PButton("clear_all")
                {
                    Text = "全不选",
                    ToolTip = "取消当前列表里的全部候选",
                    OnClick = delegate(GameObject _) { SetAll(false); }
                }.SetKleiBlueStyle());
                if (countMode)
                {
                    toolbar.AddChild(new PLabel("count_hint")
                    {
                        Text = "−/＋ 调整数量，0 为不生成",
                        TextAlignment = TextAnchor.MiddleLeft,
                        Margin = new RectOffset(8, 0, 0, 0)
                    });
                }
                dialog.Body.AddChild(toolbar);
            }

            PGridPanel grid = new PGridPanel("CandidateGrid")
            {
                FlexSize = Vector2.one
            };
            for (int c = 0; c < columns; c++)
            {
                grid.AddColumn(new GridColumnSpec(0f, 1f));
                if (countMode)
                {
                    grid.AddColumn(new GridColumnSpec(38f, 0f));
                    grid.AddColumn(new GridColumnSpec(42f, 0f));
                    grid.AddColumn(new GridColumnSpec(38f, 0f));
                }
            }
            for (int r = 0; r < rows; r++)
            {
                grid.AddRow(new GridRowSpec());
            }

            for (int i = 0; i < candidates.Length; i++)
            {
                SoloCandidate candidate = candidates[i];
                int row = i / columns;
                int group = i % columns;
                if (!countMode)
                {
                    AddSimpleButton(grid, candidate, row, group);
                }
                else
                {
                    AddCountRow(grid, candidate, row, group * 4);
                }
            }
            dialog.Body.AddChild(grid);

            dialog.AddButton("ok", "好的", "保存选择");
            dialog.AddButton("cancel", "取消", "放弃修改");
            dialog.Show();
        }

        private void AddSimpleButton(PGridPanel grid, SoloCandidate candidate, int row, int column)
        {
            string id = candidate.Id;
            PButton button = new PButton("cand_" + Sanitize(id))
            {
                Text = GetButtonLabel(candidate),
                ToolTip = candidate.Tooltip,
                Sprite = SoloIcons.Get(candidate.Icon),
                SpriteSize = new Vector2(40f, 40f),
                SpriteTint = Color.white,
                TextAlignment = TextAnchor.MiddleLeft,
                Margin = new RectOffset(5, 5, 3, 3),
                OnClick = delegate(GameObject _) { Toggle(id); }
            }.SetKleiBlueStyle();
            button.AddOnRealize(delegate(GameObject realized)
            {
                buttons[id] = realized;
                SetButtonLabel(realized, GetButtonLabel(candidate));
            });
            grid.AddChild(button, new GridComponentSpec(row, column)
            {
                Alignment = TextAnchor.MiddleLeft,
                Margin = new RectOffset(2, 2, 2, 2)
            });
        }

        private void AddCountRow(PGridPanel grid, SoloCandidate candidate, int row, int column)
        {
            string id = candidate.Id;

            PButton button = new PButton("cand_" + Sanitize(id))
            {
                Text = GetButtonLabel(candidate),
                ToolTip = candidate.Tooltip,
                Sprite = SoloIcons.Get(candidate.Icon),
                SpriteSize = new Vector2(40f, 40f),
                SpriteTint = Color.white,
                TextAlignment = TextAnchor.MiddleLeft,
                Margin = new RectOffset(5, 5, 3, 3),
                OnClick = delegate(GameObject _) { Toggle(id); }
            }.SetKleiBlueStyle();
            button.AddOnRealize(delegate(GameObject realized)
            {
                buttons[id] = realized;
                SetButtonLabel(realized, GetButtonLabel(candidate));
            });
            grid.AddChild(button, new GridComponentSpec(row, column)
            {
                Alignment = TextAnchor.MiddleLeft,
                Margin = new RectOffset(2, 2, 2, 2)
            });

            PButton minus = new PButton("minus_" + Sanitize(id))
            {
                Text = "-",
                ToolTip = "减少数量",
                Margin = new RectOffset(1, 1, 1, 1),
                OnClick = delegate(GameObject _) { Adjust(id, -1); }
            }.SetKleiBlueStyle();
            grid.AddChild(minus, new GridComponentSpec(row, column + 1)
            {
                Alignment = TextAnchor.MiddleCenter,
                Margin = new RectOffset(1, 1, 2, 2)
            });

            PLabel countLabel = new PLabel("count_" + Sanitize(id))
            {
                Text = "×0",
                TextAlignment = TextAnchor.MiddleCenter,
                Margin = new RectOffset(0, 0, 0, 0)
            };
            countLabel.AddOnRealize(delegate(GameObject realized)
            {
                countLabels[id] = realized;
                SetCountLabel(id);
            });
            grid.AddChild(countLabel, new GridComponentSpec(row, column + 2)
            {
                Alignment = TextAnchor.MiddleCenter,
                Margin = new RectOffset(0, 0, 2, 2)
            });

            PButton plus = new PButton("plus_" + Sanitize(id))
            {
                Text = "+",
                ToolTip = "增加数量",
                Margin = new RectOffset(1, 1, 1, 1),
                OnClick = delegate(GameObject _) { Adjust(id, 1); }
            }.SetKleiBlueStyle();
            grid.AddChild(plus, new GridComponentSpec(row, column + 3)
            {
                Alignment = TextAnchor.MiddleCenter,
                Margin = new RectOffset(1, 1, 2, 2)
            });
        }

        private string GetButtonLabel(SoloCandidate candidate)
        {
            return (counts.ContainsKey(candidate.Id) ? "✓ " : "   ") + candidate.Name;
        }

        private void SetButtonLabel(GameObject realized, string label)
        {
            if (realized == null) return;
            LocText text = realized.GetComponentInChildren<LocText>();
            if (text != null)
            {
                text.text = label;
                bool chosen = label.StartsWith("✓");
                text.color = chosen ? new Color(0.65f, 1f, 0.7f) : Color.white;
            }
        }

        private void SetCountLabel(string id)
        {
            GameObject realized;
            if (!countLabels.TryGetValue(id, out realized) || realized == null) return;
            int count;
            if (!counts.TryGetValue(id, out count)) count = 0;
            LocText text = realized.GetComponentInChildren<LocText>();
            if (text != null)
            {
                text.text = "×" + count;
                text.color = count > 0
                    ? new Color(0.65f, 1f, 0.7f)
                    : new Color(0.65f, 0.65f, 0.65f);
            }
        }

        private void RefreshCell(string id)
        {
            GameObject realized;
            if (buttons.TryGetValue(id, out realized))
            {
                SoloCandidate candidate = SoloCandidates.Find(candidates, id);
                if (candidate != null) SetButtonLabel(realized, GetButtonLabel(candidate));
            }
            SetCountLabel(id);
        }

        private void Toggle(string id)
        {
            if (singleSelect)
            {
                counts.Clear();
                counts[id] = 1;
                RefreshAll();
                return;
            }
            if (counts.ContainsKey(id)) counts.Remove(id);
            else counts[id] = 1;
            RefreshCell(id);
        }

        private void Adjust(string id, int delta)
        {
            SoloCandidate candidate = SoloCandidates.Find(candidates, id);
            if (candidate == null) return;
            int current;
            if (!counts.TryGetValue(id, out current)) current = 0;
            int next = Math.Max(0, Math.Min(GetMaxCount(candidate), current + delta));
            if (next <= 0) counts.Remove(id);
            else counts[id] = next;
            RefreshCell(id);
        }

        private int GetMaxCount(SoloCandidate candidate)
        {
            return Math.Min(maxCount, candidate.MaxCount);
        }

        private void RefreshAll()
        {
            foreach (SoloCandidate candidate in candidates)
            {
                RefreshCell(candidate.Id);
            }
        }

        private void SetAll(bool on)
        {
            foreach (SoloCandidate candidate in candidates)
            {
                if (on) counts[candidate.Id] = 1;
                else counts.Remove(candidate.Id);
                RefreshCell(candidate.Id);
            }
        }

        private void OnDialogClosed(string key)
        {
            if (key == "ok")
            {
                Dictionary<string, int> result = new Dictionary<string, int>();
                foreach (SoloCandidate candidate in candidates)
                {
                    int count;
                    if (counts.TryGetValue(candidate.Id, out count) && count > 0)
                    {
                        result[candidate.Id] = count;
                    }
                }
                if (onConfirm != null) onConfirm(result);
            }
            dialog = null;
        }

        private static string Sanitize(string id)
        {
            char[] chars = id.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (!char.IsLetterOrDigit(chars[i])) chars[i] = '_';
            }
            return new string(chars);
        }
    }
}
