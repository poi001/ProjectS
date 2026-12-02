using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 장착한 룬과 소지 중인 룬을 보여 주고 장착을 바꾸는 창 (임시 그레이박스, GDD 5.3). 아웃게임 UI(OutGameUI 프리팹)에 중첩해 둔다.
//  - 왼쪽: 장착 칸(액티브 1칸, 패시브는 장착 한도만큼) / 가운데: 소지 중이지만 장착하지 않은 룬 / 오른쪽: 고른 룬의 상세 정보
//  - Toggle Action(기본 Tab)으로 열고 닫는다. 취소 입력(점프키)이나 ESC로도 닫는다. 다른 창이 게임을 멈춘 동안에는 열리지 않는다.
//  - 방향키로 칸을 옮기고 공격 입력(또는 마우스 클릭)으로 확정한다. 소지 칸의 룬은 장착되고, 장착 칸의 룬은 해제된다.
//    액티브 룬은 하나뿐이라 이미 장착한 룬이 있으면 바뀐다. 패시브 칸이 가득 차 있으면 장착되지 않고 알림 글이 뜬다.
//  - 선택 유지·확정·취소·등장 연출은 부모 UISelectionWindow가 맡는다. 열린 동안 게임을 일시정지한다. (UIWindow의 Pauses Game)
//  - 장착 정보는 플레이어 정보(PlayerProfile)에 바로 넣는다. 창을 닫을 때 바뀐 것이 있으면 RuneEquipmentChangedEvent를 발행해 플레이어가 바로 적용하게 한다.
// 전투 도중의 룬 교체는 기획 미정(GDD 9장)이라 이 창은 전투 UI에 넣지 않는다.
public class RuneInventoryWindow : UISelectionWindow
{
    // 문구에서 값이 들어갈 자리
    private const string FirstPlaceholder = "{0}";
    private const string SecondPlaceholder = "{1}";

    [Header("열고 닫기")]
    [Tooltip("창을 열고 닫는 입력입니다. 기본은 PlayerInputActions의 Player/RuneMenu(Tab)입니다. 비워 두면 키로는 열 수 없습니다.")]
    [SerializeField] private InputActionReference _toggleAction;

    [Header("장착 칸")]
    [Tooltip("장착한 액티브 룬을 보여 주는 칸입니다. (1칸 고정)")]
    [SerializeField] private UIItemCell _activeCell;
    [Tooltip("장착한 패시브 룬을 보여 주는 칸입니다. 최대 한도만큼 미리 배치해 두고 순서대로 연결합니다. 장착 한도보다 많은 칸은 숨깁니다.")]
    [SerializeField] private UIItemCell[] _passiveCells = new UIItemCell[0];
    [Tooltip("패시브 룬 장착 한도(Passive Rune Limit)를 읽을 플레이어 스탯 데이터입니다. 비워 두면 배치한 패시브 칸 수를 한도로 씁니다.")]
    [SerializeField] private PlayerStatsSO _playerStats;

    [Header("소지 칸")]
    [Tooltip("소지 칸을 담는 오브젝트입니다. GridLayoutGroup이 있는 스크롤 목록의 Content를 연결합니다. 칸은 실행 중에 필요한 만큼 이 아래에 만들어집니다.")]
    [SerializeField] private RectTransform _ownedContent;
    [Tooltip("소지 칸으로 만들 칸 프리팹입니다.")]
    [SerializeField] private UIItemCell _ownedCellPrefab;
    [Tooltip("소지 칸의 한 줄 칸 수입니다. Content의 GridLayoutGroup에 정한 열 수와 같게 둡니다.")]
    [SerializeField, Min(1)] private int _ownedColumns = 5;
    [Tooltip("룬이 적어도 항상 보여 주는 최소 줄 수입니다. 룬이 이보다 많으면 줄이 늘어나고 목록이 스크롤됩니다.")]
    [SerializeField, Min(1)] private int _minOwnedRows = 3;
    [Tooltip("소지 칸의 스크롤 목록입니다. 방향키로 고른 칸이 화면 밖이면 보이는 곳까지 밉니다. 비워 두면 밀지 않습니다.")]
    [SerializeField] private ScrollRect _ownedScrollRect;

    [Header("표시")]
    [Tooltip("고른 룬의 상세 정보를 보여 주는 패널입니다.")]
    [SerializeField] private UIItemDetailPanel _detailPanel;
    [Tooltip("장착할 수 없을 때 이유를 알리는 알림 글입니다.")]
    [SerializeField] private UINoticeText _notice;
    [Tooltip("장착한 패시브 룬 수를 보여 주는 글자입니다.")]
    [SerializeField] private TMP_Text _passiveCountText;
    [Tooltip("패시브 룬 수 문구입니다. {0} 자리에 장착한 수, {1} 자리에 장착 한도가 들어갑니다.")]
    [SerializeField] private string _passiveCountFormat = "패시브 {0} / {1}";

