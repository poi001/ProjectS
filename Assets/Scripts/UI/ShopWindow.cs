using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 상점 창 (임시 그레이박스, GDD 11.4). 아웃게임 UI(OutGameUI 프리팹)에 중첩해 둔다.
// 파는 물건의 종류를 가리지 않는다. 상점 에셋(ShopCatalogSO)에 든 물건(ShopItemSO)을 그대로 목록으로 보여 주므로,
// 룬·물약·장비 등 어떤 상점이든 이 창 하나로 연다. 물건이 무엇을 주는지는 물건 데이터가 정한다. (ShopItemSO.Grant)
//  - ShopOpenRequestedEvent(상점 NPC가 발행)를 받으면 목록을 채우고 연다. 왼쪽이 물건 목록, 오른쪽이 고른 물건의 상세 정보다.
//  - ↑/↓로 줄을 옮기고 공격 입력(또는 마우스 클릭)으로 산다. 취소 입력(점프키)이나 ESC로 닫는다.
//  - 살 때 플레이어 정보(PlayerProfile)의 골드에서 가격을 빼고 물건을 넣는다. 골드가 모자라거나 이미 가진 물건이면 사지 못하고 알림 글이 뜬다.
//  - 선택 유지·확정·취소·등장 연출은 부모 UISelectionWindow가 맡는다. 열린 동안 게임을 일시정지한다. (UIWindow의 Pauses Game)
public class ShopWindow : UISelectionWindow
{
    // 문구에서 값이 들어갈 자리
    private const string ValuePlaceholder = "{0}";

    [Header("목록")]
    [Tooltip("물건 줄을 담는 오브젝트입니다. VerticalLayoutGroup이 있는 스크롤 목록의 Content를 연결합니다. 줄은 실행 중에 물건 수만큼 이 아래에 만들어집니다.")]
    [SerializeField] private RectTransform _listContent;
    [Tooltip("물건 줄로 만들 프리팹입니다.")]
    [SerializeField] private ShopItemRow _rowPrefab;
    [Tooltip("물건 목록의 스크롤 목록입니다. 방향키로 고른 줄이 화면 밖이면 보이는 곳까지 밉니다. 비워 두면 밀지 않습니다.")]
    [SerializeField] private ScrollRect _scrollRect;

    [Header("표시")]
    [Tooltip("상점 이름 글자입니다. 상점 에셋의 Shop Name이 들어갑니다.")]
    [SerializeField] private TMP_Text _titleText;
    [Tooltip("가진 골드를 보여 주는 글자입니다.")]
    [SerializeField] private TMP_Text _goldText;
    [Tooltip("고른 물건의 상세 정보를 보여 주는 패널입니다.")]
    [SerializeField] private UIItemDetailPanel _detailPanel;
    [Tooltip("구매 결과(구매함, 골드 부족 등)를 알리는 알림 글입니다.")]
    [SerializeField] private UINoticeText _notice;

    [Header("문구")]
    [Tooltip("가진 골드 문구입니다. {0} 자리에 골드가 들어갑니다.")]
    [SerializeField] private string _goldFormat = "골드 {0}";
    [Tooltip("상세 정보의 가격 문구입니다. {0} 자리에 가격이 들어갑니다.")]
    [SerializeField] private string _priceFormat = "가격 {0}";
    [Tooltip("상세 정보에서 물건 종류 태그의 배경색입니다.")]
    [SerializeField] private Color _typeTagColor = new Color(0.35f, 0.35f, 0.35f, 1f);
    [Tooltip("살 수 있는 물건을 골랐을 때의 조작 안내입니다.")]
    [SerializeField] private string _buyActionText = "공격키: 구매";
    [Tooltip("이미 가진 물건을 골랐을 때의 조작 안내입니다.")]
    [SerializeField] private string _ownedActionText = "이미 구매한 물건입니다";
    [Tooltip("물건을 샀을 때의 알림 글입니다.")]
    [SerializeField] private string _purchasedMessage = "구매했습니다.";
    [Tooltip("골드가 모자라 사지 못했을 때의 알림 글입니다.")]
    [SerializeField] private string _notEnoughGoldMessage = "골드가 부족합니다.";
    [Tooltip("이미 가진 물건을 사려고 했을 때의 알림 글입니다.")]
    [SerializeField] private string _alreadyOwnedMessage = "이미 구매한 물건입니다.";

    private readonly List<ShopItemRow> _rows = new List<ShopItemRow>();
    // 지금 보여 주고 있는(물건이 채워진) 줄 수
    private int _visibleRowCount;

    private void OnEnable()
    {
        EventBus<ShopOpenRequestedEvent>.Subscribe(OnShopOpenRequested);

        for (int i = 0; i < _rows.Count; i++)
        {
            SetRowSubscribed(_rows[i], true);
        }
    }

    protected override void OnDisable()
    {
        EventBus<ShopOpenRequestedEvent>.Unsubscribe(OnShopOpenRequested);

        for (int i = 0; i < _rows.Count; i++)
        {
            SetRowSubscribed(_rows[i], false);
        }

        base.OnDisable();
    }

