using UnityEngine;
using UnityEngine.UI;

// 스크롤 목록(ScrollRect)에서 쓰는 공용 함수. 방향키로 선택을 옮길 때 선택된 칸이 화면 밖에 있으면 보이는 곳까지 목록을 민다.
// (마우스 없이 조작하면 스크롤 휠을 쓸 수 없으므로, 선택을 따라 목록이 움직여야 한다)
public static class UIScroll
{
    // target이 세로로 보이는 영역 안에 들어오도록 목록을 민다. 이미 다 보이면 그대로 둔다. 세로 스크롤만 다룬다.
    public static void EnsureVisible(ScrollRect scrollRect, RectTransform target)
    {
        if (scrollRect == null || target == null || scrollRect.content == null)
        {
            return;
        }

        RectTransform viewport = scrollRect.viewport != null ? scrollRect.viewport : (RectTransform)scrollRect.transform;
        Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, target);
        Rect viewRect = viewport.rect;
        float offset = 0f;

        if (bounds.max.y > viewRect.yMax)
        {
            offset = bounds.max.y - viewRect.yMax;
        }
        else if (bounds.min.y < viewRect.yMin)
        {
            offset = bounds.min.y - viewRect.yMin;
        }

        if (Mathf.Approximately(offset, 0f))
        {
            return;
        }

        // 내용을 위로 밀면(y 증가) 아래쪽 칸이 올라온다. 칸이 아래로 벗어났으면(offset 음수) 내용을 그만큼 위로 민다.
        RectTransform content = scrollRect.content;
        Vector2 position = content.anchoredPosition;
        position.y -= offset;
        content.anchoredPosition = position;
        scrollRect.velocity = Vector2.zero;
    }
}