    [Header("문구")]
    [Tooltip("갈래(공격·방어·보조)마다 상세 정보의 태그에 표시할 문구와 색입니다.")]
    [SerializeField] private RuneCategoryStyle _categoryStyle = new RuneCategoryStyle();
    [Tooltip("액티브 룬의 상세 정보 문구입니다. {0} 자리에 재사용 대기시간(초), {1} 자리에 소모 기력이 들어갑니다.")]
    [SerializeField, TextArea(1, 3)] private string _activeInfoFormat = "액티브\n재사용 대기시간 {0}초 · 기력 {1}";
    [Tooltip("패시브 룬의 상세 정보 문구입니다.")]
    [SerializeField] private string _passiveInfoText = "패시브";
    [Tooltip("소지 칸의 룬을 골랐을 때의 조작 안내입니다. (장착)")]
    [SerializeField] private string _equipActionText = "공격키: 장착";
    [Tooltip("소지 칸의 액티브 룬을 골랐는데 이미 다른 액티브 룬을 장착하고 있을 때의 조작 안내입니다. (교체)")]
    [SerializeField] private string _swapActionText = "공격키: 교체";
    [Tooltip("장착 칸의 룬을 골랐을 때의 조작 안내입니다. (해제)")]
    [SerializeField] private string _unequipActionText = "공격키: 해제";
    [Tooltip("패시브 칸이 가득 차 장착하지 못했을 때의 알림 글입니다.")]
    [SerializeField] private string _passiveFullMessage = "패시브 칸이 가득 찼습니다. 먼저 하나를 해제하세요.";

    private readonly List<UIItemCell> _ownedCells = new List<UIItemCell>();
    // 지금 보여 주고 있는(켜져 있는) 소지 칸 수
    private int _visibleOwnedCellCount;
    // 창이 열려 있는 동안 장착을 바꿨는지 여부. 닫을 때 한 번 알린다.
    private bool _isEquipmentChanged;

    // 패시브 룬 장착 한도. 배치한 칸 수를 넘지 않는다.
    private int PassiveLimit => _playerStats != null ? Mathf.Min(_playerStats.PassiveRuneLimit, _passiveCells.Length) : _passiveCells.Length;

    private void OnEnable()
    {
        UIInputActions.Acquire(_toggleAction);
        SetCellSubscribed(_activeCell, true);

        for (int i = 0; i < _passiveCells.Length; i++)
        {
            SetCellSubscribed(_passiveCells[i], true);
        }

        for (int i = 0; i < _ownedCells.Count; i++)
        {
            SetCellSubscribed(_ownedCells[i], true);
        }
    }

    protected override void OnDisable()
    {
        UIInputActions.Release(_toggleAction);
        SetCellSubscribed(_activeCell, false);

        for (int i = 0; i < _passiveCells.Length; i++)
        {
            SetCellSubscribed(_passiveCells[i], false);
        }

        for (int i = 0; i < _ownedCells.Count; i++)
        {
            SetCellSubscribed(_ownedCells[i], false);
        }

        base.OnDisable();
    }

    protected override void Update()
    {
        base.Update();

        if (!UIInputActions.WasPressedThisFrame(_toggleAction))
        {
            return;
        }

        if (IsOpen)
        {
            Close();
            return;
        }

        // 다른 창이 게임을 멈춘 동안에는 열지 않는다. (일시정지가 겹치면 먼저 닫힌 창이 일시정지를 풀어 버린다)
        if (GameManager.HasInstance && GameManager.Instance.IsPaused)
        {
            return;
        }

        Show();
    }

    // 플레이어 정보의 룬으로 칸을 채우고 창을 연다. 이미 열려 있으면 무시한다.
    public void Show()
    {
        if (IsOpen)
        {
            return;
        }

        _isEquipmentChanged = false;
        ClearNotice();
        Refresh();
        Open();
        Select(GetInitialSelection());
        RefreshDetail();
    }

    protected override void OnSelectionChanged(GameObject selected)
    {
        ClearNotice();
        RefreshDetail();

        // 소지 칸으로 옮겨 왔으면 그 칸이 보이는 곳까지 목록을 민다.
        if (selected != null && selected.transform.parent == _ownedContent)
        {
            UIScroll.EnsureVisible(_ownedScrollRect, (RectTransform)selected.transform);
        }
    }

    protected override void OnClosed()
    {
        base.OnClosed();

        if (!_isEquipmentChanged)
        {
            return;
        }

        _isEquipmentChanged = false;

        // 창이 꺼지면서(씬 전환 등) 닫힌 경우에는 알리지 않는다. 플레이어도 함께 정리되는 중일 수 있고, 다음 씬에서 새 장착 정보로 다시 만들어진다.
        if (isActiveAndEnabled)
        {
            EventBus<RuneEquipmentChangedEvent>.Publish(new RuneEquipmentChangedEvent());
        }
    }

