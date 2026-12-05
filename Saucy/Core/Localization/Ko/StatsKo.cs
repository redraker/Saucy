using System.Collections.Generic;

namespace Saucy.Localization;

/// <summary>Korean entries, mirroring StatsZh.</summary>
internal static class StatsKo
{
    public static readonly Dictionary<string, string> Entries = new()
    {
        ["Hold Ctrl to reset stats."] = "통계를 초기화하려면 Ctrl을 누르고 계세요.",
        ["Reset Lifetime"] = "전체 기록 초기화",
        ["Reset Session"] = "세션 초기화",
        ["no games played"] = "플레이 기록 없음",
        ["{0} games"] = "{0}게임",
        ["{0} games · {1}% win"] = "{0}게임 · 승률 {1}%",
        ["Lifetime"] = "전체",
        ["Session"] = "세션",
        ["Per Hour"] = "시간당",
        ["Session rate since the first counted game of this minigame."] = "이 미니게임에서 처음 집계된 게임부터의 세션 평균입니다.",
        ["Games"] = "게임 수",
        ["MGC won"] = "획득 MGC",
        ["MGP won"] = "획득 MGP",
        ["Wins"] = "승리",
        ["Losses"] = "패배",
        ["Draws"] = "무승부",
        ["Cards won"] = "획득 카드",
        ["Card resale value"] = "카드 판매 가치",
        ["Most played NPC"] = "가장 많이 대전한 NPC",
        ["Most won card"] = "가장 많이 획득한 카드",
        ["{0} games vs {1}"] = "{1} 상대 {0}게임",
        ["{0} won {1}×"] = "{0} {1}회 획득",
        ["Bruisings"] = "Bruising",
        ["Punishings"] = "Punishing",
        ["Brutals"] = "Brutal",
    };
}
