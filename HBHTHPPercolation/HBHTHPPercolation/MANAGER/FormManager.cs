using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HBHTHPPercolation.MANAGER
{
    internal class FormManager
    {
        // 用于缓存所有Form实例的字典
        private Dictionary<Type, Form> _formCache = new Dictionary<Type, Form>();
        // 用于记录当前正在显示的Form
        private Form _currentForm;
        // Panel容器
        private Panel _panelContainer;

        // 构造函数，传入用于承载Form的Panel
        public FormManager(Panel panelContainer)
        {
            _panelContainer = panelContainer;
        }

        public void SwitchToForm<T>() where T : Form, new()
        {
            // 1. 获取或创建目标Form的实例
            Form targetForm = GetOrCreateForm<T>();

            // 2. 如果当前显示的Form就是目标Form，则直接返回，无需操作
            if (_currentForm == targetForm)
            {
                return;
            }

            // 3. 隐藏当前Form并从Panel中移除
            if (_currentForm != null)
            {
                _currentForm.Hide();
                _panelContainer.Controls.Remove(_currentForm);
            }

            // 4. 显示目标Form并添加到Panel中
            targetForm.TopLevel = false; // 必须设置为false才能嵌入Panel
            targetForm.FormBorderStyle = FormBorderStyle.None; // 隐藏边框
            targetForm.Dock = DockStyle.Fill; // 填满整个Panel
            _panelContainer.Controls.Add(targetForm);
            targetForm.Show();

            // 5. 更新当前Form的记录
            _currentForm = targetForm;
        }

        private Form GetOrCreateForm<T>() where T : Form, new()
        {
            Type formType = typeof(T);
            if (!_formCache.ContainsKey(formType))
            {
                // 如果缓存中没有，则创建新实例并加入缓存
                _formCache[formType] = new T();
            }
            return _formCache[formType];
        }

        public void DisposeAllForms()
        {
            foreach (var form in _formCache.Values)
            {
                form.Dispose();
            }
            _formCache.Clear();
        }

    }
}
