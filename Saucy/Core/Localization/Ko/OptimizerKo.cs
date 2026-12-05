using System.Collections.Generic;

namespace Saucy.Localization;

/// <summary>Korean entries, mirroring OptimizerZh.</summary>
internal static class OptimizerKo
{
    public static readonly Dictionary<string, string> Entries = new()
    {
        ["No NPC selected."] = "선택한 NPC가 없습니다.",
        ["Card data is still loading."] = "카드 데이터를 아직 불러오는 중입니다.",
        ["Turn on Auto-pick best deck in Triad settings."] = "트리플 트라이어드 설정에서 \"최적의 덱 자동 선택\"을 켜세요.",
        ["Enable Auto-pick best deck in Triad settings."] = "트리플 트라이어드 설정에서 \"최적의 덱 자동 선택\"을 활성화하세요.",
        ["No owned cards found in the collection cache."] = "수집 캐시에서 보유 카드를 찾지 못했습니다.",
        ["Another deck optimization is already running."] = "다른 덱 최적화가 이미 실행 중입니다.",
        ["Building deck… {0}%"] = "덱 구성 중… {0}%",
        ["Building deck… {0}% ({1})"] = "덱 구성 중… {0}% ({1})",
        ["Ready in profile slot {0}"] = "프로필 {0}번 칸에 준비됨",
        ["Last build timed out; try again."] = "지난 구성이 시간 초과되었습니다. 다시 시도하세요.",
        ["[Saucy] {0}"] = "[Saucy] {0}",
        ["[Saucy] Optimizing deck for {0}..."] = "[Saucy] {0} 상대 덱 최적화 중...",
        ["[Saucy] Still optimizing deck for {0}..."] = "[Saucy] {0} 상대 덱을 계속 최적화하는 중...",
        ["[Saucy] Rebuilding deck for {0} ({1} new cards since last build)."] = "[Saucy] {0} 상대 덱을 다시 구성합니다(지난 구성 이후 새 카드 {1}장).",
        ["[Saucy] Deck optimization cancelled for {0}."] = "[Saucy] {0} 상대 덱 최적화를 취소했습니다.",
        ["[Saucy] Deck optimization interrupted for {0}; retry {1}/{2}…"] = "[Saucy] {0} 상대 덱 최적화가 중단되었습니다. 재시도 {1}/{2}…",
        ["[Saucy] Deck optimizer deck has invalid card at slot {0}."] = "[Saucy] 최적화 덱의 {0}번 칸에 잘못된 카드가 있습니다.",
        ["[Saucy] Deck optimizer skipped: no owned cards in collection cache."] = "[Saucy] 덱 최적화 건너뜀: 수집 캐시에 보유 카드가 없습니다.",
        ["[Saucy] Waiting for vnavmesh before building deck…"] = "[Saucy] 덱 구성 전에 vnavmesh를 기다리는 중…",
        ["[Saucy] Waiting for zone route before building deck…"] = "[Saucy] 덱 구성 전에 지역 경로를 기다리는 중…",
        ["[Saucy] Deck optimizer aborted; using best deck found so far."] = "[Saucy] 덱 최적화를 중단하고, 지금까지 찾은 가장 좋은 덱을 사용합니다.",
        ["[Saucy] Failed to write optimized deck to profile."] = "[Saucy] 최적화 덱을 프로필에 저장하지 못했습니다.",
        ["[Saucy] Deck optimizer timed out after {0} min; using best deck found so far."] = "[Saucy] 덱 최적화가 {0}분 제한을 넘었습니다. 지금까지 찾은 가장 좋은 덱을 사용합니다.",
        ["[Saucy] Optimized deck written to slot {0} for {1}."] = "[Saucy] {1} 상대 최적화 덱을 {0}번 칸에 저장했습니다.",
        ["[Saucy] Loaded cached deck into profile slot {0} for {1}."] = "[Saucy] {1} 상대 캐시 덱을 프로필 {0}번 칸에 불러왔습니다.",
        ["[Saucy] Using cached deck for {0} in profile slot {1}."] = "[Saucy] {0} 상대로 프로필 {1}번 칸의 캐시 덱을 사용합니다.",
        ["[Saucy] Using existing optimized deck for {0} in profile slot {1}."] = "[Saucy] {0} 상대로 프로필 {1}번 칸의 기존 최적화 덱을 사용합니다.",
        ["[Saucy] Profile reader unavailable; optimizing deck for {0} (cannot save to profile)."] = "[Saucy] 프로필을 읽을 수 없습니다. {0} 상대 덱을 최적화합니다(프로필 저장 불가).",
        ["[Saucy] Selecting \"{0}\"..."] = "[Saucy] \"{0}\" 선택 중...",
        ["[Saucy] Selecting \"{0}\" (slot {1})..."] = "[Saucy] \"{0}\"({1}번 칸) 선택 중...",
        ["[Saucy] Selecting deck {0}..."] = "[Saucy] 덱 {0} 선택 중...",
        ["[Saucy] Selecting optimized deck {0}..."] = "[Saucy] 최적화 덱 {0} 선택 중...",
        ["[Saucy] Retrying with deck {0}..."] = "[Saucy] 덱 {0}(으)로 다시 시도 중...",
    };
}
