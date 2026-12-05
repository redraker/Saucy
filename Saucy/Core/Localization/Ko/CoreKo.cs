using System.Collections.Generic;

namespace Saucy.Localization;

/// <summary>Korean entries, mirroring CoreZh.</summary>
internal static class CoreKo
{
    public static readonly Dictionary<string, string> Entries = new()
    {
        ["MACHINES"] = "오락기",
        ["GATES"] = "GATE",
        ["OTHER GAMES"] = "기타 게임",
        ["Out on a Limb"] = "Out on a Limb",
        ["Cuff-a-Cur"] = "Cuff-a-Cur",
        ["Slice is Right"] = "Slice is Right",
        ["Wind Blows"] = "Wind Blows",
        ["Air Force One"] = "에어포스 원",
        ["Triple Triad"] = "트리플 트라이어드",
        ["Keybound Brawler"] = "Keybound Brawler",
        ["Mini-Cactpot"] = "미니 캑트팟",
        ["Jumbo Cactpot"] = "점보 캑트팟",
        ["GATE runner"] = "GATE 자동 진행",
        ["Timeline"] = "시간표",
        ["Stats"] = "통계",
        ["About"] = "정보",
        ["Debug"] = "디버그",
        ["Home"] = "홈",
        ["Settings"] = "설정",
        ["Play"] = "대전",
        ["Status"] = "상태",
        ["Minigames"] = "미니게임",
        ["Stop all automation"] = "모든 자동화 중지",
        ["+{0} this session"] = "이번 세션 +{0}",
        ["Expand menu"] = "메뉴 펼치기",
        ["Collapse menu"] = "메뉴 접기",
        ["Designed by Wah"] = "디자인: Wah",
        ["Language"] = "언어",
        ["Automatic"] = "자동",
        ["♥ Ko-fi (to support my gacha addiction)"] = "♥ Ko-fi (제 뽑기 중독을 후원해 주세요)",
        ["Idle"] = "대기 중",
        ["Enabled: {0}"] = "활성화됨: {0}",
        ["Any Way the Wind Blows"] = "Any Way the Wind Blows",
        ["Main"] = "기본",
        ["Cache"] = "캐시",
        ["Gold Saucer gate"] = "골드 소서 GATE",
        ["No active gate director."] = "활성화된 GATE 디렉터가 없습니다.",
        ["Triple Triad NPC menu"] = "트리플 트라이어드 NPC 메뉴",
        ["No select string menu open."] = "열린 선택 메뉴가 없습니다.",
        ["Opens the Saucy menu."] = "Saucy 메뉴를 엽니다.",
        ["/saucy stop → stop all navigation and automation"] = "/saucy stop → 모든 이동과 자동화 중지",
        ["/saucy tt go → enable Triple Triad automation"] = "/saucy tt go → 트리플 트라이어드 자동화 켜기",
        ["/saucy tt stop → stop Triple Triad automation"] = "/saucy tt stop → 트리플 트라이어드 자동화 끄기",
        ["/saucy tt play <n> → fixed match count"] = "/saucy tt play <n> → 대전 횟수 지정",
        ["/saucy tt cards any → stop after first card drop"] = "/saucy tt cards any → 첫 카드 획득 후 중지",
        ["/saucy tt cards all → farm all NPC cards once"] = "/saucy tt cards all → NPC의 모든 카드를 한 장씩 수집",
        ["/saucy d → toggle debug panels"] = "/saucy d → 디버그 패널 전환",
    };
}
