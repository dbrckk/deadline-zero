using System;
using System.Collections.Generic;
using DeadlineZero.Audio;
using DeadlineZero.Core;
using DeadlineZero.Data;
using DeadlineZero.Gameplay;
using DeadlineZero.Visuals;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DeadlineZero.UI
{
    /// <summary>
    /// Field Camp controller ported from godot/scripts/Home.gd:
    /// profile load/save, idle salvage, milestone claims, tabs, stage/hero/weapon selection,
    /// upgrades, workshop purchases, threat tier cycling, settings overlay, EN/FR localization,
    /// camp audio and deployment hand-off.
    /// </summary>
    public sealed class HomeScreenController : MonoBehaviour
    {
        public SaveProfileData Profile { get; private set; }
        public GameSettingsData Settings { get; private set; }
        public string ActiveTab { get; private set; }
        public string StatusMessage { get; private set; }
        public HomeScreenView View { get; private set; }
        public HomeDiorama Diorama { get; private set; }
        public bool IsInitialized { get; private set; }
        public int DeployCount { get; private set; }
        public SaveProfileData LastDeployedProfile { get; private set; }

        /// <summary>Raised after the profile is saved when DEPLOY is tapped; GameRoot can swap to the run scene.</summary>
        public event Action<SaveProfileData> DeployRequested;

        /// <summary>Optional static deploy sink (e.g. GameRoot.StartRun) checked before the fallback scene load.</summary>
        public static Func<SaveProfileData, bool> DeployHandler;

        private HomeScreenActions _actions;
        private AudioSource _campAmbience;
        private AudioSource _campUiPlayer;
        private string _ambienceStageId = "";

        private void Awake()
        {
            Initialize();
        }

        public void Initialize()
        {
            if (IsInitialized)
            {
                return;
            }
            IsInitialized = true;
            ActiveTab = "stages";
            StatusMessage = "";

            Profile = DzSaveProfile.LoadProfile();
            Settings = DzGameSettings.Load();
            DzLocale.SetLanguage(Settings.Language);
            Profile.SelectedThreat = ThreatTierCatalog.SelectedIndex(Profile);
            ApplySettingsToGlobals();

            int now = NowUnix();
            int idleScrap = MetaProgression.GrantIdle(Profile, now);
            if (idleScrap > 0)
            {
                StatusMessage = DzLocale.Format("OFFLINE SALVAGE +%d SCRAP", idleScrap);
                if (!DzSaveProfile.SaveProfile(Profile))
                {
                    StatusMessage = DzLocale.T("SAVE FAILED");
                }
            }

            _actions = new HomeScreenActions
            {
                SelectTab = OnSelectTab,
                SelectStage = OnSelectStage,
                ChooseLoadout = OnChooseLoadout,
                BuyWorkshop = OnBuyWorkshop,
                ToggleSettings = OnToggleSettings,
                CycleThreat = OnCycleThreat,
                UpgradeSelected = OnUpgradeSelected,
                Deploy = OnDeploy,
                SettingChanged = OnCampSettingChanged,
                ToggleLanguage = OnToggleLanguage,
                CloseSettings = OnCloseSettings
            };

            EnsureDiorama();
            ApplyCampAudioSettings();
            StartCampAudio();
            BuildScreen();

            MilestoneClaimResult claimed = MilestoneCatalog.ClaimEligible(Profile);
            if (claimed.Unlocked != null && claimed.Unlocked.Count > 0)
            {
                List<string> titles = new List<string>();
                for (int i = 0; i < claimed.Unlocked.Count; i++)
                {
                    MilestoneDef entry = claimed.Unlocked[i];
                    if (entry != null)
                    {
                        titles.Add(entry.Title ?? "");
                    }
                }
                StatusMessage = DzLocale.Format(
                    "MILESTONE UNLOCKED // %s  (+%d SCRAP)",
                    string.Join(" · ", titles.ToArray()),
                    claimed.Scrap);
                DzSaveProfile.SaveProfile(Profile);
            }
            Refresh();
        }

        private void EnsureDiorama()
        {
            if (Diorama != null)
            {
                return;
            }
            Transform existing = transform.Find("HomeDiorama");
            GameObject go;
            if (existing != null)
            {
                go = existing.gameObject;
            }
            else
            {
                go = new GameObject("HomeDiorama");
                go.transform.SetParent(transform, false);
            }
            Diorama = go.GetComponent<HomeDiorama>();
            if (Diorama == null)
            {
                Diorama = go.AddComponent<HomeDiorama>();
            }
            Diorama.EnsureInitialized();
        }

        private void ApplySettingsToGlobals()
        {
            UiFactory.TextScaleFactor = Settings.LargeText ? 1.14f : 1f;
            DzAccessibility.ColorblindSafe = Settings.ColorblindSafe;
            DzPerformance.LowEffects = Settings.PerformanceMode;
        }

        private void BuildScreen()
        {
            if (View != null && View.Canvas != null)
            {
                View.Canvas.gameObject.SetActive(false);
                if (Application.isPlaying)
                {
                    Destroy(View.Canvas.gameObject);
                }
                else
                {
                    DestroyImmediate(View.Canvas.gameObject);
                }
            }
            View = HomeScreenBuilder.Build(transform, Diorama, Settings, _actions);
            if (Diorama != null && View.DioramaImage != null)
            {
                View.DioramaImage.texture = Diorama.RenderTexture;
            }
        }

        private void RebuildScreen()
        {
            BuildScreen();
            Refresh();
        }

        // ------------------------------------------------------------------ Audio

        private void StartCampAudio()
        {
            if (_campAmbience == null)
            {
                GameObject ambienceGo = new GameObject("CampAmbience");
                ambienceGo.transform.SetParent(transform, false);
                _campAmbience = ambienceGo.AddComponent<AudioSource>();
                _campAmbience.playOnAwake = false;
                _campAmbience.loop = true;
                _campAmbience.spatialBlend = 0f;
            }
            if (_campUiPlayer == null)
            {
                GameObject uiGo = new GameObject("CampUiPlayer");
                uiGo.transform.SetParent(transform, false);
                _campUiPlayer = uiGo.AddComponent<AudioSource>();
                _campUiPlayer.playOnAwake = false;
                _campUiPlayer.loop = false;
                _campUiPlayer.spatialBlend = 0f;
            }
        }

        private void ApplyCampAudioSettings()
        {
            if (Settings == null)
            {
                return;
            }
            DzAudioMix.ApplyUserVolumes(Settings.MasterVolume, Settings.SfxVolume, Settings.MusicVolume);
            if (_campAmbience != null)
            {
                _campAmbience.loop = true;
                DzAudioMix.ApplyTo(_campAmbience, DzAudioBus.Sfx, -14f);
            }
            if (_campUiPlayer != null)
            {
                DzAudioMix.ApplyTo(_campUiPlayer, DzAudioBus.Ui, -11f);
            }
        }

        private void RefreshCampAmbience(StageDef stage)
        {
            if (_campAmbience == null || stage == null)
            {
                return;
            }
            string stageId = string.IsNullOrEmpty(stage.Id) ? StageCatalog.FirstId() : stage.Id;
            if (_ambienceStageId == stageId && _campAmbience.clip != null)
            {
                return;
            }
            AudioClip clip = CombatAudio.AmbienceClip(stageId);
            if (clip == null)
            {
                clip = UiFactory.ResolveAudioClip("ambience_" + stageId);
            }
            if (clip == null)
            {
                _ambienceStageId = stageId;
                return;
            }
            if (_campAmbience.clip == clip && _campAmbience.isPlaying)
            {
                _ambienceStageId = stageId;
                return;
            }
            _campAmbience.clip = clip;
            _campAmbience.loop = true;
            ApplyCampAudioSettings();
            _campAmbience.Play();
            _ambienceStageId = stageId;
        }

        private void PlayCampClick()
        {
            if (_campUiPlayer == null)
            {
                return;
            }
            AudioClip clip = CombatAudio.UiClip("upgrade_confirm");
            if (clip == null)
            {
                clip = UiFactory.ResolveAudioClip("ui_upgrade_confirm");
            }
            if (clip == null)
            {
                return;
            }
            _campUiPlayer.pitch = 1.06f;
            _campUiPlayer.PlayOneShot(clip);
        }

        // ------------------------------------------------------------------ Refresh

        public void Refresh()
        {
            if (View == null)
            {
                return;
            }
            foreach (KeyValuePair<string, DzButton> pair in View.TabButtons)
            {
                pair.Value.SetSelected(pair.Key == ActiveTab);
            }
            RefreshCards();
            RefreshControls();
            if (Application.isPlaying && View.Canvas != null)
            {
                Canvas.ForceUpdateCanvases();
            }
        }

        private void RefreshCards()
        {
            if (View.CardList == null)
            {
                return;
            }
            UiFactory.DestroyChildren(View.CardList);
            float contentHeight = HomeTabsController.BuildCards(View.CardList, ActiveTab, Profile, _actions);
            if (View.CardScrollLayout != null)
            {
                View.CardScrollLayout.minHeight = 0f;
                View.CardScrollLayout.preferredHeight = Mathf.Max(0f, contentHeight);
                View.CardScrollLayout.flexibleHeight = 1f;
            }
            if (View.CardScroll != null)
            {
                View.CardScroll.StopMovement();
                View.CardScroll.verticalNormalizedPosition = 1f;
            }
        }

        private void RefreshControls()
        {
            View.ScrapLabel.text = DzLocale.FormatRaw("%s %d", DzLocale.T("SCRAP"), Profile.Scrap);

            RefreshBriefing();
            View.StatsLabel.text = CampStatsText();
            if (View.StatsLayout != null)
            {
                float statsHeight = Mathf.Max(
                    21f,
                    Mathf.Ceil(UiFactory.MeasureTextHeight(View.StatsLabel, 680f)) + 3f);
                View.StatsLayout.minHeight = 21f;
                View.StatsLayout.preferredHeight = statsHeight;
            }

            bool showBriefing = ActiveTab != "codex" && ActiveTab != "workshop" && ActiveTab != "medals";
            if (View.BriefingPanel != null && View.BriefingPanel.Root != null)
            {
                View.BriefingPanel.Root.gameObject.SetActive(showBriefing);
            }
            if (View.FieldIntelPanel != null)
            {
                View.FieldIntelPanel.gameObject.SetActive(ActiveTab == "stages");
            }

            View.StatusLabel.text = StatusMessage ?? "";
            View.StatusLabel.color = (StatusMessage ?? "").Contains("FAILED")
                ? UiFactory.AccentDanger
                : UiFactory.TextMuted;
            if (View.StatusLayout != null)
            {
                float statusHeight = string.IsNullOrEmpty(StatusMessage)
                    ? UiFactory.STATUS_HEIGHT
                    : Mathf.Max(UiFactory.STATUS_HEIGHT, Mathf.Ceil(UiFactory.MeasureTextHeight(View.StatusLabel, 680f)) + 4f);
                View.StatusLayout.minHeight = UiFactory.STATUS_HEIGHT;
                View.StatusLayout.preferredHeight = statusHeight;
            }

            StageDef stage = CurrentStage();
            if (View.Backdrop != null)
            {
                View.Backdrop.sprite = UiFactory.BackdropSprite(stage.Background, stage.Fog, stage.UiAccent, stage.Id);
            }
            if (Diorama != null)
            {
                Diorama.Refresh(Profile, stage);
            }
            RefreshCampAmbience(stage);

            RefreshThreatControls();

            bool showUpgrade = ActiveTab == "heroes" || ActiveTab == "weapons";
            View.UpgradeButton.SetVisible(showUpgrade);
            if (!showUpgrade)
            {
                return;
            }
            bool isHero = ActiveTab == "heroes";
            string selectedId = isHero ? Profile.SelectedHero : Profile.SelectedWeapon;
            Dictionary<string, int> levels = isHero ? Profile.HeroLevels : Profile.WeaponLevels;
            int level = GetLevel(levels, selectedId);
            if (level >= LoadoutCatalog.MAX_LEVEL)
            {
                View.UpgradeButton.SetText(DzLocale.T(isHero ? "MAX LEVEL" : "MASTERED"));
                View.UpgradeButton.SetInteractable(false);
            }
            else
            {
                View.UpgradeButton.SetText(DzLocale.Format("UPGRADE  ·  %d SCRAP", MetaProgression.UpgradeCost(level)));
                View.UpgradeButton.SetInteractable(true);
            }
        }

        private void RefreshBriefing()
        {
            if (View.BriefingPanel == null)
            {
                return;
            }
            StageDef stage = CurrentStage();
            string heroId = string.IsNullOrEmpty(Profile.SelectedHero) ? "rook" : Profile.SelectedHero;
            string weaponId = string.IsNullOrEmpty(Profile.SelectedWeapon) ? "vanguard" : Profile.SelectedWeapon;
            HeroDef hero = LoadoutCatalog.Hero(heroId);
            WeaponDef weapon = LoadoutCatalog.Weapon(weaponId);
            Color accent = stage.UiAccent;
            UiFactory.ApplyPanelStyle(
                View.BriefingPanel,
                new Color(
                    0.020f + accent.r * 0.045f,
                    0.028f + accent.g * 0.045f,
                    0.036f + accent.b * 0.045f,
                    0.96f),
                UiFactory.WithAlpha(accent, 0.45f),
                1,
                12);
            if (View.BriefingTitle != null)
            {
                View.BriefingTitle.text = stage.Title;
            }

            int heroLevel = GetLevel(Profile.HeroLevels, heroId);
            int weaponLevel = GetLevel(Profile.WeaponLevels, weaponId);
            string heroMasterySuffix = heroLevel >= LoadoutCatalog.MAX_LEVEL ? "  //  MASTERED" : "";
            string masterySuffix = weaponLevel >= LoadoutCatalog.MAX_LEVEL ? "  //  MASTERED" : "";
            string masteryLine = "";
            if (heroLevel >= LoadoutCatalog.MAX_LEVEL)
            {
                MasteryDef heroMastery = hero != null ? hero.Mastery : null;
                masteryLine = "\nHERO MASTERY  " +
                              (heroMastery != null && !string.IsNullOrEmpty(heroMastery.Title) ? heroMastery.Title : "MASTERY") +
                              " — " +
                              (heroMastery != null ? heroMastery.Detail : "");
            }
            DailyContractState dailyState = DailyContract.Current(Profile);
            string dailyLine = "\nDAILY CONTRACT  " + DailyContract.Describe(dailyState);
            string body = DzLocale.Format(
                "BOSS  %s  //  ETA %s  //  +%d SCRAP\nSECTOR TRAIT  %s\nTHREAT CAP  %d  //  DIFFICULTY  x%.2f\nLOADOUT  %s%s  //  %s%s%s%s",
                stage.BossName,
                TimeText(stage.BossAt),
                stage.Reward,
                stage.Trait,
                stage.MaxEnemies,
                stage.DifficultyMultiplier,
                hero != null ? hero.Title : "",
                heroMasterySuffix,
                weapon != null ? weapon.Title : "",
                masterySuffix,
                masteryLine,
                dailyLine);
            if (View.BriefingBody != null)
            {
                View.BriefingBody.text = body;
            }

            if (View.FieldIntelBody != null)
            {
                string signature = DzLocale.Format("SIGNATURE  %s", DzLocale.T(stage.BossSignature)) +
                                   " — " + DzLocale.T(stage.BossSignatureDetail);
                string overdrive = DzLocale.T("OVERDRIVE  Chain 5 kills to trigger overdrive: faster fire, gold rounds, faster PULSE recharge.");
                string controls = DzLocale.T("CONTROLS  Drag to move  //  Auto-fire  //  DASH button or double-tap  //  PULSE staggers nearby packs.");
                View.FieldIntelBody.text = signature + "\n" + overdrive + "\n" + controls;
            }

            if (View.BriefingLayout != null)
            {
                float bodyHeight = UiFactory.MeasureTextHeight(View.BriefingBody, 420f);
                float needed = Mathf.Max(UiFactory.BRIEFING_MIN_HEIGHT, 142f + bodyHeight);
                View.BriefingLayout.minHeight = UiFactory.BRIEFING_MIN_HEIGHT;
                View.BriefingLayout.preferredHeight = needed;
            }
        }

        private string CampStatsText()
        {
            List<string> cleared = Profile.ClearedStages ?? new List<string>();
            int totalKills = 0;
            float bestClear = 0f;
            if (Profile.BestRuns != null)
            {
                foreach (KeyValuePair<string, BestRunRecord> pair in Profile.BestRuns)
                {
                    BestRunRecord record = pair.Value;
                    if (record == null)
                    {
                        continue;
                    }
                    totalKills += Math.Max(0, record.Kills);
                    if (record.Won)
                    {
                        float time = record.TimeSec;
                        if (time > 0f && (bestClear <= 0f || time < bestClear))
                        {
                            bestClear = time;
                        }
                    }
                }
            }
            string bestText = bestClear <= 0f
                ? "--:--"
                : DzLocale.FormatRaw("%02d:%02d", (int)bestClear / 60, (int)bestClear % 60);
            return DzLocale.Format(
                "SECTORS %d/%d  ·  BEST CLEAR %s  ·  TOTAL KILLS %d",
                cleared.Count,
                StageCatalog.OrderedIds().Length,
                bestText,
                totalKills);
        }

        private void RefreshThreatControls()
        {
            if (View.ThreatButton == null)
            {
                return;
            }
            string stageId = string.IsNullOrEmpty(Profile.SelectedStage)
                ? StageCatalog.FirstId()
                : Profile.SelectedStage;
            bool endless = stageId == StageCatalog.EndlessId;
            if (View.ThreatButton.Root != null)
            {
                View.ThreatButton.Root.gameObject.SetActive(!endless);
            }
            if (endless)
            {
                return;
            }
            int threatIndex = ThreatTierCatalog.SelectedIndex(Profile, stageId);
            ThreatTierDef tier = ThreatTierCatalog.Tier(threatIndex);
            int unlocked = ThreatTierCatalog.UnlockedIndex(Profile, stageId);
            string suffix = unlocked > 0 ? "" : "  ·  " + DzLocale.T("CLEAR TO UNLOCK");
            int rewardPercent = RoundAway((tier.RewardMult - 1f) * 100f);
            string text = DzLocale.Format(
                "THREAT TIER  //  %s  ·  +%d%% SCRAP%s",
                tier.Title,
                rewardPercent,
                suffix);
            View.ThreatButton.SetText(text);
            View.ThreatButton.Skin.SetTextColors(tier.Accent, Color.white, Color.white);
            float width = 0f;
            if (View.ThreatLabel != null)
            {
                width = View.ThreatLabel.GetPreferredValues(text, 0f, 0f).x;
            }
            if (View.ThreatButtonLayout != null)
            {
                View.ThreatButtonLayout.minWidth = 0f;
                View.ThreatButtonLayout.preferredWidth = Mathf.Clamp(width + 28f, 220f, 420f);
                View.ThreatButtonLayout.flexibleWidth = 0f;
            }
        }

        // ------------------------------------------------------------------ Actions

        private void OnSelectTab(string tabId)
        {
            if (!HomeTabsController.IsValidTab(tabId))
            {
                return;
            }
            PlayCampClick();
            ActiveTab = tabId;
            Refresh();
        }

        private void OnSelectStage(string stageToSelect)
        {
            if (string.IsNullOrEmpty(stageToSelect))
            {
                return;
            }
            PlayCampClick();
            List<string> cleared = Profile.ClearedStages ?? new List<string>();
            if (!StageCatalog.IsUnlocked(stageToSelect, cleared))
            {
                string[] ordered = StageCatalog.OrderedIds();
                int index = Array.IndexOf(ordered, stageToSelect);
                string previousTitle = "";
                if (index > 0)
                {
                    previousTitle = StageCatalog.Stage(ordered[index - 1]).Title;
                }
                StatusMessage = DzLocale.Format("LOCKED  ·  CLEAR %s FIRST", previousTitle);
                Refresh();
                return;
            }
            Profile.SelectedStage = stageToSelect;
            Profile.SelectedThreat = ThreatTierCatalog.SelectedIndex(Profile, stageToSelect);
            if (SaveOrError())
            {
                StatusMessage = "";
            }
            Refresh();
        }

        private void OnChooseLoadout(string kind, string itemId)
        {
            PlayCampClick();
            bool isHero = kind == "hero";
            List<string> unlockedList = isHero ? Profile.UnlockedHeroes : Profile.UnlockedWeapons;
            if (unlockedList == null)
            {
                unlockedList = new List<string>();
                if (isHero) Profile.UnlockedHeroes = unlockedList;
                else Profile.UnlockedWeapons = unlockedList;
            }
            if (unlockedList.Contains(itemId))
            {
                if (isHero) Profile.SelectedHero = itemId;
                else Profile.SelectedWeapon = itemId;
                if (SaveOrError())
                {
                    StatusMessage = "";
                }
                Refresh();
                return;
            }
            if (!MetaProgression.UnlockOrSelect(Profile, kind, itemId))
            {
                StatusMessage = DzLocale.T("NOT ENOUGH SCRAP");
                Refresh();
                return;
            }
            if (!ClaimMilestonesAndSave())
            {
                StatusMessage = DzLocale.T("SAVE FAILED");
            }
            else if (StatusMessage.StartsWith("MILESTONE", StringComparison.Ordinal))
            {
                // Keep the milestone unlock status message.
            }
            else
            {
                StatusMessage = "";
            }
            Refresh();
        }

        private void OnUpgradeSelected()
        {
            PlayCampClick();
            bool isHero = ActiveTab == "heroes";
            string kind = isHero ? "hero" : "weapon";
            string selectedId = isHero ? Profile.SelectedHero : Profile.SelectedWeapon;
            Dictionary<string, int> levels = isHero ? Profile.HeroLevels : Profile.WeaponLevels;
            if (GetLevel(levels, selectedId) >= LoadoutCatalog.MAX_LEVEL)
            {
                StatusMessage = DzLocale.T("MAX LEVEL");
                Refresh();
                return;
            }
            if (!MetaProgression.BuyUpgrade(Profile, kind, selectedId))
            {
                StatusMessage = DzLocale.T("NOT ENOUGH SCRAP");
                Refresh();
                return;
            }
            if (!ClaimMilestonesAndSave())
            {
                StatusMessage = DzLocale.T("SAVE FAILED");
            }
            else if (StatusMessage.StartsWith("MILESTONE", StringComparison.Ordinal))
            {
                // Keep the milestone unlock status message.
            }
            else
            {
                StatusMessage = "";
            }
            Refresh();
        }

        private void OnBuyWorkshop(string id)
        {
            PlayCampClick();
            Dictionary<string, int> levels = Profile.WorkshopLevels ?? new Dictionary<string, int>(StringComparer.Ordinal);
            int level = GetLevel(levels, id);
            if (level >= WorkshopCatalog.MAX_RANK)
            {
                StatusMessage = DzLocale.T("MAX RANK");
                Refresh();
                return;
            }
            if (!MetaProgression.BuyWorkshopUpgrade(Profile, id))
            {
                StatusMessage = DzLocale.T("NOT ENOUGH SCRAP");
                Refresh();
                return;
            }
            if (!ClaimMilestonesAndSave())
            {
                StatusMessage = DzLocale.T("SAVE FAILED");
            }
            else if (!StatusMessage.StartsWith("MILESTONE", StringComparison.Ordinal))
            {
                StatusMessage = DzLocale.Format("WORKSHOP UPGRADED // %s", WorkshopCatalog.Entry(id).Title);
            }
            Refresh();
        }

        private void OnCycleThreat()
        {
            PlayCampClick();
            string stageId = string.IsNullOrEmpty(Profile.SelectedStage)
                ? StageCatalog.FirstId()
                : Profile.SelectedStage;
            int unlocked = ThreatTierCatalog.UnlockedIndex(Profile, stageId);
            if (unlocked <= 0)
            {
                StatusMessage = DzLocale.T("CLEAR SECTOR TO UNLOCK VETERAN THREAT");
                Refresh();
                return;
            }
            int current = ThreatTierCatalog.SelectedIndex(Profile, stageId);
            int nextIndex = (current + 1) % (unlocked + 1);
            Profile.SelectedThreat = nextIndex;
            if (SaveOrError())
            {
                ThreatTierDef tier = ThreatTierCatalog.Tier(nextIndex);
                int rewardPercent = RoundAway((tier.RewardMult - 1f) * 100f);
                StatusMessage = DzLocale.Format(
                    "THREAT TIER SET // %s  ·  +%d%% SCRAP",
                    tier.Title,
                    rewardPercent);
            }
            Refresh();
        }

        private void OnDeploy()
        {
            Profile.LastSeenUnix = NowUnix();
            if (!DzSaveProfile.SaveProfile(Profile))
            {
                StatusMessage = DzLocale.T("SAVE FAILED");
                Refresh();
                return;
            }
            PlayCampClick();
            RunSession.Begin(Profile);
            DeployCount++;
            LastDeployedProfile = Profile;
            if (DeployRequested != null)
            {
                DeployRequested(Profile);
            }
            if (DeployHandler != null && DeployHandler(Profile))
            {
                return;
            }
            if (Application.CanStreamedLevelBeLoaded("Main"))
            {
                SceneManager.LoadScene("Main");
                return;
            }
            Debug.Log("DZ_HOME_DEPLOY stage=" + Profile.SelectedStage +
                      " hero=" + Profile.SelectedHero +
                      " weapon=" + Profile.SelectedWeapon +
                      " threat=" + Profile.SelectedThreat);
        }

        private void OnToggleSettings()
        {
            if (View == null || View.Settings == null || View.Settings.Root == null)
            {
                return;
            }
            bool visible = !View.Settings.Root.gameObject.activeSelf;
            View.Settings.SetVisible(visible);
            PlayCampClick();
        }

        private void OnCloseSettings()
        {
            if (View != null && View.Settings != null)
            {
                View.Settings.SetVisible(false);
            }
            PlayCampClick();
        }

        private void OnToggleLanguage()
        {
            string nextLanguage = Settings.Language == "fr" ? "en" : "fr";
            Settings.Language = nextLanguage;
            DzGameSettings.Save(DzGameSettings.DefaultPath, Settings);
            DzLocale.SetLanguage(nextLanguage);
            PlayCampClick();
            // Mirrors get_tree().reload_current_scene() in Home.gd: locale change rebuilds the camp cleanly.
            StatusMessage = "";
            ActiveTab = "stages";
            ApplySettingsToGlobals();
            ApplyCampAudioSettings();
            RebuildScreen();
        }

        private void OnCampSettingChanged(string key, object value)
        {
            ApplySettingValue(key, value);
            DzGameSettings.Save(DzGameSettings.DefaultPath, Settings);
            if (key == "large_text")
            {
                ApplySettingsToGlobals();
                StatusMessage = "";
                ActiveTab = "stages";
                RebuildScreen();
                return;
            }
            ApplySettingsToGlobals();
            ApplyCampAudioSettings();
        }

        private void ApplySettingValue(string key, object value)
        {
            switch (key)
            {
                case "master_volume":
                    Settings.MasterVolume = Clamp01(ToFloat(value));
                    break;
                case "sfx_volume":
                    Settings.SfxVolume = Clamp01(ToFloat(value));
                    break;
                case "music_volume":
                    Settings.MusicVolume = Clamp01(ToFloat(value));
                    break;
                case "haptics_enabled":
                    Settings.HapticsEnabled = ToBool(value);
                    break;
                case "reduced_flashes":
                    Settings.ReducedFlashes = ToBool(value);
                    break;
                case "camera_shake_enabled":
                    Settings.CameraShakeEnabled = ToBool(value);
                    break;
                case "hit_stop_enabled":
                    Settings.HitStopEnabled = ToBool(value);
                    break;
                case "colorblind_safe":
                    Settings.ColorblindSafe = ToBool(value);
                    break;
                case "large_text":
                    Settings.LargeText = ToBool(value);
                    break;
                case "performance_mode":
                    Settings.PerformanceMode = ToBool(value);
                    break;
                case "language":
                    Settings.Language = (value as string) == "fr" ? "fr" : "en";
                    break;
            }
        }

        // ------------------------------------------------------------------ Helpers

        private bool SaveOrError()
        {
            if (DzSaveProfile.SaveProfile(Profile))
            {
                return true;
            }
            StatusMessage = DzLocale.T("SAVE FAILED");
            return false;
        }

        private bool ClaimMilestonesAndSave()
        {
            MilestoneClaimResult result = MilestoneCatalog.ClaimEligible(Profile);
            if (result.Unlocked != null && result.Unlocked.Count > 0)
            {
                List<string> titles = new List<string>();
                for (int i = 0; i < result.Unlocked.Count; i++)
                {
                    MilestoneDef entry = result.Unlocked[i];
                    if (entry != null)
                    {
                        titles.Add(entry.Title ?? "");
                    }
                }
                StatusMessage = DzLocale.Format(
                    "MILESTONE UNLOCKED // %s  (+%d SCRAP)",
                    string.Join(" · ", titles.ToArray()),
                    result.Scrap);
            }
            return DzSaveProfile.SaveProfile(Profile);
        }

        private StageDef CurrentStage()
        {
            string stageId = Profile == null || string.IsNullOrEmpty(Profile.SelectedStage)
                ? StageCatalog.FirstId()
                : Profile.SelectedStage;
            return StageCatalog.Stage(stageId);
        }

        private void PersistOnExit()
        {
            if (!IsInitialized || Profile == null)
            {
                return;
            }
            Profile.LastSeenUnix = NowUnix();
            if (!DzSaveProfile.SaveProfile(Profile))
            {
                Debug.LogError("DEADLINE_ZERO_PROFILE_SAVE_FAILED");
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                PersistOnExit();
            }
        }

        private void OnApplicationQuit()
        {
            PersistOnExit();
        }

        private static int GetLevel(Dictionary<string, int> levels, string key)
        {
            if (levels == null || key == null)
            {
                return 0;
            }
            int value;
            return levels.TryGetValue(key, out value) ? value : 0;
        }

        private static string TimeText(float seconds)
        {
            int total = (int)seconds;
            return DzLocale.FormatRaw("%02d:%02d", total / 60, total % 60);
        }

        private static int RoundAway(float value)
        {
            return (int)Math.Round((double)value, 0, MidpointRounding.AwayFromZero);
        }

        private static int NowUnix()
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (now > int.MaxValue)
            {
                return int.MaxValue;
            }
            if (now < 0)
            {
                return 0;
            }
            return (int)now;
        }

        private static float Clamp01(float value)
        {
            if (float.IsNaN(value)) return 0f;
            if (value < 0f) return 0f;
            if (value > 1f) return 1f;
            return value;
        }

        private static float ToFloat(object value)
        {
            if (value == null) return 0f;
            if (value is float) return (float)value;
            if (value is double) return (float)(double)value;
            if (value is int) return (int)value;
            if (value is bool) return ((bool)value) ? 1f : 0f;
            float parsed;
            if (value is string && float.TryParse(
                (string)value,
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out parsed))
            {
                return parsed;
            }
            return 0f;
        }

        private static bool ToBool(object value)
        {
            if (value == null) return false;
            if (value is bool) return (bool)value;
            if (value is float) return (float)value != 0f;
            if (value is int) return (int)value != 0;
            if (value is string)
            {
                string text = ((string)value).Trim();
                return text.Equals("true", StringComparison.OrdinalIgnoreCase) || text == "1";
            }
            return false;
        }
    }
}
