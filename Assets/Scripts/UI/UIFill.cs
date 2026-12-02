using UnityEngine;
using UnityEngine.UI;

// 게이지·덮개 Image를 비율(0~1)만큼 채우는 공용 함수. 체력바, 기력바, 패턴 게이지, 룬 슬롯의 재사용 대기 덮개가 함께 쓴다.
// 스프라이트 없이도 동작하도록, Image가 스프라이트가 있는 Filled 타입이면 fillAmount를,
// 그 외에는 RectTransform의 앵커로 채움 비율을 표현한다. (가로는 anchorMax.x, 세로는 anchorMax.y. anchorMin은 0이라 왼쪽·아래에서부터 채운다)
// 매 프레임 호출해도 GC 할당이 없다.
public static class UIFill
{
    // 왼쪽에서 오른쪽으로 채운다. image가 null이면 아무것도 하지 않는다.
    public static void SetHorizontal(Image image, float ratio)
    {
        if (image == null || TrySetFillAmount(image, ratio))
        {
            return;
        }

        RectTransform rectTransform = image.rectTransform;
        Vector2 anchorMax = rectTransform.anchorMax;
        anchorMax.x = ratio;
        rectTransform.anchorMax = anchorMax;
    }

    // 아래에서 위로 채운다. Filled 타입이면 Fill Method를 Vertical, Origin을 Bottom으로 설정해 둔다. image가 null이면 아무것도 하지 않는다.
    public static void SetVertical(Image image, float ratio)
    {
        if (image == null || TrySetFillAmount(image, ratio))
        {
            return;
        }

        RectTransform rectTransform = image.rectTransform;
        Vector2 anchorMax = rectTransform.anchorMax;
        anchorMax.y = ratio;
        rectTransform.anchorMax = anchorMax;
    }

    private static bool TrySetFillAmount(Image image, float ratio)
    {
        if (image.type != Image.Type.Filled || image.sprite == null)
        {
            return false;
        }

        image.fillAmount = ratio;
        return true;
    }
}