    // 칸을 눌렀을 때: 소지 칸의 룬은 장착하고, 장착 칸의 룬은 해제한다. 빈 칸은 아무 일도 없다.
    private void OnCellClicked(UISelectableCell clicked)
    {
        if (!IsOpen || !(clicked is UIItemCell cell) || !(cell.Item is RuneDataSO rune))
        {
            return;
        }

        PlayerProfile profile = PlayerProfile.Current;
        bool isChanged;

        if (cell == _activeCell)
        {
            profile.EquipActiveRune(null);
            isChanged = true;
        }
        else if (IsPassiveCell(cell))
        {
            isChanged = profile.UnequipPassiveRune(rune as PassiveRuneDataSO);
        }
        else
        {
            isChanged = TryEquip(profile, rune);
        }

        if (!isChanged)
        {
            return;
        }

        _isEquipmentChanged = true;
        ClearNotice();
        Refresh();

        // 룬이 옮겨 간 칸을 튕겨 어디로 갔는지 보여 준다.
        UIItemCell movedCell = FindCell(rune);

        if (movedCell != null)
        {
            movedCell.PlayPunch();
        }

        // 누른 칸이 비었으면 같은 묶음의 마지막 룬으로 선택을 옮겨, 연달아 누르기 쉽게 한다.
        if (cell.IsEmpty)
        {
            UIItemCell fallback = cell == _activeCell ? null : GetLastFilledCell(IsPassiveCell(cell));

            if (fallback != null)
            {
                Select(fallback.gameObject);
            }
        }

        RefreshDetail();
    }

    // 소지 칸의 룬을 장착한다. 패시브 칸이 가득 차 있으면 장착하지 않고 알림 글을 띄운다.
    private bool TryEquip(PlayerProfile profile, RuneDataSO rune)
    {
        if (rune is ActiveRuneDataSO activeRune)
        {
            profile.EquipActiveRune(activeRune);
            return true;
        }

        if (rune is PassiveRuneDataSO passiveRune)
        {
            if (profile.TryEquipPassiveRune(passiveRune, PassiveLimit))
            {
                return true;
            }

            if (_notice != null)
            {
                _notice.Show(_passiveFullMessage, true);
            }
        }

        return false;
    }

    // 플레이어 정보에 맞춰 모든 칸을 다시 채운다.
    private void Refresh()
    {
        PlayerProfile profile = PlayerProfile.Current;

        if (_activeCell != null)
        {
            _activeCell.SetItem(profile.EquippedActiveRune);
        }

        IReadOnlyList<PassiveRuneDataSO> passiveRunes = profile.EquippedPassiveRunes;
        int passiveLimit = PassiveLimit;

        for (int i = 0; i < _passiveCells.Length; i++)
        {
            UIItemCell cell = _passiveCells[i];

            if (cell == null)
            {
                continue;
            }

            cell.gameObject.SetActive(i < passiveLimit);
            cell.SetItem(i < passiveRunes.Count ? passiveRunes[i] : null);
        }

        RefreshOwnedCells(profile);

        if (_passiveCountText != null)
        {
            _passiveCountText.text = FillFormat(_passiveCountFormat, passiveRunes.Count.ToString(), passiveLimit.ToString());
        }
    }

    // 소지 칸을 채운다. 장착한 룬은 장착 칸에 있으므로 뺀다. 칸이 모자라면 줄 단위로 더 만든다.
    private void RefreshOwnedCells(PlayerProfile profile)
    {
        IReadOnlyList<RuneDataSO> ownedRunes = profile.OwnedRunes;
        int unequippedCount = 0;

        for (int i = 0; i < ownedRunes.Count; i++)
        {
            if (!profile.IsEquipped(ownedRunes[i]))
            {
                unequippedCount++;
            }
        }

        int rowCount = Mathf.Max(_minOwnedRows, Mathf.CeilToInt(unequippedCount / (float)_ownedColumns));
        _visibleOwnedCellCount = rowCount * _ownedColumns;
        EnsureOwnedCells(_visibleOwnedCellCount);

        int cellIndex = 0;

        for (int i = 0; i < ownedRunes.Count && cellIndex < _ownedCells.Count; i++)
        {
            if (!profile.IsEquipped(ownedRunes[i]))
            {
                _ownedCells[cellIndex].SetItem(ownedRunes[i]);
                cellIndex++;
            }
        }

        for (int i = cellIndex; i < _ownedCells.Count; i++)
        {
            _ownedCells[i].Clear();
        }

        for (int i = 0; i < _ownedCells.Count; i++)
        {
            _ownedCells[i].gameObject.SetActive(i < _visibleOwnedCellCount);
        }
    }

