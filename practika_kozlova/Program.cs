using PR32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practika_kozlova
{
    static class Program
    {
        private static DateTime _lastActivityTime = DateTime.Now;
        private static Timer _inactivityTimer;
        private static bool _isLocking = false;
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Подключаем глобальный фильтр событий мыши и клавиатуры
            Application.AddMessageFilter(new ActivityMessageFilter());

            // Настраиваем таймер проверки бездействия (проверка каждую секунду)
            _inactivityTimer = new Timer();
            _inactivityTimer.Interval = 1000;
            _inactivityTimer.Tick += InactivityTimer_Tick;
            _inactivityTimer.Start();
            Application.Run(new Главная());
        }
        // Обновление времени последней активности пользователя
        public static void ResetActivityTimer()
        {
            _lastActivityTime = DateTime.Now;
        }

        private static void InactivityTimer_Tick(object sender, EventArgs e)
        {
            if (_isLocking) return;

            // Блокируем только если пользователь уже вошёл в систему (не на форме входа/главной)
            if (DataBaseHelper.CurrentUserRole == 0)
            {
                _lastActivityTime = DateTime.Now;
                return;
            }

            // Не прерываем работу, если открыто модальное окно настройки подключения
            foreach (Form f in Application.OpenForms)
            {
                if (f is ФормаНастройкиПодключения && f.Visible)
                {
                    _lastActivityTime = DateTime.Now;
                    return;
                }
            }

            int timeoutSeconds = DataBaseHelper.InactivityTimeoutSeconds;
            double inactiveSeconds = (DateTime.Now - _lastActivityTime).TotalSeconds;

            if (inactiveSeconds >= timeoutSeconds)
            {
                LockSystem();
            }
        }

        // Блокировка системы и переход на форму авторизации
        private static void LockSystem()
        {
            _isLocking = true;
            try
            {
                DataBaseHelper.ClearCurrentUser();

                // Открываем форму авторизации
                var authForm = new Авторизация();
                authForm.Show();

                // Скрываем или закрываем все остальные открытые формы, кроме главной и новой авторизации
                var formsToClose = new List<Form>();
                foreach (Form form in Application.OpenForms)
                {
                    if (form != authForm && !(form is Главная))
                    {
                        formsToClose.Add(form);
                    }
                }

                foreach (Form form in formsToClose)
                {
                    form.Hide();
                }

                MessageBox.Show(
                    "Сеанс работы заблокирован из-за длительного бездействия пользователя.\nВыполните повторный вход в систему.",
                    "Блокировка системы",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            finally
            {
                _lastActivityTime = DateTime.Now;
                _isLocking = false;
            }
        }
    }

    // Фильтр сообщений Windows для отслеживания любых действий мыши и клавиатуры
    internal class ActivityMessageFilter : IMessageFilter
    {
        private const int WM_MOUSEMOVE = 0x0200;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_MBUTTONDOWN = 0x0207;
        private const int WM_MOUSEWHEEL = 0x020A;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg == WM_MOUSEMOVE ||
                m.Msg == WM_LBUTTONDOWN ||
                m.Msg == WM_RBUTTONDOWN ||
                m.Msg == WM_MBUTTONDOWN ||
                m.Msg == WM_MOUSEWHEEL ||
                m.Msg == WM_KEYDOWN ||
                m.Msg == WM_SYSKEYDOWN)
            {
                Program.ResetActivityTimer();
            }
            return false;
        }
    }
}
