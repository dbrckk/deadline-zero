using System;
using System.Collections.Generic;
using System.Globalization;
using DeadlineZero.Core;

namespace DeadlineZero.Data
{
    /// <summary>Daily offline contract ported from godot/scripts/DailyContract.gd (DZDailyContract).</summary>
    public static class DailyContract
    {
        public static readonly DailyContractDef[] Contracts =
        {
            new DailyContractDef
            {
                Id = "sector_sweep",
                Title = "SECTOR SWEEP",
                Detail = "Clear any sector",
                Metric = "clears",
                Goal = 1,
                Reward = 60
            },
            new DailyContractDef
            {
                Id = "horde_control",
                Title = "HORDE CONTROL",
                Detail = "Eliminate 60 enemies in one run",
                Metric = "kills",
                Goal = 60,
                Reward = 50
            },
            new DailyContractDef
            {
                Id = "field_promotion",
                Title = "FIELD PROMOTION",
                Detail = "Reach level 8 in one run",
                Metric = "level",
                Goal = 8,
                Reward = 55
            },
            new DailyContractDef
            {
                Id = "containment_proof",
                Title = "CONTAINMENT PROOF",
                Detail = "Defeat a sector boss",
                Metric = "boss_win",
                Goal = 1,
                Reward = 80
            }
        };

        public static DailyContractDef[] CONTRACTS
        {
            get { return Contracts; }
        }

        /// <summary>Godot String::hash() (djb2) over Unicode code points, matching GDScript hash().</summary>
        private static uint GodotStringHash(string text)
        {
            uint hash = 5381u;
            if (text == null)
            {
                return hash;
            }
            for (int i = 0; i < text.Length; i++)
            {
                uint codePoint;
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    codePoint = (uint)char.ConvertToUtf32(text[i], text[i + 1]);
                    i++;
                }
                else
                {
                    codePoint = text[i];
                }
                hash = unchecked(hash * 33u + codePoint);
            }
            return hash;
        }

        public static string DayKey(int nowUnix = 0)
        {
            long stamp = nowUnix > 0 ? (long)nowUnix : DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            DateTime utc = DateTimeOffset.FromUnixTimeSeconds(stamp).UtcDateTime;
            return utc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        public static DailyContractDef ForDay(string day)
        {
            if (day == null)
            {
                day = "";
            }
            int index = (int)(GodotStringHash(day) % (uint)Contracts.Length);
            return Contracts[index].Clone();
        }

        public static DailyContractState Defaults(int nowUnix = 0)
        {
            string day = DayKey(nowUnix);
            DailyContractDef contract = ForDay(day);
            return new DailyContractState
            {
                Day = day,
                Id = contract.Id,
                Progress = 0,
                Claimed = false
            };
        }

        public static DailyContractState Refresh(SaveProfileData profile, int nowUnix = 0)
        {
            string today = DayKey(nowUnix);
            DailyContractState current = profile != null ? profile.DailyContract : null;
            if (current == null || current.Day != today)
            {
                current = Defaults(nowUnix);
                if (profile != null)
                {
                    profile.DailyContract = current;
                }
            }
            return current;
        }

        public static DailyContractState Current(SaveProfileData profile, int nowUnix = 0)
        {
            return Refresh(profile, nowUnix);
        }

        public static DailyContractState SanitizeState(DailyContractState raw, int nowUnix = 0)
        {
            DailyContractState output = Defaults(nowUnix);
            if (raw == null)
            {
                return output;
            }
            string today = DayKey(nowUnix);
            DailyContractDef data = ForDay(today);
            if (raw.Day != today || raw.Id != data.Id)
            {
                return output;
            }
            output.Day = today;
            output.Id = data.Id;
            output.Progress = Clamp(raw.Progress, 0, data.Goal);
            output.Claimed = raw.Claimed;
            return output;
        }

        public static DailyContractState SanitizeState(IDictionary<string, object> raw, int nowUnix = 0)
        {
            if (raw == null)
            {
                return Defaults(nowUnix);
            }
            return SanitizeState(DailyContractState.FromDictionary(raw), nowUnix);
        }

        public static RunContractResult RecordRun(SaveProfileData profile, bool won, RunStats runStats = null, int nowUnix = 0)
        {
            if (runStats == null)
            {
                runStats = new RunStats();
            }
            DailyContractState state = Refresh(profile, nowUnix);
            string stateDay = string.IsNullOrEmpty(state.Day) ? DayKey(nowUnix) : state.Day;
            DailyContractDef data = ForDay(stateDay);
            if (state.Id != data.Id || state.Claimed)
            {
                return new RunContractResult
                {
                    Scrap = 0,
                    Completed = false,
                    Contract = data,
                    State = state
                };
            }

            int value = 0;
            switch (data.Metric)
            {
                case "clears":
                    value = won ? 1 : 0;
                    break;
                case "kills":
                    value = Math.Max(0, runStats.Kills);
                    break;
                case "level":
                    value = Math.Max(1, runStats.Level);
                    break;
                case "boss_win":
                    value = won ? 1 : 0;
                    break;
            }

            state.Progress = Clamp(Math.Max(state.Progress, value), 0, data.Goal);
            bool completed = state.Progress >= data.Goal;
            int scrap = 0;
            if (completed && !state.Claimed)
            {
                state.Claimed = true;
                scrap = data.Reward;
            }
            if (profile != null)
            {
                profile.DailyContract = state;
            }
            return new RunContractResult
            {
                Scrap = scrap,
                Completed = completed,
                Contract = data,
                State = state
            };
        }

        public static RunContractResult RecordRunFromDictionary(
            SaveProfileData profile,
            bool won,
            IDictionary<string, object> runStats,
            int nowUnix = 0)
        {
            return RecordRun(profile, won, RunStats.FromDictionary(runStats), nowUnix);
        }

        public static string Describe(DailyContractState state)
        {
            DailyContractState safeState = state ?? new DailyContractState();
            string day = string.IsNullOrEmpty(safeState.Day) ? DayKey() : safeState.Day;
            DailyContractDef data = ForDay(day);
            string status = safeState.Claimed ? DzLocale.T("CLAIMED") : DzLocale.T("ACTIVE");
            return DzLocale.FormatRaw(
                "%s  //  %s  [%d/%d]  //  +%d SCRAP  //  %s",
                DzLocale.T(data.Title),
                DzLocale.T(data.Detail),
                safeState.Progress,
                data.Goal,
                data.Reward,
                status);
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