    // 상점의 물건으로 목록을 채우고 창을 연다. 이미 열려 있거나 다른 창이 게임을 멈춘 동안에는 무시한다.
    public void Show(ShopCatalogSO catalog)
    {
        if (IsOpen || catalog == null)
        {
            return;
        }

        // 일시정지가 겹치면 먼저 닫힌 창이 일시정지를 풀어 버리므로 열지 않는다.
        if (GameManager.HasInstance && GameManager.Instance.IsPaused)
        {
            return;
        }

        if (_titleText != null)
        {
            _titleText.text = catalog.ShopName;
        }

        BuildRows(catalog);
        RefreshGold();
        ClearNotice();
        Open();
        Select(_visibleRowCount > 0 ? _rows[0].gameObject : null);
        RefreshDetail();
    }

    protected override void OnSelectionChanged(GameObject selected)
    {
        ClearNotice();
        RefreshDetail();

        if (selected != null)
        {
            UIScroll.EnsureVisible(_scrollRect, (RectTransform)selected.transform);
        }
    }

    private void OnShopOpenRequested(ShopOpenRequestedEvent requestedEvent)
    {
        Show(requestedEvent.Catalog);
    }

    // 줄을 눌렀을 때: 그 물건을 산다. 이미 가졌거나 골드가 모자라면 사지 않고 이유를 알린다.
    private void OnRowClicked(UISelectableCell clicked)
    {
        if (!IsOpen || !(clicked is ShopItemRow row) || row.Item == null)
        {
            return;
        }

        PlayerProfile profile = PlayerProfile.Current;
        ShopItemSO item = row.Item;

        if (item.IsOwned(profile))
        {
            ShowNotice(_alreadyOwnedMessage, true);
            return;
        }

        if (!profile.TrySpendGold(item.Price))
        {
            ShowNotice(_notEnoughGoldMessage, true);
            return;
        }

        item.Grant(profile);
        RefreshGold();

        // 같은 것을 주는 다른 줄도 함께 "구매함"으로 바뀌도록 모든 줄을 다시 확인한다.
        for (int i = 0; i < _visibleRowCount; i++)
        {
            _rows[i].SetOwned(_rows[i].Item.IsOwned(profile));
        }

        row.PlayPunch();
        ShowNotice(_purchasedMessage, false);
        RefreshDetail();
    }

    // 상점의 물건 수만큼 줄을 채운다. 줄이 모자라면 더 만들고, 남는 줄은 숨긴다. 비어 있는 물건 칸은 건너뛴다.
    private void BuildRows(ShopCatalogSO catalog)
    {
        PlayerProfile profile = PlayerProfile.Current;
        IReadOnlyList<ShopItemSO> items = catalog.Items;
        _visibleRowCount = 0;

        for (int i = 0; i < items.Count; i++)
        {
            ShopItemSO item = items[i];

            if (item == null)
            {
                continue;
            }

            ShopItemRow row = GetOrCreateRow(_visibleRowCount);

            if (row == null)
            {
                break;
            }

            row.gameObject.SetActive(true);
            row.Setup(item, item.IsOwned(profile));
            _visibleRowCount++;
        }

        for (int i = _visibleRowCount; i < _rows.Count; i++)
        {
            _rows[i].gameObject.SetActive(false);
        }

        // 지난번에 밀어 둔 위치가 남지 않도록 목록을 맨 위로 되돌린다.
        if (_listContent != null)
        {
            _listContent.anchoredPosition = Vector2.zero;
        }
    }

    private ShopItemRow GetOrCreateRow(int index)
    {
        if (index < _rows.Count)
        {
            return _rows[index];
        }

        if (_rowPrefab == null || _listContent == null)
        {
            return null;
        }

        ShopItemRow row = Instantiate(_rowPrefab, _listContent);
        _rows.Add(row);

        if (isActiveAndEnabled)
        {
            SetRowSubscribed(row, true);
        }

        return row;
    }

    // 지금 선택된 줄의 물건으로 상세 정보를 채운다. 선택된 줄이 없으면 비운다.
    private void RefreshDetail()
    {
        if (_detailPanel == null)
        {
            return;
        }

        if (Selected == null || !Selected.TryGetComponent(out ShopItemRow row) || row.Item == null)
        {
            _detailPanel.Clear();
            return;
        }

        ShopItemSO item = row.Item;
        string action = item.IsOwned(PlayerProfile.Current) ? _ownedActionText : _buyActionText;
        _detailPanel.Show(item, item.TypeLabel, _typeTagColor, FillFormat(_priceFormat, item.Price.ToString()), action);
    }

    private void RefreshGold()
    {
        if (_goldText != null)
        {
            _goldText.text = FillFormat(_goldFormat, PlayerProfile.Current.Gold.ToString());
        }
    }

    private void SetRowSubscribed(ShopItemRow row, bool isSubscribed)
    {
        if (row == null)
        {
            return;
        }

        row.Clicked -= OnRowClicked;

        if (isSubscribed)
        {
            row.Clicked += OnRowClicked;
        }
    }

    private void ShowNotice(string message, bool shakes)
    {
        if (_notice != null)
        {
            _notice.Show(message, shakes);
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
    private static string FillFormat(string format, string value)
    {
        return format.Replace(ValuePlaceholder, value);
    }
}
