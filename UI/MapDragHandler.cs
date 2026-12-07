using UnityEngine;
using UnityEngine.EventSystems;
using NorvinskMaps.UI.Components;

namespace NorvinskMaps.UI
{
    public class MapDragHandler : MonoBehaviour, IBeginDragHandler, IEndDragHandler
    {
        public MapView MapView;

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (MapView != null)
                MapView.IsDragging = true;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (MapView == null) return;

            MapView.IsDragging = false;
            if (MapView.RectTransform != null)
                MapView.MainMapPos = MapView.RectTransform.anchoredPosition;
        }
    }
}