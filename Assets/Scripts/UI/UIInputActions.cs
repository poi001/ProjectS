using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// UI가 프로젝트의 입력 에셋(PlayerInputActions.inputactions)에 있는 액션을 직접 읽을 때 쓰는 공용 함수.
// (예: 창의 확정 = 플레이어의 공격 입력 Player/Attack. 키가 아니라 액션으로 받아야 키 바인딩을 바꿨을 때 함께 바뀐다)
// 에셋의 액션은 기본으로 꺼져 있어 쓰는 동안 켜야 하는데, 여러 창이 같은 액션을 함께 쓰므로 쓰는 곳의 수를 세어
// 처음 쓰기 시작할 때 켜고 마지막으로 쓰기를 마칠 때 끈다. (한 창이 닫히며 다른 창이 쓰는 액션을 꺼 버리지 않게 한다)
// 플레이어는 같은 에셋을 복사한 자기 인스턴스(PlayerInputHandler)를 쓰므로 여기서 켜고 꺼도 플레이어 입력에는 영향이 없다.
public static class UIInputActions
{
    private static readonly Dictionary<InputAction, int> _useCounts = new Dictionary<InputAction, int>();

    // 액션을 쓰기 시작한다. Release와 반드시 짝을 맞춘다. reference가 비어 있으면 아무것도 하지 않는다.
    public static void Acquire(InputActionReference reference)
    {
        InputAction action = GetAction(reference);

        if (action == null)
        {
            return;
        }

        _useCounts.TryGetValue(action, out int count);
        _useCounts[action] = count + 1;

        if (count == 0)
        {
            action.Enable();
        }
    }

    // 액션 쓰기를 마친다. 쓰는 곳이 더 없으면 액션을 끈다.
    public static void Release(InputActionReference reference)
    {
        InputAction action = GetAction(reference);

        if (action == null || !_useCounts.TryGetValue(action, out int count))
        {
            return;
        }

        if (count > 1)
        {
            _useCounts[action] = count - 1;
            return;
        }

        _useCounts.Remove(action);
        action.Disable();
    }

    // 이번 프레임에 액션이 눌렸는지 여부. reference가 비어 있으면 false다.
    public static bool WasPressedThisFrame(InputActionReference reference)
    {
        InputAction action = GetAction(reference);
        return action != null && action.WasPressedThisFrame();
    }

    private static InputAction GetAction(InputActionReference reference)
    {
        return reference != null ? reference.action : null;
    }

    // 에디터에서 도메인 리로드를 끄고 플레이해도 이전 플레이의 사용 수가 남지 않게 한다.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetUseCounts()
    {
        foreach (KeyValuePair<InputAction, int> pair in _useCounts)
        {
            pair.Key.Disable();
        }

        _useCounts.Clear();
    }
}
