using System.Collections.Generic;

namespace Saucy.Localization;

/// <summary>Korean entries, mirroring ChatZh.</summary>
internal static class ChatKo
{
    public static readonly Dictionary<string, string> Entries = new()
    {
        ["[Saucy] Triple Triad automation enabled."] = "[Saucy] 트리플 트라이어드 자동화를 켰습니다.",
        ["[Saucy] Fixed match count enabled: {0} matches."] = "[Saucy] 대전 횟수를 지정했습니다: {0}회.",
        ["[Saucy] Usage: /saucy tt play <number of matches>"] = "[Saucy] 사용법: /saucy tt play <대전 횟수>",
        ["[Saucy] Stopping after the first card drop."] = "[Saucy] 첫 카드를 획득하면 중지합니다.",
        ["[Saucy] Farming all NPC cards once."] = "[Saucy] NPC의 모든 카드를 한 번씩 수집합니다.",
        ["[Saucy] Unknown command. Available: /saucy, /saucy stop, /saucy d, /saucy tt go | stop | play <n> | cards any | cards all"] = "[Saucy] 알 수 없는 명령어입니다. 사용 가능: /saucy, /saucy stop, /saucy d, /saucy tt go | stop | play <n> | cards any | cards all",
        ["[Saucy] Pausing arcade automation — retainers ready at nearby bell."] = "[Saucy] 근처 종에서 집사 작업이 완료되어 오락기 자동화를 일시 정지합니다.",
        ["[Saucy] AutoRetainer pause timed out; resuming automation."] = "[Saucy] AutoRetainer 대기 시간이 초과되어 자동화를 재개합니다.",
        ["[Saucy] AutoRetainer finished; resuming automation."] = "[Saucy] AutoRetainer가 끝나 자동화를 재개합니다.",
        ["[Saucy] Could not find deck {0} in the selection list."] = "[Saucy] 선택 목록에서 덱 {0}을(를) 찾지 못했습니다.",
        ["[Saucy] Could not use game recommended deck. Pick a deck manually or try another option."] = "[Saucy] 게임 추천 덱을 사용할 수 없습니다. 덱을 직접 고르거나 다른 옵션을 사용하세요.",
        ["[Saucy] Using game recommended deck..."] = "[Saucy] 게임 추천 덱 사용 중...",
        ["[Saucy] Selecting first deck..."] = "[Saucy] 첫 번째 덱 선택 중...",
        ["[Saucy] You already have every card from {0}. Farming MGP instead."] = "[Saucy] {0}의 카드를 이미 모두 가지고 있어 MGP를 벌어들입니다.",
        ["[Saucy] Stopped navigation, travel, and triad automation."] = "[Saucy] 이동, 텔레포, 트리플 트라이어드 자동화를 중지했습니다.",
        ["[Saucy] The Battlehall is a Duty Finder instance.\nSaucy cannot path there — enter via Duty Finder."] = "[Saucy] 배틀홀은 임무 찾기 인스턴스입니다.\nSaucy는 이동할 수 없으니 임무 찾기로 입장하세요.",
        ["[Saucy] Navigation timed out."] = "[Saucy] 이동 시간이 초과되었습니다.",
        ["[Saucy] Could not reach the Triple Triad NPC."] = "[Saucy] 트리플 트라이어드 NPC에게 도달하지 못했습니다.",
        ["[Saucy] Arrived at {0}. Starting Triple Triad..."] = "[Saucy] {0}에게 도착했습니다. 트리플 트라이어드를 시작합니다...",
        ["[Saucy] Could not open Triple Triad with this NPC."] = "[Saucy] 이 NPC와 트리플 트라이어드를 열 수 없습니다.",
        ["[Saucy] Stopped all navigation and automation."] = "[Saucy] 모든 이동과 자동화를 중지했습니다.",
        ["[Saucy] Install or update MappingTheRealm to travel to NPCs from Saucy."] = "[Saucy] Saucy에서 NPC에게 이동하려면 MappingTheRealm을 설치하거나 업데이트하세요.",
        ["[Saucy] MappingTheRealm is busy. Try again in a moment."] = "[Saucy] MappingTheRealm이 사용 중입니다. 잠시 후 다시 시도하세요.",
        ["[Saucy] Travel to {0} was cancelled."] = "[Saucy] {0}(으)로의 이동이 취소되었습니다.",
        ["[Saucy] Could not travel to {0}: {1}"] = "[Saucy] {0}(으)로 이동할 수 없습니다: {1}",
        ["[Saucy] Moving to {0}..."] = "[Saucy] {0}(으)로 이동 중...",
        ["[Saucy] {0}'s Triple Triad isn't unlocked yet — complete {1} first."] = "[Saucy] {0}의 트리플 트라이어드가 아직 해금되지 않았습니다. 먼저 {1}을(를) 완료하세요.",
        ["[Saucy] {0}'s Triple Triad isn't unlocked yet."] = "[Saucy] {0}의 트리플 트라이어드가 아직 해금되지 않았습니다.",
        ["[Saucy] {0}'s Triple Triad isn't unlocked yet — complete one of: {1}."] = "[Saucy] {0}의 트리플 트라이어드가 아직 해금되지 않았습니다. 다음 중 하나를 완료하세요: {1}.",
        ["[Saucy] Could not verify Triple Triad unlock for {0}."] = "[Saucy] {0}의 트리플 트라이어드 해금 여부를 확인할 수 없습니다.",
        ["[Saucy] Triple Triad is not available with {0} (unlocked yet?). Aborting."] = "[Saucy] {0}와(과) 트리플 트라이어드를 할 수 없습니다(해금 여부 확인). 중단합니다.",
        ["this NPC"] = "이 NPC",
        ["quest #{0}"] = "퀘스트 #{0}",
        [", "] = ", ",
        ["\"{0}\""] = "\"{0}\"",
        ["[Saucy] Start the GATE runner in the Gold Saucer with MappingTheRealm installed."] = "[Saucy] MappingTheRealm을 설치한 상태로 골드 소서에서 GATE 자동 진행을 시작하세요.",
        ["[Saucy] Stop the other game automation before starting the GATE runner."] = "[Saucy] GATE 자동 진행을 시작하기 전에 다른 게임 자동화를 중지하세요.",
        ["[Saucy] Enable Air Force One or automatic movement for an enabled GATE before starting."] = "[Saucy] 시작하기 전에 에어포스 원을 켜거나, 켜 둔 GATE의 자동 이동을 활성화하세요.",
        ["[Saucy] GATE runner started."] = "[Saucy] GATE 자동 진행을 시작했습니다.",
        ["[Saucy] GATE runner stopped."] = "[Saucy] GATE 자동 진행을 중지했습니다.",
        ["[Saucy] GATE runner timed out during a game. Stopping."] = "[Saucy] 게임 중 GATE 자동 진행 시간이 초과되어 중지합니다.",
        ["[Saucy] Could not enter this GATE. Waiting for the next one."] = "[Saucy] 이번 GATE에 참가하지 못했습니다. 다음 GATE를 기다립니다.",
        ["[Saucy] {0} GATE is starting. Travelling there after the current round."] = "[Saucy] {0} GATE가 시작됩니다. 현재 라운드가 끝나면 이동합니다.",
        ["[Saucy] Keybound Brawler played {0} matches. Auto-queue disabled."] = "[Saucy] Keybound Brawler를 {0}회 플레이했습니다. 자동 대기열 등록을 껐습니다.",
        ["[Saucy] MGC cap reached. Keybound Brawler auto-queue disabled."] = "[Saucy] MGC 상한에 도달해 Keybound Brawler 자동 대기열 등록을 껐습니다.",
        ["[Saucy] {0} entry is open for {1} minutes. {2}."] = "[Saucy] {0} 참가 접수가 {1}분 동안 열립니다. {2}.",
        ["Disabled {0} to enable {1}."] = "{1}을(를) 켜기 위해 {0}을(를) 껐습니다.",
        ["Disabled {0} and {1} to enable {2}."] = "{2}을(를) 켜기 위해 {0}, {1}을(를) 껐습니다.",
    };
}
