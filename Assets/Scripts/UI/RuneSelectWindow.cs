using System.Collections.Generic;
using UnityEngine;

// 보스 처치 후 룬 3개 중 1개를 고르는 창 (임시 그레이박스, GDD 6.6). BattleUI 프리팹에 중첩해 둔다.
//  - RuneSelectionRequestedEvent를 받으면 미리 배치한 패널에 룬을 채우고 연다. 룬보다 많은 패널은 숨긴다.
//  - 마우스로 패널을 누르거나, ←/→로 옮기고 공격 입력으로 고른다. 첫 패널이 선택된 채로 열린다.
//    선택 유지·공격 입력 확정·등장 연출(작게 시작해 커짐)은 부모 UISelectionWindow가 맡는다. Enter로는 고를 수 없다.
//  - 고르면 창을 닫고 RunePickedEvent를 발행한다. 고르지 않고 닫는 방법은 없다. (Cancel Action을 비우고 Closes On Escape를 꺼 둔다)
//  - 열린 동안 게임을 일시정지한다. (UIWindow의 Pauses Game)
// 패널의 기울임·눌림 연출은 RuneChoicePanel이 맡는다.
public class RuneSelectWindow : UISelectionWindow
{
    [Header("패널")]
    [Tooltip("룬을 채울 패널입니다. 최대 선택지 수(3개)만큼 미리 배치해 두고, 왼쪽부터 순서대로 연결합니다.")]
    [SerializeField] private RuneChoicePanel[] _panels = new RuneChoicePanel[0];

    private void OnEnable()
    {
        EventBus<RuneSelectionRequestedEvent>.Subscribe(OnRuneSelectionRequested);

        for (int i = 0; i < _panels.Length; i++)
        {
            if (_panels[i] != null)
            {
                _panels[i].PickStarted += OnPanelPickStarted;
                _panels[i].Picked += OnPanelPicked;
            }
        }
    }

    protected override void OnDisable()
    {
        EventBus<RuneSelectionRequestedEvent>.Unsubscribe(OnRuneSelectionRequested);

        for (int i = 0; i < _panels.Length; i++)
        {
            if (_panels[i] != null)
            {
                _panels[i].PickStarted -= OnPanelPickStarted;
                _panels[i].Picked -= OnPanelPicked;
            }
        }

        base.OnDisable();
    }

    // 룬을 패널에 채우고 창을 연다. 이미 열려 있으면 무시한다.
    public void Show(IReadOnlyList<PassiveRuneDataSO> runes)
    {
        if (IsOpen || !HasAnyRune(runes))
        {
            if (!IsOpen)
            {
                Debug.LogWarning("[RuneSelectWindow] 보여 줄 룬이 없어 룬 선택 창을 열지 않습니다.", this);
            }

            return;
        }

        GameObject firstButton = null;

        for (int i = 0; i < _panels.Length; i++)
        {
            RuneChoicePanel panel = _panels[i];

            if (panel == null)
            {
                continue;
            }

            bool hasRune = i < runes.Count && runes[i] != null;
            panel.gameObject.SetActive(hasRune);

            if (!hasRune)
            {
                continue;
            }

            panel.Setup(runes[i]);

            if (firstButton == null && panel.Button != null)
            {
                firstButton = panel.Button.gameObject;
            }
        }

        Open();
        Select(firstButton);
    }

    // 선택할 수 있는 것은 켜져 있는 패널의 버튼뿐이다.
    protected override bool IsSelectableTarget(GameObject target)
    {
        if (target == null)
        {
            return false;
        }

        for (int i = 0; i < _panels.Length; i++)
        {
            RuneChoicePanel panel = _panels[i];

            if (panel != null && panel.gameObject.activeInHierarchy && panel.Button != null && panel.Button.gameObject == target)
            {
                return true;
            }
        }

        return false;
    }

    private void OnRuneSelectionRequested(RuneSelectionRequestedEvent requestedEvent)
    {
        Show(requestedEvent.Runes);
    }

    // 한 패널의 확정 연출이 시작되면 모든 패널의 입력을 잠그고 선택을 그 패널에 묶어, 연출이 끝나기 전에 다른 패널을 눌러도 반응하지 않게 한다.
    // 패널의 잠금은 창이 닫혀 패널이 꺼질 때(RuneChoicePanel.ResetEffects) 풀리고, 선택 묶음은 창이 닫힐 때 풀린다.
    private void OnPanelPickStarted(RuneChoicePanel pickedPanel)
    {
        if (!IsOpen)
        {
            return;
        }

        for (int i = 0; i < _panels.Length; i++)
        {
            if (_panels[i] != null)
            {
                _panels[i].SetInputLocked(true);
            }
        }

        LockSelection(pickedPanel.Button != null ? pickedPanel.Button.gameObject : null);
    }

    private void OnPanelPicked(PassiveRuneDataSO rune)
    {
        if (!IsOpen)
        {
            return;
        }

        // 일시정지를 먼저 풀고 알린다. (받는 쪽이 평소 상태에서 처리하도록)
        Close();
        EventBus<RunePickedEvent>.Publish(new RunePickedEvent(rune));
    }

    private bool HasAnyRune(IReadOnlyList<PassiveRuneDataSO> runes)
    {
        if (runes == null)
        {
            return false;
        }

        int count = Mathf.Min(runes.Count, _panels.Length);

        for (int i = 0; i < count; i++)
        {
            if (runes[i] != null && _panels[i] != null)
            {
                return true;
            }
        }

        return false;
    }
}
