using System;
using System.Collections.Generic;
using System.Globalization;
using DeadlineZero.Core;
using DeadlineZero.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeadlineZero.UI
{
    /// <summary>One line shown in the run-end toast stack (milestones, daily contract, etc.).</summary>
    public sealed class RunEndToast
    {
        public string Text;
        public Color Color;

        public RunEndToast(string text, Color color)
        {
            Text = text;
            Color = color;
        }
    }

    /// <summary>
    /// Victory / defeat panel ported from godot/scripts/Hud.gd show_game_over + show_run_result,
    /// extended with milestone and daily-contract toasts from the RunGrantResult payload.
    /// </summary>
    public sealed class RunEndController : MonoBehaviour
    {
        public event Action ReplayRequested;
        public event Action HomeRequested;
        public event Action NextSectorRequested;

        private bool _built;
        private RectTransform _root;
        private RectTransform _panelRect;
        private RectTransform _toastRoot;
        private readonly List<GameObject> _toastObjects = new List<GameObject>();

        public bool IsVisible
        {
            get { return _root != null && _root.gameObject.activeSelf; }
        }

        public TextMeshProUGUI KickerText { get; private set; }
        public TextMeshProUGUI TitleText { get; private set; }
        public TextMeshProUGUI SummaryText { get; private set; }
        public TextMeshProUGUI NoteText { get; private set; }
        public TextMeshProUGUI UnlockText { get; private set; }
        public Button ReplayButton { get; private set; }
        public Button HomeButton { get; private set; }
        public Button NextSectorButton { get; private set; }
        public int ToastCount
        {
            get { return _toastObjects.Count; }
        }

        private void Awake()
        {
            Build();
        }

        private void OnDestroy()
        {
            if (_root != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(_root.gameObject);
                }
                else
                {
                    DestroyImmediate(_root.gameObject);
                }
                _root = null;
            }
        }

        public void Build()
        {
            if (_built)
            {
                return;
            }
            _built = true;

            Canvas canvas = HudStyle.EnsureCanvas(gameObject);
            _root = HudBuilder.Stretch("RunEndRoot", canvas.transform);

            HudBuilder.Scrim("GameOverScrim", _root, new Color(0.002f, 0.006f, 0.010f, 0.62f), true);

            Image panelBorder;
            Image panel = HudBuilder.Panel(
                "GameOverPanel",
                _root,
                new Color(0.024f, 0.038f, 0.050f, 0.985f),
                new Color(1.0f, 0.28f, 0.10f, 0.90f),
                2,
                12,
                out panelBorder,
                true);
            _panelRect = panel.rectTransform;
            HudBuilder.PlaceCenter(_panelRect, 620f, 430f);
            Shadow panelShadow = panel.gameObject.AddComponent<Shadow>();
            panelShadow.effectColor = new Color(0f, 0f, 0f, 0.68f);
            panelShadow.effectDistance = new Vector2(0f, -6f);
            panelShadow.useGraphicAlpha = true;

            Transform p = panel.transform;

            KickerText = HudBuilder.LabelAt(
                "GameOverKicker",
                p,
                DzLocale.T("QUARANTINE LINK // OFFLINE"),
                13,
                new Color(0.42f, 0.78f, 0.90f, 1f),
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(20f, -18f), new Vector2(580f, 18f));

            TitleText = HudBuilder.LabelAt(
                "GameOverTitle",
                p,
                DzLocale.T("SIGNAL LOST"),
                38,
                new Color(1.0f, 0.31f, 0.16f, 1f),
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(20f, -38f), new Vector2(580f, 46f),
                false,
                0.18f,
                new Color(0.10f, 0.015f, 0.008f, 0.95f));

            Image breakImage = HudBuilder.Image("GameOverBreak", p, new Color(1.0f, 0.22f, 0.075f, 0.92f), false);
            HudBuilder.PlaceTopLeft(breakImage.rectTransform, 100f, 88f, 420f, 3f);

            SummaryText = HudBuilder.LabelAt(
                "GameOverSummary",
                p,
                DzLocale.Format("LEVEL %d   •   KILLS %d   •   %02d:%02d", 1, 0, 0, 0),
                18,
                new Color(0.82f, 0.90f, 0.94f, 1f),
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(14f, -98f), new Vector2(592f, 26f));

            NoteText = HudBuilder.LabelAt(
                "GameOverNote",
                p,
                DzLocale.T("COMBAT LOG SEALED // REDEPLOY WHEN READY"),
                12,
                new Color(0.44f, 0.55f, 0.62f, 1f),
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(20f, -126f), new Vector2(580f, 20f),
                true);

            UnlockText = HudBuilder.LabelAt(
                "GameOverUnlock",
                p,
                string.Empty,
                15,
                new Color(0.46f, 0.92f, 1.0f, 1f),
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(20f, -148f), new Vector2(580f, 44f),
                true);
            UnlockText.gameObject.SetActive(false);

            TextMeshProUGUI replayLabel;
            HudButtonVisual replayVisual;
            ReplayButton = HudBuilder.Button(
                "RestartButton",
                p,
                DzLocale.T("REDEPLOY"),
                21,
                new Color(0.020f, 0.085f, 0.115f, 0.98f),
                new Color(0.10f, 0.72f, 0.92f, 0.90f),
                new Color(0.035f, 0.16f, 0.20f, 1.0f),
                new Color(0.28f, 0.92f, 1.0f, 1.0f),
                new Color(0.035f, 0.16f, 0.20f, 1.0f),
                new Color(0.28f, 0.92f, 1.0f, 1.0f),
                new Color(0.82f, 0.96f, 1.0f, 1f),
                new Color(0.92f, 1.0f, 1.0f, 1f),
                Color.white,
                2,
                6,
                out replayLabel,
                out replayVisual);
            HudBuilder.PlaceTopLeft(ReplayButton.GetComponent<RectTransform>(), 160f, 220f, 300f, 60f);
            ReplayButton.onClick.AddListener(OnReplayPressed);

            TextMeshProUGUI homeLabel;
            HudButtonVisual homeVisual;
            HomeButton = HudBuilder.Button(
                "CampButton",
                p,
                DzLocale.T("RETURN TO CAMP"),
                21,
                new Color(0.050f, 0.038f, 0.020f, 0.98f),
                new Color(1.0f, 0.64f, 0.20f, 0.86f),
                new Color(0.10f, 0.075f, 0.035f, 1.0f),
                new Color(1.0f, 0.82f, 0.38f, 1.0f),
                new Color(0.10f, 0.075f, 0.035f, 1.0f),
                new Color(1.0f, 0.82f, 0.38f, 1.0f),
                new Color(1.0f, 0.90f, 0.72f, 1f),
                new Color(1.0f, 0.96f, 0.84f, 1f),
                Color.white,
                2,
                6,
                out homeLabel,
                out homeVisual);
            HudBuilder.PlaceTopLeft(HomeButton.GetComponent<RectTransform>(), 160f, 288f, 300f, 56f);
            HomeButton.onClick.AddListener(OnHomePressed);

            TextMeshProUGUI nextLabel;
            HudButtonVisual nextVisual;
            NextSectorButton = HudBuilder.Button(
                "NextSectorButton",
                p,
                DzLocale.T("DEPLOY NEXT"),
                21,
                new Color(0.020f, 0.075f, 0.055f, 0.98f),
                new Color(0.26f, 0.95f, 0.68f, 0.92f),
                new Color(0.035f, 0.14f, 0.10f, 1.0f),
                new Color(0.46f, 1.0f, 0.78f, 1.0f),
                new Color(0.035f, 0.14f, 0.10f, 1.0f),
                new Color(0.46f, 1.0f, 0.78f, 1.0f),
                new Color(0.82f, 1.0f, 0.92f, 1f),
                new Color(0.92f, 1.0f, 0.96f, 1f),
                Color.white,
                2,
                6,
                out nextLabel,
                out nextVisual);
            HudBuilder.PlaceTopLeft(NextSectorButton.GetComponent<RectTransform>(), 160f, 352f, 300f, 56f);
            NextSectorButton.onClick.AddListener(OnNextSectorPressed);
            NextSectorButton.gameObject.SetActive(false);

            _toastRoot = HudBuilder.TopCenter("RunEndToasts", _root, 0f, 870f, 600f, 10f);
            _root.gameObject.SetActive(false);
        }

        private void OnReplayPressed()
        {
            ReplayRequested?.Invoke();
        }

        private void OnHomePressed()
        {
            HomeRequested?.Invoke();
        }

        private void OnNextSectorPressed()
        {
            NextSectorRequested?.Invoke();
        }

        // ------------------------------------------------------------------
        // Show / hide
        // ------------------------------------------------------------------

        public void ShowGameOver(int kills, int level, float elapsed)
        {
            ShowResult(false, kills, level, elapsed, 0, false, null, string.Empty, string.Empty, string.Empty, string.Empty, null);
        }

        public void ShowDefeat(int kills, int level, float elapsed)
        {
            ShowResult(false, kills, level, elapsed, 0, false, null, string.Empty, string.Empty, string.Empty, string.Empty, null);
        }

        /// <summary>
        /// Direct port of Hud.gd show_run_result. All string parameters match their Godot meanings;
        /// <paramref name="extraUnlockLine"/> is the pre-formatted extra line (threat tier /
        /// milestones) and <paramref name="toasts"/> adds extra stacked toast lines below the panel.
        /// </summary>
        public void ShowResult(
            bool won,
            int kills,
            int level,
            float elapsed,
            int scrap = 0,
            bool newBest = false,
            BestRunRecord bestRecord = null,
            string unlockTitle = "",
            string rank = "",
            string threatTitle = "",
            string extraUnlockLine = "",
            IList<RunEndToast> toasts = null,
            bool overtime = false)
        {
            Build();
            ClearToasts();

            int secondsTotal = (int)elapsed;
            int minutes = secondsTotal / 60;
            int seconds = secondsTotal % 60;

            KickerText.text = DzLocale.T("QUARANTINE LINK // OFFLINE");
            TitleText.text = DzLocale.T("SIGNAL LOST");
            TitleText.color = new Color(1.0f, 0.31f, 0.16f, 1f);
            NoteText.text = DzLocale.T("COMBAT LOG SEALED // REDEPLOY WHEN READY");
            NoteText.fontSize = 12;
            NoteText.color = new Color(0.44f, 0.55f, 0.62f, 1f);
            UnlockText.text = string.Empty;
            UnlockText.gameObject.SetActive(false);
            NextSectorButton.gameObject.SetActive(false);
            SummaryText.text = DzLocale.Format("LEVEL %d   •   KILLS %d   •   %02d:%02d", level, kills, minutes, seconds);

            if (won)
            {
                TitleText.text = DzLocale.T("SECTOR CLEARED");
                TitleText.color = new Color(0.32f, 0.95f, 0.72f, 1f);
                NoteText.text = DzLocale.T("BOSS NEUTRALIZED // SECTOR SECURED");
            }
            if (scrap > 0)
            {
                if (won)
                {
                    NoteText.text = DzLocale.FormatRaw("+%d SCRAP", scrap);
                }
                else
                {
                    NoteText.text = DzLocale.FormatRaw("+%d SCRAP // REDEPLOY WHEN READY", scrap);
                }
            }
            if (newBest && bestRecord != null)
            {
                NoteText.fontSize = 15;
                NoteText.color = new Color(1.0f, 0.86f, 0.42f, 1f);
                int recordSeconds = Mathf.Max(0, Mathf.RoundToInt(bestRecord.TimeSec));
                string qualifier = bestRecord.Won ? "CLEAR" : "RUN";
                string recordText = DzLocale.FormatRaw(
                    "NEW BEST  //  %s %02d:%02d  ·  %d KILLS",
                    qualifier,
                    recordSeconds / 60,
                    recordSeconds % 60,
                    bestRecord.Kills);
                if (scrap > 0)
                {
                    NoteText.text = recordText + "  ·  " + DzLocale.FormatRaw("+%d SCRAP", scrap);
                }
                else
                {
                    NoteText.text = recordText;
                }
            }
            if (!string.IsNullOrEmpty(unlockTitle))
            {
                if (unlockTitle.StartsWith("CAMPAIGN COMPLETE", StringComparison.Ordinal))
                {
                    UnlockText.text = unlockTitle;
                    UnlockText.color = new Color(0.46f, 1.0f, 0.78f, 1f);
                }
                else
                {
                    UnlockText.text = "NEXT SECTOR UNLOCKED  //  " + unlockTitle;
                    UnlockText.color = new Color(0.46f, 0.92f, 1.0f, 1f);
                }
                UnlockText.gameObject.SetActive(true);
            }
            if (won && !string.IsNullOrEmpty(rank))
            {
                SummaryText.text += "   •   RANK " + rank;
            }
            if (!string.IsNullOrEmpty(threatTitle) && threatTitle != "STANDARD")
            {
                SummaryText.text += "   •   THREAT " + threatTitle;
            }
            if (!string.IsNullOrEmpty(extraUnlockLine))
            {
                if (UnlockText.gameObject.activeSelf)
                {
                    UnlockText.text += "\n" + extraUnlockLine;
                }
                else
                {
                    UnlockText.text = extraUnlockLine;
                    UnlockText.color = new Color(1.0f, 0.72f, 0.28f, 1f);
                    UnlockText.gameObject.SetActive(true);
                }
            }
            NextSectorButton.gameObject.SetActive(
                won &&
                !string.IsNullOrEmpty(unlockTitle) &&
                !unlockTitle.StartsWith("CAMPAIGN COMPLETE", StringComparison.Ordinal));

            if (overtime)
            {
                TitleText.text = DzLocale.T("OVERTIME TERMINATED");
                TitleText.color = new Color(1.0f, 0.72f, 0.28f, 1f);
                NoteText.fontSize = 13;
                NoteText.color = new Color(0.82f, 0.90f, 0.94f, 1f);
                NoteText.text = DzLocale.T("COMBAT LOG SEALED // REDEPLOY WHEN READY");
                if (bestRecord != null)
                {
                    int bestSeconds = Mathf.Max(0, Mathf.RoundToInt(bestRecord.TimeSec));
                    NoteText.text = DzLocale.FormatRaw(
                        "BEST // %02d:%02d  ·  %d KILLS",
                        bestSeconds / 60,
                        bestSeconds % 60,
                        bestRecord.Kills);
                }
                NextSectorButton.gameObject.SetActive(false);
            }

            if (toasts != null)
            {
                for (int i = 0; i < toasts.Count; i++)
                {
                    if (toasts[i] != null)
                    {
                        AddToast(toasts[i].Text, toasts[i].Color);
                    }
                }
            }

            _root.SetAsLastSibling();
            _root.gameObject.SetActive(true);
        }

        /// <summary>
        /// Convenience entry point for Main.gd's _finish_run flow: derives scrap/new-best/rank/
        /// unlock lines and milestone + daily-contract toasts from MetaProgression.GrantRun.
        /// </summary>
        public void ShowGrant(
            bool won,
            int kills,
            int level,
            float elapsed,
            RunGrantResult grant,
            string stageId = null,
            int threatLevel = 0,
            string threatTitle = null,
            bool withToasts = true)
        {
            bool overtime = stageId == StageCatalog.EndlessId;
            int scrap = grant != null ? grant.Scrap : 0;
            bool newBest = grant != null && grant.NewRecord;
            BestRunRecord bestRecord = grant != null ? grant.BestRecord : null;

            string unlockTitle = string.Empty;
            if (won && grant != null && grant.FirstClear)
            {
                if (!string.IsNullOrEmpty(grant.NextStage))
                {
                    unlockTitle = StageCatalog.Stage(grant.NextStage).Title;
                }
                else
                {
                    unlockTitle = "CAMPAIGN COMPLETE // ALL SECTORS SECURED";
                }
            }

            string rank = string.Empty;
            if (won && !string.IsNullOrEmpty(stageId) && StageCatalog.HasStage(stageId))
            {
                float rankTime = bestRecord != null ? bestRecord.TimeSec : elapsed;
                rank = StageCatalog.ClearRank(stageId, rankTime);
            }

            if (string.IsNullOrEmpty(threatTitle))
            {
                threatTitle = ThreatTierCatalog.Tier(threatLevel).Title;
            }

            string extraUnlockLine = string.Empty;
            if (grant != null && grant.ThreatUnlockedNew)
            {
                string nextThreat = ThreatTierCatalog.Tier(grant.ThreatUnlocked).Title;
                extraUnlockLine = "THREAT TIER UNLOCKED  //  " + nextThreat;
            }

            List<RunEndToast> toasts = new List<RunEndToast>();
            if (withToasts && grant != null)
            {
                if (grant.MilestonesUnlocked != null)
                {
                    for (int i = 0; i < grant.MilestonesUnlocked.Count; i++)
                    {
                        MilestoneDef milestone = grant.MilestonesUnlocked[i];
                        if (milestone == null)
                        {
                            continue;
                        }
                        string title = DzLocale.T(milestone.Title);
                        string text = DzLocale.Format(
                            "MILESTONE UNLOCKED // %s  (+%d SCRAP)",
                            title,
                            milestone.Reward);
                        toasts.Add(new RunEndToast(text, new Color(1.0f, 0.86f, 0.42f, 1f)));
                    }
                }
                if (grant.DailyReward > 0)
                {
                    string contractTitle = "DAILY CONTRACT";
                    if (grant.DailyContract != null)
                    {
                        string day = string.IsNullOrEmpty(grant.DailyContract.Day)
                            ? DailyContract.DayKey()
                            : grant.DailyContract.Day;
                        DailyContractDef contract = DailyContract.ForDay(day);
                        if (contract != null)
                        {
                            contractTitle = DzLocale.T(contract.Title);
                        }
                    }
                    string text = DzLocale.FormatRaw(
                        "DAILY CONTRACT  //  %s  ·  +%d SCRAP",
                        contractTitle,
                        grant.DailyReward);
                    toasts.Add(new RunEndToast(text, new Color(0.46f, 0.92f, 1.0f, 1f)));
                }
            }

            ShowResult(
                won,
                kills,
                level,
                elapsed,
                scrap,
                newBest,
                bestRecord,
                unlockTitle,
                rank,
                threatTitle,
                extraUnlockLine,
                toasts,
                overtime);
        }

        public void AddToast(string text, Color color)
        {
            Build();
            if (string.IsNullOrEmpty(text))
            {
                return;
            }
            int index = _toastObjects.Count;
            TextMeshProUGUI label = HudBuilder.LabelAt(
                "RunEndToast_" + index,
                _toastRoot,
                text,
                14,
                color,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -index * 26f), new Vector2(600f, 24f));
            _toastObjects.Add(label.gameObject);
        }

        public void ClearToasts()
        {
            for (int i = 0; i < _toastObjects.Count; i++)
            {
                GameObject go = _toastObjects[i];
                if (go == null)
                {
                    continue;
                }
                if (Application.isPlaying)
                {
                    go.SetActive(false);
                    Destroy(go);
                }
                else
                {
                    DestroyImmediate(go);
                }
            }
            _toastObjects.Clear();
        }

        public void ApplyLargeText(bool enabled)
        {
            Build();
            HudStyle.ApplyLargeText(_root, enabled);
        }

        public void Hide()
        {
            if (_root != null)
            {
                _root.gameObject.SetActive(false);
            }
        }
    }
}
