using UnityEngine;

namespace KaminokoKeyViewer.Component
{
    public class scrKaminokoKeyViewer : MonoBehaviour
    {
        public RectTransform sizeTransform;
        public RectTransform locationTransform;
        public AsyncImage Table;
        public AsyncImage leftHand;
        public AsyncImage rightHand;
        public AsyncImage leftLeg;
        public AsyncImage rightLeg;
        public AsyncImage Kaminoko;
        public AsyncImage KaminokoSmash;
        public AsyncImage KaminokoClear;
        public AsyncImage FeetKeyboard;
        public Key[] keys;
        public Key[] fKeys;
        public bool isSmashing;
        public bool winkOn;
        public bool gameResult;
        private bool _isNervous;
        public bool isNervous 
        { 
            get 
            {
                return _isNervous;
            }
            set
            {
                _isNervous = value;
                //Kaminoko.image.sprite = value ? KaminokoBundleManager.Instance.KaminokoNervous : KaminokoBundleManager.Instance.KaminokoIdle;
            }
        }
    }
}