    private void EnsureOwnedCells(int count)
    {
        if (_ownedCellPrefab == null || _ownedContent == null)
        {
            return;
        }

        while (_ownedCells.Count < count)
        {
            UIItemCell cell = Instantiate(_ownedCellPrefab, _ownedContent);
            cell.Clear();
            _ownedCells.Add(cell);

            if (isActiveAndEnabled)
            {
                SetCellSubscribed(cell, true);
            }
        }
    }

    // 지금 선택된 칸의 룬으로 상세 정보를 채운다. 빈 칸이면 비운다.
    private void RefreshDetail()
    {
        if (_detailPanel == null)
        {
            return;
        }

        if (Selected == null || !Selected.TryGetComponent(out UIItemCell cell) || !(cell.Item is RuneDataSO rune))
        {
            _detailPanel.Clear();
            return;
        }

        string info = rune is ActiveRuneDataSO activeRune
            ? FillFormat(_activeInfoFormat, activeRune.Cooldown.ToString("0.##"), activeRune.StaminaCost.ToString("0.##"))
            : _passiveInfoText;

        _detailPanel.Show(rune, _categoryStyle.GetLabel(rune.Category), _categoryStyle.GetColor(rune.Category), info, GetActionText(cell, rune));
    }

    private string GetActionText(UIItemCell cell, RuneDataSO rune)
    {
        if (cell == _activeCell || IsPassiveCell(cell))
        {
            return _unequipActionText;
        }

        return rune is ActiveRuneDataSO && PlayerProfile.Current.EquippedActiveRune != null ? _swapActionText : _equipActionText;
    }

    // 창을 열 때 처음 선택할 칸. 소지 중인 룬이 있으면 그 첫 칸, 없으면 액티브 장착 칸이다.
    private GameObject GetInitialSelection()
    {
        if (_ownedCells.Count > 0 && !_ownedCells[0].IsEmpty)
        {
            return _ownedCells[0].gameObject;
        }

        if (_activeCell != null)
        {
            return _activeCell.gameObject;
        }

        return _ownedCells.Count > 0 ? _ownedCells[0].gameObject : null;
    }

    private bool IsPassiveCell(UIItemCell cell)
    {
        for (int i = 0; i < _passiveCells.Length; i++)
        {
            if (_passiveCells[i] == cell)
            {
                return true;
            }
        }

        return false;
    }

    // 룬이 담긴 칸을 찾는다. (장착 칸과 보이는 소지 칸에서) 없으면 null이다.
    private UIItemCell FindCell(RuneDataSO rune)
    {
        if (_activeCell != null && ReferenceEquals(_activeCell.Item, rune))
        {
            return _activeCell;
        }

        for (int i = 0; i < _passiveCells.Length; i++)
        {
            if (_passiveCells[i] != null && ReferenceEquals(_passiveCells[i].Item, rune))
            {
                return _passiveCells[i];
            }
        }

        for (int i = 0; i < _visibleOwnedCellCount && i < _ownedCells.Count; i++)
        {
            if (ReferenceEquals(_ownedCells[i].Item, rune))
            {
                return _ownedCells[i];
            }
        }

        return null;
    }

    // 패시브 장착 칸(isPassive가 true) 또는 소지 칸에서 룬이 담긴 마지막 칸을 찾는다. 없으면 null이다.
    private UIItemCell GetLastFilledCell(bool isPassive)
    {
        if (isPassive)
        {
            for (int i = _passiveCells.Length - 1; i >= 0; i--)
            {
                if (_passiveCells[i] != null && !_passiveCells[i].IsEmpty)
                {
                    return _passiveCells[i];
                }
            }

            return null;
        }

        for (int i = Mathf.Min(_visibleOwnedCellCount, _ownedCells.Count) - 1; i >= 0; i--)
        {
            if (!_ownedCells[i].IsEmpty)
            {
                return _ownedCells[i];
            }
        }

        return null;
    }

    private void SetCellSubscribed(UIItemCell cell, bool isSubscribed)
    {
        if (cell == null)
        {
            return;
        }

        cell.Clicked -= OnCellClicked;

        if (isSubscribed)
        {
            cell.Clicked += OnCellClicked;
        }
    }

    private void ClearNotice()
    {
        if (_notice != null)
        {
            _notice.Clear();
        }
    }

    // 인스펙터에서 문구를 잘못 적어도(자리 표시가 없거나 중괄호가 어긋나도) 예외가 나지 않도록 치환으로 넣는다.
    private static string FillFormat(string format, string first, string second)
    {
        return format.Replace(FirstPlaceholder, first).Replace(SecondPlaceholder, second);
    }
}
