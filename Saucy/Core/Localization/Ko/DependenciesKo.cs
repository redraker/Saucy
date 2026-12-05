using System.Collections.Generic;

namespace Saucy.Localization;

/// <summary>Korean entries, mirroring DependenciesZh.</summary>
internal static class DependenciesKo
{
    public static readonly Dictionary<string, string> Entries = new()
    {
        ["Stops queuing new games while Duty Finder is ready."] = "임무 찾기 입장 준비 중에는 새 게임을 등록하지 않습니다.",
        ["Stop when MGP reaches"] = "MGP가 다음에 도달하면 중지",
        ["Take a break"] = "휴식하기",
        ["After playing for a while, pause starting new games for a short break. Current games can still finish."] = "일정 시간 플레이한 뒤 잠시 새 게임 시작을 멈춥니다. 진행 중인 게임은 끝까지 할 수 있습니다.",
        ["Play time before break (minutes)"] = "휴식 전 플레이 시간(분)",
        ["Break length (minutes)"] = "휴식 시간(분)",
        ["On break — {0}:{1} remaining"] = "휴식 중 — {0}:{1} 남음",
        ["Placed bell must be in range"] = "설치된 종이 사용 범위 안에 있어야 합니다",
        ["Pause when retainers are ready (bell nearby)"] = "집사 작업 완료 시 일시 정지 (근처에 종 필요)",
        ["When a placed summoning bell is in range and AutoRetainer reports retainers ready, Saucy finishes the current game, opens the bell, waits for AutoRetainer to finish, then resumes."] = "설치된 집사 호출 종이 범위 안에 있고 AutoRetainer가 집사 작업 완료를 알리면, Saucy는 현재 게임을 마치고 종을 연 뒤 AutoRetainer가 끝날 때까지 기다렸다가 재개합니다.",
        ["Waiting for AutoRetainer…"] = "AutoRetainer 대기 중…",
        ["Retainers ready — finishing current game…"] = "집사 작업 완료 — 현재 게임을 마무리하는 중…",
        ["No placed summoning bell in range."] = "범위 안에 설치된 집사 호출 종이 없습니다.",
        ["Optional plugin for retainer venture automation."] = "집사 조달 자동화를 위한 선택 플러그인입니다.",
        ["Collects and reassigns retainer ventures. Saucy enables it at the bell automatically."] = "집사 조달 결과를 받고 다시 보냅니다. Saucy가 종 앞에서 자동으로 켭니다.",
        ["Installed"] = "설치됨",
        ["Installed but not loaded"] = "설치되었지만 로드되지 않음",
        ["Not installed"] = "설치되지 않음",
        ["Open installer"] = "설치 관리자 열기",
        ["Add repository"] = "저장소 추가",
        ["Add {0} to Custom Plugin Repositories."] = "사용자 지정 플러그인 저장소에 {0}을(를) 추가합니다.",
        ["Install plugin"] = "플러그인 설치",
        ["Install {0} from its plugin repository."] = "플러그인 저장소에서 {0}을(를) 설치합니다.",
        ["[Saucy] {0} repository is already added."] = "[Saucy] {0} 저장소는 이미 추가되어 있습니다.",
        ["[Saucy] Added {0} repository."] = "[Saucy] {0} 저장소를 추가했습니다.",
        ["[Saucy] Installed {0}."] = "[Saucy] {0}을(를) 설치했습니다.",
        ["[Saucy] Could not install {0}. Check the plugin installer for details."] = "[Saucy] {0}을(를) 설치할 수 없습니다. 플러그인 설치 관리자에서 자세한 내용을 확인하세요.",
    };
}
