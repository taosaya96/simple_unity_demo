using UnityEngine;
using UnityEngine.UI;

namespace GameDemo
{
    public sealed class Test : UIView
    {
        #region PrefabBinder Auto Generated Code
        private PrefabBinder binder;
        public Image MASK_Image { get; private set; }
        public RectTransform Content_RecTrans { get; private set; }
        private void InitComponent()
        {
            binder = GetComponent<PrefabBinder>();
            binder.Init();
            MASK_Image = binder.GetObj<Image>("MASK_Image");
            Content_RecTrans = binder.GetObj<RectTransform>("Content_RecTrans");
        }
        #endregion PrefabBinder Auto Generated Code

        protected override void OnCreate()
        {
            InitComponent();
            // 绑定一次性按钮事件。
        }

        protected override void OnOpen(object data) => RefreshView(data);
        protected override void OnRefresh(object data) => RefreshView(data);

        private void RefreshView(object data)
        {
            // 更新界面内容。
        }

        protected override void OnClose()
        {
            // 清理本次打开产生的监听和任务。
        }
    }
}
